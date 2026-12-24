// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/unlock_card_fit_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: LateUpdate's pill/text layout arithmetic is heavily decompiler-mangled (register aliasing, many dropped
//   get_rect/get_sizeDelta/get_anchoredPosition results). The guards, the text-change gate, the font-size writes,
//   GetPreferredValues, the per-text loop and the Loc.FitTexts call are faithful; the exact placement math is a
//   best reading marked "// ?".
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
        float selfWidth = self.rect.width;
        Vector2 preferred = label.GetPreferredValues(label.text);
        // ? pill width/placement math is heavily mangled in the decompile; pill grows to fit the label plus padding
        float pillWidth = Mathf.Max(selfWidth, preferred.x + padding + padding);
        float pillX = selfWidth * 0.5f - edge - pillWidth * 0.5f; // ?
        pill.sizeDelta = new Vector2(pillWidth, pill.sizeDelta.y); // ?
        pill.anchoredPosition = new Vector2(pillX, pill.anchoredPosition.y); // ?
        if (texts != null)
        {
            for (int i = 0; i < texts.Length; i++)
            {
                TMP_Text t = texts[i];
                if (t == null)
                {
                    continue;
                }
                if (textSizes != null && i < textSizes.Length)
                {
                    texts[i].fontSize = textSizes[i];
                }
                // ? per-text rectTransform sizeDelta/anchoredPosition layout (left-to-right with 'gap' and 'edge') mangled in the decompile
            }
        }
        Loc.FitTexts(base.transform, 0.7f);
    }

    // RVA 0x2316320
    public unlock_card_fit_i2()
    {
    }
}
