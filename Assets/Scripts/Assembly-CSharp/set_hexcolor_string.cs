// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/set_hexcolor_string.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using TMPro;
using UnityEngine;

public class set_hexcolor_string : MonoBehaviour
{
    // RVA 0x2333E48
    private void Start()
    {
    }

    // RVA 0x2333E4C
    private void Update()
    {
    }

    // RVA 0x2333E50
    public void set_actual_string()
    {
        TMP_InputField inputField = GetComponent<TMP_InputField>();
        cam3dmanager me = cam3dmanager.me;
        me.set_textualHexColor(inputField.text);
    }

    // RVA 0x2333EE4
    public set_hexcolor_string()
    {
    }
}
