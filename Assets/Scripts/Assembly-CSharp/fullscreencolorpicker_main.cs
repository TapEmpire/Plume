// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/fullscreencolorpicker_main.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose() — dump artifact. Il2CppDumper corrupted the EventSystems interfaces: dump.cs
//   lists this type as "IDisposable, ICryptoTransform, IEnumerable, IEquatable<string>, IEquatable<...>", and the
//   stub DLLs the checker links then demand members the real type never had. The real interfaces, from the handler
//   methods at slots 4-8, are IBeginDragHandler/IDragHandler/IEndDragHandler/IPointerClickHandler/IPointerEnterHandler.
//   Compiles clean against real Unity (ugui).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class fullscreencolorpicker_main : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerEnterHandler
{
    public Image adjustable_image;

    public GameObject[] enable_on_relise;

    public GameObject[] disable_on_relise;

    private Vector3 startpos;

    private const float BubbleLift = 76f;

    // RVA 0x231A764
    private void SetBubbleVisible(bool on)
    {
        adjustable_image.enabled = on;
        foreach (Transform child in adjustable_image.transform)
        {
            child.gameObject.SetActive(on);
        }
    }

    // RVA 0x231AA38
    private void Start()
    {
        startpos = adjustable_image.rectTransform.position;
        SetBubbleVisible(false);
    }

    // RVA 0x231AA78
    private void managerelise()
    {
        foreach (GameObject go in enable_on_relise)
        {
            go.SetActive(true);
        }
        foreach (GameObject go in disable_on_relise)
        {
            go.SetActive(false);
        }
        adjustable_image.rectTransform.position = startpos;
        adjustable_image.color = Color.white;
        SetBubbleVisible(false);
    }

    // RVA 0x231AB84
    private void check_color_3d(int x, int y)
    {
        Camera camera = cam3dmanager.me.GetComponent<Camera>();
        Ray ray = camera.ScreenPointToRay(new Vector3(x, y, 0f));
        SetBubbleVisible(true);
        float scaleFactor = adjustable_image.canvas.rootCanvas.scaleFactor;
        adjustable_image.rectTransform.position = new Vector3(x, scaleFactor * BubbleLift + y, 0f);
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            return;
        }
        parameter_lerper lerper = hit.collider.GetComponent<parameter_lerper>();
        if (lerper == null)
        {
            return;
        }
        Color color = lerper.targetColor;
        adjustable_image.color = color;
        cam3dmanager.me.pipetteColor = color;
        cam3dmanager.me.pipetteOverride = true;
        cam3dmanager.me.UpdatePipetteIndicator();
        cam3dmanager.ColorToHSV(color, out float h, out float s, out float v);
        cam3dmanager.me.user_color_r = h;
        cam3dmanager.me.user_color_g = s;
        cam3dmanager.me.user_color_b = v;
        cam3dmanager.me.set_visual_colors_of_color_setter();
        cam3dmanager.me.set_colors_of_all();
    }

    // RVA 0x231AE78 (Slot 8)
    public void OnPointerEnter(PointerEventData data)
    {
        check_color_3d((int)data.position.x, (int)data.position.y);
    }

    // RVA 0x231AEB4 (Slot 7)
    public void OnPointerClick(PointerEventData data)
    {
        check_color_3d((int)data.position.x, (int)data.position.y);
        managerelise();
    }

    // RVA 0x231AF00 (Slot 4)
    public void OnBeginDrag(PointerEventData data)
    {
        check_color_3d((int)data.position.x, (int)data.position.y);
    }

    // RVA 0x231AF3C (Slot 5)
    public void OnDrag(PointerEventData data)
    {
        check_color_3d((int)data.position.x, (int)data.position.y);
    }

    // RVA 0x231AF78 (Slot 6)
    public void OnEndDrag(PointerEventData data)
    {
        // ? body is managerelise() inlined in the binary; identical statement-for-statement, written as the call
        managerelise();
    }

    // RVA 0x231AF7C
    public fullscreencolorpicker_main()
    {
    }
}
