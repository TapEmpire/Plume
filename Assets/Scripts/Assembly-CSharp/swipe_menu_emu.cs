// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/swipe_menu_emu.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// NOTE: DummyDll emits ReadOnlyArray<T>'s indexer as a param-less "Item" property, so the touch array is read via
//   ToArray() rather than touches[i] (behaviourally equivalent for this read-only iteration).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class swipe_menu_emu : MonoBehaviour
{
    public float swipe_threshold = 30f;

    public float swipe_time_limit = 0.4f;

    public float swipe_velocity_threshold = 100f;

    public float slow_swipe_distance = 80f;

    public float edge_tap_zone;

    public float tap_time_limit = 0.35f;

    public GameObject prev;

    public GameObject next;

    public int prepare_frames = 2;

    private Vector2 swipe_start_position;

    private float swipe_start_time;

    private bool swipe_detected;

    private bool was_pressed;

    private bool is_pressed;

    private bool wait_for_release;

    private bool is_switching;

    private static readonly List<RaycastResult> hits = new List<RaycastResult>();

    // Field initializers above are the .ctor stores (RVA 0x233738C); hits is the .cctor store (RVA 0x23373B4).

    // RVA 0x23366D8
    private void OnEnable()
    {
        swipe_detected = false;
        was_pressed = false;
        is_pressed = false;
        wait_for_release = false;
        is_switching = false;
        wait_for_release = true;
    }

    // RVA 0x23366F8
    private void OnDisable()
    {
        is_switching = false;
        swipe_detected = false;
        was_pressed = false;
        is_pressed = false;
        wait_for_release = false;
    }

    // RVA 0x23366EC
    private void ResetState()
    {
        is_switching = false;
        swipe_detected = false;
        was_pressed = false;
        is_pressed = false;
        wait_for_release = false;
    }

    // RVA 0x2336704
    private void Update()
    {
        if (Touchscreen.current == null)
        {
            return;
        }
        is_pressed = false;
        Vector2 current_position = Vector2.zero;
        // ? DummyDll emits ReadOnlyArray's indexer as a param-less "Item" property, so [i] won't compile; ToArray() used instead
        var touches = Touchscreen.current.touches.ToArray();
        int i = 0;
        while (i < touches.Length && !touches[i].press.isPressed)
        {
            i++;
        }
        if (i < touches.Length)
        {
            is_pressed = true;
            current_position = touches[i].position.ReadValue();
        }
        if (wait_for_release)
        {
            if (!is_pressed)
            {
                wait_for_release = false;
            }
            was_pressed = is_pressed;
            return;
        }
        if (is_pressed)
        {
            if (!was_pressed)
            {
                swipe_start_position = current_position;
                swipe_start_time = Time.time;
                swipe_detected = false;
            }
            else if (!swipe_detected)
            {
                float swipe_time = Time.time - swipe_start_time;
                if (swipe_time <= swipe_time_limit)
                {
                    TryDetectFastSwipe(current_position, swipe_time);
                }
            }
            was_pressed = true;
            return;
        }
        if (was_pressed && !swipe_detected)
        {
            TryDetectSlowSwipe();
        }
        was_pressed = false;
    }

    // RVA 0x2336A3C
    private void TryDetectFastSwipe(Vector2 current_position, float swipe_time)
    {
        float dx = current_position.x - swipe_start_position.x;
        float dy = current_position.y - swipe_start_position.y;
        if (Mathf.Abs(dy) < Mathf.Abs(dx))
        {
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (swipe_threshold <= dist && swipe_velocity_threshold <= dist / swipe_time)
            {
                swipe_detected = true;
                ProcessSwipe(dx > 0f ? 1 : -1);
            }
        }
    }

    // RVA 0x2336B34
    private void TryDetectSlowSwipe()
    {
        if (Touchscreen.current == null)
        {
            throw new System.NullReferenceException();
        }
        // ? ToArray() used because DummyDll's ReadOnlyArray has no usable indexer (see Update)
        var touches = Touchscreen.current.touches.ToArray();
        if (touches.Length < 1)
        {
            return;
        }
        Vector2 pos = touches[0].position.ReadValue();
        float dx = pos.x - swipe_start_position.x;
        float dy = pos.y - swipe_start_position.y;
        if (Mathf.Abs(dy) < Mathf.Abs(dx) && slow_swipe_distance <= Mathf.Abs(dx))
        {
            swipe_detected = true;
            ProcessSwipe(dx > 0f ? 1 : -1);
            return;
        }
        TryEdgeTap(pos, new Vector2(dx, dy));
    }

    // RVA 0x2336DB4
    private void TryEdgeTap(Vector2 position, Vector2 moved)
    {
        if (edge_tap_zone > 0f && Time.time - swipe_start_time <= tap_time_limit)
        {
            float thresh = (Screen.dpi > 0f) ? (Screen.dpi * 0.08f) : 30f;
            if (Mathf.Sqrt(moved.x * moved.x + moved.y * moved.y) <= thresh)
            {
                int dir;
                if (edge_tap_zone * Screen.width <= position.x)
                {
                    if (position.x <= (1f - edge_tap_zone) * Screen.width)
                    {
                        return;
                    }
                    dir = -1;
                }
                else
                {
                    dir = 1;
                }
                if (!OverButton(position))
                {
                    swipe_detected = true;
                    ProcessSwipe(dir);
                }
            }
        }
    }

    // RVA 0x2336F50
    private static bool OverButton(Vector2 position)
    {
        if (EventSystem.current == null)
        {
            return false;
        }
        hits.Clear();
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = position;
        EventSystem.current.RaycastAll(pointerEventData, hits);
        if (hits.Count < 1)
        {
            return false;
        }
        if (hits[0].gameObject == null)
        {
            throw new System.NullReferenceException();
        }
        return hits[0].gameObject.GetComponentInParent<Selectable>() != null;
    }

    // RVA 0x23371B4
    public void SwitchToNext()
    {
        if (next != null && !is_switching)
        {
            StartCoroutine(SwitchWithPreload(next));
        }
    }

    // RVA 0x23372D0
    public void SwitchToPrev()
    {
        if (prev != null && !is_switching)
        {
            StartCoroutine(SwitchWithPreload(prev));
        }
    }

    // RVA 0x2336D00
    private void ProcessSwipe(int swipe_direction)
    {
        GameObject target = (swipe_direction < 1) ? next : prev;
        if (target != null && !is_switching)
        {
            StartCoroutine(SwitchWithPreload(target));
        }
    }

    // RVA 0x2337248 (iterator body is <SwitchWithPreload>d__28.MoveNext, RVA 0x2337450)
    private IEnumerator SwitchWithPreload(GameObject target)
    {
        is_switching = true;
        CanvasGroup cg = target.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = target.AddComponent<CanvasGroup>();
        }
        cg.alpha = 0f;
        target.SetActive(true);
        for (int i = 0; i < prepare_frames; i++)
        {
            yield return null;
        }
        cg.alpha = 1f;
        gameObject.SetActive(false);
    }

    // RVA 0x233738C
    public swipe_menu_emu()
    {
    }
}
