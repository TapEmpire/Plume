// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/ModelRatingManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ModelRatingManager : MonoBehaviour
{
    public string googleSheetWebAppUrl = "";

    private int pendingRating;

    private string pendingModelName = "";

    // RVA get 0x22CF26C / set 0x22CF2B4
    public static ModelRatingManager Instance { get; private set; }

    // RVA 0x22CF30C
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // RVA 0x22CF46C
    public string GetCurrentModelName()
    {
        if (cam3dmanager.me == null)
        {
            return "unknown";
        }
        if (cam3dmanager.me.active_model == null)
        {
            return "unknown";
        }
        return cam3dmanager.me.active_model.name.Replace("(Clone)", "");
    }

    // RVA 0x22CF5D8
    public void SetPendingRating(int rating)
    {
        pendingRating = rating;
        pendingModelName = GetCurrentModelName();
    }

    // RVA 0x22CF5FC
    public void SubmitPendingRating()
    {
        if (pendingRating > 0 && !string.IsNullOrEmpty(pendingModelName))
        {
            SaveRatingLocal(pendingModelName, pendingRating);
            StartCoroutine(SendRatingToSheet(pendingModelName, pendingRating));
            Debug.Log(string.Format("[ModelRating] Submitted rating {0} for model '{1}'", pendingRating, pendingModelName));
            pendingRating = 0;
            pendingModelName = "";
        }
    }

    // RVA 0x22CF7DC
    public int GetSavedRating(string modelName)
    {
        string key = GetPrefsKey(modelName);
        return PlayerPrefs.GetInt(key, 0);
    }

    // RVA 0x22CF840
    public void OnRatingScreenOpened()
    {
        pendingModelName = GetCurrentModelName();
        string key = GetPrefsKey(pendingModelName);
        pendingRating = PlayerPrefs.GetInt(key, 0);
    }

    // RVA 0x22CF728
    private void SaveRatingLocal(string modelName, int rating)
    {
        string key = GetPrefsKey(modelName);
        PlayerPrefs.SetInt(key, rating);
        PlayerPrefs.Save();
    }

    // RVA 0x22CF7F4
    private string GetPrefsKey(string modelName)
    {
        return "model_rating_" + modelName;
    }

    // RVA 0x22CF74C (iterator body is <SendRatingToSheet>d__15.MoveNext, RVA 0x22CF928; dispose via <>m__Finally1, RVA 0x22CFD00)
    private IEnumerator SendRatingToSheet(string modelName, int rating)
    {
        if (!string.IsNullOrEmpty(googleSheetWebAppUrl))
        {
            string deviceId = SystemInfo.deviceUniqueIdentifier;
            string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            WWWForm form = new WWWForm();
            form.AddField("deviceId", deviceId);
            form.AddField("modelName", modelName);
            form.AddField("rating", rating);
            form.AddField("timestamp", timestamp);
            using (UnityWebRequest request = UnityWebRequest.Post(googleSheetWebAppUrl, form))
            {
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("[ModelRating] Rating sent to Google Sheets successfully");
                }
                else
                {
                    Debug.LogWarning("[ModelRating] Failed to send rating: " + request.error);
                }
            }
        }
        else
        {
            Debug.LogWarning("[ModelRating] Google Sheet Web App URL is not set!");
        }
    }

    // RVA 0x22CF8A4
    public ModelRatingManager()
    {
    }
}
