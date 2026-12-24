// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/drawer_hide_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class drawer_hide_i2 : MonoBehaviour
{
    public RectTransform sheet;

    public CanvasGroup[] row;

    private float openY;

    private float shown = -1f;

    // RVA 0x22E47E4
    private void Start()
    {
        openY = sheet.anchoredPosition.y;
    }

    // RVA 0x22E480C
    private void LateUpdate()
    {
        float half = sheet.rect.height * 0.5f;
        float target = 1.5f;
        if (half > 0f)
        {
            float t = 1f - (openY - sheet.anchoredPosition.y) / half;
            target = Mathf.Clamp01(t) * 1.5f;
        }
        float value = Mathf.Clamp01(target);
        if (!Mathf.Approximately(shown, value))
        {
            shown = value;
            for (int i = 0; i < row.Length; i++)
            {
                CanvasGroup cg = row[i];
                if (cg != null)
                {
                    cg.alpha = value;
                    cg.blocksRaycasts = 0.5f < value;
                }
            }
        }
    }

    // RVA 0x22E4A14
    public drawer_hide_i2()
    {
    }
}
