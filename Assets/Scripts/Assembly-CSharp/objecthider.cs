// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/objecthider.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.Rendering;

public class objecthider : MonoBehaviour
{
    public Renderer[] renderers;

    public float ltimer;

    private bool hiddens;

    // RVA 0x23212B8
    private void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    // RVA 0x2321310
    private void Update()
    {
        if (ltimer <= Time.time)
        {
            if (!hiddens)
            {
                return;
            }
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].shadowCastingMode = ShadowCastingMode.On;
            }
            hiddens = false;
        }
        else
        {
            if (hiddens)
            {
                return;
            }
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            }
            hiddens = true;
        }
    }

    // RVA 0x23213F4
    public objecthider()
    {
    }
}
