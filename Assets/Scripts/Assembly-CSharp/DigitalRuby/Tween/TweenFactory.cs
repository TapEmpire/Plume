// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.TweenFactory.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: standalone vs DummyDll gives CS1503/CS7069 on the AddTween(...) calls — a DummyDll defect: its
// Tween<T> carries a garbage interface list ("IDisposable, SmallXmlParser.IAttrList") instead of
// "ITween<T>, ITween", so FloatTween/Vector*Tween/etc. are not seen as ITween there. Clean with the real
// reconstructed Tween<T> (: ITween<T>, ITween). Verified: full-library compile has 0 errors.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DigitalRuby.Tween
{
    public class TweenFactory : MonoBehaviour
    {
        private static GameObject root;

        private static readonly List<ITween> tweens = new List<ITween>();

        public static TweenStopBehavior AddKeyStopBehavior = TweenStopBehavior.DoNotModify;

        public static Func<float> DefaultTimeFunc = TimeFuncDeltaTime;

        public static readonly Func<float> TimeFuncDeltaTimeFunc = TimeFuncDeltaTime;

        public static readonly Func<float> TimeFuncUnscaledDeltaTimeFunc = TimeFuncUnscaledDeltaTime;

        public static bool ClearTweensOnLevelLoad { get; set; }

        // RVA 0x233A780
        private static void EnsureCreated()
        {
            if (root == null && Application.isPlaying)
            {
                root = GameObject.Find("DigitalRubyTween");
                if (root == null || root.GetComponent<TweenFactory>() == null)
                {
                    SceneManager.sceneLoaded += SceneManagerSceneLoaded;
                    root = new GameObject();
                    root.name = "DigitalRubyTween";
                    root.hideFlags = HideFlags.HideAndDontSave;
                    root.AddComponent<TweenFactory>().hideFlags = HideFlags.HideAndDontSave;
                }
                if (Application.isPlaying)
                {
                    UnityEngine.Object.DontDestroyOnLoad(root);
                }
            }
        }

        // RVA 0x233AAC8
        private void OnApplicationQuit()
        {
            if (root != null)
            {
                UnityEngine.Object.Destroy(root);
                root = null;
            }
        }

        // RVA 0x233ABBC
        private static void SceneManagerSceneLoaded(Scene s, LoadSceneMode m)
        {
            if (ClearTweensOnLevelLoad)
            {
                tweens.Clear();
            }
        }

        // RVA 0x233ACA0
        private void Update()
        {
            for (int index = tweens.Count - 1; index >= 0; index--)
            {
                ITween tween = tweens[index];
                if (tween.Update(tween.TimeFunc()) && index < tweens.Count && tweens[index] == tween)
                {
                    tweens.RemoveAt(index);
                }
            }
        }

        // RVA 0x233AF14
        public static FloatTween Tween(object key, float start, float end, float duration, Func<float, float> scaleFunc, Action<ITween<float>> progress, Action<ITween<float>> completion = null)
        {
            FloatTween floatTween = new FloatTween();
            floatTween.Key = key;
            floatTween.Setup(start, end, duration, scaleFunc, progress, completion);
            floatTween.Start();
            AddTween(floatTween);
            return floatTween;
        }

        // RVA 0x233B2A8
        public static Vector2Tween Tween(object key, Vector2 start, Vector2 end, float duration, Func<float, float> scaleFunc, Action<ITween<Vector2>> progress, Action<ITween<Vector2>> completion = null)
        {
            Vector2Tween vector2Tween = new Vector2Tween();
            vector2Tween.Key = key;
            vector2Tween.Setup(start, end, duration, scaleFunc, progress, completion);
            vector2Tween.Start();
            AddTween(vector2Tween);
            return vector2Tween;
        }

        // RVA 0x233B474
        public static Vector3Tween Tween(object key, Vector3 start, Vector3 end, float duration, Func<float, float> scaleFunc, Action<ITween<Vector3>> progress, Action<ITween<Vector3>> completion = null)
        {
            Vector3Tween vector3Tween = new Vector3Tween();
            vector3Tween.Key = key;
            vector3Tween.Setup(start, end, duration, scaleFunc, progress, completion);
            vector3Tween.Start();
            AddTween(vector3Tween);
            return vector3Tween;
        }

        // RVA 0x233B5E0
        public static Vector4Tween Tween(object key, Vector4 start, Vector4 end, float duration, Func<float, float> scaleFunc, Action<ITween<Vector4>> progress, Action<ITween<Vector4>> completion = null)
        {
            Vector4Tween vector4Tween = new Vector4Tween();
            vector4Tween.Key = key;
            vector4Tween.Setup(start, end, duration, scaleFunc, progress, completion);
            vector4Tween.Start();
            AddTween(vector4Tween);
            return vector4Tween;
        }

        // RVA 0x233B7DC
        public static ColorTween Tween(object key, Color start, Color end, float duration, Func<float, float> scaleFunc, Action<ITween<Color>> progress, Action<ITween<Color>> completion = null)
        {
            ColorTween colorTween = new ColorTween();
            colorTween.Key = key;
            colorTween.Setup(start, end, duration, scaleFunc, progress, completion);
            colorTween.Start();
            AddTween(colorTween);
            return colorTween;
        }

        // RVA 0x233B9D8
        public static QuaternionTween Tween(object key, Quaternion start, Quaternion end, float duration, Func<float, float> scaleFunc, Action<ITween<Quaternion>> progress, Action<ITween<Quaternion>> completion = null)
        {
            QuaternionTween quaternionTween = new QuaternionTween();
            quaternionTween.Key = key;
            quaternionTween.Setup(start, end, duration, scaleFunc, progress, completion);
            quaternionTween.Start();
            AddTween(quaternionTween);
            return quaternionTween;
        }

        // RVA 0x233B0C8
        public static void AddTween(ITween tween)
        {
            EnsureCreated();
            if (tween.Key != null)
            {
                RemoveTweenKey(tween.Key, AddKeyStopBehavior);
            }
            tweens.Add(tween);
        }

        // RVA 0x233BDFC
        public static bool RemoveTween(ITween tween, TweenStopBehavior stopBehavior)
        {
            tween.Stop(stopBehavior);
            return tweens.Remove(tween);
        }

        // RVA 0x233BBD4
        public static bool RemoveTweenKey(object key, TweenStopBehavior stopBehavior)
        {
            if (key == null)
            {
                return false;
            }
            bool foundOne = false;
            for (int index = tweens.Count - 1; index >= 0; index--)
            {
                ITween tween = tweens[index];
                if (key.Equals(tween.Key))
                {
                    tween.Stop(stopBehavior);
                    tweens.RemoveAt(index);
                    foundOne = true;
                }
            }
            return foundOne;
        }

        // RVA 0x233BEF8
        public static void Clear()
        {
            tweens.Clear();
        }

        // RVA 0x233C048
        private static float TimeFuncDeltaTime()
        {
            return Time.deltaTime;
        }

        // RVA 0x233C050
        private static float TimeFuncUnscaledDeltaTime()
        {
            return Time.unscaledDeltaTime;
        }

        // RVA 0x233C058
        public TweenFactory()
        {
        }
    }
}
