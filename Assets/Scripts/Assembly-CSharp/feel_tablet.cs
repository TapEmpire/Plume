// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/feel_tablet.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;

public class feel_tablet : MonoBehaviour
{
    private CanvasScaler glocanscaler;

    public static bool wearetablet;

    public static bool wide;

    private float baseMatch;

    // RVA 0x2319860
    private static void OrientationAtStart()
    {
        bool allow = IsTabletShaped(Screen.width, Screen.height);
        AllowLandscape(allow);
    }

    // RVA 0x2319924
    private static void AllowLandscape(bool allow)
    {
        if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            if (Screen.autorotateToLandscapeLeft != allow || Screen.autorotateToLandscapeRight != allow)
            {
                Screen.autorotateToLandscapeLeft = allow;
                Screen.autorotateToLandscapeRight = allow;
                Screen.autorotateToPortraitUpsideDown = allow;
            }
        }
    }

    // RVA 0x2319890
    private static bool IsTabletShaped(float w, float h)
    {
        float maxDim = Mathf.Max(w, h);
        // REBUILD: not in the original. A screen shaped like a phone (9:16 or narrower) never counts as a tablet.
        // The diagonal below needs the right dpi, and in the Game view Screen.dpi is the Mac's: 1080x2280 came out
        // at 9.9 inches and got the tablet layout, with the whole UI at half size.
        if (maxDim > 0f && Mathf.Min(w, h) / maxDim < 0.57f)
        {
            return false;
        }
        bool aspectOk = maxDim > 0f && Mathf.Min(w, h) / maxDim > 0.6f;
        bool diagonalOk = Screen.dpi > 0f && Mathf.Sqrt(w * w + h * h) / Screen.dpi >= 7f;
        return aspectOk || diagonalOk;
    }

    // RVA 0x23199D8
    private void Awake()
    {
        glocanscaler = Object.FindFirstObjectByType<CanvasScaler>();
        baseMatch = glocanscaler.matchWidthOrHeight;
        Apply();
    }

    // RVA 0x2319B9C
    private void Update()
    {
        // ? body is identical to Apply(); the source likely called Apply() and the compiler inlined it
        int w = Screen.width;
        int h = Screen.height;
        bool allow = IsTabletShaped(w, h);
        AllowLandscape(allow);
        wide = (float)h * 1.05f < (float)w;
        if (wide)
        {
            wearetablet = false;
            glocanscaler.referenceResolution = new Vector2(430f, 932f);
            glocanscaler.matchWidthOrHeight = 1f;
        }
        else
        {
            wearetablet = allow;
            glocanscaler.matchWidthOrHeight = baseMatch;
            glocanscaler.referenceResolution = allow ? new Vector2(860f, 1864f) : new Vector2(430f, 932f);
        }
    }

    // RVA 0x2319A70
    private void Apply()
    {
        int w = Screen.width;
        int h = Screen.height;
        bool allow = IsTabletShaped(w, h);
        AllowLandscape(allow);
        wide = (float)h * 1.05f < (float)w;
        if (wide)
        {
            wearetablet = false;
            glocanscaler.referenceResolution = new Vector2(430f, 932f);
            glocanscaler.matchWidthOrHeight = 1f;
        }
        else
        {
            wearetablet = allow;
            glocanscaler.matchWidthOrHeight = baseMatch;
            glocanscaler.referenceResolution = allow ? new Vector2(860f, 1864f) : new Vector2(430f, 932f);
        }
    }

    // RVA 0x2319BA0
    public feel_tablet()
    {
    }
}
