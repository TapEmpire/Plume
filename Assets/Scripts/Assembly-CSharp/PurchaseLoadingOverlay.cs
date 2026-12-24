// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/PurchaseLoadingOverlay.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class PurchaseLoadingOverlay : MonoBehaviour
{
    public RectTransform spinnerIcon;

    public TMP_Text statusText;

    public float rotationSpeed = 360f;

    public string purchasingText = "Processing...";

    public float maxDisplayTime = 30f;

    private float _showTime;

    private bool _isShowing;

    // RVA get 0x22D2C94 / set 0x22D2CDC
    public static PurchaseLoadingOverlay Instance { get; private set; }

    // RVA 0x22D2D34
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Object.Destroy(gameObject);
            return;
        }
        gameObject.SetActive(false);
    }

    // RVA 0x22D2EB8
    private void Update()
    {
        if (!_isShowing)
        {
            return;
        }
        if (spinnerIcon != null)
        {
            spinnerIcon.Rotate(0f, 0f, -(rotationSpeed * Time.unscaledDeltaTime));
        }
        if (maxDisplayTime < Time.unscaledTime - _showTime)
        {
            Debug.LogWarning("[LoadingOverlay] Timeout reached, hiding overlay");
            Hide();
        }
    }

    // RVA 0x22BE9E0
    public void Show([Optional] string customText)
    {
        if (statusText != null)
        {
            if (customText == null)
            {
                customText = purchasingText;
            }
            statusText.text = Loc.L(customText);
        }
        _showTime = Time.unscaledTime;
        _isShowing = true;
        gameObject.SetActive(true);
        Debug.Log("[LoadingOverlay] Shown");
    }

    // RVA 0x22BE840
    public void Hide()
    {
        _isShowing = false;
        gameObject.SetActive(false);
        Debug.Log("[LoadingOverlay] Hidden");
    }

    // RVA 0x22D2FD0
    public bool IsShowing()
    {
        return _isShowing;
    }
}
