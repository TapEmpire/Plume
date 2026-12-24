// Reconstructed for study from IL2CPP metadata + the DigitalRuby.Tween library contract; not the original source.
// Declarations come from the metadata and are exact; the generic method bodies are RVA -1 (not in the dump),
// so they are reconstructed from the library's documented behavior. "// ?" marks uncertain spots.
// COMPILE: standalone vs DummyDll gives CS0535 (IDisposable.Dispose) + CS0738 (Setup return type) — both
// DummyDll defects: its ITween<T> wrongly lists IDisposable as a base, and the single-file checker sees the
// shadowed DummyDll Tween<T> as a different type in ITween<T>.Setup's return. Clean when compiled with the real
// DigitalRuby/Tween/ITween.cs stub (ITween<T> : ITween, one Tween<T>). Verified: full-library compile has 0 errors.
using System;
using UnityEngine;

namespace DigitalRuby.Tween
{
    public class Tween<T> : ITween<T>, ITween where T : struct
    {
        private readonly Func<ITween<T>, T, T, float, T> lerpFunc;

        private float currentTime;

        private float duration;

        private Func<float, float> scaleFunc;

        private Action<ITween<T>> progressCallback;

        private Action<ITween<T>> completionCallback;

        private TweenState state;

        private T start;

        private T end;

        private T value;

        private ITween continueWith;

        public object Key { get; set; }

        public float CurrentTime
        {
            get { return currentTime; }
        }

        public float Duration
        {
            get { return duration; }
        }

        public float Delay { get; set; } // ? exposed by metadata but not referenced by the reconstructed bodies

        public TweenState State
        {
            get { return state; }
        }

        public T StartValue
        {
            get { return start; }
        }

        public T EndValue
        {
            get { return end; }
        }

        public T CurrentValue
        {
            get { return this.value; }
        }

        public Func<float> TimeFunc { get; set; }

        public GameObject GameObject { get; set; }

        public Renderer Renderer { get; set; }

        public bool ForceUpdate { get; set; } // ? exposed by metadata but not referenced by the reconstructed bodies

        public float CurrentProgress { get; private set; }

        // RVA -1 (generic; not in the dump) — stores the per-type lerp delegate
        public Tween(Func<ITween<T>, T, T, float, T> lerpFunc)
        {
            this.lerpFunc = lerpFunc;
        }

        // RVA -1 (generic; not in the dump)
        public Tween<T> Setup(T start, T end, float duration, Func<float, float> scaleFunc, Action<ITween<T>> progress, Action<ITween<T>> completion = null)
        {
            currentTime = 0f;
            this.start = start;
            this.end = end;
            this.duration = duration;
            this.scaleFunc = scaleFunc;
            progressCallback = progress;
            completionCallback = completion;
            return this;
        }

        // RVA -1 (generic; not in the dump)
        public void Start()
        {
            currentTime = 0f;
            state = TweenState.Running;
            if (TimeFunc == null)
            {
                TimeFunc = TweenFactory.DefaultTimeFunc;
            }
        }

        // RVA -1 (generic; not in the dump)
        public void Pause()
        {
            state = TweenState.Paused;
        }

        // RVA -1 (generic; not in the dump)
        public void Resume()
        {
            state = TweenState.Running;
        }

        // RVA -1 (generic; not in the dump)
        public void Stop(TweenStopBehavior stopBehavior)
        {
            if (state != TweenState.Stopped)
            {
                state = TweenState.Stopped;
                if (stopBehavior == TweenStopBehavior.Complete)
                {
                    currentTime = duration;
                    UpdateValue();
                    if (completionCallback != null)
                    {
                        completionCallback.Invoke(this);
                        completionCallback = null;
                    }
                }
            }
        }

        // RVA -1 (generic; not in the dump). Returns true once finished so TweenFactory.Update removes it.
        public bool Update(float elapsedTime)
        {
            if (state == TweenState.Running && duration > 0f)
            {
                currentTime += elapsedTime;
                if (currentTime >= duration)
                {
                    currentTime = duration;
                    state = TweenState.Stopped;
                }
                UpdateValue();
                if (state == TweenState.Stopped)
                {
                    if (completionCallback != null)
                    {
                        completionCallback.Invoke(this);
                        completionCallback = null;
                    }
                    if (continueWith != null)
                    {
                        continueWith.Start();
                        TweenFactory.AddTween(continueWith);
                        continueWith = null;
                    }
                }
            }
            return state == TweenState.Stopped;
        }

        // RVA -1 (generic; not in the dump)
        public Tween<TNewTween> ContinueWith<TNewTween>(Tween<TNewTween> tween) where TNewTween : struct
        {
            continueWith = tween;
            return tween;
        }

        // RVA -1 (generic; not in the dump)
        private void UpdateValue()
        {
            CurrentProgress = scaleFunc(currentTime / duration);
            this.value = lerpFunc(this, start, end, CurrentProgress);
            if (progressCallback != null)
            {
                progressCallback.Invoke(this);
            }
        }
    }
}
