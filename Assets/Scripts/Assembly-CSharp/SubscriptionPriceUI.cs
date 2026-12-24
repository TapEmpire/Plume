// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/SubscriptionPriceUI.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections;
using TMPro;
using UnityEngine;

public class SubscriptionPriceUI : MonoBehaviour
{
    public TMP_Text weeklyPriceText;

    public TMP_Text monthlyPriceText;

    public TMP_Text yearlyPriceText;

    public TMP_Text lifetimePriceText;

    public string loadingText = "...";

    // RVA 0x22D6554
    private void OnEnable()
    {
        StartCoroutine(UpdatePricesWhenReady());
    }

    // RVA 0x22D6574 (iterator body is <UpdatePricesWhenReady>d__6.MoveNext, RVA 0x22D6A88)
    private IEnumerator UpdatePricesWhenReady()
    {
        SetAllPrices(loadingText);
        float timeout = 10f;
        while (IAPManager.StoreController == null && timeout > 0f)
        {
            yield return new WaitForSeconds(0.3f);
            timeout -= 0.3f;
        }
        UpdatePrices();
    }

    // RVA 0x22D6608
    private void UpdatePrices()
    {
        if (IAPManager.Instance == null)
        {
            SetAllPrices(loadingText);
            return;
        }
        if (weeklyPriceText != null)
        {
            weeklyPriceText.text = IAPManager.Instance.GetWeeklyPrice();
        }
        if (monthlyPriceText != null)
        {
            monthlyPriceText.text = IAPManager.Instance.GetMonthlyPrice();
        }
        if (yearlyPriceText != null)
        {
            yearlyPriceText.text = IAPManager.Instance.GetYearlyPrice();
        }
        if (lifetimePriceText != null)
        {
            lifetimePriceText.text = IAPManager.Instance.GetLifetimePrice();
        }
    }

    // RVA 0x22D68C0
    private void SetAllPrices(string text)
    {
        if (weeklyPriceText != null)
        {
            weeklyPriceText.text = text;
        }
        if (monthlyPriceText != null)
        {
            monthlyPriceText.text = text;
        }
        if (yearlyPriceText != null)
        {
            yearlyPriceText.text = text;
        }
        if (lifetimePriceText != null)
        {
            lifetimePriceText.text = text;
        }
    }
}
