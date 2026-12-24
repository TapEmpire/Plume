// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/lod_switch.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class lod_switch : MonoBehaviour
{
    // .ctor InitializeArray blob (global-metadata offset 0x65C1F0) = { 1, 0.5, 0.1 }
    private float[] lodssizes = new float[] { 1f, 0.5f, 0.1f };

    public Mesh LOD0;

    public Mesh LOD1;

    public Mesh LOD2;

    public Mesh LOD3;

    public float multipler = 1f;

    private MeshRenderer mrdr;

    private MeshFilter mfltr;

    private Vector3 bounds_center;

    private float bounds_scale;

    public float scrsize;

    private float lasttime = 10f;

    private float screen_cull_size = 0.01f;

    // RVA 0x231BA60
    private void Start()
    {
        mrdr = GetComponent<MeshRenderer>();
        mfltr = GetComponent<MeshFilter>();
        bounds_center = mrdr.bounds.center;
        bounds_scale = mrdr.bounds.extents.magnitude;
        for (int i = 0; i < lodssizes.Length; i++)
        {
            lodssizes[i] = Mathf.Clamp(multipler * lodssizes[i] * Mathf.Pow(bounds_scale, bounds_scale) * 0.25f, 0f, 50f);
        }
        lasttime = 0f;
    }

    // RVA 0x231BC24
    private float screensize()
    {
        Camera cam = cam3dmanager.me.view_main_camera;
        // ? registers garbled here; the sqrt-then-divide-or-zero pattern is Vector3.normalized of (right + up)
        Vector3 axis = (cam.transform.right + cam.transform.up).normalized;
        Vector3 v1 = cam.WorldToViewportPoint(bounds_center - axis * bounds_scale);
        Vector3 v2 = cam.WorldToViewportPoint(bounds_center + axis * bounds_scale);
        return Mathf.Max(Mathf.Abs(v2.x - v1.x), Mathf.Abs(v2.y - v1.y));
    }

    // RVA 0x231BF4C
    private void switchmesh(Mesh msh)
    {
        if (msh == null)
        {
            return;
        }
        if (mfltr.mesh != msh)
        {
            mfltr.mesh = msh;
        }
    }

    // RVA 0x231C01C
    private void Update()
    {
        if (Time.time < lasttime)
        {
            return;
        }
        lasttime = Time.time + Random.value;
        scrsize = screensize();
        if (scrsize < screen_cull_size)
        {
            mrdr.enabled = false;
            return;
        }
        mrdr.enabled = true;
        Mesh msh;
        if (scrsize > lodssizes[0])
        {
            msh = LOD0;
        }
        else if (scrsize > lodssizes[1])
        {
            msh = LOD1;
        }
        else if (scrsize > lodssizes[2])
        {
            msh = LOD2;
        }
        else
        {
            msh = LOD3;
        }
        switchmesh(msh);
    }
}
