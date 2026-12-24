// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/FreeModelsOfferManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FreeModelsOfferManager : MonoBehaviour
{
    public static FreeModelsOfferManager Instance;

    public pmodellibrary modellib;

    // RVA add 0x22BD660 / remove 0x22BE040 (field-like event; backing field OnShowFreeModelsOffer at 0x28)
    public event Action OnShowFreeModelsOffer;

    private const int MAX_DISMISSES = 5;

    private const string KEY_DISMISS_COUNT = "free_offer_dismiss_count";

    private const string KEY_CHECKPOINT_FIRED = "free_all_painted_checkpoint";

    private bool shownThisSession;

    // RVA 0x22C11C4
    private void Awake()
    {
        Instance = this;
    }

    // RVA 0x22C121C
    public void TryShowOnLaunch()
    {
        StartCoroutine(TryShowOnLaunchRoutine());
    }

    // RVA 0x22C123C (iterator body is <TryShowOnLaunchRoutine>d__11.MoveNext, RVA 0x22C1C34)
    private IEnumerator TryShowOnLaunchRoutine()
    {
        yield return null;
        yield return null;
        float storeTimeout = Time.unscaledTime + 5f;
        // IsInitialized() is private; IAPManager.IsStoreReady() is its public twin (identical body: StoreController != null && StoreExtensionProvider != null)
        while ((IAPManager.Instance == null || !IAPManager.Instance.IsStoreReady()) && Time.unscaledTime < storeTimeout)
        {
            yield return null;
        }
        float subTimeout = Time.unscaledTime + 5f;
        while (OnShowFreeModelsOffer == null && Time.unscaledTime < subTimeout)
        {
            yield return null;
        }
        TryShow();
    }

    // RVA 0x22C12D0 (4-byte tail-call wrapper into TryShow at 0x22C12D4)
    public void TryShowAfterCompletion()
    {
        TryShow();
    }

    // RVA 0x22C0400
    public void OnOfferDismissed()
    {
        int count = PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0);
        PlayerPrefs.SetInt(KEY_DISMISS_COUNT, count + 1);
        PlayerPrefs.Save();
    }

    // RVA 0x22C12D4
    private void TryShow()
    {
        // IAPManager.IsSubscribed() (public) returns "_isLifetime || _isSubscribed", the two private fields the pseudo-C reads
        if (IAPManager.Instance != null && IAPManager.Instance.IsSubscribed())
        {
            return;
        }
        if (scene_container.me != null && scene_container.me.purchased > 0)
        {
            return;
        }
        if (PlayerPrefs.GetInt(KEY_CHECKPOINT_FIRED, 0) == 0 && AllFreeModelsColored())
        {
            PlayerPrefs.SetInt(KEY_CHECKPOINT_FIRED, 1);
            PlayerPrefs.Save();
            if (AnalyticsManager.Instance != null)
            {
                AnalyticsManager.Instance.LogAllFreePainted();
            }
        }
        if (!shownThisSession)
        {
            if (PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0) < MAX_DISMISSES && AllFreeModelsColored())
            {
                shownThisSession = true;
                if (RateUsManager.Instance != null && RateUsManager.Instance.IsShowing)
                {
                    // <TryShow>b__14_0: invoke the offer once the rate-us dialog is dismissed
                    RateUsManager.Instance.ShowAfterDismiss(delegate
                    {
                        OnShowFreeModelsOffer?.Invoke();
                    });
                    return;
                }
                OnShowFreeModelsOffer?.Invoke();
            }
        }
    }

    // RVA 0x22C161C
    public bool AllFreeModelsColored()
    {
        if (modellib == null || modellib.folders == null || cam3dmanager.me == null)
        {
            return false;
        }
        int painted = 0;
        for (int i = 0; i < modellib.folders.Length; i++)
        {
            pmodellibrary.pfolder folder = modellib.folders[i];
            if (folder == null || folder.models == null)
            {
                continue;
            }
            for (int j = 0; j < folder.models.Length; j++)
            {
                GameObject go = folder.models[j];
                if (go == null)
                {
                    continue;
                }
                p_model_info info = go.GetComponent<p_model_info>();
                if (info == null)
                {
                    continue;
                }
                // ? decompiler read a byte at offset 0x48 (dump.cs: skymode int); canbefree (0x68) is the intended "free model" flag
                if (info.canbefree)
                {
                    if (!IsModelDoneOnDisk(go.name))
                    {
                        return false;
                    }
                    painted++;
                }
            }
        }
        return painted > 0;
    }

    // RVA 0x22C19D0
    private bool IsModelDoneOnDisk(string modelName)
    {
        string path = Path.Combine(Application.persistentDataPath, modelName + ".json");
        if (!File.Exists(path))
        {
            return false;
        }
        string text = File.ReadAllText(path);
        if (text.Length <= 1)
        {
            return false;
        }
        p_model_info info = new p_model_info();
        JsonUtility.FromJsonOverwrite(text, info);
        List<p_model_info.modelitem> items = info.myitems;
        if (items == null || items.Count == 0)
        {
            return false;
        }
        int painted = 0;
        for (int index = 0; index < items.Count; index++)
        {
            p_model_info.modelitem item = items[index];
            Color clean = cam3dmanager.me.clean_model_color;
            Color c = item.color;
            float dr = c.r - clean.r;
            float dg = c.g - clean.g;
            float db = c.b - clean.b;
            float da = c.a - clean.a;
            if (dr * dr + dg * dg + db * db + da * da >= 1E-10f)
            {
                painted++;
            }
        }
        return (float)items.Count * 0.8f < (float)painted;
    }
}
