// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/pill_fit_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using TMPro;
using UnityEngine;

public class pill_fit_i2 : MonoBehaviour
{
    public RectTransform background;

    public RectTransform[] icons;

    public TMP_Text label;

    public float gap = 10f;

    public float padding = 26f;

    private float designedWidth = -1f;

    private string lastText;

    private float lastSize;

    // RVA 0x231030C
    private void LateUpdate()
    {
        if (label == null || icons == null || icons.Length == 0)
        {
            return;
        }
        RectTransform rt = (RectTransform)transform;
        if (designedWidth < 0f)
        {
            designedWidth = rt.sizeDelta.x; // ? decompiler lost the .x read; designedWidth is captured once
        }
        string text = label.text;
        // ? lastSize is read/compared via the m_overrideHtmlColors field offset; fontSize is the likely field
        if (text == lastText && label.fontSize == lastSize)
        {
            return;
        }
        lastText = text;
        lastSize = label.fontSize; // ? same offset as above
        float textWidth = label.GetPreferredValues(text).x;
        float iconWidth = icons[0].rect.width; // ? in_s2 register; decompiler read icons[0].rect here
        float contentWidth = (int)textWidth + iconWidth + gap;
        float totalWidth = contentWidth + padding + padding;
        if (totalWidth <= designedWidth)
        {
            return;
        }
        rt.sizeDelta = new Vector2(totalWidth, rt.sizeDelta.y); // ? y preserved (decompiler rendered it as padding)
        if (background != null)
        {
            background.sizeDelta = new Vector2(totalWidth, background.sizeDelta.y); // ? y preserved
        }
        float startX = contentWidth * -0.5f;
        for (int i = 0; i < icons.Length; i++)
        {
            RectTransform icon = icons[i];
            if (icon != null)
            {
                // ? every icon gets the same x (no per-index offset in the decompile)
                icon.anchoredPosition = new Vector2(iconWidth * 0.5f + startX, icon.anchoredPosition.y);
            }
        }
        RectTransform labelRect = label.rectTransform;
        labelRect.sizeDelta = new Vector2((int)textWidth, labelRect.sizeDelta.y); // ? y preserved
        labelRect.anchoredPosition = new Vector2(iconWidth + startX + gap, labelRect.anchoredPosition.y); // ? y preserved
    }
}
