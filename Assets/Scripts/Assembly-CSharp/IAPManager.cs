// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/IAPManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: 3 errors, all DummyDll metadata defects, not translation errors:
//   - StandardPurchasingModule carries a bogus "SmallXmlParser.IAttrList" interface in DummyDll -> CS7069 (unresolvable),
//     which cascades to CS1503 (compiler can't see it derives from IPurchasingModule). Unavoidable: InitializePurchasing must reference it.
//   - IAppleExtensions lacks its real IStoreExtension base in DummyDll -> CS0311 on GetExtension<IAppleExtensions>().
// NOTE: skeleton lists base types "MonoBehaviour, IDisposable", but the binary's vtable slots (OnInitialized/
//   OnInitializeFailed x2/ProcessPurchase/OnPurchaseFailed) and the UnityPurchasing.Initialize((IStoreListener)this)
//   call show it implements IStoreListener; declared as such here so the file compiles. No Dispose() exists in the
//   metadata, so IDisposable is omitted. // ? interface-list discrepancy
using System;
using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using GameAnalyticsSDK;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using UnityEngine.UI;

public class IAPManager : MonoBehaviour, IStoreListener
{
    public const string SUBSCRIPTION_WEEKLY = "subscription_weekly_01";

    public const string SUBSCRIPTION_MONTHLY = "subscription_monthly_01";

    public const string SUBSCRIPTION_YEARLY = "subscription_yearly_01";

    public const string SUBSCRIPTION_YEARLY_DISCOUNT = "subscription_yearly_02d";

    public const string LIFETIME_ACCESS = "lifetime_access_01";

    private const string PREF_IS_SUBSCRIBED = "is_subscribed";

    private const string PREF_ACTIVE_SUBSCRIPTION = "active_subscription";

    private const string PREF_SUBSCRIPTION_EXPIRE_DATE = "subscription_expire_date";

    private const string PREF_IS_LIFETIME = "is_lifetime_access";

    private const int GRACE_PERIOD_DAYS = 1;

    private string selectedSubscriptionID = SUBSCRIPTION_MONTHLY;

    public Button weeklyButton;

    public Button monthlyButton;

    public Button yearlyButton;

    public Button lifetimeButton;

    public Button purchaseButton;

    public Button restoreButton;

    public Color selectedColor = new Color(0.3f, 0.7f, 1f, 1f);

    public Color normalColor = new Color(1f, 1f, 1f, 1f);

    private Action<bool> m_OnSubscriptionChanged;

    private Action<string> m_OnSubscriptionSelected;

    private Action m_OnPurchaseStarted;

    private Action<string> m_OnPurchaseFailedEvent;

    private Action<bool> m_OnRestoreCompleted;

    private bool _isSubscribed;

    private bool _isLifetime;

    private DateTime _expireDate = DateTime.MinValue;

    private static bool _appReceiptMissing;

    private bool _receiptUnreadable;

    private string _purchaseInFlight;

    // Field initializers above (selectedSubscriptionID, selectedColor, normalColor, _expireDate) are the .ctor stores (RVA 0x22C8458).

    // RVA 0x22C3EF4 / 0x22C3F3C
    public static IAPManager Instance { get; private set; }

    // RVA 0x22C3F94 / 0x22C3FDC
    public static IStoreController StoreController { get; private set; }

    // RVA 0x22C402C / 0x22C4074
    public static IExtensionProvider StoreExtensionProvider { get; private set; }

    // RVA 0x22C4224
    private bool ReceiptUnavailable => _appReceiptMissing || _receiptUnreadable;

    // RVA 0x22C5698
    private bool Forward => Instance != null && Instance != this;

    // RVA 0x22BD210 (add) / 0x22BDC5C (remove)
    public event Action<bool> OnSubscriptionChanged;

    // RVA 0x22C40C4 (add) / 0x22C4174 (remove)
    public event Action<string> OnSubscriptionSelected;

    // RVA 0x22BD2C0 (add) / 0x22BDD0C (remove)
    public event Action OnPurchaseStarted;

    // RVA 0x22BD35C (add) / 0x22BDDA8 (remove)
    public event Action<string> OnPurchaseFailedEvent;

    // RVA 0x22BD40C (add) / 0x22BDE58 (remove)
    public event Action<bool> OnRestoreCompleted;

    // RVA 0x22C4288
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

    // RVA 0x22C43F8
    private void Start()
    {
        if (StoreController == null)
        {
            InitializePurchasing();
        }
        else
        {
            ValidateAndSyncSubscription();
            CheckLifetimeAccess();
        }
        SetupButtons();
        SelectSubscription(SUBSCRIPTION_MONTHLY);
    }

    // RVA 0x22C4C84 (button handlers are lambdas <SetupButtons>b__56_0..3, RVA 0x22C8504/0x22C854C/0x22C8594/0x22C85DC)
    private void SetupButtons()
    {
        if (weeklyButton != null)
        {
            weeklyButton.onClick.AddListener(() => SelectSubscription(SUBSCRIPTION_WEEKLY));
        }
        if (monthlyButton != null)
        {
            monthlyButton.onClick.AddListener(() => SelectSubscription(SUBSCRIPTION_MONTHLY));
        }
        if (yearlyButton != null)
        {
            yearlyButton.onClick.AddListener(() => SelectSubscription(SUBSCRIPTION_YEARLY));
        }
        if (lifetimeButton != null)
        {
            lifetimeButton.onClick.AddListener(() => SelectSubscription(LIFETIME_ACCESS));
        }
        if (purchaseButton != null)
        {
            purchaseButton.onClick.AddListener(BuySelectedSubscription);
        }
        if (restoreButton != null)
        {
            restoreButton.onClick.AddListener(RestorePurchases);
        }
    }

    // RVA 0x22C4FE8
    public void SelectSubscription(string subscriptionID)
    {
        selectedSubscriptionID = subscriptionID;
        UpdateButtonsVisualState();
        if (OnSubscriptionSelected != null)
        {
            OnSubscriptionSelected(subscriptionID);
        }
        Debug.Log("[IAP] Selected subscription: " + GetSubscriptionName(subscriptionID));
    }

    // RVA 0x22C50B8
    private void UpdateButtonsVisualState()
    {
        if (weeklyButton != null)
        {
            Image image = weeklyButton.GetComponent<Image>();
            if (image != null)
            {
                image.color = ((selectedSubscriptionID == SUBSCRIPTION_WEEKLY) ? selectedColor : normalColor);
            }
        }
        if (monthlyButton != null)
        {
            Image image = monthlyButton.GetComponent<Image>();
            if (image != null)
            {
                image.color = ((selectedSubscriptionID == SUBSCRIPTION_MONTHLY) ? selectedColor : normalColor);
            }
        }
        if (yearlyButton != null)
        {
            Image image = yearlyButton.GetComponent<Image>();
            if (image != null)
            {
                image.color = ((selectedSubscriptionID == SUBSCRIPTION_YEARLY) ? selectedColor : normalColor);
            }
        }
        if (lifetimeButton != null)
        {
            Image image = lifetimeButton.GetComponent<Image>();
            if (image != null)
            {
                image.color = ((selectedSubscriptionID == LIFETIME_ACCESS) ? selectedColor : normalColor);
            }
        }
    }

    // RVA 0x22C5490
    private string GetSubscriptionName(string subscriptionID)
    {
        if (subscriptionID == SUBSCRIPTION_WEEKLY)
        {
            return "Weekly";
        }
        if (subscriptionID == SUBSCRIPTION_MONTHLY)
        {
            return "Monthly";
        }
        if (subscriptionID == SUBSCRIPTION_YEARLY)
        {
            return "Yearly";
        }
        if (subscriptionID == SUBSCRIPTION_YEARLY_DISCOUNT)
        {
            return "Yearly (Discount)";
        }
        if (subscriptionID == LIFETIME_ACCESS)
        {
            return "Lifetime Access";
        }
        return "Unknown";
    }

    // RVA 0x22C4498
    public void InitializePurchasing()
    {
        if (IsInitialized())
        {
            return;
        }
        StandardPurchasingModule module = StandardPurchasingModule.Instance();
        // REBUILD: Unity IAP (UnityEngine.Purchasing) is stubbed in this rebuild, so its factory returns null.
        // Bail cleanly (no billing) instead of NullReferenceException in builder.AddProduct. Harmless on device
        // (there the module is non-null and init proceeds normally).
        if (module == null)
        {
            return;
        }
        ConfigurationBuilder builder = ConfigurationBuilder.Instance(module, Array.Empty<IPurchasingModule>());
        if (builder == null)
        {
            return;
        }
        builder.AddProduct(SUBSCRIPTION_WEEKLY, ProductType.Subscription);
        builder.AddProduct(SUBSCRIPTION_MONTHLY, ProductType.Subscription);
        builder.AddProduct(SUBSCRIPTION_YEARLY, ProductType.Subscription);
        builder.AddProduct(SUBSCRIPTION_YEARLY_DISCOUNT, ProductType.Subscription);
        builder.AddProduct(LIFETIME_ACCESS, ProductType.NonConsumable);
        UnityPurchasing.Initialize(this, builder);
    }

    // RVA 0x22C5614
    private bool IsInitialized()
    {
        return StoreController != null && StoreExtensionProvider != null;
    }

    // RVA 0x22C5790
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        if (Forward)
        {
            Instance.OnInitialized(controller, extensions);
            return;
        }
        StoreController = controller;
        StoreExtensionProvider = extensions;
        Debug.Log("[IAP] Initialized. Products:");
        Product[] all = controller.products.all;
        foreach (Product product in all)
        {
            Debug.Log(string.Format("[IAP] - {0} | available: {1} | ", product.definition.id, product.availableToPurchase)
                + "receipt: " + (string.IsNullOrEmpty(product.receipt) ? "no" : "yes") + " | price: " + product.metadata.localizedPriceString);
        }
        ValidateAndSyncSubscription();
        CheckLifetimeAccess();
    }

    // RVA 0x22C5B30
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        if (Forward)
        {
            Instance.OnInitializeFailed(error);
            return;
        }
        Debug.LogError(string.Format("[IAP] Init failed: {0}", error));
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogIapInitFailed(error.ToString());
        }
        CheckCachedSubscriptionStatus();
    }

    // RVA 0x22C5FC4
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        if (Forward)
        {
            Instance.OnInitializeFailed(error, message);
            return;
        }
        Debug.LogError(string.Format("[IAP] Init failed: {0} | {1}", error, message));
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogIapInitFailed(error.ToString() + " | " + message);
        }
        CheckCachedSubscriptionStatus();
    }

    // RVA 0x22C465C
    private void ValidateAndSyncSubscription()
    {
        if (!IsInitialized())
        {
            // REBUILD: Unity IAP is stubbed -> store never initializes; stay inert instead of NRE on null StoreController.
            return;
        }
        string bestSubscriptionID = "";
        DateTime bestExpireDate = DateTime.MinValue;
        _receiptUnreadable = false;
        string[] subscriptionIDs = new string[4] { SUBSCRIPTION_WEEKLY, SUBSCRIPTION_MONTHLY, SUBSCRIPTION_YEARLY, SUBSCRIPTION_YEARLY_DISCOUNT };
        bool found = false;
        foreach (string id in subscriptionIDs)
        {
            Product product = StoreController.products.WithID(id);
            if (product != null && product.hasReceipt)
            {
                DateTime expireDate;
                bool valid = ValidateSubscription(product, out expireDate);
                string name = GetSubscriptionName(id);
                if (valid)
                {
                    Debug.Log(string.Format("[IAP] Valid subscription found: {0}, expires: {1}", name, expireDate));
                    if (expireDate > bestExpireDate)
                    {
                        found = true;
                        bestExpireDate = expireDate;
                        bestSubscriptionID = id;
                    }
                }
                else
                {
                    Debug.Log("[IAP] Subscription expired or invalid: " + name);
                }
            }
        }
        if (!found && (_appReceiptMissing || _receiptUnreadable))
        {
            Debug.Log("[IAP] App Store receipt unavailable, using the saved subscription status");
            CheckCachedSubscriptionStatus();
            return;
        }
        SetSubscriptionStatus(found, bestSubscriptionID, bestExpireDate);
    }

    // RVA 0x22C4ACC
    private void CheckLifetimeAccess()
    {
        if (!IsInitialized())
        {
            // REBUILD: Unity IAP is stubbed -> store never initializes; stay inert instead of NRE on null StoreController.
            return;
        }
        Product product = StoreController.products.WithID(LIFETIME_ACCESS);
        if (product != null && product.hasReceipt)
        {
            _isLifetime = true;
            PlayerPrefs.SetInt(PREF_IS_LIFETIME, 1);
            PlayerPrefs.Save();
            SyncWithSceneContainer(true);
            if (OnSubscriptionChanged != null)
            {
                OnSubscriptionChanged(true);
            }
            UpdateAnalyticsSubscriptionTier();
            Debug.Log("[IAP] Lifetime access active.");
        }
    }

    // RVA 0x22C61C4
    private bool ValidateSubscription(Product product, out DateTime expireDate)
    {
        expireDate = DateTime.MinValue;
        if (product == null || !product.hasReceipt)
        {
            return false;
        }
        SubscriptionManager subscriptionManager = new SubscriptionManager(product, null);
        SubscriptionInfo info = subscriptionManager.getSubscriptionInfo();
        if (info == null)
        {
            return false;
        }
        expireDate = info.getExpireDate();
        if (info.isSubscribed() == Result.True)
        {
            return true;
        }
        return expireDate.AddDays(GRACE_PERIOD_DAYS) > DateTime.UtcNow;
    }

    // RVA 0x22C6948  (not called anywhere in this class)
    private bool CheckCachedExpireDate(string productID, out DateTime expireDate)
    {
        expireDate = DateTime.MinValue;
        if (PlayerPrefs.GetString(PREF_ACTIVE_SUBSCRIPTION, "") != productID)
        {
            return false;
        }
        string expireStr = PlayerPrefs.GetString(PREF_SUBSCRIPTION_EXPIRE_DATE, "");
        if (string.IsNullOrEmpty(expireStr))
        {
            return false;
        }
        if (DateTime.TryParse(expireStr, out expireDate) && expireDate.AddDays(GRACE_PERIOD_DAYS) > DateTime.UtcNow)
        {
            Debug.Log(string.Format("[IAP] Using cached subscription data, expires: {0}", expireDate));
            return true;
        }
        return false;
    }

    // RVA 0x22C5D04
    private void CheckCachedSubscriptionStatus()
    {
        int lifetimeFlag = PlayerPrefs.GetInt(PREF_IS_LIFETIME, 0);
        _isLifetime = lifetimeFlag == 1;
        if (lifetimeFlag == 1)
        {
            SetSubscriptionStatus(true, LIFETIME_ACCESS, DateTime.MaxValue);
            return;
        }
        string subscriptionID = PlayerPrefs.GetString(PREF_ACTIVE_SUBSCRIPTION, "");
        string expireStr = PlayerPrefs.GetString(PREF_SUBSCRIPTION_EXPIRE_DATE, "");
        bool isSubscribed = false;
        DateTime expireDate = DateTime.MinValue;
        if (!string.IsNullOrEmpty(subscriptionID) && !string.IsNullOrEmpty(expireStr) && DateTime.TryParse(expireStr, out expireDate))
        {
            isSubscribed = expireDate.AddDays(GRACE_PERIOD_DAYS) > DateTime.UtcNow;
            Debug.Log(string.Format("[IAP] Using cached status: {0}, expires: {1}", isSubscribed ? "active" : "expired", expireDate));
            if (!isSubscribed)
            {
                subscriptionID = "";
            }
        }
        else
        {
            isSubscribed = false;
            subscriptionID = "";
            expireDate = DateTime.MinValue;
        }
        SetSubscriptionStatus(isSubscribed, subscriptionID, expireDate);
    }

    // RVA 0x22C63F8
    private void SetSubscriptionStatus(bool isSubscribed, string subscriptionID, DateTime expireDate)
    {
        _isSubscribed = isSubscribed;
        _expireDate = expireDate;
        PlayerPrefs.SetInt(PREF_IS_SUBSCRIBED, isSubscribed ? 1 : 0);
        PlayerPrefs.SetString(PREF_ACTIVE_SUBSCRIPTION, subscriptionID);
        PlayerPrefs.SetString(PREF_SUBSCRIPTION_EXPIRE_DATE, expireDate.ToString("O"));
        PlayerPrefs.Save();
        SyncWithSceneContainer(isSubscribed);
        if (OnSubscriptionChanged != null)
        {
            OnSubscriptionChanged(isSubscribed);
        }
        UpdateAnalyticsSubscriptionTier();
        Debug.Log("[IAP] Subscription status updated: " + (isSubscribed ? "ACTIVE" : "INACTIVE") + " | "
            + string.Format("Product: {0} | Expires: {1}", subscriptionID, expireDate));
    }

    // RVA 0x22C67D0
    private void UpdateAnalyticsSubscriptionTier()
    {
        if (AnalyticsManager.Instance == null)
        {
            return;
        }
        string tier;
        if (_isLifetime)
        {
            tier = "lifetime";
        }
        else if (_isSubscribed)
        {
            tier = ProductIdToTier(PlayerPrefs.GetString(PREF_ACTIVE_SUBSCRIPTION, ""));
        }
        else
        {
            tier = "none";
        }
        // ? pseudo-C here reads AnalyticsManager.Instance._initialized (private) and calls GameAnalytics.SetCustomDimension01(tier)
        //   directly; that is the inlined body of the public AnalyticsManager.SetSubscriptionTier, used here so the file compiles.
        AnalyticsManager.Instance.SetSubscriptionTier(tier);
    }

    // RVA 0x22C6CA0
    private static int PeriodDays(string id)
    {
        if (id == SUBSCRIPTION_WEEKLY)
        {
            return 7;
        }
        if (id == SUBSCRIPTION_YEARLY)
        {
            return 365;
        }
        if (id == SUBSCRIPTION_YEARLY_DISCOUNT)
        {
            return 365;
        }
        return 30;
    }

    // RVA 0x22C6B1C
    private string ProductIdToTier(string id)
    {
        if (id == SUBSCRIPTION_WEEKLY)
        {
            return "weekly";
        }
        if (id == SUBSCRIPTION_MONTHLY)
        {
            return "monthly";
        }
        if (id == SUBSCRIPTION_YEARLY)
        {
            return "yearly";
        }
        if (id == SUBSCRIPTION_YEARLY_DISCOUNT)
        {
            return "yearly_promo";
        }
        if (id == LIFETIME_ACCESS)
        {
            return "lifetime";
        }
        return "none";
    }

    // RVA 0x22C664C
    private void SyncWithSceneContainer(bool isSubscribed)
    {
        if (scene_container.me != null)
        {
            scene_container.me.purchased = (isSubscribed ? 1 : 0);
            Debug.Log(string.Format("[IAP] Synced with scene_container: purchased = {0}", scene_container.me.purchased));
        }
        else
        {
            Debug.LogWarning("[IAP] scene_container.me is null, will sync later");
            StartCoroutine(SyncWithSceneContainerDelayed(isSubscribed));
        }
    }

    // RVA 0x22C6D5C (iterator body is <SyncWithSceneContainerDelayed>d__77.MoveNext, RVA 0x22C877C)
    private IEnumerator SyncWithSceneContainerDelayed(bool isSubscribed)
    {
        float timeout = 5f;
        while (scene_container.me == null && timeout > 0f)
        {
            yield return new WaitForSeconds(0.1f);
            timeout -= 0.1f;
        }
        if (scene_container.me != null)
        {
            scene_container.me.purchased = (isSubscribed ? 1 : 0);
            Debug.Log(string.Format("[IAP] Delayed sync with scene_container: purchased = {0}", scene_container.me.purchased));
        }
        else
        {
            Debug.LogError("[IAP] Failed to sync with scene_container - not found!");
        }
    }

    // RVA 0x22BEFA8
    public void BuySelectedSubscription()
    {
        BuySubscription(selectedSubscriptionID);
    }

    // RVA 0x22C6DE8
    public void BuySubscription(string subscriptionID)
    {
        if (!IsInitialized())
        {
            // REBUILD: Unity IAP is stubbed -> store never initializes; stay inert instead of NRE on null StoreController.
            return;
        }
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPaywallCtaTap(ProductIdToTier(subscriptionID));
        }
        if (!IsInitialized())
        {
            Debug.LogWarning("[IAP] Buy failed: not initialized.");
            return;
        }
        Product product = StoreController.products.WithID(subscriptionID);
        if (product == null || !product.availableToPurchase)
        {
            Debug.LogWarning("[IAP] Buy failed: product " + subscriptionID + " not found or not available.");
            return;
        }
        Debug.Log("[IAP] Initiating purchase: " + GetSubscriptionName(subscriptionID) + " (" + product.metadata.localizedPriceString + ")");
        if (OnPurchaseStarted != null)
        {
            OnPurchaseStarted();
        }
        _purchaseInFlight = subscriptionID;
        StoreController.InitiatePurchase(product);
    }

    // RVA 0x22C725C
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        if (Forward)
        {
            Instance.ProcessPurchase(args);
            return PurchaseProcessingResult.Complete;
        }
        string id = args.purchasedProduct.definition.id;
        Debug.Log("[IAP] ProcessPurchase: " + id);
        if (AnalyticsManager.Instance != null)
        {
            ProductMetadata metadata = args.purchasedProduct.metadata;
            int amountCents = (int)(metadata.localizedPrice * 100m); // ? decompiler reg-reuse; LogPurchase takes cents, so price * 100
            AnalyticsManager.Instance.LogPurchase(id, metadata.isoCurrencyCode, amountCents);
        }
        if (id == SUBSCRIPTION_WEEKLY || id == SUBSCRIPTION_MONTHLY || id == SUBSCRIPTION_YEARLY || id == SUBSCRIPTION_YEARLY_DISCOUNT)
        {
            ValidateAndSyncSubscription();
            if (!_isSubscribed && (_appReceiptMissing || _receiptUnreadable) && id == _purchaseInFlight)
            {
                Debug.Log("[IAP] Receipt unavailable, trusting the confirmed purchase of " + GetSubscriptionName(id));
                DateTime expireDate = DateTime.UtcNow.AddDays(PeriodDays(id));
                SetSubscriptionStatus(true, id, expireDate);
            }
            if (id == _purchaseInFlight)
            {
                _purchaseInFlight = null;
            }
            if (id == SUBSCRIPTION_YEARLY_DISCOUNT && DiscountOfferManager.Instance != null)
            {
                DiscountOfferManager.Instance.OnDiscountSubscriptionPurchased();
            }
            Debug.Log("[IAP] Subscription purchase processed: " + GetSubscriptionName(id));
        }
        else if (id == LIFETIME_ACCESS)
        {
            _isLifetime = true;
            PlayerPrefs.SetInt(PREF_IS_LIFETIME, 1);
            PlayerPrefs.Save();
            SyncWithSceneContainer(true);
            if (OnSubscriptionChanged != null)
            {
                OnSubscriptionChanged(true);
            }
            UpdateAnalyticsSubscriptionTier();
            Debug.Log("[IAP] Lifetime access purchased.");
        }
        else
        {
            Debug.LogWarning("[IAP] Unhandled product: " + id);
        }
        return PurchaseProcessingResult.Complete;
    }

    // RVA 0x22C789C
    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        if (Forward)
        {
            Instance.OnPurchaseFailed(product, failureReason);
            return;
        }
        string id = product.definition.id;
        Debug.LogWarning(string.Format("[IAP] Purchase failed: {0} | {1}", id, failureReason));
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.LogPurchaseFailed(failureReason.ToString());
        }
        if (product.definition.id == _purchaseInFlight)
        {
            _purchaseInFlight = null;
        }
        if (OnPurchaseFailedEvent != null)
        {
            OnPurchaseFailedEvent(failureReason.ToString());
        }
        if (failureReason == PurchaseFailureReason.UserCancelled)
        {
            Debug.Log("[IAP] User cancelled purchase.");
        }
    }

    // RVA 0x22C7B24 (restore callback is lambda <RestorePurchases>b__82_0, RVA 0x22C8624)
    public void RestorePurchases()
    {
        if (!IsInitialized())
        {
            Debug.LogWarning("[IAP] Restore failed: not initialized.");
            if (OnRestoreCompleted != null)
            {
                OnRestoreCompleted(false);
            }
            return;
        }
        if (OnPurchaseStarted != null)
        {
            OnPurchaseStarted();
        }
        if (Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.OSXPlayer)
        {
            Debug.Log("[IAP] RestorePurchases called on non-iOS platform. Checking receipts...");
            ValidateAndSyncSubscription();
            CheckLifetimeAccess();
            if (OnPurchaseFailedEvent != null)
            {
                OnPurchaseFailedEvent("");
            }
            if (OnRestoreCompleted != null)
            {
                OnRestoreCompleted(true);
            }
            return;
        }
        Debug.Log("[IAP] Restoring purchases...");
        IAppleExtensions apple = StoreExtensionProvider.GetExtension<IAppleExtensions>();
        apple.RestoreTransactions(delegate(bool result)
        {
            Debug.Log("[IAP] Restore transactions result: " + true); // ? pseudo-C logs a literal true, not 'result' (likely an original bug)
            if (OnPurchaseFailedEvent != null)
            {
                OnPurchaseFailedEvent("");
            }
            if (result)
            {
                ValidateAndSyncSubscription();
                CheckLifetimeAccess();
            }
            else
            {
                Debug.LogWarning("[IAP] Restore failed or no purchases to restore");
            }
            if (OnRestoreCompleted != null)
            {
                OnRestoreCompleted(result);
            }
        });
    }

    // RVA 0x22C10E0
    public bool IsSubscribed()
    {
        if (_isLifetime)
        {
            return true;
        }
        return _isSubscribed;
    }

    // RVA 0x22C1E48
    public bool IsStoreReady()
    {
        return StoreController != null && StoreExtensionProvider != null;
    }

    // RVA 0x22C7E70
    public bool IsLifetimeOwned()
    {
        return _isLifetime;
    }

    // RVA 0x22C7E78
    public void BuyLifetimeAccess()
    {
        BuySubscription(LIFETIME_ACCESS);
    }

    // RVA 0x22C7EC0
    public string GetLifetimePrice()
    {
        return GetSubscriptionPrice(LIFETIME_ACCESS);
    }

    // RVA 0x22C8038
    public DateTime GetExpireDate()
    {
        return _expireDate;
    }

    // RVA 0x22C8040
    public string GetActiveSubscriptionID()
    {
        return PlayerPrefs.GetString(PREF_ACTIVE_SUBSCRIPTION, "");
    }

    // RVA 0x22C7F00
    public string GetSubscriptionPrice(string subscriptionID)
    {
        if (!IsInitialized())
        {
            return "...";
        }
        Product product = StoreController.products.WithID(subscriptionID);
        if (product == null || !product.availableToPurchase)
        {
            return "N/A";
        }
        return product.metadata.localizedPriceString;
    }

    // RVA 0x22C809C
    public string GetWeeklyPrice()
    {
        return GetSubscriptionPrice(SUBSCRIPTION_WEEKLY);
    }

    // RVA 0x22C80DC
    public string GetMonthlyPrice()
    {
        return GetSubscriptionPrice(SUBSCRIPTION_MONTHLY);
    }

    // RVA 0x22C811C
    public string GetYearlyPrice()
    {
        return GetSubscriptionPrice(SUBSCRIPTION_YEARLY);
    }

    // RVA 0x22C815C
    public void RefreshSubscriptionStatus()
    {
        if (IsInitialized())
        {
            ValidateAndSyncSubscription();
        }
        else
        {
            CheckCachedSubscriptionStatus();
        }
    }

    // RVA 0x22BF74C
    public void BuyDiscountYearlySubscription()
    {
        BuySubscription(SUBSCRIPTION_YEARLY_DISCOUNT);
    }

    // RVA 0x22BFB54
    public string GetDiscountYearlyPrice()
    {
        return GetSubscriptionPrice(SUBSCRIPTION_YEARLY_DISCOUNT);
    }

    // RVA 0x22C0088
    public string GetDiscountYearlyMonthlyPrice()
    {
        if (!IsInitialized())
        {
            return "...";
        }
        Product product = StoreController.products.WithID(SUBSCRIPTION_YEARLY_DISCOUNT); // ? heavy decompiler type-confusion on the Product here
        if (product == null || !product.availableToPurchase)
        {
            return "N/A";
        }
        ProductMetadata metadata = product.metadata;
        return FormatMonthlyFromYearly(metadata.localizedPrice, metadata.localizedPriceString);
    }

    // RVA 0x22C8184
    private string FormatMonthlyFromYearly(decimal yearly, string yearlyString)
    {
        // ? decimal arithmetic is mangled by decompiler register reuse; reading: monthly = yearly/12, rounded up to 1 decimal place
        decimal monthly = Math.Ceiling(yearly / 12m * 10m) / 10m;
        string numeric = monthly.ToString("0.00", CultureInfo.InvariantCulture);
        string symbol = Regex.Replace((yearlyString != null) ? yearlyString : "", "[0-9.,\\s ]", ""); // ? currency symbol = the non-numeric remainder
        symbol = symbol.Trim();
        if (!string.IsNullOrEmpty(symbol))
        {
            if (yearlyString.TrimEnd().EndsWith(symbol))
            {
                numeric += symbol;
            }
            else
            {
                numeric = symbol + numeric;
            }
        }
        return numeric;
    }
}
