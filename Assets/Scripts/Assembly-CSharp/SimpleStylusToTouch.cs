// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/SimpleStylusToTouch.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: Update's touch loop reads Touchscreen.current.touches via ToArray() because DummyDll emits ReadOnlyArray<T>'s
//   indexer as a param-less "Item" property (behaviourally equivalent for this read-only iteration).
// COMPILE: 3x CS0315 on InputSystem.QueueStateEvent<TouchState>(...) - QueueStateEvent constrains TState to
//   IInputStateTypeInfo, but DummyDll's TouchState carries a bogus IDisposable interface instead of IInputStateTypeInfo.
//   A DummyDll metadata defect, not a translation error; the real TouchState implements IInputStateTypeInfo.
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;

public class SimpleStylusToTouch : MonoBehaviour
{
    public bool stylusEnabled = true;

    public float pressureSensitivity = 1f;

    public float dragThreshold = 5f;

    public bool showDebugInfo;

    public TextMeshProUGUI debugText;

    private const int STYLUS_TOUCH_ID = 0;

    private bool isTouching;

    private Vector2 currentPosition;

    private Vector2 lastPosition;

    private float currentPressure;

    private bool isDragging;

    private float touchStartTime;

    // Field initializers above (stylusEnabled, pressureSensitivity, dragThreshold) are the .ctor stores (RVA 0x2317474).

    // RVA 0x2316840
    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    // RVA 0x2316848
    private void OnDisable()
    {
        if (isTouching)
        {
            EndTouch();
        }
    }

    // RVA 0x2316868
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && isTouching)
        {
            EndTouch();
        }
    }

    // RVA 0x231687C
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && isTouching)
        {
            EndTouch();
        }
    }

    // RVA 0x2316890
    private void Update()
    {
        if (!showDebugInfo)
        {
            return;
        }
        if (debugText == null)
        {
            return;
        }
        string s = "";
        int slotsPressed = 0;
        if (Touchscreen.current != null)
        {
            // ? DummyDll's ReadOnlyArray indexer is a param-less "Item" property; ToArray() used instead
            var touches = Touchscreen.current.touches.ToArray();
            for (int i = 0; i < touches.Length; i++)
            {
                var t = touches[i];
                if (t.pressure.value > 0f)
                {
                    slotsPressed++;
                    s += string.Format("[{0}] id={1} ph={2}\n", i, t.touchId.value, t.phase.value);
                    if (slotsPressed > 3)
                    {
                        break;
                    }
                }
            }
        }
        float penPressure = 0f;
        bool penTip = false;
        if (Pen.current != null)
        {
            penPressure = Pen.current.pressure.ReadValue();
            penTip = Pen.current.tip.isPressed;
        }
        debugText.text = string.Format("Pen press:{0:F2} tip:{1}\nslotsPressed={2}\n{3}", penPressure, penTip, slotsPressed, s);
    }

    // RVA 0x2316DE0
    private void BeginTouch()
    {
        if (isTouching)
        {
            EndTouch();
        }
        float pressure = Mathf.Clamp01(currentPressure * pressureSensitivity);
        touchStartTime = Time.time;
        TouchState state = default(TouchState);
        state.touchId = STYLUS_TOUCH_ID;
        state.position = currentPosition;
        state.pressure = pressure;
        state.phase = UnityEngine.InputSystem.TouchPhase.Began;
        state.delta = Vector2.zero;
        InputSystem.QueueStateEvent(Touchscreen.current, state, -1.0);
        isDragging = false;
        isTouching = true;
        lastPosition = currentPosition;
    }

    // RVA 0x2316FF8
    private void MoveTouch()
    {
        if (!isTouching)
        {
            return;
        }
        float pressure = Mathf.Clamp01(currentPressure * pressureSensitivity);
        Vector2 delta = currentPosition - lastPosition;
        UnityEngine.InputSystem.TouchPhase phase;
        if (!isDragging)
        {
            if (dragThreshold < Mathf.Sqrt(delta.x * delta.x + delta.y * delta.y))
            {
                isDragging = true;
                phase = UnityEngine.InputSystem.TouchPhase.Moved;
            }
            else
            {
                phase = UnityEngine.InputSystem.TouchPhase.Stationary;
            }
        }
        else
        {
            phase = UnityEngine.InputSystem.TouchPhase.Moved;
        }
        TouchState state = default(TouchState);
        state.touchId = STYLUS_TOUCH_ID;
        state.position = currentPosition;
        state.delta = delta;
        state.pressure = pressure;
        state.phase = phase;
        InputSystem.QueueStateEvent(Touchscreen.current, state, -1.0);
        lastPosition = currentPosition;
    }

    // RVA 0x2317240
    private void EndTouch()
    {
        if (!isTouching)
        {
            return;
        }
        TouchState state = default(TouchState);
        state.touchId = STYLUS_TOUCH_ID;
        state.position = currentPosition;
        state.pressure = 0f;
        state.phase = UnityEngine.InputSystem.TouchPhase.Ended;
        InputSystem.QueueStateEvent(Touchscreen.current, state, -1.0);
        if (Application.platform == RuntimePlatform.IPhonePlayer && Pen.current != null)
        {
            InputSystem.ResetDevice(Pen.current, false);
        }
        isTouching = false;
        isDragging = false;
    }

    // RVA 0x2316858
    public void ForceEndTouch()
    {
        if (isTouching)
        {
            EndTouch();
        }
    }

    // RVA 0x2317464
    public bool IsStylusActive()
    {
        return isTouching;
    }

    // RVA 0x231746C
    public Vector2 GetStylusPosition()
    {
        return currentPosition; // ? decompile returned a mangled value ((Vector2)this); currentPosition is the intended field
    }

    // RVA 0x2317474
    public SimpleStylusToTouch()
    {
    }
}
