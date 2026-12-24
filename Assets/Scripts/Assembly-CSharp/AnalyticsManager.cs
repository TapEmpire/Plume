// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/AnalyticsManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using GameAnalyticsSDK;
using UnityEngine;

public class AnalyticsManager : MonoBehaviour
{
    private bool _initialized;

    // RVA get 0x22BC118 / set 0x22BC160
    public static AnalyticsManager Instance { get; private set; }

    // RVA 0x22BC1B8
    public static bool IsSandboxOrTestFlight()
    {
        return false;
    }

    // RVA 0x22BC1C0
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            return;
        }
        if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    // RVA 0x22BC330
    private void Start()
    {
        GameAnalytics.Initialize();
        _initialized = true;
        SetCustomDimension02_DeviceType();
        SetCustomDimension03_AppVersion();
    }

    // RVA 0x22BC47C
    public void LogModelStart(string modelName)
    {
        if (_initialized && !string.IsNullOrEmpty(modelName))
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "model", modelName);
        }
    }

    // RVA 0x22BC4F4
    public void LogModelComplete(string modelName, int timeSpentSec)
    {
        if (_initialized && !string.IsNullOrEmpty(modelName))
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "model", modelName, timeSpentSec);
        }
    }

    // RVA 0x22BC580
    public void LogModelAbandoned(string modelName, int percent)
    {
        if (_initialized && !string.IsNullOrEmpty(modelName))
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "model", modelName, percent);
        }
    }

    // RVA 0x22BC60C
    public void LogPremiumPreview(string modelName)
    {
        if (_initialized && !string.IsNullOrEmpty(modelName))
        {
            GameAnalytics.NewDesignEvent("premium:preview:" + modelName);
        }
    }

    // RVA 0x22BC688
    public void LogAllFreePainted()
    {
        if (_initialized)
        {
            GameAnalytics.NewDesignEvent("milestone:all_free_painted");
        }
    }

    // RVA 0x22BC6E4
    public void LogPaywallCtaTap(string tier)
    {
        if (_initialized)
        {
            GameAnalytics.NewDesignEvent("paywall:cta_tap:" + tier);
        }
    }

    // RVA 0x22BC750
    public void LogPurchaseFailed(string reason)
    {
        if (_initialized)
        {
            GameAnalytics.NewDesignEvent("purchase:failed:" + reason);
        }
    }

    // RVA 0x22BC7BC
    public void LogPaywallShown(string trigger)
    {
        if (_initialized)
        {
            GameAnalytics.NewDesignEvent("paywall:shown:" + trigger);
        }
    }

    // RVA 0x22BC828
    public void LogPaywallDismissed(string trigger, int closeCountSoFar)
    {
        if (_initialized)
        {
            GameAnalytics.NewDesignEvent("paywall:dismissed:" + trigger, (float)closeCountSoFar);
        }
    }

    // RVA 0x22BC8A8
    public void LogPurchase(string productId, string currency, int amountCents)
    {
        if (_initialized && !string.IsNullOrEmpty(productId))
        {
            // ? this sandbox/TestFlight guard was optimized out of the decompiled body (IsSandboxOrTestFlight is a const-false
            //   stub); the method's metadata-init block still references the "skip business event" string and Debug, so it was in source.
            if (IsSandboxOrTestFlight())
            {
                Debug.Log("[Analytics] Sandbox/TestFlight: skip business event for " + productId);
                return;
            }
            GameAnalytics.NewBusinessEvent(currency, amountCents, "subscription", productId, "store");
        }
    }

    // RVA 0x22BC968
    public void LogIapInitFailed(string message)
    {
        if (_initialized)
        {
            GameAnalytics.NewErrorEvent(GAErrorSeverity.Error, "iap_init_failed: " + message);
        }
    }

    // RVA 0x22BC9DC
    public void LogModelLoadFailed(string modelName, string message)
    {
        if (_initialized)
        {
            GameAnalytics.NewErrorEvent(GAErrorSeverity.Error, "model_load_failed: " + modelName + ": " + message);
        }
    }

    // RVA 0x22BCA7C
    public void SetSubscriptionTier(string tier)
    {
        if (_initialized)
        {
            GameAnalytics.SetCustomDimension01(tier);
        }
    }

    // RVA 0x22BC354
    private void SetCustomDimension02_DeviceType()
    {
        string customDimension = "phone";
        if (Screen.dpi > 0f)
        {
            float widthInches = (float)Screen.width / Screen.dpi;
            float heightInches = (float)Screen.height / Screen.dpi;
            if (6.5f <= Mathf.Sqrt(widthInches * widthInches + heightInches * heightInches))
            {
                customDimension = "tablet";
            }
        }
        GameAnalytics.SetCustomDimension02(customDimension);
    }

    // RVA 0x22BC424
    private void SetCustomDimension03_AppVersion()
    {
        GameAnalytics.SetCustomDimension03(Application.version);
    }

    // RVA 0x22BCA94
    public AnalyticsManager()
    {
    }
}
