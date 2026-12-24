// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/button_hold_detector_color_set.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose - DummyDll's EventSystems handler stub carries corrupted metadata (extends IDisposable); resolves against real ugui.
using UnityEngine;
using UnityEngine.EventSystems;

// Skeleton's "IDisposable, ICryptoTransform" is Il2CppDumper-corrupted EventSystems metadata;
// the real interfaces are the pointer handlers the class implements.
public class button_hold_detector_color_set : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool isHeldDown;

    public float heldstart;

    public int material_id;

    // RVA 0x2317744
    public void OnPointerDown(PointerEventData eventData)
    {
        heldstart = Time.time;
        isHeldDown = true;
    }

    // RVA 0x2317768
    public void OnPointerUp(PointerEventData eventData)
    {
        isHeldDown = false;
    }

    // RVA 0x2317770
    private void Update()
    {
    }

    // RVA 0x2317774
    public button_hold_detector_color_set()
    {
    }
}
