using UnityEngine;

namespace Hourmorrow.Porch
{
    // Every renderer is a direct child of Pose. Only the parent body owns a collider.
    [DisallowMultipleComponent]
    public sealed class KeeperActor : MonoBehaviour
    {
        public KeeperSheet art;
        public SpriteRenderer hood, cloak, lining, core, ring, glow;
        public SpriteRenderer[] calves, shoes;
        public readonly KeeperGait Gait = new KeeperGait();
        public HoodFrame Head { get; private set; }
        public ClothFrame Cloth { get; private set; }
        public int Facing { get; private set; }
        public bool Landing => landed < .175f;
        public bool Pivoting => turned < .105f;
        public Vector3 Foot => Gait.Grounded ? shoes[Gait.Plant].transform.position : transform.position;
        public SpriteRenderer[] Ink => new[] { ring, calves[0], shoes[0], calves[1], shoes[1],
                                              lining, cloak, hood, core };
        public HemFrame Hem { get; private set; }

        float landed, turned, launch, ringX, fallSpeed, impact, running;
        int oldFacing;
        bool onGround;
        const float Step = (float)PorchMotor.StepTime;

        public void Tick(PorchMotor m, Bounds surface, bool snap)
        {
            var facing = m.Sliding ? -1 : m.Facing;
            bool grounded = m.StandingOn != Support.Air;
            if (snap)
            {
                onGround = grounded;
                landed = turned = launch = 1;
                oldFacing = Facing = facing;
                ringX = -.253f * facing;
                fallSpeed = impact = running = 0;
            }
            else
            {
                landed += Step;
                turned += Step;
                launch += Step;
                if (!onGround && grounded)
                {
                    landed = 0;
                    impact = Mathf.Lerp(.073f, .152f, Mathf.InverseLerp(3, 15, fallSpeed));
                }
                if (!grounded && (onGround || m.VerticalSpeed > -fallSpeed + 4))
                {
                    landed = 1;
                    launch = 0;
                }
                if (Facing != facing)
                {
                    oldFacing = Facing;
                    Facing = facing;
                    turned = 0;
                }
            }
            fallSpeed = -m.VerticalSpeed;
            onGround = grounded;
            Gait.Tick(m, surface, snap);
            running = Mathf.MoveTowards(running, Gait.Running ? 1 : 0, Step * 12);
            ringX = Mathf.MoveTowards(ringX, -.253f * Facing, Step * 2.8f);
        }

        public void Draw(PorchMotor m, float t)
        {
            float stepWave = Mathf.Sin(Gait.Phase * Mathf.PI);
            float sweep = (Gait.Serial % 2 == 0 ? 1 : -1) * Mathf.Cos(Gait.Phase * Mathf.PI);
            float stride = onGround ? running : 0;
            float dip = impact * Mathf.SmoothStep(.52f, 1, landed / .04f)
                        * (1 - Mathf.SmoothStep(0, 1, (landed - .045f) / .13f));
            float contraction = m.Charge * Mathf.Lerp(.135f, .046f, running) + dip;
            float breath = .014f * Mathf.Sin(3.4f * t);
            float lift = .041f * stepWave * stride + breath * (1 - stride);
            // The skirt absorbs the rest of a hard landing. Leave the eyes above the collar on 4:3.
            float collarY = Mathf.Max(.91f, .997f + lift - contraction);
            float lean = m.Sliding ? .218f : .086f + .085f * running + .045f * m.Charge + .028f * sweep * stride;
            var neck = new Vector2(lean * Facing, collarY);
            ChooseDrawings(m);

            int clothDirection = turned < .05f ? oldFacing : Facing;
            float flutter = 2.35f * Mathf.Sin(3.75f * t) + (4.7f * sweep - 2) * stride;
            if (m.Sliding) flutter = -10;
            var collar = neck;
            if (Cloth == ClothFrame.Pivot) collar.x = m.Sliding ? -.176f : 0;
            else if (clothDirection != Facing) collar.x = .079f * oldFacing;
            if (Cloth == ClothFrame.Float) collar.x -= .051f * Facing;
            var clothScale = Cloth == ClothFrame.Leap ? .211f : .247f;
            if (Gait.Running && !Landing) clothScale = .248f;
            if (m.Sliding) clothScale = .184f;
            DrawHem(m, collarY, contraction, sweep * stride);
            DrawFoot(0, m.Sliding);
            DrawFoot(1, m.Sliding);
            Paint(cloak, art.mantles[(int)Cloth], collar, flutter * clothDirection, clothScale, clothDirection);
            float nod = (-5 + 2 * sweep) * stride - 6 * m.Charge - dip * 29 + Mathf.Sin(t * 2.3f) * 1.5f;
            var chin = neck + Vector2.up * .022f;
            if (Head == HoodFrame.LookUp) chin.x += .047f * Facing;
            else if (Head == HoodFrame.Forward) chin.x += .081f * Facing;
            else if (Head == HoodFrame.Profile) chin.x += .061f * Facing;
            if (Head == HoodFrame.Front) chin.x = .026f * Facing;
            float hoodScale = Head == HoodFrame.Forward ? .166f : Head == HoodFrame.LookDown ? .161f : .154f;
            Paint(hood, art.hoods[(int)Head], chin, nod * Facing, hoodScale, Facing);

            // A separate hourglass follows the clasp. Its stem swings clear of the hem.
            float swing = 5 * Mathf.Sin(2.4f * t) - 13 * running - 11 * sweep * stride - 9 * m.Charge;
            swing += !onGround ? Mathf.Clamp(-m.VerticalSpeed * 1.9f, -22, 20) : 0;
            var tilt = Quaternion.Euler(0, 0, swing * Facing);
            Vector2 chest = (Vector3)collar + tilt * new Vector3(0, -.158f);
            Paint(core, art.core, chest, swing * Facing, .071f, Facing);
            Paint(ring, art.ring, new Vector2(ringX, collarY + .383f - .051f * stepWave * stride + .028f * Mathf.Sin(t * 2.7f)),
                (6 * Mathf.Sin(t * 1.4f) + 10 * sweep * stride - 66 * m.Charge) * Facing, .172f, Facing);
            if (ring.gameObject.activeSelf != m.CanDouble) ring.gameObject.SetActive(m.CanDouble);
            glow.transform.localPosition = chest;
            glow.color = new Color(1, .933f, .67f, .13f + .67f * m.Charge);
            glow.transform.localScale = Vector3.one * (.10f + .185f * m.Charge);
        }

        void DrawHem(PorchMotor m, float collarY, float contraction, float swing)
        {
            // The short inner folds hide the knees even when the embroidered train flies up.
            float lift = .221f, tail = 0, width = .627f;
            if (!onGround)
            {
                bool falling = m.VerticalSpeed < -1.4f;
                Hem = falling ? HemFrame.Bell : HemFrame.Sweep;
                lift = Mathf.Lerp(.206f, .278f, Mathf.InverseLerp(-8, 8, m.VerticalSpeed));
                tail = falling ? -.038f : -.13f;
                width = falling ? .80f : .715f;
            }
            else if (landed < .125f || m.Charge > .34f && !Gait.Running)
            {
                Hem = HemFrame.Flare;
                lift = .211f - .475f * contraction;
                width = .70f + contraction;
                tail = -.047f;
            }
            else if (Gait.Running)
            {
                Hem = HemFrame.Sweep;
                lift = .176f + .026f * Mathf.Sin(Gait.Phase * Mathf.PI);
                width = .765f + swing * .032f;
                tail = .038f - swing * .021f;
            }
            else Hem = HemFrame.Still;

            var hem = art.hems[(int)Hem];
            var tr = lining.transform;
            if (lining.sprite != hem) lining.sprite = hem;
            float x = m.Sliding ? -.172f : tail * Facing;
            if (m.Sliding) width = .589f;
            if (onGround && !Gait.Running) x += Mathf.Clamp(Gait.Sole(Gait.Plant).x, -.25f, .25f) * .12f;
            tr.localPosition = new Vector3(x, lift);
            tr.localScale = new Vector3(Facing * width / hem.bounds.size.x,
                (collarY - lift) / hem.bounds.max.y, 1);
        }

        void DrawFoot(int i, bool sliding)
        {
            var sole = Gait.Sole(i);
            var shoe = shoes[i];
            var boot = Head == HoodFrame.Front ? art.frontShoe : art.sideShoe;
            Paint(shoe, boot, sole, Gait.Angle(i), .0365f, Facing);
            // Only a tapered shin and a small dark toe show below the inner hem.
            var ankle = sole + (Vector2)(shoe.transform.localRotation * Vector3.up * .046f);
            float tucked = onGround ? .47f : .28f;
            float offset = sliding ? -.14f : (i == 0 ? -.027f : .027f);
            var knee = new Vector2(sole.x * tucked + offset, .409f + sole.y * .52f);
            var axis = ankle - knee;
            float angle = Mathf.Atan2(axis.x, -axis.y) * Mathf.Rad2Deg;
            var calf = calves[i].transform;
            calf.SetLocalPositionAndRotation((knee + ankle) * .5f, Quaternion.Euler(0, 0, angle));
            calf.localScale = new Vector3(.072f, (axis.magnitude + .04f) / 5.48f, 1);
        }

        void ChooseDrawings(PorchMotor m)
        {
            if (turned < .033f && onGround) Head = HoodFrame.Front;
            else if (turned < .105f || m.Sliding) Head = HoodFrame.Profile;
            else if (landed < .092f || (m.Charge > .68f && !Gait.Running)) Head = HoodFrame.LookDown;
            else if (!onGround && m.VerticalSpeed > 3) Head = HoodFrame.LookUp;
            else if (Gait.Running || (!onGround && m.VerticalSpeed < -6)) Head = HoodFrame.Forward;
            else Head = HoodFrame.Watch;

            if (m.Sliding) Cloth = ClothFrame.Pivot;
            else if (turned < .05f) Cloth = ClothFrame.Rest;
            else if (turned < .105f) Cloth = ClothFrame.Pivot;
            else if (!onGround)
            {
                if (m.VerticalSpeed < -1.4f) Cloth = ClothFrame.Float;
                else if (launch < .167f) Cloth = ClothFrame.Leap;
                else Cloth = m.VerticalSpeed > 5 ? ClothFrame.Drive : ClothFrame.Stream;
            }
            else if (landed < .042f) Cloth = ClothFrame.Float;
            else if (landed < .125f) Cloth = ClothFrame.Impact;
            else if (Gait.Running)
                Cloth = (Gait.Serial % 2 == 0, Gait.Phase < .5f) switch
                {
                    (true, true) => ClothFrame.Drive,
                    (false, true) => ClothFrame.Lift,
                    _ => ClothFrame.Stream
                };
            else if (m.Charge > .22f || running > .19f || Landing) Cloth = ClothFrame.Gather;
            else Cloth = ClothFrame.Rest;
        }

        static void Paint(SpriteRenderer sprite, Sprite drawing, Vector2 position, float angle, float scale, int flip)
        {
            if (sprite.sprite != drawing) sprite.sprite = drawing;
            var tr = sprite.transform;
            tr.SetLocalPositionAndRotation(position, Quaternion.Euler(0, 0, angle));
            tr.localScale = new Vector3(scale * flip, scale, 1);
        }
    }
}
