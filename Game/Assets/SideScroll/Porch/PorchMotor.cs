using UnityEngine;

namespace Hourmorrow.Porch
{
    public enum Support { Air, Left, Dish, Right }

    /// <summary>One horizontal speed. Coordinates use the middle of the soles.</summary>
    public sealed class PorchMotor
    {
        public const float StepTime = 1f / 60f;
        public const float Speed = 6.6f;
        public const float ChargeSeconds = .25f;
        const float Gravity = 31f;
        const float TapSpeed = 7f;
        const float FullSpeed = 12.7f;
        const float Skin = .0001f;

        public Vector2 Feet { get; private set; }
        public float VerticalSpeed { get; private set; }
        public Support StandingOn { get; private set; }
        public int Facing { get; private set; }
        public float Charge { get; private set; }
        public bool Arrived { get; private set; }

        readonly Vector2 spawn;
        readonly float halfFoot;
        readonly Bounds left, right;
        float grace;
        bool charging;

        public PorchMotor(BoxCollider2D hero, BoxCollider2D start, BoxCollider2D finish)
        {
            left = start.bounds;
            right = finish.bounds;
            halfFoot = hero.bounds.extents.x;
            spawn = new Vector2(hero.bounds.center.x, left.max.y);
            Reset();
        }

        public void Reset()
        {
            Feet = spawn;
            StandingOn = Support.Left;
            Facing = 1;
            VerticalSpeed = Charge = grace = 0;
            charging = Arrived = false;
        }

        public void Tick(int direction, bool press, bool release, Bounds dish, Vector2 platformDelta)
        {
            if (direction != 0) Facing = direction;
            var p = Feet;
            if (StandingOn == Support.Dish) p += platformDelta;
            if (StandingOn != Support.Air) grace = .1f;
            else grace = Mathf.Max(0, grace - StepTime);

            if (grace <= 0)
            {
                charging = false;
                Charge = 0;
            }
            if (press && grace > 0) charging = true;
            if (charging && release)
            {
                var amount = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.22f, 1, Charge));
                VerticalSpeed = Mathf.Lerp(TapSpeed, FullSpeed, amount);
                charging = false;
                Charge = grace = 0;
                StandingOn = Support.Air;
            }
            if (charging) Charge = Mathf.Min(1, Charge + StepTime / ChargeSeconds);

            var x = Mathf.Clamp(p.x + direction * Speed * StepTime, -10.35f, 10.35f);
            if (p.y < left.max.y - Skin) x = Mathf.Max(x, left.max.x + halfFoot);
            if (p.y < right.max.y - Skin) x = Mathf.Min(x, right.min.x - halfFoot);
            var y = p.y + (VerticalSpeed - .5f * Gravity * StepTime) * StepTime;
            VerticalSpeed -= Gravity * StepTime;

            // Sweep the feet relative to each top face. The dish is passable from below.
            var wasRiding = StandingOn == Support.Dish;
            StandingOn = Support.Air;
            if (VerticalSpeed <= 0)
            {
                Land(left, Support.Left, p.y, x, ref y);
                Land(right, Support.Right, p.y, x, ref y);
                Land(dish, Support.Dish, wasRiding ? p.y : p.y + platformDelta.y, x, ref y);
            }
            Feet = new Vector2(x, y);
            if (StandingOn == Support.Right) Arrived = true;
        }

        void Land(Bounds surface, Support kind, float oldY, float x, ref float y)
        {
            var top = surface.max.y;
            if (oldY < top - Skin || y > top + Skin) return;
            if (x + halfFoot <= surface.min.x + Skin || x - halfFoot >= surface.max.x - Skin) return;
            StandingOn = kind;
            y = top;
            VerticalSpeed = 0;
        }
    }
}
