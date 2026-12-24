// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/palette_library_user_ui.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class palette_library_user_ui : MonoBehaviour
{
    public palette_library_user pal_lib_usr;

    public GameObject PaletteButton;

    public GameObject PaletteButton_Add;

    public ScrollRect scrollRect;

    public Transform contentContainer;

    public GameObject u_paletteEditor;

    public Image[] upalette_edit_colors;

    public TMP_InputField upalette_edit_name;

    public TMP_Text upalette_edit_name_label;

    public GameObject confirmButton;

    public GameObject deleteConfirmDialog;

    public TMP_Text deleteConfirmText;

    public Button deleteConfirmYes;

    public Button deleteConfirmNo;

    public GameObject paletteEditorSaveButton;

    public GameObject nameConfirmDialog;

    public TMP_Text nameConfirmText;

    public Button nameConfirmYes;

    public Button nameConfirmNo;

    public TMP_Text paletteEditorHintText;

    private int pendingDeleteIndex = -1;

    private int editingOriginalIndex = -1;

    private bool editingIsNewPalette;

    private List<GameObject> placedButtons = new List<GameObject>();

    public palette_library_user.palette_user_element tmp_user_pal;

    public int active_user_pal_edit_idx;

    public static palette_library_user_ui me;

    private bool initialized;

    // RVA 0x232AA10
    private void Start()
    {
        me = this;
        if (deleteConfirmDialog != null)
        {
            deleteConfirmDialog.SetActive(false);
            if (deleteConfirmYes != null)
            {
                deleteConfirmYes.onClick.RemoveAllListeners();
                deleteConfirmYes.onClick.AddListener(OnDeleteConfirmYes);
            }
            if (deleteConfirmNo != null)
            {
                deleteConfirmNo.onClick.RemoveAllListeners();
                deleteConfirmNo.onClick.AddListener(OnDeleteConfirmNo);
            }
        }
        if (nameConfirmDialog != null)
        {
            nameConfirmDialog.SetActive(false);
            if (nameConfirmYes != null)
            {
                nameConfirmYes.onClick.RemoveAllListeners();
                nameConfirmYes.onClick.AddListener(OnNameConfirmYes);
            }
            if (nameConfirmNo != null)
            {
                nameConfirmNo.onClick.RemoveAllListeners();
                nameConfirmNo.onClick.AddListener(OnNameConfirmNo);
            }
        }
    }

    // RVA 0x232AD7C
    private void Update()
    {
        if (!initialized && Time.time > 0.1f)
        {
            initialized = true;
            ApplyActiveUserPaletteToScene();
            RebuildList();
            gameObject.SetActive(false);
        }
    }

    // RVA 0x232AF0C (confirm/add listeners are <RebuildList>b__30_1 / b__30_0, bodies identical to ConfirmUserPaletteSelection / AddPaletteSlot)
    public void RebuildList()
    {
        foreach (GameObject button in placedButtons)
        {
            if (button != null)
            {
                Object.Destroy(button);
            }
        }
        placedButtons.Clear();
        if (pal_lib_usr == null)
        {
            return;
        }
        if (confirmButton != null)
        {
            Button b = confirmButton.GetComponent<Button>();
            if (b != null)
            {
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() => ConfirmUserPaletteSelection());
            }
            confirmButton.SetActive(false);
        }
        int index = 0;
        while (pal_lib_usr.user_palette_lib != null)
        {
            if (index >= pal_lib_usr.user_palette_lib.Length)
            {
                GameObject addItem = Object.Instantiate(PaletteButton_Add, contentContainer);
                addItem.GetComponent<Button>().onClick.AddListener(() => AddPaletteSlot());
                placedButtons.Add(addItem);
                UpdateSelectionVisuals();
                SortFavouritesFirst();
                return;
            }
            GameObject item = Object.Instantiate(PaletteButton, contentContainer);
            SetupPaletteItem(item, index);
            placedButtons.Add(item);
            index++;
        }
    }

    // RVA 0x2328F20
    public void SortFavouritesFirst()
    {
        List<Transform> cards = new List<Transform>();
        foreach (GameObject button in placedButtons)
        {
            if (button != null && button.GetComponent<palette_library_element>() != null)
            {
                cards.Add(button.transform);
            }
        }
        if (cards.Count > 1)
        {
            int minSibling = int.MaxValue;
            foreach (Transform card in cards)
            {
                int si = card.GetSiblingIndex();
                if (si <= minSibling)
                {
                    minSibling = si;
                }
            }
            List<Transform> sorted = new List<Transform>(cards);
            sorted.Sort((Transform a, Transform c) =>
            {
                int ra = palette_usage_stats.FavouriteRank(a.GetComponent<palette_library_element>().m_name);
                int rc = palette_usage_stats.FavouriteRank(c.GetComponent<palette_library_element>().m_name);
                if ((ra ^ rc) < 0)
                {
                    return (ra >= 0) ? -1 : 1;
                }
                if (ra < 0 || ra == rc)
                {
                    return cards.IndexOf(a).CompareTo(cards.IndexOf(c));
                }
                return ra.CompareTo(rc);
            });
            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].SetSiblingIndex(minSibling + i);
            }
        }
    }

    // RVA 0x232B3FC (click/edit/remove handlers are <>c__DisplayClass32_0 lambdas b__0/b__1/b__2)
    private void SetupPaletteItem(GameObject item, int index)
    {
        palette_library_element element = item.GetComponent<palette_library_element>();
        palette_library_user.palette_user_element source = pal_lib_usr.user_palette_lib[index];
        if (element == null)
        {
            return;
        }
        element.m_name = source.name;
        for (int i = 0; i < 6; i++)
        {
            element.m_pal[i] = source.m_pal[i];
        }
        element.update_my_ui();
        if (confirmButton != null)
        {
            element.confirmButton = confirmButton;
            confirmButton.SetActive(false);
        }
        Button mainButton = item.GetComponent<Button>();
        if (mainButton == null)
        {
            return;
        }
        mainButton.onClick.RemoveAllListeners();
        Button itemButton = item.GetComponent<Button>();
        if (itemButton == null)
        {
            return;
        }
        itemButton.onClick.AddListener(() =>
        {
            SwipeReveal sr = item.GetComponent<SwipeReveal>();
            if (sr != null && sr.ConsumeWasDragging())
            {
                return;
            }
            OnPaletteItemClicked(index, element);
        });
        SwipeReveal reveal = item.GetComponent<SwipeReveal>();
        if (reveal != null && scrollRect != null)
        {
            reveal.parentScrollRect = scrollRect;
        }
        Button[] childButtons = item.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < childButtons.Length; i++)
        {
            Button child = childButtons[i];
            if (child.name == "edit_palette")
            {
                child.onClick.RemoveAllListeners();
                child.onClick.AddListener(() =>
                {
                    SwipeReveal.CloseAll();
                    OpenPaletteEditor(index);
                });
            }
            else if (child.name == "remove_now" || child.name == "remove")
            {
                child.onClick.RemoveAllListeners();
                child.onClick.AddListener(() =>
                {
                    SwipeReveal.CloseAll();
                    ShowDeleteConfirmation(index);
                });
            }
        }
    }

    // RVA 0x232B8EC
    private void UpdateSelectionVisuals()
    {
        for (int index = 0; index < placedButtons.Count; index++)
        {
            GameObject button = placedButtons[index];
            Image image = button.GetComponent<Image>();
            if (image == null)
            {
                break;
            }
            // ? highlight the active palette's button; the last (add) slot is skipped unless the library is empty.
            bool isSelected = pal_lib_usr.activepaletteelement == index;
            if (!(index == placedButtons.Count - 1 && pal_lib_usr.user_palette_lib.Length != 0))
            {
                // ? decompiler dropped the selected/unselected Color args to Image.set_color here
                image.color = isSelected ? image.color : new Color(0f, 0f, 0f, 0f);
            }
        }
    }

    // RVA 0x232BA48
    private void OnPaletteItemClicked(int index, palette_library_element element)
    {
        SwipeReveal.CloseAll();
        element.SelectThisPalette();
        pal_lib_usr.activepaletteelement = index;
        UpdateSelectionVisuals();
    }

    // RVA 0x232BA90
    public void ConfirmUserPaletteSelection()
    {
        int index = pal_lib_usr.activepaletteelement;
        if (index < 0 || index >= pal_lib_usr.user_palette_lib.Length)
        {
            return;
        }
        palette_library_user.palette_user_element element = pal_lib_usr.user_palette_lib[index];
        for (int i = 0; i < 6; i++)
        {
            scene_container.me.m_pal[i] = element.m_pal[i];
        }
        scene_container.me.update_manual_color_from_palette();
        scene_container.me.jumppalette(0);
        if (index < placedButtons.Count)
        {
            palette_library_element ple = placedButtons[index].GetComponent<palette_library_element>();
            if (ple != null)
            {
                scene_container.me.jumppaletteCustom(ple.paletteui_elements);
            }
        }
        palette_library_user.saveinternalprogressdata();
        palette_library_element.ClearSelection();
    }

    // RVA 0x232BC94
    private void ShowDeleteConfirmation(int index)
    {
        if (deleteConfirmDialog == null)
        {
            RemovePaletteSlot(index);
            return;
        }
        pendingDeleteIndex = index;
        if (deleteConfirmText != null && index < pal_lib_usr.user_palette_lib.Length && pal_lib_usr.user_palette_lib[index] != null)
        {
            deleteConfirmText.text = pal_lib_usr.user_palette_lib[index].name;
        }
        deleteConfirmDialog.SetActive(true);
    }

    // RVA 0x232BEA4
    public void OnDeleteConfirmYes()
    {
        int index = pendingDeleteIndex;
        if (index >= 0)
        {
            RemovePaletteSlot(index);
            pendingDeleteIndex = -1;
        }
        if (deleteConfirmDialog != null)
        {
            deleteConfirmDialog.SetActive(false);
        }
    }

    // RVA 0x232BF44
    public void OnDeleteConfirmNo()
    {
        pendingDeleteIndex = -1;
        if (deleteConfirmDialog != null)
        {
            deleteConfirmDialog.SetActive(false);
        }
    }

    // RVA 0x232BFD4
    private void AddPaletteSlot()
    {
        List<palette_library_user.palette_user_element> list = pal_lib_usr.user_palette_lib.ToList();
        palette_library_user.palette_user_element newElement = new palette_library_user.palette_user_element();
        newElement.m_pal = new scene_container.Pmaterial[6];
        for (int i = 0; i < 6; i++)
        {
            newElement.m_pal[i] = new scene_container.Pmaterial(Color.white, 0f, 0f, Color.black, false);
        }
        newElement.name = "Palette " + pal_lib_usr.user_palette_lib.Length;
        list.Add(newElement);
        pal_lib_usr.user_palette_lib = list.ToArray();
        pal_lib_usr.activepaletteelement = pal_lib_usr.user_palette_lib.Length - 1;
        RebuildList();
        int idx = pal_lib_usr.activepaletteelement;
        editingIsNewPalette = true;
        editingOriginalIndex = idx;
        tmp_user_pal = DeepCopyPalette(pal_lib_usr.user_palette_lib[idx]);
        if (u_paletteEditor != null)
        {
            u_paletteEditor.SetActive(true);
            UpdatePaletteEditorUI();
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
            {
                scrollRect.verticalNormalizedPosition = 1f;
            }
        }
    }

    // RVA 0x232BDAC
    private void RemovePaletteSlot(int index)
    {
        List<palette_library_user.palette_user_element> list = pal_lib_usr.user_palette_lib.ToList();
        list.RemoveAt(index);
        pal_lib_usr.user_palette_lib = list.ToArray();
        int last = pal_lib_usr.user_palette_lib.Length - 1;
        if (last < pal_lib_usr.activepaletteelement)
        {
            pal_lib_usr.activepaletteelement = Mathf.Max(last, 0);
        }
        palette_library_user.saveinternalprogressdata();
        RebuildList();
    }

    // RVA 0x232C5D0
    private void OpenPaletteEditor(int index)
    {
        pal_lib_usr.activepaletteelement = index;
        editingOriginalIndex = index;
        editingIsNewPalette = false;
        tmp_user_pal = DeepCopyPalette(pal_lib_usr.user_palette_lib[index]);
        if (u_paletteEditor != null)
        {
            u_paletteEditor.SetActive(true);
            UpdatePaletteEditorUI();
        }
    }

    // RVA 0x232C3C8
    public void UpdatePaletteEditorUI()
    {
        if (tmp_user_pal == null || tmp_user_pal.m_pal == null)
        {
            return;
        }
        if (upalette_edit_colors == null || upalette_edit_colors.Length == 0)
        {
            Debug.LogWarning("[palette_library_user_ui] upalette_edit_colors не назначены в инспекторе!", this);
            return;
        }
        int count = Mathf.Min(upalette_edit_colors.Length, tmp_user_pal.m_pal.Length);
        for (int i = 0; i < count; i++)
        {
            upalette_edit_colors[i].color = tmp_user_pal.m_pal[i].color;
        }
        if (upalette_edit_name != null)
        {
            upalette_edit_name.text = tmp_user_pal.name;
        }
        if (upalette_edit_name_label != null)
        {
            upalette_edit_name_label.text = tmp_user_pal.name;
        }
        UpdateSaveButtonVisibility();
        UpdateEditorHint();
    }

    // RVA 0x232C90C
    public void set_active_palette_name_tmp(string what)
    {
        tmp_user_pal.name = what;
        UpdatePaletteEditorUI();
    }

    // RVA 0x232C934
    public void set_active_user_pal_edit_idx(int idx)
    {
        active_user_pal_edit_idx = idx;
        if (tmp_user_pal != null && tmp_user_pal.m_pal != null)
        {
            cam3dmanager.me.user_color = tmp_user_pal.m_pal[active_user_pal_edit_idx].color;
            cam3dmanager.ColorToHSV(tmp_user_pal.m_pal[active_user_pal_edit_idx].color, out float h, out float s, out float v);
            cam3dmanager.me.user_color_r = h;
            cam3dmanager.me.user_color_g = s;
            cam3dmanager.me.user_color_b = v;
            cam3dmanager.me.set_visual_colors_of_color_setter();
        }
    }

    // RVA 0x232CA5C
    public void set_active_user_pal_edit_color(Color color)
    {
        if (tmp_user_pal != null && tmp_user_pal.m_pal != null)
        {
            tmp_user_pal.m_pal[active_user_pal_edit_idx].color = color;
            tmp_user_pal.m_pal[active_user_pal_edit_idx].set = true;
            UpdatePaletteEditorUI();
        }
    }

    // RVA 0x232CAD0
    public void save_active_palette()
    {
        int index = editingOriginalIndex;
        if (index >= 0 && index < pal_lib_usr.user_palette_lib.Length)
        {
            pal_lib_usr.user_palette_lib[index] = tmp_user_pal;
        }
        editingIsNewPalette = false;
        editingOriginalIndex = -1;
        palette_library_user.saveinternalprogressdata();
        RebuildList();
    }

    // RVA 0x232CB74
    public void close_palette_editor()
    {
        if (editingIsNewPalette)
        {
            int index = editingOriginalIndex;
            if (index >= 0 && index < pal_lib_usr.user_palette_lib.Length)
            {
                scene_container.Pmaterial[] pal = pal_lib_usr.user_palette_lib[index].m_pal;
                bool anySet = false;
                for (int i = 0; i < pal.Length; i++)
                {
                    if (pal[i].set)
                    {
                        anySet = true;
                        break;
                    }
                }
                if (!anySet)
                {
                    RemovePaletteSlot(index);
                }
            }
        }
        tmp_user_pal = null;
        editingOriginalIndex = -1;
        editingIsNewPalette = false;
        if (u_paletteEditor != null)
        {
            u_paletteEditor.SetActive(false);
        }
    }

    // RVA 0x232C2AC
    private palette_library_user.palette_user_element DeepCopyPalette(palette_library_user.palette_user_element source)
    {
        palette_library_user.palette_user_element copy = new palette_library_user.palette_user_element();
        copy.name = source.name;
        copy.m_pal = new scene_container.Pmaterial[source.m_pal.Length];
        for (int i = 0; i < source.m_pal.Length; i++)
        {
            copy.m_pal[i] = source.m_pal[i];
        }
        return copy;
    }

    // RVA 0x232C650
    private void UpdateSaveButtonVisibility()
    {
        if (paletteEditorSaveButton == null || tmp_user_pal == null)
        {
            return;
        }
        scene_container.Pmaterial[] pal = tmp_user_pal.m_pal;
        int setCount = 0;
        while (setCount < pal.Length && pal[setCount].set)
        {
            setCount++;
        }
        paletteEditorSaveButton.SetActive(pal.Length <= setCount);
    }

    // RVA 0x232CC3C
    public void on_save_button_clicked()
    {
        string paletteName = tmp_user_pal.name;
        if (paletteName != null)
        {
            paletteName = paletteName.Trim();
            bool isDefaultName = false;
            if (paletteName.StartsWith("Palette "))
            {
                isDefaultName = int.TryParse(paletteName.Substring(8), out int _);
            }
            if (string.IsNullOrEmpty(paletteName) || isDefaultName)
            {
                if (nameConfirmDialog == null)
                {
                    AutoNameAndSave();
                    return;
                }
                if (nameConfirmText != null)
                {
                    nameConfirmText.text = Loc.L("Are you sure you want to save it without a name?");
                }
                nameConfirmDialog.SetActive(true);
                nameConfirmDialog.transform.SetAsLastSibling();
                return;
            }
        }
        save_active_palette();
        if (u_paletteEditor != null)
        {
            u_paletteEditor.SetActive(false);
        }
    }

    // RVA 0x232CE1C
    private void AutoNameAndSave()
    {
        int maxNum = 0;
        for (int i = 0; i < pal_lib_usr.user_palette_lib.Length; i++)
        {
            string n = pal_lib_usr.user_palette_lib[i].name;
            if (n != null && n.StartsWith("Palette #") && int.TryParse(n.Substring(9), out int num) && num > maxNum)
            {
                maxNum = num;
            }
        }
        tmp_user_pal.name = "Palette #" + (maxNum + 1);
        save_active_palette();
        if (u_paletteEditor != null)
        {
            u_paletteEditor.SetActive(false);
        }
    }

    // RVA 0x232CF60
    public void OnNameConfirmYes()
    {
        if (nameConfirmDialog != null)
        {
            nameConfirmDialog.SetActive(false);
        }
        AutoNameAndSave();
    }

    // RVA 0x232CFE4
    public void OnNameConfirmNo()
    {
        if (nameConfirmDialog != null)
        {
            nameConfirmDialog.SetActive(false);
        }
    }

    // RVA 0x232C734
    private void UpdateEditorHint()
    {
        if (paletteEditorHintText == null || tmp_user_pal == null)
        {
            return;
        }
        scene_container.Pmaterial[] pal = tmp_user_pal.m_pal;
        if (pal == null)
        {
            return;
        }
        int setCount = 0;
        for (int i = 0; i < pal.Length; i++)
        {
            if (pal[i].set)
            {
                setCount++;
            }
        }
        paletteEditorHintText.gameObject.SetActive(true);
        string key;
        if (setCount < 6)
        {
            if (setCount < 2)
            {
                key = "Press the circle to add the color";
            }
            else if (setCount == 2)
            {
                key = "Change the already assigned color by pressing on the circle again";
            }
            else
            {
                key = "Assign all colors to create a palette. Give it a great name";
            }
        }
        else
        {
            key = "All colors are set. Give it a great name and save it";
        }
        paletteEditorHintText.text = Loc.L(key);
    }

    // RVA 0x232ADE8
    private void ApplyActiveUserPaletteToScene()
    {
        if (pal_lib_usr.user_palette_lib.Length == 0)
        {
            return;
        }
        int index = pal_lib_usr.activepaletteelement;
        if (index < 0 || index >= pal_lib_usr.user_palette_lib.Length)
        {
            return;
        }
        for (int i = 0; i < 6; i++)
        {
            scene_container.me.m_pal[i] = pal_lib_usr.user_palette_lib[index].m_pal[i];
        }
        scene_container.me.update_manual_color_from_palette();
    }

    // RVA 0x232D06C
    public void update_userpal_from_paleditor()
    {
        int index = pal_lib_usr.activepaletteelement;
        if (index < 0 || index >= pal_lib_usr.user_palette_lib.Length)
        {
            return;
        }
        for (int i = 0; i < 6; i++)
        {
            pal_lib_usr.user_palette_lib[index].m_pal[i] = scene_container.material_combined[i];
        }
        palette_library_user.saveinternalprogressdata();
        RebuildList();
    }

    // RVA 0x232D17C
    public void update_palette_editor_ui()
    {
        // ? compiler inlined UpdatePaletteEditorUI() here (identical body, same metadata-init flag)
        UpdatePaletteEditorUI();
    }

    // RVA 0x232D180
    public palette_library_user_ui()
    {
    }
}
