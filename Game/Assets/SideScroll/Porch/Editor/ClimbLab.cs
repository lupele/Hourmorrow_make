using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hourmorrow.Porch.Editor
{
    /// <summary>Tick-level T02 replays using the actual authored colliders, without moving any scene object.</summary>
    public static class ClimbLab
    {
        sealed class Trial
        {
            public readonly PorchMotor motor;
            public Trial(PorchRoom room, bool assist = true)
            {
                motor = new PorchMotor(room.hero, room.left, room.right, room.route.Layout) { ApexAssist = assist };
            }

            public void Step(int dir = 0, bool down = false, bool up = false) =>
                motor.Tick(dir, down, up, default, 0);

            public void Wait(int ticks, int dir = 0)
            {
                for (int i = 0; i < ticks; ++i) Step(dir);
            }

            public void Charge(int ticks = 30, int direction = 0)
            {
                Step(direction, true);
                Wait(ticks - 1, direction);
            }

            public void Cross()
            {
                Charge(36, 1);
                Step(1, up: true);
                Wait(43, 1);
                Step(1, true, true);
                Wait(65, 1);
                Wait(54);
                Require(motor.StandingOn == Support.Terrace && motor.CanDouble, "terrace landing");
            }

            public void ToWall()
            {
                Charge();
                Step(1, up: true);
                Wait(41, 1);
                Step(1, true, true);
                Wait(71, 1);
            }

            public bool Finish(int delay, int borrow)
            {
                Wait(delay, 1);
                if (!motor.OnVine) return false;
                Step(-1, true, true);
                Wait(borrow - 1, -1);
                Step(-1, true, true);
                Wait(139 - borrow, -1);
                Wait(55);
                return motor.Arrived && motor.StandingOn == Support.Summit;
            }
        }

        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("Climb replay failed: " + message);
        }

        [MenuItem("Hourmorrow/Test bell ascent in open room")]
        public static void Run() => Debug.Log(Measure());

        public static string Measure()
        {
            var scene = SceneManager.GetActiveScene();
            Require(scene.path == Boot.Porch && !EditorApplication.isPlaying, "open MirrorPorch in Edit mode");
            var room = UnityEngine.Object.FindAnyObjectByType<PorchRoom>();
            var log = new List<string> { $"scene={scene.path} stepsPerSecond={PorchMotor.TicksPerSecond}" };
            var layout = room.route.Layout;
            Require(layout.GripTop > layout.Terrace.max.y && layout.GripTop < layout.Wall.max.y &&
                Mathf.Abs(layout.Wall.min.y - layout.Terrace.max.y) < .001f, "wall bounds");
            Require(Mathf.Abs(room.route.pier.transform.TransformPoint(room.route.vines.bounds.max).y - layout.GripTop) < .02f,
                "painted vine height does not match the authored grip height");
            log.Add($"terrace={layout.Terrace.max.y:F3} gripEnd={layout.GripTop:F3} wallEnd={layout.Wall.max.y:F3} summit={layout.Summit.max.y:F3}");
            Edges(room, log);
            Borrow(room, log);
            Buffer(room, log);
            Walls(room, log);
            Assists(room, log);
            log.Add("PASS T02");
            return string.Join("\n", log);
        }

        static void Edges(PorchRoom room, List<string> log)
        {
            foreach (bool charged in new[] { false, true })
            {
                int window = charged ? 18 : 12;
                for (int delay = 1; delay <= window + 1; delay++)
                {
                    var t = new Trial(room);
                    var m = t.motor;
                    if (charged) t.Charge();
                    for (int i = 0; i < 100 && m.StandingOn == Support.Left; ++i) t.Step(1);
                    Require(m.StandingOn == Support.Air && m.GroundCount == 0, "stepped off");
                    t.Wait(delay - 1, 1);
                    t.Step(1, !charged, charged);
                    bool first = delay <= window;
                    Require((m.GroundCount == 1) == first, $"edge charged={charged} tick={delay}");
                    if (first)
                    {
                        Require(m.CanDouble && m.VerticalSpeed > (charged ? 12 : 6), "lost jump in grace");
                        t.Step(1, up: true);
                        t.Step(1, true);
                        Require(!m.CanDouble && m.DoubleCount == 1 && m.VerticalSpeed > 10, "no follow-up");
                    }
                    else Require(charged ? m.VerticalSpeed < 0 && m.CanDouble : m.DoubleCount == 1 && !m.CanDouble, "late input");
                }
                log.Add($"edge charged={charged} firstJumpTicks=1..{window} lastMs={window * 1000 * PorchMotor.StepTime:F2} secondAvailable=True lateTick={window+1} lateResult={(charged ? "fall" : "airJump")}");
            }
        }

        static void Borrow(PorchRoom room, List<string> log)
        {
            float first = -1;
            foreach (int delay in new[] { 16, 68 })
            foreach (bool held in new[] { false, true })
            {
                var t = new Trial(room);
                var m = t.motor;
                t.Charge();
                t.Step(up: true);
                t.Wait(delay - 1);
                var start = m.Feet;
                float before = m.VerticalSpeed;
                t.Step(down: true, up: !held);
                float speed = m.VerticalSpeed;
                Require(!m.CanDouble && speed > 10 && m.EchoOrigin == start && m.DoubleCount == 1, "second press");
                float peak = m.Feet.y;
                for (int i = 1; i < 60; i++)
                {
                    t.Step(up: held && i == 45);
                    peak = Mathf.Max(peak, m.Feet.y);
                }
                float rise = peak - start.y;
                if (first < 0) first = rise;
                Require(Mathf.Abs(first - rise) < .0001f, "variable air height");
                t.Step(down: true, up: true);
                Require(m.DoubleCount == 1 && !m.CanDouble && m.VerticalSpeed < 0, "third jump");
                log.Add($"borrow beforeVy={before:F3} held={held} firstStepVy={speed:F3} rise={rise:F4} third=False");
            }
        }

        static void Buffer(PorchRoom room, List<string> log)
        {
            var probe = new Trial(room);
            probe.Step(down: true, up: true);
            probe.Step(down: true, up: true);
            int land = 2;
            for (; land < 150 && probe.motor.StandingOn == Support.Air; ++land) probe.Step();
            Require(probe.motor.StandingOn == Support.Left, "landing probe");
            for (int until = 1; until <= 20; ++until)
            {
                var t = new Trial(room);
                for (int i = 1; i <= land; ++i)
                {
                    var press = i <= 2 || i == land - until + 1;
                    t.Step(0, press, press);
                }
                Require(t.motor.StandingOn == Support.Left && t.motor.CanDouble, "landing refresh");
                t.Step();
                Require((t.motor.VerticalSpeed > 0) == (until <= 14), $"buffer tick {until}");
                t.Wait(140);
                Require(t.motor.GroundCount == (until <= 14 ? 2 : 1) && t.motor.DoubleCount == 1 &&
                        t.motor.StandingOn == Support.Left, "duplicate buffered jump");
            }
            log.Add("buffer testedTicks=1..20 executeOnce=1..14 (116.67ms) expired=15..20 (125ms+) doublePriority=True");
            var held = new Trial(room);
            held.Step(down: true, up: true);
            held.Step(down: true, up: true);
            held.Wait(land - 8);
            held.Step(down: true);
            held.Wait(35);
            Require(held.motor.Charge == 1 && held.motor.StandingOn == Support.Left, "buffer hold");
            held.Step(up: true);
            held.Wait(138);
            Require(held.motor.GroundCount == 2 && held.motor.StandingOn == Support.Left, "hold fired twice");
            log.Add("bufferHeldThroughLanding=chargeThenSingleRelease");
        }

        static void Walls(PorchRoom room, List<string> log)
        {
            var t = new Trial(room);
            t.Cross();
            t.ToWall();
            var m = t.motor;
            Require(m.OnVine && m.Sliding && !m.CanDouble && m.WallCount == 0, "free wall refill");
            float vy = m.VerticalSpeed;
            t.Step(1, true, true);
            Require(m.CanDouble && m.WallCount == 1 && m.DoubleCount == 2 && m.VerticalSpeed > 12 &&
                    m.Facing == -1 && !m.OnVine, "kick while pressing toward wall");
            t.Wait(20, -1);
            t.Step(-1, true, true);
            Require(m.DoubleCount == 3 && !m.CanDouble, "kick did not grant a jump");
            m.Reset();
            Require(!m.Sliding && m.CanDouble && !m.Arrived && !m.LeavingWall && m.WallCount == 0, "reset wall state");

            t.Cross();
            t.ToWall();
            m.Grippy = false;
            t.Wait(10, 1);
            t.Step(1, true, true);
            Require(!m.OnVine && !m.Sliding && !m.CanDouble && m.WallCount == 0 && m.VerticalSpeed < vy, "material change");
            log.Add($"wall slideVy={vy:F3} clingRefill=False kickRefill=True changedToGlassVy={m.VerticalSpeed:F3} glassKick=False");
            m.Grippy = true;
            t.Step(1);
            Require(m.Sliding && !m.CanDouble, "switch back to vine");
            t.Step(-1);
            Require(!m.Sliding && !m.CanDouble, "leave vine");
            t.Step(1);
            t.Step(1);
            Require(m.Sliding && !m.CanDouble, "repeated contact");
            t.Wait(300, 1);
            Require(m.StandingOn == Support.Terrace && m.CanDouble && !m.Sliding, "slide to floor");

            foreach (bool vine in new[] { false, true })
            {
                var near = new Trial(room);
                near.motor.Grippy = vine;
                near.Cross();
                near.Wait(78, 1);
                near.ToWall();
                Require(near.motor.DoubleCount == 2 && near.motor.WallCount == 0 &&
                        near.motor.Sliding == vine && !near.motor.CanDouble, "launch at foot of wall");
                if (vine) Require(near.Finish(12, 44), "summit from foot of wall");
            }
            log.Add("recontactRefill=False floorRefill=True launchAtWall=True summitFromWallBase=True");

            var upper = new Trial(room);
            upper.Cross();
            upper.ToWall();
            upper.Step(1, true, true);
            upper.Wait(37, 1);
            var high = upper.motor;
            Require(high.Feet.y > room.route.Layout.GripTop && !high.OnVine && high.CanDouble, "glazed upper wall");
            upper.Step(1, true, true);
            Require(!high.CanDouble && high.WallCount == 1 && high.DoubleCount == 3, "false kick above vine");
            log.Add("upperGlassKick=False upperAirJump=True");
        }

        static void Assists(PorchRoom room, List<string> log)
        {
            foreach (bool enabled in new[] { false, true })
            {
                foreach (int toLeft in new[] { 11, 12, 18 })
                {
                    var t = new Trial(room);
                    t.Cross();
                    t.Wait(toLeft, -1);
                    var m = t.motor;
                    m.CornerAssist = enabled;
                    float start = m.Feet.x;
                    float overlap = room.route.Layout.Summit.max.x + room.hero.bounds.extents.x - start;
                    t.Charge();
                    t.Step(up: true);
                    t.Wait(43);
                    t.Step(down: true, up: true);
                    float peak = m.Feet.y;
                    for (int i = 0; i < 65; i++)
                    {
                        t.Step();
                        peak = Mathf.Max(peak, m.Feet.y);
                    }
                    bool clear = enabled && overlap <= m.CornerReach && overlap > 0;
                    Require(m.Corrections == (clear ? 1 : 0) && (peak > 7.3f) == clear, "corner clearance");
                    log.Add($"corner on={enabled} limit={m.CornerReach:F3} overlap={overlap:F3} shift={m.Feet.x - start:F3} peak={peak:F3} corrections={m.Corrections}");
                }

                var jump = new Trial(room, enabled);
                jump.Charge();
                jump.Step(up: true);
                int flight = 1, near = 0;
                float top = 0;
                while (flight < 180 && jump.motor.StandingOn == Support.Air)
                {
                    jump.Step();
                    ++flight;
                    top = Mathf.Max(top, jump.motor.Feet.y);
                    if (jump.motor.Feet.y > 2.50f) near++;
                }
                Require(jump.motor.StandingOn == Support.Left && Mathf.Abs(top - 2.60f) < .01f, "apex");
                log.Add($"apex on={enabled} fullPeak={top:F4} nearPeakMs={near * PorchMotor.StepTime * 1000:F1} flightMs={flight * PorchMotor.StepTime * 1000:F1}");

                int wins = 0, attempts = 0;
                for (int wait = 0; wait <= 120; wait += 3)
                for (int borrow = 10; borrow <= 96; borrow += 2)
                {
                    var t = new Trial(room, enabled);
                    t.Cross();
                    t.ToWall();
                    bool won = t.Finish(wait, borrow);
                    if (wait == 12 && borrow == 44) Require(won, "recommended route");
                    if (won) ++wins;
                    ++attempts;
                }
                log.Add($"kickTimingGrid apex={enabled} waitTicks=0..120/3 borrowTicks=10..96/2 summit={wins}/{attempts}");
            }
        }
    }
}
