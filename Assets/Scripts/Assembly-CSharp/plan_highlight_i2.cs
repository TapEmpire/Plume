// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/plan_highlight_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class plan_highlight_i2 : MonoBehaviour
{
    public GameObject pressed;

    public float selectedScale = 1.06f;

    private int shown = -1;

    // RVA 0x23106F4
    private void Update()
    {
        if (pressed == null)
        {
            return;
        }
        bool active = pressed.activeInHierarchy;
        if (shown == (active ? 1 : 0))
        {
            return;
        }
        shown = active ? 1 : 0;
        float scale = active ? selectedScale : 1f;
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
