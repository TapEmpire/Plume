// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/resentcolors_setter.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;
using UnityFigmaBridge.Runtime.UI;

public class resentcolors_setter : MonoBehaviour
{
    // RVA 0x232FE4C
    private void Start()
    {
    }

    // RVA 0x232FE50
    public void updatemycolors()
    {
        Button[] buttons = gameObject.GetComponentsInChildren<Button>();
        for (int i = 0; i < buttons.Length; i++)
        {
            int colorIndex = buttons.Length - 1 - i;
            if (colorIndex < scene_container.me.resentcolors.Length)
            {
                if (buttons[i].GetComponent<FigmaImage>() != null)
                {
                    buttons[i].GetComponent<FigmaImage>().FillColor = scene_container.me.resentcolors[colorIndex];
                }
                else
                {
                    buttons[i].GetComponent<Image>().color = scene_container.me.resentcolors[colorIndex];
                }
            }
        }
    }

    // RVA 0x2330074
    private void OnEnable()
    {
        Debug.Log("updatemycolors");
        updatemycolors();
    }

    // RVA 0x23300E8
    private void Update()
    {
    }

    // RVA 0x23300EC
    public resentcolors_setter()
    {
    }
}
