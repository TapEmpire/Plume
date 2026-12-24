// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/sheet_swipe_close_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose on nested `zone` - DummyDll EventSystems handler stub has corrupted metadata (extends IDisposable); resolves against real ugui.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class sheet_swipe_close_i2 : MonoBehaviour
{
    // Skeleton's "IDisposable, ICryptoTransform, IEnumerable" is Il2CppDumper-corrupted EventSystems
    // metadata; the real interfaces are the drag handlers the class implements.
    public class zone : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public sheet_swipe_close_i2 sheet;

        // RVA 0x2314B60
        public void OnBeginDrag(PointerEventData e)
        {
            if (sheet != null)
            {
                sheet.Begin(e);
            }
        }

        // RVA 0x2314BF4
        public void OnDrag(PointerEventData e)
        {
            if (sheet != null)
            {
                sheet.Drag(e);
            }
        }

        // RVA 0x2314C88
        public void OnEndDrag(PointerEventData e)
        {
            if (sheet != null)
            {
                sheet.End();
            }
        }

        // RVA 0x2314D08
        public zone()
        {
        }
    }

    public Button close;

    public RectTransform panel;

    public RectTransform below;

    public RectTransform tile;

    public menu_move drawer;

    public RectTransform[] grow;

    private RectTransform rt;

    private Vector2 home;

    private Vector2 basePos;

    private float lift;

    private float offset;

    private bool dragging;

    private float shrink;

    private bool stretched;

    private bool footerShown;

    private RectTransform footer;

    private Vector2 panelPos0;

    private Vector2 panelSize0;

    private Vector2 belowPos0;

    private Vector2 belowSize0;

    private Vector2 footerPos0;

    private Vector2[] growPos0;

    private Vector2[] growSize0;

    private const float Gap = 4f;

    private const float TopMargin = 120f;

    private const float WideTopMargin = 180f;

    private const float Below = 30f;

    private const float FooterMargin = 30f;

    private const float FooterGap = 12f;

    private const float CloseDistance = 90f;

    private const float FlickSpeed = 900f;

    private float startY;

    private float lastY;

    private float lastT;

    private float speed;

    // RVA 0x231358C
    private void Awake()
    {
        rt = (RectTransform)base.transform;
        home = rt.anchoredPosition;
        if (panel == null || close == null)
        {
            return;
        }
        panelPos0 = panel.anchoredPosition;
        panelSize0 = panel.sizeDelta;
        if (below != null)
        {
            belowPos0 = below.anchoredPosition;
            belowSize0 = below.sizeDelta;
        }
        footer = base.transform.Find("confirm_btn") as RectTransform;
        if (footer != null)
        {
            footerPos0 = footer.anchoredPosition;
        }
        if (grow == null)
        {
            grow = new RectTransform[0];
        }
        growPos0 = new Vector2[grow.Length];
        growSize0 = new Vector2[grow.Length];
        for (int i = 0; i < grow.Length; i++)
        {
            growPos0[i] = grow[i].anchoredPosition;
            growSize0[i] = grow[i].sizeDelta;
        }
        // ? this builds a transparent "swipe down zone" child carrying a `zone` drag handler. The
        //   top/bottom-edge geometry (from panel/below anchoredPosition, rect and pivot) was heavily
        //   register-lossy in decompilation; the structure is faithful but the Vector2 math is approximate.
        float panelTop = panel.anchoredPosition.y + panel.rect.height * (1f - panel.pivot.y);
        float zoneBottom;
        if (below != null)
        {
            zoneBottom = below.anchoredPosition.y + below.rect.height * (1f - below.pivot.y); // ?
        }
        else
        {
            zoneBottom = panelTop - CloseDistance; // ?
        }
        GameObject go = new GameObject("swipe down zone", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(zone));
        RectTransform zoneRt = (RectTransform)go.transform;
        zoneRt.SetParent(base.transform, false);
        zoneRt.SetSiblingIndex(panel.GetSiblingIndex() + 1);
        Vector2 anchor = panel.anchorMin; // ?
        zoneRt.anchorMax = anchor;
        zoneRt.anchorMin = anchor;
        zoneRt.pivot = new Vector2(0.5f, 0.5f);
        zoneRt.sizeDelta = new Vector2(panel.rect.width, panelTop - zoneBottom); // ?
        zoneRt.anchoredPosition = new Vector2(panel.anchoredPosition.x, (panelTop + zoneBottom) * 0.5f); // ?
        go.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        go.GetComponent<zone>().sheet = this;
    }

    // RVA 0x2313DDC
    private void OnEnable()
    {
        if (rt == null)
        {
            rt = (RectTransform)base.transform;
            home = rt.anchoredPosition;
        }
        offset = 0f;
        dragging = false;
        Place();
    }

    // RVA 0x2314238
    private void OnDisable()
    {
        if (rt != null)
        {
            rt.anchoredPosition = home;
        }
        offset = 0f;
    }

    // RVA 0x23142BC
    private void Update()
    {
        if (!dragging && offset != 0f)
        {
            float speed = Mathf.Max(400f, offset * -12f);
            offset = Mathf.MoveTowards(offset, 0f, speed * Time.unscaledDeltaTime);
        }
        Place();
    }

    // RVA 0x2314338
    private bool RowTop(out float y)
    {
        y = 0f;
        if (tile == null || drawer == null)
        {
            return false;
        }
        if (!tile.gameObject.activeInHierarchy)
        {
            return false;
        }
        RectTransform drawerRt = (RectTransform)drawer.transform;
        float drawerTop = drawer.initpos.y * Screen.height;
        if (drawerTop <= 0f)
        {
            return false;
        }
        Vector3[] corners = new Vector3[4];
        tile.GetWorldCorners(corners);
        y = drawerTop + (corners[1].y - drawerRt.position.y);
        return true;
    }

    // RVA 0x23144E8
    private Vector2 Home()
    {
        tablet_scale ts = GetComponent<tablet_scale>();
        if (ts != null)
        {
            return ts.Offset;
        }
        return Vector2.zero;
    }

    // RVA 0x2313ECC
    private void Place()
    {
        if (rt == null || panel == null)
        {
            return;
        }
        RectTransform parent = (RectTransform)rt.parent;
        float scaleY = parent.lossyScale.y;
        float rowTop = 0f;
        float by;
        bool stretch;
        if (scaleY <= 0f || !RowTop(out rowTop))
        {
            by = 0f;
            stretch = false;
            lift = 0f;
        }
        else
        {
            // ? lift/by are computed from panel world corners, rt.anchoredPosition, Home(), shrink,
            //   Gap/Below and TopMargin/WideTopMargin; the exact arithmetic was register-lossy in decompilation.
            Vector3[] corners = new Vector3[4];
            panel.GetWorldCorners(corners);
            Vector2 rtPos = rt.anchoredPosition;
            Home();
            float bottomEdge = corners[0].y - scaleY * shrink; // ?
            lift = (scaleY * Gap + rowTop - bottomEdge) / scaleY; // ?
            parent.GetWorldCorners(corners);
            float topMargin = feel_tablet.wide ? WideTopMargin : TopMargin;
            float maxLift = ((corners[1].y - scaleY * topMargin) - corners[1].y) / scaleY; // ?
            by = 0f;
            if (maxLift < lift)
            {
                by = lift - maxLift;
                lift = maxLift;
            }
            by -= ((bottomEdge + scaleY * (by + lift)) - (corners[0].y + scaleY * -Below)) / scaleY; // ?
            stretch = true;
        }
        bool footerActive = false;
        if (footer != null)
        {
            footerActive = footer.gameObject.activeSelf;
        }
        if (Mathf.Abs(by - shrink) > 0.5f || stretched != stretch || footerShown != footerActive)
        {
            Shrink(by, stretch, footerActive);
        }
        Home();
        basePos = new Vector2(by, 0.5f + lift); // ? basePos.x may also carry Home().x (lost in decompilation)
        rt.anchoredPosition = new Vector2(basePos.x, basePos.y + offset);
    }

    // RVA 0x23145AC
    private void Shrink(float by, bool stretch, bool footerUp)
    {
        shrink = by;
        stretched = stretch;
        footerShown = footerUp;
        if (panel == null)
        {
            return;
        }
        panel.sizeDelta = new Vector2(panelSize0.x, panelSize0.y - by);
        panel.anchoredPosition = new Vector2(panelPos0.x, panelPos0.y + by * 0.5f);
        for (int i = 0; i < grow.Length; i++)
        {
            grow[i].sizeDelta = new Vector2(growSize0[i].x, growSize0[i].y - by);
            grow[i].anchoredPosition = new Vector2(growPos0[i].x, growPos0[i].y + by * 0.5f);
        }
        if (footer != null)
        {
            if (stretch)
            {
                float footerY = panelPos0.y + panelSize0.y * -0.5f + by + FooterMargin + Below + footer.rect.height * 0.5f;
                footer.anchoredPosition = new Vector2(footerPos0.x, footerY);
            }
            else
            {
                footer.anchoredPosition = new Vector2(footerPos0.x, footerPos0.y);
            }
        }
        if (below == null)
        {
            return;
        }
        float belowH = belowSize0.y;
        float belowHalf = belowH * 0.5f;
        float top = (belowPos0.y - belowHalf) + by;
        if (footerUp)
        {
            float minTop = belowH + footer.rect.height * 0.5f + FooterGap; // ?
            if (top <= minTop)
            {
                top = minTop;
            }
        }
        float bottom = belowPos0.y + belowHalf;
        below.sizeDelta = new Vector2(belowSize0.x, bottom - top);
        below.anchoredPosition = new Vector2(belowPos0.x, (bottom + top) * 0.5f);
    }

    // RVA 0x23148DC
    private float LocalY(PointerEventData e)
    {
        RectTransform parent = (RectTransform)rt.parent;
        Vector2 screenPoint = e.position;
        Camera cam = e.pressEventCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, cam, out Vector2 local);
        // ? divisor read via rt.localScale.y (decompiler conflated it with e.position.y); clamped to avoid divide-by-zero
        float scaleY = rt.localScale.y;
        return local.y / Mathf.Max(0.0001f, scaleY);
    }

    // RVA 0x23149F8
    private void Begin(PointerEventData e)
    {
        dragging = true;
        startY = LocalY(e) - offset;
        lastY = LocalY(e);
        lastT = Time.unscaledTime;
        speed = 0f;
    }

    // RVA 0x2314A4C
    private void Drag(PointerEventData e)
    {
        float y = LocalY(e);
        float dt = Time.unscaledTime - lastT;
        if (dt > 0.0001f)
        {
            speed += ((y - lastY) / dt - speed) * 0.5f;
        }
        lastY = y;
        lastT = Time.unscaledTime;
        offset = Mathf.Min(y - startY, 0f);
        rt.anchoredPosition = new Vector2(basePos.x, basePos.y + offset);
    }

    // RVA 0x2314AF4
    private void End()
    {
        float o = offset;
        dragging = false;
        if (o < -CloseDistance || (o < -15f && speed < -FlickSpeed))
        {
            close.onClick.Invoke();
        }
    }

    // RVA 0x2314B58
    public sheet_swipe_close_i2()
    {
    }
}
