// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/TutorialManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    public GameObject[] panels;

    public GameObject howToPlayScreen;

    public Button helpButton;

    private int currentStep;

    private const string KEY_COMPLETED = "tutorial_completed";

    private const string KEY_DISMISS_COUNT = "tutorial_dismiss_count";

    private const int MAX_DISMISSES = 2;

    // RVA 0x22D7EAC
    public bool IsAnyPanelVisible()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null && panel.activeSelf)
            {
                return true;
            }
        }
        return false;
    }

    // RVA 0x22D7F90
    private void Awake()
    {
        Instance = this;
        if (helpButton != null)
        {
            helpButton.onClick.AddListener(StartTutorialFromButton);
        }
        HideAll();
        gameObject.SetActive(false);
    }

    // RVA 0x22D8188
    public void TryShowOnOpen()
    {
        if (PlayerPrefs.GetInt(KEY_COMPLETED, 0) != 1 && PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0) < MAX_DISMISSES)
        {
            if (howToPlayScreen != null)
            {
                howToPlayScreen.SetActive(true);
            }
        }
    }

    // RVA 0x22D8268
    public void StartTutorialFromButton()
    {
        currentStep = 0;
        gameObject.SetActive(true);
        ShowStep(currentStep);
    }

    // RVA 0x22D826C
    private void StartTutorial()
    {
        currentStep = 0;
        gameObject.SetActive(true);
        ShowStep(currentStep);
    }

    // RVA 0x22D8300
    public void NextStep()
    {
        currentStep++;
        if (currentStep < panels.Length)
        {
            ShowStep(currentStep);
        }
        else
        {
            CompleteTutorial();
        }
    }

    // RVA 0x22D7E54
    public void MarkCompleted()
    {
        PlayerPrefs.SetInt(KEY_COMPLETED, 1);
        PlayerPrefs.Save();
    }

    // RVA 0x22D8330
    public void CompleteTutorial()
    {
        MarkCompleted();
        HideAll();
        if (howToPlayScreen != null)
        {
            howToPlayScreen.SetActive(false);
        }
        gameObject.SetActive(false);
    }

    // RVA 0x22D83D4
    public void CloseTutorial()
    {
        int count = PlayerPrefs.GetInt(KEY_DISMISS_COUNT, 0);
        PlayerPrefs.SetInt(KEY_DISMISS_COUNT, count + 1);
        PlayerPrefs.Save();
        HideAll();
        if (howToPlayScreen != null)
        {
            howToPlayScreen.SetActive(false);
        }
        gameObject.SetActive(false);
    }

    // RVA 0x22D82A4
    private void ShowStep(int index)
    {
        HideAll();
        if (index < 0)
        {
            return;
        }
        if (index >= panels.Length)
        {
            return;
        }
        panels[index].SetActive(true);
    }

    // RVA 0x22D80B8
    private void HideAll()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }

    // RVA 0x22D84BC
    public TutorialManager()
    {
    }
}
