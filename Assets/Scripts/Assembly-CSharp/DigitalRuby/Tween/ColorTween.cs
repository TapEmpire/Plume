// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.ColorTween.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public class ColorTween : Tween<Color>
    {
        private static readonly Func<ITween<Color>, Color, Color, float, Color> LerpFunc = LerpColor;

        // RVA 0x233C978
        private static Color LerpColor(ITween<Color> t, Color start, Color end, float progress)
        {
            return Color.Lerp(start, end, progress); // ? Lerp body register-garbled in dump; standard color lerp
        }

        // RVA 0x233B960
        public ColorTween()
            : base(LerpFunc)
        {
        }
    }
}
