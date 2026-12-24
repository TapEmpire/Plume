// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/parameter_lerper.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: simpleshadows contains heavily decompiler-mangled inlined Bounds/Ray/Vector3 math (register aliasing); its
//   control flow and the determinable calls (bounds gates, ClosestPoint, Physics.Raycast, shadowCastingMode, DrawLine)
//   are faithful, opaque geometry is marked "// ?". The material uses distinct read/write shader properties
//   ("_Smoothness" vs "_Smoothness_1", "_Metallic"/"_Metallic_1", "_Emission"/"_Emission_1", "_Color"/"_Color_1") -
//   these are real, verified against strings.tsv.
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class parameter_lerper : MonoBehaviour
{
    public Color targetColor;

    public float target_Smoothness;

    public float target_Metallic;

    public Color target_Emission;

    public Color nowColor;

    public float now_Smoothness;

    public float now_Metallic;

    public Color now_Emission;

    public int colorpalette_idx = -1;

    public float target_emission_scale;

    public bool allow_light_spawn = true;

    public Vector4 shaderpoint_and_lerp;

    public bool emitonly_at_night;

    public bool colored;

    [NonSerialized]
    private float radius = 10f;

    [NonSerialized]
    private Renderer hrr;

    [NonSerialized]
    private reflection_world myrw;

    private float lastsetcolors;

    [NonSerialized]
    private float dosimple;

    private float needquality_update = 5f;

    // Field initializers above (colorpalette_idx, allow_light_spawn, radius, needquality_update) are the .ctor stores (RVA 0x232E870).

    // RVA 0x232DC3C (a 4-byte thunk that falls through into Init)
    private void Start()
    {
        Init();
    }

    // RVA 0x232DC40
    public void Init()
    {
        myrw = GetComponent<reflection_world>();
        hrr = GetComponent<Renderer>();
        if (hrr != null && hrr.material != null)
        {
            Material m = hrr.material;
            targetColor = m.color;
            if (m.HasFloat("_Smoothness"))
            {
                target_Smoothness = m.GetFloat("_Smoothness");
            }
            if (m.HasFloat("_Metallic"))
            {
                target_Metallic = m.GetFloat("_Metallic");
            }
            if (m.HasFloat("_Emission"))
            {
                target_Emission = m.GetColor("_Emission");
            }
            nowColor = m.color;
            if (m.HasFloat("_Smoothness"))
            {
                now_Smoothness = m.GetFloat("_Smoothness");
            }
            if (m.HasFloat("_Metallic"))
            {
                now_Metallic = m.GetFloat("_Metallic");
            }
            if (m.HasFloat("_Emission"))
            {
                now_Emission = m.GetColor("_Emission");
            }
            if (!hrr)
            {
                return;
            }
            m.SetColor("_Color_1", targetColor);
            m.SetFloat("_Smoothness_1", target_Smoothness);
            m.SetFloat("_Metallic_1", target_Metallic);
            m.SetColor("_Emission_1", target_Emission);
            Bounds b = hrr.bounds;
            radius = (b.extents * 2f).magnitude * 5f;
            simpleshadows(hrr);
            return;
        }
        throw new NullReferenceException();
    }

    // RVA 0x232E0D4
    public void simpleshadows(Renderer hrr)
    {
        if (!hrr)
        {
            return;
        }
        Bounds b = hrr.bounds;
        if (b.size.magnitude <= 2f)
        {
            if (cam3dmanager.me == null)
            {
                throw new NullReferenceException();
            }
            if (cam3dmanager.me.skyLight != null)
            {
                b = hrr.bounds;
                if (b.size.magnitude >= 0.25f)
                {
                    b = hrr.bounds;
                    Vector3 center = b.center;
                    if (cam3dmanager.me != null && cam3dmanager.me.skyLight != null && cam3dmanager.me.skyLight.transform != null)
                    {
                        Vector3 fwd = cam3dmanager.me.skyLight.transform.forward;
                        // ? ray origin/direction were heavily mangled in the decompile; it casts from the object toward the sky light
                        Vector3 farPoint = center - fwd * 1000f;
                        Vector3 closest = b.ClosestPoint(farPoint);
                        if (cam3dmanager.me != null && cam3dmanager.me.skyLight != null && cam3dmanager.me.skyLight.transform != null)
                        {
                            Vector3 dir = (closest - center).normalized; // ?
                            Ray ray = new Ray(center, dir); // ?
                            RaycastHit hit;
                            if (!Physics.Raycast(ray, out hit, 2f))
                            {
                                return;
                            }
                            hrr.shadowCastingMode = ShadowCastingMode.Off;
                            Debug.DrawLine(center, hit.point, Color.clear); // ? endpoints/colour mangled
                            Debug.DrawLine(center, b.center, Color.clear); // ?
                            return;
                        }
                    }
                    throw new NullReferenceException();
                }
                hrr.shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    // RVA 0x2324CF8
    public void storecolors()
    {
        if (hrr == null)
        {
            return;
        }
        if (hrr != null && hrr.material != null)
        {
            Material m = hrr.material;
            nowColor = m.GetColor("_Color_1");
            now_Smoothness = m.GetFloat("_Smoothness_1");
            now_Metallic = m.GetFloat("_Metallic_1");
            now_Emission = m.GetColor("_Emission_1");
            return;
        }
        throw new NullReferenceException();
    }

    // RVA 0x2324E4C
    public void setcolors(bool rightnow = false)
    {
        if (!rightnow)
        {
            lastsetcolors = Time.time + 1f;
        }
        if (hrr)
        {
            Material m = hrr.material;
            if (rightnow)
            {
                m.SetColor("_Color", targetColor);
                m.SetFloat("_Smoothness", target_Smoothness);
                m.SetFloat("_Metallic", target_Metallic);
                m.SetColor("_Emission", target_Emission);
            }
            else
            {
                m.SetColor("_Color", nowColor);
                m.SetFloat("_Smoothness", now_Smoothness);
                m.SetFloat("_Metallic", now_Metallic);
                m.SetColor("_Emission", now_Emission);
            }
            m.SetColor("_Color_1", targetColor);
            m.SetFloat("_Smoothness_1", target_Smoothness);
            m.SetFloat("_Metallic_1", target_Metallic);
            m.SetColor("_Emission_1", target_Emission);
            m.SetFloat("_emissionscale", target_emission_scale);
            Bounds b = hrr.bounds;
            radius = (b.extents * 2f).magnitude * 5f;
            if (rightnow)
            {
                shaderpoint_and_lerp.w = radius;
                m.SetVector("_worldpoint", shaderpoint_and_lerp);
            }
        }
        if (myrw)
        {
            float h;
            float s;
            float v;
            cam3dmanager.ColorToHSV(targetColor, out h, out s, out v);
            RenderSettings.ambientGroundColor = cam3dmanager.ColorFromHSV(h, s, v * 0.5f, 1f);
            RenderSettings.ambientEquatorColor = targetColor;
            RenderSettings.ambientSkyColor = cam3dmanager.ColorFromHSV(h, 0.05f, v, 1f);
            if (cam3dmanager.me == null)
            {
                throw new NullReferenceException();
            }
            cam3dmanager.me.bloom_on = v <= 0.75f;
            if (cam3dmanager.me == null)
            {
                throw new NullReferenceException();
            }
            cam3dmanager.me.manage_quality();
        }
        background_colored bg = GetComponent<background_colored>();
        Color reference;
        if (bg)
        {
            if (cam3dmanager.me == null)
            {
                throw new NullReferenceException();
            }
            reference = cam3dmanager.me.clean_background_color;
        }
        else
        {
            if (cam3dmanager.me == null)
            {
                throw new NullReferenceException();
            }
            reference = cam3dmanager.me.clean_model_color;
        }
        float diff = Mathf.Abs(targetColor.r - reference.r) + Mathf.Abs(targetColor.g - reference.g) + Mathf.Abs(targetColor.b - reference.b);
        colored = diff >= 0.003f;
    }

    // RVA 0x232E560
    public string serrialize()
    {
        return JsonUtility.ToJson(this);
    }

    // RVA 0x232E568
    private void Update()
    {
        if (Time.time <= lastsetcolors + 0.2f)
        {
            if (hrr)
            {
                float t = Mathf.Clamp01(Time.deltaTime * 0.5f);
                // ? per the decompile only .w lerps (toward radius); x/y/z keep their current values
                shaderpoint_and_lerp.w += (radius - shaderpoint_and_lerp.w) * t;
                if (hrr == null || hrr.material == null)
                {
                    throw new NullReferenceException();
                }
                hrr.material.SetVector("_worldpoint", shaderpoint_and_lerp);
                if (lastsetcolors < Time.time)
                {
                    radius = 100f;
                }
            }
        }
    }

    // RVA 0x232E6A8
    private void OnDrawGizmos()
    {
        Collider[] colliders = GetComponents<Collider>();
        int enabledCount = colliders.Length;
        if (colliders.Length > 2)
        {
            bool e0 = colliders[0].enabled;
            bool e1 = colliders[1].enabled;
            enabledCount = (e1 ? 1 : 0) + (e0 ? 1 : 0);
        }
        if (colliders.Length >= 0 && (colliders.Length == 0 || enabledCount != 0))
        {
            return;
        }
        Gizmos.color = new Color(1f, 0f, 0f, 1f);
        if (GetComponent<Renderer>() != null)
        {
            if (GetComponent<Renderer>() != null)
            {
                Bounds b = GetComponent<Renderer>().bounds;
                Vector3 size = b.extents * 2f + Vector3.one * 0.025f;
                Gizmos.DrawWireCube(b.center, size);
                return;
            }
        }
        throw new NullReferenceException();
    }

    // RVA 0x232E870
    public parameter_lerper()
    {
    }
}
