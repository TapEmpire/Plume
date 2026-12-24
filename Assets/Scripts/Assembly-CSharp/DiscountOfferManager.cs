// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/DiscountOfferManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

public class DiscountOfferManager : MonoBehaviour
{
    private const int SHOW_DISCOUNT_EVERY_N_CLOSES = 3;

    private const string PREF_CLOSE_COUNT = "subscription_window_close_count";

    private const string PREF_DISCOUNT_PURCHASED = "discount_subscription_purchased";

    private int _closeCount;

    private bool _discountPurchased;

    // RVA get 0x22C0D24 / set 0x22C0D6C
    public static DiscountOfferManager Instance { get; private set; }

    // RVA add 0x22BD4BC / remove 0x22BDF08 (compiler-generated field-like event accessors)
    public event Action OnShowDiscountOffer;

    // RVA add 0x22BD558 / remove 0x22BDFA4 (compiler-generated field-like event accessors)
    public event Action OnDiscountPurchased;

    // RVA 0x22C0DC4
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        LoadState();
    }

    // RVA 0x22C0F30
    private void LoadState()
    {
        _closeCount = PlayerPrefs.GetInt(PREF_CLOSE_COUNT, 0);
        _discountPurchased = PlayerPrefs.GetInt(PREF_DISCOUNT_PURCHASED, 0) == 1;
        Debug.Log(string.Format("[DiscountOffer] Loaded state: closeCount={0}, discountPurchased={1}", _closeCount, _discountPurchased));
    }

    // RVA 0x22C1060
    private void SaveState()
    {
        PlayerPrefs.SetInt(PREF_CLOSE_COUNT, _closeCount);
        PlayerPrefs.SetInt(PREF_DISCOUNT_PURCHASED, _discountPurchased ? 1 : 0);
        PlayerPrefs.Save();
    }

    // RVA 0x22BF1D8
    public bool OnSubscriptionWindowClosed()
    {
        // IAPManager.IsSubscribed() returns (_isLifetime || _isSubscribed); the decompiler inlined it to the
        // two field reads. The pseudo-C evaluates this guard twice (duplicated && short-circuit) — one check here.
        if (IAPManager.Instance != null && IAPManager.Instance.IsSubscribed())
        {
            Debug.Log("[DiscountOffer] User already subscribed, skipping offer");
            return false;
        }
        _closeCount++;
        SaveState();
        Debug.Log(string.Format("[DiscountOffer] Window closed. Count: {0}/{1}", _closeCount, SHOW_DISCOUNT_EVERY_N_CLOSES));
        if (_closeCount >= SHOW_DISCOUNT_EVERY_N_CLOSES)
        {
            _closeCount = 0;
            SaveState();
            Debug.Log("[DiscountOffer] Showing discount offer!");
            OnShowDiscountOffer?.Invoke();
            return true;
        }
        return false;
    }

    // RVA 0x22BF614
    public void OnDiscountWindowClosed()
    {
        Debug.Log("[DiscountOffer] Discount window closed (not counted)");
    }

    // RVA 0x22C1100
    public void OnDiscountSubscriptionPurchased()
    {
        _discountPurchased = true;
        _closeCount = 0;
        SaveState();
        Debug.Log("[DiscountOffer] Discount subscription purchased! Will never show again.");
        OnDiscountPurchased?.Invoke();
    }

    // RVA 0x22C11A4
    public bool IsDiscountPurchased()
    {
        return _discountPurchased;
    }

    // RVA 0x22C11AC
    public int GetCloseCount()
    {
        return _closeCount;
    }

    // RVA 0x22C11B4
    public int GetShowEveryN()
    {
        return SHOW_DISCOUNT_EVERY_N_CLOSES;
    }

    // RVA 0x22C11BC
    public DiscountOfferManager()
    {
    }
}
