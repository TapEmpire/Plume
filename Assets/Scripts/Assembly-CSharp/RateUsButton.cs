// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/RateUsButton.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class RateUsButton : MonoBehaviour
{
    // RVA 0x22D3040
    public void OnRateUsClicked()
    {
        if (RateUsManager.Instance != null)
        {
            RateUsManager.Instance.MarkRated();
        }
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.plumeplus.plume");
    }

    // RVA 0x22D3168
    public RateUsButton()
    {
    }
}
