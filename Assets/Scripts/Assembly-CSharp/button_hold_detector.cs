// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/button_hold_detector.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose() / ICryptoTransform members — dump artifact. Il2CppDumper corrupted the
//   EventSystems interfaces: dump.cs lists this type as "IDisposable, ICryptoTransform", and the stub DLLs the
//   checker links then demand members the real type never had. The real interfaces, from OnPointerDown/OnPointerUp
//   (PointerEventData) at slots 4/5, are IPointerDownHandler and IPointerUpHandler. Compiles clean against ugui.
using UnityEngine;
using UnityEngine.EventSystems;

public class button_hold_detector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool isHeldDown;

    public float heldstart;

    public int setmodel;

    public int setfolder;

    public int setcustommodelidx;

    public GameObject remove_obj;

    public model_menu_manager_2 sayto;

    public string whatlibnow;

    private float scrollAtDown;

    private float scrollXAtDown;

    private const float scrollCancelThreshold = 10f;

    // RVA 0x2317510 (Slot 4)
    public void OnPointerDown(PointerEventData eventData)
    {
        heldstart = Time.time;
        isHeldDown = true;
        if (sayto != null)
        {
            scrollAtDown = sayto.scroll;
            scrollXAtDown = sayto.scroll_x_2;
        }
    }

    // RVA 0x23175A4 (Slot 5)
    public void OnPointerUp(PointerEventData eventData)
    {
        isHeldDown = false;
    }

    // RVA 0x23175AC
    private void Update()
    {
        if (!isHeldDown)
        {
            return;
        }
        if (sayto != null)
        {
            if (Mathf.Abs(sayto.scroll - scrollAtDown) > scrollCancelThreshold || Mathf.Abs(sayto.scroll_x_2 - scrollXAtDown) > scrollCancelThreshold)
            {
                isHeldDown = false;
                return;
            }
        }
        if (Time.time - heldstart > 0.5f)
        {
            if (remove_obj != null)
            {
                sayto.whatlibnow = whatlibnow;
                sayto.active_folder = setfolder;
                sayto.active_model = setmodel;
                sayto.nowgalery_active_index = setcustommodelidx;
                remove_obj.SetActive(true);
            }
        }
    }

    // RVA 0x23176EC
    public button_hold_detector()
    {
        whatlibnow = "";
    }
}
