using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Hourmorrow.Porch
{
    /// <summary>Opt-in player checks from Boot. No desktop key events or scene shortcuts.</summary>
    public sealed partial class PorchCheck : MonoBehaviour
    {
        PorchRoom room;
        Keyboard pad, otherKeyboard;
        PorchObservation observation;
        double start;
        string output;
        int frame, hz;
        float previous, now;
        float low, high, movingHigh, runStart, speed, freeSpeed, oldX;
        float offset, slip, gap, drawnGap, minimumMargin = 1, lowestFeet = 1;
        int turns, sign;
        float previousDish;
        Transform platform;
        bool observe, film, checkedScene, sight, footFilm, studies;
        float reverseX, reverseDistance, heroRatio;

        static bool Arg(string flag) => Array.IndexOf(Environment.GetCommandLineArgs(), flag) >= 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (!Arg("--porch-check")) return;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
            {
                if (scene.path == Boot.Porch)
                    FindAnyObjectByType<PorchRoom>().gameObject.AddComponent<PorchCheck>();
            };
        }

        void Start()
        {
            room = GetComponent<PorchRoom>();
            platform = room.dish.transform.Find("Dish");
            start = Time.realtimeSinceStartupAsDouble;
            observe = Arg("--observe");
            ascent = !observe && Arg("--ascent-check");
            footfalls = Arg("--foot-check");
            film = !observe && Arg("--porch-film") && (!Application.isBatchMode || Arg("--foot-film"));
            climbFilm = film && Arg("--ascent-film");
            footFilm = film && Arg("--foot-film");
            studies = Arg("--study-check");
            sight = !film && !observe && Arg("--sight-check");
            if (!observe)
            {
                // A capture can outlast the foreground window. Keep only the replay's
                // virtual input alive in this opt-in player process.
                if (!Application.isEditor)
                {
                    Application.runInBackground = true;
                    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                }
                pad = InputSystem.AddDevice<Keyboard>();
                room.ReplayKeyboard = pad;
                if (studies)
                {
                    // Prove that changing the current device cannot take over a replay.
                    otherKeyboard = InputSystem.AddDevice<Keyboard>();
                    InputSystem.onAfterUpdate += SelectOtherKeyboard;
                }
                output = Path.GetFullPath(Path.Combine(Application.dataPath, "../Checks"));
                Directory.CreateDirectory(output);
                if (film && !Application.isBatchMode)
                {
                    output = Path.Combine(output, "Frames-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
                    Directory.CreateDirectory(output);
                }
                hz = film || Arg("--hz30") ? 30 : Arg("--hz120") ? 120 : Arg("--hz144") ? 144 : 60;
                Time.captureFramerate = hz;
            }
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = film ? 30 : observe ? 60 : 240;
            Debug.Log($"[Check] {Application.version} {SystemInfo.operatingSystem} {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} simulatedHz={hz}");
        }

        void SelectOtherKeyboard() => otherKeyboard.MakeCurrent();

        void OnDestroy()
        {
            if (otherKeyboard != null) InputSystem.onAfterUpdate -= SelectOtherKeyboard;
            if (room != null && room.ReplayKeyboard == pad) room.ReplayKeyboard = null;
            if (otherKeyboard != null && otherKeyboard.added) InputSystem.RemoveDevice(otherKeyboard);
            if (pad != null && pad.added) InputSystem.RemoveDevice(pad);
        }

        void Snap(string name)
        {
            if (!Application.isBatchMode) ScreenCapture.CaptureScreenshot(Path.Combine(output, name + ".png"));
        }

        void LateUpdate()
        {
            if (room.Motor == null) return;
            try
            {
                if (!checkedScene)
                {
                    CheckScene();
                    checkedScene = true;
                }
                if (observe)
                {
                    frame++;
                    observation ??= new PorchObservation(room);
                    if (observation.Sample()) End(true, "T08 observation");
                    return;
                }
                Require(Time.realtimeSinceStartupAsDouble - start < (film ? 180 : 75), "timeout");
                if (sight)
                {
                    if (++frame == 4) StartCoroutine(CheckSight());
                    Require(frame < 480, "waiting for framebuffer");
                    return;
                }
                if (film)
                {
                    if (footFilm) CaptureFootfalls();
                    else if (climbFilm) CaptureAscent();
                    else CaptureCrossing();
                    return;
                }
                previous = now;
                if (studies)
                {
                    now = ++frame * 60f / hz;
                    CheckStudies();
                    return;
                }
                if (footfalls)
                {
                    now = ++frame * 60f / hz;
                    CheckFootfalls();
                    return;
                }
                if (ascent)
                {
                    now = ++frame * 60f / hz;
                    CheckAscent();
                    return;
                }
                // Markers are in 60ths. Extend the first ride by ten seconds.
                var time = ++frame * 60f / hz;
                now = time < 120 ? time : Mathf.Max(120, time - 600);
                CheckRoute();
                if (enabled) QueueKeys();
            }
            catch (Exception e)
            {
                Debug.Log($"[QA] steps={room.Steps} feet={room.Motor.Feet:F3} on={room.Motor.StandingOn} focused={Application.isFocused} replay={pad != null && room.Keys == pad} enabled={pad?.enabled}");
                End(false, e.Message);
            }
        }

        bool At(int marker) => previous < marker && now >= marker;
        bool During(int first, int end) => now >= first && now < end;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }

        void CheckScene()
        {
            var all = gameObject.scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)).ToArray();
            var drawn = all.OfType<Renderer>().ToArray();
            Require(all.All(c => c != null) && drawn.All(r => r is SpriteRenderer sprite && sprite.sprite), "invalid runtime art");
            Require(!all.Any(c => c is Collider || c is Rigidbody || c is Light || c is ParticleSystem || c is MeshFilter), "3D component");
            var cam = room.view.roomCamera;
            int boxes = all.OfType<Collider2D>().Count(c => c.isActiveAndEnabled);
            Require(boxes == (room.Motor.Climbing ? 5 : 4) && all.OfType<Camera>().Single() == cam && cam.orthographic, "room structure");
            float top = room.view.actor.hood.bounds.max.y;
            heroRatio = (top - room.Motor.Feet.y) / (2 * cam.orthographicSize);
            Require(heroRatio > .12f && heroRatio < .16f, $"hero scale {heroRatio:F5} pose={room.view.actor.Head}");
            Debug.Log($"[QA] orthographic=True sprites={drawn.Length} boxes2D={boxes} physics3D=0 heroRatio={heroRatio:F4} viewport={cam.pixelRect}");
        }

        // Optional real player footage. Only this game's rendered frames are written.
        void CaptureCrossing()
        {
            if (++frame > 435)
            {
                Require(room.Motor.Arrived && room.Motor.StandingOn == Support.Right && room.Attempts == 2, "film ending");
                End(true, "435 frames, fall and crossing");
                return;
            }
            Snap(frame.ToString("D4"));
            now = frame;
            if (frame == 136) Require(room.Attempts == 2 && room.Motor.StandingOn == Support.Left, "film retry");
            if (frame == 238) Require(room.Motor.StandingOn == Support.Dish, "film ride");
            var state = new KeyboardState();
            if (During(66,68) || During(151,174) || During(305,325)) state.Set(Key.Space, true);
            if (During(99,135) || During(165,198) || During(325,355)) state.Set(Key.D, true);
            InputSystem.QueueStateEvent(pad, state);
        }

        void QueueKeys()
        {
            bool right = During(36,104) || During(147,201) || During(220,300) ||
                         During(316,382) || During(424,478) || During(682,724);
            bool jump = During(20,52) || During(123,147) || During(220,300) ||
                        During(316,334) || During(400,424) || During(500,504) ||
                        During(548,608) || During(682,700);
            var state = new KeyboardState();
            if (right) state.Set(Key.D, true);
            if (During(708,724)) state.Set(Key.A, true);
            if (During(752,770)) state.Set(Key.RightArrow, true);
            if (jump) state.Set(Key.Space, true);
            if (At(216) || At(490) || At(672) || At(742)) state.Set(Key.R, true);
            if (At(776)) InputSystem.QueueStateEvent(pad, new KeyboardState(Key.Space));
            InputSystem.QueueStateEvent(pad, state);
        }

        void CheckRoute()
        {
            var m = room.Motor;
            var feet = m.Feet;
            var d = room.dish.bounds;
            var cam = room.view.roomCamera;
            if (At(16)) Snap("entry");
            if (At(49)) Snap("charge");
            if (At(76)) Snap("leap");
            if (At(119)) Snap("ride");
            if (At(208)) Snap("arrival");
            if (At(268)) Snap("fall");
            if (At(305)) Snap("retry");
            if (At(482)) Snap("again");
            if (At(518)) Snap("tap");
            if (At(631)) Snap("high");
            if (At(716)) Snap("reverse");
            if (At(708)) reverseX = feet.x;
            if (At(724)) reverseDistance = reverseX - feet.x;

            if (At(16) || At(50) || At(108) || At(208) || At(268) || At(305) || At(396) || At(482))
                Debug.Log($"[Sample] marker={now:F1} p={feet:F3} on={m.StandingOn} charge={m.Charge:F3} dish=({d.center.x:F3}, {d.max.y:F3}) try={room.Attempts}");
            if (At(36)) Require(Mathf.Abs(feet.x+6.9f)<.01f && m.StandingOn==Support.Left, "spawn");
            if (At(50)) Require(m.Charge >= .999f, "charge");
            if (During(16,100) || During(316,380))
            {
                Margin(cam, d.min.x, d.max.y);
                Margin(cam, d.max.x, d.max.y);
            }
            if (During(110,196) || During(396,468))
            {
                Margin(cam, room.right.bounds.min.x, room.right.bounds.max.y);
                Margin(cam, room.view.beaconLight.transform.position.x, room.right.bounds.max.y);
            }
            if (During(110,123))
            {
                Require(m.StandingOn == Support.Dish, "ride");
                if (At(110)) { offset = feet.x - d.center.x; previousDish = d.center.x; }
                var dx = d.center.x - previousDish;
                int trend = dx > 0 ? 1 : dx < 0 ? -1 : 0;
                if (sign != 0 && trend != 0 && sign != trend) turns++;
                if (trend != 0) sign = trend;
                previousDish = d.center.x;
                slip = Mathf.Max(slip, Mathf.Abs(feet.x - d.center.x - offset));
                gap = Mathf.Max(gap, Mathf.Abs(feet.y - d.max.y));
                // Sprite pivot sits on the grass. Bounds include the two decorative eyes above it.
                drawnGap = Mathf.Max(drawnGap, Mathf.Abs(room.view.actor.Foot.y - platform.position.y));
            }
            if (At(208)) Require(m.Arrived && m.StandingOn==Support.Right, "arrival");
            if (During(240,287)) lowestFeet = Mathf.Min(lowestFeet, cam.WorldToViewportPoint(feet).y);
            if (During(288,312))
                Require(room.Attempts==3 && m.StandingOn==Support.Left && !m.Arrived && m.Charge==0 && Mathf.Abs(feet.x+6.9f)<.01f, "stale input");
            if (At(294))
            {
                Require(room.WaitingForRelease, "missing release hint");
                Snap("held");
            }
            if (At(305)) Require(!room.WaitingForRelease, "release hint stuck");
            if (At(396)) Require(m.StandingOn == Support.Dish, "dish after retry");
            if (At(482)) Require(m.Arrived && m.StandingOn==Support.Right, "arrival after retry");
            if (During(500,540)) low = Mathf.Max(low, feet.y);
            if (During(560,608)) Require(m.StandingOn==Support.Left, "automatic launch");
            if (During(608,666)) high = Mathf.Max(high, feet.y);
            if (At(682) || At(752)) runStart = feet.x;
            if (At(700)) speed = (feet.x - runStart)/.3f;
            if (During(700,742)) movingHigh = Mathf.Max(movingHigh, feet.y);
            if (previous >= 708 && previous < 724)
                Require(feet.x <= oldX + .00001f && m.StandingOn == Support.Air, "air reversal");
            if (previous >= 724 && previous < 740) Require(Mathf.Abs(feet.x-oldX)<.00001f, "air braking");
            oldX = feet.x;
            if (At(770)) freeSpeed = (feet.x - runStart)/.3f;
            if (At(782))
            {
                Require(reverseDistance > 1.55f, "slow reversal");
                Require(m.StandingOn == Support.Air && m.VerticalSpeed > 0 && feet.y > .3f, "same-update tap");
                Debug.Log($"[T01] reverseDistance={reverseDistance:F4} sameUpdateTap=True");
                Debug.Log($"[T01] tap={low:F4} stand={high:F4} run={movingHigh:F4} speed={freeSpeed:F4} chargeSpeed={speed:F4}");
                Debug.Log($"[T01] turns={turns} slip={slip:F8} gap={gap:F8} visualGap={drawnGap:F6} landingMargin={minimumMargin:F3} fallMargin={lowestFeet:F3}");
                Require(low>.73f && low<.9f && high>2.55f && Mathf.Abs(high-movingHigh)<.01f, "heights");
                Require(Mathf.Abs(speed-freeSpeed)<.21f && Mathf.Abs(speed-PorchMotor.Speed)<.21f, "speed");
                Require(turns>=4 && slip<.0001f && gap<.0001f && drawnGap<.01f, "platform drift");
                Require(minimumMargin>.035f && lowestFeet>.08f, "framing");
                End(true, "T01 including second crossing after fall");
            }
        }

        void Margin(Camera cam, float x, float y)
        {
            var v = cam.WorldToViewportPoint(new Vector3(x, y, 0));
            minimumMargin = Mathf.Min(minimumMargin, Mathf.Min(v.x, 1-v.x), Mathf.Min(v.y, 1-v.y));
        }

        void End(bool passed, string name)
        {
            enabled = false;
            Debug.Log($"[Check] {(passed ? "PASS" : "FAIL")} {name} on frame {frame} in {Time.realtimeSinceStartupAsDouble-start:F2}s");
            Application.Quit(passed ? 0 : 2);
        }
    }
}
