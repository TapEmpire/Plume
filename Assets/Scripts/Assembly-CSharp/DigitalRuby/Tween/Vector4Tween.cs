// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.Vector4Tween.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public class Vector4Tween : Tween<Vector4>
    {
        private static readonly Func<ITween<Vector4>, Vector4, Vector4, float, Vector4> LerpFunc = LerpVector4;

        // RVA 0x233C888
        private static Vector4 LerpVector4(ITween<Vector4> t, Vector4 start, Vector4 end, float progress)
        {
            return Vector4.Lerp(start, end, progress); // ? Lerp body register-garbled in dump; standard vector lerp
        }

        // RVA 0x233B764
        public Vector4Tween()
            : base(LerpFunc)
        {
        }
    }
}
