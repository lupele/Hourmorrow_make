using UnityEngine;

namespace Hourmorrow.Porch
{
    public enum Support { Air, Left, Dish, Right }

    /// <summary>Foot-centred kinematic movement against the room's axis-aligned 2D boxes.</summary>
    public sealed class PorchMotor
    {
        public const int TicksPerSecond = 120;
        public const double StepTime = 1.0 / TicksPerSecond;
        public const float Speed = 6.6f;
        public const float ChargeSeconds = .25f;
        const int FullTicks = (int)(ChargeSeconds * TicksPerSecond);
        const int GraceTicks = 12;   // 100 ms following the last supported tick.
        const int BufferTicks = 14;  // About 117 ms. No charging until the feet touch.
        const float Dt = (float)StepTime;
        const float Gravity = 31f;
        const float TapSpeed = 7f;
        const float FullSpeed = 12.7f;
        const float Skin = .0001f;

        public Vector2 Feet { get; private set; }
        public float VerticalSpeed { get; private set; }
        public Support StandingOn { get; private set; }
        public int Facing { get; private set; }
        public float Charge => Mathf.Max(0, hold) / (float)FullTicks;
        public bool Arrived { get; private set; }

        readonly Vector2 spawn;
        readonly float halfFoot;
        readonly Bounds left, right;
        float dishOffset;
        int grace, hold, buffered;
        bool bufferedRelease;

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
            VerticalSpeed = dishOffset = 0;
            grace = GraceTicks;
            Arrived = false;
            CancelJump();
        }

        public void CancelJump()
        {
            hold = -1;
            buffered = 0;
            bufferedRelease = false;
        }

        void Jump(bool press, bool release)
        {
            if (StandingOn != Support.Air)
            {
                grace = GraceTicks;
                if (buffered > 0)
                {
                    press = true;
                    release |= bufferedRelease;
                    buffered = 0;
                }
            }

            if (grace == 0)
            {
                hold = -1;
                if (press && VerticalSpeed < 0)
                {
                    buffered = BufferTicks;
                    bufferedRelease = false;
                }
                if (buffered > 0)
                {
                    bufferedRelease |= release;
                    --buffered;
                }
                return;
            }

            if (press) hold = 0;
            if (hold >= 0 && release)
            {
                // A tap has a stable height. A longer hold blends smoothly into the full arc.
                var amount = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.33f, 1f, Charge));
                VerticalSpeed = Mathf.Lerp(TapSpeed, FullSpeed, amount);
                CancelJump();
                grace = 0;
                StandingOn = Support.Air;
            }
            else
            {
                if (hold >= 0 && hold < FullTicks) hold++;
                if (StandingOn == Support.Air) grace--;
            }
        }

        public void Tick(int direction, bool press, bool release, Bounds dish, float dishRise)
        {
            if (direction != 0) Facing = direction;
            bool riding = StandingOn == Support.Dish;
            // Refer to the current support coordinate, never integrate accumulated platform error.
            var p = riding ? new Vector2(dish.center.x + dishOffset, dish.max.y) : Feet;
            Jump(press, release);
            var x = Mathf.Clamp(p.x + direction * Speed * Dt, -10.35f, 10.35f);
            if (p.y < left.max.y - Skin) x = Mathf.Max(x, left.max.x + halfFoot);
            if (p.y < right.max.y - Skin) x = Mathf.Min(x, right.min.x - halfFoot);
            var y = p.y + (VerticalSpeed - .5f * Gravity * Dt) * Dt;
            VerticalSpeed -= Gravity * Dt;

            StandingOn = Support.Air;
            if (VerticalSpeed <= 0)
            {
                Land(left, Support.Left, p.y, x, ref y);
                Land(right, Support.Right, p.y, x, ref y);
                Land(dish, Support.Dish, riding ? p.y : p.y + dishRise, x, ref y);
            }
            Feet = new Vector2(x, y);
            if (StandingOn == Support.Dish && (!riding || direction != 0)) dishOffset = x - dish.center.x;
            if (StandingOn == Support.Right) Arrived = true;
        }

        // Relative downward sweep against the top face. A chain has no box and cannot block.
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
