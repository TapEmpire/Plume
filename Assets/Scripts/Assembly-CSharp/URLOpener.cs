// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/URLOpener.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class URLOpener : MonoBehaviour
{
    // .ctor (RVA 0x22D8520) stores this literal into url.
    public string url = "https://www.unity.com";

    // RVA 0x22D84C4
    public void OpenURL()
    {
        Application.OpenURL(url);
    }
}
