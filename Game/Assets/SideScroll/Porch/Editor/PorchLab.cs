using System;
using System.Collections.Generic;
using System.Linq;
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
            CheckRoom(scene, room, result);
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

            var quick = new Trial(room);
            quick.Key(down: true, up: true);
            Require(quick.motor.VerticalSpeed > 0 && quick.motor.StandingOn == Support.Air, "same-tick tap");
            float previousSpeed = quick.motor.VerticalSpeed;
            quick.Key(down: true, up: true);
            Require(quick.motor.VerticalSpeed > previousSpeed && !quick.motor.CanDouble, "instant second jump");
            previousSpeed = quick.motor.VerticalSpeed;
            quick.Key(down: true, up: true);
            Require(quick.motor.VerticalSpeed < previousSpeed && quick.motor.DoubleCount == 1, "third jump");
            result.Add("sameTickTap=True secondJump=True thirdJump=False");

            // A descending tap can survive the last few ticks, never a whole fall.
            foreach (int beforeLanding in new[] { 6, 18 })
            {
                var buffered = new Trial(room);
                buffered.Key(down: true, up: true);
                buffered.Key(down: true, up: true);
                int landingTick = 2;
                while (buffered.motor.StandingOn == Support.Air && landingTick < 120)
                {
                    buffered.Key();
                    ++landingTick;
                }
                Require(buffered.motor.StandingOn == Support.Left, "tap landing");
                buffered = new Trial(room);
                for (int i = 1; i <= landingTick + 1; i++)
                {
                    bool tapNow = i <= 2 || i == landingTick - beforeLanding;
                    buffered.Key(down: tapNow, up: tapNow);
                }
                bool jumped = buffered.motor.VerticalSpeed > 0;
                Require(jumped == (beforeLanding == 6), "pre-landing tap");
                for(int k=0;k<140;k++) buffered.Key();
                Require(buffered.motor.GroundCount == (jumped ? 2 : 1) && buffered.motor.StandingOn == Support.Left, "repeated buffer");
                result.Add($"beforeLanding={beforeLanding * PorchMotor.StepTime * 1000:F1}ms jumped={jumped}");
            }

            foreach (int delay in new[] { 8, 18, 19 })
            {
                var edge = new Trial(room);
                edge.Hold(30);
                for (int i = 0; i < 100 && edge.motor.StandingOn == Support.Left; ++i) edge.Key(1);
                for (int i = 1; i < delay; ++i) edge.Key(1);
                edge.Key(1, up: true);
                bool jumped = edge.motor.VerticalSpeed > 0;
                Require(jumped == (delay <= 18) && edge.motor.CanDouble, "edge release");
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
            rider.Key(1, down: true);
            rider.motor.Reset();
            rider.Key(up: true);
            Require(rider.motor.Feet == new Vector2(start, room.left.bounds.max.y) &&
                    rider.motor.Charge == 0 && rider.motor.VerticalSpeed == 0 &&
                    rider.motor.StandingOn == Support.Left && !rider.motor.Arrived, "release after retry");
            result.Add("heldJumpClearedOnRetry=True");
            return string.Join("\n", result);
        }

        static void CheckRoom(Scene scene, PorchRoom room, List<string> report)
        {
            var components = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true)).ToArray();
            Require(components.All(c => c != null), "missing component");
            var renderers = components.OfType<Renderer>().ToArray();
            Require(renderers.All(r => r is SpriteRenderer sprite && sprite.sprite), "non-sprite or missing sprite");
            Require(!components.Any(c => c is Collider || c is Rigidbody || c is MeshFilter || c is Light ||
                                          c is Joint || c is ParticleSystem || c is CharacterController || c is Terrain),
                "3D object in side-scrolling room");
            var boxes = components.OfType<Collider2D>().ToArray();
            var bodies = components.OfType<Rigidbody2D>().ToArray();
            Require(boxes.Length == 7 && new[] { room.hero, room.left, room.right, room.dish,
                    room.route.wall, room.route.terrace, room.route.summit }.All(b => boxes.Contains(b)),
                "ground, plate, player or decorative chains");
            Require(bodies.Length == 2 && bodies.All(b => b.bodyType == RigidbodyType2D.Kinematic), "kinematic bodies");
            Require(components.OfType<Camera>().Single() == room.view.roomCamera && room.view.roomCamera.orthographic,
                "room camera");
            var paths = AssetDatabase.GetDependencies(scene.path, true);
            Require(!paths.Any(p => p.StartsWith("Assets/Temple/", StringComparison.OrdinalIgnoreCase) ||
                    AssetImporter.GetAtPath(p) is ModelImporter), "temple or model dependency");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            Require(scenes.FirstOrDefault() == Boot.Entry && scenes.Contains(Boot.Porch), "boot registration");
            var art = room.view.autumn;
            Require(art && art.leaves.Length > 0 && art.leaves.All(l => l) && art.star && art.shrub && art.bough &&
                    room.view.captions && room.view.captions.wash, "unassigned room art");
            report.Add($"scene={scene.path} bootFirst=True orthographic=True sprites={renderers.Length} boxes2D={boxes.Length} kinematic2D={bodies.Length}");
            report.Add("missingComponents=0 nonSpriteRenderers=0 physics3D=0 models=0 templeDependencies=0");
        }
    }
}
