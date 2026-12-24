// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/vidjet_randomizer.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class vidjet_randomizer : MonoBehaviour
{
    public GameObject[] todisable;

    public RawImage rawImage;

    public TMP_Text modelname;

    public pmodellibrary modellib;

    public GameObject disable_lock;

    public int active_folder = -1;

    public int active_model = -1;

    private List<int> already_was = new List<int>();

    private int was_purchased;

    // RVA 0x2338438
    private void LoadTexture(RawImage riex, int folder, int model)
    {
        GameObject target = modellib.folders[folder].models[model];
        string path = model_menu_manager_2.ShippedPreview(target.name, "_empt");
        if (path == null)
        {
            path = Application.persistentDataPath + "/" + modellib.folders[folder].models[model].name + "_empt.png";
        }
        if (!File.Exists(path))
        {
            GameObject previousModel = cam3dmanager.me.active_model;
            if (previousModel)
            {
                previousModel.SetActive(false);
            }
            cam3dmanager.me.active_model = Object.Instantiate(modellib.folders[folder].models[model]);
            cam3dmanager.me.active_model.transform.position = Vector3.zero;
            cam3dmanager.me.overwritten_env = cam3dmanager.me.active_model.GetComponentInChildren<environtment_conteiner>();
            p_model_info info = cam3dmanager.me.active_model.GetComponent<p_model_info>();
            cam3dmanager.me.set_env(info.skymode, true);
            ModelShadowCacher cacher = Object.FindFirstObjectByType<ModelShadowCacher>();
            if (cacher)
            {
                cacher.MakeSome();
            }
            cam3dmanager.me.take_Screenshot("_empt");
            Object.DestroyImmediate(cam3dmanager.me.active_model);
            cam3dmanager.me.active_model = previousModel;
            if (previousModel)
            {
                previousModel.SetActive(true);
            }
        }
        rawimage_async_load.Attach(riex, path);
    }

    // RVA 0x233891C
    public void randomize_model()
    {
        int total = 0;
        for (int f = 0; f < modellib.folders.Length; f++)
        {
            total += modellib.folders[f].models.Length;
        }
        if (total - 1 < already_was.Count)
        {
            already_was = new List<int>();
        }
        Random.InitState((int)System.DateTime.Now.Ticks);
        int folder = Random.Range(0, modellib.folders.Length);
        int model = Random.Range(0, modellib.folders[folder].models.Length);
        int attempts = 21;
        do
        {
            if (!already_was.Contains(model + folder * 1000))
            {
                break;
            }
            folder = Random.Range(0, modellib.folders.Length);
            model = Random.Range(0, modellib.folders[folder].models.Length);
            attempts--;
        }
        while (attempts > 1);
        already_was.Add(model + folder * 1000);
        active_folder = folder;
        active_model = model;
        modelname.text = modellib.folders[folder].models[model].name;
        bool showLock = false;
        if (scene_container.me.purchased < 1)
        {
            p_model_info info = modellib.folders[active_folder].models[active_model].GetComponent<p_model_info>();
            if (!info.canbefree)
            {
                showLock = true;
            }
        }
        disable_lock.SetActive(showLock);
        LoadTexture(rawImage, folder, model);
    }

    // RVA 0x2338D7C
    public void open_my_model()
    {
        bool isLocked;
        if (scene_container.me.purchased < 1)
        {
            p_model_info info = modellib.folders[active_folder].models[active_model].GetComponent<p_model_info>();
            isLocked = !info.canbefree;
        }
        else
        {
            isLocked = false;
        }
        if (cam3dmanager.me.active_model)
        {
            Object.DestroyImmediate(cam3dmanager.me.active_model);
        }
        cam3dmanager.me.is_locked_preview = isLocked;
        if (cam3dmanager.me.paint_allow_button != null)
        {
            cam3dmanager.me.paint_allow_button.SetActive(isLocked);
            if (cam3dmanager.me.paint_allow_button_icon_normal != null)
            {
                cam3dmanager.me.paint_allow_button_icon_normal.SetActive(!isLocked);
            }
            if (cam3dmanager.me.paint_allow_button_icon_locked != null)
            {
                cam3dmanager.me.paint_allow_button_icon_locked.SetActive(isLocked);
            }
            GameObject instance = Object.Instantiate(modellib.folders[active_folder].models[active_model]);
            cam3dmanager.me.setscene(instance, active_folder, active_model, "", "");
            p_model_info info = cam3dmanager.me.active_model.GetComponent<p_model_info>();
            if (info != null)
            {
                if (!isLocked)
                {
                    if (cam3dmanager.me.screen_openmodel != null && cam3dmanager.me.screen_openmodel.activeSelf)
                    {
                        info.myitems.Clear();
                        cam3dmanager.me.resetmodel(true);
                        cam3dmanager.me.screen_openmodel.SetActive(false);
                        cam3dmanager.me.GetComponent<Camera>().enabled = true;
                        cam3dmanager.me.screen3d.SetActive(true);
                    }
                }
                else
                {
                    info.myitems.Clear();
                    cam3dmanager.me.resetmodel(false);
                }
                List<GameObject> hidden = new List<GameObject>();
                for (int i = 0; i < todisable.Length; i++)
                {
                    GameObject go = todisable[i];
                    if (go != null)
                    {
                        if (go.activeSelf)
                        {
                            hidden.Add(go);
                        }
                        go.SetActive(false);
                    }
                }
                cam3dmanager.me.on_back_show = hidden.ToArray();
            }
        }
    }

    // RVA 0x23393EC
    private void Start()
    {
        // ? compiler inlined randomize_model() here (body is identical, sharing the same metadata-init flag)
        randomize_model();
    }

    // RVA 0x23393F0
    private void Update()
    {
        int purchased = scene_container.me.purchased;
        if (was_purchased != purchased)
        {
            disable_lock.SetActive(purchased < 1);
        }
        was_purchased = scene_container.me.purchased;
    }

    // RVA 0x2339488
    public vidjet_randomizer()
    {
    }
}
