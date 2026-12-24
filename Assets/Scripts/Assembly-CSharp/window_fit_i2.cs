// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/window_fit_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class window_fit_i2 : MonoBehaviour
{
    private RectTransform rt;

    private Vector2 fitFor;

    private bool scaled;

    private Vector2 aMin;

    private Vector2 aMax;

    private Vector2 pivot;

    private Vector2 pos;

    private Vector2 size;

    private Vector3 baseScale;

    // RVA 0x2316334
    private void Awake()
    {
        rt = (RectTransform)base.transform;
        aMin = rt.anchorMin;
        aMax = rt.anchorMax;
        pivot = rt.pivot;
        pos = rt.anchoredPosition;
        size = rt.sizeDelta;
        baseScale = rt.localScale;
        tablet_scale[] scales = GetComponentsInChildren<tablet_scale>(true);
        for (int i = 0; i < scales.Length; i++)
        {
            tablet_scale scale = scales[i];
            if (scale.transform == base.transform)
            {
                scale.enabled = false;
            }
            else
            {
                // ? else-branch performs decompiler-mangled direct writes to tablet_scale's internal fields
                //   (offsets 0x18/0x1c/0x20); the exact semantics are not recoverable and the fields are private.
            }
        }
    }

    // RVA 0x231653C
    private void Update()
    {
        if (fitFor.sqrMagnitude >= 1E-10f) // ? (fitFor - Vector2.zero).sqrMagnitude: a non-zero "built for" check
        {
            if (!discover_home.Resized(rt, ref fitFor))
            {
                return;
            }
        }
        RectTransform parent = (RectTransform)rt.parent;
        Rect rect = parent.rect;
        fitFor = new Vector2(rect.width, rect.height);
        float scale = rect.height / 932f;
        if (rect.height <= 932f || rect.width == 494.5f || (rect.height > 932f && rect.width < 494.5f))
        {
            scale = 1f;
        }
        if (scale <= 1f)
        {
            if (!scaled)
            {
                return;
            }
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            rt.localScale = baseScale;
            scaled = false;
        }
        else
        {
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            float s = scale * baseScale.x;
            rt.localScale = new Vector3(s, s, 1f);
            rt.sizeDelta = new Vector2(rect.width / s, rect.height / s);
            rt.anchoredPosition = Vector2.zero;
            scaled = true;
        }
    }

    // RVA 0x2316838
    public window_fit_i2()
    {
    }
}
