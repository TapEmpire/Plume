// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/tab_bar_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class tab_bar_i2 : MonoBehaviour
{
    public GameObject[] screens;

    public GameObject readThis;

    public discover_home discover;

    public GameObject bar;

    public Image[] pills;

    public Image[] icons;

    public TMP_Text[] labels;

    private static readonly int[] TabScreen = new int[3] { 0, 2, 4 };

    private static readonly Color On = new Color(0.4235294f, 0.4745098f, 0.2509804f, 1f);

    private static readonly Color Off = new Color(0.3529412f, 0.2588235f, 0.1960784f, 1f);

    private static readonly Color PillOn = new Color(0.9176471f, 0.9333333f, 0.8588235f, 1f);

    private int shownTab;

    private Vector2 barFitFor;

    private Canvas coloringCanvas;

    // RVA 0x2314D10
    private void Update()
    {
        if (bar != null)
        {
            RectTransform barRect = (RectTransform)bar.transform;
            if (barFitFor == Vector2.zero || discover_home.Resized(barRect, ref barFitFor))
            {
                discover_home.FitToScreen(barRect, false, 650f);
                Rect rect = ((RectTransform)barRect.parent).rect;
                // ? the decompiler lost which Rect components fed barFitFor (s2/s3); width/height is the natural read
                barFitFor = new Vector2(rect.width, rect.height);
            }
        }
        int found = -1;
        for (int i = screens.Length - 1; i >= 0; i--)
        {
            if (screens[i] != null && screens[i].activeInHierarchy)
            {
                found = i;
                break;
            }
        }
        if (bar != null && (found >= 0) != bar.activeSelf)
        {
            bar.SetActive(found >= 0);
        }
        bool messagePanelHidden = true;
        if (cam3dmanager.me != null && cam3dmanager.me.message_panel != null)
        {
            messagePanelHidden = !cam3dmanager.me.message_panel.gameObject.activeInHierarchy;
        }
        HideColoringScreen(found >= 0 && messagePanelHidden);
        int target;
        if (found < 0)
        {
            target = -1;
        }
        else
        {
            // ? the 4-entry jump table (screen index 2..5 -> tab) is raw data not in the dump; values inferred
            //   from TabScreen = {0, 2, 4}: each tab owns its screen and the detail screen that follows it
            switch (found)
            {
                case 2:
                case 3:
                    target = 1;
                    break;
                case 4:
                case 5:
                    target = 2;
                    break;
                default:
                    target = 0;
                    break;
            }
        }
        if (target == shownTab)
        {
            return;
        }
        shownTab = target;
        for (int i = 0; i < 3; i++)
        {
            if (pills != null && i < pills.Length && pills[i] != null)
            {
                pills[i].color = (i == target) ? PillOn : new Color(1f, 1f, 1f, 0f);
            }
            if (icons != null && i < icons.Length && icons[i] != null)
            {
                icons[i].color = (i == target) ? On : Off;
            }
            if (labels != null && i < labels.Length && labels[i] != null)
            {
                labels[i].color = (i == target) ? On : Off;
                labels[i].fontStyle = FontStyles.Normal;
            }
        }
    }

    // RVA 0x23153F4
    private void HideColoringScreen(bool hide)
    {
        if (cam3dmanager.me == null)
        {
            return;
        }
        if (cam3dmanager.me.screen3d == null)
        {
            return;
        }
        if (coloringCanvas == null)
        {
            GameObject screen3d = cam3dmanager.me.screen3d;
            coloringCanvas = screen3d.GetComponent<Canvas>();
            if (coloringCanvas == null)
            {
                coloringCanvas = screen3d.AddComponent<Canvas>();
                GraphicRaycaster parentRaycaster = null;
                if (screen3d.transform.parent != null)
                {
                    parentRaycaster = screen3d.transform.parent.GetComponentInParent<GraphicRaycaster>();
                }
                GraphicRaycaster raycaster = screen3d.AddComponent<GraphicRaycaster>();
                if (parentRaycaster != null)
                {
                    raycaster.ignoreReversedGraphics = parentRaycaster.ignoreReversedGraphics;
                    raycaster.blockingObjects = parentRaycaster.blockingObjects;
                }
                Canvas parentCanvas = null;
                if (screen3d.transform.parent != null)
                {
                    parentCanvas = screen3d.transform.parent.GetComponentInParent<Canvas>();
                }
                if (parentCanvas != null)
                {
                    coloringCanvas.additionalShaderChannels |= parentCanvas.additionalShaderChannels;
                }
            }
        }
        if (coloringCanvas.enabled == hide)
        {
            coloringCanvas.enabled = !hide;
        }
    }

    // RVA 0x23157CC
    private void LateUpdate()
    {
        GameObject detailScreen = (screens != null && screens.Length >= 2) ? screens[1] : null;
        if (detailScreen == null)
        {
            return;
        }
        if (!detailScreen.activeSelf)
        {
            return;
        }
        detailScreen.SetActive(false);
        for (int i = 0; i < screens.Length; i++)
        {
            if (i != 1 && screens[i] != null && screens[i].activeInHierarchy)
            {
                return;
            }
        }
        if (screens[0] != null)
        {
            screens[0].SetActive(true);
        }
        if (cam3dmanager.me != null)
        {
            cam3dmanager.me.store_visible_window(0);
        }
    }

    // RVA 0x23159EC
    public void OnTab(int tab)
    {
        int what = TabScreen[tab];
        if (screens[what] != null && screens[what].activeSelf)
        {
            if (tab == 0 && discover != null)
            {
                discover.ShowHome();
            }
            return;
        }
        for (int i = 0; i < screens.Length; i++)
        {
            if (what != i && screens[i] != null)
            {
                screens[i].SetActive(false);
            }
        }
        if (readThis != null)
        {
            readThis.SetActive(false);
        }
        if (screens[what] != null)
        {
            screens[what].SetActive(true);
        }
        if (cam3dmanager.me != null)
        {
            cam3dmanager.me.store_visible_window(what);
        }
    }

    // RVA 0x2315D14
    public tab_bar_i2()
    {
        shownTab = -2;
    }
}
