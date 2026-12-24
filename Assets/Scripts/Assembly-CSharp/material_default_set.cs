// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/material_default_set.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class material_default_set : MonoBehaviour
{
    public Color targetColor;

    public float target_Smoothness;

    public float target_Metallic;

    public Color target_Emission;

    public float target_emission_scale;

    public Transform[] to_enable;

    public bool count_as_paintable;

    public bool Counts
    {
        // RVA 0x231C798
        get
        {
            if (count_as_paintable)
            {
                return true;
            }
            float max = Mathf.Max(target_Emission.r, target_Emission.g, target_Emission.b);
            if (max > 0.001f)
            {
                return target_emission_scale > 0f;
            }
            return false;
        }
    }

    // RVA 0x231C7E8
    private void Start()
    {
    }

    // RVA 0x231C7EC
    private void Update()
    {
    }

    // RVA 0x231C7F0
    private void OnDrawGizmos()
    {
        float luminance = target_Emission.r * 0.299f + target_Emission.g * 0.587f + target_Emission.b * 0.114f;
        Color color;
        if (luminance <= 0f || target_emission_scale <= 0f)
        {
            color = new Color(0f, 0f, 1f, 1f);
        }
        else
        {
            color = new Color(1f, 0.9215686f, 0.015686275f, 1f);
        }
        Gizmos.color = color;
        // ? decompiler shows GetComponent<Renderer>().bounds read twice (first result dead); drawn from the last read
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Bounds bounds = renderer.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.extents * 2f);
        }
    }

    // RVA 0x231C924
    public material_default_set()
    {
    }
}
