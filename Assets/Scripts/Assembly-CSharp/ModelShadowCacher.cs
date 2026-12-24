// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/ModelShadowCacher.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class ModelShadowCacher : MonoBehaviour
{
    public Transform directionalLight;

    public GameObject targetModel;

    public LayerMask shadowLayers;

    private int textureSize = 1024;

    private float padding = 1f;

    private Camera shadowCam;

    private RenderTexture shadowRT;

    private string lastSceneName;

    private float lasttoo;

    // RVA 0x22CFDF8
    private void Start()
    {
        GetComponent<Light>().shadows = LightShadows.None;
    }

    // RVA 0x22CFE54
    private void OnEnable()
    {
        // body is identical to MakeSome() (tail-merged in the binary)
        MakeSome();
    }

    // RVA 0x22CFFD4
    private void OnDisable()
    {
        if (shadowCam != null)
        {
            Object.Destroy(shadowCam.gameObject);
        }
    }

    // RVA 0x22D007C
    private void OnDestroy()
    {
        if (shadowCam != null)
        {
            Object.Destroy(shadowCam.gameObject);
        }
    }

    // RVA 0x22D0124
    private void Update()
    {
        if (lasttoo < Time.time)
        {
            if (cam3dmanager.me != null && cam3dmanager.me.active_model != null)
            {
                if (shadowCam == null || lastSceneName != cam3dmanager.me.active_model.name)
                {
                    if (shadowCam != null)
                    {
                        Object.Destroy(shadowCam.gameObject);
                    }
                    MakeSome();
                }
            }
            lasttoo = Time.time + 0.111f;
        }
        if (cam3dmanager.me.active_model != null)
        {
            GameObject screen3d = cam3dmanager.me.screen3d;
            if (!screen3d.activeSelf)
            {
                Matrix4x4 gpuProjection = GL.GetGPUProjectionMatrix(shadowCam.projectionMatrix, renderIntoTexture: false);
                Matrix4x4 worldToCamera = shadowCam.worldToCameraMatrix;
                Matrix4x4 shadowMatrix = gpuProjection * worldToCamera; // ? FUN_023d5040(out,a,b,0): Matrix4x4 multiply (proj * view)
                Shader.SetGlobalMatrix("_CustomShadowMatrix", shadowMatrix);
            }
        }
    }

    // RVA 0x22CFE58
    public void MakeSome()
    {
        directionalLight = transform;
        if (cam3dmanager.me == null)
        {
            return;
        }
        if (cam3dmanager.me.active_model == null)
        {
            return;
        }
        Bounds bounds = CalculateModelBounds(cam3dmanager.me.active_model);
        CreateFocusedCamera(bounds);
        RenderShadowMap();
    }

    // RVA 0x22D0470
    private Bounds CalculateModelBounds(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return new Bounds(obj.transform.position, Vector3.one);
        }
        Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 0.1f);
        foreach (Renderer renderer in renderers)
        {
            if (renderer.name != "pskyu"
                && renderer.GetComponent<parameter_lerper>() != null
                && renderer.material.name.Contains("model_vc"))
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }
        return bounds;
    }

    // RVA 0x22D0834
    private void CreateFocusedCamera(Bounds bounds)
    {
        GameObject cameraObject = new GameObject("ModelShadowCamera" + cam3dmanager.me.active_model.name);
        lastSceneName = cam3dmanager.me.active_model.name;
        shadowCam = cameraObject.AddComponent<Camera>();
        shadowCam.orthographic = true;
        shadowCam.cullingMask = shadowLayers;
        shadowCam.clearFlags = CameraClearFlags.Depth;
        shadowCam.backgroundColor = Color.white;
        Transform cameraTransform = cameraObject.transform;
        if (directionalLight != null)
        {
            // ? LookRotation forward arg traced to directionalLight.forward (inlined-math registers aliased)
            cameraTransform.rotation = Quaternion.LookRotation(directionalLight.forward, Vector3.up);
            float distance = bounds.extents.magnitude + 1f;
            cameraTransform.position = bounds.center - cameraObject.transform.forward * distance;
            shadowCam.orthographicSize = padding + Mathf.Max(bounds.extents.x, Mathf.Max(bounds.extents.y, bounds.extents.z));
            shadowCam.nearClipPlane = 0.1f;
            shadowCam.farClipPlane = distance * 2f + 10f;
            RenderTexture renderTexture = new RenderTexture(textureSize, textureSize, 32, RenderTextureFormat.Depth);
            shadowRT = renderTexture;
            renderTexture.filterMode = FilterMode.Bilinear;
            renderTexture.wrapMode = TextureWrapMode.Clamp;
            shadowCam.targetTexture = renderTexture;
            shadowCam.enabled = false;
            shadowCam.transform.SetParent(cam3dmanager.me.active_model.transform);
        }
    }

    // RVA 0x22D0CA4
    private void RenderShadowMap()
    {
        shadowCam.Render();
        Matrix4x4 gpuProjection = GL.GetGPUProjectionMatrix(shadowCam.projectionMatrix, renderIntoTexture: false);
        Matrix4x4 worldToCamera = shadowCam.worldToCameraMatrix;
        Matrix4x4 shadowMatrix = gpuProjection * worldToCamera; // ? FUN_023d5040(out,a,b,0): Matrix4x4 multiply (proj * view)
        Shader.SetGlobalTexture("_CustomShadowMap", shadowRT);
        Shader.SetGlobalMatrix("_CustomShadowMatrix", shadowMatrix);
    }

    // RVA 0x22D0DE8
    public ModelShadowCacher()
    {
    }
}
