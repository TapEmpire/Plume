// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/setcolorfromme_complicated.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: the metadata interface list for this type (IDisposable, SmallXmlParser.IAttrList, ICryptoTransform, IEnumerable,
//   IEquatable<string>, IEquatable<TimeZoneInfo.AdjustmentRule>) is Il2CppDumper interface-index garbage. The real runtime
//   interfaces (per the vtable slots on the On* methods) are the UnityEngine.EventSystems pointer/drag handlers
//   (IPointerEnterHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, and the OnPointerMove/
//   OnPointerExit methods). They are omitted from the declaration because DummyDll models every EventSystems handler as
//   ": IDisposable" and this class has no Dispose(), so declaring them would not compile. // ? interface-list discrepancy
// NOTE: set_visuals / takemycolor / set_visuals_rect / takemycolor_rect contain heavily decompiler-mangled inlined
//   Vector3/Quaternion math (NEON ops, discarded Quaternion.op_Multiply results, register aliasing). Control flow,
//   side-effect order and the determinable scalar math are faithful; opaque geometry is marked "// ?".
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class setcolorfromme_complicated : MonoBehaviour
{
    private Image myimage;

    public Color mypixel;

    public Image adjustable_image;

    public GameObject[] enable_on_relise;

    public GameObject[] disable_on_relise;

    public RectTransform point2dHue;

    public RectTransform point2dSatVal;

    private bool move_hue;

    private bool move_satval;

    public bool rectLayout;

    public RectTransform satValRect;

    public RectTransform hueStrip;

    private const float RectGrabMargin = 14f;

    private float safeexit;

    private Material hue_material;

    public float hue;

    public float saturation;

    public float value;

    private const int SvTexW = 64;

    private const int SvTexH = 48;

    private Texture2D sv_texture;

    private Sprite sv_sprite;

    private float sv_texture_hue;

    // Field initializer (sv_texture_hue = -1) is the .ctor store (RVA 0x2336008).

    // RVA 0x2334518
    private Material get_hue_material()
    {
        if (hue_material == null)
        {
            if (adjustable_image != null)
            {
                hue_material = new Material(adjustable_image.material);
                adjustable_image.material = hue_material;
            }
            else
            {
                throw new System.NullReferenceException();
            }
        }
        return hue_material;
    }

    // RVA 0x233460C
    private void Awake()
    {
        myimage = GetComponent<Image>();
    }

    // RVA 0x2334664
    private void OnDestroy()
    {
        if (hue_material != null)
        {
            Object.Destroy(hue_material);
        }
        if (sv_sprite != null)
        {
            Object.Destroy(sv_sprite);
        }
        if (sv_texture != null)
        {
            Object.Destroy(sv_texture);
        }
    }

    // RVA 0x2334784
    private void OnEnable()
    {
        if (cam3dmanager.me == null)
        {
            return;
        }
        hue = cam3dmanager.me.user_color_r;
        saturation = cam3dmanager.me.user_color_g;
        value = cam3dmanager.me.user_color_b;
        set_visuals();
    }

    // RVA 0x2334BE4
    private void Update()
    {
    }

    // RVA 0x2334BE8
    private void wehit_sck(Vector2 pos)
    {
        if (Time.time < safeexit)
        {
            return;
        }
        move_hue = false;
        move_satval = false;
        if (!rectLayout)
        {
            Vector3[] corners = new Vector3[4];
            myimage.rectTransform.GetWorldCorners(corners);
            float topY = corners[2].y;
            float botY = corners[0].y;
            if (pos.y > topY && pos.y < botY && corners[2].x < pos.x && pos.x < corners[0].x)
            {
                return;
            }
            float size = topY - botY;
            float dx = pos.x - (corners[0].x + corners[2].x) * 0.5f;
            float dy = pos.y - (botY + topY) * 0.5f;
            float dz = (corners[0].z + corners[2].z) * 0.5f - (corners[0].z + corners[2].z) * 0.5f; // = 0
            float dist = Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
            if (size * 0.35f < dist && dist < size * 0.5f)
            {
                move_hue = true;
            }
            if (size * 0.34f <= dist)
            {
                return;
            }
        }
        else
        {
            if (rect_contains(hueStrip, pos))
            {
                move_hue = true;
                return;
            }
            if (!rect_contains(satValRect, pos))
            {
                return;
            }
        }
        move_satval = true;
    }

    // RVA 0x2334860
    public void set_visuals()
    {
        Vector3[] corners = new Vector3[4];
        if (myimage == null)
        {
            return;
        }
        if (rectLayout)
        {
            set_visuals_rect();
            return;
        }
        if (myimage != null && myimage.rectTransform != null)
        {
            myimage.rectTransform.GetWorldCorners(corners);
            Vector3 center = (corners[0] + corners[2]) * 0.5f;
            float size = corners[2].y - corners[0].y;
            float angle = (hue >= 180f) ? (360f - hue) : (-hue);
            // ? decompile lost the rotated direction (discarded Quaternion.op_Multiply, leftover regs); intent is a ring placement
            Vector3 hueDir = Quaternion.Euler(0f, 0f, angle) * Vector3.up;
            if (point2dHue != null)
            {
                point2dHue.position = center + hueDir * (size * 0.425f);
                Material mat = get_hue_material();
                if (mat != null)
                {
                    mat.SetFloat("_Hue", hue / 360f);
                    // sat/val indicator: offset mapped from [0,1]^2 to [-1,1]^2, scaled to the inner radius and clamped
                    Vector3 svOffset = new Vector3(1f - 2f * saturation, 1f - 2f * Mathf.Pow(value, 2.2f), 0f) * (size * 0.34f);
                    svOffset = Vector3.ClampMagnitude(svOffset, size * 0.34f);
                    if (point2dSatVal != null)
                    {
                        point2dSatVal.position = center - svOffset;
                        return;
                    }
                }
            }
        }
        throw new System.NullReferenceException();
    }

    // RVA 0x23350EC
    public void takemycolor(Vector2 pos)
    {
        if (Time.time < safeexit)
        {
            return;
        }
        if (rectLayout)
        {
            takemycolor_rect(pos);
            return;
        }
        Vector3[] corners = new Vector3[4];
        myimage.rectTransform.GetWorldCorners(corners);
        float topY = corners[2].y;
        float botY = corners[0].y;
        if (pos.y > topY && pos.y < botY && corners[2].x < pos.x && pos.x < corners[0].x)
        {
            return;
        }
        Vector3 center = (corners[0] + corners[2]) * 0.5f;
        float size = topY - botY;
        if (move_hue)
        {
            float dx = pos.x - center.x;
            float dy = pos.y - center.y;
            // ? FUN_023fcd38: an angle-from-direction helper (exact form unknown); yields the hue angle
            float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
            hue = (angle >= 0f) ? (360f - angle) : (-angle);
            Debug.Log(angle.ToString() + " " + angle.ToString()); // ? pseudo-C logs the raw angle twice
            // ? ring-direction math mangled in the decompile
            Vector3 hueDir = Quaternion.Euler(0f, 0f, hue) * Vector3.up;
            if (point2dHue == null)
            {
                throw new System.NullReferenceException();
            }
            point2dHue.position = center + hueDir * (size * 0.425f);
            Material mat = get_hue_material();
            if (mat == null)
            {
                throw new System.NullReferenceException();
            }
            mat.SetFloat("_Hue", hue / 360f);
            if (cam3dmanager.me == null)
            {
                throw new System.NullReferenceException();
            }
            cam3dmanager.me.user_color_r = hue;
            cam3dmanager.me.user_color_g = saturation;
            cam3dmanager.me.user_color_b = value;
            cam3dmanager.me.set_visual_colors_of_color_setter();
            if (cam3dmanager.me == null)
            {
                throw new System.NullReferenceException();
            }
            cam3dmanager.me.set_colors_of_all();
        }
        if (!move_satval)
        {
            return;
        }
        // sat/val pick: clamp pointer to the inner radius, then sample the adjustable image's texture
        float sx = center.x - pos.x;
        float sy = center.y - pos.y;
        float radius = size * 0.34f;
        Vector3 svOffset = new Vector3(0f, sx, sy); // ? component ordering mangled in the decompile
        svOffset = Vector3.ClampMagnitude(svOffset, radius);
        if (point2dSatVal != null)
        {
            point2dSatVal.position = new Vector3(center.x - svOffset.y, center.y - svOffset.z, center.z - svOffset.x); // ?
            Vector3[] adjCorners = new Vector3[4];
            if (adjustable_image != null && adjustable_image.rectTransform != null)
            {
                adjustable_image.rectTransform.GetWorldCorners(adjCorners);
                if (adjustable_image != null && adjustable_image.sprite != null) // ? "m_Corners" read is Image.sprite
                {
                    Texture2D tex = adjustable_image.sprite.texture;
                    if (point2dSatVal != null && tex != null)
                    {
                        Vector3 p = point2dSatVal.position;
                        float u = (p.x - adjCorners[0].x) / Mathf.Abs(adjCorners[2].x - adjCorners[0].x);
                        float v = (p.y - adjCorners[0].y) / Mathf.Abs(adjCorners[2].y - adjCorners[0].y);
                        mypixel = tex.GetPixelBilinear(u, v); // ? the sampled colour; decompile also stored u/v into mypixel fields
                        saturation = Mathf.Pow(u, 2.2f);
                        value = v;
                        if (cam3dmanager.me != null)
                        {
                            cam3dmanager.me.user_color_r = hue;
                            cam3dmanager.me.user_color_g = saturation;
                            cam3dmanager.me.user_color_b = value;
                            cam3dmanager.me.set_visual_colors_of_color_setter();
                            if (cam3dmanager.me != null)
                            {
                                cam3dmanager.me.set_colors_of_all();
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new System.NullReferenceException();
    }

    // RVA 0x23359F4
    private static Rect screen_rect(RectTransform rt)
    {
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);
        // ? the Rect construction was lost by the decompiler; built from the world corners
        return new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y);
    }

    // RVA 0x2334E00
    private bool rect_contains(RectTransform rt, Vector2 pos)
    {
        if (rt == null)
        {
            return false;
        }
        if (myimage == null || myimage.canvas == null || myimage.canvas.rootCanvas == null)
        {
            throw new System.NullReferenceException();
        }
        float scale = myimage.canvas.rootCanvas.scaleFactor;
        float margin = scale * RectGrabMargin;
        Rect r = screen_rect(rt);
        // ? the decompiler aliased the Rect fields with scaleFactor/margin; intent is a margin-expanded contains test
        return pos.x > r.xMin - margin && pos.x < r.xMax + margin && pos.y > r.yMin - margin && pos.y < r.yMax + margin;
    }

    // RVA 0x2335AC0
    private void update_sv_texture()
    {
        if (adjustable_image == null)
        {
            return;
        }
        if (sv_texture == null)
        {
            sv_texture = new Texture2D(64, 48, TextureFormat.RGBA32, false);
            sv_texture.wrapMode = TextureWrapMode.Clamp;
            sv_texture.filterMode = FilterMode.Bilinear;
            sv_sprite = Sprite.Create(sv_texture, new Rect(0f, 0f, 64f, 48f), new Vector2(0.5f, 0.5f));
        }
        if (adjustable_image.sprite != sv_sprite) // ? "m_Corners" read is Image.sprite
        {
            adjustable_image.material = null;
            adjustable_image.sprite = sv_sprite;
        }
        float maxMag = Mathf.Max(Mathf.Abs(sv_texture_hue), Mathf.Abs(hue));
        float threshold = Mathf.Max(maxMag * 1e-06f, Mathf.Epsilon * 8f);
        if (threshold <= Mathf.Abs(hue - sv_texture_hue)) // ? hand-written float "not approximately equal" test
        {
            sv_texture_hue = hue;
            float h = Mathf.Clamp(hue, 0f, 359.99f);
            Color32[] colors = new Color32[3072];
            int row = 0;
            for (int y = 0; y < 48; y++)
            {
                float v = Mathf.Pow((float)y / 47f, 0.4545454f);
                for (int x = 0; x < 64; x++)
                {
                    Color32 c = cam3dmanager.ColorFromHSV(h, (float)x / 63f, v, 1f);
                    colors[row + x] = c;
                }
                row += 64;
            }
            if (sv_texture == null)
            {
                throw new System.NullReferenceException();
            }
            sv_texture.SetPixels32(colors);
            sv_texture.Apply(false);
        }
    }

    // RVA 0x2334F78
    private void set_visuals_rect()
    {
        update_sv_texture();
        Rect hueRect = screen_rect(hueStrip);
        if (point2dHue != null)
        {
            Vector3 cur = point2dHue.position;
            float t = Mathf.Clamp01(hue / 360f);
            // ? positions along the hue strip; the rect axes/offsets were mangled in the decompile
            point2dHue.position = new Vector3(hueRect.xMin + hueRect.width * t, hueRect.yMin + hueRect.height * 0.5f, cur.z);
            Rect svRect = screen_rect(satValRect);
            if (point2dSatVal != null)
            {
                float v = Mathf.Clamp01(Mathf.Pow(value, 2.2f));
                float s = Mathf.Clamp01(saturation);
                Vector3 cur2 = point2dSatVal.position;
                point2dSatVal.position = new Vector3(cur2.x + svRect.width * s, cur2.y + svRect.height * v, cur2.z); // ?
                return;
            }
        }
        throw new System.NullReferenceException();
    }

    // RVA 0x23357C4
    private void takemycolor_rect(Vector2 pos)
    {
        if (!move_hue)
        {
            if (!move_satval)
            {
                return;
            }
            Rect svRect = screen_rect(satValRect);
            if (point2dSatVal == null)
            {
                throw new System.NullReferenceException();
            }
            float s = Mathf.Clamp01((pos.x - svRect.xMin) / svRect.width); // ?
            float val01 = Mathf.Clamp01((pos.y - svRect.yMin) / svRect.height); // ?
            Vector3 cur = point2dSatVal.position;
            point2dSatVal.position = new Vector3(svRect.xMin + svRect.width * s, svRect.yMin + svRect.height * val01, 1f); // ?
            saturation = s;
            value = Mathf.Pow(val01, 0.4545454f);
        }
        else
        {
            Rect hueRect = screen_rect(hueStrip);
            if (point2dHue == null)
            {
                throw new System.NullReferenceException();
            }
            float t = Mathf.Clamp01((pos.x - hueRect.xMin) / hueRect.width); // ?
            hue = t * 360f;
            Vector3 cur = point2dHue.position;
            point2dHue.position = new Vector3(hueRect.xMin + hueRect.width * t, hueRect.yMin + hueRect.height * 0.5f, 0f); // ?
            update_sv_texture();
        }
        if (cam3dmanager.me != null)
        {
            cam3dmanager.me.user_color_r = hue;
            cam3dmanager.me.user_color_g = saturation;
            cam3dmanager.me.user_color_b = value;
            cam3dmanager.me.set_visual_colors_of_color_setter();
            if (cam3dmanager.me != null)
            {
                cam3dmanager.me.set_colors_of_all();
                return;
            }
        }
        throw new System.NullReferenceException();
    }

    // RVA 0x2335E50
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        if (pointerEventData.pressure > 0f)
        {
            wehit_sck(pointerEventData.position);
            takemycolor(pointerEventData.position);
        }
    }

    // RVA 0x2335EA4
    public void OnPointerMove(PointerEventData pointerEventData)
    {
        if (pointerEventData.pressure > 0f)
        {
            wehit_sck(pointerEventData.position);
            takemycolor(pointerEventData.position);
        }
    }

    // RVA 0x2335EF8
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        if (pointerEventData.pressure > 0f)
        {
            wehit_sck(pointerEventData.position);
            takemycolor(pointerEventData.position);
        }
    }

    // RVA 0x2335F4C
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        wehit_sck(pointerEventData.position);
        takemycolor(pointerEventData.position);
    }

    // RVA 0x2335F88
    public void OnBeginDrag(PointerEventData eventData)
    {
        wehit_sck(eventData.position);
        takemycolor(eventData.position);
    }

    // RVA 0x2335FC4
    public void OnDrag(PointerEventData eventData)
    {
        takemycolor(eventData.position);
    }

    // RVA 0x2335FDC
    public void OnEndDrag(PointerEventData eventData)
    {
        move_hue = false;
        move_satval = false;
        safeexit = Time.time + 0.1f;
    }

    // RVA 0x2336008
    public setcolorfromme_complicated()
    {
        sv_texture_hue = -1f;
    }
}
