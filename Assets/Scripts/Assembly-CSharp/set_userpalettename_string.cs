// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/set_userpalettename_string.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections;
using TMPro;
using UnityEngine;

public class set_userpalettename_string : MonoBehaviour
{
    // RVA 0x2333EEC
    private void Start()
    {
    }

    // RVA 0x2333EF0
    private void Update()
    {
    }

    // RVA 0x2333EF4
    private void OnEnable()
    {
        StartCoroutine(FocusNextFrame());
    }

    // RVA 0x2333F14 (iterator body is <FocusNextFrame>d__3.MoveNext, RVA 0x2334050)
    private IEnumerator FocusNextFrame()
    {
        yield return null;
        TMP_InputField inputField = GetComponent<TMP_InputField>();
        if (inputField != null && inputField.isActiveAndEnabled)
        {
            inputField.Select();
            inputField.ActivateInputField();
        }
    }

    // RVA 0x2333FA8
    public void set_actual_string()
    {
        TMP_InputField inputField = GetComponent<TMP_InputField>();
        string text = inputField.text;
        if (!string.IsNullOrWhiteSpace(text))
        {
            palette_library_user_ui.me.set_active_palette_name_tmp(text);
        }
    }

    // RVA 0x2334044
    public set_userpalettename_string()
    {
    }
}
