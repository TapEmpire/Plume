// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/my_works_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class my_works_i2 : MonoBehaviour
{
    public model_menu_manager_2 menu;

    public discover_home kit;

    public Button oldMenuButton;

    public CanvasGroup[] oldVisuals;

    public Sprite icFrame;

    private const float GridTop = 183f;

    private const float CardW = 185.5f;

    private const float CardH = 247.3f;

    private float W = 430f;

    private float colGap = 15f;

    private Vector2 builtSize;

    private int cols = 2;

    private const float BottomSpace = 170f;

    private static int tab;

    private RectTransform root;

    private ScrollRect scroll;

    private Image topFade;

    private const float TabsY = 123f;

    private Image stickBack;

    private bool buildPending;

    private bool removeWasOpen;

    private bool swipeDown;

    private Vector2 swipeStart;

    private GameObject question;

    // RVA 0x22E7308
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
                }
            }
        }
        buildPending = true;
    }

    // RVA 0x22E73FC
    private void Update()
    {
        if (buildPending && scene_container.me != null && cam3dmanager.me != null
            && menu != null && menu.modellib != null && kit != null)
        {
            buildPending = false;
            Build(false);
        }
        if (root != null && discover_home.Resized(root, ref builtSize))
        {
            Build(true);
        }
        bool questionOpen = question != null && question.activeSelf;
        if (removeWasOpen && !questionOpen && root != null)
        {
            Build(true);
        }
        removeWasOpen = questionOpen;
        if (topFade != null && scroll != null && scroll.content != null)
        {
            topFade.enabled = scroll.content.anchoredPosition.y > 8f;
        }
        Swipe(questionOpen);
    }

    // RVA 0x22E7DB0
    private void Swipe(bool blocked)
    {
        Pointer pointer = Pointer.current;
        if (pointer == null || root == null)
        {
            return;
        }
        ButtonControl press = pointer.press;
        bool pressed = press.isPressed;
        Vector2 pos = pointer.position.ReadValue();
        if (pressed)
        {
            if (!swipeDown)
            {
                swipeStart = pos;
            }
        }
        else if (swipeDown && !blocked)
        {
            float dx = pos.x - swipeStart.x;
            float threshold = (Screen.dpi <= 0f) ? 120f : (Screen.dpi * 0.35f);
            if (threshold < Mathf.Abs(dx) && Mathf.Abs(pos.y - swipeStart.y) * 2f < Mathf.Abs(dx))
            {
                int newTab = (dx < 0f) ? 1 : 0;
                if (tab != newTab)
                {
                    tab = newTab;
                    Build(false);
                }
            }
        }
        swipeDown = pressed;
    }

    // RVA 0x22E7700
    private void Build(bool keepScroll)
    {
        float scrollY = 0f;
        if (keepScroll && scroll != null && scroll.content != null)
        {
            scrollY = scroll.content.anchoredPosition.y;
        }
        if (root != null)
        {
            UnityEngine.Object.Destroy(root.gameObject);
        }
        root = discover_home.NewRect("works", base.transform);
        discover_home.Stretch(root);
        W = discover_home.FitToScreen(root, true, float.MaxValue);
        Rect parentRect = ((RectTransform)root.parent).rect;
        // ? the decompiler lost which Rect components fed builtSize; width/height is the natural read
        builtSize = new Vector2(parentRect.width, parentRect.height);
        cols = discover_home.GridColumns(W, out colGap);
        Image bg = kit.NewImage("bg", root, null, discover_home.Bg, 0f);
        discover_home.Stretch(bg.rectTransform);
        bg.raycastTarget = true;
        scroll = kit.NewScroller("page", root, true, out RectTransform page, null);
        discover_home.Stretch((RectTransform)scroll.transform);
        float contentHeight = (tab == 0) ? Gallery(page) : InProgress(page);
        page.sizeDelta = new Vector2(0f, contentHeight + BottomSpace);
        page.anchoredPosition = new Vector2(0f, scrollY);
        stickBack = kit.NewImage("header backdrop", root, null, discover_home.Bg, 0f);
        discover_home.Place(stickBack.rectTransform, 0f, 0f, 430f, 171f);
        stickBack.rectTransform.anchorMax = new Vector2(1f, 1f);
        stickBack.rectTransform.sizeDelta = new Vector2(0f, 171f);
        stickBack.raycastTarget = true;
        Color white = new Color(1f, 1f, 1f, 1f);
        topFade = kit.NewImage("top fade", root, kit.fadeTop, white, 0f);
        discover_home.Place(topFade.rectTransform, 0f, 171f, 430f, 18f);
        topFade.rectTransform.anchorMax = new Vector2(1f, 1f);
        topFade.rectTransform.sizeDelta = new Vector2(0f, 18f);
        topFade.enabled = false;
        TextMeshProUGUI title = kit.NewText("title", root, "My works", kit.font700, 31f, discover_home.Ink, TextAlignmentOptions.Left);
        discover_home.Place(title.rectTransform, 22f, 72f, W - 110f, 40f);
        // ? RoundButton's iconColor was lost (overwritten by the new Action's pointer bits); Ink is the likely value
        kit.RoundButton(root, W - 70f, 68.5f, white, kit.icMenu, discover_home.Ink, delegate
        {
            // <Build>b__26_0
            if (oldMenuButton != null)
            {
                oldMenuButton.onClick.Invoke();
            }
        });
        Tabs(root);
    }

    // RVA 0x22E89E0
    private void Tabs(RectTransform parent)
    {
        Image tabsBg = kit.NewImage("tabs", parent, null, discover_home.Sunk, 14f);
        discover_home.Place(tabsBg.rectTransform, 22f, TabsY, W - 44f, 40f);
        tabsBg.raycastTarget = true;
        Image knob = kit.NewImage("knob", tabsBg.transform, null, new Color(1f, 1f, 1f, 1f), 11f);
        float w = (W - 44f - 6f) * 0.5f;
        float knobX = (tab != 0) ? (w + 3f) : 3f;
        discover_home.Place(knob.rectTransform, knobX, 3f, w, 34f);
        kit.SoftShadow(knob.rectTransform, 3f, 11f, -6f, new Color(0.2745098f, 0.1764706f, 0.1176471f, 0.4509804f));
        string[] names = new string[2] { "Gallery", "In progress" };
        for (int i = 0; i < names.Length; i++)
        {
            int target = i;
            TMP_FontAsset font = (i == tab) ? kit.font600 : kit.font500;
            Color color = (i == tab) ? discover_home.Ink : discover_home.Muted;
            TextMeshProUGUI label = kit.NewText(names[i], tabsBg.transform, names[i], font, 14f, color, TextAlignmentOptions.Center);
            discover_home.Place(label.rectTransform, w * i + 3f, 3f, w, 34f);
            label.raycastTarget = true;
            Button button = label.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(delegate
            {
                // <Tabs>b__0
                if (target != tab)
                {
                    tab = target;
                    Build(false);
                }
            });
        }
    }

    // RVA 0x22E85F8
    private float Gallery(RectTransform page)
    {
        int count = menu.ui2_gallery_refresh();
        if (count == 0)
        {
            Empty(page, icFrame, "Fully finished models are saved here", "Enjoy the display of your beautifully colored masterpieces");
            return 803f;
        }
        for (int i = 0; i < count; i++)
        {
            int index = i;
            menu.ui2_gallery_item(i, out int folder, out int model);
            int row = (cols != 0) ? (i / cols) : 0;
            float x = (colGap + CardW) * (i - row * cols) + 22f;
            float y = row * 295.3f + GridTop;
            Image card = Card(page, "picture" + i.ToString(), x, y);
            RawImage img = Picture(card.transform);
            menu.ui2_gallery_preview(img, i);
            Name(page, x, y, kit.DisplayName(folder, model));
            Button b = card.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            long_press_i2 hold = card.gameObject.AddComponent<long_press_i2>();
            hold.onLongPress = delegate
            {
                // <Gallery>b__0
                AskDelete("Are you sure you want to delete the picture?", delegate
                {
                    // <Gallery>b__2
                    menu.ui2_gallery_remove(index);
                });
            };
            b.onClick.AddListener(delegate
            {
                // <Gallery>b__1
                if (!hold.Consume())
                {
                    menu.ui2_gallery_open(index, b);
                }
            });
        }
        int rows = (cols != 0) ? ((count + cols - 1) / cols) : 0;
        return (rows - 1) * 295.3f + GridTop + 275.3f;
    }

    // RVA 0x22E7F68
    private float InProgress(RectTransform page)
    {
        List<Vector2Int> items = new List<Vector2Int>();
        scene_container.InProgress[] inProgress = scene_container.me.inProgress;
        if (inProgress != null)
        {
            for (int i = 0; i < inProgress.Length; i++)
            {
                if (menu.modellib.FindModelByName(inProgress[i].folderName, inProgress[i].modelName, out int folderIdx, out int modelIdx)
                    && menu.ui2_in_progress_on_disk(inProgress[i].modelName))
                {
                    items.Add(new Vector2Int(folderIdx, modelIdx));
                }
            }
        }
        if (items.Count == 0)
        {
            Empty(page, kit.icBrush, "Models you've started are kept here", "Come back anytime and continue right where you left off");
            return 803f;
        }
        for (int i = 0; i < items.Count; i++)
        {
            int f = items[i].x;
            int m = items[i].y;
            int row = (cols != 0) ? (i / cols) : 0;
            float x = (colGap + CardW) * (i - row * cols) + 22f;
            float y = row * 296.3f + GridTop;
            Image card = Card(page, "model " + i.ToString(), x, y);
            RawImage img = Picture(card.transform);
            menu.ui2_load_preview(img, f, m);
            int percent = Mathf.Max(0, kit.PercentOf(f, m));
            // ? the Bar fill color and fill fraction were lost (overwritten by MethodInfo pointer bits);
            //   fraction reconstructed as percent/100, fill color flagged
            Image bar = kit.Bar(card.transform, 13f, 228.3f, 159.5f, new Color(1f, 1f, 1f, 0.5f), discover_home.Ink, percent / 100f);
            discover_home.BarOverPicture(bar, card.transform);
            string name = kit.DisplayName(f, m) + "<space=7><size=12.5><color=#8A817C>" + percent.ToString() + "%</color></size>";
            Name(page, x, y, name);
            Button b = card.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            long_press_i2 hold = card.gameObject.AddComponent<long_press_i2>();
            hold.onLongPress = delegate
            {
                // <InProgress>b__0
                AskDelete("Are you sure you want to delete the model?", delegate
                {
                    // <InProgress>b__2
                    menu.ui2_in_progress_remove(f, m);
                });
            };
            b.onClick.AddListener(delegate
            {
                // <InProgress>b__1
                if (!hold.Consume())
                {
                    menu.ui2_open_model(f, m, b);
                }
            });
        }
        int rows = (cols != 0) ? ((items.Count + cols - 1) / cols) : 0;
        return (rows - 1) * 296.3f + GridTop + 276.3f;
    }

    // RVA 0x22E959C
    private void AskDelete(string text, Action yes)
    {
        if (question == null)
        {
            GameObject template = null;
            Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                Transform t = all[i];
                if (t.name == "remove_question" && t.gameObject.scene.IsValid()
                    && t.parent != null && t.parent.name == "Canvas_figma")
                {
                    template = t.gameObject;
                }
            }
            if (template == null)
            {
                Debug.LogWarning("[My works] no remove_question to copy");
                return;
            }
            question = UnityEngine.Object.Instantiate(template, template.transform.parent);
            question.name = "delete_question";
            Button[] buttons = question.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = buttons[i];
                for (int j = 0; j < btn.onClick.GetPersistentEventCount(); j++)
                {
                    btn.onClick.SetPersistentListenerState(j, UnityEventCallState.Off);
                }
                btn.onClick.RemoveAllListeners();
                if (btn.name != "btn_Yes")
                {
                    btn.onClick.AddListener(delegate
                    {
                        // <AskDelete>b__1
                        question.SetActive(false);
                    });
                }
            }
        }
        Transform background = question.transform.Find("background");
        TMP_Text message = background.Find("message").GetComponent<TMP_Text>();
        message.text = Loc.L(text);
        Button yesButton = background.Find("btn_Yes").GetComponent<Button>();
        yesButton.onClick.RemoveAllListeners();
        yesButton.onClick.AddListener(delegate
        {
            // <AskDelete>b__0
            yes();
            question.SetActive(false);
        });
        question.transform.SetAsLastSibling();
        question.SetActive(true);
    }

    // RVA 0x22E9304
    private Image Card(RectTransform page, string name, float x, float y)
    {
        Image card = kit.NewImage(name, page, null, discover_home.Sunk, 24f);
        discover_home.Place(card.rectTransform, x, y, CardW, CardH);
        kit.SoftShadow(card.rectTransform, 13f, 26f, -18f, discover_home.CardShadow);
        card.raycastTarget = true;
        return card;
    }

    // RVA 0x22E942C
    private RawImage Picture(Transform card)
    {
        return rounded_picture_i2.Create(card, new Vector4(24f, 24f, 24f, 24f));
    }

    // RVA 0x22E9494
    private void Name(RectTransform page, float x, float y, string text)
    {
        TextMeshProUGUI label = kit.NewText("name", page, text, kit.font500, 15f, discover_home.Ink, TextAlignmentOptions.Left);
        label.overflowMode = TextOverflowModes.Ellipsis;
        discover_home.Place(label.rectTransform, x + 4f, y + CardH + 7f, 181.5f, 22f);
    }

    // RVA 0x22E8F34
    private void Empty(RectTransform page, Sprite icon, string title, string body)
    {
        TextMeshProUGUI titleText = kit.NewText("empty title", page, title, kit.font600, 18f, discover_home.Ink, TextAlignmentOptions.Top);
        titleText.textWrappingMode = TextWrappingModes.Normal;
        titleText.lineSpacing = -20f;
        float titleH = titleText.GetPreferredValues(titleText.text, 346f, 0f).y;
        TextMeshProUGUI bodyText = kit.NewText("empty text", page, body, kit.font400, 15f, discover_home.Muted, TextAlignmentOptions.Top);
        bodyText.textWrappingMode = TextWrappingModes.Normal;
        float bodyH = bodyText.GetPreferredValues(bodyText.text, 300f, 0f).y;
        Image iconBg = kit.NewImage("empty icon", page, null, discover_home.Sunk, 36f);
        float iconY = (titleH + 88f + 8f + bodyH) * -0.5f + 463f;
        discover_home.Place(iconBg.rectTransform, (W - 72f) * 0.5f, iconY, 72f, 72f);
        if (icon != null)
        {
            Image iconImg = kit.NewImage("icon", iconBg.transform, icon, discover_home.IconColor, 0f);
            discover_home.Place(iconImg.rectTransform, 21f, 21f, 30f, 30f);
        }
        float titleY = iconY + 88f;
        discover_home.Place(titleText.rectTransform, (W - 346f) * 0.5f, titleY, 346f, titleH);
        discover_home.Place(bodyText.rectTransform, (W - 300f) * 0.5f, titleH + titleY + 8f, 300f, bodyH);
    }

    // RVA 0x22E9BC8
    public my_works_i2()
    {
    }
}
