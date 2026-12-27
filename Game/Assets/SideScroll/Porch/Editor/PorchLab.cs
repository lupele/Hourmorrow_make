using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hourmorrow.Porch.Editor
{
    /// <summary>Replay against the open room's authored colliders without mutating the scene.</summary>
    public static class PorchLab
    {
        sealed class Trial
        {
            public readonly PorchMotor motor;
            public Bounds dish;
            readonly PorchRoom room;
            readonly Bounds rest;
            int step;

            public Trial(PorchRoom room, int phase = 0)
            {
                this.room = room;
                motor = new PorchMotor(room.hero, room.left, room.right);
                dish = rest = room.dish.bounds;
                step = phase;
                dish.center = rest.center + (Vector3)room.Excursion(step * PorchMotor.StepTime);
            }

            public void Key(int direction = 0, bool down = false, bool up = false)
            {
                var oldY = dish.max.y;
                dish.center = rest.center + (Vector3)room.Excursion(++step * PorchMotor.StepTime);
                motor.Tick(direction, down, up, dish, dish.max.y - oldY);
            }

            public void Hold(int ticks, int direction = 0)
            {
                for (int i = 0; i < ticks; i++) Key(direction, i == 0);
            }

            public float Leap(int direction)
            {
                Key(direction, up: true);
                float peak = motor.Feet.y;
                for (int n = 0; n < 160 && motor.StandingOn == Support.Air; n++)
                {
                    Key(direction);
                    peak = Mathf.Max(peak, motor.Feet.y);
                }
                return peak;
            }
        }

        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException("Porch test failed: " + message);
        }

        [MenuItem("Hourmorrow/Test porch movement in open room")]
        public static void Run() => Debug.Log(Measure());

        public static string Measure()
        {
            var scene = SceneManager.GetActiveScene();
            Require(!EditorApplication.isPlaying && scene.path == Boot.Porch, "Open MirrorPorch in Edit mode");
            var room = UnityEngine.Object.FindAnyObjectByType<PorchRoom>();
            var result = new List<string>();
            var tap = new Trial(room);
            tap.Hold(6);
            var low = tap.Leap(0);
            var stand = new Trial(room);
            stand.Hold(30);
            var high = stand.Leap(0);
            var prolonged = new Trial(room);
            prolonged.Hold(360);
            Require(prolonged.motor.StandingOn == Support.Left, "auto-launched during a long hold");
            var capped = prolonged.Leap(0);
            var run = new Trial(room);
            var plain = new Trial(room);
            var start = run.motor.Feet.x;
            run.Hold(30, 1);
            for (int i = 0; i < 30; ++i) plain.Key(1);
            var baseSpeed = (plain.motor.Feet.x - start) * 4;
            var runSpeed = (run.motor.Feet.x - start) * 4;
            var runningHigh = run.Leap(1);
            Require(low > .5f && high - low > 1 && Mathf.Abs(capped-high)<.001f && Mathf.Abs(runningHigh-high)<.001f, "height");
            Require(Mathf.Abs(baseSpeed-runSpeed)<.001f && baseSpeed > 6, "slow charge");
            result.Add($"tap50={low:F4} full250={high:F4} held3000={capped:F4} movingFull={runningHigh:F4}");
            result.Add($"free={baseSpeed:F4} charging={runSpeed:F4} units/s");

            var turn = new Trial(room);
            turn.Hold(30);
            turn.Key(1, up: true);
            float before = turn.motor.Feet.x;
            turn.Key(-1);
            float delta = turn.motor.Feet.x - before;
            Require(delta < 0 && turn.motor.VerticalSpeed > 0, "reverse");
            before = turn.motor.Feet.x;
            turn.Key();
            Require(Mathf.Abs(turn.motor.Feet.x - before)<.00001f, "braking");
            result.Add($"firstReverseStep={delta:F4} stopStep={turn.motor.Feet.x - before:F4}");

            foreach (int delay in new[] { 8, 15 })
            {
                var edge = new Trial(room);
                edge.Hold(30);
                for (int i = 0; i < 100 && edge.motor.StandingOn == Support.Left; ++i) edge.Key(1);
                for (int i = 1; i < delay; ++i) edge.Key(1);
                edge.Key(1, up: true);
                bool jumped = edge.motor.VerticalSpeed > 0;
                Require(jumped == (delay == 8), "edge release");
                result.Add($"afterEdge={delay * PorchMotor.StepTime * 1000:F1}ms jumped={jumped}");
            }

            int phases = Mathf.RoundToInt(room.period * PorchMotor.TicksPerSecond);
            for (int wait = 24; wait <= 60; wait += 3)
            {
                int rides = 0, wins = 0;
                for (int phase = 0; phase < phases; phase++)
                {
                    var trial = new Trial(room, phase);
                    trial.Hold(wait, 1);
                    trial.Leap(1);
                    if (trial.motor.StandingOn != Support.Dish) continue;
                    rides++;
                    trial.Hold(42);
                    trial.Leap(1);
                    if (trial.motor.StandingOn == Support.Right) wins++;
                }
                result.Add($"release={wait * PorchMotor.StepTime:F3}s ride={rides}/{phases} right={wins}/{phases}");
                if (wait == 36) Require(rides == phases && wins == phases, "beginner crossing");
            }

            var rider = new Trial(room);
            rider.Hold(36, 1);
            rider.Leap(1);
            var offset = rider.motor.Feet.x - rider.dish.center.x;
            float slip = 0, gap = 0;
            for (int i = 0; i < phases*10; ++i)
            {
                rider.Key();
                Require(rider.motor.StandingOn == Support.Dish, "lost moving support");
                slip = Mathf.Max(slip, Mathf.Abs(rider.motor.Feet.x - rider.dish.center.x - offset));
                gap = Mathf.Max(gap, Mathf.Abs(rider.motor.Feet.y - rider.dish.max.y));
            }
            Require(slip < .00001f && gap < .00001f, "foot drift");
            result.Add($"rideSteps={phases*10} maxSlip={slip:F8} maxGap={gap:F8}");
            return string.Join("\n", result);
        }
    }
}
