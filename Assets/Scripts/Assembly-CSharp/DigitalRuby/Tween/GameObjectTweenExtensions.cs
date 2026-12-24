// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.GameObjectTweenExtensions.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public static class GameObjectTweenExtensions
    {
        // RVA 0x233A108
        public static FloatTween Tween(this GameObject obj, object key, float start, float end, float duration, Func<float, float> scaleFunc, Action<ITween<float>> progress, Action<ITween<float>> completion = null)
        {
            FloatTween floatTween = TweenFactory.Tween(key, start, end, duration, scaleFunc, progress, completion);
            floatTween.GameObject = obj;
            floatTween.Renderer = obj.GetComponent<Renderer>();
            return floatTween;
        }

        // RVA 0x233C1D0
        public static Vector2Tween Tween(this GameObject obj, object key, Vector2 start, Vector2 end, float duration, Func<float, float> scaleFunc, Action<ITween<Vector2>> progress, Action<ITween<Vector2>> completion = null)
        {
            Vector2Tween vector2Tween = TweenFactory.Tween(key, start, end, duration, scaleFunc, progress, completion);
            vector2Tween.GameObject = obj;
            vector2Tween.Renderer = obj.GetComponent<Renderer>();
            return vector2Tween;
        }

        // RVA 0x2339AC0
        public static Vector3Tween Tween(this GameObject obj, object key, Vector3 start, Vector3 end, float duration, Func<float, float> scaleFunc, Action<ITween<Vector3>> progress, Action<ITween<Vector3>> completion = null)
        {
            Vector3Tween vector3Tween = TweenFactory.Tween(key, start, end, duration, scaleFunc, progress, completion);
            vector3Tween.GameObject = obj;
            vector3Tween.Renderer = obj.GetComponent<Renderer>();
            return vector3Tween;
        }

        // RVA 0x233C2FC
        public static Vector4Tween Tween(this GameObject obj, object key, Vector4 start, Vector4 end, float duration, Func<float, float> scaleFunc, Action<ITween<Vector4>> progress, Action<ITween<Vector4>> completion = null)
        {
            Vector4Tween vector4Tween = TweenFactory.Tween(key, start, end, duration, scaleFunc, progress, completion);
            vector4Tween.GameObject = obj;
            vector4Tween.Renderer = obj.GetComponent<Renderer>();
            return vector4Tween;
        }

        // RVA 0x2339E10
        public static ColorTween Tween(this GameObject obj, object key, Color start, Color end, float duration, Func<float, float> scaleFunc, Action<ITween<Color>> progress, Action<ITween<Color>> completion = null)
        {
            ColorTween colorTween = TweenFactory.Tween(key, start, end, duration, scaleFunc, progress, completion);
            colorTween.GameObject = obj;
            colorTween.Renderer = obj.GetComponent<Renderer>();
            return colorTween;
        }

        // RVA 0x233C490
        public static QuaternionTween Tween(this GameObject obj, object key, Quaternion start, Quaternion end, float duration, Func<float, float> scaleFunc, Action<ITween<Quaternion>> progress, Action<ITween<Quaternion>> completion = null)
        {
            QuaternionTween quaternionTween = TweenFactory.Tween(key, start, end, duration, scaleFunc, progress, completion);
            quaternionTween.GameObject = obj;
            quaternionTween.Renderer = obj.GetComponent<Renderer>();
            return quaternionTween;
        }
    }
}
