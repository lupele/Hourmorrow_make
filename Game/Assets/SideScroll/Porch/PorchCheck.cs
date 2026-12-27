using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Hourmorrow.Porch
{
    // Opt-in tests in the actual player. Only the virtual keyboard receives events.
    public sealed class PorchCheck : MonoBehaviour
    {
        PorchRoom room;
        Keyboard pad;
        double start;
        string output;
        int tick;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (!Array.Exists(Environment.GetCommandLineArgs(), s => s == "--porch-check")) return;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
            {
                if (scene.path == Boot.Porch)
                    FindAnyObjectByType<PorchRoom>().gameObject.AddComponent<PorchCheck>();
            };
        }

        void Start()
        {
            room = GetComponent<PorchRoom>();
            pad = InputSystem.AddDevice<Keyboard>();
            pad.MakeCurrent();
            output = Path.GetFullPath(Path.Combine(Application.dataPath, "../Checks"));
            Directory.CreateDirectory(output);
            start = Time.realtimeSinceStartupAsDouble;
            Time.captureFramerate = 60;
            Application.targetFrameRate = 60;
            Debug.Log($"[Check] {Application.version} {SystemInfo.operatingSystem} {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height}");
        }

        void Snap(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(output, name + ".png"));

        void LateUpdate()
        {
            tick++;
            var m = room.Motor;
            if (m == null) return;
            if (Time.realtimeSinceStartupAsDouble - start > 45) { End(false, "timeout"); return; }
            var d = room.dish.bounds;
            if (tick % 15 == 0) Debug.Log($"[Sample] step={tick} p={m.Feet:F3} on={m.StandingOn} charge={m.Charge:F3} dish=({d.center.x:F3}, {d.max.y:F3}) try={room.Attempts}");
            if (tick == 16) Snap("entry");
            if (tick == 49) Snap("charge");
            if (tick == 76) Snap("leap");
            if (tick == 119) Snap("ride");
            if (tick == 208) Snap("arrival");
            if (tick == 268) Snap("fall");
            if (tick == 305) Snap("retry");
            if (tick == 36 && (Mathf.Abs(m.Feet.x+6.9f) > .01f || m.StandingOn != Support.Left)) { End(false,"spawn"); return; }
            if (tick == 50 && m.Charge < .999f) { End(false,"charge"); return; }
            if (tick == 117 && (m.StandingOn != Support.Dish || Mathf.Abs(m.Feet.y-d.max.y)>.001f)) { End(false,"ride"); return; }
            if (tick == 208 && (!m.Arrived || m.StandingOn != Support.Right)) { End(false,"arrival"); return; }
            if (tick == 310 && (room.Attempts != 3 || m.StandingOn != Support.Left || m.Charge > 0 || Mathf.Abs(m.Feet.x+6.9f)>.01f)) { End(false,"retry"); return; }
            if (tick >= 322) { End(true,"Boot → left → dish → right → R → fall → left"); return; }

            bool right = (tick >= 37 && tick < 100) || (tick >= 147 && tick < 201) || (tick >= 220 && tick < 300);
            bool jump = (tick >= 20 && tick < 52) || (tick >= 123 && tick < 147) || (tick >= 220 && tick < 300);
            var state = new KeyboardState();
            if (right) state.Set(Key.D, true);
            if (jump) state.Set(Key.Space, true);
            if (tick == 216) state.Set(Key.R, true);
            InputSystem.QueueStateEvent(pad, state);
        }

        void End(bool passed, string name)
        {
            enabled = false;
            Debug.Log($"[Check] {(passed ? "PASS" : "FAIL")} {name} on step {tick} in {Time.realtimeSinceStartupAsDouble-start:F2}s");
            Application.Quit(passed ? 0 : 2);
        }
    }
}
