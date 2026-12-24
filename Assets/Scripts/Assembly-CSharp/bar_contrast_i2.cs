// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/bar_contrast_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;

public class bar_contrast_i2 : MonoBehaviour
{
    public RawImage source;

    private static readonly Color GreyBack = new Color(0.3529412f, 0.2588235f, 0.1960784f, 0.3019608f);

    private static readonly Color GreyFill = new Color(0.3529412f, 0.2588235f, 0.1960784f, 0.6509804f);

    private Image back;

    private Image fill;

    private Color whiteBack;

    private Color whiteFill;

    private Texture checkedTex;

    // RVA 0x22D8578
    private void Start()
    {
        back = GetComponent<Image>();
        Transform fillTransform = transform.Find("fill");
        fill = fillTransform != null ? fillTransform.GetComponent<Image>() : null;
        whiteBack = back.color;
        whiteFill = fill != null ? fill.color : Color.white;
    }

    // RVA 0x22D86F4
    private void Update()
    {
        Texture tex = source != null ? source.texture : null;
        if (tex == null)
        {
            return;
        }
        if (tex == checkedTex)
        {
            return;
        }
        checkedTex = tex;
        Texture2D tex2d = tex as Texture2D;
        bool isLight;
        if (tex2d != null && tex2d.isReadable)
        {
            isLight = IsLightAtBottom(tex2d);
        }
        else
        {
            isLight = rawimage_async_load.IsLightAtBottom(tex);
        }
        back.color = isLight ? GreyBack : whiteBack;
        if (fill != null)
        {
            fill.color = isLight ? GreyFill : whiteFill;
        }
    }

    // RVA 0x22D89C4
    private static bool IsLightAtBottom(Texture2D t)
    {
        if (t == null)
        {
            return false;
        }
        if (!t.isReadable)
        {
            return false;
        }
        float sum = 0f;
        for (int i = 0; i < 24; i++)
        {
            float u = (float)i * 0.7f / 23f + 0.15f;
            for (int j = 0; j < 3; j++)
            {
                float v = (float)j * 0.04f + 0.04f;
                Color c = t.GetPixelBilinear(u, v); // ? GetPixelBilinear result; inlined luminance regs aliased with u/v
                sum += c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
            }
        }
        return 0.72f < sum / 72f;
    }

    // RVA 0x22D8B24
    public bar_contrast_i2()
    {
    }
}
