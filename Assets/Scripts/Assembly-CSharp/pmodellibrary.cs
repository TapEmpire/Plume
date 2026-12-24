// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/pmodellibrary.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

public class pmodellibrary : ScriptableObject
{
    [Serializable]
    public class pfolder
    {
        public string name;

        public Texture2D icon;

        public string description;

        public Texture2D featuredImage;

        public string featuredImageUrl;

        public GameObject[] models;

        // RVA 0x232EA40
        public pfolder()
        {
        }
    }

    public pfolder[] folders;

    // RVA 0x232E898
    public bool FindModelByName(string folderName, string modelName, out int folderIdx, out int modelIdx)
    {
        folderIdx = -1;
        modelIdx = -1;
        if (string.IsNullOrEmpty(modelName) || folders == null)
        {
            return false;
        }
        for (int i = 0; i < folders.Length; i++)
        {
            pfolder f = folders[i];
            if (f != null && f.models != null && (string.IsNullOrEmpty(folderName) || f.name == folderName))
            {
                for (int j = 0; j < f.models.Length; j++)
                {
                    GameObject g = f.models[j];
                    if (g != null && g.name == modelName)
                    {
                        folderIdx = i;
                        modelIdx = j;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // RVA 0x232EA38
    public pmodellibrary()
    {
    }
}
