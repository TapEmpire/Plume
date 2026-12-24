// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/palette_library_element.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class palette_library_element : MonoBehaviour
{
    public string m_name;

    public scene_container.Pmaterial[] m_pal;

    public Image[] paletteui_elements;

    public TextMeshProUGUI nametext;

    public GameObject confirm_ui_dlg;

    public GameObject palette_selected;

    public bool useSelectionAnimation = true;

    public bool isNew;

    public GameObject newBadge;

    public GameObject confirmButton;

    public string hexPaletteInput;

    private static palette_library_element currentlySelected;

    // .cctor initializers (RVA 0x2329674)
    private static readonly Color StarOff = new Color(0.3529412f, 0.2588235f, 0.1960784f, 0.4509804f);

    private static readonly Color StarOn = new Color(0.9490196f, 0.6509804f, 0.227451f, 1f);

    private static Sprite starOutline;

    private static Sprite starFill;

    private Image favStar;

    // RVA 0x2326BBC
    public void SelectThisPalette()
    {
        MarkAsSeen();
        if (!useSelectionAnimation)
        {
            return;
        }
        if (currentlySelected != null && currentlySelected != this)
        {
            if (currentlySelected.palette_selected != null)
            {
                currentlySelected.palette_selected.SetActive(false);
            }
        }
        if (palette_selected != null)
        {
            palette_selected.SetActive(true);
        }
        currentlySelected = this;
        if (confirmButton != null)
        {
            confirmButton.SetActive(true);
        }
    }

    // RVA 0x2326E30
    public bool IsNewForUser()
    {
        return isNew && !palette_usage_stats.IsSeen(m_name);
    }

    // RVA 0x2326EE8
    public void RefreshNewBadge()
    {
        if (newBadge == null)
        {
            return;
        }
        newBadge.SetActive(isNew && !palette_usage_stats.IsSeen(m_name));
    }

    // RVA 0x2326D98
    private void MarkAsSeen()
    {
        if (isNew)
        {
            palette_usage_stats.MarkSeen(m_name);
            if (newBadge != null)
            {
                newBadge.SetActive(false);
            }
        }
    }

    // RVA 0x2327020
    private void OnEnable()
    {
        if (newBadge == null)
        {
            return;
        }
        newBadge.SetActive(isNew && !palette_usage_stats.IsSeen(m_name));
    }

    // RVA 0x2327024
    public static void ConfirmSelection()
    {
        if (currentlySelected != null)
        {
            currentlySelected.ApplyPaletteToMain();
            ClearSelection();
        }
    }

    // RVA 0x2327254
    public static void ClearSelection()
    {
        if (currentlySelected == null)
        {
            return;
        }
        if (currentlySelected.confirmButton != null)
        {
            currentlySelected.confirmButton.SetActive(false);
        }
        if (currentlySelected.palette_selected != null)
        {
            currentlySelected.palette_selected.SetActive(false);
        }
        currentlySelected = null;
    }

    // RVA 0x23270EC
    private void ApplyPaletteToMain()
    {
        palette_usage_stats.Register(m_name);
        scene_container sc = cam3dmanager.me.GetComponent<scene_container>();
        sc.m_pal = (scene_container.Pmaterial[])m_pal.Clone();
        cam3dmanager.me.GetComponent<scene_container>().update_manual_color_from_palette();
        scene_container.me.jumppaletteCustom(paletteui_elements);
    }

    // RVA 0x232787C
    public void set_palette_to_user()
    {
        scene_container sc = cam3dmanager.me.GetComponent<scene_container>();
        sc.u_pal = (scene_container.Pmaterial[])m_pal.Clone();
        cam3dmanager.me.GetComponent<scene_container>().update_manual_color_from_palette();
        scene_container.me.jumppalette(1);
    }

    // RVA 0x2327C58
    public void update_my_ui()
    {
        if (nametext == null)
        {
            return;
        }
        nametext.text = m_name;
        if (paletteui_elements == null)
        {
            return;
        }
        for (int i = 0; i < paletteui_elements.Length; i++)
        {
            Image img = paletteui_elements[i];
            img.color = m_pal[i].color;
            // each element's non-colour material props are normalized to defaults.
            m_pal[i].metalness = 0f;
            m_pal[i].gloss = 0.2f;
            m_pal[i].emission = new Color(0f, 0f, 0f, 1f);
        }
    }

    // RVA 0x2327D50
    private void CreateFavStar()
    {
        if (starOutline == null)
        {
            starOutline = Resources.Load<Sprite>("ui2/star_fav_outline");
        }
        if (starFill == null)
        {
            starFill = Resources.Load<Sprite>("ui2/star_fav_fill");
        }
        if (starOutline == null || paletteui_elements == null || paletteui_elements.Length == 0)
        {
            return;
        }
        // ? the layout math below (sizeDelta / anchoredPosition) was heavily register-garbled; it is a
        //   best-effort reading. The object graph it builds (fav-star button + child star image) is clear.
        RectTransform firstRect = paletteui_elements[0].rectTransform;
        RectTransform lastRect = paletteui_elements[paletteui_elements.Length - 1].rectTransform;
        Rect lastR = lastRect.rect;
        Vector2 lastAnchored = lastRect.anchoredPosition;
        Vector2 lastPivot = lastRect.pivot;
        Vector2 firstAnchored = firstRect.anchoredPosition;

        GameObject starContainer = new GameObject("fav star", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        starContainer.layer = gameObject.layer;
        RectTransform containerRect = (RectTransform)starContainer.transform;
        float starSize = lastR.height * 0.82f;
        containerRect.SetParent(firstRect.parent, false);
        containerRect.anchorMax = new Vector2(1f, 1f);
        containerRect.anchorMin = new Vector2(1f, 1f);
        containerRect.pivot = new Vector2(0.5f, 0.5f);
        containerRect.sizeDelta = new Vector2(lastR.height * 1.1f, lastR.height * 1.1f);
        // ? exact offset formula lost; positions the star to the side of the palette row.
        containerRect.anchoredPosition = new Vector2(firstAnchored.x - starSize * 0.5f, lastAnchored.y + lastR.height * (0.5f - lastPivot.y));
        starContainer.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

        GameObject star = new GameObject("star", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        star.layer = gameObject.layer;
        RectTransform starRect = (RectTransform)star.transform;
        starRect.SetParent(containerRect, false);
        starRect.sizeDelta = new Vector2(starSize, starSize);
        favStar = star.GetComponent<Image>();
        favStar.raycastTarget = false;
        favStar.preserveAspect = true;
        Button button = starContainer.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(ToggleFavourite);
        RefreshFavStar();
    }

    // RVA 0x2328648
    private void RefreshFavStar()
    {
        if (favStar == null)
        {
            return;
        }
        int rank = palette_usage_stats.FavouriteRank(m_name);
        Sprite sprite = (rank >= 0 && starFill != null) ? starFill : starOutline;
        favStar.sprite = sprite;
        favStar.color = (rank < 0) ? StarOff : StarOn;
    }

    // RVA 0x23288CC
    private void ToggleFavourite()
    {
        int rank = palette_usage_stats.FavouriteRank(m_name);
        palette_usage_stats.SetFavourite(m_name, rank < 0);
        RefreshFavStar();
        if (rank < 0)
        {
            HapticService.PlaySuccess();
        }
        if (cam3dmanager.me != null)
        {
            cam3dmanager.me.tween_bouncescale_active(favStar.gameObject, 1.3f, 0f, 0.1f);
        }
        palette_library_sorter sorter = GetComponentInParent<palette_library_sorter>();
        if (sorter != null)
        {
            sorter.SortNow(false);
        }
        else
        {
            palette_library_user_ui userUi = GetComponentInParent<palette_library_user_ui>();
            if (userUi != null)
            {
                userUi.SortFavouritesFirst();
            }
        }
    }

    // RVA 0x2329418
    private void Start()
    {
        update_my_ui();
        CreateFavStar();
        if (useSelectionAnimation && palette_selected != null)
        {
            palette_selected.SetActive(false);
        }
    }

    // RVA 0x23294B8
    private void Update()
    {
    }

    // RVA 0x23294BC
    private void OnValidate()
    {
        gameObject.name = m_name;
    }

    // RVA 0x23294E4
    public void ImportHexPalette(string hexList)
    {
        char[] separator = new char[2] { '\n', '\r' };
        string[] lines = hexList.Split(separator, System.StringSplitOptions.RemoveEmptyEntries);
        int count = Mathf.Min(m_pal.Length, lines.Length);
        for (int i = 0; i < count; i++)
        {
            if (ColorUtility.TryParseHtmlString(lines[i], out Color c))
            {
                m_pal[i].color = c;
                m_pal[i].metalness = 0f;
                m_pal[i].gloss = 0.2f;
                m_pal[i].emission = new Color(0f, 0f, 0f, 1f);
            }
        }
        update_my_ui();
    }

    // RVA 0x232965C
    public void ImportFromInput()
    {
        ImportHexPalette(hexPaletteInput);
    }

    // RVA 0x2329664
    public palette_library_element()
    {
    }
}
