// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/heart_color_randomizer.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;

public class heart_color_randomizer : MonoBehaviour
{
    public Image heartImage;

    private int lastIndex = -1;

    // Recovered from libil2cpp.so rodata: the ctor loads 11 Color constants via NEON from _DAT_00e0XXXX
    //   (ELF VA = Ghidra addr - 0x100000; each block is 4 float32 r,g,b,a). colors[11] is white (NEON fmov 1.0).
    private Color[] colors = new Color[12]
    {
        new Color(0.949f, 0.812f, 0.843f, 1f),
        new Color(0.98f, 0.788f, 0.69f, 1f),
        new Color(0.996f, 0.878f, 0.533f, 1f),
        new Color(1f, 0.907f, 0.636f, 1f),
        new Color(0.6f, 0.64f, 0.47f, 1f),
        new Color(0.839f, 0.902f, 0.898f, 1f),
        new Color(0.722f, 0.847f, 0.945f, 1f),
        new Color(0.753f, 0.784f, 0.945f, 1f),
        new Color(0.831f, 0.753f, 0.945f, 1f),
        new Color(0.925f, 0.753f, 0.945f, 1f),
        new Color(0.945f, 0.753f, 0.878f, 1f),
        new Color(1f, 1f, 1f, 1f)
    };

    // RVA 0x231AF84
    public void OnHeartClick()
    {
        if (heartImage == null)
        {
            return;
        }
        int index;
        do
        {
            index = Random.Range(0, colors.Length);
        }
        while (index == lastIndex);
        lastIndex = index;
        heartImage.color = colors[index];
        HapticService.PlayLight();
        SpawnPaintFX(colors[index]);
    }

    // RVA 0x231B0B8
    private void SpawnPaintFX(Color color)
    {
        if (cam3dmanager.me == null)
        {
            return;
        }
        if (cam3dmanager.me.paint_particle == null)
        {
            return;
        }
        Vector3 pos = heartImage.transform.position;
        Quaternion rotation;
        if (Camera.main != null)
        {
            // ? the binary also reads Camera.main.transform.forward here but discards the value
            rotation = Quaternion.LookRotation(-pos, Vector3.up); // ? forward arg traced to -heartImage position
        }
        else
        {
            rotation = Quaternion.identity;
        }
        GameObject fx = Object.Instantiate(cam3dmanager.me.paint_particle, pos, rotation);
        if (fx == null)
        {
            return; // ? binary falls through to a null-ref throw here
        }
        Transform fxTransform = fx.transform;
        fxTransform.localScale = Vector3.one * 0.5f;
        Object.Destroy(fx, 2f);
        ParticleSystem ps = fx.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ParticleSystem.MainModule main = ps.main;
            main.startColor = color;
        }
        Renderer renderer = fx.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sortingLayerName = "UI";
            renderer.sortingOrder = 999;
        }
    }

    // RVA 0x231B524
    public heart_color_randomizer()
    {
    }
}
