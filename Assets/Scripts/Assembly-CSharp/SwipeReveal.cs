// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/SwipeReveal.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// The skeleton's interface list (IDisposable, ICryptoTransform, IEnumerable, IEquatable<...>) is the known
// Il2CppDumper EventSystems metadata corruption; the real interfaces are the drag/pointer handlers below.
// COMPILE: CS0535 'SwipeReveal' does not implement 'IDisposable.Dispose()' — unavoidable artifact of the DummyDll
//          ugui stub, whose IBeginDragHandler is dumped as extending IDisposable. Resolves against real ugui.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SwipeReveal : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform slideContent;

    public RectTransform actionsPanel;

    public ScrollRect parentScrollRect;

    public float revealWidth = 150f;

    public float snapThreshold = 0.3f;

    public float animSpeed = 12f;

    private bool isSwiping;

    private bool isOpen;

    private float currentOffset;

    private float targetOffset;

    private bool wasDragging;

    private Vector2 pointerDownPos;

    public float dragThreshold = 15f;

    private static SwipeReveal currentlyOpenItem;

    private bool wasOutlineActive;

    // RVA 0x22D709C
    public bool ConsumeWasDragging()
    {
        bool result = wasDragging;
        if (result)
        {
            wasDragging = false;
        }
        return result;
    }

    // RVA 0x22D70B4
    private void Awake()
    {
        currentOffset = 0f;
        targetOffset = 0f;
        if (actionsPanel != null)
        {
            actionsPanel.gameObject.SetActive(false);
        }
    }

    // RVA 0x22D714C
    private void Update()
    {
        float cur = currentOffset;
        float tgt = targetOffset;
        if (Mathf.Abs(cur - tgt) <= 0.5f)
        {
            if (cur != tgt)
            {
                currentOffset = tgt;
                ApplyOffset();
                if (isOpen && actionsPanel != null)
                {
                    actionsPanel.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            currentOffset = Mathf.Lerp(cur, tgt, Time.deltaTime * animSpeed);
            ApplyOffset();
            if (isOpen && actionsPanel != null && Mathf.Abs(currentOffset - targetOffset) <= 0.5f)
            {
                actionsPanel.gameObject.SetActive(true);
            }
        }
    }

    // RVA 0x22D72AC
    private void ApplyOffset()
    {
        if (slideContent != null)
        {
            slideContent.anchoredPosition = new Vector2(0f - currentOffset, slideContent.anchoredPosition.y);
        }
    }

    // RVA 0x22D7354
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Mathf.Abs(eventData.delta.x) <= Mathf.Abs(eventData.delta.y))
        {
            isSwiping = false;
            if (parentScrollRect != null)
            {
                parentScrollRect.OnBeginDrag(eventData);
            }
        }
        else
        {
            isSwiping = true;
            HideSelectionOutline();
            if (currentlyOpenItem != null && currentlyOpenItem != this)
            {
                currentlyOpenItem.Close();
            }
        }
    }

    // RVA 0x22D76D0
    public void OnDrag(PointerEventData eventData)
    {
        if (!isSwiping)
        {
            if (parentScrollRect != null)
            {
                parentScrollRect.OnDrag(eventData);
            }
            return;
        }
        float previousOffset = currentOffset;
        float clamped = Mathf.Clamp(previousOffset - eventData.delta.x, 0f, revealWidth);
        currentOffset = clamped;
        targetOffset = clamped;
        ApplyOffset();
        if (currentOffset < previousOffset && actionsPanel != null)
        {
            actionsPanel.gameObject.SetActive(false);
        }
    }

    // RVA 0x22D7814
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isSwiping)
        {
            if (parentScrollRect != null)
            {
                parentScrollRect.OnEndDrag(eventData);
            }
            return;
        }
        if (currentOffset <= revealWidth * snapThreshold)
        {
            Close();
        }
        else
        {
            Open();
        }
        isSwiping = false;
    }

    // RVA 0x22D7A4C
    public void OnPointerDown(PointerEventData eventData)
    {
        Vector2 position = eventData.position;
        wasDragging = false;
        pointerDownPos = position;
    }

    // RVA 0x22D7A6C
    public void OnPointerUp(PointerEventData eventData)
    {
        Vector2 downPos = pointerDownPos;
        Vector2 upPos = eventData.position;
        float dx = downPos.x - upPos.x;
        float dy = downPos.y - upPos.y;
        wasDragging = dragThreshold < Mathf.Sqrt(dx * dx + dy * dy);
    }

    // RVA 0x22D7AF8
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isOpen && !wasDragging)
        {
            Close();
        }
    }

    // RVA 0x22D78D8
    public void Open()
    {
        if (currentlyOpenItem != null && currentlyOpenItem != this)
        {
            currentlyOpenItem.Close();
        }
        isOpen = true;
        targetOffset = revealWidth;
        currentlyOpenItem = this;
        if (Mathf.Abs(currentOffset - targetOffset) <= 0.5f)
        {
            currentOffset = targetOffset;
            ApplyOffset();
            if (actionsPanel != null)
            {
                actionsPanel.gameObject.SetActive(true);
            }
        }
    }

    // RVA 0x22D75C0
    public void Close()
    {
        targetOffset = 0f;
        isOpen = false;
        if (actionsPanel != null)
        {
            actionsPanel.gameObject.SetActive(false);
        }
        RestoreSelectionOutline();
        if (currentlyOpenItem == this)
        {
            currentlyOpenItem = null;
        }
    }

    // RVA 0x22D74C0
    private void HideSelectionOutline()
    {
        palette_library_element element = GetComponent<palette_library_element>();
        if (element == null)
        {
            return;
        }
        // palette_selected is the selection-highlight GameObject (element field at 0x48, toggled below).
        GameObject outline = element.palette_selected;
        if (outline == null)
        {
            return;
        }
        if (!outline.activeSelf)
        {
            return;
        }
        wasOutlineActive = true;
        outline.SetActive(false);
    }

    // RVA 0x22D7B10
    private void RestoreSelectionOutline()
    {
        if (!wasOutlineActive)
        {
            return;
        }
        palette_library_element element = GetComponent<palette_library_element>();
        if (element != null)
        {
            GameObject outline = element.palette_selected;
            if (outline != null)
            {
                outline.SetActive(true);
            }
        }
        wasOutlineActive = false;
    }

    // RVA 0x22D7BEC
    public static void CloseAll()
    {
        if (currentlyOpenItem != null)
        {
            currentlyOpenItem.Close();
        }
    }

    // RVA 0x22D7C8C
    private void OnDisable()
    {
        currentOffset = 0f;
        targetOffset = 0f;
        isOpen = false;
        wasOutlineActive = false;
        if (actionsPanel != null)
        {
            actionsPanel.gameObject.SetActive(false);
        }
        if (currentlyOpenItem == this)
        {
            currentlyOpenItem = null;
        }
        ApplyOffset();
    }

    // RVA 0x22D7D90
    public SwipeReveal()
    {
    }
}
