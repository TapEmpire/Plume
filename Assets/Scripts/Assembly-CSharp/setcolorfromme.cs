// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/setcolorfromme.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// Note: the skeleton's interface list (IDisposable, ICryptoTransform, IEnumerable, IEquatable<string>) is
// corrupted Il2CppDumper metadata; the real interfaces are the EventSystems handlers this class implements.
// COMPILE: CS0535 'IDisposable.Dispose()' not implemented — stale DummyDll EventSystems handler-interface
//   stub transitively lists IDisposable (a minimal class implementing IPointerClickHandler reproduces it);
//   artifact only, resolves against real UnityEngine.UI in the Unity project.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class setcolorfromme : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Image myimage;

    public Color mypixel;

    public GameObject[] enable_on_relise;

    public GameObject[] disable_on_relise;

    // RVA 0x23341A4
    private void Start()
    {
        myimage = GetComponent<Image>();
    }

    // RVA 0x23341FC
    private void Update()
    {
    }

    // RVA 0x2334200
    public void takemycolor(Vector2 pos)
    {
        Vector3[] corners = new Vector3[4];
        if (myimage != null && myimage.rectTransform != null)
        {
            myimage.rectTransform.GetWorldCorners(corners);
            // ? inside-rect early-out: with Unity's GetWorldCorners order ([0]=bottom-left, [2]=top-right)
            //   this test (corners[2].y < y < corners[0].y && corners[2].x < x < corners[0].x) can never be
            //   true, so it never short-circuits here — looks like a swapped-corner bug in the original.
            if (corners[2].y < pos.y && pos.y < corners[0].y && corners[2].x < pos.x && pos.x < corners[0].x)
            {
                return;
            }
            if (myimage != null && myimage.sprite != null)
            {
                Texture2D tex = myimage.sprite.texture;
                if (tex != null)
                {
                    float u = (pos.x - corners[0].x) / Mathf.Abs(corners[2].x - corners[0].x);
                    float v = (pos.y - corners[0].y) / Mathf.Abs(corners[2].y - corners[0].y);
                    Color c = tex.GetPixelBilinear(u, v);
                    // ? the decompiler lost GetPixelBilinear's returned Color and instead showed (u, v,
                    //   pos.y-corners[0].y) written into mypixel's r/g/b and into the ColorToHSV argument;
                    //   the sampled colour is the evident intent for both.
                    mypixel = c;
                    cam3dmanager.ColorToHSV(c, out float h, out float s, out float val);
                    cam3dmanager.me.user_color_r = h;
                    cam3dmanager.me.user_color_g = s;
                    cam3dmanager.me.user_color_b = val;
                    cam3dmanager.me.set_visual_colors_of_color_setter();
                    cam3dmanager.me.set_colors_of_all();
                }
            }
        }
    }

    // RVA 0x23343E8
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        takemycolor(pointerEventData.position);
    }

    // RVA 0x2334400
    public void OnBeginDrag(PointerEventData eventData)
    {
        takemycolor(eventData.position);
    }

    // RVA 0x2334418
    public void OnDrag(PointerEventData eventData)
    {
        takemycolor(eventData.position);
    }

    // RVA 0x2334430
    public void OnEndDrag(PointerEventData eventData)
    {
        takemycolor(eventData.position);
        foreach (GameObject go in enable_on_relise)
        {
            go.SetActive(true);
        }
        foreach (GameObject go in disable_on_relise)
        {
            go.SetActive(false);
        }
        gameObject.SetActive(false);
    }

    // RVA 0x2334510
    public setcolorfromme()
    {
    }
}
