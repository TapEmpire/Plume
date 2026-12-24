// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/openmodel_screen_manager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections.Generic;
using System.Runtime.InteropServices;
using DigitalRuby.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class openmodel_screen_manager : MonoBehaviour
{
    public RawImage rawImage;

    public pmodellibrary modellib;

    public TMP_Text modelName;

    public TMP_Text partsText;

    public RectTransform progressFill;

    private Vector2 fitFor;

    private RectTransform pictureGroup;

    private RectTransform homeGroup;

    private RectTransform backButton;

    private RectTransform saveButton;

    private bool doneChecked;

    private bool doneWide;

    private Vector2[] donePos;

    private Vector3[] doneScale;

    private ScrollRect tilesRail;

    private RectTransform tilesTitle;

    private RectTransform goHome;

    private Vector2 railPos0;

    private Vector2 railSize0;

    private Vector2 titlePos0;

    private Vector2 goHomePos0;

    private Vector2 goHomeSize0;

    private readonly Dictionary<RectTransform, bool> tileActive0 = new Dictionary<RectTransform, bool>();

    private bool gridOn;

    private bool IsDoneScreen
    {
        // RVA 0x2321E14
        get
        {
            if (!doneChecked)
            {
                doneChecked = true;
                pictureGroup = transform.Find("image + rate group") as RectTransform;
                homeGroup = transform.Find("go home + recomendations") as RectTransform;
                backButton = transform.Find("back_btn") as RectTransform;
                saveButton = transform.Find("imagesave_btn") as RectTransform;
            }
            return pictureGroup != null && homeGroup != null;
        }
    }

    // RVA 0x23213FC
    private void OnEnable()
    {
        LoadTexture(rawImage, cam3dmanager.me.active_folder_index, cam3dmanager.me.active_model_index, cam3dmanager.me.active_model_fullname);
        show_progress(cam3dmanager.me.active_folder_index, cam3dmanager.me.active_model_index, cam3dmanager.me.active_model_fullname);
    }

    // RVA 0x2321400
    public void show_active_model()
    {
        LoadTexture(rawImage, cam3dmanager.me.active_folder_index, cam3dmanager.me.active_model_index, cam3dmanager.me.active_model_fullname);
        show_progress(cam3dmanager.me.active_folder_index, cam3dmanager.me.active_model_index, cam3dmanager.me.active_model_fullname);
    }

    // RVA 0x232181C
    private void show_progress(int folder, int model, string overridefilename)
    {
        GameObject modelGo = modellib.folders[folder].models[model];
        if (modelName != null)
        {
            modelName.text = discover_home.ModelDisplayName(modelGo);
        }
        if (overridefilename == "")
        {
            overridefilename = modelGo.name;
        }
        discover_home.SavedParts(modelGo, overridefilename, out int colored, out int all);
        if (partsText != null)
        {
            string text = "";
            if (all > 0)
            {
                text = string.Format(Loc.L("{0} of {1} parts colored"), colored, all);
            }
            partsText.text = text;
        }
        if (progressFill != null)
        {
            float ratio = (all < 1) ? 0f : (float)colored / (float)all;
            progressFill.gameObject.SetActive(ratio > 0f);
            RectTransform parent = (RectTransform)progressFill.parent;
            // ? the decompiler lost the exact sizeDelta components; width scales with progress across the parent, height kept
            progressFill.sizeDelta = new Vector2(Mathf.Max(0f, ratio * parent.rect.width), progressFill.sizeDelta.y);
        }
    }

    // RVA 0x2321C58
    private void Start()
    {
    }

    // RVA 0x2321C5C
    private void Update()
    {
        RectTransform rt = (RectTransform)transform;
        if (fitFor == Vector2.zero || discover_home.Resized(rt, ref fitFor))
        {
            float wideColumn = IsDoneScreen ? float.MaxValue : 650f;
            discover_home.FitToScreen(rt, true, wideColumn);
            Rect rect = ((RectTransform)rt.parent).rect;
            // ? the decompiler lost which Rect components fed fitFor; width/height is the natural read
            fitFor = new Vector2(rect.width, rect.height);
        }
    }

    // RVA 0x23220AC
    private void LateUpdate()
    {
        if (!IsDoneScreen)
        {
            return;
        }
        RectTransform[] rects = new RectTransform[4] { pictureGroup, homeGroup, backButton, saveButton };
        if (!feel_tablet.wide)
        {
            if (!doneWide)
            {
                return;
            }
            for (int i = 0; i < rects.Length; i++)
            {
                if (rects[i] != null)
                {
                    rects[i].anchoredPosition = donePos[i];
                    rects[i].localScale = doneScale[i];
                }
            }
            TilesGrid(false, 0f, 0f, 0f);
            doneWide = false;
            return;
        }
        if (!doneWide)
        {
            donePos = new Vector2[rects.Length];
            doneScale = new Vector3[rects.Length];
            for (int i = 0; i < rects.Length; i++)
            {
                if (rects[i] != null)
                {
                    donePos[i] = rects[i].anchoredPosition;
                    doneScale[i] = rects[i].localScale;
                }
            }
            doneWide = true;
        }
        // ? the wide layout math below is reconstructed from the self RectTransform's rect; the decompiler lost
        //   several intermediate registers (write-barrier / class-init returns)
        Rect selfRect = ((RectTransform)transform).rect;
        float w = selfRect.width;
        float halfH = selfRect.height * 0.5f;
        float top = halfH - 110f;
        float colW = (w - 66f) * 0.5f;
        float bottom = 30f - halfH;
        float scale = Mathf.Min((top - bottom) / 472f, colW / 402f);
        pictureGroup.localScale = new Vector3(scale, scale, 1f);
        pictureGroup.anchoredPosition = new Vector2(w * -0.5f + 22f + colW * 0.5f, (top + bottom) * 0.5f + scale * 84f);
        homeGroup.localScale = Vector3.one;
        homeGroup.anchoredPosition = new Vector2(w * 0.5f - 22f - colW * 0.5f, halfH);
        TilesGrid(true, colW, top, bottom);
        if (backButton != null)
        {
            backButton.anchoredPosition = new Vector2(w * -0.5f + 46f, donePos[2].y);
        }
        if (saveButton != null)
        {
            saveButton.anchoredPosition = new Vector2(w * 0.5f - 46f, donePos[3].y);
        }
    }

    // RVA 0x23226EC
    // ? This method's control flow is heavily obfuscated in the dump (nested foreach + IDisposable dispose
    //   handlers, and many anchoredPosition/sizeDelta reads were lost to write-barrier/class-init returns).
    //   The structure and operations below are a best-effort reconstruction; exact cached values are uncertain.
    private void TilesGrid(bool on, float colW, float top, float bottom)
    {
        if (tilesRail == null)
        {
            tilesRail = homeGroup.GetComponentInChildren<ScrollRect>(true);
            if (tilesRail == null)
            {
                return;
            }
            RectTransform railInit = (RectTransform)tilesRail.transform;
            railPos0 = railInit.anchoredPosition;
            railSize0 = railInit.sizeDelta;
            TMP_Text railTitle = tilesRail.GetComponentInChildren<TMP_Text>(true);
            tilesTitle = (railTitle != null) ? (RectTransform)tilesRail.GetComponentInChildren<TMP_Text>(true).transform : null;
            if (tilesTitle != null)
            {
                titlePos0 = tilesTitle.anchoredPosition;
            }
            goHome = homeGroup.Find("Go HOME") as RectTransform;
            if (goHome != null)
            {
                goHomePos0 = goHome.anchoredPosition;
                goHomeSize0 = goHome.sizeDelta;
            }
        }
        if (tilesRail == null)
        {
            return;
        }
        RectTransform railRect = (RectTransform)tilesRail.transform;
        RectTransform content = tilesRail.content;
        HorizontalLayoutGroup layoutGroup = content.GetComponent<HorizontalLayoutGroup>();
        ContentSizeFitter sizeFitter = content.GetComponent<ContentSizeFitter>();
        if (on)
        {
            gridOn = true;
            if (goHome != null)
            {
                goHome.sizeDelta = new Vector2(colW, 56f);
                goHome.anchoredPosition = new Vector2(0f, bottom + 28f);
            }
            float railTop = top - 31f - 10f;
            float railBottom = bottom + 56f + 20f;
            railRect.sizeDelta = new Vector2(colW, railTop - railBottom);
            float railCenter = (railTop + railBottom) * 0.5f;
            railRect.anchoredPosition = new Vector2(0f, railCenter);
            if (tilesTitle != null)
            {
                // ? x component was lost (shown as 0); kept as -colW*0.5
                tilesTitle.anchoredPosition = new Vector2(-colW * 0.5f, (top - 15.5f) - railCenter);
            }
            foreach (Transform child in railRect)
            {
                if (child != content && child != tilesTitle)
                {
                    child.gameObject.SetActive(false);
                }
            }
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
            }
            if (sizeFitter != null)
            {
                sizeFitter.enabled = false;
            }
            if (tilesRail != null)
            {
                tilesRail.enabled = false;
            }
            content.anchoredPosition = Vector2.zero;
            float cellW = (colW - 18f) * 0.5f;
            float tileScale = cellW / 138f;
            float rowHeight = tileScale * 142f + 18f;
            // ? the row-count source (content/rail height) was lost; rows derived from rowHeight, min 1
            int rows = (int)((railRect.sizeDelta.y + 18f) / rowHeight);
            if (rows < 2)
            {
                rows = 1;
            }
            int maxVisible = rows * 2;
            int index = 0;
            foreach (Transform child in content)
            {
                RectTransform tile = (RectTransform)child;
                if (!tileActive0.ContainsKey(tile))
                {
                    tileActive0[tile] = tile.gameObject.activeSelf;
                }
                if (!tileActive0[tile])
                {
                    continue;
                }
                tile.gameObject.SetActive(index < maxVisible);
                if (index < maxVisible)
                {
                    tile.anchorMax = new Vector2(0f, 1f);
                    tile.anchorMin = new Vector2(0f, 1f);
                    tile.localScale = new Vector3(tileScale, tileScale, 1f);
                    int col = index % 2;
                    int row = index / 2;
                    tile.anchoredPosition = new Vector2(cellW * 0.5f + (cellW + 18f) * col, -(tileScale * 142f * 0.5f + rowHeight * row));
                }
                index++;
            }
            return;
        }
        if (!gridOn)
        {
            return;
        }
        gridOn = false;
        railRect.anchoredPosition = railPos0;
        railRect.sizeDelta = railSize0;
        if (tilesTitle != null)
        {
            tilesTitle.anchoredPosition = titlePos0;
        }
        if (goHome != null)
        {
            goHome.anchoredPosition = goHomePos0;
            goHome.sizeDelta = goHomeSize0;
        }
        foreach (KeyValuePair<RectTransform, bool> entry in tileActive0)
        {
            if (entry.Key != null)
            {
                entry.Key.localScale = Vector3.one;
                entry.Key.gameObject.SetActive(entry.Value);
            }
        }
        foreach (Transform child in railRect)
        {
            if (child != content && child != tilesTitle)
            {
                child.gameObject.SetActive(true);
            }
        }
        content.anchoredPosition = Vector2.zero;
        if (layoutGroup != null)
        {
            layoutGroup.enabled = true;
        }
        if (sizeFitter != null)
        {
            sizeFitter.enabled = true;
        }
        if (tilesRail != null)
        {
            tilesRail.enabled = true;
        }
    }

    // RVA 0x23214A0
    private void LoadTexture(RawImage riex, int folder, int model, [Optional] string overridefilename)
    {
        string path = Application.persistentDataPath + "/" + modellib.folders[folder].models[model].name + ".png";
        if (overridefilename != "")
        {
            path = Application.persistentDataPath + "/" + overridefilename + ".png";
        }
        TweenFactory.Clear();
        Debug.Log(path);
        string jsonPath = System.IO.Path.Combine(Application.persistentDataPath, System.IO.Path.GetFileNameWithoutExtension(path) + ".json");
        if (!System.IO.File.Exists(path)
            || (System.IO.File.Exists(jsonPath) && System.IO.File.GetLastWriteTimeUtc(jsonPath) > System.IO.File.GetLastWriteTimeUtc(path)))
        {
            model_menu_manager_2 menu = Object.FindFirstObjectByType<model_menu_manager_2>(FindObjectsInactive.Include);
            if (menu != null)
            {
                menu.RenderColoredPreview(folder, model, overridefilename);
            }
        }
        rawimage_async_load.Attach(riex, path);
    }

    // RVA 0x2323B84
    public openmodel_screen_manager()
    {
    }
}
