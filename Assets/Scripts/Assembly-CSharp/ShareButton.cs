// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/ShareButton.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class ShareButton : MonoBehaviour
{
    private const string IOS_APP_URL = "https://apps.apple.com/app/id6753200696";

    private const string ANDROID_APP_URL = "https://play.google.com/store/apps/details?id=com.plumeplus.plume";

    private const string SHARE_TEXT = "Look at this awesome app!";

    // RVA 0x22D5998
    public void OnShareClicked()
    {
        // ? the decompiler conflated `this` with the localized-text local; the call is ShareAndroid(text, url)
        ShareAndroid(Loc.L(SHARE_TEXT), ANDROID_APP_URL);
    }

    // RVA 0x22D5A20
    private void ShareAndroid(string text, string url)
    {
        using (AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent"))
        using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent"))
        {
            intent.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
            intent.Call<AndroidJavaObject>("setType", "text/plain");
            intent.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), text + " " + url);
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, Loc.L("Share via")))
            {
                currentActivity.Call("startActivity", chooser);
            }
        }
    }

    // RVA 0x22D654C
    public ShareButton()
    {
    }
}
