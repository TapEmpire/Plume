// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/scroll_grip_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose() / ICryptoTransform members — dump artifact. Il2CppDumper corrupted the
//   EventSystems interfaces: dump.cs lists this type as "IDisposable, ICryptoTransform", and the stub DLLs the
//   checker links then demand members the real type never had. The real interfaces, from OnPointerDown/OnPointerUp
//   (PointerEventData) at slots 4/5, are IPointerDownHandler and IPointerUpHandler. Compiles clean against ugui.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class scroll_grip_i2 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private const float StripWidth = 28f;

    private static readonly Color Idle = new Color(0.3529412f, 0.2588235f, 0.1960784f, 0.3490196f);

    private static readonly Color Held = new Color(0.3529412f, 0.2588235f, 0.1960784f, 0.6509804f);

    private Image grip;

    // RVA 0x2312E58
    public static void Attach(ScrollRect scroll)
    {
        Scrollbar x = null;
        if (scroll != null)
        {
            x = scroll.verticalScrollbar;
        }
        if (x == null)
        {
            return;
        }
        if (x.GetComponent<scroll_grip_i2>() != null)
        {
            return;
        }
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        RectTransform scrollbarRect = (RectTransform)x.transform;
        Vector2 sizeDelta = scrollbarRect.sizeDelta;
        sizeDelta.x = StripWidth;
        scrollbarRect.sizeDelta = sizeDelta;
        RectTransform handleRect = x.handleRect;
        Image handleImage = handleRect.GetComponent<Image>();
        Sprite handleSprite = (handleImage != null) ? handleImage.sprite : null;
        if (handleImage != null)
        {
            handleImage.color = new Color(1f, 1f, 1f, 0f);
        }
        GameObject gripObj = new GameObject("grip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        gripObj.layer = x.gameObject.layer;
        RectTransform gripRect = (RectTransform)gripObj.transform;
        gripRect.SetParent(handleRect, false);
        gripRect.anchorMax = new Vector2(0.5f, 0.5f);
        gripRect.anchorMin = new Vector2(0.5f, 0.5f);
        gripRect.sizeDelta = new Vector2(8f, 52f);
        Image gripImage = gripObj.GetComponent<Image>();
        gripImage.sprite = handleSprite;
        gripImage.type = Image.Type.Sliced;
        gripImage.raycastTarget = false;
        gripImage.color = Idle;
        scroll_grip_i2 component = x.gameObject.AddComponent<scroll_grip_i2>();
        component.grip = gripImage;
    }

    // RVA 0x2313398 (Slot 4)
    public void OnPointerDown(PointerEventData e)
    {
        if (grip != null)
        {
            grip.color = Held;
        }
    }

    // RVA 0x231345C (Slot 5)
    public void OnPointerUp(PointerEventData e)
    {
        if (grip != null)
        {
            grip.color = Idle;
        }
    }

    // RVA 0x2313520
    public scroll_grip_i2()
    {
    }
}
