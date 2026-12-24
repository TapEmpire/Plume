// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/long_press_i2.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS0535 IDisposable.Dispose() — dump artifact. Il2CppDumper corrupted the EventSystems interfaces, so
//   dump.cs declares "IPointerDownHandler : IDisposable" / "IPointerUpHandler : IDisposable"; the stub DLLs the
//   checker links then demand a Dispose() the real type never had. Compiles clean against real Unity (ugui).
// Note: dump.cs also lists this type as "IDisposable, SmallXmlParser.IAttrList, ICryptoTransform" (none of whose
//   members exist here). The real interfaces, from OnPointerDown/OnPointerUp(PointerEventData) at slots 4/5, are
//   IPointerDownHandler and IPointerUpHandler, kept below.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class long_press_i2 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Action onLongPress;

    private const float HoldTime = 0.5f;

    private PointerEventData press;

    private Vector2 downPos;

    private float downTime;

    private bool fired;

    // RVA 0x22E7110 (Slot 4)
    public void OnPointerDown(PointerEventData eventData)
    {
        press = eventData;
        downPos = FingerPos(eventData);
        downTime = Time.unscaledTime;
        fired = false;
    }

    // RVA 0x22E71F0 (Slot 5)
    public void OnPointerUp(PointerEventData eventData)
    {
        press = null;
    }

    // RVA 0x22E71FC
    private void Update()
    {
        if (press == null)
        {
            return;
        }
        float threshold = 30f;
        if (Screen.dpi > 0f)
        {
            threshold = Screen.dpi * 0.08f;
        }
        Vector2 delta = FingerPos(press) - downPos;
        if (threshold * threshold < delta.sqrMagnitude)
        {
            press = null;
            return;
        }
        if (Time.unscaledTime - downTime >= HoldTime)
        {
            press = null;
            fired = true;
            onLongPress?.Invoke();
        }
    }

    // RVA 0x22E7154
    private static Vector2 FingerPos(PointerEventData e)
    {
        if (Pointer.current != null)
        {
            return Pointer.current.position.ReadValue();
        }
        // ? No active InputSystem pointer: falls back to the event's position. The decompiler lost this
        //   Vector2 read but checks "e == null" (which would NRE on e.position), matching e.position.
        return e.position;
    }

    // RVA 0x22E72F0
    public bool Consume()
    {
        bool result = fired;
        fired = false;
        return result;
    }
}
