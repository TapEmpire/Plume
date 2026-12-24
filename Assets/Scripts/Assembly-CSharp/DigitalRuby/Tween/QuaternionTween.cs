// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.QuaternionTween.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public class QuaternionTween : Tween<Quaternion>
    {
        private static readonly Func<ITween<Quaternion>, Quaternion, Quaternion, float, Quaternion> LerpFunc = LerpQuaternion;

        // RVA 0x233CA68
        private static Quaternion LerpQuaternion(ITween<Quaternion> t, Quaternion start, Quaternion end, float progress)
        {
            return Quaternion.Lerp(start, end, progress); // ? dump calls Quaternion.Internal_Lerp (backs Quaternion.Lerp), not Slerp
        }

        // RVA 0x233BB5C
        public QuaternionTween()
            : base(LerpFunc)
        {
        }
    }
}
