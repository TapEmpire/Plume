// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/rawimage_cover.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;

public class rawimage_cover : MonoBehaviour
{
    public float focusY = 0.5f;

    private RawImage img;

    private Texture lastTexture;

    private Vector2 lastSize;

    // RVA 0x2312428
    private void Awake()
    {
        img = GetComponent<RawImage>();
    }

    // RVA 0x2312480
    private void LateUpdate()
    {
        Texture texture = img.texture;
        bool shouldEnable = texture != null;
        if (img.enabled != shouldEnable)
        {
            img.enabled = shouldEnable;
        }
        RectTransform rectTransform = (RectTransform)base.transform;
        Rect rect = rectTransform.rect;
        // ? rect.width/height were read into registers the decompiler lost; inferred from how they're used (size compare + aspect)
        float width = rect.width;
        float height = rect.height;
        if (texture == lastTexture)
        {
            float dx = width - lastSize.x;
            float dy = height - lastSize.y;
            if (dx * dx + dy * dy < 9.999999e-11f)
            {
                return;
            }
        }
        lastTexture = texture;
        lastSize = new Vector2(width, height);
        if (texture == null || width <= 0f || height <= 0f)
        {
            return;
        }
        if (texture.height != 0)
        {
            float texAspect = (float)texture.width / (float)texture.height;
            float rectAspect = width / height;
            float uvX, uvY, uvW, uvH;
            if (texAspect <= rectAspect)
            {
                uvH = texAspect / rectAspect;
                uvW = 1f;
                uvY = (1f - uvH) * focusY;
                uvX = 0f;
            }
            else
            {
                uvW = rectAspect / texAspect;
                uvH = 1f;
                uvX = (1f - uvW) * 0.5f;
                uvY = 0f;
            }
            img.uvRect = new Rect(uvX, uvY, uvW, uvH);
        }
    }

    // RVA 0x231270C
    public rawimage_cover()
    {
    }
}
