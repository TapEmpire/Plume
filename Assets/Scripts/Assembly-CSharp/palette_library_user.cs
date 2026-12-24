// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/palette_library_user.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class palette_library_user : MonoBehaviour
{
    [Serializable]
    public class palette_user_element
    {
        public string name;

        public scene_container.Pmaterial[] m_pal;

        // RVA 0x232AA08
        public palette_user_element()
        {
        }
    }

    public palette_user_element[] user_palette_lib;

    public int activepaletteelement;

    public static palette_library_user me;

    // RVA 0x232A44C
    private void Start()
    {
        me = this;
        loadinternalprogressdata();
    }

    // RVA 0x232A8E0
    private void Update()
    {
    }

    // RVA 0x232A4A8
    public static void loadinternalprogressdata()
    {
        Debug.Log(Application.persistentDataPath);
        string path = Path.Combine(Application.persistentDataPath, "plum_usr_pal.json");
        if (File.Exists(path))
        {
            Debug.Log("user palette file exist");
            string json = File.ReadAllText(path);
            if (json.Length > 0)
            {
                JsonUtility.FromJsonOverwrite(json, me);
            }
        }
        else
        {
            Debug.Log("user palette file not exist");
            // REBUILD: dispose the create handle (decompiler dropped it); an open FileStream here sharing-violates the ReadAllText below and later saves
            File.Create(path).Dispose();
            string json = File.ReadAllText(path);
            JsonUtility.FromJsonOverwrite(json, me);
        }
        if (!me)
        {
            return;
        }
        for (int i = 0; i < me.user_palette_lib.Length; i++)
        {
            scene_container.Pmaterial[] mPal = me.user_palette_lib[i].m_pal;
            if (mPal.Length < 6)
            {
                List<scene_container.Pmaterial> list = mPal.ToList();
                // ? two identical gray entries appended (looks like a fixed pad/migration for palettes with fewer than 6 materials)
                list.Add(new scene_container.Pmaterial(Color.gray, 0f, 0f, Color.black, false));
                list.Add(new scene_container.Pmaterial(Color.gray, 0f, 0f, Color.black, false));
                me.user_palette_lib[i].m_pal = list.ToArray();
            }
        }
    }

    // RVA 0x232A900
    public static void saveinternalprogressdata()
    {
        string path = Path.Combine(Application.persistentDataPath, "plum_usr_pal.json");
        string contents = JsonUtility.ToJson(me);
        if (contents.Length > 0)
        {
            File.WriteAllText(path, contents);
        }
    }

    // RVA 0x232AA00
    public palette_library_user()
    {
    }
}
