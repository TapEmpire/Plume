// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.Vector2Tween.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public class Vector2Tween : Tween<Vector2>
    {
        private static readonly Func<ITween<Vector2>, Vector2, Vector2, float, Vector2> LerpFunc = LerpVector2;

        // RVA 0x233C6D4
        private static Vector2 LerpVector2(ITween<Vector2> t, Vector2 start, Vector2 end, float progress)
        {
            return Vector2.Lerp(start, end, progress); // ? Lerp body register-garbled in dump; standard vector lerp
        }

        // RVA 0x233B3FC
        public Vector2Tween()
            : base(LerpFunc)
        {
        }
    }
}
