// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/nested_scroll_rect.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class nested_scroll_rect : ScrollRect
{
    public ScrollRect parentScroll;

    private bool routeToParent;

    // RVA 0x230FD0C
    public override void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (parentScroll != null)
        {
            parentScroll.OnInitializePotentialDrag(eventData);
        }
        base.OnInitializePotentialDrag(eventData);
    }

    // RVA 0x230FDAC
    public override void OnBeginDrag(PointerEventData eventData)
    {
        routeToParent = Mathf.Abs(eventData.delta.x) < Mathf.Abs(eventData.delta.y);
        if (Mathf.Abs(eventData.delta.y) <= Mathf.Abs(eventData.delta.x))
        {
            base.OnBeginDrag(eventData);
            return;
        }
        if (parentScroll != null)
        {
            parentScroll.OnBeginDrag(eventData);
        }
    }

    // RVA 0x230FE7C
    public override void OnDrag(PointerEventData eventData)
    {
        if (!routeToParent)
        {
            base.OnDrag(eventData);
            return;
        }
        if (parentScroll != null)
        {
            parentScroll.OnDrag(eventData);
        }
    }

    // RVA 0x230FF30
    public override void OnEndDrag(PointerEventData eventData)
    {
        if (!routeToParent)
        {
            base.OnEndDrag(eventData);
        }
        else if (parentScroll != null)
        {
            parentScroll.OnEndDrag(eventData);
        }
        routeToParent = false;
    }

    // RVA 0x230FFDC
    public override void OnScroll(PointerEventData data)
    {
        if (parentScroll != null)
        {
            parentScroll.OnScroll(data);
        }
    }
}
