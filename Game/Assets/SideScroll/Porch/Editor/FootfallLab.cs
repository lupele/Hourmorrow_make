using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hourmorrow.Porch.Editor
{
    /// <summary>Inspect source pixels and replay a whole pan cycle without changing the open room.</summary>
    public static class FootfallLab
    {
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException("Footfall test failed: " + message);
        }

        [MenuItem("Hourmorrow/Test foot contacts in open room")]
        public static void Run() => Debug.Log(Measure());

        // Compare the image to its pivot, independent of the runtime transform checks.
        static int BottomError(Sprite shoe)
        {
            var file = AssetDatabase.GetAssetPath(shoe.texture);
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Require(image.LoadImage(File.ReadAllBytes(file)), "read " + file);
                var box = shoe.rect;
                int x = Mathf.RoundToInt(box.x + shoe.pivot.x);
                int y = Mathf.RoundToInt(box.y + shoe.pivot.y);
                for (int row = (int)box.y; row < box.yMax; row++)
                    if (image.GetPixel(x, row).a >= .5f) return row - y;
                throw new InvalidOperationException("No opaque sole at the horizontal pivot");
            }
            finally { UnityEngine.Object.DestroyImmediate(image); }
        }

        public static string Measure()
        {
            var scene = SceneManager.GetActiveScene();
            Require(!EditorApplication.isPlaying && scene.path == Boot.Porch, "open the porch in Edit mode");
            var room = UnityEngine.Object.FindAnyObjectByType<PorchRoom>();
            var actor = room.view.actor;
            var side = BottomError(actor.art.sideShoe);
            var front = BottomError(actor.art.frontShoe);
            Require(side == 0 && front == 0, "shoe pivot");
            Require(!actor.GetComponentInChildren<Collider2D>(true) && !actor.GetComponentInChildren<Rigidbody2D>(true)
                && room.hero.GetComponentsInChildren<Collider2D>(true).Length == 1, "body ownership");
            int phases = Mathf.RoundToInt(room.period * PorchMotor.TicksPerSecond);
            int samples = 0, steps = 0, rides = 0;
            float maxSlip = 0, gap = 0, reach = 0;
            var rest = room.dish.bounds;
            for (int phase = 0; phase < phases; ++phase)
            {
                var m = new PorchMotor(room.hero, room.left, room.right);
                var gait = new KeeperGait();
                var pan = rest;
                pan.center = rest.center + (Vector3)room.Excursion(phase * PorchMotor.StepTime);
                gait.Tick(m, room.left.bounds, true);
                int serial = -1;
                float x = 0;
                for (int i = 0; i < 240 + phases; ++i)
                {
                    float oldY = pan.max.y;
                    pan.center = rest.center + (Vector3)room.Excursion((phase + i + 1) * PorchMotor.StepTime);
                    int dir = i >= 16 && i < 141 ? 1 : 0;
                    // Reverse with each foot forward and stop mid-step on the moving pan.
                    if (i >= 160 && i < 212)
                    {
                        int n = (i - 160) % 26;
                        dir = n < 6 ? 1 : n < 18 ? -1 : n < 24 ? 1 : 0;
                    }
                    m.Tick(dir, i == 0, i == 48, pan, pan.max.y - oldY);
                    var support = m.StandingOn == Support.Dish ? pan : room.Surface(m.StandingOn);
                    gait.Tick(m, support, false);
                    if (i >= 150) Require(m.StandingOn == Support.Dish, "missed pan at " + phase);
                    if (!gait.Grounded)
                    {
                        Require(m.StandingOn == Support.Air, "lost support");
                        continue;
                    }
                    var shoe = gait.Sole(gait.Plant);
                    float offset = m.Feet.x + shoe.x - support.center.x;
                    Require(Mathf.Abs(offset) <= support.extents.x && gait.Angle(gait.Plant) == 0, "edge");
                    reach = Mathf.Max(reach, Mathf.Abs(shoe.x));
                    gap = Mathf.Max(gap, Mathf.Abs(m.Feet.y + shoe.y - support.max.y));
                    if (serial == gait.Serial)
                    {
                        ++samples;
                        maxSlip = Mathf.Max(maxSlip, Mathf.Abs(offset - x));
                    }
                    else
                    {
                        ++steps;
                        serial = gait.Serial;
                        x = offset;
                    }
                }
                ++rides;
            }
            Require(maxSlip < .0001f && gap < .0001f && reach < .33f, "plant or reach");
            return FormattableString.Invariant($"PASS T05 phases={rides}/{phases} plants={steps} pairs={samples} maxSlip={maxSlip:F7} gap={gap:F7} reach={reach:F4} sideSolePx={side} frontSolePx={front}");
        }
    }
}
