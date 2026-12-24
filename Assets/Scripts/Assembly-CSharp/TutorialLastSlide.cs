// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/TutorialLastSlide.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class TutorialLastSlide : MonoBehaviour
{
    // RVA 0x22D7DB4
    private void OnEnable()
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.MarkCompleted();
        }
    }
}
