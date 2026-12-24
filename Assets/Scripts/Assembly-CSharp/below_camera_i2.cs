// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/below_camera_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class below_camera_i2 : MonoBehaviour
{
    private RectTransform rt;

    private float baseY;

    private Vector2 fitFor;

    // RVA 0x22D8B90
    private void Awake()
    {
        rt = (RectTransform)base.transform;
        baseY = rt.anchoredPosition.y;
    }

    // RVA 0x22D8C3C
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
        Vector2 current = rt.anchoredPosition;
        float extraTop = discover_home.ExtraTop(parent, 1f);
        rt.anchoredPosition = new Vector2(current.x, baseY - extraTop); // ? x kept from current anchoredPosition (decompiler lost it)
    }

    // RVA 0x22D923C
    public below_camera_i2()
    {
    }
}
