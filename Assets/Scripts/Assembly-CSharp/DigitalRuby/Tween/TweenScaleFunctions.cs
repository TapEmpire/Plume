// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.TweenScaleFunctions.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public static class TweenScaleFunctions
    {
        private const float halfPi = (float)Math.PI / 2f;

        public static readonly Func<float, float> Linear = LinearFunc;

        public static readonly Func<float, float> QuadraticEaseIn = QuadraticEaseInFunc;

        public static readonly Func<float, float> QuadraticEaseOut = QuadraticEaseOutFunc;

        public static readonly Func<float, float> QuadraticEaseInOut = QuadraticEaseInOutFunc;

        public static readonly Func<float, float> CubicEaseIn = CubicEaseInFunc;

        public static readonly Func<float, float> CubicEaseOut = CubicEaseOutFunc;

        public static readonly Func<float, float> CubicEaseInOut = CubicEaseInOutFunc;

        public static readonly Func<float, float> QuarticEaseIn = QuarticEaseInFunc;

        public static readonly Func<float, float> QuarticEaseOut = QuarticEaseOutFunc;

        public static readonly Func<float, float> QuarticEaseInOut = QuarticEaseInOutFunc;

        public static readonly Func<float, float> QuinticEaseIn = QuinticEaseInFunc;

        public static readonly Func<float, float> QuinticEaseOut = QuinticEaseOutFunc;

        public static readonly Func<float, float> QuinticEaseInOut = QuinticEaseInOutFunc;

        public static readonly Func<float, float> SineEaseIn = SineEaseInFunc;

        public static readonly Func<float, float> SineEaseOut = SineEaseOutFunc;

        public static readonly Func<float, float> SineEaseInOut = SineEaseInOutFunc;

        // RVA 0x233CB44
        private static float LinearFunc(float progress)
        {
            return progress;
        }

        // The Quadratic/Cubic/Quartic/Quintic Ease*Func bodies are inlined in the dump
        // (QuadraticEaseInFunc shows "progress * progress", Cubic "powf(progress, 3)", etc.);
        // they are the EaseInPower/EaseOutPower/EaseInOutPower helpers with power 2..5,
        // reconstructed here as those calls (behaviourally identical to the inlined bodies). // ?

        // RVA 0x233CB48
        private static float QuadraticEaseInFunc(float progress)
        {
            return EaseInPower(progress, 2);
        }

        // RVA 0x233CBAC
        private static float QuadraticEaseOutFunc(float progress)
        {
            return EaseOutPower(progress, 2);
        }

        // RVA 0x233CC50
        private static float QuadraticEaseInOutFunc(float progress)
        {
            return EaseInOutPower(progress, 2);
        }

        // RVA 0x233CD3C
        private static float CubicEaseInFunc(float progress)
        {
            return EaseInPower(progress, 3);
        }

        // RVA 0x233CD9C
        private static float CubicEaseOutFunc(float progress)
        {
            return EaseOutPower(progress, 3);
        }

        // RVA 0x233CE0C
        private static float CubicEaseInOutFunc(float progress)
        {
            return EaseInOutPower(progress, 3);
        }

        // RVA 0x233CEA0
        private static float QuarticEaseInFunc(float progress)
        {
            return EaseInPower(progress, 4);
        }

        // RVA 0x233CF00
        private static float QuarticEaseOutFunc(float progress)
        {
            return EaseOutPower(progress, 4);
        }

        // RVA 0x233CF70
        private static float QuarticEaseInOutFunc(float progress)
        {
            return EaseInOutPower(progress, 4);
        }

        // RVA 0x233D004
        private static float QuinticEaseInFunc(float progress)
        {
            return EaseInPower(progress, 5);
        }

        // RVA 0x233D064
        private static float QuinticEaseOutFunc(float progress)
        {
            return EaseOutPower(progress, 5);
        }

        // RVA 0x233D0D4
        private static float QuinticEaseInOutFunc(float progress)
        {
            return EaseInOutPower(progress, 5);
        }

        // RVA 0x233D168
        private static float SineEaseInFunc(float progress)
        {
            return Mathf.Sin(progress * halfPi - halfPi) + 1f;
        }

        // RVA 0x233D198
        private static float SineEaseOutFunc(float progress)
        {
            return Mathf.Sin(progress * halfPi);
        }

        // RVA 0x233D1A8
        private static float SineEaseInOutFunc(float progress)
        {
            return (Mathf.Sin(progress * (float)Math.PI - halfPi) + 1f) * 0.5f;
        }

        // RVA 0x233CBA4
        private static float EaseInPower(float progress, int power)
        {
            return Mathf.Pow(progress, power);
        }

        // RVA 0x233CC18
        private static float EaseOutPower(float progress, int power)
        {
            int sign = ((power & 1) == 0) ? -1 : 1;
            return sign * (Mathf.Pow(progress - 1f, power) + sign);
        }

        // RVA 0x233CCDC
        private static float EaseInOutPower(float progress, int power)
        {
            progress *= 2f;
            if (progress < 1f)
            {
                return Mathf.Pow(progress, power) * 0.5f;
            }
            int sign = ((power & 1) == 0) ? -1 : 1;
            return (float)sign / 2f * (Mathf.Pow(progress - 2f, power) + sign * 2);
        }
    }
}
