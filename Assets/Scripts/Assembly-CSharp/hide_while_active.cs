// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/hide_while_active.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections.Generic;
using UnityEngine;

public class hide_while_active : MonoBehaviour
{
    public GameObject[] targets;

    private readonly List<GameObject> hidden = new List<GameObject>();

    // RVA 0x231B688
    private void OnEnable()
    {
        hidden.Clear();
        foreach (GameObject go in targets)
        {
            if (go != null && go.activeSelf)
            {
                go.SetActive(false);
                hidden.Add(go);
            }
        }
    }

    // RVA 0x231B814
    private void OnDisable()
    {
        foreach (GameObject go in hidden)
        {
            if (go != null)
            {
                go.SetActive(true);
            }
        }
        hidden.Clear();
    }

    // RVA 0x231B9CC
    public hide_while_active()
    {
    }
}
