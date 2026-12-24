// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/LoadingSceneManager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingSceneManager : MonoBehaviour
{
    private class LaunchSpinnerOff : MonoBehaviour
    {
        public string mainScene;

        private int framesInMain;

        // RVA 0x22C9034
        private void Update()
        {
            int f = framesInMain;
            if (f < 0)
            {
                if (SceneManager.GetActiveScene().name != mainScene)
                {
                    return;
                }
                f = framesInMain;
            }
            framesInMain = f + 1;
            if (f + 1 > 1)
            {
                Object.Destroy(gameObject);
            }
        }

        // RVA 0x22C9110
        public LaunchSpinnerOff()
        {
            framesInMain = -1;
        }
    }

    public string mainSceneName = "SampleScene";

    public RectTransform spinnerIcon;

    public float spinnerSpeed = 360f;

    public TMP_Text appTitleText;

    public float titleFadeInDuration = 1f;

    public float titleFadeInDelay = 0.3f;

    public Image fadeOverlay;

    public float minimumDisplayTime = 2f;

    private AsyncOperation _loadOperation;

    private bool _sceneReady;

    private float _startTime;

    // Field initializers above are the .ctor stores (RVA 0x22C8FC0).

    // RVA 0x22C89EC
    private void Start()
    {
        _startTime = Time.time;
        if (fadeOverlay != null)
        {
            Color c = fadeOverlay.color;
            // ? the decompiler dropped the Color passed to set_color (s0-s3 lost); the overlay colour was mutated before this assignment
            fadeOverlay.color = c;
        }
        if (appTitleText != null)
        {
            Color c = appTitleText.color;
            // ? same Color loss; title colour (likely alpha 0 before FadeInTitle) was mutated here
            appTitleText.color = c;
        }
        StartCoroutine(LoadMainSceneAsync());
        StartCoroutine(FadeInTitle());
        StartCoroutine(HideLaunchCover());
        // ? the metadata-init block also references new GameObject("launch spinner off") + AddComponent<LaunchSpinnerOff>(),
        //   which the decompiler did not render in this body; LaunchSpinnerOff destroys the loading object once the main scene is active.
    }

    // RVA 0x22C8C90
    private static void PlumeHideLaunchCover()
    {
        // empty in this build (native launch-cover hook; no-op here)
    }

    // RVA 0x22C8C88
    private static bool PlumeShowLaunchSpinner()
    {
        return false;
    }

    // RVA 0x22C8C94
    private static void PlumeHideLaunchSpinner()
    {
        // empty in this build (native launch-spinner hook; no-op here)
    }

    // RVA 0x22C8C30 (iterator body is <HideLaunchCover>d__15.MoveNext, RVA 0x22C934C)
    private IEnumerator HideLaunchCover()
    {
        yield return null;
        yield return null;
    }

    // RVA 0x22C8CC0
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // RVA 0x22C8D64
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // RVA 0x22C8E08
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainSceneName)
        {
            AudioSessionBridge.ConfigurePlaybackCategory();
            Debug.Log("[LoadingSceneManager] Audio session reconfigured after loading " + scene.name);
        }
    }

    // RVA 0x22C8EC4
    private void Update()
    {
        if (spinnerIcon != null)
        {
            spinnerIcon.Rotate(0f, 0f, -(spinnerSpeed * Time.unscaledDeltaTime));
        }
    }

    // RVA 0x22C8B58 (iterator body is <LoadMainSceneAsync>d__21.MoveNext, RVA 0x22C9400)
    private IEnumerator LoadMainSceneAsync()
    {
        _loadOperation = SceneManager.LoadSceneAsync(mainSceneName);
        _loadOperation.allowSceneActivation = false;
        while (_loadOperation.progress < 0.9f)
        {
            yield return null;
        }
        _sceneReady = true;
        float elapsed = Time.time - _startTime;
        if (elapsed < minimumDisplayTime)
        {
            yield return new WaitForSeconds(minimumDisplayTime - elapsed);
        }
        _loadOperation.allowSceneActivation = true;
    }

    // RVA 0x22C8BC4 (iterator body is <FadeInTitle>d__22.MoveNext, RVA 0x22C9124)
    private IEnumerator FadeInTitle()
    {
        if (appTitleText == null)
        {
            yield break;
        }
        yield return new WaitForSeconds(titleFadeInDelay);
        float timer = 0f;
        Color color = appTitleText.color;
        while (timer < titleFadeInDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Clamp01(timer / titleFadeInDuration);
            appTitleText.color = color;
            yield return null;
        }
        color.a = 1f;
        appTitleText.color = color;
    }
}
