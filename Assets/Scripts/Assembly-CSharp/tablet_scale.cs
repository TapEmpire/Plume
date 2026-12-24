// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/tablet_scale.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

// Prefixes, per the original tooltips: t_ = phone (телефон), p_ = tablet (планшет), w_ = wide screen, instead of t_.
public class tablet_scale : MonoBehaviour
{
    public float t_scale = 1f;

    public float p_scale = 1.5f;

    public Vector2 t_offset = Vector2.zero;

    public Vector2 p_offset = Vector2.zero;

    public Vector2 w_offset = Vector2.zero;

    private RectTransform rt;

    private Vector2 baseAnchoredPos;

    private bool? lastWasTablet;

    private bool lastWide;

    public Vector2 Offset
    {
        // RVA 0x2337868
        // The decompiler produced no usable body here; the selection is read from the ARM64 code.
        get
        {
            if (feel_tablet.wearetablet)
            {
                return p_offset;
            }
            return feel_tablet.wide ? w_offset : t_offset;
        }
    }

    // RVA 0x2337648
    private void Start()
    {
        rt = GetComponent<RectTransform>();
        baseAnchoredPos = rt.anchoredPosition;
        ApplyScale();
    }

    // RVA 0x23377C8
    private void Update()
    {
        if (lastWasTablet.HasValue && feel_tablet.wearetablet == lastWasTablet.Value && lastWide == feel_tablet.wide)
        {
            return;
        }
        ApplyScale();
    }

    // RVA 0x23376C4
    private void ApplyScale()
    {
        if (rt == null)
        {
            return;
        }
        float s = feel_tablet.wearetablet ? p_scale : t_scale;
        rt.localScale = new Vector3(s, s, s);
        // ? the decompiler lost the Vector2 returned by Offset (it reused the scale register); the real
        //   anchored position is the base plus the Offset vector
        rt.anchoredPosition = baseAnchoredPos + Offset;
        lastWasTablet = feel_tablet.wearetablet;
        lastWide = feel_tablet.wide;
    }
}
