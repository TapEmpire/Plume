// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/star_controller.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;

public class star_controller : MonoBehaviour
{
    public Sprite starEnable;

    public Sprite starDisable;

    public int starlevel;

    public star_controller[] controlled_stars;

    // RVA 0x2336268
    public void setstarlevel()
    {
        for (int i = 0; i < controlled_stars.Length; i++)
        {
            star_controller star = controlled_stars[i];
            Image image = star.GetComponent<Image>();
            if (starlevel < star.starlevel)
            {
                image.sprite = starDisable;
            }
            else
            {
                image.sprite = starEnable;
                cam3dmanager.me.tween_bouncescale_active(controlled_stars[i].gameObject, 1.5f, (float)i * 0.02f, 0.1f);
            }
        }
        if (ModelRatingManager.Instance != null)
        {
            ModelRatingManager.Instance.SetPendingRating(starlevel);
        }
    }

    // RVA 0x2336494
    public void ApplyRatingVisual(int rating)
    {
        for (int i = 0; i < controlled_stars.Length; i++)
        {
            star_controller star = controlled_stars[i];
            Image image = star.GetComponent<Image>();
            Sprite sprite = starDisable;
            if (rating > 0 && star.starlevel <= rating)
            {
                sprite = starEnable;
            }
            image.sprite = sprite;
        }
    }

    // RVA 0x2336568
    public void LoadAndDisplaySavedRating()
    {
        if (ModelRatingManager.Instance == null)
        {
            return;
        }
        ModelRatingManager.Instance.OnRatingScreenOpened();
        string modelName = ModelRatingManager.Instance.GetCurrentModelName();
        int rating = ModelRatingManager.Instance.GetSavedRating(modelName);
        ApplyRatingVisual(rating);
    }

    // RVA 0x23366C8
    private void Start()
    {
        ApplyRatingVisual(0);
    }

    // RVA 0x23366D0
    public star_controller()
    {
    }
}
