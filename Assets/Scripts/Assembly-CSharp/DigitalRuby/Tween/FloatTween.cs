// Reconstructed for study from IL2CPP pseudo-C (decompiled/thirdparty/DigitalRuby.Tween.FloatTween.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;

namespace DigitalRuby.Tween
{
    public class FloatTween : Tween<float>
    {
        private static readonly Func<ITween<float>, float, float, float, float> LerpFunc = LerpFloat;

        // RVA 0x233C624 (clean body in the dump)
        private static float LerpFloat(ITween<float> t, float start, float end, float progress)
        {
            return (end - start) * progress + start;
        }

        // RVA 0x233B050
        public FloatTween()
            : base(LerpFunc)
        {
        }
    }
}
