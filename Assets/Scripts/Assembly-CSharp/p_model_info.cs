// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/p_model_info.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class p_model_info : MonoBehaviour
{
    [Serializable]
    public class modelitem
    {
        public string name;

        public Color color;

        public float metalness;

        public float gloss;

        public Color emission;

        // RVA 0x2323E28
        public modelitem(string nm, Color color, float metalness, float gloss, Color emission)
        {
            name = nm;
            this.color = color;
            this.metalness = metalness;
            this.gloss = gloss;
            this.emission = emission;
        }
    }

    [Serializable]
    public struct CameraSettings
    {
        public bool useCustom;

        public Vector3 pivot;

        public float rotX;

        public float rotY;

        public float zOffset;

        public float previewExtraZ;

        public float previewLift;

        public float pickExtraZ;

        public float pickLift;

        public float pickRotX;

        public float pickRotY;

        public float pickShift;

        public bool HasPickCamera
        {
            // RVA 0x2326B64
            get
            {
                if (pickExtraZ == 0f && pickLift == 0f && pickRotX == 0f && pickRotY == 0f)
                {
                    return pickShift != 0f;
                }
                return true;
            }
        }
    }

    [NonSerialized]
    private Vector3 center = Vector3.zero;

    [NonSerialized]
    private Vector3 scale = Vector3.one;

    public string p_name;

    public string description;

    public int skymode;

    public scene_container.Pmaterial[] m_pal;

    public scene_container.Pmaterial[] u_pal;

    public List<modelitem> myitems;

    public bool canbefree;

    public bool isNew;

    public CameraSettings cameraSettings;

    // RVA 0x2323C0C
    public void fillmyitems()
    {
        parameter_lerper[] lerpers = GetComponentsInChildren<parameter_lerper>();
        myitems = new List<modelitem>();
        for (int i = 0; i < lerpers.Length; i++)
        {
            parameter_lerper lerper = lerpers[i];
            // ? the field-to-field copy was byte-level mangled in decompilation; mapped by type/role
            myitems.Add(new modelitem(lerper.name, lerper.targetColor, lerper.target_Metallic, lerper.target_Smoothness, lerper.target_Emission));
        }
    }

    // RVA 0x2323EB0
    public void readmyitemstoscene()
    {
        // ? this method's per-material Color/float copies were heavily byte-level mangled in decompilation;
        //   the two-branch structure (empty vs populated myitems) and field roles are faithful, details approximate.
        parameter_lerper[] lerpers = GetComponentsInChildren<parameter_lerper>();
        if (myitems.Count < 1)
        {
            for (int i = 0; i < lerpers.Length; i++)
            {
                parameter_lerper lerper = lerpers[i];
                scene_container.me.m_pal = (scene_container.Pmaterial[])m_pal.Clone();
                scene_container.me.u_pal = (scene_container.Pmaterial[])u_pal.Clone();
                scene_container.me.update_all_colors_from_palettes();
                if (lerper)
                {
                    Vector3 p = lerper.transform.position;
                    lerper.shaderpoint_and_lerp = new Vector4(p.x, p.y, p.z, 0f);
                    lerper.storecolors();
                    lerper.GetComponent<material_default_set>();
                    background_colored bg = lerper.GetComponent<background_colored>();
                    Color clean = (bg != null) ? cam3dmanager.me.clean_background_color : cam3dmanager.me.clean_model_color;
                    lerper.colored = false;
                    lerper.targetColor = clean;
                    lerper.setcolors(false);
                }
            }
            Debug.Log("Done?");
            return;
        }
        Debug.Log("items bigger than 0");
        scene_container.me.m_pal = (scene_container.Pmaterial[])m_pal.Clone();
        scene_container.me.u_pal = (scene_container.Pmaterial[])u_pal.Clone();
        scene_container.me.update_all_colors_from_palettes();
        for (int i = 0; i < lerpers.Length; i++)
        {
            parameter_lerper lerper = lerpers[i];
            for (int j = 0; j < myitems.Count; j++)
            {
                if (lerper.name == myitems[j].name)
                {
                    Debug.Log(string.Format("{0} {1} {2} {3}", myitems[j].name, myitems[j].color, myitems[j].metalness, myitems[j].gloss));
                    if (lerper)
                    {
                        Vector3 p = lerper.transform.position;
                        lerper.shaderpoint_and_lerp = new Vector4(p.x, p.y, p.z, 0f);
                        lerper.storecolors();
                        material_default_set mds = lerper.GetComponent<material_default_set>();
                        if (mds != null)
                        {
                            lerper.targetColor = myitems[j].color;
                            lerper.target_Smoothness = mds.target_Smoothness;
                            lerper.target_Metallic = mds.target_Metallic;
                            lerper.target_Emission = myitems[j].emission;
                            Color em = myitems[j].emission;
                            lerper.target_emission_scale = (em.r * 0.299f + em.g * 0.587f + em.b * 0.114f > 0f) ? 1f : 0f; // ?
                        }
                        else
                        {
                            lerper.targetColor = myitems[j].color;
                            lerper.target_Metallic = myitems[j].metalness;
                            lerper.target_Smoothness = myitems[j].gloss;
                            lerper.target_Emission = myitems[j].emission;
                            lerper.target_emission_scale = 0f; // ?
                        }
                        background_colored bg = lerper.GetComponent<background_colored>();
                        Color clean = (bg != null) ? cam3dmanager.me.clean_background_color : cam3dmanager.me.clean_model_color;
                        Color diff = lerper.targetColor - clean;
                        if (diff.r * diff.r + diff.g * diff.g + diff.b * diff.b + diff.a * diff.a >= 9.999999e-11f)
                        {
                            lerper.colored = true;
                        }
                        lerper.setcolors(true);
                    }
                    break;
                }
            }
        }
        Debug.Log("Done?");
    }

    // RVA 0x23254CC
    public static bool IsFileLocked(string filePath)
    {
        try
        {
            using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                stream.Close();
            }
        }
        catch
        {
            // ? catch body not rendered by the decompiler; inferred from the method's purpose (an unopenable file is "locked")
            return true;
        }
        return false;
    }

    // RVA 0x23256A8
    private static string SanitizeFilename(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }
        char[] invalid = Path.GetInvalidFileNameChars();
        StringBuilder sb = new StringBuilder(s.Length);
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            for (int j = 0; j < invalid.Length; j++)
            {
                if (invalid[j] == c)
                {
                    c = '_';
                    break;
                }
            }
            sb.Append(c);
        }
        return sb.ToString();
    }

    // RVA 0x2325818
    public void loadinternalprogressdata(string overridefilename = "")
    {
        base.name = base.name.Replace("(Clone)", "");
        string file = SanitizeFilename(base.name) + ".json";
        if (overridefilename != "")
        {
            file = SanitizeFilename(overridefilename) + ".json";
        }
        string path = Path.Combine(Application.persistentDataPath, file);
        if (!File.Exists(path) || IsFileLocked(path))
        {
            cam3dmanager.me.resetmodel(false);
            readmyitemstoscene();
            Debug.Log("loadinternalprogressdata not exist");
            if (File.Exists(path) && IsFileLocked(path))
            {
                return;
            }
            File.CreateText(path).Dispose(); // REBUILD: dispose the handle (decompiler dropped it) so the .json isn't left open -> sharing violation on the next save
            return;
        }
        Debug.Log("loadinternalprogressdata exist " + path);
        string text = File.ReadAllText(path);
        Debug.Log(text);
        if (text.Length > 0)
        {
            Debug.Log("can read");
            // cameraSettings is preserved across the JSON overwrite (the inspector/scene-captured camera wins)
            CameraSettings preserved = cameraSettings;
            JsonUtility.FromJsonOverwrite(text, this);
            cameraSettings = preserved;
        }
        cam3dmanager.me.resetmodel(false);
        readmyitemstoscene();
    }

    // RVA 0x2325B98
    public void saveinternalprogressdata(string postfix)
    {
        Debug.Log("saveinternalprogressdata " + postfix);
        base.name = base.name.Replace("(Clone)", "");
        string file = SanitizeFilename(base.name) + SanitizeFilename(postfix) + ".json";
        string path = Path.Combine(Application.persistentDataPath, file);
        m_pal = (scene_container.Pmaterial[])scene_container.me.m_pal.Clone();
        u_pal = (scene_container.Pmaterial[])scene_container.me.u_pal.Clone();
        string json = JsonUtility.ToJson(this);
        if (json.Length > 0)
        {
            File.WriteAllText(path, json);
        }
    }

    // RVA 0x2325E58
    public bool checkEqualModels(string postfix)
    {
        string marker = postfix + "_gal";
        fillmyitems();
        string json = JsonUtility.ToJson(this);
        if (json.Length > 0)
        {
            string[] files = Directory.GetFiles(Application.persistentDataPath, "*.json");
            for (int i = 0; i < files.Length; i++)
            {
                if (files[i].Contains(marker))
                {
                    string content = File.ReadAllText(files[i]);
                    if (content == json)
                    {
                        Debug.Log("we equal to " + files[i]);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // RVA 0x2326008
    private void CaptureCameraFromScene()
    {
        cam3dmanager cam = cam3dmanager.me;
        if (cam == null)
        {
            Debug.LogWarning("cam3dmanager not found in scene");
            return;
        }
        cameraSettings.useCustom = true;
        cameraSettings.pivot = cam.move_little;
        cameraSettings.rotX = cam.finalrotX;
        cameraSettings.rotY = cam.finalrotY;
        cameraSettings.zOffset = cam.zoffset;
        Debug.Log(string.Format("[CameraCapture] pivot={0}  rotX={1:F1}  rotY={2:F1}  zOffset={3:F2}", cam.move_little, cam.finalrotX, cam.finalrotY, cam.zoffset));
    }

    // RVA 0x2326314
    private void Update()
    {
    }

    // RVA 0x2326318
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(center - Vector3.up * 2f, center + Vector3.up * 2f);
        Gizmos.DrawLine(center - Vector3.right * 2f, center + Vector3.right * 2f);
        Gizmos.DrawLine(center - Vector3.forward * 2f, center + Vector3.forward * 2f);
        cam3dmanager cam = cam3dmanager.me;
        Gizmos.color = Color.green;
        Vector3 cubeSize;
        if (cam)
        {
            Gizmos.DrawWireCube(center, cam.move_limit * 2f);
            Gizmos.color = new Color(1f, 0.9215686f, 0.01568628f, 1f);
            cubeSize = cam.move_limit;
        }
        else
        {
            cubeSize = Vector3.one * 3f;
        }
        Gizmos.DrawWireCube(center, cubeSize);
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            MeshRenderer r = renderers[i];
            if (r.GetComponent<parameter_lerper>() == null)
            {
                Gizmos.color = new Color(0f, 1f, 1f, 1f);
                Bounds b = r.bounds;
                Gizmos.DrawWireCube(b.center, b.extents * 2f + Vector3.one * 0.025f);
            }
            if (r.sharedMaterials.Length > 1)
            {
                Gizmos.color = new Color(1f, 0f, 0f, 1f);
                Bounds b = r.bounds;
                Gizmos.DrawWireCube(b.center, b.extents * 2f + Vector3.one * 0.0275f);
            }
            if (r.sharedMaterial != null)
            {
                string matName = r.sharedMaterial.name;
                if (!matName.StartsWith("model_vc") && !matName.StartsWith("light_flat") && !matName.StartsWith("light_very_flat") && !matName.StartsWith("light_beam"))
                {
                    Gizmos.color = new Color(0.8627452f, 0.07843138f, 0.2352941f, 1f);
                    Bounds b = r.bounds;
                    Gizmos.DrawWireCube(b.center, b.extents * 2f + Vector3.one * 0.03f);
                }
            }
        }
    }

    // RVA 0x2326AD0
    public p_model_info()
    {
    }
}
