// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/palette_toggle_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class palette_toggle_i2 : MonoBehaviour
{
    public GameObject library;

    public Button libraryClose;

    public GameObject libraryUser;

    public Button libraryUserClose;

    // RVA 0x23100E8
    private void Awake()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            for (int j = 0; j < button.onClick.GetPersistentEventCount(); j++)
            {
                button.onClick.SetPersistentListenerState(j, UnityEventCallState.Off);
            }
            button.onClick.AddListener(Toggle);
        }
    }

    // RVA 0x2310234
    public void Toggle()
    {
        Button closeButton;
        if (libraryUser != null && libraryUser.activeSelf)
        {
            closeButton = libraryUserClose;
        }
        else if (!library.activeSelf)
        {
            library.SetActive(true);
            return;
        }
        else
        {
            closeButton = libraryClose;
        }
        closeButton.onClick.Invoke();
    }
}
