// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/model_menu_manager_2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: remaining errors are DummyDll/single-file-checker artifacts, unavoidable here and resolved in the real project:
//   - 2x CS0029 on `hold.sayto = this;` (makebuttons): single-file-checker type shadowing (this file's model_menu_manager_2 vs DummyDll's).
//   - 1x CS7069 on the UpdateTouch/Update touch-scan `foreach` over Touchscreen.current.touches: ReadOnlyArray<TouchControl>/its Enumerator carry a garbage interface (SmallXmlParser.IAttrList "in mscorlib") from Il2CppDumper; resolves against the real InputSystem package.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class model_menu_manager_2 : MonoBehaviour
{
    private enum ScrollPriority
    {
        None,
        Vertical,
        Horizontal
    }

    private struct PreviewGenRequest
    {
        public int folder;

        public int model;

        public string overridefilename;

        public string postfix;

        public string fpth;
    }

    public bool settedup;

    public pmodellibrary modellib;

    public GameObject ModelButton;

    public GameObject DescriptionButton;

    public GameObject FolderButton;

    public GameObject[] Ads_1_ModelButton;

    private int startads;

    public bool[] disable_ads;

    public GameObject empty_slot;

    public List<GameObject> placedbuttons;

    public List<GameObject> placedbuttons_folders;

    public Transform button_conteiner;

    public Transform folder_conteiner;

    public GameObject scrollcan_dn;

    public GameObject scrollcan_up;

    public GameObject scrollcan_right;

    public GameObject scrollcan_left;

    public GameObject nothingmessage;

    public GameObject confirm_remove;

    public int active_folder;

    public int active_model;

    public int nowgalery_active_index;

    private int was_active_folder;

    private float updateanims;

    private float updateanims_folders;

    public GameObject[] oneline_recomendationsmenu_elements;

    public bool oneline_recomendationsmenu;

    public bool recomendations_menu;

    public bool gallery_menu;

    public bool favorites_menu;

    public bool challenge_menu;

    public int button_in_row_count;

    public float b_hei;

    public float b_wid;

    private float b_hei_offset;

    private bool buttonsfilled;

    public float scroll;

    public float scroll_x;

    public float scroll_x_2;

    public bool vertical;

    private float heightscrll;

    private float wemoving;

    private float wemoved;

    private float scrthres;

    public string[] nowgalery;

    public int[] nowgalery_folder;

    public int[] nowgalery_model;

    public float screen_up_limit_phone;

    public float screen_up_limit_tablet;

    private float screen_up_limit;

    public float vertical_sensitivity;

    public float vertical_damping;

    public float horizontal_sensitivity;

    public float horizontal_damping;

    public bool disable_horizontal_swipe;

    public float swipe_threshold;

    public float swipe_time_limit;

    public float swipe_velocity_threshold;

    private Vector2 swipe_start_position;

    private float swipe_start_time;

    private bool is_potential_swipe;

    private bool swipe_detected;

    private float vertical_velocity;

    private float horizontal_velocity;

    private int touchcount_all;

    private bool[] touches;

    private GameObject nowinstantiate_model;

    public GameObject bsp;

    public GameObject read_page;

    public GameObject collection_page;

    private ScrollPriority scrollPriority;

    public TMP_FontAsset descriptionFont;

    public string whatlibnow;

    public GameObject return_to_screen;

    public GameObject[] hide_on_back;

    public float folder_transition_speed;

    public AnimationCurve folder_transition_curve;

    public List<GameObject> placedbuttons_transition;

    private bool defer_button_recreation;

    private bool is_transitioning;

    private float transition_start_time;

    private int target_folder;

    private int previous_folder;

    private float folder_transition_progress;

    public int count_of_random_elements;

    private bool donefolders;

    private float nowdir;

    private Queue<PreviewGenRequest> previewGenQueue;

    private bool previewGenRunning;

    private Color unfavoritecol;

    private Color favoritecol;

    private int cached_max_challenge;

    private float screen_rescale;

    private float initial_resolution;

    private int was_purchased;

    public bool ui2Hosted;

    // RVA 0x22FCEEC
    private bool TryGetNames(int folderIdx, int modelIdx, out string folderName, out string modelName)
    {
        folderName = null;
        modelName = null;
        if (modellib == null)
        {
            return false;
        }
        if (folderIdx < 0 || modellib.folders == null)
        {
            return false;
        }
        if (folderIdx < modellib.folders.Length)
        {
            pmodellibrary.pfolder folder = modellib.folders[folderIdx];
            if (folder != null)
            {
                if (modelIdx < 0 || folder.models == null)
                {
                    return false;
                }
                if (modelIdx < folder.models.Length)
                {
                    GameObject model = folder.models[modelIdx];
                    if (model != null)
                    {
                        folderName = folder.name;
                        modelName = model.name;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // RVA 0x22FD04C
    private bool IsFavoriteByIndex(int folderIdx, int modelIdx)
    {
        if (TryGetNames(folderIdx, modelIdx, out string folderName, out string modelName))
        {
            return scene_container.me.check_in_favorites(folderName, modelName);
        }
        return false;
    }

    // RVA 0x22FD0F8
    public void say_yeah()
    {
        if (whatlibnow == "favorites" && TryGetNames(active_folder, active_model, out string folderName, out string modelName))
        {
            scene_container.me.remove_to_favorites(folderName, modelName);
        }
        if (whatlibnow == "gallery")
        {
            scene_container.me.remove_to_galery(nowgalery[nowgalery_active_index]);
        }
        Debug.Log("Yeah");
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        buttonsfilled = false;
        makebuttons();
    }

    // RVA 0x23069E0
    public void set_this_favorites()
    {
        gallery_menu = false;
        favorites_menu = true;
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        buttonsfilled = false;
        makebuttons();
    }

    // RVA 0x2306B48
    public void set_this_gallery()
    {
        gallery_menu = true;
        favorites_menu = false;
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        buttonsfilled = false;
        makebuttons();
    }

    // RVA 0x2306CB0
    private bool checkReallyMoved()
    {
        return Time.time < wemoving;
    }

    // RVA 0x2306CD8
    private void showbuymenu()
    {
        if (Time.time < wemoving)
        {
            return;
        }
        bsp.SetActive(true);
        Debug.Log("Show ads");
    }

    // RVA 0x2306D88
    private void showchallengemenu()
    {
        if (Time.time < wemoving)
        {
            return;
        }
        cam3dmanager.me.showmessgae("Complete previous challenge!", -1f, false);
    }

    // RVA 0x2306E3C
    private void showreadmenu()
    {
        if (Time.time < wemoving)
        {
            return;
        }
        read_page.SetActive(true);
        Debug.Log("Show ads");
    }

    // RVA 0x2306EEC (iterator body is <openfolder_delayed>d__94.MoveNext, RVA 0x2320864)
    private IEnumerator openfolder_delayed(int folder_idx)
    {
        yield return new WaitForSeconds(0.2f);
        collection_page.GetComponent<model_menu_manager_2>().StartFolderTransition(folder_idx);
    }

    // RVA 0x2306F70
    private void showcoloringmenu(int folder_idx)
    {
        if (Time.time < wemoving)
        {
            return;
        }
        collection_page.SetActive(true);
        gameObject.SetActive(false);
        model_menu_manager_2 target = collection_page.GetComponent<model_menu_manager_2>();
        if (folder_idx != 0 && !target.settedup)
        {
            // menu not set up yet: snap to folder 0, then open the requested folder after a short delay
            if (target.active_folder != folder_idx)
            {
                target.StartFolderTransition(0);
                target.StartCoroutine(openfolder_delayed(folder_idx));
            }
        }
        else
        {
            target.StartFolderTransition(folder_idx);
        }
        Debug.Log("Show ads");
    }

    // RVA 0x2307120
    public void StartFolderTransition(int newFolder)
    {
        if (is_transitioning || active_folder == newFolder)
        {
            return;
        }
        previous_folder = active_folder;
        target_folder = newFolder;
        defer_button_recreation = true;
        is_transitioning = true;
        transition_start_time = Time.time;
        folder_transition_progress = 0f;
        nowdir = ((newFolder <= active_folder) ? (-1f) : 1f);
        CreateTransitionButtons();
        Debug.Log(string.Format("Starting transition from folder {0} to {1}", previous_folder, target_folder));
    }

    // RVA 0x2307244
    // Lambdas inlined: <CreateTransitionButtons>b__0/b__1 (model open), b__2 (favorite toggle).
    private void CreateTransitionButtons()
    {
        if (modellib == null || target_folder < 0)
        {
            return;
        }
        if (modellib.folders == null || target_folder >= modellib.folders.Length)
        {
            return;
        }
        placedbuttons_transition = new List<GameObject>();

        float yoffset = 0f;
        int column = 1;
        int i = 0;
        while (true)
        {
            GameObject[] models = modellib.folders[target_folder].models;
            if (models == null)
            {
                return;
            }
            if (i >= models.Length)
            {
                // trailing description / ad block for the target folder
                // ? positions reconstructed from inlined Vector3 math; the three objects share this position
                Vector3 blockPos = Vector3.right * (nowdir * Screen.width + (float)Screen.width * 0.75f)
                    + Vector3.up * ((float)Screen.height * screen_up_limit - yoffset * b_hei * screen_rescale);
                if ((placedbuttons_transition.Count & 1) != 0)
                {
                    placedbuttons_transition.Add(Object.Instantiate(empty_slot, blockPos, Quaternion.identity, button_conteiner));
                }
                GameObject descr = Object.Instantiate(DescriptionButton, blockPos, Quaternion.identity, button_conteiner);
                ConfigureDescriptionBlock(descr, target_folder);
                placedbuttons_transition.Add(descr);
                placedbuttons_transition.Add(Object.Instantiate(empty_slot, blockPos, Quaternion.identity, button_conteiner));
                return;
            }

            GameObject ngo = Object.Instantiate(ModelButton, Vector3.zero, Quaternion.identity, button_conteiner);
            ApplyNewBadge(ngo, models[i]);

            // ? position reconstructed from inlined Vector3 math
            float xInRow = 1f / button_in_row_count * Screen.width * (column - 1) + 0.5f / button_in_row_count * Screen.width;
            ngo.transform.position = Vector3.right * (xInRow + nowdir * Screen.width)
                + Vector3.up * ((float)Screen.height * screen_up_limit - yoffset * b_hei * screen_rescale - scroll);

            ngo.GetComponentInChildren<TextMeshProUGUI>().text = models[i].name;
            LoadTexture(ngo.GetComponentInChildren<RawImage>(), target_folder, i, "", false, false);

            int model_index = i;
            bool locked = scene_container.me.purchased < 1 && !models[i].GetComponent<p_model_info>().canbefree;
            if (locked)
            {
                ngo.GetComponent<Button>().onClick.AddListener(delegate
                {
                    modelbutton_click(model_index, target_folder, ngo.GetComponent<Button>(), "", true);
                });
            }
            else
            {
                ngo.GetComponent<Button>().onClick.AddListener(delegate
                {
                    modelbutton_click(model_index, target_folder, ngo.GetComponent<Button>(), "", false);
                });
            }

            Button[] allbtns = ngo.GetComponentsInChildren<Button>();
            for (int j = 0; j < allbtns.Length; j++)
            {
                int tmp_dv = j;
                if (allbtns[j].name == "heart frame")
                {
                    bool fav = IsFavoriteByIndex(target_folder, model_index);
                    allbtns[j].GetComponent<Image>().color = (fav ? favoritecol : unfavoritecol);
                    allbtns[tmp_dv].onClick.AddListener(delegate
                    {
                        switch_favorites(model_index, target_folder, allbtns[tmp_dv]);
                    });
                }
                if (allbtns[j].name == "locked")
                {
                    bool showLocked = scene_container.me.purchased < 1 && !models[i].GetComponent<p_model_info>().canbefree;
                    allbtns[j].gameObject.SetActive(showLocked);
                }
            }

            placedbuttons_transition.Add(ngo);

            column++;
            if (column > button_in_row_count)
            {
                if (i + 1 < placedbuttons.Count)
                {
                    ads_element ad = placedbuttons[i + 1].GetComponent<ads_element>();
                    yoffset += ((ad != null) ? ad.rows : 1f);
                }
                else
                {
                    yoffset += 1f;
                }
                column = 1;
            }
            i++;
        }
    }

    // RVA 0x2308B64
    // Lambda inlined: <ConfigureDescriptionBlock>b__0 (featured-image URL open).
    private float ConfigureDescriptionBlock(GameObject ngoB, int folderIdx)
    {
        TextMeshProUGUI tmp = ngoB.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp == null)
        {
            return 1f;
        }
        if (descriptionFont != null)
        {
            tmp.font = descriptionFont;
        }
        tmp.color = new Color(0.4509804f, 0.4509804f, 0.4509804f, 1f); // #737373
        pmodellibrary.pfolder folder = modellib.folders[folderIdx];
        tmp.text = folder.description;
        tmp.alignment = TextAlignmentOptions.TopLeft;
        tmp.fontSize = 17f;
        tmp.enableWordWrapping = true;
        tmp.overflowMode = TextOverflowModes.Overflow;
        Transform featured = ngoB.transform.Find("FeaturedImage");
        RawImage ri = ((featured != null) ? featured.GetComponent<RawImage>() : null);
        Texture featuredImage = folder.featuredImage;
        if (ri != null)
        {
            if (featuredImage != null)
            {
                ri.gameObject.SetActive(true);
                ri.texture = featuredImage;
                string url = modellib.folders[folderIdx].featuredImageUrl;
                Button btn = ri.GetComponent<Button>();
                if (string.IsNullOrEmpty(url))
                {
                    if (btn != null)
                    {
                        btn.onClick.RemoveAllListeners();
                        btn.enabled = false;
                    }
                }
                else
                {
                    if (btn == null)
                    {
                        btn = ri.gameObject.AddComponent<Button>();
                    }
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(delegate
                    {
                        Application.OpenURL(url);
                    });
                    btn.enabled = true;
                    ColorBlock cb = btn.colors;
                    cb.normalColor = Color.white;
                    cb.highlightedColor = Color.white;
                    cb.pressedColor = Color.white;
                    cb.selectedColor = Color.white;
                    cb.disabledColor = Color.white;
                    btn.colors = cb;
                }
            }
            else
            {
                ri.gameObject.SetActive(false);
                // ? the decompiler dropped the Vector2 args to set_anchorMin/set_offsetMin (only stale register bits remain); the text rect was re-anchored here
                RectTransform tr = tmp.rectTransform;
                tr.anchorMin = tr.anchorMin;
                tr.offsetMin = tr.offsetMin;
            }
            tmp.ForceMeshUpdate(false, false);
            float preferred = tmp.preferredHeight;
            RectTransform rt = tmp.rectTransform;
            if (rt != null)
            {
                rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferred);
                RectTransform ngoRt = ngoB.GetComponent<RectTransform>();
                if (ngoRt != null)
                {
                    ngoRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferred);
                }
                float cell = b_hei * screen_rescale;
                float rows = 1f;
                if (cell > 0f)
                {
                    preferred = (int)(preferred / cell);
                    rows = ((preferred >= 1f) ? preferred : 1f);
                }
                ads_element ad = ngoB.GetComponent<ads_element>();
                if (ad == null)
                {
                    ad = ngoB.AddComponent<ads_element>();
                }
                ad.rows = rows;
                if (ngoB.GetComponent<description_block>() == null)
                {
                    ngoB.AddComponent<description_block>();
                }
                return rows;
            }
        }
        // ? decompiler routes the no-FeaturedImage / null-rect paths to a null-ref guard; 1f is the default row height
        return 1f;
    }

    // RVA 0x230928C
    private int ResolveAdTargetFolder(GameObject adRoot)
    {
        ads_element ad = ((adRoot != null) ? adRoot.GetComponent<ads_element>() : null);
        if (ad != null && !string.IsNullOrEmpty(ad.targetFolderName) && modellib != null && modellib.folders != null)
        {
            for (int k = 0; k < modellib.folders.Length; k++)
            {
                if (modellib.folders[k] == null)
                {
                    break;
                }
                if (modellib.folders[k].name == ad.targetFolderName)
                {
                    return k;
                }
            }
        }
        return 0;
    }

    // RVA 0x2308544
    public static void ApplyNewBadge(GameObject button, GameObject sourceModel)
    {
        if (button == null)
        {
            return;
        }
        Transform badge = button.transform.Find("NewBadge");
        if (badge == null)
        {
            return;
        }
        p_model_info info = ((sourceModel != null) ? sourceModel.GetComponent<p_model_info>() : null);
        bool show = false;
        if (info != null && info.isNew) // ? bool read at an ambiguous offset; semantically "isNew"
        {
            show = !model_new_stats.IsSeen(sourceModel.name);
        }
        badge.gameObject.SetActive(show);
    }

    // RVA 0x23093F4
    private void MarkModelSeen(int setfolder, int setmodel, Button bself)
    {
        if (modellib == null)
        {
            return;
        }
        if (setfolder < 0 || modellib.folders == null || setfolder >= modellib.folders.Length)
        {
            return;
        }
        GameObject[] models = modellib.folders[setfolder].models;
        if (setmodel < 0 || models == null || setmodel >= models.Length)
        {
            return;
        }
        GameObject model = models[setmodel];
        if (model == null)
        {
            return;
        }
        p_model_info info = model.GetComponent<p_model_info>();
        if (info == null || !info.isNew) // ? bool read at an ambiguous offset; semantically "isNew"
        {
            return;
        }
        model_new_stats.MarkSeen(model.name);
        if (bself == null)
        {
            return;
        }
        Transform badge = bself.transform.Find("NewBadge");
        if (badge == null)
        {
            return;
        }
        badge.gameObject.SetActive(false);
    }

    // RVA 0x2309610
    public static void ApplyContinueBadge(GameObject button, bool isContinue, GameObject sourceModel)
    {
        if (button == null)
        {
            return;
        }
        Transform continueBadge = button.transform.Find("ContinueBadge");
        if (!isContinue)
        {
            if (continueBadge != null)
            {
                continueBadge.gameObject.SetActive(false);
            }
            ApplyNewBadge(button, sourceModel);
            return;
        }
        if (continueBadge != null)
        {
            continueBadge.gameObject.SetActive(true);
        }
        Transform newBadge = button.transform.Find("NewBadge");
        if (newBadge != null)
        {
            newBadge.gameObject.SetActive(false);
        }
    }

    // RVA 0x23097EC
    private bool IsInProgressOnDisk(string modelName)
    {
        string path = Path.Combine(Application.persistentDataPath, modelName + ".json");
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            if (json.Length > 1)
            {
                p_model_info info = new p_model_info();
                JsonUtility.FromJsonOverwrite(json, info);
                if (info.myitems != null && info.myitems.Count != 0)
                {
                    int colored = 0;
                    Color clean = cam3dmanager.me.clean_model_color;
                    for (int index = 0; index < info.myitems.Count; index++)
                    {
                        p_model_info.modelitem item = info.myitems[index];
                        float dr = item.color.r - clean.r;
                        float dg = item.color.g - clean.g;
                        float db = item.color.b - clean.b;
                        float da = item.color.a - clean.a;
                        if (dr * dr + dg * dg + db * db + da * da >= 9.999999e-11f)
                        {
                            colored++;
                        }
                    }
                    return colored >= 1 && (float)colored <= (float)info.myitems.Count * 0.8f;
                }
            }
        }
        return false;
    }

    // RVA 0x2309A30
    private bool TryResolveContinue(out int cf, out int cm)
    {
        cf = -1;
        cm = -1;
        if (scene_container.me != null)
        {
            scene_container.InProgress[] ip = scene_container.me.inProgress;
            if (ip != null && modellib != null)
            {
                for (int i = 0; i < ip.Length; i++)
                {
                    if (modellib.FindModelByName(ip[i].folderName, ip[i].modelName, out int folderIdx, out int modelIdx)
                        && IsInProgressOnDisk(ip[i].modelName))
                    {
                        cf = folderIdx;
                        cm = modelIdx;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // RVA 0x2309BA8
    private void UpdateFolderTransition()
    {
        if (!is_transitioning)
        {
            return;
        }
        float t = (Time.time - transition_start_time) / (1f / folder_transition_speed);
        folder_transition_progress = Mathf.Clamp01(t);
        float eval = folder_transition_curve.Evaluate(folder_transition_progress);
        UpdateFolderColors(eval);
        if (folder_transition_progress >= 1f)
        {
            CompleteFolderTransition();
        }
    }

    // RVA 0x2309C38
    private void UpdateFolderColors(float progress)
    {
        if (placedbuttons_folders == null || placedbuttons_folders.Count == 0)
        {
            return;
        }
        Color gray737 = cam3dmanager.FromHex("737373");
        Color grayAAA = cam3dmanager.FromHex("AAAAAA");
        float t = Mathf.Clamp01(progress);
        for (int index = 0; index < placedbuttons_folders.Count; index++)
        {
            Color c;
            if (index == previous_folder)
            {
                c = Color.Lerp(grayAAA, gray737, t);
            }
            else if (index == target_folder)
            {
                c = Color.Lerp(gray737, grayAAA, t);
            }
            else
            {
                c = gray737;
            }
            placedbuttons_folders[index].GetComponent<TextMeshProUGUI>().color = c;
        }
    }

    // RVA 0x2309E24
    private void CompleteFolderTransition()
    {
        active_folder = target_folder;
        folder_transition_progress = 1f;
        defer_button_recreation = false;
        is_transitioning = false;
        if (placedbuttons_folders == null)
        {
            return;
        }
        for (int index = 0; index < placedbuttons_folders.Count; index++)
        {
            TextMeshProUGUI txt = placedbuttons_folders[index].GetComponent<TextMeshProUGUI>();
            // ? the active label is set to #737373 here, but UpdateFolderColors fades the entering folder toward #AAAAAA (apparent inversion)
            Color c = cam3dmanager.FromHex((index == active_folder) ? "737373" : "AAAAAA");
            txt.color = c;
        }
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        placedbuttons = placedbuttons_transition ?? new List<GameObject>();
        placedbuttons_transition = null;
        buttonsfilled = true;
        updateanims = Time.time + 2f;
        updateanims_folders = Time.time + 0.5f;
        Debug.Log(string.Format("Transition completed. Active folder: {0}", active_folder));
    }

    // RVA 0x230A1E0
    private float GetCurrentDisplayFolder()
    {
        if (!is_transitioning)
        {
            return active_folder;
        }
        float eval = folder_transition_curve.Evaluate(folder_transition_progress);
        return Mathf.Lerp(previous_folder, target_folder, eval);
    }

    // RVA 0x230A250
    private void UpdateModelButtonsPositions(float offset, int button_in_row_now_index)
    {
        if (placedbuttons == null)
        {
            return;
        }
        // Smooth-follow the live model buttons toward their laid-out target positions.
        for (int i = 0; i < placedbuttons.Count; i++)
        {
            Vector3 scale = (feel_tablet.wearetablet ? (Vector3.one * 2f) : Vector3.one);
            placedbuttons[i].transform.localScale = scale;

            Vector3 transOffset = Vector3.zero;
            if (is_transitioning)
            {
                float eval = folder_transition_curve.Evaluate(folder_transition_progress);
                transOffset = Vector3.right * (nowdir * (float)(-Screen.width) * eval);
            }

            bool isDescription = placedbuttons[i].GetComponent<description_block>() != null;
            float x;
            float off;
            if (isDescription)
            {
                x = (float)Screen.width / 2f;
                off = offset - 0.4f;
            }
            else
            {
                x = 1f / button_in_row_count * Screen.width * (button_in_row_now_index - 1) + 0.5f / button_in_row_count * Screen.width;
                off = offset;
            }

            Vector3 target = Vector3.right * (x + scroll_x_2)
                + Vector3.up * ((float)Screen.height * screen_up_limit - off * b_hei * screen_rescale - scroll)
                + transOffset;
            Transform tr = placedbuttons[i].transform;
            // ? the "from" vector is the live transform.position (read then dropped by the decompiler); smooth-follow at deltaTime*20
            tr.position = Vector3.Lerp(tr.position, target, Mathf.Clamp01(Time.deltaTime * 20f));

            button_in_row_now_index++;
            if (button_in_row_now_index > button_in_row_count)
            {
                ads_element ad = placedbuttons[i].GetComponent<ads_element>();
                if (ad == null && i > 0)
                {
                    ad = placedbuttons[i - 1].GetComponent<ads_element>();
                }
                offset += ((ad != null) ? ad.rows : 1f);
                button_in_row_now_index = 1;
            }
        }

        if (!is_transitioning || placedbuttons_transition == null)
        {
            return;
        }
        // Slide the incoming (transition) buttons in from the other side.
        float toffset = 0f;
        int tcol = 1;
        for (int ti = 0; ti < placedbuttons_transition.Count; ti++)
        {
            float eval = folder_transition_curve.Evaluate(folder_transition_progress);
            Vector3 transOffset = Vector3.right * (nowdir * (float)Screen.width * (1f - eval));

            bool isDescription = placedbuttons_transition[ti].GetComponent<description_block>() != null;
            float x;
            float off;
            if (isDescription)
            {
                x = (float)Screen.width / 2f;
                off = toffset - 0.4f;
            }
            else
            {
                x = 1f / button_in_row_count * Screen.width * (tcol - 1) + 0.5f / button_in_row_count * Screen.width;
                off = toffset;
            }

            Vector3 target = Vector3.right * (x + scroll_x_2)
                + Vector3.up * ((float)Screen.height * screen_up_limit - off * b_hei * screen_rescale - scroll)
                + transOffset;
            Transform tr = placedbuttons_transition[ti].transform;
            // ? smooth-follow; "from" vector is the live transform.position (dropped by the decompiler)
            tr.position = Vector3.Lerp(tr.position, target, Mathf.Clamp01(Time.deltaTime * 20f));

            tcol++;
            if (tcol > button_in_row_count)
            {
                ads_element ad = placedbuttons_transition[ti].GetComponent<ads_element>();
                if (ad == null && ti > 0)
                {
                    ad = placedbuttons_transition[ti - 1].GetComponent<ads_element>();
                }
                toffset += ((ad != null) ? ad.rows : 1f);
                tcol = 1;
            }
        }
    }

    // RVA 0x230ACC0
    private void CalculateContentHeight()
    {
        if (placedbuttons == null)
        {
            return;
        }
        int col = 0;
        float offset = 0f;
        for (int index = 0; index < placedbuttons.Count; index++)
        {
            col++;
            if (col > button_in_row_count)
            {
                ads_element ad = placedbuttons[index].GetComponent<ads_element>();
                if (ad == null && index > 0)
                {
                    ad = placedbuttons[index - 1].GetComponent<ads_element>();
                }
                offset += ((ad != null) ? ad.rows : 1f);
                col = 1;
            }
        }
        float h = (offset + 1f) * b_hei * screen_rescale - screen_up_limit * Screen.height;
        heightscrll = ((h >= 0f) ? h : 0f);
    }

    // RVA 0x230AE70
    private void folderbutton_click(int setfolder, float delay = 0f) // delay is unused by the body
    {
        if (!is_transitioning && active_folder != setfolder)
        {
            StartFolderTransition(setfolder);
        }
    }

    // RVA 0x230AE8C
    private void remove_from_favorites(int setmodel, int setfolder)
    {
        if (Time.time < wemoving)
        {
            return;
        }
        if (TryGetNames(setfolder, setmodel, out string folderName, out string modelName))
        {
            scene_container.me.remove_to_favorites(folderName, modelName);
        }
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        buttonsfilled = false;
        makebuttons();
    }

    // RVA 0x230B068
    private void remove_from_gallerys(int setmodel, int setfolder) // setmodel/setfolder are unused; this only rebuilds the buttons
    {
        if (Time.time < wemoving)
        {
            return;
        }
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        buttonsfilled = false;
        makebuttons();
    }

    // RVA 0x230B1EC
    private void switch_favorites(int setmodel, int setfolder, Button me)
    {
        if (Time.time < wemoving || !TryGetNames(setfolder, setmodel, out string folderName, out string modelName))
        {
            return;
        }
        if (scene_container.me.check_in_favorites(folderName, modelName))
        {
            if (me != null)
            {
                me.GetComponent<Image>().color = unfavoritecol;
                scene_container.me.remove_to_favorites(folderName, modelName);
            }
        }
        else if (me != null)
        {
            me.GetComponent<Image>().color = favoritecol;
            scene_container.me.add_to_favorites(folderName, modelName);
        }
    }

    // RVA 0x230B378
    private void modelbutton_click(int setmodel, int setfolder, Button bself, string custommodel = "", bool isLockedPreview = false)
    {
        if (Time.time < wemoving)
        {
            return;
        }
        button_hold_detector hold = bself.GetComponent<button_hold_detector>();
        if (hold != null && Time.time - hold.heldstart > 0.5f)
        {
            // long-press rather than a tap: leftover developer log string
            Debug.Log(" if (Time.time - GetComponent<button_hold_detector>().heldstart > 0.5f)");
            return;
        }
        if (!isLockedPreview)
        {
            MarkModelSeen(setfolder, setmodel, bself);
        }
        cam3dmanager.me.is_locked_preview = isLockedPreview;
        GameObject[] onBack = null;
        if (return_to_screen != null)
        {
            onBack = new GameObject[1];
            onBack[0] = return_to_screen;
        }
        cam3dmanager.me.on_back_show = onBack;
        cam3dmanager.me.on_back_hide = hide_on_back;
        bool allow = custommodel != "" || isLockedPreview;
        cam3dmanager.me.paint_allow_button.SetActive(allow);
        if (cam3dmanager.me.paint_allow_button_icon_normal != null)
        {
            cam3dmanager.me.paint_allow_button_icon_normal.SetActive(!isLockedPreview);
        }
        if (cam3dmanager.me.paint_allow_button_icon_locked != null)
        {
            cam3dmanager.me.paint_allow_button_icon_locked.SetActive(isLockedPreview);
        }
        active_model = setmodel;
        if (cam3dmanager.me.active_model != null)
        {
            Object.DestroyImmediate(cam3dmanager.me.active_model);
        }
        Debug.Log(string.Format("setfolder = {0} setmodel = {1} fileis = {2}", setfolder, setmodel, custommodel));
        GameObject inst = Object.Instantiate(modellib.folders[setfolder].models[setmodel]);
        cam3dmanager.me.setscene(inst, setfolder, setmodel, custommodel, modellib.folders[setfolder].name);
        gameObject.SetActive(false);
    }

    // RVA 0x230B978
    public bool ui2_is_locked(int folder, int model)
    {
        GameObject go = modellib.folders[folder].models[model];
        p_model_info info = go.GetComponent<p_model_info>();
        if (scene_container.me != null && scene_container.me.purchased > 0)
        {
            return false;
        }
        if (info != null)
        {
            return !info.canbefree; // ? bool read at an ambiguous offset; semantically "not can-be-free"
        }
        return true;
    }

    // RVA 0x230BAE0
    private static void LockBadgeLook(Button locked)
    {
        Transform iconT = locked.transform.Find("icon");
        if (iconT != null)
        {
            return;
        }
        discover_home dh = Object.FindFirstObjectByType<discover_home>(FindObjectsInactive.Include);
        if (dh == null)
        {
            return;
        }
        Image img = locked.GetComponent<Image>();
        if (img == null)
        {
            return;
        }
        img.sprite = dh.disc;
        img.color = new Color(0.15686275f, 0.11764706f, 0.09803922f, 0.5f);
        img.preserveAspect = false;
        RectTransform rt = (RectTransform)locked.transform;
        RectTransform parent = (RectTransform)rt.parent;
        if (parent == null)
        {
            return;
        }
        rt.anchorMax = new Vector2(0f, 1f);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(28f, 28f);
        rt.localScale = Vector3.one;
        rt.anchoredPosition = new Vector2(parent.rect.width - 24f, -24f);
        GameObject iconGo = new GameObject("icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconGo.layer = locked.gameObject.layer;
        RectTransform iconRt = (RectTransform)iconGo.transform;
        iconRt.SetParent(rt, false);
        iconRt.anchorMax = new Vector2(0.5f, 0.5f);
        iconRt.anchorMin = new Vector2(0.5f, 0.5f);
        iconRt.sizeDelta = new Vector2(14f, 14f);
        Image iconImg = iconGo.GetComponent<Image>();
        if (iconImg != null)
        {
            iconImg.sprite = dh.icLock;
            iconImg.color = Color.white;
            iconImg.raycastTarget = false;
        }
    }

    // RVA 0x230C050
    public void ui2_open_model(int folder, int model, Button source)
    {
        bool isLockedPreview = ui2_is_locked(folder, model);
        modelbutton_click(model, folder, source, "", isLockedPreview);
    }

    // RVA 0x230C0D4
    public void ui2_load_preview(RawImage img, int folder, int model)
    {
        LoadTexture(img, folder, model, "", false, false);
    }

    // RVA 0x230C14C
    public void ui2_load_white_preview(RawImage img, int folder, int model)
    {
        p_model_info info = modellib.folders[folder].models[model].GetComponent<p_model_info>();
        bool pick = false;
        if (info != null && info.cameraSettings.useCustom)
        {
            pick = info.cameraSettings.HasPickCamera;
        }
        LoadTexture(img, folder, model, "", true, pick);
    }

    // RVA 0x230C288
    public bool ui2_continue(out int folder, out int model)
    {
        folder = -1;
        model = -1;
        if (scene_container.me != null)
        {
            scene_container.InProgress[] ip = scene_container.me.inProgress;
            if (ip != null && modellib != null)
            {
                for (int i = 0; i < ip.Length; i++)
                {
                    if (modellib.FindModelByName(ip[i].folderName, ip[i].modelName, out int folderIdx, out int modelIdx)
                        && IsInProgressOnDisk(ip[i].modelName))
                    {
                        folder = folderIdx;
                        model = modelIdx;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // RVA 0x230C28C
    public int ui2_gallery_refresh()
    {
        nowgalery = scene_container.get_gallery_list();
        nowgalery_folder = new int[nowgalery.Length];
        nowgalery_model = new int[nowgalery.Length];
        fill_modellib_for_filenames();
        return nowgalery.Length;
    }

    // RVA 0x230C74C
    public void ui2_gallery_item(int i, out int folder, out int model)
    {
        folder = Mathf.Clamp(nowgalery_folder[i], 0, modellib.folders.Length - 1);
        model = Mathf.Clamp(nowgalery_model[i], 0, modellib.folders[folder].models.Length - 1);
    }

    // RVA 0x230C800
    public void ui2_gallery_preview(RawImage img, int i)
    {
        ui2_gallery_item(i, out int folder, out int model);
        LoadTexture(img, folder, model, nowgalery[i], false, false);
    }

    // RVA 0x230C874
    public void ui2_gallery_open(int i, Button source)
    {
        ui2_gallery_item(i, out int folder, out int model);
        modelbutton_click(model, folder, source, nowgalery[i], false);
    }

    // RVA 0x230C8E0
    public void ui2_gallery_remove(int i)
    {
        if (i >= 0 && nowgalery != null && i < nowgalery.Length)
        {
            scene_container.me.remove_to_galery(nowgalery[i]);
        }
    }

    // RVA 0x230C968
    public void ui2_in_progress_remove(int f, int m)
    {
        if (!TryGetNames(f, m, out string folderName, out string modelName))
        {
            return;
        }
        scene_container.me.RemoveInProgress(folderName, modelName);
        string[] exts = new string[2] { ".json", ".png" };
        foreach (string ext in exts)
        {
            string path = Path.Combine(Application.persistentDataPath, modelName + ext);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        PlayerPrefs.DeleteKey("i2pct_" + modelName);
    }

    // RVA 0x230CB94
    public bool ui2_in_progress_on_disk(string modelName)
    {
        string path = Path.Combine(Application.persistentDataPath, modelName + ".json");
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            if (json.Length > 1)
            {
                p_model_info info = new p_model_info();
                JsonUtility.FromJsonOverwrite(json, info);
                if (info.myitems != null && info.myitems.Count != 0)
                {
                    int colored = 0;
                    Color clean = cam3dmanager.me.clean_model_color;
                    for (int index = 0; index < info.myitems.Count; index++)
                    {
                        p_model_info.modelitem item = info.myitems[index];
                        float dr = item.color.r - clean.r;
                        float dg = item.color.g - clean.g;
                        float db = item.color.b - clean.b;
                        float da = item.color.a - clean.a;
                        if (dr * dr + dg * dg + db * db + da * da >= 9.999999e-11f)
                        {
                            colored++;
                        }
                    }
                    return colored >= 1 && (float)colored <= (float)info.myitems.Count * 0.8f;
                }
            }
        }
        return false;
    }

    // RVA 0x23086E8
    private void LoadTexture(RawImage riex, int folder, int model, string overridefilename = "", bool white = false, bool pick = false)
    {
        string suffix = (favorites_menu || white) ? "_empt" : "";
        if (pick)
        {
            suffix = "_pick";
        }
        string modelName = modellib.folders[folder].models[model].name;
        string path = Application.persistentDataPath + "/" + modelName + suffix + ".png";
        string postfix = suffix;
        if (overridefilename != "")
        {
            path = Application.persistentDataPath + "/" + overridefilename + ".png";
            string[] split = overridefilename.Split(new string[] { "_gal" }, System.StringSplitOptions.None);
            postfix = "_gal" + split[1];
        }
        else if (suffix == "_empt" || suffix == "_pick")
        {
            string shipped = ShippedPreview(modelName, suffix);
            if (shipped != null)
            {
                path = shipped;
            }
        }
        if (!File.Exists(path))
        {
            PreviewGenRequest req = default(PreviewGenRequest);
            req.folder = folder;
            req.model = model;
            req.overridefilename = overridefilename;
            req.postfix = postfix;
            req.fpth = path;
            previewGenQueue.Enqueue(req);
            if (!previewGenRunning)
            {
                StartCoroutine(ProcessPreviewGenQueue());
            }
        }
        rawimage_async_load.Attach(riex, path);
    }

    // RVA 0x230CB98
    public static string ShippedPreview(string modelName, string postfix)
    {
        string path = Application.streamingAssetsPath + "/previews/" + modelName + postfix + ".jpg";
        if (!File.Exists(path))
        {
            return null;
        }
        return path;
    }

    // RVA 0x230CD84
    public void RenderWhitePreview(int folder, int model, string postfix)
    {
        string modelName = modellib.folders[folder].models[model].name;
        PreviewGenRequest req = default(PreviewGenRequest);
        req.overridefilename = "";
        req.folder = folder;
        req.model = model;
        req.postfix = postfix;
        req.fpth = Application.persistentDataPath + "/" + modelName + postfix + ".png";
        GeneratePreviewSafe(req);
    }

    // RVA 0x230D7E0
    public void RenderColoredPreview(int folder, int model, string overridefilename)
    {
        string nameForPath = ((overridefilename == "") ? modellib.folders[folder].models[model].name : overridefilename);
        string postfix = "";
        if (overridefilename != "")
        {
            string[] split = overridefilename.Split(new string[] { "_gal" }, System.StringSplitOptions.None);
            postfix = "_gal" + split[1];
        }
        PreviewGenRequest req = default(PreviewGenRequest);
        req.overridefilename = overridefilename;
        req.folder = folder;
        req.model = model;
        req.postfix = postfix;
        req.fpth = Application.persistentDataPath + "/" + nameForPath + ".png";
        GeneratePreviewSafe(req);
    }

    // RVA 0x230CD10 (iterator body is <ProcessPreviewGenQueue>d__139.MoveNext, RVA 0x232058C)
    private IEnumerator ProcessPreviewGenQueue()
    {
        previewGenRunning = true;
        while (true)
        {
            PreviewGenRequest req;
            do
            {
                if (previewGenQueue.Count < 1)
                {
                    previewGenRunning = false;
                    yield break;
                }
                req = previewGenQueue.Dequeue();
            }
            while (File.Exists(req.fpth));
            // ? waits while the screen is being touched; original indexes an InputControl (0x15) on Touchscreen.current, read here as the primary press
            while (Touchscreen.current != null && Touchscreen.current.press.isPressed)
            {
                yield return null;
            }
            GeneratePreviewSafe(req);
            yield return new WaitForSecondsRealtime(0.1f);
        }
    }

    // RVA 0x230CFD0
    private void GeneratePreviewSafe(PreviewGenRequest req)
    {
        GameObject previousActive = cam3dmanager.me.active_model;
        if (previousActive != null)
        {
            previousActive.SetActive(false);
        }
        // ? The method also snapshots cam3dmanager.GetCamPose(), scene_container.me.m_pal/u_pal,
        //   cam3dmanager.me.p_actionlist.ToArray() and pcation_active, then restores them after the
        //   render via an un-decompiled helper (FUN_01f6dd78); that capture/restore is not reconstructed.
        GameObject inst = Object.Instantiate(modellib.folders[req.folder].models[req.model]);
        cam3dmanager.me.active_model = inst;
        inst.transform.position = Vector3.zero;
        if (req.postfix != "_empt" && req.postfix != "_pick")
        {
            parameter_lerper[] lerpers = inst.GetComponentsInChildren<parameter_lerper>(true);
            foreach (parameter_lerper lerper in lerpers)
            {
                lerper.Init();
            }
            cam3dmanager.me.active_model.GetComponent<p_model_info>().loadinternalprogressdata(req.overridefilename);
        }
        cam3dmanager.me.overwritten_env = cam3dmanager.me.active_model.GetComponentInChildren<environtment_conteiner>();
        cam3dmanager.me.set_env(cam3dmanager.me.active_model.GetComponent<p_model_info>().skymode, true);
        ModelShadowCacher shadow = Object.FindFirstObjectByType<ModelShadowCacher>();
        if (shadow != null)
        {
            shadow.MakeSome();
        }
        cam3dmanager.me.take_Screenshot(req.postfix);
    }

    // RVA 0x230C344
    private void fill_modellib_for_filenames()
    {
        for (int f = 0; f < modellib.folders.Length; f++)
        {
            GameObject[] models = modellib.folders[f].models;
            for (int m = 0; m < models.Length; m++)
            {
                for (int g = 0; g < nowgalery.Length; g++)
                {
                    string modelName = models[m].name;
                    string[] parts = nowgalery[g].Split(new string[] { "_gal" }, System.StringSplitOptions.None);
                    if (modelName == parts[0])
                    {
                        Debug.Log(string.Format("{0} == {1} folder = {2} model = {3}", modelName, parts[0], f, m));
                        nowgalery_folder[g] = f;
                        nowgalery_model[g] = m;
                    }
                }
            }
        }
    }

    // RVA 0x230D9F8
    private bool check_if_model_done(int modelidx, int folderidx)
    {
        if (modelidx == 0)
        {
            return true;
        }
        string name = modellib.folders[folderidx].models[modelidx - 1].name;
        string path = Path.Combine(Application.persistentDataPath, name + ".json");
        if (!File.Exists(path))
        {
            return false;
        }
        string json = File.ReadAllText(path);
        if (json.Length <= 1)
        {
            return false;
        }
        Debug.Log("some file exist " + path);
        p_model_info info = new p_model_info();
        JsonUtility.FromJsonOverwrite(json, info);
        if (info.myitems != null)
        {
            int colored = 0;
            Color clean = cam3dmanager.me.clean_model_color;
            for (int index = 0; index < info.myitems.Count; index++)
            {
                p_model_info.modelitem item = info.myitems[index];
                float dr = item.color.r - clean.r;
                float dg = item.color.g - clean.g;
                float db = item.color.b - clean.b;
                float da = item.color.a - clean.a;
                if (dr * dr + dg * dg + db * db + da * da >= 9.999999e-11f)
                {
                    colored++;
                }
            }
            Debug.Log(string.Format("This is openable model?: {0}", info.myitems.Count));
            if ((float)colored <= (float)info.myitems.Count * 0.8f)
            {
                return false;
            }
            Debug.Log(string.Format("This is openable model: {0}", info.myitems.Count));
            return true;
        }
        return false;
    }

    // RVA 0x22FD37C
    // NOTE: This ~6,400-line method is the menu's button-grid builder. It was decompiled as
    // register-renamed, heavily inlined Vector3/Quaternion math across five view modes
    // (gallery / folders / models / recommendations / favorites). This reconstruction is faithful
    // to the control flow, the instantiations, the inlined onClick lambdas, the heart/locked/bremove
    // child handling, the button_hold_detector wiring, the list bookkeeping and the terminal state.
    // The exact per-axis grid-position arithmetic is summarized behind GridPosition(...) and marked
    // "// ?"; the unnamed layout helpers (FUN_0240f940/FUN_023fcb0c/FUN_0240f8fc) that jitter the
    // empty-slot / description-block transforms are not reconstructed.
    private void makebuttons()
    {
        if (defer_button_recreation)
        {
            return;
        }
        if (modellib == null)
        {
            return;
        }
        placedbuttons = new List<GameObject>();
        List<int> used = new List<int>();
        Random.InitState((int)System.DateTime.Now.Ticks);

        // ? reconstructs the inlined grid math: column position (0.25/0.75 of a cell), row via yoff,
        //   scaled by screen size / screen_up_limit / b_hei / screen_rescale, minus scroll.
        Vector3 GridPosition(int col, float yoff)
        {
            float cell = (col == 1) ? 0.25f : 0.75f;
            float x = Screen.width * cell;
            float y = Screen.height * screen_up_limit - yoff * b_hei * screen_rescale - scroll;
            return Vector3.right * x + Vector3.up * y;
        }

        // ? first button measures the cell; b_hei/b_wid/scrthres are derived from its RectTransform.rect
        void MeasureCell(GameObject ngo)
        {
            if (b_hei == 0f)
            {
                RectTransform rt = ngo.GetComponent<RectTransform>();
                Rect r = rt.rect;
                b_hei = r.height + r.height * b_hei_offset;
                b_wid = r.width + r.width * b_hei_offset;
                scrthres = b_hei * 0.5f;
                Debug.Log(b_hei);
            }
        }

        if (favorites_menu)
        {
            // ----- FAVORITES -----
            if (nothingmessage != null)
            {
                nothingmessage.SetActive(scene_container.me.favorites.Length == 0);
            }
            Debug.Log(scene_container.me.favorites.Length);
            int col = 1;
            float yoff = 0f;
            for (int i = 0; i < scene_container.me.favorites.Length; i++)
            {
                if (modellib == null || modellib.folders == null)
                {
                    break;
                }
                scene_container.Favorite fav = scene_container.me.favorites[i];
                int now_folder;
                int now_model;
                if (!modellib.FindModelByName(fav.folderName, fav.modelName, out now_folder, out now_model))
                {
                    continue;
                }
                GameObject ngo = Object.Instantiate(ModelButton, GridPosition(col, yoff), Quaternion.identity, button_conteiner);
                MeasureCell(ngo);
                ngo.transform.position = GridPosition(col, yoff);
                TextMeshProUGUI label = ngo.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    label.text = modellib.folders[now_folder].models[now_model].name;
                }
                LoadTexture(ngo.GetComponentInChildren<RawImage>(), now_folder, now_model, "", false, false);
                bool locked = scene_container.me.purchased < 1 && !modellib.folders[now_folder].models[now_model].GetComponent<p_model_info>().canbefree;
                // <makebuttons>b__0 / b__1
                ngo.GetComponent<Button>().onClick.AddListener(delegate
                {
                    modelbutton_click(now_model, now_folder, ngo.GetComponent<Button>(), "", locked);
                });
                button_hold_detector hold = ngo.GetComponent<button_hold_detector>();
                if (hold != null)
                {
                    hold.setmodel = now_model;
                    hold.setfolder = now_folder;
                    hold.setcustommodelidx = -1;
                    hold.remove_obj = confirm_remove;
                    hold.whatlibnow = "favorites";
                    hold.sayto = this;
                }
                Button[] allbtns = ngo.GetComponentsInChildren<Button>();
                for (int j = 0; j < allbtns.Length; j++)
                {
                    int tmp_dv = j;
                    if (allbtns[j].name == "heart frame")
                    {
                        bool isFav = IsFavoriteByIndex(now_folder, now_model);
                        allbtns[j].GetComponent<Image>().color = (isFav ? favoritecol : unfavoritecol);
                        // <makebuttons>b__2
                        allbtns[tmp_dv].onClick.AddListener(delegate
                        {
                            switch_favorites(now_model, now_folder, allbtns[tmp_dv]);
                        });
                    }
                    if (allbtns[j].name == "bremove")
                    {
                        allbtns[j].gameObject.SetActive(false);
                    }
                    if (allbtns[j].name == "locked")
                    {
                        allbtns[j].gameObject.SetActive(locked);
                    }
                }
                placedbuttons.Add(ngo);
                col++;
                if (col > button_in_row_count)
                {
                    yoff += 1f;
                    col = 1;
                }
            }
        }
        else if (gallery_menu)
        {
            // ----- GALLERY -----
            nowgalery = scene_container.get_gallery_list();
            nowgalery_folder = new int[nowgalery.Length];
            nowgalery_model = new int[nowgalery.Length];
            fill_modellib_for_filenames();
            if (nothingmessage != null)
            {
                nothingmessage.SetActive(nowgalery.Length == 0);
            }
            int col = 1;
            float yoff = 0f;
            for (int i = 0; i < nowgalery.Length; i++)
            {
                int now_folder = Mathf.Clamp(nowgalery_folder[i], 0, modellib.folders.Length - 1);
                int now_model = Mathf.Clamp(nowgalery_model[i], 0, modellib.folders[now_folder].models.Length - 1);
                string t_now_gallery = nowgalery[i];
                GameObject ngo = Object.Instantiate(ModelButton, GridPosition(col, yoff), Quaternion.identity, button_conteiner);
                MeasureCell(ngo);
                ngo.transform.position = GridPosition(col, yoff);
                TextMeshProUGUI label = ngo.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    label.text = modellib.folders[now_folder].models[now_model].name;
                }
                LoadTexture(ngo.GetComponentInChildren<RawImage>(), now_folder, now_model, t_now_gallery, false, false);
                Debug.Log(string.Format("{0} {1} {2}", now_model, now_folder, t_now_gallery));
                // <makebuttons>b__3
                ngo.GetComponent<Button>().onClick.AddListener(delegate
                {
                    modelbutton_click(now_model, now_folder, ngo.GetComponent<Button>(), t_now_gallery, false);
                });
                button_hold_detector hold = ngo.GetComponent<button_hold_detector>();
                if (hold != null)
                {
                    hold.setmodel = now_model;
                    hold.setfolder = now_folder;
                    hold.setcustommodelidx = i;
                    hold.remove_obj = confirm_remove;
                    hold.whatlibnow = "gallery";
                    hold.sayto = this;
                }
                Button[] allbtns = ngo.GetComponentsInChildren<Button>();
                for (int j = 0; j < allbtns.Length; j++)
                {
                    int tmp_dv = j;
                    if (allbtns[j].name == "heart frame")
                    {
                        bool isFav = IsFavoriteByIndex(now_folder, now_model);
                        allbtns[j].GetComponent<Image>().color = (isFav ? favoritecol : unfavoritecol);
                        // <makebuttons>b__4
                        allbtns[tmp_dv].onClick.AddListener(delegate
                        {
                            switch_favorites(now_model, now_folder, allbtns[tmp_dv]);
                        });
                    }
                    if (allbtns[j].name == "bremove")
                    {
                        allbtns[j].gameObject.SetActive(false);
                    }
                    if (allbtns[j].name == "locked")
                    {
                        bool locked = scene_container.me.purchased < 1 && !modellib.folders[now_folder].models[now_model].GetComponent<p_model_info>().canbefree;
                        allbtns[j].gameObject.SetActive(locked);
                    }
                }
                placedbuttons.Add(ngo);
                col++;
                if (col > button_in_row_count)
                {
                    yoff += 1f;
                    col = 1;
                }
            }
        }
        else if (recomendations_menu)
        {
            // ----- RECOMMENDATIONS -----
            int count = count_of_random_elements;
            if (was_purchased == 0 && !oneline_recomendationsmenu)
            {
                count += 2;
            }
            bool hasContinue = TryResolveContinue(out int continueFolder, out int continueModel);

            // Build a shuffled pool of the free (can-be-free) models when not purchased.
            List<(int, int)> freePool = new List<(int, int)>();
            if (was_purchased == 0)
            {
                for (int f = 0; f < modellib.folders.Length; f++)
                {
                    GameObject[] models = modellib.folders[f].models;
                    for (int m = 0; m < models.Length; m++)
                    {
                        if (models[m].GetComponent<p_model_info>().canbefree)
                        {
                            freePool.Add((f, m));
                        }
                    }
                }
                for (int k = freePool.Count - 1; k > 0; k--)
                {
                    int r = Random.Range(0, k + 1);
                    (int, int) tmp = freePool[k];
                    freePool[k] = freePool[r];
                    freePool[r] = tmp;
                }
            }

            for (int slot = 0; slot < count; slot++)
            {
                int now_folder;
                int now_model;
                if (hasContinue && slot == 0)
                {
                    now_model = continueModel;
                    now_folder = continueFolder;
                }
                else
                {
                    now_folder = Random.Range(0, modellib.folders.Length - 1);
                    now_model = Random.Range(0, modellib.folders[now_folder].models.Length - 1);
                    // prefer an unused free model for the first few slots
                    if (slot < 4 && was_purchased == 0)
                    {
                        foreach ((int, int) pair in freePool)
                        {
                            if (!used.Contains(pair.Item2 + modellib.folders.Length * pair.Item1))
                            {
                                now_folder = pair.Item1;
                                now_model = pair.Item2;
                                break;
                            }
                        }
                    }
                    // avoid duplicates (bounded retries)
                    for (int tries = 0x15; tries > 1 && used.Contains(now_model + now_folder * modellib.folders.Length); tries--)
                    {
                        now_folder = Random.Range(0, modellib.folders.Length - 1);
                        now_model = Random.Range(0, modellib.folders[now_folder].models.Length - 1);
                    }
                }
                used.Add(now_model + now_folder * modellib.folders.Length);

                int col = 1;
                float yoff = 0f;
                if (!oneline_recomendationsmenu)
                {
                    GameObject ngo = Object.Instantiate(ModelButton, GridPosition(col, yoff), Quaternion.identity, button_conteiner);
                    ApplyContinueBadge(ngo, hasContinue && slot == 0, modellib.folders[now_folder].models[now_model]);
                    MeasureCell(ngo);
                    ngo.transform.position = GridPosition(col, yoff);
                    ngo.GetComponentInChildren<TextMeshProUGUI>().text = modellib.folders[now_folder].models[now_model].name;
                    LoadTexture(ngo.GetComponentInChildren<RawImage>(), now_folder, now_model, "", false, false);
                    bool locked = scene_container.me.purchased < 1 && !modellib.folders[now_folder].models[now_model].GetComponent<p_model_info>().canbefree;
                    // <makebuttons>b__7 / b__8
                    ngo.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        modelbutton_click(now_model, now_folder, ngo.GetComponent<Button>(), "", locked);
                    });
                    Button[] allbtns = ngo.GetComponentsInChildren<Button>();
                    for (int j = 0; j < allbtns.Length; j++)
                    {
                        int tmp_dv = j;
                        if (allbtns[j].name == "heart frame")
                        {
                            bool isFav = IsFavoriteByIndex(now_folder, now_model);
                            allbtns[j].GetComponent<Image>().color = (isFav ? favoritecol : unfavoritecol);
                            // <makebuttons>b__9
                            allbtns[tmp_dv].onClick.AddListener(delegate
                            {
                                switch_favorites(now_model, now_folder, allbtns[tmp_dv]);
                            });
                        }
                        if (allbtns[j].name == "locked")
                        {
                            allbtns[j].gameObject.SetActive(locked);
                        }
                        // ? ad-element child buttons on the recommendation card wire to the show* handlers:
                        //   "btn_go_To_Folder"/"btn_go_To_Folder_some" -> showcoloringmenu(ResolveAdTargetFolder(ngo)/folder)  (<>c__DisplayClass146_8..15 b__12/13/16/17/20/21/24/25)
                        //   "btn_start" -> showbuymenu  (b__146_10/14/18/22), "btn_to_read_more" -> showreadmenu (b__146_11/15/19/23), challenge -> showchallengemenu (b__146_28)
                        if (allbtns[j].name == "btn_go_To_Folder" || allbtns[j].name == "btn_go_To_Folder_some")
                        {
                            int adTarget = ResolveAdTargetFolder(ngo);
                            allbtns[tmp_dv].onClick.AddListener(delegate
                            {
                                showcoloringmenu(adTarget);
                            });
                        }
                        if (allbtns[j].name == "btn_start")
                        {
                            allbtns[tmp_dv].onClick.AddListener(delegate
                            {
                                showbuymenu();
                            });
                        }
                        if (allbtns[j].name == "btn_to_read_more")
                        {
                            allbtns[tmp_dv].onClick.AddListener(delegate
                            {
                                showreadmenu();
                            });
                        }
                    }
                    placedbuttons.Add(ngo);
                    col++;
                    if (col > button_in_row_count)
                    {
                        yoff += 1f;
                        col = 1;
                    }
                    was_purchased = scene_container.me.purchased;
                }
                else if (oneline_recomendationsmenu_elements != null && slot < oneline_recomendationsmenu_elements.Length)
                {
                    // the placed elements are only the places in the row; each card is made here and put into its place
                    Transform place = oneline_recomendationsmenu_elements[slot].transform;
                    GameObject ngo = Object.Instantiate(ModelButton, place.position, Quaternion.identity, place);
                    ApplyContinueBadge(ngo, hasContinue && slot == 0, modellib.folders[now_folder].models[now_model]);
                    LoadTexture(ngo.GetComponentInChildren<RawImage>(), now_folder, now_model, "", false, false);
                    bool locked = scene_container.me.purchased < 1 && !modellib.folders[now_folder].models[now_model].GetComponent<p_model_info>().canbefree;
                    // <makebuttons>b__5 / b__6
                    ngo.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        modelbutton_click(now_model, now_folder, ngo.GetComponent<Button>(), "", locked);
                    });
                    foreach (Button button in ngo.GetComponentsInChildren<Button>())
                    {
                        if (button.name == "heart frame")
                        {
                            button.gameObject.SetActive(false);
                        }
                        else if (button.name == "locked")
                        {
                            button.gameObject.SetActive(locked);
                            if (locked)
                            {
                                LockBadgeLook(button);
                            }
                        }
                    }
                    placedbuttons.Add(ngo);
                }
            }
        }
        else if (challenge_menu)
        {
            // ----- CHALLENGE -----
            // find the folder named "Challenge" and show its models (then fall through to the models path)
            for (int f = 0; f < modellib.folders.Length; f++)
            {
                if (modellib.folders[f].name == "Challenge")
                {
                    active_folder = f;
                    break;
                }
            }
            BuildFolderOrModelButtons();
        }
        else
        {
            BuildFolderOrModelButtons();
        }

        buttonsfilled = true;
        donefolders = true;
        settedup = true;
        was_active_folder = active_folder;
        updateanims = Time.time + 1f;

        // ----- folders overview vs. models of the active folder -----
        void BuildFolderOrModelButtons()
        {
            if (!donefolders)
            {
                // FOLDERS overview
                placedbuttons_folders = new List<GameObject>();
                float yoff = 0f;
                for (int f = 0; f < modellib.folders.Length; f++)
                {
                    // the "Challenge" folder is hidden unless in challenge mode
                    if (!challenge_menu && modellib.folders[f].name == "Challenge")
                    {
                        continue;
                    }
                    int nbi = f;
                    // ? folder buttons are laid along folder_conteiner using its RectTransform width (130px steps)
                    Vector3 pos = folder_conteiner.position + Vector3.right * ((float)nbi * 130f - 130f);
                    GameObject fb = Object.Instantiate(FolderButton, pos, Quaternion.identity, folder_conteiner);
                    fb.GetComponentInChildren<TextMeshProUGUI>().text = modellib.folders[f].name;
                    // <makebuttons>b__26
                    fb.GetComponentInChildren<Button>().onClick.AddListener(delegate
                    {
                        folderbutton_click(nbi, 0.1f);
                    });
                    Debug.Log(nbi);
                    fb.name = fb.name + nbi.ToString();
                    placedbuttons_folders.Add(fb);
                    yoff += 1f;
                }
                // colour the folder labels: active folder #737373, the rest #AAAAAA
                for (int idx = 0; idx < placedbuttons_folders.Count; idx++)
                {
                    TextMeshProUGUI txt = placedbuttons_folders[idx].GetComponent<TextMeshProUGUI>();
                    txt.color = cam3dmanager.FromHex((idx == active_folder) ? "737373" : "AAAAAA");
                }
            }
            // MODELS of the active folder
            int col = 1;
            float moff = 0f;
            GameObject[] models = modellib.folders[active_folder].models;
            for (int m = 0; m < models.Length; m++)
            {
                GameObject ngo = Object.Instantiate(ModelButton, GridPosition(col, moff), Quaternion.identity, button_conteiner);
                ApplyNewBadge(ngo, models[m]);
                MeasureCell(ngo);
                ngo.transform.position = GridPosition(col, moff);
                if (!challenge_menu)
                {
                    ngo.GetComponentInChildren<TextMeshProUGUI>().text = models[m].name;
                }
                else
                {
                    // challenge cards fill "model_name"/"model_description" text fields explicitly
                    foreach (TextMeshProUGUI t in ngo.GetComponentsInChildren<TextMeshProUGUI>())
                    {
                        p_model_info info = models[m].GetComponent<p_model_info>();
                        if (t.name == "model_name")
                        {
                            t.text = (info != null && !string.IsNullOrEmpty(info.p_name)) ? info.p_name : models[m].name;
                        }
                        else if (t.name == "model_description")
                        {
                            t.text = info.description;
                        }
                    }
                }
                int t_ii = m;
                LoadTexture(ngo.GetComponentInChildren<RawImage>(), active_folder, t_ii, "", false, false);
                bool locked = scene_container.me.purchased < 1 && !models[m].GetComponent<p_model_info>().canbefree;
                bool challengeDone = !challenge_menu || check_if_model_done(t_ii, active_folder);
                // <makebuttons>b__27/29/30/31 (modelbutton_click; locked / challenge-gated variants)
                ngo.GetComponent<Button>().onClick.AddListener(delegate
                {
                    modelbutton_click(t_ii, active_folder, ngo.GetComponent<Button>(), "", locked || !challengeDone);
                });
                Button[] allbtns = ngo.GetComponentsInChildren<Button>();
                for (int j = 0; j < allbtns.Length; j++)
                {
                    int tmp_dv = j;
                    if (allbtns[j].name == "heart frame")
                    {
                        bool isFav = IsFavoriteByIndex(active_folder, t_ii);
                        allbtns[j].GetComponent<Image>().color = (isFav ? favoritecol : unfavoritecol);
                        // <makebuttons>b__32
                        allbtns[tmp_dv].onClick.AddListener(delegate
                        {
                            switch_favorites(t_ii, active_folder, allbtns[tmp_dv]);
                        });
                    }
                    if (allbtns[j].name == "locked")
                    {
                        bool showLocked;
                        if (!challenge_menu)
                        {
                            showLocked = locked;
                        }
                        else
                        {
                            showLocked = (scene_container.me.purchased < 1 && !models[m].GetComponent<p_model_info>().canbefree) || !check_if_model_done(t_ii, active_folder);
                        }
                        allbtns[j].gameObject.SetActive(showLocked);
                    }
                }
                placedbuttons.Add(ngo);
                col++;
                if (col > button_in_row_count)
                {
                    moff += 1f;
                    col = 1;
                }
            }
            // trailing description / ad block for the folder (skipped in challenge mode)
            if (!challenge_menu)
            {
                if ((placedbuttons.Count & 1) != 0)
                {
                    placedbuttons.Add(Object.Instantiate(empty_slot, GridPosition(col, moff), Quaternion.identity, button_conteiner));
                }
                GameObject descr = Object.Instantiate(DescriptionButton, GridPosition(col, moff), Quaternion.identity, button_conteiner);
                ConfigureDescriptionBlock(descr, active_folder);
                placedbuttons.Add(descr);
                placedbuttons.Add(Object.Instantiate(empty_slot, GridPosition(col, moff), Quaternion.identity, button_conteiner));
            }
        }
    }

    // RVA 0x230DDD8
    private void display_menu_refresh()
    {
        if (modellib == null || !buttonsfilled)
        {
            return;
        }
        if (placedbuttons_folders != null && placedbuttons_folders.Count >= 1)
        {
            // folder strip present: scroll-arrow visibility, swipe-to-switch-folder, animate the folder labels
            float w = Screen.width;
            if (scroll_x_2 <= w * 0.03f * 0.33333f)
            {
                scrollcan_right.SetActive(false);
            }
            else if (active_folder - 1 >= 0)
            {
                scrollcan_right.SetActive(true);
            }
            if (scroll_x_2 >= w * 0.03f * -0.33333f)
            {
                scrollcan_left.SetActive(false);
            }
            else if (active_folder + 1 < placedbuttons_folders.Count)
            {
                scrollcan_left.SetActive(true);
            }
            if (Time.time > updateanims_folders && touchcount_all > 0 && scrollPriority == ScrollPriority.Horizontal && !is_transitioning && !swipe_detected)
            {
                if (scroll_x_2 > Screen.width * 0.03f)
                {
                    int target = active_folder - 1;
                    if (target >= 0)
                    {
                        StartFolderTransition(target);
                        scroll_x_2 = 0f;
                    }
                }
                if (scroll_x_2 < (float)Screen.width * -0.03f)
                {
                    int target = active_folder + 1;
                    if (target < placedbuttons_folders.Count)
                    {
                        StartFolderTransition(target);
                        scroll_x_2 = 0f;
                    }
                }
            }
            UpdateFolderTransition();
            float targetScrollX = GetCurrentDisplayFolder() * 130f * screen_rescale + screen_rescale * -60f;
            scroll_x += (targetScrollX - scroll_x) * Mathf.Clamp01(Time.deltaTime * 10f);
            scroll_x = Mathf.Clamp(scroll_x, screen_rescale * -60f, screen_rescale * (float)(placedbuttons_folders.Count * 130) * 0.75f);
            // ? smooth-follow each folder label toward its strip position (130px per folder, offset by scroll_x/scroll_x_2); reconstructed from inlined vector math
            for (int index = 0; index < placedbuttons_folders.Count; index++)
            {
                Transform t = placedbuttons_folders[index].transform;
                Vector3 basePos = folder_conteiner.position;
                float xTarget = screen_rescale * (index * 130) + screen_rescale * -130f - scroll_x + scroll_x_2;
                Vector3 target = new Vector3(basePos.x + xTarget, basePos.y, basePos.z);
                t.position = Vector3.Lerp(t.position, target, Mathf.Clamp01(Time.deltaTime * 20f));
            }
        }
        // horizontal scroll damping back to 0 while not touching, clamp, then reposition model buttons
        if (touchcount_all == 0)
        {
            scroll_x_2 += (0f - scroll_x_2) * Mathf.Clamp01(Time.deltaTime * 3f);
        }
        scroll_x_2 = Mathf.Clamp(scroll_x_2, (float)(-Screen.width) / 2f, (float)Screen.width / 2f);
        UpdateModelButtonsPositions(0f, 1);
        CalculateContentHeight();
    }

    // RVA 0x230E3DC
    private void Start()
    {
        scene_container.MigrateLegacySaveIfNeeded(modellib);
        if (scene_container.me != null)
        {
            scene_container.me.CleanupInvalidFavorites(modellib);
            scene_container.me.CleanupInProgress(modellib);
        }
        makebuttons();
    }

    // RVA 0x230E4B4
    private void OnEnable()
    {
        if (!buttonsfilled)
        {
            return;
        }
        if (is_transitioning || defer_button_recreation)
        {
            if (target_folder >= 0)
            {
                active_folder = target_folder;
            }
            List<GameObject> trans = placedbuttons_transition;
            defer_button_recreation = false;
            is_transitioning = false;
            if (trans != null)
            {
                foreach (GameObject o in trans)
                {
                    if (o != null)
                    {
                        Object.DestroyImmediate(o);
                    }
                }
                placedbuttons_transition = null;
            }
        }
        foreach (GameObject button in placedbuttons)
        {
            Object.DestroyImmediate(button);
        }
        buttonsfilled = false;
        makebuttons();
    }

    // RVA 0x230E740
    private void Update()
    {
        if (ui2Hosted)
        {
            return;
        }
        if (was_purchased != scene_container.me.purchased)
        {
            foreach (GameObject button in placedbuttons)
            {
                Object.DestroyImmediate(button);
            }
            buttonsfilled = false;
            makebuttons();
        }
        was_purchased = scene_container.me.purchased;
        screen_rescale = (float)Screen.currentResolution.width / initial_resolution;
        screen_up_limit = (feel_tablet.wearetablet ? screen_up_limit_tablet : screen_up_limit_phone);
        if (oneline_recomendationsmenu || cam3dmanager.me == null)
        {
            return;
        }
        if (cam3dmanager.me.screenshots_are_dirty > Time.time)
        {
            foreach (GameObject button in placedbuttons)
            {
                Object.DestroyImmediate(button);
            }
            buttonsfilled = false;
            makebuttons();
            cam3dmanager.me.screenshots_are_dirty = 0f;
        }
        // scan the active touches: touchcount_all counts fingers that are down or were just released
        touchcount_all = 0;
        int ti = 0;
        foreach (var t in Touchscreen.current.touches)
        {
            // ? the decompile reads an InputControl<float> on the touch; mapped to the touch pressure
            float pressure = t.pressure.value;
            if (pressure <= 0f)
            {
                if (touches[ti])
                {
                    touchcount_all++;
                    touches[ti] = false;
                }
            }
            else
            {
                touches[ti] = true;
                touchcount_all++;
            }
            ti++;
        }
        float maxScroll = b_hei * 1.5f;
        if (touchcount_all < 1)
        {
            // inertia + elastic bounce when nothing is touching
            if (Mathf.Abs(vertical_velocity) > 0.1f)
            {
                scroll += vertical_velocity * Time.deltaTime;
                vertical_velocity += (0f - vertical_velocity) * Mathf.Clamp01(vertical_damping * Time.deltaTime);
            }
            else
            {
                vertical_velocity = 0f;
            }
            if (Mathf.Abs(horizontal_velocity) > 0.1f)
            {
                scroll_x_2 += horizontal_velocity * Time.deltaTime;
                horizontal_velocity += (0f - horizontal_velocity) * Mathf.Clamp01(horizontal_damping * Time.deltaTime);
            }
            else
            {
                horizontal_velocity = 0f;
            }
            scrollPriority = ScrollPriority.None;
            // ? elastic bounce of `scroll` back into [-heightscrll, 0]; reconstructed from inlined damping math
            if (scroll > maxScroll)
            {
                vertical_velocity = 0f;
                scroll += (0f - scroll) * Mathf.Clamp01(vertical_damping * Time.deltaTime * 5f);
            }
            else if (scroll > 0f)
            {
                scroll += (0f - scroll) * Mathf.Clamp01(vertical_damping * Time.deltaTime * 2f);
            }
            else
            {
                float lower = 0f - heightscrll;
                if (scroll < lower - maxScroll)
                {
                    vertical_velocity = 0f;
                    scroll += (lower - scroll) * Mathf.Clamp01(vertical_damping * Time.deltaTime * 5f);
                }
                else if (scroll < lower)
                {
                    scroll += (lower - scroll) * Mathf.Clamp01(vertical_damping * Time.deltaTime * 2f);
                }
            }
        }
        else
        {
            UpdateTouch();
        }
        scroll = Mathf.Clamp(scroll, 0f - heightscrll - maxScroll, maxScroll);
        scrollcan_up.SetActive(heightscrll > 0f && scroll < 0f - scrthres);
        display_menu_refresh();
        was_active_folder = active_folder;
    }

    // RVA 0x230EEFC
    private void UpdateTouch()
    {
        if (!gameObject.activeInHierarchy)
        {
            return;
        }
        if (Touchscreen.current == null || Touchscreen.current.touches.Count == 0)
        {
            return;
        }
        // ? the decompile reads control offsets on touches[0]; mapped to phase/position/delta/startPosition
        var touch = Touchscreen.current.primaryTouch;
        if (touch.phase.value == UnityEngine.InputSystem.TouchPhase.Began)
        {
            scrollPriority = ScrollPriority.None;
            vertical_velocity = 0f;
            horizontal_velocity = 0f;
            swipe_start_position = touch.position.value;
            swipe_start_time = Time.time;
            is_potential_swipe = true;
            swipe_detected = false;
        }
        if (touch.phase.value == UnityEngine.InputSystem.TouchPhase.Moved)
        {
            Vector2 delta = touch.delta.value;
            Vector2 pos = touch.position.value;
            if (is_potential_swipe && !swipe_detected && !disable_horizontal_swipe)
            {
                CheckForSwipe(pos, delta);
            }
            if (scrollPriority == ScrollPriority.None && Mathf.Sqrt(delta.x * delta.x + delta.y * delta.y) > 1f && !swipe_detected)
            {
                scrollPriority = ((Mathf.Abs(delta.x) <= Mathf.Abs(delta.y) || disable_horizontal_swipe) ? ScrollPriority.Vertical : ScrollPriority.Horizontal);
            }
            if (!swipe_detected)
            {
                if (scrollPriority == ScrollPriority.Horizontal)
                {
                    if (placedbuttons_folders != null && placedbuttons_folders.Count > 0)
                    {
                        scroll_x_2 += delta.x * horizontal_sensitivity;
                        horizontal_velocity = delta.x / Time.deltaTime * horizontal_sensitivity;
                    }
                }
                else if (scrollPriority == ScrollPriority.Vertical)
                {
                    float mult = ((scroll <= 0f || delta.y <= 0f) ? 1f : 0.25f);
                    scroll -= mult * delta.y * vertical_sensitivity;
                    scroll = Mathf.Clamp(scroll, 0f - heightscrll - b_hei * 1.5f, b_hei * 1.5f);
                    vertical_velocity = 0f - delta.y / Time.deltaTime * vertical_sensitivity;
                }
            }
            Vector2 dragOffset = touch.startPosition.value - touch.position.value;
            if (swipe_threshold * screen_rescale < dragOffset.magnitude)
            {
                wemoving = Time.time + 0.3f;
            }
        }
        if (touch.phase.value == UnityEngine.InputSystem.TouchPhase.Ended)
        {
            is_potential_swipe = false;
            swipe_detected = false;
        }
    }

    // RVA 0x230F464
    private void CheckForSwipe(Vector2 current_position, Vector2 delta) // delta is unused by the body
    {
        float elapsed = Time.time - swipe_start_time;
        if (elapsed <= swipe_time_limit)
        {
            float dx = current_position.x - swipe_start_position.x;
            float dy = current_position.y - swipe_start_position.y;
            if (Mathf.Abs(dx) <= Mathf.Abs(dy))
            {
                return;
            }
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist < swipe_threshold)
            {
                return;
            }
            if (dist / elapsed < swipe_velocity_threshold)
            {
                return;
            }
            int swipe_direction = ((dx > 0f) ? 1 : (-1));
            ProcessSwipe(swipe_direction);
            swipe_detected = true;
        }
        is_potential_swipe = false;
    }

    // RVA 0x230F568
    private void ProcessSwipe(int swipe_direction)
    {
        if (is_transitioning || placedbuttons_folders == null || placedbuttons_folders.Count <= 1)
        {
            return;
        }
        int newFolder;
        if (swipe_direction < 1)
        {
            newFolder = active_folder + 1;
            if (newFolder >= placedbuttons_folders.Count)
            {
                return;
            }
        }
        else
        {
            newFolder = active_folder - 1;
            if (newFolder < 0)
            {
                return;
            }
        }
        StartFolderTransition(newFolder);
        scroll_x_2 = 0f;
        horizontal_velocity = 0f;
        string dir = ((swipe_direction < 1) ? "Left" : "Right");
        Debug.Log(string.Format("Swipe detected! Direction: {0}, Target folder: {1}", dir, newFolder));
    }

    // RVA 0x230F6B4
    public model_menu_manager_2()
    {
        active_folder = -1;
        active_model = -1;
        nowgalery_active_index = -1;
        was_active_folder = -1;
        button_in_row_count = 2;
        b_hei_offset = 0.05f;
        vertical = true;
        screen_up_limit = 0.53f;
        vertical_sensitivity = 1.5f;
        screen_up_limit_phone = 0.53f;
        screen_up_limit_tablet = 0.35f;
        scrthres = 10f;
        vertical_damping = 4f;
        horizontal_sensitivity = 0.25f;
        horizontal_damping = 75f;
        swipe_threshold = 15f;
        swipe_time_limit = 0.15f;
        swipe_velocity_threshold = 150f;
        touches = new bool[10];
        whatlibnow = "";
        folder_transition_speed = 2f;
        folder_transition_curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        count_of_random_elements = 6;
        nowdir = 1f;
        target_folder = -1;
        previous_folder = -1;
        previewGenQueue = new Queue<PreviewGenRequest>();
        // ? the decompiler mangled the Color returns; unfavoritecol = FromHex("FFFFFF"), favoritecol = FromHex("E89191")
        unfavoritecol = cam3dmanager.FromHex("FFFFFF");
        favoritecol = cam3dmanager.FromHex("E89191");
        screen_rescale = 1f;
        initial_resolution = 430f;
    }
}
