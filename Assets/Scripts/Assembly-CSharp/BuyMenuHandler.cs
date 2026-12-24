// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/BuyMenuHandler.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// The three skeleton d__NN state-machine types are the compiler's coroutine machinery; they are rendered here as
// the IEnumerator methods they came from.
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyMenuHandler : MonoBehaviour
{
    public GameObject buyMenuWindow;

    public GameObject welcomeWindow;

    public GameObject mainContentPanel;

    public GameObject discountOfferPanel;

    public Button closeMainButton;

    public Button closeDiscountButton;

    public Button buyDiscountButton;

    public TextMeshProUGUI discountPriceText;

    public GameObject freeModelsOfferPanel;

    public TextMeshProUGUI freeOfferPriceText;

    public TextMeshProUGUI freeOfferMonthlyText;

    public string freeOfferMonthlyFormat = "That's just {price}/month";

    public Button buyFreeOfferButton;

    public Button closeFreeOfferButton;

    public PurchaseLoadingOverlay loadingOverlay;

    public TextMeshProUGUI restoreResultText;

    public string restoreSuccessText = "Purchases restored!";

    public string restoreNothingText = "Nothing to restore.";

    private bool _isShowingDiscount;

    private bool _isShowingFreeOffer;

    private bool _freeOfferPurchaseInFlight;

    // RVA 0x22BCD80
    private void OnEnable()
    {
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.OnSubscriptionChanged += OnPurchaseResult;
            IAPManager.Instance.OnPurchaseStarted += OnPurchaseStarted;
            IAPManager.Instance.OnPurchaseFailedEvent += OnPurchaseFailedHandler;
            IAPManager.Instance.OnRestoreCompleted += OnRestoreCompletedHandler;
        }
        if (DiscountOfferManager.Instance != null)
        {
            DiscountOfferManager.Instance.OnShowDiscountOffer += ShowDiscountOffer;
            DiscountOfferManager.Instance.OnDiscountPurchased += OnDiscountPurchased;
        }
        else
        {
            StartCoroutine(SubscribeToDiscountManagerDelayed());
        }
        if (FreeModelsOfferManager.Instance != null)
        {
            FreeModelsOfferManager.Instance.OnShowFreeModelsOffer += ShowFreeModelsOffer;
        }
        else
        {
            StartCoroutine(SubscribeToFreeOfferManagerDelayed());
        }
    }

    // RVA 0x22BD6FC (iterator body is <SubscribeToFreeOfferManagerDelayed>d__22.MoveNext, RVA 0x22C0A2C)
    private IEnumerator SubscribeToFreeOfferManagerDelayed()
    {
        while (FreeModelsOfferManager.Instance == null)
        {
            yield return null;
        }
        FreeModelsOfferManager.Instance.OnShowFreeModelsOffer += ShowFreeModelsOffer;
    }

    // RVA 0x22BD5F4 (iterator body is <SubscribeToDiscountManagerDelayed>d__23.MoveNext, RVA 0x22C0818)
    private IEnumerator SubscribeToDiscountManagerDelayed()
    {
        while (DiscountOfferManager.Instance == null)
        {
            yield return null;
        }
        DiscountOfferManager.Instance.OnShowDiscountOffer += ShowDiscountOffer;
        DiscountOfferManager.Instance.OnDiscountPurchased += OnDiscountPurchased;
    }

    // RVA 0x22BD7B8
    private void OnDisable()
    {
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.OnSubscriptionChanged -= OnPurchaseResult;
            IAPManager.Instance.OnPurchaseStarted -= OnPurchaseStarted;
            IAPManager.Instance.OnPurchaseFailedEvent -= OnPurchaseFailedHandler;
        }
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.OnRestoreCompleted -= OnRestoreCompletedHandler;
        }
        if (DiscountOfferManager.Instance != null)
        {
            DiscountOfferManager.Instance.OnShowDiscountOffer -= ShowDiscountOffer;
            DiscountOfferManager.Instance.OnDiscountPurchased -= OnDiscountPurchased;
        }
        if (FreeModelsOfferManager.Instance != null)
        {
            FreeModelsOfferManager.Instance.OnShowFreeModelsOffer -= ShowFreeModelsOffer;
        }
        StopAllCoroutines();
    }

    // RVA 0x22BE0DC
    private void OnDiscountPurchased()
    {
        if (discountOfferPanel != null && discountOfferPanel.activeInHierarchy)
        {
            CloseBuyMenu();
            if (welcomeWindow != null)
            {
                welcomeWindow.SetActive(true);
            }
        }
    }

    // RVA 0x22BE2AC
    private void Start()
    {
        SetupButtons();
        if (discountOfferPanel != null)
        {
            discountOfferPanel.SetActive(false);
        }
        if (freeModelsOfferPanel != null)
        {
            freeModelsOfferPanel.SetActive(false);
        }
    }

    // RVA 0x22BE378
    private void SetupButtons()
    {
        if (closeMainButton != null)
        {
            closeMainButton.onClick.AddListener(OnCloseMainButtonClick);
        }
        if (closeDiscountButton != null)
        {
            closeDiscountButton.onClick.AddListener(OnCloseDiscountButtonClick);
        }
        if (buyDiscountButton != null)
        {
            buyDiscountButton.onClick.AddListener(OnBuyDiscountButtonClick);
        }
        if (buyFreeOfferButton != null)
        {
            buyFreeOfferButton.onClick.AddListener(OnBuyFreeOfferButtonClick);
        }
        if (closeFreeOfferButton != null)
        {
            closeFreeOfferButton.onClick.AddListener(OnCloseFreeOfferButtonClick);
        }
    }

    // RVA 0x22BE65C
    private void OnPurchaseResult(bool isSubscribed)
    {
        if (loadingOverlay != null)
        {
            loadingOverlay.Hide();
        }
        if (!isSubscribed)
        {
            return;
        }
        if (buyMenuWindow != null && buyMenuWindow.activeInHierarchy)
        {
            Debug.Log("[BuyMenu] Покупка успешна!");
            CloseBuyMenu();
            if (welcomeWindow != null)
            {
                welcomeWindow.SetActive(true);
            }
        }
        if (freeModelsOfferPanel != null && freeModelsOfferPanel.activeInHierarchy)
        {
            bool wasInFlight = _freeOfferPurchaseInFlight;
            _freeOfferPurchaseInFlight = false;
            CloseFreeOffer();
            if (wasInFlight && welcomeWindow != null)
            {
                welcomeWindow.SetActive(true);
            }
        }
    }

    // RVA 0x22BE95C
    private void OnPurchaseStarted()
    {
        if (loadingOverlay != null)
        {
            loadingOverlay.Show(null);
        }
    }

    // RVA 0x22BEB1C
    private void OnPurchaseFailedHandler(string reason)
    {
        if (loadingOverlay != null)
        {
            loadingOverlay.Hide();
        }
        _freeOfferPurchaseInFlight = false;
        if (!string.IsNullOrEmpty(reason))
        {
            Debug.Log("[BuyMenu] Purchase failed: " + reason);
        }
    }

    // RVA 0x22BEC1C
    private void OnRestoreCompletedHandler(bool success)
    {
        if (restoreResultText == null)
        {
            return;
        }
        restoreResultText.text = Loc.L(success ? restoreSuccessText : restoreNothingText);
        restoreResultText.gameObject.SetActive(true);
        StartCoroutine(HideRestoreTextDelayed());
    }

    // RVA 0x22BEEC8 (iterator body is <HideRestoreTextDelayed>d__32.MoveNext, RVA 0x22C06C8)
    private IEnumerator HideRestoreTextDelayed()
    {
        yield return new WaitForSeconds(3f);
        if (restoreResultText != null)
        {
            restoreResultText.gameObject.SetActive(false);
        }
    }

    // RVA 0x22BEF5C
    public void OnBuyButtonClick()
    {
        // binary inlines IAPManager.BuySelectedSubscription() (which calls BuySubscription(selectedSubscriptionID))
        IAPManager.Instance.BuySelectedSubscription();
    }

    // RVA 0x22BEFB0
    private void OnCloseMainButtonClick()
    {
        if (_isShowingDiscount)
        {
            return;
        }
        if (AnalyticsManager.Instance != null)
        {
            int closeCountSoFar = DiscountOfferManager.Instance != null ? DiscountOfferManager.Instance.GetCloseCount() : 0;
            AnalyticsManager.Instance.LogPaywallDismissed("regular", closeCountSoFar);
        }
        if (DiscountOfferManager.Instance != null && DiscountOfferManager.Instance.OnSubscriptionWindowClosed())
        {
            return;
        }
        CloseBuyMenu();
    }

    // RVA 0x22BF498
    private void OnCloseDiscountButtonClick()
    {
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPaywallDismissed("promo_yearly", 0);
        }
        if (DiscountOfferManager.Instance != null)
        {
            DiscountOfferManager.Instance.OnDiscountWindowClosed();
        }
        CloseBuyMenu();
    }

    // RVA 0x22BF67C
    private void OnBuyDiscountButtonClick()
    {
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.BuyDiscountYearlySubscription();
        }
    }

    // RVA 0x22BF794
    private void ShowDiscountOffer()
    {
        Debug.Log("[BuyMenu] ShowDiscountOffer CALLED!");
        _isShowingDiscount = true;
        if (buyMenuWindow != null)
        {
            buyMenuWindow.SetActive(false);
        }
        if (discountOfferPanel != null)
        {
            discountOfferPanel.SetActive(true);
        }
        UpdateDiscountPrice();
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPaywallShown("promo_yearly");
        }
        Debug.Log("[BuyMenu] Показываем скидочное предложение");
    }

    // RVA 0x22BF978
    private void UpdateDiscountPrice()
    {
        if (discountPriceText != null && IAPManager.Instance != null)
        {
            string price = IAPManager.Instance.GetDiscountYearlyPrice();
            discountPriceText.text = Loc.L("{0} yearly", new object[1] { price });
        }
    }

    // RVA 0x22BFC94
    private void ShowFreeModelsOffer()
    {
        _isShowingFreeOffer = true;
        if (freeModelsOfferPanel != null)
        {
            freeModelsOfferPanel.SetActive(true);
        }
        UpdateFreeOfferPrice();
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPaywallShown("free_models_offer");
        }
    }

    // RVA 0x22BFDD8
    private void UpdateFreeOfferPrice()
    {
        if (IAPManager.Instance == null)
        {
            return;
        }
        if (freeOfferPriceText != null)
        {
            string price = IAPManager.Instance.GetDiscountYearlyPrice();
            freeOfferPriceText.text = Loc.L("{0} yearly", new object[1] { price });
        }
        if (freeOfferMonthlyText != null)
        {
            string monthly = IAPManager.Instance.GetDiscountYearlyMonthlyPrice();
            freeOfferMonthlyText.text = Loc.L(freeOfferMonthlyFormat).Replace("{price}", monthly);
        }
    }

    // RVA 0x22C01D0
    private void OnBuyFreeOfferButtonClick()
    {
        if (IAPManager.Instance != null)
        {
            _freeOfferPurchaseInFlight = true;
            IAPManager.Instance.BuyDiscountYearlySubscription();
        }
    }

    // RVA 0x22C02B4
    private void OnCloseFreeOfferButtonClick()
    {
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPaywallDismissed("free_models_offer", 0);
        }
        if (FreeModelsOfferManager.Instance != null)
        {
            FreeModelsOfferManager.Instance.OnOfferDismissed();
        }
        CloseFreeOffer();
    }

    // RVA 0x22BE8D0
    private void CloseFreeOffer()
    {
        _isShowingFreeOffer = false;
        _freeOfferPurchaseInFlight = false;
        if (freeModelsOfferPanel != null)
        {
            freeModelsOfferPanel.SetActive(false);
        }
    }

    // RVA 0x22C0464
    public void OpenBuyMenu()
    {
        _isShowingDiscount = false;
        if (mainContentPanel != null)
        {
            mainContentPanel.SetActive(true);
        }
        if (discountOfferPanel != null)
        {
            discountOfferPanel.SetActive(false);
        }
        if (buyMenuWindow != null)
        {
            buyMenuWindow.SetActive(true);
        }
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPaywallShown("regular");
        }
    }

    // RVA 0x22BE1A8
    public void CloseBuyMenu()
    {
        _isShowingDiscount = false;
        _isShowingFreeOffer = false;
        if (buyMenuWindow != null)
        {
            buyMenuWindow.SetActive(false);
        }
        if (discountOfferPanel != null)
        {
            discountOfferPanel.SetActive(false);
        }
        if (freeModelsOfferPanel != null)
        {
            freeModelsOfferPanel.SetActive(false);
        }
    }

    // RVA 0x22C0614
    public bool IsShowingDiscount()
    {
        return _isShowingDiscount;
    }

    // RVA 0x22C061C
    public BuyMenuHandler()
    {
    }
}
