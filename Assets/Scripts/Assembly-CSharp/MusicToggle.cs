// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/MusicToggle.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class MusicToggle : MonoBehaviour
{
    private AudioSource audioSource;

    private AudioClip[] musicTracks;

    private int currentTrackIndex = -1;

    private bool isPaused;

    private Coroutine fadeCoroutine;

    private Coroutine waitCoroutine;

    [SerializeField]
    private Button musicButton;

    [SerializeField]
    private Sprite musicOnSprite;

    [SerializeField]
    private Sprite musicOffSprite;

    [SerializeField]
    private float fadeDuration = 1f;

    private bool isFading;

    // RVA 0x22D0DFC
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        musicTracks = Resources.LoadAll<AudioClip>("Music");
        if (musicTracks.Length == 0)
        {
            Debug.LogWarning("No music tracks found in Resources/Music/");
        }
        UpdateButtonSprite(false);
        StartCoroutine(ConfigureAudioSessionDelayed());
    }

    // RVA 0x22D10B8 (iterator body is <ConfigureAudioSessionDelayed>d__12.MoveNext, RVA 0x22D1758)
    private IEnumerator ConfigureAudioSessionDelayed()
    {
        yield return new WaitForSeconds(0.5f);
        AudioSessionBridge.ConfigurePlaybackCategory();
        Debug.Log("[MusicToggle] Audio session configured (delayed)");
    }

    // RVA 0x22D1138
    public void PauseOrResumeMusic()
    {
        if (isFading)
        {
            return;
        }
        if (musicTracks.Length == 0)
        {
            return;
        }
        IEnumerator fade;
        if (audioSource.isPlaying)
        {
            StopWaitCoroutine();
            UpdateButtonSprite(false);
            fade = FadeOutAndPause();
        }
        else
        {
            if (!isPaused)
            {
                UpdateButtonSprite(true);
                PlayRandomTrack();
                return;
            }
            UpdateButtonSprite(true);
            fade = FadeInAndResume();
        }
        StartFade(fade);
    }

    // RVA 0x22D1508
    public void StopMusic()
    {
        if (audioSource.clip != null && !isFading)
        {
            StopWaitCoroutine();
            StartFade(FadeOutAndStop());
        }
    }

    // RVA 0x22D13CC
    private void PlayRandomTrack()
    {
        if (musicTracks.Length == 0)
        {
            return;
        }
        StopWaitCoroutine();
        AudioSessionBridge.ConfigurePlaybackCategory();
        currentTrackIndex = Random.Range(0, musicTracks.Length);
        audioSource.clip = musicTracks[currentTrackIndex];
        audioSource.volume = 1f;
        audioSource.Play();
        isPaused = false;
        UpdateButtonSprite(true);
        if (audioSource != null && audioSource.clip != null)
        {
            waitCoroutine = StartCoroutine(WaitAndPlayNext(audioSource.clip.length));
        }
    }

    // RVA 0x22D130C
    private void StartFade(IEnumerator fade)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(fade);
    }

    // RVA 0x22D125C
    private void StopWaitCoroutine()
    {
        if (waitCoroutine != null)
        {
            StopCoroutine(waitCoroutine);
            waitCoroutine = null;
        }
    }

    // RVA 0x22D12A0 (iterator body is <FadeOutAndPause>d__18.MoveNext, RVA 0x22D1AA4)
    private IEnumerator FadeOutAndPause()
    {
        isFading = true;
        float startVolume = audioSource.volume;
        float t = 0f;
        while (t < fadeDuration)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
            t += Time.deltaTime;
        }
        audioSource.volume = 0f;
        audioSource.Pause();
        audioSource.volume = startVolume;
        isFading = false;
        isPaused = true;
        fadeCoroutine = null;
        UpdateButtonSprite(false);
    }

    // RVA 0x22D1360 (iterator body is <FadeInAndResume>d__19.MoveNext, RVA 0x22D1888)
    private IEnumerator FadeInAndResume()
    {
        isFading = true;
        AudioSessionBridge.ConfigurePlaybackCategory();
        audioSource.volume = 0f;
        audioSource.UnPause();
        float t = 0f;
        while (t < fadeDuration)
        {
            audioSource.volume = Mathf.Clamp01(t / fadeDuration);
            yield return null;
            t += Time.deltaTime;
        }
        audioSource.volume = 1f;
        isPaused = false;
        isFading = false;
        fadeCoroutine = null;
        UpdateButtonSprite(true);
        if (audioSource != null && audioSource.clip != null)
        {
            waitCoroutine = StartCoroutine(WaitAndPlayNext(audioSource.clip.length - audioSource.time));
        }
    }

    // RVA 0x22D15B4 (iterator body is <FadeOutAndStop>d__20.MoveNext, RVA 0x22D1C84)
    private IEnumerator FadeOutAndStop()
    {
        isFading = true;
        float startVolume = audioSource.volume;
        float t = 0f;
        while (t < fadeDuration)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
            t += Time.deltaTime;
        }
        audioSource.volume = 0f;
        audioSource.Stop();
        audioSource.clip = null;
        audioSource.volume = startVolume;
        isPaused = false;
        isFading = false;
        fadeCoroutine = null;
        UpdateButtonSprite(false);
    }

    // RVA 0x22D1620 (iterator body is <WaitAndPlayNext>d__21.MoveNext, RVA 0x22D1E74)
    private IEnumerator WaitAndPlayNext(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (!isPaused && !isFading)
        {
            if (!audioSource.isPlaying)
            {
                PlayRandomTrack();
            }
        }
        waitCoroutine = null;
    }

    // RVA 0x22D0F50
    private void UpdateButtonSprite([Optional] bool? isPlayingNow)
    {
        if (musicButton == null)
        {
            return;
        }
        if (musicButton.image == null)
        {
            return;
        }
        bool playing;
        if (!isPlayingNow.HasValue)
        {
            playing = audioSource != null && audioSource.isPlaying && !isPaused;
        }
        else
        {
            playing = isPlayingNow.Value;
        }
        musicButton.image.sprite = playing ? musicOnSprite : musicOffSprite;
    }
}
