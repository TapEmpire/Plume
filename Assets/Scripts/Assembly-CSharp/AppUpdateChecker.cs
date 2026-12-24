// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/AppUpdateChecker.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class AppUpdateChecker : MonoBehaviour
{
    public string appStoreId;

    public bool forceShowForTesting;

    // RVA 0x22BCA9C
    private void Start()
    {
    }

    // RVA 0x22BCAA0
    private void OnVersionFetched(string storeVersion)
    {
        if (storeVersion == "error")
        {
            return;
        }
        if (IsNewerVersion(storeVersion, Application.version))
        {
            string skippedVersion = PlayerPrefs.GetString("SkippedUpdateVersion", "");
            // ? the comparison (storeVersion == skippedVersion) is computed here but its result is
            //   discarded in the pseudo-C; the branch it gated (presumably showing the update prompt
            //   unless this version was already skipped) was dropped by the decompiler.
            _ = storeVersion == skippedVersion;
        }
    }

    // RVA 0x22BCCB8
    private void OnUpdateSkipped(string storeVersion)
    {
        PlayerPrefs.SetString("SkippedUpdateVersion", storeVersion);
        PlayerPrefs.Save();
    }

    // RVA 0x22BCD0C
    private void OnUpdateAccepted(string _)
    {
    }

    // RVA 0x22BCB80
    private static bool IsNewerVersion(string storeVersion, string currentVersion)
    {
        string[] storeParts = storeVersion.Split('.');
        string[] currentParts = currentVersion.Split('.');
        int count = Mathf.Max(storeParts.Length, currentParts.Length);
        bool result = false;
        for (int i = 0; i < count; i++)
        {
            int storeNum = 0;
            if (i < storeParts.Length && int.TryParse(storeParts[i], out int sv))
            {
                storeNum = sv;
            }
            int currentNum = 0;
            if (i < currentParts.Length && int.TryParse(currentParts[i], out int cv))
            {
                currentNum = cv;
            }
            result = currentNum < storeNum;
            if (storeNum != currentNum)
            {
                break;
            }
        }
        return result;
    }

    // RVA 0x22BCD10
    public AppUpdateChecker()
    {
    }
}
