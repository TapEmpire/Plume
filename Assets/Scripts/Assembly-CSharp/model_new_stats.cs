// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/model_new_stats.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class model_new_stats
{
    [Serializable]
    private class seen_data
    {
        public List<string> seen;

        // RVA 0x2321094
        public seen_data()
        {
            seen = new List<string>();
        }
    }

    private const string FILE_NAME = "plum_model_seen.json";

    private static HashSet<string> seen;

    private static bool loaded;

    private static string FilePath
    {
        // RVA 0x232098C
        get
        {
            return Path.Combine(Application.persistentDataPath, FILE_NAME);
        }
    }

    // RVA 0x2320A2C
    public static void Load()
    {
        if (loaded)
        {
            return;
        }
        loaded = true;
        seen = new HashSet<string>();
        // ? the body is covered by an exception handler (swallowed catch around the read/parse) that the decompiler did not render
        if (File.Exists(FilePath))
        {
            string text = File.ReadAllText(FilePath);
            if (!string.IsNullOrEmpty(text))
            {
                seen_data data = JsonUtility.FromJson<seen_data>(text);
                if (data != null && data.seen != null)
                {
                    for (int i = 0; i < data.seen.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(data.seen[i]))
                        {
                            seen.Add(data.seen[i]);
                        }
                    }
                }
            }
        }
    }

    // RVA 0x2320D50
    private static void Save()
    {
        if (seen == null)
        {
            return;
        }
        seen_data data = new seen_data();
        foreach (string s in seen)
        {
            data.seen.Add(s);
        }
        string path = FilePath;
        string contents = JsonUtility.ToJson(data);
        File.WriteAllText(path, contents);
    }

    // RVA 0x232111C
    public static bool IsSeen(string modelName)
    {
        if (string.IsNullOrEmpty(modelName))
        {
            return false;
        }
        Load();
        return seen.Contains(modelName);
    }

    // RVA 0x23211B0
    public static void MarkSeen(string modelName)
    {
        if (string.IsNullOrEmpty(modelName))
        {
            return;
        }
        Load();
        if (seen.Add(modelName))
        {
            Save();
        }
    }

    // RVA 0x2321248
    public static void ResetAll()
    {
        Load();
        seen.Clear();
        Save();
    }
}
