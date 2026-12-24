// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/language_menu_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class language_menu_i2 : MonoBehaviour
{
    private class Fitted
    {
        public RectTransform rt;

        public Vector2 fitFor;

        public Dictionary<Transform, Vector3> sectionPos;

        // RVA 0x22E5A64
        public Fitted()
        {
        }
    }

    private class MenuFit : MonoBehaviour
    {
        public Fitted f;

        // RVA 0x22E6F58
        private void OnEnable()
        {
            if (f != null)
            {
                Fit(f);
            }
        }

        // RVA 0x22E6FC0
        private void Update()
        {
            if (f != null)
            {
                Fit(f);
            }
        }

        // RVA 0x22E7028
        public MenuFit()
        {
        }
    }

    public discover_home kit;

    private static readonly string[] Codes = new string[14]
    {
        "en", "es-MX", "pt-BR", "fr", "de", "sv", "nb", "fi", "ru", "uk", "zh-Hans", "ja", "ko", "ar"
    };

    private static readonly string[] Names = new string[14]
    {
        "English", "Español", "Português", "Français", "Deutsch", "Svenska", "Norsk", "Suomi",
        "Русский", "Українська", "简体中文", "日本語", "한국어", "العربية"
    };

    private static readonly string[] Chips = new string[14]
    {
        "EN", "ES", "PT", "FR", "DE", "SV", "NO", "FI", "RU", "UK", "ZH", "JA", "KO", "AR"
    };

    private RectTransform menu;

    private RectTransform list;

    // RVA 0x22E4A24
    private static void Fit(Fitted f)
    {
        RectTransform screenRoot = f.rt;
        if (screenRoot == null)
        {
            return;
        }
        if (f.fitFor != Vector2.zero && !discover_home.Resized(screenRoot, ref f.fitFor))
        {
            return;
        }
        RectTransform parent = (RectTransform)screenRoot.parent;
        float w = parent.rect.width;
        float h = parent.rect.height;
        f.fitFor = new Vector2(w, h);
        float scale = h / 932f;
        if (h <= 932f || w == 494.5f || (h > 932f && w < 494.5f))
        {
            scale = 1f;
        }
        if (f.sectionPos == null)
        {
            f.sectionPos = new Dictionary<Transform, Vector3>();
            foreach (Transform child in screenRoot)
            {
                // ? binary caches children whose exact class is not RectTransform; stored value is the child's localPosition
                //   (its y/z registers are aliased in the decompile with the scale/width temporaries)
                if (!(child is RectTransform))
                {
                    f.sectionPos[child] = child.localPosition;
                }
            }
        }
        float sectionOffsetX = 0f;
        if (h * 1.05f < w || scale > 1f)
        {
            scale = Mathf.Max(scale, 1f);
            float extraTop = discover_home.ExtraTop(parent, scale);
            screenRoot.anchorMax = new Vector2(0f, 1f);
            screenRoot.anchorMin = new Vector2(0f, 1f);
            screenRoot.pivot = new Vector2(0f, 1f);
            screenRoot.localScale = new Vector3(scale, scale, 1f);
            screenRoot.sizeDelta = new Vector2(w / scale, (h - extraTop) / scale);
            screenRoot.anchoredPosition = new Vector2(0f, 0f - extraTop);
            discover_home.TopFill(screenRoot, extraTop / scale);
            sectionOffsetX = (w / scale - 430f) * 0.5f;
        }
        else if (screenRoot.anchorMax != Vector2.one)
        {
            screenRoot.localScale = Vector3.one;
            screenRoot.anchorMin = Vector2.zero;
            screenRoot.anchorMax = Vector2.one;
            screenRoot.pivot = new Vector2(0f, 1f);
            screenRoot.offsetMax = Vector2.zero;
            screenRoot.offsetMin = Vector2.zero;
        }
        if (f.sectionPos != null)
        {
            foreach (KeyValuePair<Transform, Vector3> entry in f.sectionPos)
            {
                Transform child = entry.Key;
                if (child != null)
                {
                    Vector3 stored = entry.Value;
                    child.localPosition = new Vector3(sectionOffsetX + stored.x, stored.y, stored.z);
                }
            }
        }
    }

    // RVA 0x22E5308
    private void Start()
    {
        GameObject[] roots = gameObject.scene.GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in transforms)
            {
                if (t.name == "menu no-restart" && menu == null)
                {
                    menu = (RectTransform)t;
                }
                if (t.name == "menu no-restart" || t.name == "menu +restart")
                {
                    MenuFit menuFit = t.gameObject.AddComponent<MenuFit>();
                    Fitted fitted = new Fitted();
                    fitted.rt = (RectTransform)t;
                    menuFit.f = fitted;
                }
            }
        }
        if (menu == null || kit == null)
        {
            return;
        }
        int languageIndex = System.Array.IndexOf(Codes, Loc.Language);
        Image languageImage = kit.NewImage("language", menu, null, discover_home.Sunk, 16f);
        Center(languageImage.rectTransform, 101f, 373.61f, 60f, 32f);
        languageImage.raycastTarget = true;
        int chipIndex = languageIndex < 0 ? 0 : languageIndex;
        // ? NewText/NewImage are instance methods on kit; the decompiler shows the receiver register aliased with the parent transform
        TextMeshProUGUI codeText = kit.NewText("code", languageImage.transform, Chips[chipIndex], kit.font600, 13f, discover_home.IconColor, TextAlignmentOptions.Left);
        codeText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        codeText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        codeText.rectTransform.pivot = new Vector2(0f, 0.5f);
        codeText.rectTransform.sizeDelta = new Vector2(24f, 20f);
        codeText.rectTransform.anchoredPosition = new Vector2(13f, 0f);
        if (kit.icChev != null)
        {
            Image chevronImage = kit.NewImage("chevron", languageImage.transform, kit.icChev, discover_home.IconColor, 0f);
            Center(chevronImage.rectTransform, 11f, 0f, 12f, 12f);
            chevronImage.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
        }
        Button button = languageImage.gameObject.AddComponent<Button>();
        button.onClick.AddListener(ToggleList);
    }

    // RVA 0x22E5A6C
    private static void Center(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, y);
    }

    // RVA 0x22E5B00
    private void ToggleList()
    {
        if (list != null)
        {
            Destroy(list.gameObject);
            list = null;
            return;
        }
        list = discover_home.NewRect("languages", menu);
        discover_home.Stretch(list);
        Image dim = kit.NewImage("dim", list, null, new Color(0.18f, 0.16f, 0.15f, 0.35f), 0f);
        discover_home.Stretch(dim.rectTransform);
        dim.raycastTarget = true;
        Button dimButton = dim.gameObject.AddComponent<Button>();
        dimButton.onClick.AddListener(ToggleList);
        int count = Codes.Length - (Loc.RtlFixer == null ? 1 : 0);
        Image card = kit.NewImage("card", list, null, new Color(1f, 1f, 1f, 1f), 24f);
        Center(card.rectTransform, 0f, 0f, 260f, (float)count * 44f + 16f);
        kit.SoftShadow(card.rectTransform, 7f, 15f, -11f, new Color(0.2745098f, 0.1764706f, 0.1176471f, 0.5019608f));
        card.raycastTarget = true;
        for (int i = 0; i < count; i++)
        {
            string code = Codes[i];
            bool isCurrent = code == Loc.Language;
            RectTransform row = discover_home.NewRect(Codes[i], card.transform);
            discover_home.Place(row, 8f, (float)i * 44f + 8f, 244f, 44f);
            Color hitColor = isCurrent ? discover_home.Sunk : new Color(1f, 1f, 1f, 0f);
            Image hit = kit.NewImage("hit", row, null, hitColor, 14f);
            discover_home.Stretch(hit.rectTransform);
            hit.raycastTarget = true;
            TMP_FontAsset font = isCurrent ? kit.font600 : kit.font400;
            Color textColor = isCurrent ? discover_home.OliveDark : discover_home.Ink;
            TextMeshProUGUI nameText = kit.NewText("name", row, "", font, 17f, textColor, TextAlignmentOptions.Center);
            discover_home.Stretch(nameText.rectTransform);
            TMP_FontAsset scriptFont = ScriptFont(Codes[i]);
            if (scriptFont != null)
            {
                nameText.font = scriptFont;
            }
            nameText.text = (Codes[i] == "ar") ? Loc.RtlFixer(Names[i]) : Names[i];
            Button rowButton = hit.gameObject.AddComponent<Button>();
            rowButton.onClick.AddListener(delegate
            {
                // <ToggleList>b__0: picking the current language closes the list; otherwise switch to it
                if (code == Loc.Language)
                {
                    ToggleList();
                }
                else
                {
                    Loc.SwitchLanguage(code);
                }
            });
        }
    }

    // RVA 0x22E6468
    private static TMP_FontAsset ScriptFont(string code)
    {
        if (code == "ru" || code == "uk")
        {
            code = "cyrillic";
        }
        else if (code == "ar")
        {
            code = "arabic";
        }
        else if (code != "zh-Hans" && code != "ja" && code != "ko")
        {
            return null;
        }
        if (code == null)
        {
            return null;
        }
        return Resources.Load<TMP_FontAsset>("LocFonts/" + code);
    }

    // RVA 0x22E6604
    public language_menu_i2()
    {
    }
}
