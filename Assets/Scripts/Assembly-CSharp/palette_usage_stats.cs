// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/palette_usage_stats.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class palette_usage_stats
{
    [Serializable]
    private class usage_data
    {
        public List<string> names = new List<string>();

        public List<int> counts = new List<int>();

        public List<string> seen = new List<string>();

        public List<string> fav = new List<string>();

        // RVA 0x232DA7C
        public usage_data()
        {
        }
    }

    private const string FILE_NAME = "plum_pal_usage.json";

    private static Dictionary<string, int> counters;

    private static HashSet<string> seen;

    private static List<string> fav;

    private static bool loaded;

    // RVA 0x232D450
    private static string FilePath
    {
        get
        {
            return Path.Combine(Application.persistentDataPath, FILE_NAME);
        }
    }

    // RVA 0x2329890
    public static void Load()
    {
        if (loaded)
        {
            return;
        }
        loaded = true;
        counters = new Dictionary<string, int>();
        seen = new HashSet<string>();
        fav = new List<string>();
        // ? Ghidra's exception table wraps the file read/parse below in catch handlers; per the reconstruction
        //   guidance the surrounding try/catch is not inferred from the range markers alone.
        if (!File.Exists(FilePath))
        {
            return;
        }
        string json = File.ReadAllText(FilePath);
        if (string.IsNullOrEmpty(json))
        {
            return;
        }
        usage_data data = JsonUtility.FromJson<usage_data>(json);
        if (data == null)
        {
            return;
        }
        if (data.names != null && data.counts != null)
        {
            int count = Mathf.Min(data.names.Count, data.counts.Count);
            for (int i = 0; i < count; i++)
            {
                if (!string.IsNullOrEmpty(data.names[i]))
                {
                    counters[data.names[i]] = data.counts[i];
                }
            }
        }
        if (data.seen != null)
        {
            for (int i = 0; i < data.seen.Count; i++)
            {
                if (!string.IsNullOrEmpty(data.seen[i]))
                {
                    seen.Add(data.seen[i]);
                }
            }
        }
        if (data.fav != null)
        {
            foreach (string f in data.fav)
            {
                if (!string.IsNullOrEmpty(f) && !fav.Contains(f))
                {
                    fav.Add(f);
                }
            }
        }
    }

    // RVA 0x232D4F0
    public static void Save()
    {
        if (counters == null)
        {
            return;
        }
        usage_data data = new usage_data();
        foreach (KeyValuePair<string, int> pair in counters)
        {
            data.names.Add(pair.Key);
            data.counts.Add(pair.Value);
        }
        foreach (string s in seen)
        {
            data.seen.Add(s);
        }
        data.fav.AddRange(fav);
        string path = FilePath;
        string contents = JsonUtility.ToJson(data);
        File.WriteAllText(path, contents);
    }

    // RVA 0x232A398
    public static int GetCount(string paletteName)
    {
        if (string.IsNullOrEmpty(paletteName))
        {
            return 0;
        }
        Load();
        if (counters.TryGetValue(paletteName, out int value))
        {
            return value;
        }
        return 0;
    }

    // RVA 0x2327418
    public static void Register(string paletteName)
    {
        if (string.IsNullOrEmpty(paletteName))
        {
            return;
        }
        Load();
        int value = counters.TryGetValue(paletteName, out int current) ? current + 1 : 1;
        counters[paletteName] = value;
        Save();
    }

    // RVA 0x2326E54
    public static bool IsSeen(string paletteName)
    {
        if (string.IsNullOrEmpty(paletteName))
        {
            return false;
        }
        Load();
        return seen.Contains(paletteName);
    }

    // RVA 0x2326F88
    public static void MarkSeen(string paletteName)
    {
        if (string.IsNullOrEmpty(paletteName))
        {
            return;
        }
        Load();
        if (seen.Add(paletteName))
        {
            Save();
        }
    }

    // RVA 0x2328810
    public static int FavouriteRank(string paletteName)
    {
        if (string.IsNullOrEmpty(paletteName))
        {
            return -1;
        }
        Load();
        int index = fav.IndexOf(paletteName);
        if (index < 0)
        {
            return -1;
        }
        return fav.Count - index - 1;
    }

    // RVA 0x2328AE4
    public static void SetFavourite(string paletteName, bool on)
    {
        if (string.IsNullOrEmpty(paletteName))
        {
            return;
        }
        Load();
        fav.Remove(paletteName);
        if (on)
        {
            fav.Add(paletteName);
        }
        Save();
    }

    // RVA 0x232DBA0
    public static void ResetAll()
    {
        Load();
        counters.Clear();
        seen.Clear();
        Save();
    }
}
