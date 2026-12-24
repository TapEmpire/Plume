// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/ColorHintPanel.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public class ColorHintPanel : MonoBehaviour
{
    public static ColorHintPanel Instance;

    [SerializeField]
    private int maxShowsPerSession;

    private int shows;

    private float hideTime;

    private bool learned;

    // RVA 0x22C0B9C
    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    // RVA 0x22C0C14
    public void Show(float displayTime)
    {
        if (learned)
        {
            return;
        }
        if (!gameObject.activeSelf)
        {
            if (maxShowsPerSession <= shows)
            {
                return;
            }
            shows++;
        }
        hideTime = Time.time + displayTime;
        gameObject.SetActive(true);
    }

    // RVA 0x22C0C9C
    public void MarkLearned()
    {
        learned = true;
        Hide();
    }

    // RVA 0x22C0CA8
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // RVA 0x22C0CCC
    private void Update()
    {
        if (Time.time < hideTime)
        {
            return;
        }
        gameObject.SetActive(false);
    }

    // RVA 0x22C0D14
    public ColorHintPanel()
    {
        maxShowsPerSession = 3;
    }
}
