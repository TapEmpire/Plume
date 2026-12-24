// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/ui_soft_shadow.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: sync_rect's sizeDelta/position arithmetic is partly decompiler-mangled (register aliasing); the anchor/pivot/
//   rotation/scale/sibling copies are faithful, the size/position math is a best reading marked "// ?".
using UnityEngine;
using UnityEngine.UI;

public class ui_soft_shadow : MonoBehaviour
{
    public Color shadow_color = new Color(0f, 0f, 0f, 0.18f);

    public Vector2 offset = new Vector2(0f, -6f);

    public Vector2 expand = new Vector2(18f, 18f);

    private static Sprite shared_sprite;

    private GameObject shadow_go;

    private RectTransform shadow_rt;

    private Image shadow_img;

    private RectTransform self_rt;

    // Field initializers above (shadow_color, offset, expand) are the .ctor stores (RVA 0x233841C).

    // RVA 0x2337964
    private void OnEnable()
    {
        ensure_shadow();
        if (shadow_img != null)
        {
            shadow_img.enabled = true;
        }
    }

    // RVA 0x2337D38
    private void OnDisable()
    {
        if (shadow_img != null)
        {
            shadow_img.enabled = false;
        }
    }

    // RVA 0x2337DC0
    private void OnDestroy()
    {
        if (shadow_go != null)
        {
            Object.Destroy(shadow_go);
        }
    }

    // RVA 0x2337E50
    private void LateUpdate()
    {
        if (shadow_go == null)
        {
            ensure_shadow();
        }
        if (shadow_go == null)
        {
            return;
        }
        sync_rect();
        if (shadow_img == null)
        {
            throw new System.NullReferenceException();
        }
        shadow_img.color = shadow_color;
    }

    // RVA 0x23379F4
    private void ensure_shadow()
    {
        self_rt = base.transform as RectTransform;
        if (self_rt == null)
        {
            return;
        }
        if (base.transform.parent == null)
        {
            return;
        }
        if (shadow_go != null && shadow_go.transform.parent == base.transform.parent)
        {
            return;
        }
        shadow_go = new GameObject("shadow");
        shadow_go.hideFlags = HideFlags.HideAndDontSave;
        shadow_rt = shadow_go.AddComponent<RectTransform>();
        shadow_img = shadow_go.AddComponent<Image>();
        shadow_img.sprite = get_shared_sprite();
        shadow_img.type = Image.Type.Sliced;
        shadow_img.raycastTarget = false;
        shadow_img.maskable = false;
        shadow_img.color = shadow_color;
        shadow_rt.SetParent(base.transform.parent, false);
        sync_rect();
    }

    // RVA 0x2337F1C
    private void sync_rect()
    {
        if (shadow_rt == null)
        {
            return;
        }
        if (self_rt == null)
        {
            return;
        }
        int siblingIndex = base.transform.GetSiblingIndex();
        if (siblingIndex <= shadow_rt.GetSiblingIndex())
        {
            shadow_rt.SetSiblingIndex(siblingIndex);
        }
        shadow_rt.anchorMin = self_rt.anchorMin;
        shadow_rt.anchorMax = self_rt.anchorMax;
        shadow_rt.pivot = self_rt.pivot;
        shadow_rt.localRotation = self_rt.localRotation;
        shadow_rt.localScale = self_rt.localScale;
        Rect rect = self_rt.rect;
        // ? sizeDelta/position arithmetic mangled in the decompile; shadow spans self's rect expanded by 'expand', offset by 'offset'
        shadow_rt.sizeDelta = new Vector2(rect.width + expand.x * 2f, rect.height + expand.y * 2f);
        shadow_rt.position = self_rt.position + new Vector3(offset.x, offset.y, 0f);
    }

    // RVA 0x2338160
    private static Sprite get_shared_sprite()
    {
        if (shared_sprite != null)
        {
            return shared_sprite;
        }
        Texture2D texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        texture.hideFlags = HideFlags.HideAndDontSave;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        Color32[] colors = new Color32[4096];
        for (int y = 0; y < 64; y++)
        {
            float dy = Mathf.Max(0f, Mathf.Abs((float)y + 0.5f - 32f) - 8f);
            for (int x = 0; x < 64; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs((float)x + 0.5f - 32f) - 8f);
                float t = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / -24f + 1f);
                float a = t * t * (3f - (t + t));
                colors[y * 64 + x] = new Color32(255, 255, 255, (byte)(int)(a * 255f));
            }
        }
        texture.SetPixels32(colors);
        texture.Apply(false, true);
        shared_sprite = Sprite.Create(texture, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, Vector4.zero);
        if (shared_sprite == null)
        {
            throw new System.NullReferenceException();
        }
        shared_sprite.hideFlags = HideFlags.HideAndDontSave;
        return shared_sprite;
    }

    // RVA 0x233841C
    public ui_soft_shadow()
    {
    }
}
