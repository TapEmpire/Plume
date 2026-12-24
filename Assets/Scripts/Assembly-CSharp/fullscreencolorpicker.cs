// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/fullscreencolorpicker.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose - DummyDll's EventSystems handler stub carries corrupted metadata (extends IDisposable); resolves against real ugui.
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Skeleton's "IDisposable, ICryptoTransform, IEnumerable, IEquatable<...>" is Il2CppDumper-corrupted EventSystems
// metadata; the real interfaces are the pointer/drag handlers the class implements.
public class fullscreencolorpicker : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image adjustable_image;

    public GameObject[] enable_on_relise;

    public GameObject[] disable_on_relise;

    private Vector3 startpos;

    private const float BubbleLift = 76f;

    private Texture2D tex;

    private Rect rect;

    private float alreadychecking;

    // RVA 0x2319BA8
    private void SetBubbleVisible(bool on)
    {
        adjustable_image.enabled = on;
        foreach (Transform child in adjustable_image.transform)
        {
            child.gameObject.SetActive(on);
        }
    }

    // RVA 0x2319E7C
    private void Start()
    {
        startpos = adjustable_image.rectTransform.position;
        SetBubbleVisible(false);
    }

    // RVA 0x2319EBC
    private void Update()
    {
    }

    // RVA 0x2319EC0
    private void managerelise()
    {
        for (int i = 0; i < enable_on_relise.Length; i++)
        {
            enable_on_relise[i].SetActive(true);
        }
        for (int i = 0; i < disable_on_relise.Length; i++)
        {
            disable_on_relise[i].SetActive(false);
        }
        adjustable_image.rectTransform.position = startpos;
        adjustable_image.color = Color.white;
        SetBubbleVisible(false);
    }

    // RVA 0x2319FCC
    private void check_color_3d(int x, int y)
    {
        Camera camera = cam3dmanager.me.GetComponent<Camera>();
        Ray ray = camera.ScreenPointToRay(new Vector3(x, y, 0f));
        SetBubbleVisible(true);
        RectTransform rectTransform = adjustable_image.rectTransform;
        float scaleFactor = adjustable_image.canvas.rootCanvas.scaleFactor;
        rectTransform.position = new Vector3(x, scaleFactor * BubbleLift + y, 0f);
        Debug.DrawRay(ray.origin, ray.direction * 10f, Color.red, 2f); // ? DrawRay's color and duration args were not recovered by the decompiler
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            parameter_lerper lerper = hit.collider.GetComponent<parameter_lerper>();
            if (lerper)
            {
                cam3dmanager.dbg_drawCross(hit.point);
                adjustable_image.color = lerper.targetColor;
                cam3dmanager.ColorToHSV(lerper.targetColor, out float h, out float s, out float v);
                cam3dmanager.me.user_color_r = h;
                cam3dmanager.me.user_color_g = s;
                cam3dmanager.me.user_color_b = v;
                cam3dmanager.me.set_visual_colors_of_color_setter();
                cam3dmanager.me.set_colors_of_all();
            }
        }
    }

    // RVA 0x231A338 (iterator body is <CheckColor>d__13.MoveNext, RVA 0x231A4F0)
    private IEnumerator CheckColor(int x, int y)
    {
        alreadychecking = Time.time + 0.1f;
        yield return new WaitForEndOfFrame();
        rect.x = x;
        rect.y = y;
        if (tex != null)
        {
            tex.ReadPixels(rect, 0, 0, false);
            tex.Apply(false);
            // ? the decompiler lost the Color flow out of GetPixel into set_color/ColorToHSV; reconstructed as the sampled pixel
            Color color = tex.GetPixel(0, 0);
            adjustable_image.color = color;
            cam3dmanager.ColorToHSV(color, out float h, out float s, out float v);
            cam3dmanager.me.user_color_r = h;
            cam3dmanager.me.user_color_g = s;
            cam3dmanager.me.user_color_b = v;
            cam3dmanager.me.set_visual_colors_of_color_setter();
            cam3dmanager.me.set_colors_of_all();
        }
    }

    // RVA 0x231A3E0
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        int x = (int)pointerEventData.position.x;
        int y = (int)pointerEventData.position.y;
        check_color_3d(x, y);
    }

    // RVA 0x231A41C
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        int x = (int)pointerEventData.position.x;
        int y = (int)pointerEventData.position.y;
        check_color_3d(x, y);
        managerelise();
    }

    // RVA 0x231A468
    public void OnBeginDrag(PointerEventData eventData)
    {
        int x = (int)eventData.position.x;
        int y = (int)eventData.position.y;
        check_color_3d(x, y);
    }

    // RVA 0x231A4A4
    public void OnDrag(PointerEventData eventData)
    {
        int x = (int)eventData.position.x;
        int y = (int)eventData.position.y;
        check_color_3d(x, y);
    }

    // RVA 0x231A4E0
    public void OnEndDrag(PointerEventData eventData)
    {
        // ? body is identical to managerelise(); likely inlined from a managerelise() call in source
        for (int i = 0; i < enable_on_relise.Length; i++)
        {
            enable_on_relise[i].SetActive(true);
        }
        for (int i = 0; i < disable_on_relise.Length; i++)
        {
            disable_on_relise[i].SetActive(false);
        }
        adjustable_image.rectTransform.position = startpos;
        adjustable_image.color = Color.white;
        SetBubbleVisible(false);
    }

    // RVA 0x231A4E4
    public fullscreencolorpicker()
    {
    }
}
