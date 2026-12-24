// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/scene_container.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// Note: despite the brief calling it a DI root, scene_container is the persistent game-state singleton
// (palettes, favorites, in-progress models, gallery, JSON save/load). It has no [Inject] members.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class scene_container : MonoBehaviour
{
    [Serializable]
    public struct Favorite
    {
        public string folderName;

        public string modelName;

        public int called;

        // RVA 0x2330BCC
        public Favorite(string folderName, string modelName)
        {
            this.folderName = folderName;
            this.modelName = modelName;
            called = 0;
        }
    }

    [Serializable]
    public struct InProgress
    {
        public string folderName;

        public string modelName;

        // RVA 0x23312AC
        public InProgress(string folderName, string modelName)
        {
            this.folderName = folderName;
            this.modelName = modelName;
        }
    }

    [Serializable]
    private class LegacyFavoriteDTO
    {
        public int folder;

        public int index;

        public int called;
    }

    [Serializable]
    private class LegacySceneDataDTO
    {
        public int lpres;

        public Pmaterial[] m_pal;

        public Pmaterial[] u_pal;

        public bool[] unlock_u_pal;

        public LegacyFavoriteDTO[] favorites;

        public Color[] resentcolors;

        public int active_material;

        public bool use1fingercontrol;

        public bool usePaletteAnimation;

        public int launched;
    }

    [Serializable]
    public struct Pmaterial
    {
        public Color color;

        public float metalness;

        public float gloss;

        public Color emission;

        public bool set;

        // RVA 0x232A8E4
        public Pmaterial(Color col, float metal, float glo, Color emiss, bool setted)
        {
            color = col;
            metalness = metal;
            gloss = glo;
            emission = emiss;
            set = setted;
        }
    }

    [Serializable]
    public struct Penvirontment
    {
        public string name;

        public Color color;

        public GameObject sobject;

        // RVA 0x2333BD4
        public Penvirontment(string name, Color col, GameObject obj)
        {
            color = col;
            sobject = obj;
            this.name = name;
        }
    }

    [Serializable]
    public struct imperfection
    {
        public string name;

        public Texture2D texture;

        public float metalness;

        public float gloss;

        // RVA 0x2333C10
        public imperfection(string name, Texture2D texture, float metalness, float gloss)
        {
            this.texture = texture;
            this.metalness = metalness;
            this.gloss = gloss;
            this.name = name;
        }
    }

    public int save_version = 2;

    public int lpres;

    public Pmaterial[] m_pal;

    public Pmaterial[] u_pal;

    public bool[] unlock_u_pal;

    public Favorite[] favorites;

    public InProgress[] inProgress;

    public Color[] resentcolors;

    public int active_material;

    public static scene_container me;

    public bool use1fingercontrol;

    public bool usePaletteAnimation = true;

    [NonSerialized]
    private Button[] pimages;

    [NonSerialized]
    public int purchased;

    public int launched;

    [NonSerialized]
    public static Pmaterial[] material_combined;

    [NonSerialized]
    public GameObject managed_color_palette_ui;

    [NonSerialized]
    public cam3dmanager mc3dm;

    private const int maxInProgress = 50;

    public const int UserPaletteSize = 6;

    private int lastid;

    private float lastpress;

    private float sayyo;

    public const string SaveFileV2 = "plum_scene_v2.json";

    public const string SaveFileV1 = "plum_scene.json";

    public const string SaveFileV1Legacy = "plum_scene.legacy.json";

    // RVA 0x23300F4
    public void SetPurchasedStatus(bool isSubscribed)
    {
        purchased = (isSubscribed ? 1 : 0);
    }

    // RVA 0x233010C
    public void set_purchased(bool what)
    {
        purchased = (what ? 1 : 0);
    }

    // RVA 0x2330124
    public void set_use1fingercontrol(bool what)
    {
        use1fingercontrol = what;
    }

    // RVA 0x233012C
    public void add_resentcolors(Color tostore)
    {
        Color value = new Color(tostore.r, tostore.g, tostore.b, 1f);
        if (!resentcolors.Contains(value))
        {
            List<Color> list = resentcolors.ToList();
            list.Add(value);
            while (list.Count > 7)
            {
                list.RemoveAt(0);
            }
            resentcolors = list.ToArray();
        }
        saveinternalprogressdata();
    }

    // RVA 0x23303C4
    public void add_to_galery(string filename)
    {
        // empty in this build
    }

    // RVA 0x23303C8
    public void remove_to_galery(string filename)
    {
        string[] files = Directory.GetFiles(Application.persistentDataPath);
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Contains(filename))
            {
                File.Delete(files[i]);
            }
        }
    }

    // RVA 0x2330494
    public bool check_in_galery(string filename)
    {
        string[] files = Directory.GetFiles(Application.persistentDataPath);
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Contains(filename))
            {
                return true;
            }
        }
        return false;
    }

    // RVA 0x2330560 (lambda <get_gallery_list>b__32_0 at RVA 0x2333CC8 inlined)
    public static string[] get_gallery_list()
    {
        string path = Application.persistentDataPath;
        string[] files = Directory.GetFiles(path, "*.json");
        string[] ordered = files.OrderByDescending(f => File.GetLastWriteTime(f)).ToArray();
        List<string> result = new List<string>();
        for (int i = 0; i < ordered.Length; i++)
        {
            string s = ordered[i];
            if (s.Contains("_gal"))
            {
                s = s.Replace(path, "").Replace(".json", "").Replace("\\", "").Replace("/", "");
                result.Add(s);
            }
        }
        // ? an empty foreach over result followed here; its body carried no work in this build
        return result.ToArray();
    }

    // RVA 0x23309A8
    public void add_to_favorites(string folderName, string modelName)
    {
        if (string.IsNullOrEmpty(modelName))
        {
            return;
        }
        if (favorites == null)
        {
            favorites = new Favorite[0];
        }
        for (int i = 0; i < favorites.Length; i++)
        {
            if (favorites[i].folderName == folderName && favorites[i].modelName == modelName)
            {
                return;
            }
        }
        List<Favorite> list = favorites.ToList();
        list.Add(new Favorite(folderName, modelName));
        favorites = list.ToArray();
        saveinternalprogressdata();
    }

    // RVA 0x2330C04
    public void remove_to_favorites(string folderName, string modelName)
    {
        if (favorites == null)
        {
            return;
        }
        for (int i = 0; i < favorites.Length; i++)
        {
            if (favorites[i].folderName == folderName && favorites[i].modelName == modelName)
            {
                List<Favorite> list = favorites.ToList();
                list.RemoveAt(i);
                favorites = list.ToArray();
                saveinternalprogressdata();
                return;
            }
        }
    }

    // RVA 0x2330D48
    public bool check_in_favorites(string folderName, string modelName)
    {
        if (favorites == null || string.IsNullOrEmpty(modelName))
        {
            return false;
        }
        for (int i = 0; i < favorites.Length; i++)
        {
            if (favorites[i].folderName == folderName && favorites[i].modelName == modelName)
            {
                return true;
            }
        }
        return false;
    }

    // RVA 0x2330E1C
    public void CleanupInvalidFavorites(pmodellibrary modellib)
    {
        if (modellib == null || modellib.folders == null || favorites == null)
        {
            return;
        }
        List<Favorite> kept = new List<Favorite>();
        for (int i = 0; i < favorites.Length; i++)
        {
            if (modellib.FindModelByName(favorites[i].folderName, favorites[i].modelName, out int _, out int _))
            {
                kept.Add(favorites[i]);
            }
        }
        if (kept.Count != favorites.Length)
        {
            favorites = kept.ToArray();
            saveinternalprogressdata();
        }
    }

    // RVA 0x2331058 (lambda <PromoteInProgress>b__0 at RVA 0x2333D94 inlined)
    public void PromoteInProgress(string folderName, string modelName)
    {
        if (string.IsNullOrEmpty(modelName))
        {
            return;
        }
        if (inProgress == null)
        {
            inProgress = new InProgress[0];
        }
        List<InProgress> list = inProgress.ToList();
        list.RemoveAll((InProgress x) => x.folderName == folderName && x.modelName == modelName);
        list.Insert(0, new InProgress(folderName, modelName));
        while (list.Count > maxInProgress)
        {
            list.RemoveAt(list.Count - 1);
        }
        inProgress = list.ToArray();
        saveinternalprogressdata();
    }

    // RVA 0x23312DC (lambda <RemoveInProgress>b__0 at RVA 0x2333DE4 inlined)
    public void RemoveInProgress(string folderName, string modelName)
    {
        if (inProgress == null)
        {
            return;
        }
        int before = inProgress.Length;
        inProgress = inProgress.Where((InProgress x) => !(x.folderName == folderName && x.modelName == modelName)).ToArray();
        if (inProgress.Length != before)
        {
            saveinternalprogressdata();
        }
    }

    // RVA 0x2331440
    public void CleanupInProgress(pmodellibrary modellib)
    {
        if (modellib == null || modellib.folders == null || inProgress == null)
        {
            return;
        }
        List<InProgress> kept = new List<InProgress>();
        for (int i = 0; i < inProgress.Length; i++)
        {
            if (modellib.FindModelByName(inProgress[i].folderName, inProgress[i].modelName, out int _, out int _))
            {
                kept.Add(inProgress[i]);
            }
        }
        if (kept.Count != inProgress.Length)
        {
            inProgress = kept.ToArray();
            saveinternalprogressdata();
        }
    }

    // RVA 0x2331650
    public static void EnsureUserPaletteSize()
    {
        if (me == null)
        {
            return;
        }
        if (me.u_pal == null)
        {
            me.u_pal = new Pmaterial[0];
        }
        if (me.u_pal.Length > 5)
        {
            return;
        }
        int oldLen = me.u_pal.Length;
        Array.Resize(ref me.u_pal, UserPaletteSize);
        for (int i = oldLen; i < UserPaletteSize; i++)
        {
            me.u_pal[i].color = Color.white;
            me.u_pal[i].metalness = 0f;
            me.u_pal[i].gloss = 0f;
            me.u_pal[i].emission = new Color(0f, 0f, 0f, 1f);
        }
    }

    // RVA 0x23317D4 (reverse of update_all_colors_from_palettes: material_combined -> u_pal/m_pal)
    public static void sync_mtl_lib()
    {
        EnsureUserPaletteSize();
        if (me == null)
        {
            return;
        }
        for (int i = 0; i < me.u_pal.Length && i + 6 < material_combined.Length; i++)
        {
            me.u_pal[i] = material_combined[i + 6];
        }
        for (int j = 0; j < me.m_pal.Length && j < material_combined.Length; j++)
        {
            me.m_pal[j] = material_combined[j];
        }
    }

    // RVA 0x233192C
    public void resetcolors_u_pal()
    {
        for (int i = 6; i < 12; i++)
        {
            material_combined[i].color = Color.white;
            material_combined[i].metalness = 0f;
            material_combined[i].gloss = 0f;
            material_combined[i].emission = new Color(0f, 0f, 0f, 1f);
        }
        update_managed_color_palette_ui();
    }

    // RVA 0x232490C
    public void update_all_colors_from_palettes()
    {
        EnsureUserPaletteSize();
        for (int i = 0; i < 6 && i < m_pal.Length && i < material_combined.Length; i++)
        {
            material_combined[i] = m_pal[i];
        }
        for (int j = 0; j < 6 && j < u_pal.Length && j + 6 < material_combined.Length; j++)
        {
            material_combined[j + 6] = u_pal[j];
        }
    }

    // RVA 0x233204C
    public void update_user_color_from_palette()
    {
        EnsureUserPaletteSize();
        for (int i = 0; i < 6 && i < u_pal.Length && i + 6 < material_combined.Length; i++)
        {
            material_combined[i + 6] = u_pal[i];
        }
        update_managed_color_palette_ui();
    }

    // RVA 0x23274E4
    public void update_manual_color_from_palette()
    {
        for (int i = 0; i < 6 && i < m_pal.Length && i < material_combined.Length; i++)
        {
            material_combined[i] = m_pal[i];
        }
        update_managed_color_palette_ui();
    }

    // RVA 0x2332270
    private void Start()
    {
        checkpresistantdata();
        me = this;
        mc3dm = GetComponent<cam3dmanager>();
        EnsureUserPaletteSize();
        material_combined = new Pmaterial[12];
        for (int i = 0; i < 6 && i < m_pal.Length && i < material_combined.Length; i++)
        {
            material_combined[i] = m_pal[i];
        }
        for (int j = 0; j < 6 && j < u_pal.Length && j + 6 < material_combined.Length; j++)
        {
            material_combined[j + 6] = u_pal[j];
        }
        // ? result discarded in this build (leftover serialization call)
        JsonUtility.ToJson(me);
        managed_color_palette_ui = GameObject.Find("managed_color_palette");
        update_managed_color_palette_ui();
        loadinternalprogressdata();
        if (IAPManager.Instance != null)
        {
            purchased = (IAPManager.Instance.IsSubscribed() ? 1 : 0);
        }
        launched++;
        saveinternalprogressdata();
        if (RateUsManager.Instance != null)
        {
            RateUsManager.Instance.TryShowOnLaunch(launched);
        }
        if (FreeModelsOfferManager.Instance != null)
        {
            FreeModelsOfferManager.Instance.TryShowOnLaunch();
        }
    }

    // RVA 0x2332A4C
    public void showhelp(bool what)
    {
        GetComponent<cam3dmanager>().showhelp(what);
    }

    // RVA 0x2327700
    public void jumppaletteCustom(Image[] paletteui_elements)
    {
        if (managed_color_palette_ui == null || !usePaletteAnimation)
        {
            return;
        }
        for (int i = 0; i < paletteui_elements.Length; i++)
        {
            Image img = paletteui_elements[i];
            if (img != null && img.gameObject.activeInHierarchy)
            {
                cam3dmanager.me.tween_bouncescale_active(img.gameObject, 1.5f, (float)i * 0.02f, 0.1f);
            }
        }
    }

    // RVA 0x23279DC (lambda <jumppalette>b__51_0 at RVA 0x2333CD4 inlined)
    public void jumppalette(int phow)
    {
        if (managed_color_palette_ui == null || !usePaletteAnimation)
        {
            return;
        }
        Button[] buttons = managed_color_palette_ui.GetComponentsInChildren<Button>().Where((Button b) => b.name.Contains("color")).ToArray();
        for (int i = 0; i < buttons.Length; i++)
        {
            if ((phow == 0 && i < 6) || (phow == 1 && i > 5) || phow == 2)
            {
                cam3dmanager.me.tween_bouncescale_active(buttons[i].gameObject, 1.5f, (float)i * 0.02f, 0.1f);
            }
        }
    }

    // RVA 0x2331AD4 (lambda <update_managed_color_palette_ui>b__52_0 at RVA 0x2333D34 inlined)
    public void update_managed_color_palette_ui()
    {
        if (managed_color_palette_ui == null)
        {
            return;
        }
        if (pimages == null)
        {
            pimages = managed_color_palette_ui.GetComponentsInChildren<Button>().Where((Button b) => b.name.Contains("color")).ToArray();
        }
        for (int i = 0; i < pimages.Length; i++)
        {
            Image img = pimages[i].GetComponent<Image>();
            // ? the decompiler scrambled the set_color registers; the swatch colour is the combined material's colour plus emission
            img.color = material_combined[i].color + material_combined[i].emission;
            if (i == active_material && !cam3dmanager.me.pipetteOverride)
            {
                pimages[i].GetComponent<Image>().sprite = mc3dm.turnon;
            }
            else if (i < 6)
            {
                pimages[i].GetComponent<Image>().sprite = mc3dm.turnoff;
            }
            else if (material_combined[i].set)
            {
                pimages[i].GetComponent<Image>().sprite = mc3dm.turnoff;
            }
            else
            {
                pimages[i].GetComponent<Image>().sprite = mc3dm.notset;
            }
        }
        if (mc3dm.paletteSelectionRing != null)
        {
            if (active_material >= 0 && active_material < pimages.Length)
            {
                bool pip = cam3dmanager.me.pipetteOverride;
                mc3dm.paletteSelectionRing.SetActive(!pip);
                if (!pip)
                {
                    // ? ring position: the decompiler lost the exact vector; it tracks the active swatch's world position
                    mc3dm.paletteSelectionRing.transform.position = pimages[active_material].transform.position;
                }
            }
            else
            {
                mc3dm.paletteSelectionRing.SetActive(false);
            }
        }
        for (int j = 6; j < pimages.Length; j++)
        {
            Image img2 = pimages[j].GetComponent<Image>();
            if (!img2.enabled)
            {
                img2.enabled = true;
            }
        }
    }

    // RVA 0x2332AB4
    public void set_material_id(int id)
    {
        cam3dmanager.me.pipetteOverride = false;
        cam3dmanager.me.UpdatePipetteIndicator();
        bool firstTap;
        if (lastid != id || lastpress <= Time.time)
        {
            firstTap = true;
        }
        else
        {
            active_material = id;
            cam3dmanager.me.managedStrapon.SetActive(true);
            if (ColorHintPanel.Instance != null)
            {
                ColorHintPanel.Instance.MarkLearned();
            }
            firstTap = false;
        }
        lastid = id;
        lastpress = Time.time + 0.5f;
        if (id > 5 && !material_combined[id].set)
        {
            if (firstTap && ColorHintPanel.Instance != null)
            {
                ColorHintPanel.Instance.Show(cam3dmanager.me.MessageDisplayTime);
            }
            return;
        }
        active_material = id;
        update_managed_color_palette_ui();
        Color color = material_combined[active_material].color;
        cam3dmanager.ColorToHSV(color, out float h, out float s, out float v);
        cam3dmanager.me.user_color_r = h;
        cam3dmanager.me.user_color_g = s;
        cam3dmanager.me.user_color_b = v;
        cam3dmanager.me.set_visual_colors_of_color_setter();
        cam3dmanager.me.set_colors_of_all();
    }

    // RVA 0x2332DDC
    public void cycle_lpreset()
    {
        int[] presets = new int[3] { 0, 1, 2 };
        lpres = presets[mc3dm.active_env_preset];
        if (mc3dm.active_model != null)
        {
            mc3dm.active_model.GetComponent<p_model_info>().skymode = lpres;
        }
        mc3dm.set_env(lpres, false);
    }

    // RVA 0x2332EF8
    private void Update()
    {
        if (sayyo < Time.time)
        {
            sayyo = Time.time + 1f;
            update_managed_color_palette_ui();
        }
    }

    // RVA 0x2332944
    public static void loadinternalprogressdata()
    {
        string path = Path.Combine(Application.persistentDataPath, SaveFileV2);
        if (File.Exists(path))
        {
            string text = File.ReadAllText(path);
            if (text.Length > 0)
            {
                JsonUtility.FromJsonOverwrite(text, me);
                EnsureUserPaletteSize();
            }
        }
    }

    // RVA 0x2332F48
    public static void MigrateLegacySaveIfNeeded(pmodellibrary modellib)
    {
        if (me == null)
        {
            return;
        }
        string v2 = Path.Combine(Application.persistentDataPath, SaveFileV2);
        if (File.Exists(v2))
        {
            return;
        }
        string v1 = Path.Combine(Application.persistentDataPath, SaveFileV1);
        if (!File.Exists(v1))
        {
            return;
        }
        if (modellib == null || modellib.folders == null)
        {
            Debug.LogWarning("[scene_container] MigrateLegacySaveIfNeeded skipped: modellib is null. Will retry next launch.");
            return;
        }
        string json = File.ReadAllText(v1);
        if (string.IsNullOrEmpty(json))
        {
            return;
        }
        LegacySceneDataDTO dto = JsonUtility.FromJson<LegacySceneDataDTO>(json);
        if (dto == null)
        {
            return;
        }
        me.lpres = dto.lpres;
        if (dto.m_pal != null && dto.m_pal.Length != 0)
        {
            me.m_pal = dto.m_pal;
        }
        if (dto.u_pal != null && dto.u_pal.Length != 0)
        {
            me.u_pal = dto.u_pal;
        }
        if (dto.unlock_u_pal != null)
        {
            me.unlock_u_pal = dto.unlock_u_pal;
        }
        if (dto.resentcolors != null)
        {
            me.resentcolors = dto.resentcolors;
        }
        me.active_material = dto.active_material;
        me.use1fingercontrol = dto.use1fingercontrol;
        me.usePaletteAnimation = dto.usePaletteAnimation;
        me.launched = dto.launched;
        List<Favorite> favs = new List<Favorite>();
        if (dto.favorites != null)
        {
            for (int i = 0; i < dto.favorites.Length; i++)
            {
                LegacyFavoriteDTO lf = dto.favorites[i];
                if (lf == null || lf.folder < 0 || modellib.folders == null || lf.folder >= modellib.folders.Length)
                {
                    continue;
                }
                pmodellibrary.pfolder folder = modellib.folders[lf.folder];
                if (folder == null || folder.models == null || lf.index < 0 || lf.index >= folder.models.Length)
                {
                    continue;
                }
                GameObject model = folder.models[lf.index];
                if (model != null)
                {
                    Favorite fav = new Favorite(folder.name, model.name);
                    fav.called = lf.called;
                    favs.Add(fav);
                }
            }
        }
        me.favorites = favs.ToArray();
        me.save_version = 2;
        if (material_combined != null)
        {
            me.update_all_colors_from_palettes();
        }
        WriteV2();
        ArchiveLegacySave(v1);
        Debug.Log(string.Format("[scene_container] Migrated {0} favorites from v1 to v2.", favs.Count));
    }

    // RVA 0x2333730
    private static void ArchiveLegacySave(string v1Path)
    {
        string legacyPath = Path.Combine(Application.persistentDataPath, SaveFileV1Legacy);
        File.Copy(v1Path, legacyPath, true);
        File.Delete(v1Path);
    }

    // RVA 0x23328BC
    public static void checkpresistantdata()
    {
        string[] files = Directory.GetFiles(Application.persistentDataPath);
        // ? the decompiled loop over the files has an empty body (any per-file work was stripped)
        for (int i = 0; i < files.Length; i++)
        {
        }
    }

    // RVA 0x23339B8
    public static void cleanpresistantdata([Optional] string mask)
    {
        string[] files = Directory.GetFiles(Application.persistentDataPath);
        for (int i = 0; i < files.Length; i++)
        {
            if (mask == "all" || files[i].Contains(mask))
            {
                File.Delete(files[i]);
            }
        }
        PlayerPrefs.DeleteKey("tutorial_completed");
        PlayerPrefs.DeleteKey("tutorial_dismiss_count");
        PlayerPrefs.DeleteKey("rateus_rated");
        PlayerPrefs.DeleteKey("rateus_dismiss_count");
        PlayerPrefs.Save();
        if (cam3dmanager.me != null)
        {
            cam3dmanager.me.showmessgae("Data cleared " + mask, -1f, false);
        }
    }

    // RVA 0x23302CC
    public static void saveinternalprogressdata()
    {
        string v1 = Path.Combine(Application.persistentDataPath, SaveFileV1);
        string v2 = Path.Combine(Application.persistentDataPath, SaveFileV2);
        if (!File.Exists(v2) && File.Exists(v1))
        {
            return;
        }
        WriteV2();
    }

    // RVA 0x2333630
    private static void WriteV2()
    {
        string path = Path.Combine(Application.persistentDataPath, SaveFileV2);
        string contents = JsonUtility.ToJson(me);
        if (contents.Length > 0)
        {
            File.WriteAllText(path, contents);
        }
    }
}
