// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/HowToPlayVideoPanel.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class HowToPlayVideoPanel : MonoBehaviour
{
    public string[] videoFileNames;

    public RawImage targetImage;

    public RenderTexture renderTexture;

    private VideoPlayer _player;

    private int _currentIndex;

    private bool _isReady;

    // RVA 0x22C3728
    private void Awake()
    {
        _player = GetComponent<VideoPlayer>();
        _player.source = VideoSource.Url;
        _player.renderMode = VideoRenderMode.RenderTexture;
        _player.targetTexture = renderTexture;
        _player.isLooping = false;
        _player.audioOutputMode = VideoAudioOutputMode.None;
        _player.playOnAwake = false;
        _player.skipOnDrop = true;
        if (targetImage != null)
        {
            targetImage.texture = renderTexture;
        }
    }

    // RVA 0x22C3870
    private void OnEnable()
    {
        _currentIndex = 0;
        _isReady = false;
        _player.loopPointReached += OnClipFinished;
        StartClip(_currentIndex);
    }

    // RVA 0x22C3C74
    private void OnDisable()
    {
        _player.loopPointReached -= OnClipFinished;
        _player.prepareCompleted -= OnPrepared;
        _player.Stop();
        _isReady = false;
    }

    // RVA 0x22C3914
    private void StartClip(int index)
    {
        if (videoFileNames == null || videoFileNames.Length == 0)
        {
            Debug.LogWarning("[HowToPlayVideoPanel] No video files assigned on " + base.gameObject.name);
            return;
        }
        _isReady = false;
        _player.prepareCompleted -= OnPrepared;
        _player.Stop();
        _player.url = BuildUrl(videoFileNames[index]);
        Debug.Log("[HowToPlayVideoPanel] Clip " + (index + 1) + "/" + videoFileNames.Length + ": " + _player.url);
        _player.prepareCompleted += OnPrepared;
        _player.Prepare();
    }

    // RVA 0x22C3DDC
    private void OnPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnPrepared;
        _isReady = true;
        vp.Play();
    }

    // RVA 0x22C3E80
    private void OnClipFinished(VideoPlayer vp)
    {
        if (videoFileNames != null && videoFileNames.Length != 0)
        {
            _currentIndex = (_currentIndex + 1) % videoFileNames.Length;
            StartClip(_currentIndex);
        }
    }

    // RVA 0x22C3D64
    private string BuildUrl(string fileName)
    {
        return Application.streamingAssetsPath + "/HowToPlay/" + fileName;
    }

    // RVA 0x22C3EAC
    public void SetPaused(bool paused)
    {
        if (!_isReady)
        {
            return;
        }
        if (paused)
        {
            _player.Pause();
        }
        else
        {
            _player.Play();
        }
    }

    // RVA 0x22C3EEC
    public HowToPlayVideoPanel()
    {
    }
}
