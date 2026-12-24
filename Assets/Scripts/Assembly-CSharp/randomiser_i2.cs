// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/randomiser_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class randomiser_i2 : MonoBehaviour
{
    public vidjet_randomizer randomizer;

    public discover_home kit;

    public Button oldMenuButton;

    public CanvasGroup[] oldVisuals;

    public Sprite icDice;

    public Sprite softShadow;

    private RectTransform root;

    private TextMeshProUGUI nameText;

    private TextMeshProUGUI collectionText;

    private GameObject lockBadge;

    private int shownFolder = -1;

    private int shownModel = -1;

    private bool buildPending;

    private Vector2 builtSize;

    // RVA 0x23107DC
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

    // RVA 0x23108D0
    private void Update()
    {
        if (buildPending && kit != null && kit.menu != null && kit.menu.modellib != null && randomizer != null && randomizer.active_folder >= 0)
        {
            buildPending = false;
            Build();
        }
        if (root == null)
        {
            return;
        }
        if (discover_home.Resized(root, ref builtSize))
        {
            Build();
        }
        if (randomizer != null)
        {
            if (randomizer.active_folder != shownFolder || randomizer.active_model != shownModel)
            {
                ShowPick();
            }
            bool lockActive = randomizer.disable_lock != null && randomizer.disable_lock.activeSelf;
            if (lockBadge != null && lockActive != lockBadge.activeSelf)
            {
                lockBadge.SetActive(lockActive);
            }
        }
    }

    // RVA 0x2310B1C (lambda <Build>b__16_0 at RVA 0x231239C is inlined below as the menu-button click)
    private void Build()
    {
        if (root != null)
        {
            Destroy(root.gameObject);
        }
        root = discover_home.NewRect("randomiser", base.transform);
        discover_home.Stretch(root);
        float w = discover_home.FitToScreen(root, true, float.MaxValue);
        if (root.parent == null)
        {
            return;
        }
        Rect r = ((RectTransform)root.parent).rect;
        // ? registers lost; builtSize is recorded from the parent rect size
        builtSize = new Vector2(r.width, r.height);

        Image bg = kit.NewImage("bg", root, null, discover_home.Bg, 0f);
        discover_home.Stretch(bg.rectTransform);
        bg.raycastTarget = true;

        ScrollRect scroller = kit.NewScroller("page", root, true, out RectTransform content, null);
        discover_home.Stretch((RectTransform)scroller.transform);
        content.sizeDelta = new Vector2(0f, 932f);

        TextMeshProUGUI title = kit.NewText("title", content, "Randomiser", kit.font700, 31f, discover_home.Ink, TextAlignmentOptions.Left);
        discover_home.Place(title.rectTransform, 22f, 72f, w - 110f, 40f);

        // ? menu-button icon tint register lost; IconColor is the plausible value. Click re-fires the old menu button.
        kit.RoundButton(content, w - 70f, 68.5f, Color.white, kit.icMenu, discover_home.IconColor, delegate
        {
            if (oldMenuButton != null)
            {
                oldMenuButton.onClick.Invoke();
            }
        });

        RectTransform column = discover_home.NewRect("column", content);
        column.anchorMax = new Vector2(0.5f, 1f);
        column.anchorMin = new Vector2(0.5f, 1f);
        column.pivot = new Vector2(0.5f, 1f);
        column.sizeDelta = new Vector2(430f, 932f);
        column.anchoredPosition = Vector2.zero;

        BackCard(column, 190.7f, 367.3f, 8f);
        BackCard(column, 240.3f, 367.2f, -7f);
        // ? shadow colour register lost; CardShadow is the plausible value
        Shadow(column, 215.5f, 361.5f, 287f, 383f, 0f, 33f, 55f, -26f, discover_home.CardShadow);

        Image pick = kit.NewImage("pick", column, null, Color.white, 31f);
        discover_home.Place(pick.rectTransform, 72f, 170f, 287f, 383f);
        pick.raycastTarget = true;

        Image pictureArea = kit.NewImage("picture area", pick.transform, null, discover_home.Sunk, 27f);
        discover_home.Place(pictureArea.rectTransform, 4f, 4f, 279f, 375f);
        // ? the Round(27) corner-radius vector was mangled across registers
        RawImage raw = rounded_picture_i2.Create(pictureArea.transform, discover_home.Round(27f));
        rounded_picture_i2 comp = raw.GetComponentInChildren<rounded_picture_i2>();
        if (randomizer != null && comp != null)
        {
            comp.source = randomizer.rawImage;
            lockBadge = LockBadge(pictureArea.transform, 279f);

            Button pickButton = pick.gameObject.AddComponent<Button>();
            pickButton.transition = Selectable.Transition.None;
            // ? UnityAction targets recovered from the init block (open_my_model / randomize_model)
            pickButton.onClick.AddListener(randomizer.open_my_model);

            nameText = kit.NewText("name", column, "", kit.font600, 23f, discover_home.Ink, TextAlignmentOptions.Center);
            nameText.overflowMode = TextOverflowModes.Ellipsis;
            discover_home.Place(nameText.rectTransform, 22f, 578f, 386f, 36f);

            collectionText = kit.NewText("collection", column, "", kit.font400, 15f, discover_home.Muted, TextAlignmentOptions.Center);
            discover_home.Place(collectionText.rectTransform, 22f, 613.6f, 386f, 22.5f);

            // ? Pill text/icon colour args were lost across registers; Ink / IconColor are plausible
            Button shuffle = Pill(column, 44f, discover_home.Sunk, discover_home.Ink, discover_home.IconColor, icDice, "Shuffle");
            shuffle.onClick.AddListener(randomizer.randomize_model);

            Button colorIt = Pill(column, 221.5f, discover_home.Olive, discover_home.Ink, discover_home.IconColor, kit.icBrush, "Color it");
            colorIt.onClick.AddListener(randomizer.open_my_model);

            shownFolder = -1;
            shownModel = -1;
        }
    }

    // RVA 0x2311580
    private void ShowPick()
    {
        int f = randomizer.active_folder;
        int m = randomizer.active_model;
        shownFolder = f;
        shownModel = m;
        nameText.text = kit.DisplayName(f, m);
        collectionText.text = kit.FolderTitle(shownFolder);
    }

    // RVA 0x231160C
    private void BackCard(RectTransform page, float cx, float cy, float angle)
    {
        // ? shadow colour register lost; CardShadow is the plausible value
        Shadow(page, cx, cy, 271f, 362f, angle, 22f, 44f, -24f, discover_home.CardShadow);
        Image card = kit.NewImage("deck card", page, null, discover_home.Sunk, 29f);
        RectTransform rt = card.rectTransform;
        rt.anchorMax = new Vector2(0f, 1f);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(271f, 362f);
        rt.anchoredPosition = new Vector2(cx, -cy);
        rt.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    // RVA 0x23117DC
    private void Shadow(RectTransform page, float cx, float cy, float w, float h, float angle, float offY, float blur, float spread, Color color)
    {
        if (softShadow == null)
        {
            return;
        }
        Image img = kit.NewImage("shadow", page, softShadow, color, 0f);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 24f / (blur * 0.5f);
        RectTransform rt = img.rectTransform;
        rt.anchorMax = new Vector2(0f, 1f);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        float grow = blur * 0.5f * 4f;
        float fullW = spread + spread + w;
        float fullH = spread + spread + h;
        rt.sizeDelta = new Vector2(grow + fullW, grow + fullH);
        Quaternion rot = Quaternion.Euler(0f, 0f, angle);
        // ? the rotated offset (0, -offY, 0) shifted by (cx, -cy)
        Vector3 off = rot * new Vector3(0f, -offY, 0f);
        rt.anchoredPosition = new Vector2(off.x + cx, off.y - cy);
        rt.localRotation = rot;
    }

    // RVA 0x2311E38
    private GameObject LockBadge(Transform parent, float w)
    {
        Image badge = kit.NewImage("lock", parent, kit.disc, new Color(0.1568628f, 0.1176471f, 0.09803922f, 0.5f), 0f);
        discover_home.Place(badge.rectTransform, w - 44f, 12f, 32f, 32f);
        Image icon = kit.NewImage("icon", badge.transform, kit.icLock, Color.white, 0f);
        discover_home.Place(icon.rectTransform, 8f, 8f, 16f, 16f);
        badge.gameObject.SetActive(false);
        return badge.gameObject;
    }

    // RVA 0x2311FCC
    private Button Pill(RectTransform page, float x, Color back, Color textColor, Color iconColor, Sprite icon, string label)
    {
        Image bg = kit.NewImage(label, page, null, back, 28f);
        discover_home.Place(bg.rectTransform, x, 668f, 164.5f, 56f);
        float dr = back.r - discover_home.Olive.r;
        float dg = back.g - discover_home.Olive.g;
        float db = back.b - discover_home.Olive.b;
        float da = back.a - discover_home.Olive.a;
        if (da * da + db * db + dr * dr + dg * dg < 1E-10f)
        {
            kit.SoftShadow(bg.rectTransform, 11f, 22f, -11f, discover_home.OliveShadow);
        }
        bg.raycastTarget = true;
        TextMeshProUGUI txt = kit.NewText("label", bg.transform, label, kit.font600, 17f, textColor, TextAlignmentOptions.Left);
        float prefW = txt.GetPreferredValues(txt.text).x;
        float ix = (164.5f - ((float)(int)prefW + 30f)) * 0.5f;
        if (icon != null)
        {
            Image ic = kit.NewImage("icon", bg.transform, icon, iconColor, 0f);
            discover_home.Place(ic.rectTransform, ix, 17.5f, 21f, 21f);
        }
        discover_home.Place(txt.rectTransform, ix + 30f, 0f, (float)(int)prefW + 4f, 56f);
        Button btn = bg.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        return btn;
    }
}
