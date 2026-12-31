using UnityEngine;

namespace Hourmorrow.Porch
{
    // A planted foot keeps one platform-local coordinate. Only the other foot swings.
    public sealed class KeeperGait
    {
        const float Reach = .306f;
        const float Stance = .081f;
        const float EdgeInset = .023f;
        const float TickLength = (float)PorchMotor.StepTime;
        public bool Grounded => Plant >= 0;
        public bool Running => travel != 0;
        public int Plant { get; private set; } = -1;
        public int Serial { get; private set; }
        public float Phase { get; private set; }
        public Vector2 Sole(int index) => soles[index];
        public float Angle(int index) => pitch[index];

        readonly Vector2[] soles = new Vector2[2];
        readonly float[] pitch = new float[2];
        Support standing;
        float last, anchor, stepStart, stepLength, settle, goal;
        Vector2 lifted;
        int travel;

        public void Tick(PorchMotor m, Bounds surface, bool snap)
        {
            if (snap) Serial = 0;
            if (m.StandingOn == Support.Air)
            {
                standing = Support.Air;
                travel = 0;
                Phase = 0;
                Plant = -1;
                AirPose(m);
                return;
            }

            float x = m.Feet.x - surface.center.x;
            float edge = surface.extents.x - EdgeInset;
            float Bound(float target) => Mathf.Clamp(target, -edge, edge);
            if (snap || standing != m.StandingOn)
            {
                standing = m.StandingOn;
                float mid = Mathf.Clamp(x, -edge + Stance, edge - Stance);
                Set(0, mid - Stance - x, 0, 0);
                Set(1, mid + Stance - x, 0, 0);
                Plant = m.Facing < 0 ? 0 : 1;
                anchor = x + soles[Plant].x;
                ++Serial;
                travel = 0;
                settle = Phase = 0;
                last = x;
                return;
            }

            float dx = x - last;
            int direction = Mathf.Abs(dx) < .00001f ? 0 : dx > 0 ? 1 : -1;
            int free = 1 - Plant;
            if (travel != direction)
            {
                travel = direction;
                if (travel == 0)
                {
                    // Lose stride over two short steps, never translating the planted foot.
                    settle = TickLength;
                    goal = Bound(x + (anchor <= x ? Stance : -Stance)) - x;
                    lifted = soles[free];
                    Phase = 0;
                }
                else
                {
                    if (settle == 0 && soles[free].y == 0 && (soles[free].x - soles[Plant].x) * travel > 0)
                    {
                        Plant = free;
                        free = 1 - Plant;
                        ++Serial;
                        anchor = last + soles[Plant].x;
                    }
                    stepStart = last;
                    stepLength = Mathf.Max(PorchMotor.Speed * TickLength, Reach + (anchor - stepStart) * travel);
                    lifted = soles[free];
                    settle = 0;
                }
            }

            if (Running)
            {
                if ((x - stepStart) * travel >= stepLength)
                {
                    stepStart += stepLength * travel;
                    lifted = new Vector2(anchor - stepStart, 0);
                    stepLength = 2 * Reach;
                    anchor = Bound(stepStart + travel * Reach);
                    Plant = free;
                    free = 1 - Plant;
                    ++Serial;
                }
                float u = Phase = Mathf.Clamp01((x - stepStart) * travel / stepLength);
                float forward = Bound(stepStart + travel * (stepLength + Reach)) - stepStart - travel * stepLength;
                float swing = Mathf.SmoothStep(lifted.x, forward, u);
                float arc = Mathf.Sin(Mathf.PI * u);
                Set(free, Mathf.Clamp(swing, -Reach, Reach), lifted.y * (1 - u) + .116f * arc,
                    travel * arc * Mathf.Lerp(-29, 16, u));
            }
            else if (settle > 0)
            {
                float u = Mathf.Min(1, settle * 15);
                Set(free, Mathf.SmoothStep(lifted.x, goal, u),
                    lifted.y * (1 - u) + .038f * Mathf.Sin(u * Mathf.PI), 0);
                settle += TickLength;
                if (u >= 1)
                {
                    settle = 0;
                    if (Mathf.Abs(anchor - x) > .142f && Mathf.Abs(goal) < .125f)
                    {
                        lifted = soles[Plant];
                        Plant = free;
                        ++Serial;
                        anchor = x + goal;
                        goal = Bound(x + (goal > 0 ? -Stance : Stance)) - x;
                        settle = TickLength;
                    }
                }
            }
            Set(Plant, anchor - x, 0, 0);
            last = x;
        }

        void AirPose(PorchMotor m)
        {
            if (m.Sliding)
            {
                Set(0, .105f, .16f, 37);
                Set(1, .004f, .036f, 16);
                return;
            }
            float dir = m.Facing;
            float rise = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-8f, 9f, m.VerticalSpeed));
            int front = m.VerticalSpeed > 0 && !m.CanDouble ? 0 : 1;
            Set(front, dir * Mathf.Lerp(.122f, .074f, rise), .012f + .184f * rise, dir * (5 - 19 * rise));
            Set(1 - front, dir * Mathf.Lerp(-.124f, -.224f, rise), .061f + .028f * rise, -dir * (17 + 22 * rise));
        }

        void Set(int index, float x, float y, float angle)
        {
            soles[index] = new Vector2(x, Mathf.Max(y, 0));
            pitch[index] = angle;
        }
    }
}
