// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/lodfill_ex.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class lodfill_ex : MonoBehaviour
{
    public float multipler = 1f;

    // RVA 0x231C1E4
    private void Start()
    {
        Transform[] children = GetComponentsInChildren<Transform>();
        for (int i = 0; i < children.Length; i++)
        {
            Transform child = children[i];
            if (child.name.Contains("_LOD"))
            {
                // LOD variants are consumed by their base object below; skip them as roots
                continue;
            }
            Mesh baseMesh = child.GetComponent<MeshFilter>().sharedMesh;
            Mesh lod1 = null;
            Mesh lod2 = null;
            Mesh lod3 = null;
            int matched = 1;
            string prefix = child.name + "_";
            for (int j = 0; j < children.Length; j++)
            {
                if (children[j].name.StartsWith(prefix))
                {
                    if (children[j].name.Contains("_LOD1"))
                    {
                        lod1 = children[j].GetComponent<MeshFilter>().sharedMesh;
                        Destroy(children[j].gameObject);
                    }
                    if (children[j].name.Contains("_LOD2"))
                    {
                        lod2 = children[j].GetComponent<MeshFilter>().sharedMesh;
                        Destroy(children[j].gameObject);
                    }
                    matched++;
                    if (children[j].name.Contains("_LOD3"))
                    {
                        lod3 = children[j].GetComponent<MeshFilter>().sharedMesh;
                        Destroy(children[j].gameObject);
                    }
                }
            }
            if (matched > 1)
            {
                lod_switch ls = child.gameObject.AddComponent<lod_switch>();
                ls.LOD0 = baseMesh;
                ls.LOD1 = lod1;
                ls.LOD2 = lod2;
                ls.LOD3 = lod3;
                ls.multipler = multipler;
                continue;
            }
            // No LOD siblings: add a lod_switch only when the object is small on screen.
            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer.bounds.size.magnitude < 1f)
            {
                child.gameObject.AddComponent<lod_switch>();
            }
        }
    }

    // RVA 0x231C784
    private void Update()
    {
    }
}
