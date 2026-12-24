// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/visible_window_register.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class visible_window_register : MonoBehaviour
{
    public int index;

    // RVA 0x2339518
    private void OnEnable()
    {
        cam3dmanager me = cam3dmanager.me;
        if (me != null)
        {
            me.store_visible_window(index);
        }
    }

    // RVA 0x23395E8
    public visible_window_register()
    {
    }
}
