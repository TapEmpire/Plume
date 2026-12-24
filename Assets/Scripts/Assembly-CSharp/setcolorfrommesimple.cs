// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/setcolorfrommesimple.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: the metadata lists base types "MonoBehaviour, IDisposable", but IDisposable is Il2CppDumper interface-index
//   garbage (the class has no Dispose()). The real runtime interface, per OnPointerClick's vtable slot, is
//   UnityEngine.EventSystems.IPointerClickHandler; it is omitted from the declaration because DummyDll models that
//   handler as ": IDisposable" and declaring it would require a Dispose() this class does not have. // ? interface-list discrepancy
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityFigmaBridge.Runtime.UI;

public class setcolorfrommesimple : MonoBehaviour
{
    // RVA 0x2336018
    public void do_setcolorfrommesimple()
    {
        Color color;
        if (GetComponent<FigmaImage>())
        {
            color = GetComponent<FigmaImage>().FillColor;
        }
        else
        {
            color = GetComponent<Image>().color;
        }
        cam3dmanager.ColorToHSV(color, out var h, out var s, out var v);
        cam3dmanager.me.user_color_r = h;
        cam3dmanager.me.user_color_g = s;
        cam3dmanager.me.user_color_b = v;
        cam3dmanager.me.set_visual_colors_of_color_setter();
        cam3dmanager.me.set_colors_of_all();
    }

    // RVA 0x23361E0
    private void Start()
    {
    }

    // RVA 0x23361E4
    private void Update()
    {
    }

    // RVA 0x23361E8
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        do_setcolorfrommesimple();
    }

    // RVA 0x23361EC
    public setcolorfrommesimple()
    {
    }
}
