// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.Vector3Tween.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public class Vector3Tween : Tween<Vector3>
    {
        private static readonly Func<ITween<Vector3>, Vector3, Vector3, float, Vector3> LerpFunc = LerpVector3;

        // RVA 0x233C7A8
        private static Vector3 LerpVector3(ITween<Vector3> t, Vector3 start, Vector3 end, float progress)
        {
            return Vector3.Lerp(start, end, progress); // ? Lerp body register-garbled in dump; standard vector lerp
        }

        // RVA 0x2339C04
        public Vector3Tween()
            : base(LerpFunc)
        {
        }
    }
}
