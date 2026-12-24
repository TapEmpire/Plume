// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/Loc.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// Static field initializers below come from the .cctor (RVA 0x22CEA88). The text-fitting geometry methods
// (Fit, Grow, FitTexts, WidenBadge, RectIn) were heavily NEON/float-register garbled by the decompiler
// ("Type propagation not settling"); those bodies are best-effort readings — "// ?" marks the worst spots.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Loc
{
    private const string TableResource = "plume_localization";

    private const string OverridePref = "plume_language";

    public static readonly string[] Languages = new string[]
    {
        "ar", "es-MX", "zh-Hans", "ko", "de", "pt-BR", "ru", "fr", "ja", "uk", "sv", "nb", "fi"
    };

    private static readonly Dictionary<string, string> FontKey = new Dictionary<string, string>
    {
        { "ru", "cyrillic" },
        { "uk", "cyrillic" },
        { "ar", "arabic" },
        { "zh-Hans", "zh-Hans" },
        { "ja", "ja" },
        { "ko", "ko" }
    };

    public static Func<string, string> RtlFixer;

    private static readonly Dictionary<string, string> table = new Dictionary<string, string>(StringComparer.Ordinal);

    private static readonly HashSet<string> outputs = new HashSet<string>(StringComparer.Ordinal);

    private static readonly HashSet<string> shaped = new HashSet<string>(StringComparer.Ordinal);

    private static readonly Dictionary<int, string> seen = new Dictionary<int, string>();

    private static readonly Dictionary<TMP_Text, KeyValuePair<string, string>> pending = new Dictionary<TMP_Text, KeyValuePair<string, string>>();

    private static readonly List<KeyValuePair<TMP_Text, KeyValuePair<string, string>>> flushBuffer = new List<KeyValuePair<TMP_Text, KeyValuePair<string, string>>>();

    private static readonly HashSet<TMP_FontAsset> boldPatched = new HashSet<TMP_FontAsset>();

    private static readonly Dictionary<int, float> baseSize = new Dictionary<int, float>();

    private static TMP_FontAsset boldFallback;

    private static TMP_FontAsset scriptFallback;

    private static bool loaded;

    private static bool applying;

    private static readonly Vector3[] corners = new Vector3[4];

    // RVA get 0x22C95E8 / set 0x22C9640
    public static string Language { get; private set; } = "en";

    // RVA 0x22C96A0
    public static bool IsRTL => Language == "ar";

    // RVA 0x22BED38
    public static string L(string english)
    {
        if (string.IsNullOrEmpty(english))
        {
            return english;
        }
        EnsureLoaded();
        if (table.Count == 0)
        {
            return english;
        }
        Split(english, out string lead, out string core, out string trail);
        if (core.Length != 0 && table.TryGetValue(Normalize(core), out string val))
        {
            val = LastForm(val);
            if (lead.Length == 0 && trail.Length == 0)
            {
                return val;
            }
            english = lead + val + trail;
        }
        return english;
    }

    // RVA 0x22BFB94
    public static string L(string english, object[] args)
    {
        return string.Format(L(english), args);
    }

    // RVA 0x22CA340
    public static string Plural(int n, string one, string other)
    {
        EnsureLoaded();
        if (table.TryGetValue(Normalize(other), out string val) && val.IndexOf('|') >= 0)
        {
            string[] forms = val.Split('|');
            int idx = PluralIndex(n);
            int clamped = (idx >= 0) ? Mathf.Min(idx, forms.Length - 1) : 0;
            return string.Format(forms[clamped], n);
        }
        bool useOne;
        if (Language == "fr" || Language == "pt-BR")
        {
            useOne = (uint)n < 2u;
        }
        else
        {
            useOne = n == 1;
        }
        return L(useOne ? one : other, new object[] { n });
    }

    // RVA 0x22CA6FC
    private static int PluralIndex(int n)
    {
        int abs = Mathf.Abs(n);
        int m = abs % 100;
        if (Language == "ru" || Language == "uk")
        {
            if (abs % 10 == 1 && m != 11)
            {
                return 0;
            }
            if (abs % 10 >= 2 && abs % 10 <= 4 && (m < 12 || m > 14))
            {
                return 1;
            }
            return 2;
        }
        if (Language == "ar")
        {
            if (abs < 3)
            {
                return abs;
            }
            if (m >= 3 && m <= 10)
            {
                return 3;
            }
            if (m > 10)
            {
                return 4;
            }
            return 5;
        }
        return 0;
    }

    // RVA 0x22CA300
    private static string LastForm(string t)
    {
        int i = t.LastIndexOf('|');
        if (i >= 0)
        {
            return t.Substring(i + 1);
        }
        return t;
    }

    // RVA 0x22C9744
    private static void EnsureLoaded()
    {
        if (loaded)
        {
            return;
        }
        loaded = true;
        Language = DetectLanguage();
        if (Language == "en")
        {
            return;
        }
        if (Language == "ar" && RtlFixer == null)
        {
            Debug.LogWarning("[Loc] Arabic needs RTL shaping (Loc.RtlFixer); using English.");
            Language = "en";
            return;
        }
        if (!AddFallbackFonts())
        {
            Debug.LogWarning("[Loc] No font asset Resources/LocFonts/" + FontKey[Language] + " for " + Language + "'; using English.");
            Language = "en";
            return;
        }
        TextAsset asset = Resources.Load<TextAsset>("plume_localization");
        if (asset == null)
        {
            Debug.LogWarning("[Loc] Resources/plume_localization is missing.");
            Language = "en";
            return;
        }
        List<List<string>> rows = ParseCsv(asset.text);
        Resources.UnloadAsset(asset);
        if (rows.Count > 0)
        {
            int col = rows[0].IndexOf(Language);
            if (col > 0)
            {
                for (int i = 1; i < rows.Count; i++)
                {
                    List<string> row = rows[i];
                    if (col < row.Count && row[0].Length != 0 && row[col].Length != 0)
                    {
                        table[Normalize(row[0])] = row[col];
                        outputs.Add(Normalize(LastForm(row[col])));
                    }
                }
                return;
            }
        }
        // ? the "no column" column-name argument came from an unnamed helper (FUN_023d4f90); Language is the evident value.
        Debug.LogWarning("[Loc] No column '" + Language + "' in the table.");
        // ? Language reset performed via an unnamed helper (FUN_023d4fe0("en", ...)) in the dump.
        Language = "en";
    }

    // RVA 0x22CA970
    private static string DetectLanguage()
    {
        string pref = PlayerPrefs.GetString("plume_language", "");
        if (pref == "en")
        {
            return pref;
        }
        if (Array.IndexOf(Languages, pref) >= 0)
        {
            return pref;
        }
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Arabic:
                return "ar";
            case SystemLanguage.Chinese:
                return "zh-Hans";
            case SystemLanguage.Finnish:
                return "fi";
            case SystemLanguage.French:
                return "fr";
            case SystemLanguage.German:
                return "de";
            case SystemLanguage.Japanese:
                return "ja";
            case SystemLanguage.Korean:
                return "ko";
            case SystemLanguage.Norwegian:
                return "nb";
            case SystemLanguage.Portuguese:
                return "pt-BR";
            case SystemLanguage.Russian:
                return "ru";
            case SystemLanguage.Spanish:
                return "es-MX";
            case SystemLanguage.Swedish:
                return "sv";
            case SystemLanguage.Ukrainian:
                return "uk";
            case SystemLanguage.ChineseSimplified:
                return "zh-Hans";
            default:
                return "en";
        }
    }

    // RVA 0x22CAC54
    private static bool AddFallbackFonts()
    {
        if (!FontKey.TryGetValue(Language, out string key))
        {
            return true;
        }
        TMP_FontAsset script = Resources.Load<TMP_FontAsset>("LocFonts/" + key);
        if (script == null)
        {
            return false;
        }
        boldFallback = Resources.Load<TMP_FontAsset>("LocFonts/" + key + "_bold");
        List<TMP_FontAsset> fallbacks = TMP_Settings.fallbackFontAssets;
        if (fallbacks == null)
        {
            fallbacks = new List<TMP_FontAsset>();
            TMP_Settings.fallbackFontAssets = fallbacks;
        }
        if (!fallbacks.Contains(script))
        {
            fallbacks.Insert(0, script);
        }
        scriptFallback = script;
        return true;
    }

    // RVA 0x22CAF0C
    private static List<List<string>> ParseCsv(string s)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> row = new List<string>();
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        bool inQuotes = false;
        int i = (s.Length > 0 && s[0] == '﻿') ? 1 : 0;
        for (; i < s.Length; i++)
        {
            char c = s[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < s.Length && s[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                row.Add(sb.ToString());
                sb.Length = 0;
            }
            else if (c == '\n' || c == '\r')
            {
                if (c == '\r' && i + 1 < s.Length && s[i + 1] == '\n')
                {
                    i++;
                }
                row.Add(sb.ToString());
                sb.Length = 0;
                rows.Add(row);
                row = new List<string>();
            }
            else
            {
                sb.Append(c);
            }
        }
        if (sb.Length > 0 || row.Count > 0)
        {
            row.Add(sb.ToString());
            rows.Add(row);
        }
        return rows;
    }

    // RVA 0x22CB3EC
    private static bool IsSpace(char c)
    {
        return c == '​' || char.IsWhiteSpace(c);
    }

    // RVA 0x22C9F60
    private static void Split(string s, out string lead, out string core, out string trail)
    {
        int start = 0;
        while (start < s.Length && IsSpace(s[start]))
        {
            start++;
        }
        int end = s.Length;
        while (end > start && IsSpace(s[end - 1]))
        {
            end--;
        }
        lead = (start != 0) ? s.Substring(0, start) : "";
        trail = (s.Length != end) ? s.Substring(end) : "";
        core = (start != 0 || s.Length != end) ? s.Substring(start, end - start) : s;
    }

    // RVA 0x22CA128
    private static string Normalize(string s)
    {
        bool needsWork = false;
        for (int i = 0; i < s.Length; i++)
        {
            bool ws = char.IsWhiteSpace(s[i]);
            if (ws && (i == 0 || s[i] != ' '))
            {
                needsWork = true;
                break;
            }
        }
        if (!needsWork)
        {
            return s;
        }
        System.Text.StringBuilder sb = new System.Text.StringBuilder(s.Length);
        bool prevWs = false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (!char.IsWhiteSpace(c))
            {
                if (prevWs && sb.Length > 0)
                {
                    sb.Append(' ');
                }
                sb.Append(c);
            }
            prevWs = char.IsWhiteSpace(c);
        }
        return sb.ToString();
    }

    // RVA 0x22CB438
    private static bool HasArabic(string s)
    {
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c >= '؀' && c <= 'ۿ')
            {
                return true;
            }
            if (c >= 'ݐ' && c <= 'ݿ')
            {
                return true;
            }
            if (c >= 'ﭐ' && c <= '﷿')
            {
                return true;
            }
            if (c >= 'ﹰ' && c <= '﻿')
            {
                return true;
            }
        }
        return false;
    }

    // RVA 0x22CB4D0
    private static void Init()
    {
        EnsureLoaded();
        if (Language == "en")
        {
            return;
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
        // ? CanvasUpdateRegistry.instance is read here with its result discarded (likely to force the registry to exist).
        _ = CanvasUpdateRegistry.instance;
        Canvas.willRenderCanvases += Flush;
    }

    // RVA 0x22CB724
    public static void SwitchLanguage(string code)
    {
        PlayerPrefs.SetString("plume_language", code);
        PlayerPrefs.Save();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
        Canvas.willRenderCanvases -= Flush;
        if (scriptFallback != null && TMP_Settings.fallbackFontAssets != null)
        {
            TMP_Settings.fallbackFontAssets.Remove(scriptFallback);
        }
        foreach (TMP_FontAsset fa in boldPatched)
        {
            if (fa != null && fa.fallbackFontAssetTable != null)
            {
                fa.fallbackFontAssetTable.Remove(boldFallback);
            }
        }
        scriptFallback = null;
        boldFallback = null;
        boldPatched.Clear();
        table.Clear();
        outputs.Clear();
        shaped.Clear();
        seen.Clear();
        pending.Clear();
        baseSize.Clear();
        loaded = false;
        Init();
        SceneManager.LoadScene(0);
    }

    // RVA 0x22CBD08
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        seen.Clear();
        GameObject[] roots = scene.GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text t in texts)
            {
                string s = t.text;
                string to = Translate(t, s);
                if (to != null)
                {
                    Apply(t, to, s);
                }
            }
        }
    }

    // RVA 0x22CC4FC
    private static void OnTextChanged(UnityEngine.Object obj)
    {
        TMP_Text t = obj as TMP_Text;
        if (t == null || applying || !Application.isPlaying)
        {
            return;
        }
        string s = t.text;
        int key = t.GetInstanceID();
        if (seen.TryGetValue(key, out string prev) && prev == s)
        {
            return;
        }
        seen[key] = s;
        string to = Translate(t, s);
        if (to == null)
        {
            return;
        }
        pending[t] = new KeyValuePair<string, string>(s, to);
    }

    // RVA 0x22CC778
    private static void Flush()
    {
        if (pending.Count != 0 && Application.isPlaying)
        {
            flushBuffer.Clear();
            flushBuffer.AddRange(pending);
            pending.Clear();
            foreach (KeyValuePair<TMP_Text, KeyValuePair<string, string>> kv in flushBuffer)
            {
                TMP_Text t = kv.Key;
                string english = kv.Value.Key;
                string to = kv.Value.Value;
                if (t == null || t.text != english)
                {
                    continue;
                }
                Apply(t, to, english);
                if (t.isActiveAndEnabled)
                {
                    applying = true;
                    t.ForceMeshUpdate();
                    applying = false;
                }
            }
            flushBuffer.Clear();
            return;
        }
        pending.Clear();
    }

    // RVA 0x22CBEB0
    private static string Translate(TMP_Text t, string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return null;
        }
        Split(s, out string lead, out string core, out string trail);
        if (core.Length == 0)
        {
            return null;
        }
        string result;
        if (outputs.Contains(Normalize(core)))
        {
            result = null;
        }
        else if (table.TryGetValue(Normalize(core), out string val))
        {
            result = lead + LastForm(val) + trail;
        }
        else
        {
            result = null;
        }
        if (IsRTL)
        {
            string shapeInput = result ?? s;
            if (!shaped.Contains(shapeInput) && HasArabic(shapeInput) && RtlFixer != null)
            {
                result = RtlFixer(shapeInput);
                shaped.Add(result);
            }
        }
        if (result == null || result == s)
        {
            return null;
        }
        if (IsInputText(t))
        {
            return null;
        }
        return result;
    }

    // RVA 0x22CCBA8
    private static bool IsInputText(TMP_Text t)
    {
        TMP_InputField field = t.GetComponentInParent<TMP_InputField>(true);
        if (field == null)
        {
            return false;
        }
        return field.textComponent == t;
    }

    // RVA 0x22CC164
    private static void Apply(TMP_Text t, string to, string english)
    {
        applying = true;
        t.text = to;
        if (IsRTL && HasArabic(to))
        {
            t.isRightToLeftText = true;
            // ? gated in the dump on an internal TMP field (m_AutoSizeIterationCount == 1); approximated as unconditional.
            t.horizontalAlignment = HorizontalAlignmentOptions.Right;
        }
        TMP_FontAsset font = t.font;
        if (boldFallback != null && font != null && !boldPatched.Contains(font))
        {
            boldPatched.Add(font);
            if (font.name.Contains("_600") || font.name.Contains("_700") || font.name.Contains("Bold"))
            {
                if (font.fallbackFontAssetTable != null && !font.fallbackFontAssetTable.Contains(boldFallback))
                {
                    font.fallbackFontAssetTable.Insert(0, boldFallback);
                }
            }
        }
        Fit(t, english, to);
        applying = false;
        seen[t.GetInstanceID()] = t.text;
    }

    // RVA 0x22CCC74
    private static void Fit(TMP_Text t, string english, string to)
    {
        // ? heavily register-garbled auto-size-to-fit; best-effort using public TMP APIs. The dump also reads
        //   internal TMP fields (m_fontWeight, m_characterHorizontalScale, m_overrideHtmlColors) not accessible
        //   here, so those guards are approximated.
        if (t.GetComponent<ContentSizeFitter>() != null)
        {
            return;
        }
        Transform parent = t.transform.parent;
        if (parent == null)
        {
            return;
        }
        HorizontalOrVerticalLayoutGroup group = parent.GetComponent<HorizontalOrVerticalLayoutGroup>();
        if (group != null && group.childControlWidth)
        {
            return;
        }
        Rect rect = t.rectTransform.rect;
        if (rect.width < 2f || rect.height < 2f)
        {
            return;
        }
        int key = t.GetInstanceID();
        if (!baseSize.TryGetValue(key, out float baseFont))
        {
            baseFont = t.fontSize;
            baseSize[key] = baseFont;
        }
        t.fontSize = baseFont;
        if (WidenBadge(t, to, rect))
        {
            return;
        }
        float widestEn = Mathf.Max(t.GetPreferredValues(english).x, t.GetPreferredValues(to).x);
        float toWidth = t.GetPreferredValues(to).x;
        if (widestEn < toWidth)
        {
            float extra = Grow(t, (toWidth - rect.width) + 2f);
            widestEn = Mathf.Max(widestEn, rect.width + extra);
        }
        if (toWidth <= widestEn)
        {
            return;
        }
        float scale = Mathf.Max(0.3f, widestEn / toWidth);
        t.fontSize = scale * baseFont;
    }

    // RVA 0x22CD55C
    private static float Grow(TMP_Text t, float need)
    {
        // ? NOT reconstructed: ~780 lines of NEON/register-garbled geometry the decompiler could not settle
        //   ("Type propagation algorithm not settling", "Removing unreachable block"). It widens the text's
        //   sibling Graphic/badge RectTransforms to gain up to `need` extra width and returns the width gained.
        //   A faithful translation is not recoverable from the pseudo-C; returns 0 (gained nothing) as a safe default.
        return 0f;
    }

    // RVA 0x22CE58C
    private static bool ShownIn(Transform t, Transform space)
    {
        while (t != null)
        {
            if (t == space)
            {
                return true;
            }
            if (!t.gameObject.activeSelf)
            {
                return false;
            }
            t = t.parent;
        }
        return true;
    }

    // RVA 0x22CE448
    private static Rect RectIn(RectTransform r, RectTransform space)
    {
        r.GetWorldCorners(corners);
        Vector3 bottomLeft = space.InverseTransformPoint(corners[0]);
        Vector3 topRight = space.InverseTransformPoint(corners[2]);
        // ? the decompiler recovered only a degenerate Rect; the evident intent is the box between the two
        //   inverse-transformed corners.
        return Rect.MinMaxRect(bottomLeft.x, bottomLeft.y, topRight.x, topRight.y);
    }

    // RVA 0x22CE664
    public static void FitTexts(Transform root, [Optional] float min)
    {
        EnsureLoaded();
        if (Language == "en" || root == null)
        {
            return;
        }
        TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text t in texts)
        {
            Rect rect = t.rectTransform.rect;
            if (rect.width < 2f || rect.height < 2f)
            {
                continue;
            }
            string s = t.text;
            if (string.IsNullOrEmpty(s))
            {
                continue;
            }
            // ? internal-field guards (m_fontWeight, m_characterHorizontalScale) approximated; shrink-to-fit only.
            float baseFont = t.fontSize;
            float pref = t.GetPreferredValues(s).x;
            if (rect.width < pref)
            {
                float scale = Mathf.Max(min, rect.width / pref);
                t.fontSize = baseFont * scale;
            }
        }
    }

    // RVA 0x22CD260
    private static bool WidenBadge(TMP_Text t, string to, Rect r)
    {
        // ? badge-widening via a sibling LayoutElement under a HorizontalOrVerticalLayoutGroup; register-garbled,
        //   best-effort. The min/preferred-width virtual calls on the LayoutElement are read from vtable slots in the dump.
        Transform parentT = t.transform.parent;
        if (parentT == null)
        {
            return false;
        }
        RectTransform parent = parentT as RectTransform;
        if (parent == null || parent.parent == null)
        {
            return false;
        }
        LayoutElement element = parent.GetComponent<LayoutElement>();
        HorizontalOrVerticalLayoutGroup group = parent.parent.GetComponent<HorizontalOrVerticalLayoutGroup>();
        RectTransform rt = t.rectTransform;
        if (element == null || group == null || !group.childControlWidth)
        {
            return false;
        }
        if (rt.anchorMin.x == 0f && rt.anchorMax.x == 1f)
        {
            float needed = (t.GetPreferredValues(to).x + 6f) - r.width;
            if (needed > 0f)
            {
                element.minWidth = Mathf.Max(element.minWidth, r.width + needed);
                element.preferredWidth = Mathf.Max(element.preferredWidth, r.width + needed);
            }
            return true;
        }
        return false;
    }
}
