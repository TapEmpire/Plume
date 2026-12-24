// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/copyintence.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class copyintence : MonoBehaviour
{
    public Transform copypos;

    private Light mylight;

    public Vector3 offset;

    // RVA 0x23194F4
    private void Start()
    {
        mylight = GetComponent<Light>();
    }

    // RVA 0x231954C
    private void Update()
    {
        // position = copypos.position offset along copypos's own axes by `offset` (right*x + forward*z + up*y)
        transform.position = copypos.position
            + copypos.right * offset.x
            + copypos.forward * offset.z
            + copypos.up * offset.y;
        // light range and intensity ease toward a value driven by copypos distance from its parent origin
        float d = copypos.localPosition.magnitude * 0.125f; // ? localPosition.magnitude (inlined vector math, registers aliased)
        mylight.range = Mathf.Lerp(mylight.range, Mathf.Clamp01(d) * 7f + 3f, Time.deltaTime);
        float d2 = copypos.localPosition.magnitude * 0.125f; // ? same distance term, re-read
        mylight.intensity = Mathf.Lerp(mylight.intensity, Mathf.Clamp01(d2) * 9.95f + 0.05f, Time.deltaTime);
    }

    // RVA 0x2319840
    public copyintence()
    {
    }
}
