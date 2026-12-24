// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/unlock_card_fit_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: the pseudo-C of LateUpdate lost most of the layout arithmetic; it was read from the ARM64 code instead.
using TMPro;
using UnityEngine;

public class unlock_card_fit_i2 : MonoBehaviour
{
    public RectTransform pill;

    public TMP_Text label;

    public TMP_Text[] texts;

    public float[] textSizes;

    public float labelSize = 15f;

    public float padding = 15f;

    public float edge = 12f;

    public float gap = 12f;

    private string lastText;

    // Field initializers above (labelSize, padding, edge, gap) are the .ctor stores (RVA 0x2316320).

    // RVA 0x2315E00
    private void LateUpdate()
    {
        if (pill == null || label == null)
        {
            return;
        }
        if (label.text == lastText)
        {
            return;
        }
        lastText = label.text;
        label.fontSize = labelSize;
        RectTransform self = (RectTransform)base.transform;
        // the button grows with its label and moves left only when it would leave the card
        float pillWidth = Mathf.Max(pill.rect.width, Mathf.Ceil(label.GetPreferredValues(label.text).x) + padding * 2f);
        float pillX = Mathf.Min(pill.anchoredPosition.x, self.rect.width * 0.5f - edge - pillWidth * 0.5f);
        pill.sizeDelta = new Vector2(pillWidth, pill.sizeDelta.y);
        pill.anchoredPosition = new Vector2(pillX, pill.anchoredPosition.y);
        // the texts keep their left edge and end before the button; the last one may grow down to the card's edge
        float pillLeft = pillX - pillWidth * 0.5f;
        float lowest = edge - self.rect.height * 0.5f;
        for (int i = 0; i < texts.Length; i++)
        {
            TMP_Text t = texts[i];
            if (t == null)
            {
                continue;
            }
            RectTransform rt = t.rectTransform;
            if (textSizes != null && i < textSizes.Length)
            {
                t.fontSize = textSizes[i];
            }
            float left = rt.anchoredPosition.x - rt.rect.width * 0.5f;
            float right = Mathf.Min(left + rt.rect.width, pillLeft - gap);
            float top = rt.anchoredPosition.y + rt.rect.height * 0.5f;
            float bottom = top - rt.rect.height;
            if (i == texts.Length - 1)
            {
                float height = t.GetPreferredValues(t.text, right - left, 0f).y;
                bottom = Mathf.Min(bottom, Mathf.Max(lowest, top - height));
            }
            rt.sizeDelta = new Vector2(right - left, top - bottom);
            rt.anchoredPosition = new Vector2((left + right) * 0.5f, (top + bottom) * 0.5f);
        }
        Loc.FitTexts(base.transform, 0.7f);
    }

    // RVA 0x2316320
    public unlock_card_fit_i2()
    {
    }
}
