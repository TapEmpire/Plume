// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/HapticService.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using UnityEngine;

public static class HapticService
{
    private static AndroidJavaObject _vibrator;

    private static int _sdkInt = -1;

    private static bool _initFailed;

    // RVA 0x22C1E94
    public static void Prepare()
    {
    }

    // RVA 0x22C1E98
    public static void PlayLight()
    {
        AndroidVibrate(10L, 60);
    }

    // RVA 0x22C24E0
    public static void PlayMedium()
    {
        AndroidVibrate(20L, 140);
    }

    // RVA 0x22C2534
    public static void PlayHeavy()
    {
        AndroidVibrate(35L, 255);
    }

    // RVA 0x22C2588
    public static void PlaySuccess()
    {
        // ? timings is filled by RuntimeHelpers.InitializeArray from a <PrivateImplementationDetails> blob
        //   (SHA256 C2BF543A...) not present in the dump; its 4 element values could not be recovered.
        long[] timings = new long[4];
        int[] amplitudes = new int[4] { 0, 180, 0, 230 };
        AndroidVibratePattern(timings, amplitudes);
    }

    // RVA 0x22C2CE4
    public static void PlayWarning()
    {
        // ? timings is filled by RuntimeHelpers.InitializeArray from a <PrivateImplementationDetails> blob
        //   (SHA256 730C4793...) not present in the dump; its 4 element values could not be recovered.
        long[] timings = new long[4];
        int[] amplitudes = new int[4] { 0, 220, 0, 120 };
        AndroidVibratePattern(timings, amplitudes);
    }

    // RVA 0x22C2DD8
    private static AndroidJavaObject GetVibrator()
    {
        if (_vibrator == null && !_initFailed)
        {
            try
            {
                using (AndroidJavaClass androidVersion = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    _sdkInt = androidVersion.GetStatic<int>("SDK_INT");
                    using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                    {
                        if (_sdkInt < 31)
                        {
                            _vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                        }
                        else
                        {
                            using (AndroidJavaObject vibratorManager = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator_manager"))
                            {
                                _vibrator = vibratorManager.Call<AndroidJavaObject>("getDefaultVibrator");
                            }
                        }
                    }
                }
            }
            catch
            {
                // ? the catch body was eliminated by the decompiler (unreachable-block removal); the _initFailed
                //   field exists only to guard re-entry, so the catch sets it
                _initFailed = true;
            }
        }
        return _vibrator;
    }

    // RVA 0x22C1EEC
    private static void AndroidVibrate(long durationMs, int amplitude)
    {
        AndroidJavaObject vibrator = GetVibrator();
        if (vibrator == null)
        {
            Handheld.Vibrate();
            return;
        }
        if (_sdkInt < 26)
        {
            vibrator.Call("vibrate", durationMs);
            return;
        }
        using (AndroidJavaClass vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect"))
        using (AndroidJavaObject effect = vibrationEffect.CallStatic<AndroidJavaObject>("createOneShot", durationMs, amplitude))
        {
            vibrator.Call("vibrate", effect);
        }
    }

    // RVA 0x22C267C
    private static void AndroidVibratePattern(long[] timings, int[] amplitudes)
    {
        AndroidJavaObject vibrator = GetVibrator();
        if (vibrator == null)
        {
            Handheld.Vibrate();
            return;
        }
        if (_sdkInt < 26)
        {
            vibrator.Call("vibrate", timings, -1);
            return;
        }
        using (AndroidJavaClass vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect"))
        using (AndroidJavaObject effect = vibrationEffect.CallStatic<AndroidJavaObject>("createWaveform", timings, amplitudes, -1))
        {
            vibrator.Call("vibrate", effect);
        }
    }
}
