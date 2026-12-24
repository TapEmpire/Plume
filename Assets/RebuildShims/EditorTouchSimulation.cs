// Rebuild shim — EDITOR ONLY. Not part of the original game.
//
// Plume reads raw new-Input-System touch input directly: Touchscreen.current.touches / .press, in
// cam3dmanager.Update/UpdateTouch/FixedUpdateTouch, model_menu_manager(_2), discover_home and others. On a
// phone a Touchscreen device always exists, so the game never null-checks Touchscreen.current. In the Editor
// Game view there is no touchscreen device, so those reads throw NullReferenceException on frame 1 (e.g.
// cam3dmanager.Update, and model_menu_manager_2's startup preview generation).
//
// TouchSimulation adds a simulated Touchscreen driven by the mouse, BUT it only makes that device
// Touchscreen.current on the first mouse EVENT. Frame-1 code runs before any click, so we also MakeCurrent()
// the simulated device immediately: Touchscreen.current is then non-null from the first frame (with zero active
// touches = correct idle state), and mouse press/drag still feeds it (rotate/pan/paint).
//
// We add the component ourselves instead of calling TouchSimulation.Enable(): after every domain reload, also the
// one on entering Play mode, the package switches its own instance off again unless "Simulate Touch Input From
// Mouse or Pen" is ticked in the Input Debugger.
//
// The Device Simulator brings its own touchscreen, so there this does nothing. It takes over when that one goes
// away, e.g. when the window is switched to the Game view during Play. Compiled only in the Editor, so a device
// build is unaffected.
#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

[DefaultExecutionOrder(-10000)] // before the game's scripts read Touchscreen.current
internal sealed class EditorTouchSimulation : MonoBehaviour
{
    private TouchSimulation simulation;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject holder = new GameObject("Editor touch simulation");
        DontDestroyOnLoad(holder);
        holder.AddComponent<EditorTouchSimulation>();
    }

    private void Awake()
    {
        EnsureTouchscreen();
    }

    private void Update()
    {
        EnsureTouchscreen();
    }

    private void EnsureTouchscreen()
    {
        if (Touchscreen.current != null)
        {
            return;
        }
        if (simulation == null)
        {
            simulation = gameObject.AddComponent<TouchSimulation>();
        }
        simulation.simulatedTouchscreen.MakeCurrent();
    }
}
#endif
