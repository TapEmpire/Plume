// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/setscenenumber.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class setscenenumber : MonoBehaviour
{
    public GameObject scene_model;

    public cam3dmanager myc3dm;

    // RVA 0x23361F4
    public void setscenenumder()
    {
        myc3dm.setscene(scene_model, -1, -1, "", "");
    }

    // RVA 0x2336258
    private void Start()
    {
    }

    // RVA 0x233625C
    private void Update()
    {
    }
}
