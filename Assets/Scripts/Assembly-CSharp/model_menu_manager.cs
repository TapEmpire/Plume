// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/model_menu_manager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0021 indexing ReadOnlyArray<TouchControl> (touches[i], touches[0]) — unavoidable DummyDll defect: the
//          InputSystem stub mangled the ReadOnlyArray indexer into a parameterless 'Item' property. Resolves against
//          the real com.unity.inputsystem package, where ReadOnlyArray<T> has 'public T this[int index]'.
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

public class model_menu_manager : MonoBehaviour
{
    public pmodellibrary modellib;

    public GameObject ModelButton;

    public List<GameObject> placedbuttons;

    public Transform button_conteiner;

    public GameObject scrollcan_dn;

    public GameObject scrollcan_up;

    public int active_folder = -1;

    public int active_model = -1;

    private int was_active_folder = -1;

    private float updateanims;

    private bool recomendations_menu;

    public float b_hei;

    public float b_wid;

    private bool buttonsfilled;

    public float scroll;

    private float heightscrll;

    private float wemoving;

    private float wemoved;

    private float scrthres = 10f;

    private Vector2 lasttouch;

    private Vector2 deltatouch;

    private int touchcount_all;

    private bool[] touches = new bool[10];

    private GameObject nowinstantiate_model;

    // RVA 0x231DDD8
    private void folderbutton_click(int setfolder)
    {
        if (wemoving <= Time.time)
        {
            if (active_folder == setfolder)
            {
                setfolder = -1;
            }
            active_folder = setfolder;
            updateanims = Time.time + 2f;
        }
    }

    // RVA 0x231DE34
    private void modelbutton_click(int setmodel)
    {
        if (Time.time < wemoving)
        {
            return;
        }
        if (active_model == setmodel)
        {
            gameObject.SetActive(false);
            return;
        }
        active_model = setmodel;
        if (modellib == null || modellib.folders == null)
        {
            return; // ? binary throws NullReferenceException here
        }
        int folderCount = modellib.folders.Length;
        if (folderCount < 1)
        {
            return;
        }
        int cumulative = 0;
        for (int folder = 0; folder < folderCount; folder++)
        {
            pmodellibrary.pfolder pfolder = modellib.folders[folder];
            if (pfolder == null || pfolder.models == null)
            {
                break; // ? binary throws NullReferenceException here
            }
            int target = setmodel - cumulative;
            if (target >= 1 && target <= pfolder.models.Length)
            {
                int modelIndex = setmodel - cumulative - 1;
                if (cam3dmanager.me.active_model != null)
                {
                    Object.DestroyImmediate(cam3dmanager.me.active_model);
                }
                GameObject instance = Object.Instantiate(modellib.folders[folder].models[modelIndex]);
                cam3dmanager.me.setscene(instance, folder, modelIndex, "", "");
                gameObject.SetActive(false);
                return;
            }
            cumulative += pfolder.models.Length + 1;
        }
    }

    // RVA 0x231E0E4
    private void makebuttons()
    {
        if (modellib == null)
        {
            return;
        }
        placedbuttons = new List<GameObject>();
        if (modellib.folders == null)
        {
            return; // ? binary throws NullReferenceException here
        }
        int rowBase = 0;
        for (int folder = 0; folder < modellib.folders.Length; folder++)
        {
            int capturedFolder = folder;
            GameObject folderButton = Object.Instantiate(ModelButton,
                Vector3.right * ((float)Screen.width * 0.5f) + Vector3.up * ((float)Screen.height * 0.8f) - Vector3.up * ((float)rowBase * b_hei),
                Quaternion.identity, button_conteiner);
            if (b_hei == 0f)
            {
                // ? first button establishes the row size; the decompiler aliased the rect-height/width registers
                Rect rect = folderButton.GetComponent<RectTransform>().rect;
                b_hei = rect.height * 1.1f;
                scrthres = b_hei * 0.5f;
                b_wid = rect.width * 1.1f;
                Debug.Log(b_hei);
                folderButton.transform.position = Vector3.right * ((float)Screen.width * 0.5f) + Vector3.up * ((float)Screen.height * 0.8f) - Vector3.up * ((float)rowBase * b_hei);
            }
            folderButton.GetComponentInChildren<TextMeshProUGUI>().text = modellib.folders[folder].name;
            folderButton.GetComponentInChildren<RawImage>().texture = modellib.folders[folder].icon;
            folderButton.GetComponent<Button>().onClick.AddListener(delegate
            {
                folderbutton_click(capturedFolder);
            });
            placedbuttons.Add(folderButton);
            int model = 0;
            for (; model < modellib.folders[folder].models.Length; model++)
            {
                int capturedFlat = rowBase + 1 + model;
                GameObject modelButton = Object.Instantiate(ModelButton,
                    Vector3.right * ((float)Screen.width * 0.5f) + Vector3.up * ((float)Screen.height * 0.8f) - Vector3.up * ((float)capturedFlat * b_hei),
                    Quaternion.identity, button_conteiner);
                modelButton.GetComponentInChildren<TextMeshProUGUI>().text = modellib.folders[folder].models[model].name;
                modelButton.GetComponent<Button>().onClick.AddListener(delegate
                {
                    modelbutton_click(capturedFlat);
                });
                placedbuttons.Add(modelButton);
            }
            rowBase += model + 1;
        }
        buttonsfilled = true;
        updateanims = Time.time + 1f;
    }

    // RVA 0x231EC64
    private void display_menu_refresh()
    {
        if (modellib == null || !buttonsfilled)
        {
            return;
        }
        int flatIndex = 0;
        int visibleRow = 0;
        for (int folder = 0; folder < modellib.folders.Length; folder++)
        {
            GameObject folderButton = placedbuttons[flatIndex];
            Vector3 folderTarget = Vector3.right * ((float)Screen.width * 0.5f) + Vector3.up * ((float)Screen.height * 0.8f) - Vector3.up * ((float)visibleRow * b_hei) - Vector3.up * scroll;
            folderButton.transform.position = Vector3.Lerp(folderButton.transform.position, folderTarget, Time.deltaTime * 20f);
            visibleRow++;
            int firstModel = flatIndex + 1;
            int model = 0;
            for (; model < modellib.folders[folder].models.Length; model++)
            {
                GameObject modelButton = placedbuttons[firstModel + model];
                Vector3 modelTarget = Vector3.right * ((float)Screen.width * 0.5f) + Vector3.up * ((float)Screen.height * 0.8f) - Vector3.up * ((float)visibleRow * b_hei) - Vector3.up * scroll;
                modelButton.transform.position = Vector3.Lerp(modelButton.transform.position, modelTarget, Time.deltaTime * 20f);
                if (active_folder == folder)
                {
                    placedbuttons[firstModel + model].SetActive(true);
                    visibleRow++;
                }
                else
                {
                    placedbuttons[firstModel + model].SetActive(false);
                }
            }
            heightscrll = Mathf.Max(b_hei * (float)visibleRow - (float)Screen.height + (float)Screen.height * 0.22f, 0f);
            scrollcan_dn.SetActive(heightscrll > 0f && scroll > scrthres - heightscrll);
            flatIndex += model + 1;
        }
    }

    // RVA 0x231F2A8 (tail-branches into makebuttons in the binary)
    private void Start()
    {
        makebuttons();
    }

    // RVA 0x231F2AC
    private void Update()
    {
        touchcount_all = 0;
        // ? the decompiler reads Touchscreen internal device fields; the public touches array is the intent
        ReadOnlyArray<TouchControl> screenTouches = Touchscreen.current.touches;
        for (int i = 0; i < screenTouches.Count; i++)
        {
            if (screenTouches[i].press.ReadValue() > 0f)
            {
                touches[i] = true;
                touchcount_all++;
            }
            else if (touches[i])
            {
                touches[i] = false;
                touchcount_all++;
            }
        }
        if (touchcount_all > 0)
        {
            wemoved = Time.time + 1f;
            UpdateTouch();
        }
        scroll = Mathf.Clamp(scroll, 0f - heightscrll, 0f);
        scrollcan_up.SetActive(heightscrll > 0f && scroll < 0f - scrthres);
        display_menu_refresh();
        was_active_folder = active_folder;
    }

    // RVA 0x231F518
    private void UpdateTouch()
    {
        if (!gameObject.activeInHierarchy || touchcount_all != 1)
        {
            return;
        }
        TouchControl touch = Touchscreen.current.touches[0]; // ? decompiler lost the touch index; the single active touch
        if (touch.phase.ReadValue() != UnityEngine.InputSystem.TouchPhase.Began)
        {
            deltatouch = touch.position.ReadValue() - lasttouch;
            if ((float)Screen.height * 0.00125f < deltatouch.magnitude)
            {
                wemoving = Time.time + 0.3f;
            }
            scroll -= deltatouch.y;
        }
        lasttouch = touch.position.ReadValue();
    }

    // RVA 0x231F88C
    public model_menu_manager()
    {
    }
}
