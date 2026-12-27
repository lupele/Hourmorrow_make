using UnityEngine;

namespace Hourmorrow.Porch
{
    public enum Support { Air, Left, Dish, Right, Terrace, Summit }
    public enum Takeoff { Ground, Double, Wall }

    public readonly struct ClimbLayout
    {
        public readonly Bounds Terrace, Wall, Summit;
        public readonly float GripTop;
        public bool Enabled => Wall.size.y > 0;
        public ClimbLayout(Bounds terrace, Bounds wall, Bounds summit, float gripTop)
        {
            Terrace = terrace;
            Wall = wall;
            Summit = summit;
            GripTop = Mathf.Clamp(gripTop, wall.min.y, wall.max.y);
        }
    }

    /// <summary>Foot-centred, fixed-step motion against the two routes' axis-aligned 2D surfaces.</summary>
    public sealed class PorchMotor
    {
        public const int TicksPerSecond = 120;
        public const double StepTime = 1.0 / TicksPerSecond;
        public const float Speed = 6.6f;
        public const float ChargeSeconds = .25f;
        public const float SlideSpeed = 2.35f;
        public const float CornerWidthFraction = .10f;
        const int FullTicks = (int)(ChargeSeconds * TicksPerSecond);
        const int GraceTicks = 12;
        const int ChargedGraceTicks = 18;
        const int BufferTicks = 14;
        const int KickTicks = 18;
        const float Dt = (float)StepTime;
        const float Gravity = 31f;
        const float TapSpeed = 7f;
        const float FullSpeed = 12.7f;
        const float AirSpeed = 11.1f;
        const float KickSpeed = 12.65f;
        const float Skin = .0001f;

        public Vector2 Feet { get; private set; }
        public float VerticalSpeed { get; private set; }
        public Support StandingOn { get; private set; }
        public int Facing { get; private set; }
        public float Charge => Mathf.Max(0, hold) / (float)FullTicks;
        public bool Arrived { get; private set; }
        public bool CanDouble { get; private set; }
        public bool Grippy { get; set; } = true;
        public bool CornerAssist { get; set; } = true;
        public bool ApexAssist { get; set; } = true;
        public bool Sliding { get; private set; }
        public bool Climbing => layout.Enabled;
        public int DoubleCount { get; private set; }
        public int WallCount { get; private set; }
        public int GroundCount { get; private set; }
        public int Corrections { get; private set; }
        public float CornerReach => halfFoot * 2 * CornerWidthFraction;
        public Support LastSupport { get; private set; }
        public bool LeavingWall { get; private set; }
        public Vector2 EchoOrigin { get; private set; }
        public Vector2 KickContact { get; private set; }
        public bool OnVine => Climbing && Grippy && StandingOn == Support.Air &&
            Feet.x >= layout.Wall.min.x - halfFoot - Skin && Feet.y + height * .5f < layout.GripTop - Skin &&
            Feet.y >= layout.Wall.min.y - Skin;

        readonly Vector2 spawn;
        readonly float halfFoot, height;
        readonly Bounds left, right;
        readonly ClimbLayout layout;
        float dishOffset;
        int grace, hold, buffered, kick;
        bool bufferedRelease;

        public PorchMotor(BoxCollider2D hero, BoxCollider2D start, BoxCollider2D finish,
            ClimbLayout course = default)
        {
            left = start.bounds;
            right = finish.bounds;
            halfFoot = hero.bounds.extents.x;
            height = hero.bounds.size.y;
            spawn = new Vector2(hero.bounds.center.x, left.max.y);
            layout = course;
            Reset();
        }

        public void Reset()
        {
            Feet = spawn;
            LastSupport = StandingOn = Support.Left;
            Facing = 1;
            VerticalSpeed = dishOffset = 0;
            grace = GraceTicks;
            kick = DoubleCount = GroundCount = WallCount = Corrections = 0;
            Arrived = Sliding = LeavingWall = false;
            CanDouble = true;
            CancelJump();
        }

        public void CancelJump()
        {
            if (hold >= 0 && StandingOn == Support.Air) grace = Mathf.Max(0, grace - (ChargedGraceTicks - GraceTicks));
            hold = -1;
            buffered = 0;
            bufferedRelease = false;
        }

        void Launch(Takeoff kind, float speed)
        {
            VerticalSpeed = speed;
            CancelJump();
            grace = 0;
            StandingOn = Support.Air;
            switch (kind)
            {
                case Takeoff.Double:
                    EchoOrigin = Feet;
                    DoubleCount++;
                    CanDouble = false;
                    break;
                case Takeoff.Wall:
                    KickContact = new Vector2(layout.Wall.min.x, Feet.y + height * .17f);
                    WallCount++;
                    LeavingWall = true;
                    CanDouble = true;
                    kick = KickTicks;
                    break;
                default:
                    GroundCount++;
                    break;
            }
        }

        void Jump(int direction, bool press, bool release)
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
            if (grace > 0)
            {
                // A fresh press in the short grace window is a tap. Only an existing
                // ground charge carries into the longer release window.
                if (StandingOn == Support.Air && press && hold < 0)
                {
                    Launch(Takeoff.Ground, TapSpeed);
                    return;
                }
                if (press) hold = 0;
                if (hold >= 0 && release)
                {
                    var amount = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.33f, 1f, Charge));
                    Launch(Takeoff.Ground, Mathf.Lerp(TapSpeed, FullSpeed, amount));
                }
                else
                {
                    if (hold >= 0 && hold < FullTicks) hold++;
                    if (StandingOn != Support.Air && hold >= 0) grace = ChargedGraceTicks;
                    if (StandingOn == Support.Air && --grace == 0) hold = -1;
                }
                return;
            }

            // A single press can take exactly one path. Only an exhausted jump queues for landing.
            // Running into the wall early should not steal the planned upward jump.
            if (press && OnVine && (!CanDouble || VerticalSpeed <= 0 || direction <= 0))
                Launch(Takeoff.Wall, KickSpeed);
            else if (press && CanDouble) Launch(Takeoff.Double, AirSpeed);
            else
            {
                if (press && VerticalSpeed < 0)
                {
                    buffered = BufferTicks;
                    bufferedRelease = false;
                }
                else if (buffered > 0) --buffered;
                if (buffered > 0) bufferedRelease |= release;
            }
        }

        public void Tick(int direction, bool press, bool release, Bounds dish, float dishRise)
        {
            var riding = StandingOn == Support.Dish;
            var p = riding ? new Vector2(dish.center.x + dishOffset, dish.max.y) : Feet;
            Jump(direction, press, release);
            if (kick > 0)
            {
                // Committing to the outgoing direction immediately returns full steering control.
                if (direction < 0) kick = 0;
                else { direction = -1; --kick; }
            }
            if (direction != 0) Facing = direction;
            var x = Mathf.Clamp(p.x + direction * Speed * Dt, -10.35f, 10.35f);
            if (p.y < left.max.y - Skin) x = Mathf.Max(x, left.max.x + halfFoot);
            var bank = Climbing ? layout.Terrace : right;
            if (p.y < bank.max.y - Skin) x = Mathf.Min(x, bank.min.x - halfFoot);
            if (Climbing) x = Mathf.Min(x, layout.Wall.min.x - halfFoot);

            var gravity = Climbing && ApexAssist && VerticalSpeed <= 0 && VerticalSpeed > -2
                && StandingOn == Support.Air ? Gravity * .6f : Gravity;
            Sliding = OnVine && direction > 0 && VerticalSpeed <= 0;
            var nextSpeed = VerticalSpeed - gravity * Dt;
            if (Sliding)
            {
                VerticalSpeed = Mathf.Max(-SlideSpeed, VerticalSpeed);
                nextSpeed = Mathf.Max(-SlideSpeed, nextSpeed);
            }
            var y = p.y + (VerticalSpeed + nextSpeed) * .5f * Dt;
            VerticalSpeed = nextSpeed;

            if (Climbing) ResolveSlab(p, ref x, ref y);
            StandingOn = Support.Air;
            if (VerticalSpeed <= 0)
            {
                Land(left, Support.Left, p.y, x, ref y);
                Land(bank, Climbing ? Support.Terrace : Support.Right, p.y, x, ref y);
                if (Climbing) Land(layout.Summit, Support.Summit, p.y, x, ref y);
                else Land(dish, Support.Dish, riding ? p.y : p.y + dishRise, x, ref y);
            }
            Feet = new Vector2(x, y);
            if (StandingOn != Support.Air)
            {
                LastSupport = StandingOn;
                LeavingWall = false;
                CanDouble = true;
                Sliding = false;
                kick = 0;
            }
            if (StandingOn == Support.Dish && (!riding || direction != 0)) dishOffset = x - dish.center.x;
            if (Climbing) Arrived = StandingOn == Support.Summit;
            else if (StandingOn == Support.Right) Arrived = true;
        }

        // The summit has a solid soffit. A small head overlap can clear either outside corner.
        void ResolveSlab(Vector2 p, ref float x, ref float y)
        {
            var slab = layout.Summit;
            float l = slab.min.x - halfFoot, r = slab.max.x + halfFoot;
            if (x <= l + Skin || x >= r - Skin || p.y >= slab.max.y - Skin) return;
            float ceiling = slab.min.y - height;
            if (p.y > ceiling + Skin)
            {
                x = p.x < slab.center.x ? l : r;
                return;
            }
            if (y <= ceiling) return;
            float edge = x < slab.center.x ? l : r;
            if (CornerAssist && Mathf.Abs(x - edge) <= CornerReach + Skin)
            {
                x = edge;
                Corrections++;
                return;
            }
            y = ceiling;
            VerticalSpeed = 0;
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
