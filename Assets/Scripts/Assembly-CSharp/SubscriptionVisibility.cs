// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/SubscriptionVisibility.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class SubscriptionVisibility : MonoBehaviour
{
    public enum VisibilityMode
    {
        NotSubscribed = 0,
        Subscribed = 1
    }

    public VisibilityMode showWhen;

    public GameObject[] additionalObjects;

    private int lastPurchasedState = -1;

    // RVA 0x22D6BF4
    private void Start()
    {
        IAPManager instance = IAPManager.Instance;
        if (instance != null)
        {
            instance.OnSubscriptionChanged += OnSubscriptionChanged;
        }
        UpdateVisibility();
    }

    // RVA 0x22D6E7C
    private void OnDestroy()
    {
        IAPManager instance = IAPManager.Instance;
        if (instance != null)
        {
            instance.OnSubscriptionChanged -= OnSubscriptionChanged;
        }
    }

    // RVA 0x22D6FB8
    private void Update()
    {
        if (scene_container.me != null && scene_container.me.purchased != lastPurchasedState)
        {
            UpdateVisibility();
        }
    }

    // RVA 0x22D707C
    private void OnSubscriptionChanged(bool isSubscribed)
    {
        if (scene_container.me == null)
        {
            return;
        }
        int purchased = scene_container.me.purchased;
        lastPurchasedState = purchased;
        bool visible = (purchased > 0) != (showWhen == VisibilityMode.NotSubscribed);
        gameObject.SetActive(visible);
        if (additionalObjects == null)
        {
            return;
        }
        foreach (GameObject go in additionalObjects)
        {
            if (go != null)
            {
                go.SetActive(visible);
            }
        }
    }

    // RVA 0x22D6D24
    private void UpdateVisibility()
    {
        if (scene_container.me == null)
        {
            return;
        }
        int purchased = scene_container.me.purchased;
        lastPurchasedState = purchased;
        bool visible = (purchased > 0) != (showWhen == VisibilityMode.NotSubscribed);
        gameObject.SetActive(visible);
        if (additionalObjects == null)
        {
            return;
        }
        foreach (GameObject go in additionalObjects)
        {
            if (go != null)
            {
                go.SetActive(visible);
            }
        }
    }

    // RVA 0x22D7080
    public void Refresh()
    {
        lastPurchasedState = -1;
        UpdateVisibility();
    }

    // RVA 0x22D708C
    public SubscriptionVisibility()
    {
    }
}
