// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/rawimage_async_load.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class rawimage_async_load : MonoBehaviour
{
    public string texpath;

    public bool initiaited;

    public Texture2D mtexture;

    public RawImage mri;

    public bool keepLoaded;

    private static readonly Dictionary<string, Texture2D> shared = new Dictionary<string, Texture2D>();

    private static readonly Dictionary<string, DateTime> sharedTime = new Dictionary<string, DateTime>();

    private static readonly Dictionary<string, int> sharedUsers = new Dictionary<string, int>();

    private static readonly LinkedList<string> sharedIdle = new LinkedList<string>();

    private const int MaxIdleShared = 24;

    private string usingShared;

    private static readonly Dictionary<Texture, bool> lightBottom = new Dictionary<Texture, bool>();

    private Texture placeholderTex;

    private bool placeholderCached;

    private bool loaded;

    private const float visibilityMarginScreens = 0.5f;

    private const int maxLoadsPerFrame = 1;

    private static int loadsThisFrame;

    private static int lastLoadFrame = -1;

    public static bool Scrolling;

    private static readonly Vector3[] corners = new Vector3[4];

    // RVA 0x232EA50
    public static bool IsLightAtBottom(Texture t)
    {
        if (t == null)
        {
            return false;
        }
        return lightBottom.TryGetValue(t, out bool value) && value;
    }

    // RVA 0x2323A2C
    public static rawimage_async_load Attach(RawImage ri, string path)
    {
        rawimage_async_load[] components = ri.GetComponents<rawimage_async_load>();
        for (int i = 1; i < components.Length; i++)
        {
            UnityEngine.Object.Destroy(components[i]);
        }
        rawimage_async_load self = (components.Length == 0)
            ? ri.gameObject.AddComponent<rawimage_async_load>()
            : components[0];
        if (self.texpath != path)
        {
            self.ReleaseShared();
            self.texpath = path;
            self.loaded = false;
        }
        return self;
    }

    // RVA 0x232EE18
    private static bool TryReserveLoadSlot()
    {
        if (Time.frameCount != lastLoadFrame)
        {
            if (Scrolling && Time.frameCount - lastLoadFrame < 2)
            {
                return false;
            }
            loadsThisFrame = 0;
            lastLoadFrame = Time.frameCount;
        }
        if (loadsThisFrame > 0)
        {
            return false;
        }
        loadsThisFrame++;
        return true;
    }

    // RVA 0x232EF60
    private void Update()
    {
        if (mri == null)
        {
            mri = GetComponent<RawImage>();
        }
        if (mri == null)
        {
            return;
        }
        if (!placeholderCached)
        {
            // ? decompiler labeled this field read oddly (super.m_Corners); mri.texture fits the placeholder cache
            placeholderTex = mri.texture;
            placeholderCached = true;
        }
        bool visible = IsVisible();
        bool wasLoaded = loaded;
        if (!keepLoaded)
        {
            if (visible)
            {
                if (!wasLoaded)
                {
                    LoadNow();
                }
            }
            else if (wasLoaded)
            {
                UnloadNow();
            }
        }
        else if (!wasLoaded && visible)
        {
            LoadShared();
        }
    }

    // RVA 0x232F7AC
    private void LateUpdate()
    {
        if (keepLoaded && !loaded && mri != null && !Scrolling)
        {
            LoadShared();
        }
    }

    // RVA 0x232F0C8
    private bool IsVisible()
    {
        mri.rectTransform.GetWorldCorners(corners);
        Canvas canvas = mri.canvas;
        Camera cam = null;
        if (canvas != null)
        {
            cam = (canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera;
        }
        float maxY = float.MinValue;
        float minY = float.MaxValue;
        for (int i = 0; i < 4; i++)
        {
            // ? decompiler dropped the screen-point read: it shows corners[i].y in both branches but calls
            //   WorldToScreenPoint only when cam != null, so that branch's value is the projected screen Y
            float y = (cam != null) ? RectTransformUtility.WorldToScreenPoint(cam, corners[i]).y : corners[i].y;
            minY = Mathf.Min(minY, y);
            maxY = Mathf.Max(maxY, y);
        }
        float margin = Screen.height * visibilityMarginScreens;
        return maxY >= -margin && minY <= (float)Screen.height + margin;
    }

    // RVA 0x232F868
    private static Texture2D Decode(string path)
    {
        Texture2D texture = new Texture2D(2, 2);
        byte[] data = File.ReadAllBytes(path);
        texture.LoadImage(data);
        lightBottom[texture] = MeasureLightBottom(texture);
        texture.Apply(false, true);
        return texture;
    }

    // RVA 0x232F96C
    private static bool MeasureLightBottom(Texture2D t)
    {
        float sum = 0f;
        for (int x = 0; x < 24; x++)
        {
            float u = (float)x * 0.7f / 23f + 0.15f;
            for (int y = 0; y < 3; y++)
            {
                float v = (float)y * 0.04f + 0.04f;
                // ? the decompiler conflated the GetPixelBilinear result channels with locals; luma = 0.299R+0.587G+0.114B
                Color c = t.GetPixelBilinear(u, v);
                sum += c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
            }
        }
        return sum / 72f > 0.72f;
    }

    // RVA 0x232FA64
    private static void Free(Texture2D t)
    {
        if (t == null)
        {
            return;
        }
        lightBottom.Remove(t);
        UnityEngine.Object.Destroy(t);
    }

    // RVA 0x232F654
    private void LoadNow()
    {
        if (File.Exists(texpath) && TryReserveLoadSlot())
        {
            Free(mtexture);
            mtexture = Decode(texpath);
            mri.texture = mtexture;
            loaded = true;
            initiaited = true;
        }
    }

    // RVA 0x232F340
    private void LoadShared()
    {
        if (!File.Exists(texpath))
        {
            return;
        }
        DateTime writeTime = File.GetLastWriteTimeUtc(texpath);
        Texture2D texture = null;
        bool valid = false;
        if (shared.TryGetValue(texpath, out texture) && texture != null
            && sharedTime.TryGetValue(texpath, out DateTime cachedTime) && cachedTime == writeTime)
        {
            valid = true;
        }
        if (!valid)
        {
            if (!TryReserveLoadSlot())
            {
                return;
            }
            Free(texture);
            texture = Decode(texpath);
            shared[texpath] = texture;
            sharedTime[texpath] = writeTime;
        }
        sharedUsers.TryGetValue(texpath, out int users);
        sharedUsers[texpath] = users + 1;
        sharedIdle.Remove(texpath);
        usingShared = texpath;
        mri.texture = texture;
        loaded = true;
        initiaited = true;
    }

    // RVA 0x232EB34
    private void ReleaseShared()
    {
        if (usingShared == null)
        {
            return;
        }
        sharedUsers.TryGetValue(usingShared, out int users);
        if (users < 2)
        {
            sharedUsers.Remove(usingShared);
            sharedIdle.AddLast(usingShared);
            while (sharedIdle.Count > MaxIdleShared)
            {
                LinkedListNode<string> first = sharedIdle.First;
                if (first == null)
                {
                    break;
                }
                string key = first.Value;
                sharedIdle.RemoveFirst();
                if (shared.TryGetValue(key, out Texture2D texture))
                {
                    Free(texture);
                }
                shared.Remove(key);
                sharedTime.Remove(key);
            }
        }
        else
        {
            sharedUsers[usingShared] = users - 1;
        }
        usingShared = null;
    }

    // RVA 0x232F718
    private void UnloadNow()
    {
        if (placeholderCached)
        {
            mri.texture = placeholderTex;
        }
        Free(mtexture);
        mtexture = null;
        loaded = false;
    }

    // RVA 0x232FB44
    private void OnDestroy()
    {
        Free(mtexture);
        ReleaseShared();
    }

    // RVA 0x232FBA4
    public rawimage_async_load()
    {
    }
}
