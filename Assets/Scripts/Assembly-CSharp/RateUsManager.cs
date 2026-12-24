// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/RateUsManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

public class RateUsManager : MonoBehaviour
{
    public static RateUsManager Instance;

    [Header("Rate Us window root (assign in Inspector, keep inactive)")]
    public GameObject rateUsWindow;

    // RVA add 0x22D3170 / remove 0x22D320C (field-like event; backing field OnDismissed at 0x28)
    public event Action OnDismissed;

    private const int MAX_DISMISSES = 3;

    private const string KEY_RATED = "rateus_rated";

    private const string KEY_DISMISS_COUNT = "rateus_dismiss_count";

    private bool dismissedThisSession;

    public bool IsShowing
    {
        // RVA 0x22C1834
        get
        {
            if (rateUsWindow != null)
            {
                return rateUsWindow.activeSelf;
            }
            return false;
        }
    }

    // RVA 0x22D32A8
    private void Awake()
    {
        Instance = this;
        if (rateUsWindow != null)
        {
            rateUsWindow.SetActive(false);
        }
    }

    // RVA 0x22D336C
    public void TryShowOnLaunch(int launchedCount)
    {
        if (launchedCount > 1)
        {
            TryShow();
        }
    }

    // RVA 0x22D3418
    public void TryShowAfterMagic()
    {
        if (PlayerPrefs.GetInt(KEY_RATED, 0) != 1 && !dismissedThisSession)
        {
            if (PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0) < MAX_DISMISSES)
            {
                ShowWindow();
            }
        }
    }

    // RVA 0x22D3118
    public void MarkRated()
    {
        PlayerPrefs.SetInt(KEY_RATED, 1);
        PlayerPrefs.Save();
    }

    // RVA 0x22D341C
    public void OnRateNow()
    {
        MarkRated();
        OpenAndroidStore();
        HideWindow();
        OnDismissed?.Invoke();
    }

    // RVA 0x22D35EC
    public void OnLater()
    {
        dismissedThisSession = true;
        int count = PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0);
        PlayerPrefs.SetInt(KEY_DISMISS_COUNT, count + 1);
        PlayerPrefs.Save();
        HideWindow();
        OnDismissed?.Invoke();
    }

    // RVA 0x22C18BC (lambda body is <>c__DisplayClass17_0.<ShowAfterDismiss>b__0, RVA 0x22D3720)
    public void ShowAfterDismiss(Action action)
    {
        if (action != null)
        {
            Action handler = null;
            handler = delegate
            {
                OnDismissed -= handler;
                action?.Invoke();
            };
            OnDismissed += handler;
        }
    }

    // RVA 0x22D337C
    private void TryShow()
    {
        if (PlayerPrefs.GetInt(KEY_RATED, 0) != 1 && !dismissedThisSession)
        {
            if (PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0) < MAX_DISMISSES)
            {
                ShowWindow();
            }
        }
    }

    // RVA 0x22D3458
    private void OpenAndroidStore()
    {
        Application.OpenURL("market://details?id=com.plumeplus.plume");
    }

    // RVA 0x22D3690
    private void ShowWindow()
    {
        if (rateUsWindow != null)
        {
            rateUsWindow.SetActive(true);
        }
    }

    // RVA 0x22D3564
    private void HideWindow()
    {
        if (rateUsWindow != null)
        {
            rateUsWindow.SetActive(false);
        }
    }
}
