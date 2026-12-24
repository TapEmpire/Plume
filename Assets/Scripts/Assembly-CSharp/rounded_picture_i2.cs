// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/rounded_picture_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;
using UnityFigmaBridge.Runtime.UI;

public class rounded_picture_i2 : MonoBehaviour
{
    public RawImage source;

    public float zoom = 1f;

    public Vector2 anchor = new Vector2(0.5f, 0.5f);

    private FigmaImage target;

    private Texture shown;

    private Sprite sprite;

    private int bornFrame;

    // RVA 0x23119F0
    public static RawImage Create(Transform parent, Vector4 radius)
    {
        GameObject pictureGO = new GameObject("picture", typeof(RectTransform));
        pictureGO.layer = parent.gameObject.layer;
        RectTransform pictureRT = (RectTransform)pictureGO.transform;
        pictureRT.SetParent(parent, false);
        Stretch(pictureRT);
        pictureGO.AddComponent<CanvasRenderer>();
        RawImage rawImage = pictureGO.AddComponent<RawImage>();
        rawImage.color = new Color(1f, 1f, 1f, 0f);
        rawImage.raycastTarget = false;

        GameObject roundedGO = new GameObject("rounded", typeof(RectTransform));
        roundedGO.layer = pictureGO.layer;
        RectTransform roundedRT = (RectTransform)roundedGO.transform;
        roundedRT.SetParent(pictureRT, false);
        Stretch(roundedRT);
        roundedGO.AddComponent<CanvasRenderer>();
        FigmaImage figma = roundedGO.AddComponent<FigmaImage>();
        figma.CornerRadius = radius;
        figma.Fill = FigmaImage.FillStyle.Solid;
        figma.FillColor = new Color(1f, 1f, 1f, 1f);
        figma.StrokeWidth = 0f;
        figma.ScaleMode = FigmaImage.ImageScaleMode.Fill;
        figma.raycastTarget = false;
        figma.enabled = false;
        rounded_picture_i2 rp = roundedGO.AddComponent<rounded_picture_i2>();
        rp.source = rawImage;
        return rawImage;
    }

    // RVA 0x231271C
    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // RVA 0x2312820
    private void Awake()
    {
        target = GetComponent<FigmaImage>();
        bornFrame = Time.frameCount;
    }

    // RVA 0x2312888
    private void LateUpdate()
    {
        if (source == null)
        {
            return;
        }
        Texture tex = source.texture;
        if (tex == shown)
        {
            return;
        }
        shown = source.texture;
        if (sprite != null)
        {
            Object.Destroy(sprite);
        }
        Texture2D tex2d = shown as Texture2D;
        Sprite newSprite = null;
        if (tex2d != null)
        {
            newSprite = Sprite.Create(tex2d, new Rect(0f, 0f, tex2d.width, tex2d.height), new Vector2(0.5f, 0.5f), 100f);
        }
        sprite = newSprite;
        target.sprite = sprite;
        target.enabled = sprite != null;
        if (sprite != null && Time.frameCount - bornFrame >= 2)
        {
            target.canvasRenderer.SetAlpha(0f);
            target.CrossFadeAlpha(1f, 0.18f, true);
        }
        if (sprite == null)
        {
            return;
        }
        if (zoom == 1f)
        {
            float dx = anchor.x - 0.5f;
            float dy = anchor.y - 0.5f;
            if (dx * dx + dy * dy < 9.999999e-11f)
            {
                return;
            }
        }
        Frame(tex2d);
    }

    // RVA 0x2312B9C
    private void Frame(Texture2D t)
    {
        RectTransform rt = (RectTransform)transform;
        Rect rect = rt.rect;
        if (rect.width <= 0f || rect.height <= 0f)
        {
            return;
        }
        float texAspect = (float)t.width / (float)t.height;
        float rectAspect = rect.width / rect.height;
        float sx;
        float sy;
        if (texAspect < rectAspect)
        {
            sx = 1f;
            sy = texAspect / rectAspect;
        }
        else
        {
            sx = rectAspect / texAspect;
            sy = 1f;
        }
        t.wrapMode = TextureWrapMode.Clamp;
        sx /= zoom;
        sy /= zoom;
        Vector3[] imageTransform = new Vector3[2]
        {
            new Vector3(sx, 0f, (1f - sx) * anchor.x),
            new Vector3(0f, sy, (1f - sy) * anchor.y)
        };
        target.ImageTransform = imageTransform;
        target.ScaleMode = FigmaImage.ImageScaleMode.Stretch;
        target.SetVerticesDirty();
    }

    // RVA 0x2312DB0
    private void OnDestroy()
    {
        if (sprite != null)
        {
            Object.Destroy(sprite);
        }
    }

    // RVA 0x2312E40
    public rounded_picture_i2()
    {
    }
}
