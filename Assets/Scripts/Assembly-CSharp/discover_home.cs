// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/discover_home.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0029 at `lang.kit = this;` (OnEnable) — a shadowing artifact. The single-file check also references
//   the DummyDll's discover_home, so the compiler treats this reconstructed type and that one as distinct and
//   rejects the self-assignment. It is correct in the real single-assembly build.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class discover_home : MonoBehaviour
{
    [Serializable]
    private class SavedItem
    {
        public string name;

        public Color color;
    }

    [Serializable]
    private class SavedModel
    {
        public List<SavedItem> myitems;
    }

    public model_menu_manager_2 menu;

    public Button oldMenuButton;

    public RateUsButton rateUs;

    public CanvasGroup[] oldVisuals;

    public TMP_FontAsset font400;

    public TMP_FontAsset font500;

    public TMP_FontAsset font600;

    public TMP_FontAsset font700;

    public Sprite rounded;

    public Sprite softShadow;

    public Sprite disc;

    public Sprite fadeTop;

    public Sprite icMenu;

    public Sprite icPlay;

    public Sprite icStar;

    public Sprite icBrush;

    public Sprite icSparkles;

    public Sprite icLock;

    public Sprite icChev;

    public Sprite icBack;

    public Texture premiumTexture;

    public Texture newModelsTexture;

    public Texture bakeryTexture;

    public Texture plumeTagTexture;

    private const string SteamUrl = "https://store.steampowered.com/app/5322140/Tidy_Bakery/";

    private const string InstagramUrl = "https://www.instagram.com/plume3d_coloring_book/";

    private const int CardsPerRow = 8;

    private const float BottomSpace = 188f;

    public static readonly Color Bg = Hex("#FBF8F4");

    public static readonly Color Ink = Hex("#2F2926");

    public static readonly Color Muted = Hex("#8A817C");

    public static readonly Color Sunk = Hex("#F3EEE8");

    public static readonly Color Olive = Hex("#8D9A5C");

    public static readonly Color OliveDark = Hex("#6C7940");

    public static readonly Color IconColor = Hex("#5A4232");

    public static readonly Color CardShadow = new Color(0.2745098f, 0.1764706f, 0.1176471f, 0.5490196f);

    public static readonly Color OliveShadow = new Color(0.4235294f, 0.4745098f, 0.2509804f, 0.9019608f);

    private static int reopenCollection = -1;

    private RectTransform root;

    private ScrollRect homeScroll;

    private Image homeFade;

    private RectTransform collRoot;

    private ScrollRect collScroll;

    private Image collFade;

    private int currentCollection = -1;

    private bool buildPending;

    private ScrollRect[] scrollers;

    private int scrollersFrame = -100;

    private int builtPurchased;

    private float W = 430f;

    private float cardX = 22f;

    private float cardW = 386f;

    private Vector2 builtSize;

    private const float WideColumn = 650f;

    private const float WideSide = 40f;

    private static readonly HashSet<int> Centred = new HashSet<int>();

    public static float DebugSafeTopPx = -1f;

    private const float DesignTop = 62f;

    private static readonly Dictionary<string, Vector3> TodayFraming = new Dictionary<string, Vector3>
    {
        { "R_witch_house", new Vector3(1f, 0.5f, 0f) },
        { "R_apple_pie", new Vector3(1f, 0.5f, 0.7f) },
        { "R_axolotl", new Vector3(1f, 0.5f, 0.41f) },
        { "R_camp", new Vector3(1f, 0.5f, 0.17f) },
        { "R_computer", new Vector3(1f, 0.5f, 0.68f) },
    };

    private RectTransform collChips;

    private RectTransform collBack;

    private RectTransform collGrid;

    private CanvasGroup collHeader;

    private Image collBgImg;

    private float collGridY;

    private RectTransform peek;

    private RectTransform peekGrid;

    private ScrollRect peekScroll;

    private Image peekFade;

    private Image peekBg;

    private RectTransform peekChips;

    private CanvasGroup peekHeader;

    private float peekGridY;

    private float settleT = -1f;

    private float settleFrom;

    private int peekColl = -1;

    private int peekDir;

    private bool swDown;

    private bool swSide;

    private bool swBlocked;

    private Vector2 swStart;

    private float swScale = 1f;

    private float swOffset;

    private float swSpeed;

    private float animT = -1f;

    private float animFrom;

    private float animTo;

    private Vector2 pressPos;

    private static Sprite icInstagram;

    // RVA 0x22DB2CC
    private float CW => Mathf.Min(W, WideColumn);

    // RVA 0x22DB2E0
    private bool Wide => W > 651f;

    // RVA 0x22D9244
    private void OnEnable()
    {
        if (oldVisuals != null)
        {
            for (int i = 0; i < oldVisuals.Length; i++)
            {
                CanvasGroup cg = oldVisuals[i];
                if (cg != null)
                {
                    cg.alpha = 0f;
                    cg.blocksRaycasts = false;
                    cg.interactable = false;
                    if (cg.name == "Scroll_rect")
                    {
                        cg.gameObject.SetActive(false);
                    }
                }
            }
        }
        if (menu != null && transform.IsChildOf(menu.transform))
        {
            menu.ui2Hosted = true;
        }
        buildPending = true;
        if (GetComponent<language_menu_i2>() != null)
        {
            return;
        }
        language_menu_i2 lang = gameObject.AddComponent<language_menu_i2>();
        lang.kit = this;
    }

    // RVA 0x22D9490
    private void Update()
    {
        bool built = false;
        if (buildPending)
        {
            if (scene_container.me != null && cam3dmanager.me != null && menu != null && menu.modellib != null)
            {
                buildPending = false;
                BuildHome();
                if (reopenCollection >= 0)
                {
                    ShowCollection(reopenCollection);
                }
                built = true;
            }
        }
        if (!built && root != null && scene_container.me != null)
        {
            if (scene_container.me.purchased != builtPurchased || Resized(root, ref builtSize))
            {
                float homeY = (homeScroll != null) ? homeScroll.content.anchoredPosition.y : 0f;
                float collY = (collScroll != null) ? collScroll.content.anchoredPosition.y : 0f;
                int f = currentCollection;
                BuildHome();
                if (homeScroll != null)
                {
                    homeScroll.content.anchoredPosition = new Vector2(0f, homeY);
                }
                if (f >= 0)
                {
                    ShowCollection(f);
                    if (collScroll != null)
                    {
                        collScroll.content.anchoredPosition = new Vector2(0f, collY);
                    }
                }
            }
        }
        if (homeFade != null && homeScroll != null)
        {
            homeFade.enabled = homeScroll.content.anchoredPosition.y > 8f;
        }
        if (collFade != null && collScroll != null)
        {
            collFade.enabled = collScroll.content.anchoredPosition.y > 8f;
        }
        if (collRoot != null || swDown)
        {
            CollectionSwipe();
        }
        rawimage_async_load.Scrolling = ListsMoving();
    }

    // RVA 0x22DAD9C
    private bool ListsMoving()
    {
        Touchscreen ts = Touchscreen.current;
        // ? original reads a ButtonControl child by raw control index (0x15); press is the touchscreen's press state
        if (ts != null && ts.press.isPressed)
        {
            return true;
        }
        if (Time.frameCount - scrollersFrame > 30)
        {
            scrollersFrame = Time.frameCount;
            scrollers = GetComponentsInChildren<ScrollRect>(false);
        }
        for (int i = 0; i < scrollers.Length; i++)
        {
            ScrollRect sr = scrollers[i];
            if (sr != null && sr.velocity.sqrMagnitude > 900f)
            {
                return true;
            }
        }
        return false;
    }

    // RVA 0x22DAFA0
    private void OnDisable()
    {
        rawimage_async_load.Scrolling = false;
    }

    // RVA 0x22DAFF8
    public void ShowHome()
    {
        HideCollection();
        if (homeScroll != null)
        {
            homeScroll.verticalNormalizedPosition = 1f;
        }
    }

    // RVA 0x22DB2F8
    private void FitRoot()
    {
        W = FitToScreen(root, true, float.MaxValue);
        Rect rect = ((RectTransform)root.parent).rect;
        builtSize = new Vector2(rect.width, rect.height); // ? width/height via lost registers
    }

    // RVA 0x22D8DE8
    public static bool Resized(RectTransform screenRoot, ref Vector2 builtFor)
    {
        if (screenRoot == null || screenRoot.parent == null)
        {
            return false;
        }
        Rect rect = ((RectTransform)screenRoot.parent).rect; // ? width/height via lost registers
        bool wasZero = builtFor.sqrMagnitude < 1E-10f;
        float dw = rect.width - builtFor.x;
        float dh = rect.height - builtFor.y;
        if (wasZero || dw * dw + dh * dh >= 1f)
        {
            builtFor.x = rect.width;
            builtFor.y = rect.height;
            return !wasZero;
        }
        return false;
    }

    // RVA 0x22DB3E8
    public static float FitToScreen(RectTransform screenRoot, bool belowCamera = false, float wideColumn = 0f)
    {
        RectTransform parent = (RectTransform)screenRoot.parent;
        Rect rect = parent.rect;
        float w0 = rect.width;  // ? in_s2
        float h0 = rect.height; // ? in_s3
        float k = h0 / 932f;
        if (h0 <= 932f || w0 == 494.5f || (h0 > 932f && w0 < 494.5f))
        {
            k = 1f;
        }
        if (w0 > h0 * 1.05f || k > 1f)
        {
            if (k <= 1f)
            {
                k = 1f;
            }
            float extra = belowCamera ? ExtraTop(parent, k) : 0f;
            float w = w0 / k;
            float col = w - 80f;
            if (wideColumn <= w - 80f)
            {
                col = wideColumn;
            }
            if (w0 <= h0 * 1.05f)
            {
                col = w;
            }
            Centred.Add(screenRoot.GetInstanceID());
            screenRoot.anchorMax = new Vector2(0.5f, 0.5f);
            screenRoot.anchorMin = new Vector2(0.5f, 0.5f);
            screenRoot.pivot = new Vector2(0.5f, 0.5f);
            screenRoot.localScale = new Vector3(k, k, 1f);
            screenRoot.sizeDelta = new Vector2(col, (h0 - extra) / k);
            screenRoot.anchoredPosition = new Vector2(0f, extra * -0.5f);
            bool show;
            if (belowCamera)
            {
                show = extra <= 0f ? col < w - 1f : true;
            }
            else
            {
                show = false;
            }
            Backdrop(screenRoot, show, w, h0 / k, extra / k);
            return col;
        }
        if (Centred.Remove(screenRoot.GetInstanceID()))
        {
            screenRoot.localScale = Vector3.one;
            Stretch(screenRoot);
            Backdrop(screenRoot, false, 0f, 0f, 0f);
        }
        return w0 <= 1f ? 430f : w0;
    }

    // RVA 0x22DB8A4
    private static void Backdrop(RectTransform screenRoot, bool show, float w, float h, float inset)
    {
        RectTransform bd = (RectTransform)screenRoot.Find("i2 backdrop");
        if (show)
        {
            if (bd == null)
            {
                GameObject go = new GameObject("i2 backdrop", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(screenRoot, false);
                go.transform.SetAsFirstSibling();
                go.GetComponent<Image>().color = Bg;
                bd = (RectTransform)go.transform;
            }
            bd.gameObject.SetActive(true);
            bd.anchorMax = new Vector2(0.5f, 0.5f);
            bd.anchorMin = new Vector2(0.5f, 0.5f);
            bd.pivot = new Vector2(0.5f, 0.5f);
            bd.sizeDelta = new Vector2(w + 2f, h + 2f);
            bd.anchoredPosition = new Vector2(0f, inset * 0.5f);
        }
        else if (bd != null)
        {
            bd.gameObject.SetActive(false);
        }
    }

    // RVA 0x22DBC7C
    public static void TopFill(RectTransform screenRoot, float height)
    {
        RectTransform tf = (RectTransform)screenRoot.Find("i2 top fill");
        if (height <= 0f)
        {
            if (tf != null)
            {
                tf.gameObject.SetActive(false);
            }
            return;
        }
        if (tf == null)
        {
            GameObject go = new GameObject("i2 top fill", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(screenRoot, false);
            go.transform.SetAsFirstSibling();
            Image img = go.GetComponent<Image>();
            img.color = Bg;
            img.raycastTarget = false;
            tf = (RectTransform)go.transform;
        }
        tf.gameObject.SetActive(true);
        tf.anchorMin = new Vector2(0f, 1f);
        tf.anchorMax = new Vector2(1f, 1f);
        tf.pivot = new Vector2(0.5f, 0f);
        tf.anchoredPosition = Vector2.zero;
        tf.sizeDelta = new Vector2(0f, height + 1f);
    }

    // RVA 0x22D8F9C
    public static float ExtraTop(RectTransform parent, float k)
    {
        // ? Notch / safe-area top inset converted into design units. The decompiler lost most of the
        //   Screen.safeArea component registers, so the exact arithmetic here is a reconstruction.
        float result = 0f;
        if (Screen.height > 0 && parent != null)
        {
            Rect safe = Screen.safeArea;
            float v = k;
            float side = 0f;
            if (Screen.width < Screen.height)
            {
                side = Screen.width - (safe.x + v);
                if (v <= side)
                {
                    v = side;
                }
                side = v * 0.8f;
            }
            v = Screen.height - (safe.y + safe.height);
            if (v <= side)
            {
                v = side;
            }
            if (DebugSafeTopPx >= 0f)
            {
                v = DebugSafeTopPx;
            }
            Canvas canvas = parent.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Rect rootRect = ((RectTransform)canvas.rootCanvas.transform).rect;
                float design = rootRect.height * (v / Screen.height) / k - DesignTop;
                if (design > 0f)
                {
                    result = design * k;
                }
            }
        }
        return result;
    }

    // RVA 0x22DC07C
    public static int GridColumns(float width, out float gap)
    {
        float f = (width - 44f + 15f) / 200.5f;
        int n = (int)f;
        if (n < 3)
        {
            n = 2;
        }
        int cols = 2;
        if ((float)(int)f != float.PositiveInfinity) // ? overflow guard from the decompile
        {
            cols = n;
        }
        gap = (width - 44f + cols * -185.5f) / (cols - 1);
        return cols;
    }

    // RVA 0x22D99B0
    private void BuildHome()
    {
        scene_container sc = scene_container.me;
        if (sc == null)
        {
            return;
        }
        builtPurchased = sc.purchased;
        if (root != null)
        {
            Destroy(root.gameObject);
        }
        collRoot = null;
        root = NewRect("discover", transform);
        Stretch(root);
        FitRoot();
        Image bgImg = NewImage("bg", root, null, Bg, 0f);
        Stretch(bgImg.rectTransform);
        bgImg.raycastTarget = true;
        homeScroll = NewScroller("page", root, true, out RectTransform page, null);
        Stretch((RectTransform)homeScroll.transform);
        if (menu == null)
        {
            return;
        }
        pmodellibrary lib = menu.modellib;
        TextMeshProUGUI titleText = NewText("title", page, "Hi, gorgeous!", font700, 31f, Ink, TextAlignmentOptions.Left);
        Place(titleText.rectTransform, 22f, 72f, W - 110f, 40f);
        // ? bgColor is white (explicit); iconColor register was garbled, IconColor inferred
        RoundButton(page, W - 70f, 68.5f, Color.white, icMenu, IconColor, () =>
        {
            if (oldMenuButton != null)
            {
                oldMenuButton.onClick.Invoke();
            }
        });
        TextMeshProUGUI subText = NewText("subtitle", page, "What will you color today?", font400, 17f, Muted, TextAlignmentOptions.Left);
        Place(subText.rectTransform, 22f, 123f, W - 44f, 24f);
        cardX = 22f;
        cardW = CW - 44f;
        bool hasContinue = menu.ui2_continue(out int cf, out int cm);
        bool hasToday = TodaysPick(cf, cm, out int pf, out int pm);
        bool showPremium = scene_container.me != null && scene_container.me.purchased < 1;
        HashSet<int> shownRows = new HashSet<int>();
        float y;
        if (W > 651f && hasToday)
        {
            // Wide layout with a today pick: build a right-hand column of rows beside the today card.
            cardX = 22f;
            float half = (W - 66f) * 0.5f;
            cardW = half;
            if (hasContinue)
            {
                ContinueCard(page, 166.8f, cf, cm);
                y = 280.8f;
            }
            else
            {
                y = 166.8f;
            }
            TextMeshProUGUI todayTitle = NewText("today title", page, "Today’s pick", font600, 21f, Ink, TextAlignmentOptions.Left);
            Place(todayTitle.rectTransform, 22f, y, 260f, 31f);
            if (rateUs != null && rateUs.gameObject.activeSelf)
            {
                RateChip(page, y - 2.5f);
            }
            float todayH = TodayCard(page, y + 44f, pf, pm);
            float leftY = y + todayH + 44f + 26f;
            float rightY = 166.8f;
            if (lib != null && lib.folders != null)
            {
                for (int i = 0; i < lib.folders.Length && shownRows.Count <= 1; i++)
                {
                    pmodellibrary.pfolder folder = lib.folders[i];
                    if (folder == null)
                    {
                        break;
                    }
                    GameObject[] models = folder.models;
                    if (models != null && models.Length != 0)
                    {
                        Row(page, rightY, i, half + 22f, half + 44f);
                        rightY += 264.7f;
                        shownRows.Add(i);
                    }
                }
            }
            if (showPremium)
            {
                cardX = half + 44f;
                PremiumStrip(page, rightY);
                cardX = 22f;
                rightY += 101f;
            }
            cardW = CW - 44f;
            if (leftY <= rightY)
            {
                leftY = rightY;
            }
            y = leftY;
        }
        else
        {
            if (hasContinue)
            {
                ContinueCard(page, 166.8f, cf, cm);
                y = 280.8f;
            }
            else
            {
                y = 166.8f;
            }
            if (hasToday)
            {
                TextMeshProUGUI todayTitle = NewText("today title", page, "Today’s pick", font600, 21f, Ink, TextAlignmentOptions.Left);
                Place(todayTitle.rectTransform, 22f, y, 260f, 31f);
                if (rateUs != null && rateUs.gameObject.activeSelf)
                {
                    RateChip(page, y - 2.5f);
                }
                float todayH = TodayCard(page, y + 44f, pf, pm);
                y = y + todayH + 44f + 26f;
            }
            if (showPremium)
            {
                PremiumStrip(page, y);
                y += 101f;
            }
        }
        if (lib != null && lib.folders != null)
        {
            pmodellibrary.pfolder[] folders = lib.folders;
            for (int i = 0; ; i++)
            {
                if (i >= folders.Length)
                {
                    TextMeshProUGUI fromPlume = NewText("from plume", page, "From Plume", font600, 21f, Ink, TextAlignmentOptions.Left);
                    if (fromPlume != null)
                    {
                        Place(fromPlume.rectTransform, 22f, y, 300f, 31f);
                        FromPlume(page, y + 40f);
                        if (page != null)
                        {
                            page.sizeDelta = new Vector2(0f, y + 287.9f + BottomSpace - 26f);
                            Image fade = NewImage("top fade", root, fadeTop, Color.white, 0f);
                            homeFade = fade;
                            if (homeFade != null)
                            {
                                Place(homeFade.rectTransform, 0f, 0f, 430f, 66f);
                                homeFade.rectTransform.anchorMax = new Vector2(1f, 1f);
                                homeFade.rectTransform.sizeDelta = new Vector2(0f, 66f);
                                homeFade.enabled = false;
                                Loc.FitTexts(root, 0.7f);
                                return;
                            }
                        }
                    }
                    break;
                }
                pmodellibrary.pfolder folder = folders[i];
                if (folder == null)
                {
                    break;
                }
                GameObject[] models = folder.models;
                if (models != null && models.Length != 0 && !shownRows.Contains(i))
                {
                    Row(page, y, i, 0f, -1f);
                    y += 264.7f;
                }
                folders = lib.folders;
            }
        }
    }

    // RVA 0x22DD0A8 (closure <>c__DisplayClass75_0 inlined)
    private void ContinueCard(RectTransform page, float y, int f, int m)
    {
        Image card = NewImage("continue", page, null, Color.white, 24f);
        Place(card.rectTransform, cardX, y, cardW, 88f);
        SoftShadow(card.rectTransform, 13f, 26f, -18f, CardShadow);
        card.raycastTarget = true;
        Image thumb = NewImage("thumb", card.transform, null, Sunk, 16f);
        Place(thumb.rectTransform, 12f, 12f, 64f, 64f);
        Picture(thumb.transform, f, m, new Vector4(16f, 16f, 16f, 16f), false);
        int pct = PercentOf(f, m);
        TextMeshProUGUI nameText = NewText("name", card.transform, DisplayName(f, m), font600, 17f, Ink, TextAlignmentOptions.Left);
        nameText.overflowMode = TextOverflowModes.Ellipsis;
        Place(nameText.rectTransform, 92f, 12f, cardW - 168f, 28f);
        TextMeshProUGUI progText = NewText("progress", card.transform, Loc.L("Continue coloring · {0}%", new object[] { Mathf.Max(pct, 0) }), font400, 14f, Muted, TextAlignmentOptions.Left);
        Place(progText.rectTransform, 92f, 41f, cardW - 168f, 20f);
        // ? fill colour and progress fraction registers were garbled; Olive fill + pct/100 inferred
        Bar(card.transform, 92f, 65.2f, cardW - 168f, Sunk, Olive, pct / 100f);
        // ? iconColor/click registers garbled; play button wired explicitly below (b__1)
        Button play = RoundButton(card.transform, cardW - 60f, 20f, Olive, icPlay, Color.white, null);
        Button whole = card.gameObject.AddComponent<Button>();
        whole.transition = Selectable.Transition.None;
        whole.onClick.AddListener(() => OpenModel(f, m, whole));
        play.onClick.AddListener(() => OpenModel(f, m, play));
    }

    // RVA 0x22DD6B0 (lambda <RateChip>b__76_0 inlined)
    private void RateChip(RectTransform page, float y)
    {
        Image chip = NewImage("rate us", page, null, Hex("#F5E6E6"), 18f);
        chip.raycastTarget = true;
        Image icon = NewImage("icon", chip.transform, icStar, Hex("#B0767B"), 0f);
        Place(icon.rectTransform, 14f, 10f, 16f, 16f);
        TextMeshProUGUI label = NewText("label", chip.transform, "Rate us", font600, 14f, Hex("#B0767B"), TextAlignmentOptions.Left);
        float textW = label.GetPreferredValues(label.text).x;
        float chipW = Mathf.Max((int)textW + 36f + 14f, 103.8f);
        Place(chip.rectTransform, cardX + cardW - chipW, y, chipW, 36f);
        float labelW = Mathf.Max((int)textW + 4f, 60f);
        Place(label.rectTransform, 36f, 0f, labelW, 36f);
        Button button = chip.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() =>
        {
            if (rateUs != null)
            {
                rateUs.OnRateUsClicked();
            }
        });
    }

    // RVA 0x22DD9FC (closure <>c__DisplayClass78_0 inlined)
    private float TodayCard(RectTransform page, float y, int f, int m)
    {
        float w = cardW;
        float h = Mathf.Round(w * 276f / 386f); // ? modf round-half-to-even in the original
        Image card = NewImage("today", page, null, Color.white, 29f);
        Place(card.rectTransform, cardX, y, w, h + 75.2f);
        SoftShadow(card.rectTransform, 22f, 44f, -24f, new Color(0.1960784f, 0.1176471f, 0.07843138f, 0.6f));
        card.raycastTarget = true;
        RectTransform picArea = NewRect("picture area", card.transform);
        Place(picArea, 0f, 0f, w, h);
        Picture(picArea, f, m, new Vector4(29f, 29f, 0f, 0f), true);
        if (menu != null && menu.modellib != null && menu.modellib.folders != null)
        {
            GameObject[] models = menu.modellib.folders[f].models;
            if (models != null && models[m] != null)
            {
                string modelName = models[m].name;
                if (TodayFraming.TryGetValue(modelName, out Vector3 framing))
                {
                    rounded_picture_i2 rp = picArea.GetComponentInChildren<rounded_picture_i2>(true);
                    rp.zoom = framing.x;
                    rp.anchor = new Vector2(framing.y, framing.z);
                }
                LockBadge(picArea, w, f, m);
                TextMeshProUGUI nameText = NewText("name", card.transform, DisplayName(f, m), font600, 20f, Ink, TextAlignmentOptions.Left);
                nameText.overflowMode = TextOverflowModes.Ellipsis;
                TextMeshProUGUI collText = NewText("collection", card.transform, FolderTitle(f), font400, 14f, Muted, TextAlignmentOptions.Left);
                Button brush = PillButton(card.transform, w - 116.9f, h + 16.6f, 101.9f, 42f, icBrush, "Color");
                float brushX = ((RectTransform)brush.transform).anchoredPosition.x;
                float textW = Mathf.Min(w - 146f, brushX - 28f);
                Place(nameText.rectTransform, 20f, h + 11f, textW, 32f);
                Place(collText.rectTransform, 20f, h + 40f, textW, 22f);
                Button whole = card.gameObject.AddComponent<Button>();
                whole.transition = Selectable.Transition.None;
                whole.onClick.AddListener(() => OpenModelFresh(f, m, whole));
                brush.onClick.AddListener(() => OpenModelFresh(f, m, brush));
            }
        }
        return h + 75.2f;
    }

    // RVA 0x22DE4F0
    private void PremiumStrip(RectTransform page, float y)
    {
        Image strip = NewImage("premium", page, null, Sunk, 24f);
        Place(strip.rectTransform, cardX, y, cardW, 75f);
        strip.raycastTarget = true;
        if (premiumTexture != null)
        {
            RawImage raw = rounded_picture_i2.Create(strip.transform, new Vector4(24f, 24f, 24f, 24f));
            raw.texture = premiumTexture;
        }
        Image iconBg = NewImage("icon bg", strip.transform, disc, Color.white, 0f);
        Place(iconBg.rectTransform, 15f, 15.5f, 44f, 44f);
        Image icon = NewImage("icon", iconBg.transform, icSparkles, IconColor, 0f);
        Place(icon.rectTransform, 11f, 11f, 22f, 22f);
        TextMeshProUGUI title = NewText("title", strip.transform, "Create without limits", font600, 17f, Hex("#3A2A22"), TextAlignmentOptions.Left);
        Place(title.rectTransform, 72f, 14f, 220f, 24f);
        TextMeshProUGUI sub = NewText("sub", strip.transform, "Access to all models", font400, 14f, Hex("#7A5646"), TextAlignmentOptions.Left);
        Place(sub.rectTransform, 72f, 38.7f, 220f, 20f);
        Button start = PillButton(strip.transform, cardW - 86f, 16.5f, 73f, 42f, null, "Start");
        start.onClick.AddListener(ShowSubscription);
        Button whole = strip.gameObject.AddComponent<Button>();
        whole.transition = Selectable.Transition.None;
        whole.onClick.AddListener(ShowSubscription);
    }

    // RVA 0x22DFC88
    private void ShowSubscription()
    {
        if (menu != null && menu.bsp != null)
        {
            menu.bsp.SetActive(true);
        }
    }

    // RVA 0x22DE0C4 (closure <>c__DisplayClass81_0 inlined)
    private void Row(RectTransform page, float y, int f, float x0 = 0f, float width = 0f)
    {
        if (width < 0f)
        {
            width = W;
        }
        TextMeshProUGUI titleText = NewText("title " + f, page, FolderTitle(f), font600, 21f, Ink, TextAlignmentOptions.Left);
        Place(titleText.rectTransform, x0 + 22f, y, 300f, 31f);
        SeeAllLink(page, y + 4f, () => ShowCollection(f), width + x0);
        ScrollRect rail = NewScroller("rail " + f, page, false, out RectTransform railContent, homeScroll);
        Place((RectTransform)rail.transform, x0, y + 40f, width, 216.7f);
        List<int> order = FreeFirst(f);
        int count = order.Count;
        int shown = count;
        if (shown > 7)
        {
            shown = 8;
        }
        int baseX;
        bool seeAll;
        int cardCount;
        if (W <= 651f || width < (float)(count * 159 + 31))
        {
            baseX = 146;
            seeAll = true;
            cardCount = shown;
        }
        else
        {
            baseX = -13;
            seeAll = false;
            cardCount = count;
        }
        railContent.sizeDelta = new Vector2(cardCount * 159 + baseX + 44, 216.7f);
        int x = 22;
        for (int i = 0; i < cardCount; i++)
        {
            Card(railContent, x, 4f, 146f, 194.7f, f, order[i], false);
            x += 159;
        }
        if (seeAll)
        {
            SeeAllTile(railContent, cardCount * 159 + 22, 4f, order.Count, () => ShowCollection(f));
        }
    }

    // RVA 0x22DE9FC (static lambdas <>c.<FromPlume>b__82_0/1 inlined)
    private void FromPlume(RectTransform page, float y)
    {
        ScrollRect rail = NewScroller("from plume rail", page, false, out RectTransform railContent, homeScroll);
        Place((RectTransform)rail.transform, 0f, y, W, 221.9f);
        railContent.sizeDelta = new Vector2(778f, 221.9f);
        PlumeCard(railContent, 22f, newModelsTexture, "Soon", "New models", "Coming soon", "New cozy scenes in the works", null);
        PlumeCard(railContent, 271f, bakeryTexture, "Our game", null, "Play on Steam", "Our cozy game", () => Application.OpenURL(SteamUrl));
        PlumeCard(railContent, 520f, plumeTagTexture, "Instagram", "#plume3d", "Share your scenes", "Tag us with <color=#2E9FBF><b>#plume3d</b></color>", () => Application.OpenURL(InstagramUrl));
    }

    // RVA 0x22E0A94 (closure <>c__DisplayClass83_0 inlined)
    private void PlumeCard(RectTransform rail, float x, Texture tex, string tag, string overlay, string title, string sub, Action click)
    {
        Image card = NewImage("card", rail, null, Color.white, 24f);
        Place(card.rectTransform, x, 4f, 236f, 199.9f);
        SoftShadow(card.rectTransform, 13f, 26f, -18f, CardShadow);
        card.raycastTarget = true;
        if (tex != null)
        {
            RectTransform picArea = NewRect("picture area", card.transform);
            Place(picArea, 0f, 0f, 236f, 132f);
            RawImage raw = rounded_picture_i2.Create(picArea, new Vector4(24f, 24f, 0f, 0f));
            raw.texture = tex;
        }
        TextMeshProUGUI tagText = NewText("tag", card.transform, tag, font600, 12f, Ink, TextAlignmentOptions.Center);
        float tagW = tagText.GetPreferredValues(tagText.text).x;
        Image tagBg = NewImage("tag bg", card.transform, null, new Color(1f, 1f, 1f, 0.92f), 12f);
        Place(tagBg.rectTransform, 10f, 10f, (int)tagW + 20f, 24f);
        tagText.transform.SetParent(tagBg.transform, false);
        Stretch(tagText.rectTransform);
        if (overlay != null)
        {
            TextMeshProUGUI overlayText = NewText("overlay", card.transform, overlay, font700, 19f, Color.white, TextAlignmentOptions.Left);
            Place(overlayText.rectTransform, 14f, 98f, 210f, 26f);
        }
        TextMeshProUGUI titleText = NewText("title", card.transform, title, font600, 15.5f, Ink, TextAlignmentOptions.Left);
        Place(titleText.rectTransform, 15f, 142f, 206f, 24f);
        TextMeshProUGUI subText = NewText("sub", card.transform, sub, font400, 13f, Muted, TextAlignmentOptions.Left);
        subText.richText = true;
        Place(subText.rectTransform, 15f, 165f, 206f, 20f);
        if (click != null)
        {
            Button button = card.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => click());
        }
    }

    // RVA 0x22DA580
    public void ShowCollection(int f)
    {
        if (f < 0 || menu == null)
        {
            return;
        }
        if (menu.modellib != null && menu.modellib.folders != null && f < menu.modellib.folders.Length)
        {
            HideCollection();
            currentCollection = f;
            Image back = NewImage("collection back", root, null, Bg, 0f);
            collBack = back.rectTransform;
            Stretch(collBack);
            collRoot = BuildCollection(f, out collScroll, out collFade, out collChips, out collGrid, out collHeader, out collBgImg, out collGridY);
        }
    }

    // RVA 0x22E10C4 (closure <>c__DisplayClass85_0 inlined; heavy register loss, positioning math marked "// ?")
    private RectTransform BuildCollection(int f, out ScrollRect collScroll, out Image collFade, out RectTransform collChips, out RectTransform grid, out CanvasGroup headerGroup, out Image bg, out float gridY)
    {
        collScroll = null;
        collFade = null;
        collChips = null;
        grid = null;
        headerGroup = null;
        bg = null;
        gridY = 0f;
        RectTransform collection = NewRect("collection", root);
        Stretch(collection);
        bg = NewImage("bg", collection, null, Bg, 0f);
        Stretch(bg.rectTransform);
        bg.raycastTarget = true;
        collScroll = NewScroller("page", collection, true, out RectTransform page, null);
        Stretch((RectTransform)collScroll.transform);
        int n = menu.modellib.folders[f].models.Length;
        RectTransform header = NewRect("header", page);
        headerGroup = header.gameObject.AddComponent<CanvasGroup>();
        TextMeshProUGUI titleText = NewText("title", header, FolderTitle(f), font700, 33f, Ink, TextAlignmentOptions.Left);
        Place(titleText.rectTransform, 22f, 133f, W - 44f, 40f);
        TextMeshProUGUI countText = NewText("count", header, Loc.Plural(n, "{0} model", "{0} models"), font600, 14f, OliveDark, TextAlignmentOptions.Left);
        Place(countText.rectTransform, 22f, 180.3f, W - 44f, 21f);
        TextMeshProUGUI descText = NewText("description", header, "", font400, 15f, Muted, TextAlignmentOptions.TopLeft);
        descText.textWrappingMode = TextWrappingModes.Normal;
        descText.overflowMode = TextOverflowModes.Overflow;
        // Measure the tallest folder description so all chip rows share a header height.
        float headH = 0f;
        for (int i = 0; i < menu.modellib.folders.Length; i++)
        {
            pmodellibrary.pfolder folder = menu.modellib.folders[i];
            if (folder == null)
            {
                break;
            }
            if (folder.models != null && folder.models.Length != 0)
            {
                headH = Mathf.Max(headH, DescriptionHeight(descText, i));
            }
        }
        string desc = DescriptionText(f, out Match handle);
        if (desc == null)
        {
            descText.gameObject.SetActive(false);
        }
        else
        {
            descText.text = desc;
            Vector2 pref = descText.GetPreferredValues(descText.text, W - 44f, 2000f);
            Place(descText.rectTransform, 22f, 208.3f, W - 44f, pref.y); // ? height register lost; preferred height used
            if (handle != null && handle.Success)
            {
                string url = "https://www.instagram.com/" + handle.Groups[1].Value + "/";
                InstagramChip(header, 22f, pref.y + 208.3f + 14f, handle.Value, url); // ? y uses measured description height
            }
        }
        ScrollRect chipsScroll = NewScroller("chips", header, false, out RectTransform chipsContent, collScroll);
        headH += 208.3f + 20f;
        Place((RectTransform)chipsScroll.transform, 0f, headH, W, 40f);
        collChips = (RectTransform)chipsScroll.transform;
        // Build a horizontal chip per folder.
        float chipX = 22f;
        float activeChipX = 22f;
        float activeChipW = 0f;
        for (int i = 0; i < menu.modellib.folders.Length; i++)
        {
            pmodellibrary.pfolder folder = menu.modellib.folders[i];
            if (folder == null)
            {
                break;
            }
            if (folder.models != null && folder.models.Length != 0)
            {
                string folderTitle = FolderTitle(i);
                bool active = f == i;
                TextMeshProUGUI chipLabel = NewText("label", chipsContent, folderTitle, font500, 15f, active ? Bg : Ink, TextAlignmentOptions.Center);
                float lw = chipLabel.GetPreferredValues(chipLabel.text).x;
                Image chip = NewImage("chip " + folderTitle, chipsContent, null, active ? Ink : Sunk, 20f);
                float cw = (int)lw + 36f;
                Place(chip.rectTransform, chipX, 0f, cw, 40f);
                chip.raycastTarget = true;
                chipLabel.transform.SetParent(chip.transform, false);
                Stretch(chipLabel.rectTransform);
                int target = i;
                Button chipBtn = chip.gameObject.AddComponent<Button>();
                chipBtn.transition = Selectable.Transition.None;
                chipBtn.onClick.AddListener(() =>
                {
                    if (target != currentCollection)
                    {
                        ShowCollection(target);
                    }
                });
                if (active)
                {
                    activeChipX = chipX;
                    activeChipW = cw;
                }
                chipX += cw + 9f;
            }
        }
        chipsContent.sizeDelta = new Vector2(chipX - 9f + 22f, 40f);
        // ? scroll the chip strip so the active chip is centred, clamped to content bounds
        float maxScroll = Mathf.Max(0f, chipsContent.sizeDelta.x - W);
        float desired = activeChipX + activeChipW * 0.5f - W * 0.5f;
        float off = (desired <= maxScroll) ? desired : maxScroll;
        off = (desired >= 0f) ? off : 0f;
        chipsContent.anchoredPosition = new Vector2(-off, 0f);
        Place(header, 0f, 0f, W, headH + 40f);
        headH += 62f;
        int cols = GridColumns(W, out float gap);
        int rows = (cols != 0) ? (n + cols - 1) / cols : 0;
        grid = NewRect("grid", page);
        Place(grid, 0f, headH, W, rows * 267.3f);
        gridY = headH;
        List<int> order = FreeFirst(f);
        if (n >= 1 && order != null)
        {
            float step = gap + 185.5f;
            for (int i = 0; i < n; i++)
            {
                int m = order[i];
                int col = (cols != 0) ? i / cols : 0;
                Card(grid, step * (i - cols * col) + 22f, col * 267.3f, 185.5f, 247.3f, f, m, true);
            }
        }
        page.sizeDelta = new Vector2(0f, headH + rows * 267.3f - 20f + BottomSpace);
        collFade = NewImage("top fade", collection, fadeTop, Color.white, 0f);
        Place(collFade.rectTransform, 0f, 0f, 430f, 66f);
        collFade.rectTransform.anchorMax = new Vector2(1f, 1f);
        collFade.rectTransform.sizeDelta = new Vector2(0f, 66f);
        collFade.enabled = false;
        RoundButton(collection, 22f, 68.5f, Color.white, icBack, IconColor, HideCollection); // ? iconColor register garbled
        Loc.FitTexts(collection, 0.7f);
        return collection;
    }

    // RVA 0x22E2100
    private string DescriptionText(int f, out Match handle)
    {
        string description = menu.modellib.folders[f].description;
        handle = Match.Empty;
        if (string.IsNullOrEmpty(description))
        {
            return null;
        }
        handle = Regex.Match(description, "@([A-Za-z0-9_](?:[A-Za-z0-9_.]*[A-Za-z0-9_])?)");
        string result = Loc.L(description);
        if (handle.Success)
        {
            result = result.Replace("<b>" + handle.Value + "</b>", "");
            result = result.Replace(handle.Value, "");
            result = result.TrimEnd();
        }
        return result;
    }

    // RVA 0x22E2058
    private float DescriptionHeight(TextMeshProUGUI d, int f)
    {
        string text = DescriptionText(f, out Match match);
        if (text == null)
        {
            return 0f;
        }
        Vector2 pref = d.GetPreferredValues(text, W - 44f, 2000f);
        float extra = (match != null && match.Success) ? 54f : 0f;
        return pref.y + extra; // ? preferred height register lost; pref.y used
    }

    // RVA 0x22DB088
    private void HideCollection()
    {
        reopenCollection = -1;
        currentCollection = -1;
        if (collRoot != null)
        {
            Destroy(collRoot.gameObject);
        }
        collRoot = null;
        collScroll = null;
        collFade = null;
        collChips = null;
        collGrid = null;
        collHeader = null;
        collBgImg = null;
        if (collBack != null)
        {
            Destroy(collBack.gameObject);
        }
        collBack = null;
        if (peek != null)
        {
            Destroy(peek.gameObject);
        }
        peek = null;
        peekDir = 0;
        swSide = false;
        animT = -1f;
        settleT = -1f;
    }

    // RVA 0x22E272C
    private bool SwipeNotTap()
    {
        if (collRoot == null)
        {
            return false;
        }
        if (animT >= 0f || swSide)
        {
            return true;
        }
        Pointer pointer = Pointer.current;
        if (pointer == null)
        {
            return false;
        }
        // ? InputSystem internals accessed by raw field in the dump; press + position on the current pointer
        if (pointer.press.wasPressedThisFrame)
        {
            return false;
        }
        float threshold = 30f;
        if (Screen.dpi > 0f)
        {
            threshold = Screen.dpi * 0.08f;
        }
        Vector2 delta = pointer.position.ReadValue() - pressPos;
        return threshold < delta.magnitude;
    }

    // RVA 0x22E2884
    private int NeighbourCollection(int f, int dir)
    {
        int i = f + dir;
        while (i >= 0)
        {
            if (i >= menu.modellib.folders.Length)
            {
                return -1;
            }
            GameObject[] models = menu.modellib.folders[i].models;
            if (models != null && models.Length != 0)
            {
                return i;
            }
            i += dir;
        }
        return -1;
    }

    // RVA 0x22DA708
    // ? Gesture handler with very tangled decompiled control flow and lost registers. This is a structural
    //   reconstruction of the horizontal collection-swipe logic; exact branch order and the swScale/commit-width
    //   math are approximate.
    private void CollectionSwipe()
    {
        Pointer pointer = Pointer.current;
        if (animT >= 0f)
        {
            if (pointer == null || !pointer.press.wasPressedThisFrame)
            {
                AnimateSwipe();
                return;
            }
            FinishSwipe();
        }
        bool pressed = pointer != null && pointer.press.isPressed;
        bool dragging = pressed && collRoot != null;
        Vector2 p = (pointer != null && (pressed || swDown)) ? pointer.position.ReadValue() : swStart;
        if (!swDown && dragging)
        {
            swStart = p;
            pressPos = p;
            swSide = false;
            swOffset = 0f;
            swSpeed = 0f;
            float sf = 1f;
            Canvas canvas = root.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                sf = canvas.rootCanvas.scaleFactor;
            }
            swBlocked = true;
            swScale = sf * root.localScale.x; // ? canvas scaleFactor x object scale
            EventSystem es = EventSystem.current;
            if (es != null)
            {
                List<RaycastResult> results = new List<RaycastResult>();
                PointerEventData ped = new PointerEventData(EventSystem.current);
                ped.position = p;
                EventSystem.current.RaycastAll(ped, results);
                if (results.Count > 0)
                {
                    Transform hit = results[0].gameObject.transform;
                    if (hit.IsChildOf(collRoot))
                    {
                        swBlocked = collChips != null && hit.IsChildOf(collChips);
                    }
                    else
                    {
                        swBlocked = true;
                    }
                }
            }
        }
        swDown = dragging;
        if (swBlocked)
        {
            return;
        }
        if (dragging)
        {
            float dx = p.x - swStart.x;
            if (!swSide)
            {
                float thr = 30f;
                if (Screen.dpi > 0f)
                {
                    thr = Screen.dpi * 0.08f;
                }
                if (Mathf.Abs(dx) < thr || Mathf.Abs(dx) < Mathf.Abs(p.y - swStart.y) * 1.5f)
                {
                    return;
                }
                swSide = true;
                swStart.x += (dx >= 0f) ? thr : -thr;
                collScroll.enabled = false;
                dx = p.x - swStart.x;
            }
            dx /= swScale;
            int dir = (dx < 0f) ? 1 : -1;
            if (dir != peekDir)
            {
                Peek(dir);
            }
            float move = (peek == null) ? dx * 0.3f : dx;
            float dt = Time.unscaledDeltaTime;
            if (dt > 0f)
            {
                swSpeed += ((move - swOffset) / dt - swSpeed) * 0.5f;
            }
            MoveSwipe(move);
        }
        else if (swSide)
        {
            float speed = swSpeed;
            bool commit = Mathf.Abs(speed) > 700f && Mathf.Sign(speed) == Mathf.Sign(swOffset);
            float width = root.rect.width; // ? swipe-commit width register lost
            if (peek != null)
            {
                animFrom = swOffset;
                if (width * 0.25f < Mathf.Abs(swOffset))
                {
                    commit = true;
                }
                animTo = commit ? width * -peekDir : 0f;
            }
            else
            {
                animTo = 0f;
                animFrom = swOffset;
            }
            animT = 0f;
        }
    }

    // RVA 0x22E2B08
    private void Peek(int dir)
    {
        if (peek != null)
        {
            Destroy(peek.gameObject);
        }
        peek = null;
        peekDir = dir;
        int f = NeighbourCollection(currentCollection, dir);
        peekColl = f;
        if (f < 0)
        {
            return;
        }
        peek = BuildCollection(f, out peekScroll, out peekFade, out peekChips, out peekGrid, out peekHeader, out peekBg, out peekGridY);
        if (peekBg != null)
        {
            peekBg.enabled = false;
            if (peekHeader != null)
            {
                peekHeader.alpha = 0f;
                peekHeader.blocksRaycasts = false;
                if (peekScroll != null)
                {
                    peekScroll.enabled = false;
                    if (collScroll != null && collScroll.content != null && peekScroll.content != null)
                    {
                        peekScroll.content.anchoredPosition = new Vector2(0f, collScroll.content.anchoredPosition.y);
                        if (root != null && peekGrid != null)
                        {
                            peekGrid.anchoredPosition = new Vector2(root.rect.width * peekDir, -collGridY);
                        }
                    }
                }
            }
        }
    }

    // RVA 0x22E2D24
    private void MoveSwipe(float x)
    {
        swOffset = x;
        float width = root.rect.width;
        if (collGrid != null)
        {
            collGrid.anchoredPosition = new Vector2(x, -collGridY);
            if (peek != null && peekGrid != null)
            {
                peekGrid.anchoredPosition = new Vector2(width * peekDir + x, -collGridY);
            }
            float frac = (peek != null) ? Mathf.Clamp01(Mathf.Abs(x) / width) : 0f;
            if (collHeader != null)
            {
                collHeader.alpha = 1f - frac;
                if (peek != null && peekHeader != null)
                {
                    peekHeader.alpha = frac;
                }
            }
        }
    }

    // RVA 0x22E2930
    private void AnimateSwipe()
    {
        if (settleT >= 0f)
        {
            Settle();
            return;
        }
        animT += Time.unscaledDeltaTime / 0.32f;
        float e = Mathf.Clamp01(animT);
        float eased = Mathf.Clamp01(1f - Mathf.Pow(1f - e, 3f));
        MoveSwipe(animFrom + (animTo - animFrom) * eased);
        if (e < 1f)
        {
            return;
        }
        if (animTo != 0f)
        {
            settleT = 0f;
            settleFrom = collGridY;
            return;
        }
        animT = -1f;
        swSide = false;
        if (peek != null)
        {
            Destroy(peek.gameObject);
        }
        peek = null;
        peekDir = 0;
        if (collGrid != null)
        {
            collGrid.anchoredPosition = new Vector2(0f, -collGridY);
            if (collScroll != null)
            {
                collScroll.enabled = true;
            }
        }
    }

    // RVA 0x22E28EC
    private void FinishSwipe()
    {
        animT = 1f;
        AnimateSwipe();
        if (settleT < 0f)
        {
            return;
        }
        settleT = 1f;
        Settle();
    }

    // RVA 0x22E2ED4
    private void Settle()
    {
        settleT += Time.unscaledDeltaTime * 4f;
        if (peekGrid == null)
        {
            return;
        }
        float e = Mathf.Clamp01(settleT);
        float eased = Mathf.Clamp01(1f - Mathf.Pow(1f - e, 3f));
        peekGrid.anchoredPosition = new Vector2(0f, -(settleFrom + eased * (peekGridY - settleFrom)));
        if (e < 1f)
        {
            return;
        }
        settleT = -1f;
        animT = -1f;
        swSide = false;
        if (collRoot != null)
        {
            Destroy(collRoot.gameObject);
            collRoot = peek;
            collScroll = peekScroll;
            collFade = peekFade;
            collChips = peekChips;
            collGrid = peekGrid;
            collHeader = peekHeader;
            collBgImg = peekBg;
            collGridY = peekGridY;
            currentCollection = peekColl;
            if (collBgImg != null)
            {
                collBgImg.enabled = true;
                if (collHeader != null)
                {
                    collHeader.blocksRaycasts = true;
                    if (collGrid != null)
                    {
                        collGrid.anchoredPosition = new Vector2(0f, -collGridY);
                        if (collScroll != null)
                        {
                            collScroll.enabled = true;
                            peek = null;
                            peekDir = 0;
                        }
                    }
                }
            }
        }
    }

    // RVA 0x22E024C (closure <>c__DisplayClass126_0 inlined)
    private void Card(RectTransform parent, float x, float y, float w, float h, int f, int m, bool progress = false)
    {
        Image card = NewImage("card" + m, parent, null, Sunk, 24f);
        Place(card.rectTransform, x, y, w, h);
        SoftShadow(card.rectTransform, 13f, 26f, -18f, CardShadow);
        card.raycastTarget = true;
        Picture(card.transform, f, m, new Vector4(24f, 24f, 24f, 24f), false);
        LockBadge(card.transform, w, f, m);
        if (progress)
        {
            int pct = PercentOf(f, m);
            if (pct > 0 && pct < 100)
            {
                // ? fill colour and progress fraction registers garbled; Olive fill + pct/100 inferred
                Image bar = Bar(card.transform, 13f, h - 19f, w - 26f, new Color(1f, 1f, 1f, 0.5f), Olive, pct / 100f);
                BarOverPicture(bar, card.transform);
            }
        }
        Button button = card.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => OpenModel(f, m, button));
    }

    // RVA 0x22E05B8 (closure <>c__DisplayClass127_0 inlined)
    private void SeeAllTile(RectTransform parent, float x, float y, int count, Action click)
    {
        Image tile = NewImage("see all", parent, null, Sunk, 24f);
        Place(tile.rectTransform, x, y, 146f, 194.7f);
        tile.raycastTarget = true;
        TextMeshProUGUI countText = NewText("count", tile.transform, count.ToString(), font700, 33f, Ink, TextAlignmentOptions.Center);
        Place(countText.rectTransform, 0f, 44f, 146f, 40f);
        TextMeshProUGUI modelsText = NewText("models", tile.transform, Loc.Plural(count, "model", "models"), font500, 14f, Muted, TextAlignmentOptions.Center);
        Place(modelsText.rectTransform, 0f, 84f, 146f, 20f);
        Image button = NewImage("button", tile.transform, null, Olive, 18f);
        Place(button.rectTransform, 25.8f, 110f, 94.4f, 36f);
        SoftShadow(button.rectTransform, 9f, 18f, -9f, OliveShadow);
        TextMeshProUGUI label = NewText("label", button.transform, "See all", font600, 14f, Color.white, TextAlignmentOptions.Left);
        Place(label.rectTransform, 14f, 0f, 60f, 36f);
        Image chev = NewImage("chev", button.transform, icChev, Color.white, 0f);
        Place(chev.rectTransform, 70f, 11f, 14f, 14f);
        Button btn = tile.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(() => click());
    }

    // RVA 0x22DFD50 (closure <>c__DisplayClass128_0 inlined)
    private void SeeAllLink(RectTransform page, float y, Action click, float right = 0f)
    {
        RectTransform rt = NewRect("see all link", page);
        if (right < 0f)
        {
            right = W;
        }
        Place(rt, right - 112f, y - 6f, 90f, 35f);
        rt.gameObject.AddComponent<CanvasRenderer>();
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        TextMeshProUGUI label = NewText("label", rt, "See all", font500, 15f, OliveDark, TextAlignmentOptions.Right);
        Place(label.rectTransform, 0f, 6f, 72f, 23f);
        Image chev = NewImage("chev", rt, icChev, OliveDark, 0f);
        Place(chev.rectTransform, 74f, 9.5f, 16f, 16f);
        Button btn = rt.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(() => click());
    }

    // RVA 0x22DF064
    private void Picture(Transform parent, int f, int m, Vector4 radius, bool white = false)
    {
        RawImage img = rounded_picture_i2.Create(parent, radius);
        if (white)
        {
            menu.ui2_load_white_preview(img, f, m);
        }
        else
        {
            menu.ui2_load_preview(img, f, m);
        }
        rawimage_async_load loader = img.GetComponent<rawimage_async_load>();
        if (loader != null)
        {
            loader.keepLoaded = true; // ? offset-noisy bool; keepLoaded fits an always-visible preview
        }
    }

    // RVA 0x22DF054
    public static Vector4 Round(float r)
    {
        // ? decompiler returned garbage registers; by name and use (a uniform corner radius) this is Vector4(r,r,r,r)
        return new Vector4(r, r, r, r);
    }

    // RVA 0x22DEE14
    public Image SoftShadow(RectTransform target, float offY, float blur, float spread, Color color)
    {
        if (softShadow == null)
        {
            return null;
        }
        Image img = NewImage("shadow", target.parent, softShadow, color, 0f);
        float half = blur * 0.5f;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 24f / half;
        RectTransform rt = img.rectTransform;
        float grow = half + half + spread;
        // ? the decompiler conflated several registers here; the get/set pattern copies target's layout
        rt.anchorMin = target.anchorMin;
        rt.anchorMax = target.anchorMax;
        rt.pivot = target.pivot;
        Vector2 size = target.sizeDelta;
        rt.sizeDelta = new Vector2(size.x + grow + grow, size.y + grow + grow);
        Vector2 pos = target.anchoredPosition;
        Vector2 pivot = target.pivot;
        rt.anchoredPosition = new Vector2(pos.x + grow * (pivot.x + pivot.x - 1f), pos.y + (grow * (pivot.y + pivot.y - 1f) - offY));
        rt.SetSiblingIndex(target.GetSiblingIndex());
        return img;
    }

    // RVA 0x22DF698
    private void LockBadge(Transform parent, float w, int f, int m)
    {
        if (!menu.ui2_is_locked(f, m))
        {
            return;
        }
        Image badge = NewImage("lock", parent, disc, new Color(0.1568628f, 0.1176471f, 0.09803922f, 0.5f), 0f);
        Place(badge.rectTransform, w - 44f, 12f, 32f, 32f);
        Image icon = NewImage("icon", badge.transform, icLock, Color.white, 0f);
        Place(icon.rectTransform, 8f, 8f, 16f, 16f);
    }

    // RVA 0x22DF498
    public Image Bar(Transform parent, float x, float y, float w, Color back, Color fill, float t)
    {
        Image bar = NewImage("bar", parent, null, back, 3f);
        Place(bar.rectTransform, x, y, w, 6f);
        if (t > 0f)
        {
            Image fillImg = NewImage("fill", bar.transform, null, fill, 3f);
            float frac = (t <= 1f) ? t : 1f;
            if (t < 0f)
            {
                frac = 0f;
            }
            float fw = Mathf.Max(frac * w, 6f);
            Place(fillImg.rectTransform, 0f, 0f, fw, 6f);
        }
        return bar;
    }

    // RVA 0x22E30F8
    public static void BarOverPicture(Image bar, Transform card)
    {
        bar_contrast_i2 contrast = bar.gameObject.AddComponent<bar_contrast_i2>();
        contrast.source = card.GetComponentInChildren<RawImage>(true);
    }

    // RVA 0x22DCAA4 (lambda <>c__DisplayClass135_0.<RoundButton>b__0 inlined)
    public Button RoundButton(Transform parent, float x, float y, Color bgColor, Sprite icon, Color iconColor, Action click)
    {
        Image btn = NewImage("button", parent, disc, bgColor, 0f);
        Place(btn.rectTransform, x, y, 48f, 48f);
        float dr = bgColor.r - Olive.r;
        float dg = bgColor.g - Olive.g;
        float db = bgColor.b - Olive.b;
        float da = bgColor.a - Olive.a;
        float offY;
        float blur;
        float spread;
        Color shadowColor;
        if (dr * dr + dg * dg + db * db + da * da >= 1E-10f)
        {
            offY = 7f;
            blur = 15f;
            spread = -11f;
            shadowColor = new Color(0.2745098f, 0.1764706f, 0.1176471f, 0.5019608f);
        }
        else
        {
            offY = 9f;
            blur = 18f;
            spread = -9f;
            shadowColor = OliveShadow;
        }
        SoftShadow(btn.rectTransform, offY, blur, spread, shadowColor);
        btn.raycastTarget = true;
        if (icon != null)
        {
            Image ic = NewImage("icon", btn.transform, icon, iconColor, 0f);
            Place(ic.rectTransform, 12f, 12f, 24f, 24f);
        }
        Button button = btn.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        if (click != null)
        {
            button.onClick.AddListener(() => click());
        }
        return button;
    }

    // RVA 0x22E2364 (closure <>c__DisplayClass137_0 inlined)
    private void InstagramChip(Transform parent, float x, float y, string label, string url)
    {
        if (icInstagram == null)
        {
            icInstagram = Resources.Load<Sprite>("ui2/instagram");
        }
        Image chip = NewImage("instagram", parent, null, Sunk, 20f);
        chip.raycastTarget = true;
        TextMeshProUGUI lbl = NewText("label", chip.transform, label, font600, 15f, Ink, TextAlignmentOptions.Left);
        float textW = lbl.GetPreferredValues(lbl.text).x;
        Place(chip.rectTransform, x, y, (int)textW + 44f + 18f, 40f);
        Image icon = NewImage("icon", chip.transform, icInstagram, IconColor, 0f);
        Place(icon.rectTransform, 16f, 10f, 20f, 20f);
        Place(lbl.rectTransform, 44f, 0f, (int)textW + 4f, 40f);
        lbl.alignment = TextAlignmentOptions.Left;
        Button button = chip.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => Application.OpenURL(url));
    }

    // RVA 0x22DF8D0
    private Button PillButton(Transform parent, float x, float y, float w, float h, Sprite icon, string label)
    {
        Image btn = NewImage("button", parent, null, Olive, h * 0.5f);
        btn.raycastTarget = true;
        TextMeshProUGUI lbl = NewText("label", btn.transform, label, font600, 15f, Color.white, TextAlignmentOptions.Center);
        float textW = (int)lbl.GetPreferredValues(lbl.text).x;
        float content = (icon != null) ? textW + 25f : textW;
        float needed = content + 36f;
        float actualW = (needed <= w + 2f) ? w : needed;
        float shift = (needed <= w + 2f) ? 0f : needed - w;
        Place(btn.rectTransform, x - shift, y, actualW, h);
        SoftShadow(btn.rectTransform, 11f, 22f, -11f, OliveShadow);
        if (icon != null)
        {
            float iconX = (actualW - content) * 0.5f;
            Image ic = NewImage("icon", btn.transform, icon, Color.white, 0f);
            Place(ic.rectTransform, iconX, (h - 18f) * 0.5f, 18f, 18f);
            lbl.alignment = TextAlignmentOptions.Left;
            Place(lbl.rectTransform, iconX + 25f, 0f, textW + 4f, h);
        }
        else
        {
            Stretch(lbl.rectTransform);
        }
        Button button = btn.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        return button;
    }

    // RVA 0x22E31D0
    private void OpenModel(int f, int m, Button source)
    {
        if (SwipeNotTap())
        {
            return;
        }
        reopenCollection = currentCollection;
        menu.ui2_open_model(f, m, source);
    }

    // RVA 0x22E3288
    private void OpenModelFresh(int f, int m, Button source)
    {
        cam3dmanager cam = cam3dmanager.me;
        GameObject prev = (cam != null) ? cam.active_model : null;
        OpenModel(f, m, source);
        if (cam == null || cam.active_model == null || cam.active_model == prev)
        {
            return;
        }
        p_model_info info = cam.active_model.GetComponent<p_model_info>();
        if (info == null)
        {
            return;
        }
        if (cam.is_locked_preview)
        {
            info.myitems?.Clear();
            cam.resetmodel(false);
            return;
        }
        if (cam.screen_openmodel == null || !cam.screen_openmodel.activeSelf)
        {
            return;
        }
        info.myitems?.Clear();
        cam.resetmodel(true);
        cam.screen_openmodel.SetActive(false);
        Camera cameraComponent = cam.GetComponent<Camera>();
        if (cameraComponent != null)
        {
            cameraComponent.enabled = true;
            if (cam.screen3d != null)
            {
                cam.screen3d.SetActive(true);
            }
        }
    }

    // RVA 0x22E0064
    private List<int> FreeFirst(int f)
    {
        GameObject[] models = menu.modellib.folders[f].models;
        int count = models.Length;
        List<int> free = new List<int>();
        List<int> locked = new List<int>();
        for (int i = 0; i < count; i++)
        {
            if (menu.ui2_is_locked(f, i))
            {
                locked.Add(i);
            }
            else
            {
                free.Add(i);
            }
        }
        free.AddRange(locked);
        return free;
    }

    // RVA 0x22E31A8
    private bool IsLocked(int f, int m)
    {
        return menu.ui2_is_locked(f, m);
    }

    // RVA 0x22DF820
    public string FolderTitle(int f)
    {
        string name = menu.modellib.folders[f].name;
        return (name == "Challenge") ? "Challenges" : name;
    }

    // RVA 0x22DF3E0
    public string DisplayName(int f, int m)
    {
        return ModelDisplayName(menu.modellib.folders[f].models[m]);
    }

    // RVA 0x22E352C
    public static string ModelDisplayName(GameObject go)
    {
        p_model_info info = go.GetComponent<p_model_info>();
        if (info != null && !string.IsNullOrEmpty(info.p_name)) // ? display-name field read at a noisy offset; p_name fits
        {
            return Loc.L(info.p_name);
        }
        string name = go.name;
        if (name.StartsWith("R_"))
        {
            name = go.name.Substring(2);
        }
        string[] parts = name.Split(new char[] { '_', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = char.ToUpperInvariant(parts[i][0]).ToString() + parts[i].Substring(1);
        }
        return Loc.L(string.Join(" ", parts));
    }

    // RVA 0x22DF1A8
    public int PercentOf(int f, int m)
    {
        string name = menu.modellib.folders[f].models[m].name;
        scene_container sc = scene_container.me;
        if (sc != null)
        {
            scene_container.InProgress[] inProgress = sc.inProgress;
            if (inProgress != null)
            {
                for (int i = 0; i < inProgress.Length; i++)
                {
                    if (inProgress[i].modelName == name)
                    {
                        string key = "i2pct_" + name;
                        if (PlayerPrefs.HasKey(key))
                        {
                            return PlayerPrefs.GetInt("i2pct_" + name);
                        }
                        return DiskPercent(menu.modellib.folders[f].models[m]);
                    }
                }
            }
        }
        return -1;
    }

    // RVA 0x22E381C
    private int DiskPercent(GameObject prefab)
    {
        string fileName = prefab.name;
        SavedParts(prefab, fileName, out int colored, out int all);
        if (all < 1)
        {
            return 0;
        }
        float pct = colored * 100f / all;
        return (int)pct; // ? decompile guards against an infinity cast returning int.MinValue
    }

    // RVA 0x22E392C
    public static void SavedParts(GameObject prefab, string fileName, out int colored, out int all)
    {
        colored = 0;
        all = 0;
        // The whole body is inside an exception-table range that falls back to the zeroed counts.
        try
        {
            string path = Path.Combine(Application.persistentDataPath, fileName + ".json");
            if (!File.Exists(path))
            {
                return;
            }
            string json = File.ReadAllText(path);
            if (json.Length <= 1)
            {
                return;
            }
            SavedModel model = JsonUtility.FromJson<SavedModel>(json);
            if (model == null || model.myitems == null || model.myitems.Count == 0)
            {
                return;
            }
            HashSet<string> noCount = new HashSet<string>();
            material_default_set[] sets = prefab.GetComponentsInChildren<material_default_set>(true);
            for (int i = 0; i < sets.Length; i++)
            {
                if (!sets[i].Counts)
                {
                    noCount.Add(sets[i].name);
                }
            }
            HashSet<string> backgrounds = new HashSet<string>();
            background_colored[] bgs = prefab.GetComponentsInChildren<background_colored>(true);
            for (int i = 0; i < bgs.Length; i++)
            {
                backgrounds.Add(bgs[i].name);
            }
            for (int i = 0; i < model.myitems.Count; i++)
            {
                SavedItem item = model.myitems[i];
                if (!noCount.Contains(item.name))
                {
                    all++;
                    Color clean = backgrounds.Contains(item.name) ? cam3dmanager.me.clean_background_color : cam3dmanager.me.clean_model_color;
                    if (Mathf.Abs(item.color.r - clean.r) + Mathf.Abs(item.color.g - clean.g) + Mathf.Abs(item.color.b - clean.b) >= 0.003f)
                    {
                        colored++;
                    }
                }
            }
        }
        catch
        {
            // ? exception swallowed; counts fall back to whatever was tallied before the failure
        }
    }

    // RVA 0x22DCE44
    // Two-pass daily rotation: pass 0 counts eligible (unlocked, not the skipped) models; pass 1 picks the one at
    // (days since 2024-01-01) % count.
    private bool TodaysPick(int skipF, int skipM, out int pf, out int pm)
    {
        pf = -1;
        pm = -1;
        if (menu == null)
        {
            throw new System.NullReferenceException(); // ? decompiler NRE path
        }
        pmodellibrary lib = menu.modellib;
        int pass = 0;
        int count = 0;
        while (true)
        {
            int target;
            if (count < 1)
            {
                target = 0;
            }
            else
            {
                double days = (DateTime.Today - new DateTime(2024, 1, 1)).TotalDays;
                target = (int)(days % count);
            }
            if (lib == null || lib.folders == null)
            {
                throw new System.NullReferenceException();
            }
            count = 0;
            int folder;
            for (folder = 0; folder < lib.folders.Length; folder++)
            {
                if (lib.folders[folder].models != null)
                {
                    for (int model = 0; model < lib.folders[folder].models.Length; model++)
                    {
                        if ((folder != skipF || skipM != model) && !menu.ui2_is_locked(folder, model))
                        {
                            if (pass == 1 && count == target)
                            {
                                pf = folder;
                                pm = model;
                                return folder < lib.folders.Length;
                            }
                            count++;
                        }
                    }
                }
            }
            if (count == 0 || ++pass == 2)
            {
                return folder < lib.folders.Length;
            }
        }
    }

    // RVA 0x22DF664
    public static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString(h, out Color color);
        return color;
    }

    // RVA 0x22DC140
    public static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    // RVA 0x22DCA10
    public static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
    }

    // RVA 0x22DB78C
    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // RVA 0x22DC2B4
    public Image NewImage(string name, Transform parent, Sprite sprite, Color color, float radius = 0f)
    {
        RectTransform rt = NewRect(name, parent);
        rt.gameObject.AddComponent<CanvasRenderer>();
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        if (radius > 0f && rounded != null)
        {
            img.sprite = rounded;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 66f / radius;
        }
        return img;
    }

    // RVA 0x22E3E94
    public RawImage NewRaw(string name, Transform parent)
    {
        RectTransform rt = NewRect(name, parent);
        rt.gameObject.AddComponent<CanvasRenderer>();
        RawImage raw = rt.gameObject.AddComponent<RawImage>();
        raw.raycastTarget = false;
        return raw;
    }

    // RVA 0x22DC7E0
    public TextMeshProUGUI NewText(string name, Transform parent, string text, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align = default)
    {
        RectTransform rt = NewRect(name, parent);
        rt.gameObject.AddComponent<CanvasRenderer>();
        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.margin = Vector4.zero;
        tmp.raycastTarget = false;
        tmp.text = Loc.L(text);
        return tmp;
    }

    // RVA 0x22DC488
    public ScrollRect NewScroller(string name, Transform parent, bool vertical, out RectTransform content, ScrollRect parentScroll)
    {
        RectTransform rt = NewRect(name, parent);
        ScrollRect scroll;
        if (parentScroll != null)
        {
            nested_scroll_rect nested = rt.gameObject.AddComponent<nested_scroll_rect>();
            nested.parentScroll = parentScroll;
            scroll = nested;
        }
        else
        {
            scroll = rt.gameObject.AddComponent<ScrollRect>();
        }
        rt.gameObject.AddComponent<RectMask2D>();
        rt.gameObject.AddComponent<CanvasRenderer>();
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        content = NewRect("content", rt);
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(vertical ? 1f : 0f, 1f);
        content.pivot = new Vector2(0f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        scroll.viewport = rt;
        scroll.content = content;
        scroll.vertical = vertical;
        scroll.movementType = ScrollRect.MovementType.Elastic;
        scroll.horizontal = !vertical;
        scroll.inertia = true;
        scroll.decelerationRate = 0.135f;
        scroll.scrollSensitivity = 20f;
        return scroll;
    }
}
