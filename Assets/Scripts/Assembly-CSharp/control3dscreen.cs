// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/control3dscreen.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// Note: OnDrag/OnPointerUp/OnPointerDown have the signatures of the EventSystems handler interfaces
// (IDragHandler/IPointerUpHandler/IPointerDownHandler); the dumped metadata lists no interfaces for this
// class, so the declaration follows the metadata (MonoBehaviour only). The drag/pointer math below was
// heavily NEON-register-garbled by the decompiler and is a best-effort reading; "// ?" marks the worst spots.
using UnityEngine;
using UnityEngine.EventSystems;

public class control3dscreen : MonoBehaviour
{
    public enum AxisOption
    {
        Both = 0,
        OnlyHorizontal = 1,
        OnlyVertical = 2
    }

    public Transform visual_joy;

    public int MovementRange = 100;

    public AxisOption axesToUse;

    public string horizontalAxisName = "Horizontal";

    public string verticalAxisName = "Vertical";

    private Vector2 delta_a;

    private Vector2 delta_a_aver;

    private Vector3 oldjoypos;

    private Vector3 init_visjpypos;

    private static cam3dmanager myGm;

    public bool zoned;

    public bool swipe;

    private Vector3 m_StartPos;

    private Vector3 m_StartPos_real;

    private bool m_UseX;

    private bool m_UseY;

    // RVA 0x2318650
    private void OnEnable()
    {
        m_UseX = axesToUse != AxisOption.OnlyVertical;
        m_UseY = axesToUse != AxisOption.OnlyHorizontal;
    }

    // RVA 0x23186A0
    private void Start()
    {
        if (myGm == null)
        {
            GameObject go = GameObject.Find("cam3dmanager");
            myGm = go.GetComponent<cam3dmanager>();
        }
        // ? get_position's Vector3 return was lost by the decompiler (stale s0-s2 registers) in each of the
        //   assignments below; the positions read are inferred from context.
        if (visual_joy != null)
        {
            init_visjpypos = visual_joy.position;
        }
        m_StartPos = transform.position;
        m_StartPos_real = transform.position;
        if (zoned && visual_joy != null)
        {
            visual_joy.position = transform.position;
        }
    }

    // RVA 0x2318888
    private void UpdateVirtualAxes(Vector3 value)
    {
        float range = MovementRange;
        // ? z uses (m_StartPos.z - value.z) while x/y use (value - m_StartPos); the sign asymmetry is as decompiled.
        myGm.deltaJoystick = new Vector3(
            (value.x - m_StartPos.x) / range,
            (value.y - m_StartPos.y) / range,
            (m_StartPos.z - value.z) / range);
    }

    // RVA 0x2318670
    private void CreateVirtualAxes()
    {
        if (axesToUse == AxisOption.Both)
        {
            m_UseX = true;
        }
        else
        {
            m_UseX = axesToUse == AxisOption.OnlyHorizontal;
        }
        m_UseY = axesToUse == AxisOption.Both || axesToUse == AxisOption.OnlyVertical;
    }

    // RVA 0x231892C
    private Vector3 QuantizeVector(Vector3 what)
    {
        // ? the decompiler discarded this method's return value (NEON quantize result). Reconstructed from the
        //   recoverable parts: normalize the input, then snap x and y to -1/0/+1 using 0.5 thresholds (z -> 0).
        Vector3 n = what.normalized;
        Vector3 result = Vector3.zero;
        if (n.x > 0.5f)
        {
            result.x += 1f;
        }
        if (n.x < -0.5f)
        {
            result.x -= 1f;
        }
        if (n.y > 0.5f)
        {
            result.y += 1f;
        }
        if (n.y < -0.5f)
        {
            result.y -= 1f;
        }
        return result;
    }

    // RVA 0x2318B78
    public void OnDrag(PointerEventData data)
    {
        Debug.Log("OnDrag");
        Vector2 pos = data.position;
        myGm.joystick_screenposition = pos;
        // ? averaged drag delta; the Vector2.Normalize call's register tracking was garbled.
        if ((delta_a - pos).magnitude > 0f)
        {
            delta_a_aver = (delta_a - pos).normalized * MovementRange;
        }
        delta_a = pos;

        float dx = 0f;
        float dy = 0f;
        if (m_UseX)
        {
            dx = Mathf.Clamp((int)(data.position.x - m_StartPos.x), -MovementRange, MovementRange);
        }
        if (m_UseY)
        {
            dy = Mathf.Clamp((int)(data.position.y - m_StartPos.y), -MovementRange, MovementRange);
        }

        Vector3 newPos;
        if (!zoned)
        {
            m_StartPos.z = 0f;
            m_StartPos.x = data.position.x - dx;
            m_StartPos.y = data.position.y - dy;
            newPos = new Vector3(dx + m_StartPos.x, dy + m_StartPos.y, m_StartPos.z);
            transform.position = newPos;
            if (visual_joy != null)
            {
                visual_joy.position = newPos;
            }
        }
        else
        {
            // ? zoned dead-zone: inside MovementRange*0.2 the delta is zeroed.
            if (Mathf.Sqrt(dx * dx + dy * dy) < MovementRange * 0.2f)
            {
                dx = 0f;
                dy = 0f;
            }
            newPos = new Vector3(dx + m_StartPos.x, dy + m_StartPos.y, m_StartPos.z);
            transform.position = newPos;
        }
        UpdateVirtualAxes(newPos);
    }

    // RVA 0x2318F6C
    public void OnPointerUp(PointerEventData data)
    {
        Debug.Log("OnPointerUp");
        myGm.joystick_screenposition = Vector2.zero;
        transform.position = m_StartPos_real;
        if (!zoned && visual_joy != null)
        {
            visual_joy.position = init_visjpypos;
        }
        if (swipe)
        {
            Vector2 cur = data.position;
            float ddx = cur.x - m_StartPos.x;
            float ddy = cur.y - m_StartPos.y;
            if (Mathf.Sqrt(ddx * ddx + ddy * ddy) < MovementRange * 0.1f)
            {
                myGm.inpv = Vector3.zero;
            }
        }
        UpdateVirtualAxes(m_StartPos);
    }

    // RVA 0x23191A8
    public void OnPointerDown(PointerEventData data)
    {
        Debug.Log("OnPointerDown");
        if (!zoned)
        {
            Vector2 pressPos = data.pressPosition;
            m_StartPos = new Vector3(pressPos.x, pressPos.y, 0f);
            return;
        }
        // zoned path. (The decompiler also emitted an unreachable non-zoned block here; omitted.)
        float dx = 0f;
        float dy = 0f;
        if (m_UseX)
        {
            dx = Mathf.Clamp((int)(data.position.x - m_StartPos.x), -MovementRange, MovementRange);
        }
        if (m_UseY)
        {
            dy = Mathf.Clamp((int)(data.position.y - m_StartPos.y), -MovementRange, MovementRange);
        }
        // ? QuantizeVector is called but its return value is discarded in the pseudo-C.
        QuantizeVector(new Vector3(dx, dy, 0f));
        Vector3 newPos = new Vector3(dx + m_StartPos.x, dy + m_StartPos.y, m_StartPos.z);
        transform.position = newPos;
        UpdateVirtualAxes(newPos);
    }

    // RVA 0x2319468
    public control3dscreen()
    {
    }
}
