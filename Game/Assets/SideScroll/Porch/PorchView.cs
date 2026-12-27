using UnityEngine;

namespace Hourmorrow.Porch
{
    public sealed class PorchView : MonoBehaviour
    {
        public Camera roomCamera;
        public SpriteRenderer valley, glow, beaconLight, shadow;
        public Transform pose, bootA, bootB, hood, cloak, ring;
        public PorchAutumn autumn;
        public PorchCaptions captions;
        float gait, look, impact, trail;
        bool wasAirborne, arrived;
        Vector2 focus;
        GoldEcho echo;
        public Vector3 GoalPosition { get; private set; }

        public void Draw(PorchRoom room, int dir, bool snap)
        {
            var m = room.Motor;
            echo ??= new GoldEcho(this, room.route.echoMaterial);
            var feet = m.Feet;
            var onGround = m.StandingOn != Support.Air;
            bool landing = wasAirborne && onGround && !snap;
            bool reached = !arrived && m.Arrived;
            var t = Time.time;
            if (snap) gait = impact = trail = 0;
            if (landing) impact = 1;
            impact = Mathf.MoveTowards(impact, 0, Time.deltaTime * 7);
            var running = onGround && dir != 0;
            if (running) gait += Time.deltaTime * 21;
            var stride = running ? Mathf.Sin(gait) : 0;
            var crouch = m.Charge * (running ? .066f : .115f);
            var bob = (running ? Mathf.Abs(stride) * .043f : Mathf.Sin(t * 3) * .014f) - crouch - impact * .081f;
            pose.localScale = new Vector3(m.Sliding ? -1 : m.Facing, 1, 1);
            if (onGround)
            {
                // The foot moving forward lifts. Its partner stays on the walking plane.
                var lift = running ? Mathf.Cos(gait) * .098f : 0;
                Shoe(bootA, -.072f, -stride * 32, Mathf.Max(0, -lift));
                Shoe(bootB, .072f, stride * 32, Mathf.Max(0, lift));
            }
            else if (m.Sliding)
            {
                Shoe(bootA, -.072f, -21, .07f);
                Shoe(bootB, .072f, 7, .19f);
            }
            else
            {
                var rise = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-10, 8, m.VerticalSpeed));
                var reach = dir == 0 ? .48f : 1;
                Shoe(bootA, -.072f, (-12 - 25 * rise) * reach, .055f + .044f * rise);
                Shoe(bootB, .072f, (-6 + 23 * rise) * reach, .13f * rise);
            }
            float lean = running ? .07f : .013f * m.Charge;
            var neck = new Vector3(m.Sliding ? .115f : lean + .01f, .976f + bob);
            hood.localPosition = neck + new Vector3(.022f, .016f);
            hood.localRotation = Quaternion.Euler(0, 0, (running ? -6 : 0) - 8 * m.Charge + Mathf.Clamp(m.VerticalSpeed, -5, 4));
            cloak.localPosition = neck;
            var target = m.Sliding ? 21 : onGround ? (running ? -14 : -2) : -13 + Mathf.Clamp(m.VerticalSpeed * .81f, -10, 9);
            trail = Mathf.Lerp(trail, target, 1 - Mathf.Exp(-20 * Time.deltaTime));
            cloak.localRotation = Quaternion.Euler(0, 0, trail + 1.6f * Mathf.Sin(t * 4));
            ring.localPosition = neck + new Vector3(-.21f - lean, .356f + .034f * Mathf.Sin(2.7f * t));
            ring.localRotation = Quaternion.Euler(0, 0, 5 * Mathf.Sin(t * 1.4f) - 66 * m.Charge);
            ring.gameObject.SetActive(m.CanDouble);
            glow.transform.position = cloak.TransformPoint(.51f, -.94f, 0);
            glow.color = new Color(1, 1, 1, .12f + .76f * m.Charge);
            glow.transform.localScale = Vector3.one * (.11f + .23f * m.Charge);
            shadow.enabled = onGround;
            if (onGround) shadow.transform.position = new Vector3(feet.x, feet.y + .006f);

            arrived = m.Arrived;
            var beacon = m.Climbing ? room.route.bellGlow : beaconLight;
            GoalPosition = beacon.transform.position;
            beacon.color = new Color(1, 1, 1, (arrived ? .81f : .32f) + .055f * Mathf.Sin(t * 3));
            beacon.transform.localScale = Vector3.one * (arrived ? 1.24f : .66f);
            Frame(feet, dir, snap, m.Climbing);
            echo.Draw(m, snap);
            autumn.Draw(this, m, landing, reached, snap);
            captions.Observe(room, reached, snap);
            wasAirborne = !onGround;
        }

        static void Shoe(Transform boot, float x, float angle, float lift)
        {
            var radians = angle * Mathf.Deg2Rad;
            var ankle = Mathf.Sin(radians);
            var sole = .23f * Mathf.Cos(radians) + Mathf.Abs(ankle) * (angle >= 0 ? .044f : .067f);
            boot.localPosition = new Vector3(x + .205f * ankle, sole + lift);
            boot.localRotation = Quaternion.Euler(0, 0, angle);
        }

        void Frame(Vector2 feet, int direction, bool snap, bool climb)
        {
            var screen = Mathf.Max(1, Screen.width) / (float)Mathf.Max(1, Screen.height);
            var w = Mathf.Clamp(screen, 4f / 3f, 2.1f);
            var widthRatio = Mathf.Min(1, w / screen);
            var heightRatio = Mathf.Min(1, screen / w);
            roomCamera.rect = new Rect((1 - widthRatio) * .5f, (1 - heightRatio) * .5f, widthRatio, heightRatio);
            var height = roomCamera.orthographicSize = Mathf.Max(5.85f, 8.55f / w);
            var width = height * w;

            // A narrow screen needs more tracking. Remain steady for a full ride of the pan.
            var track = Mathf.Lerp(.37f, .14f, Mathf.InverseLerp(8.55f, 10.4f, width));
            var tx = .54f + Mathf.Sign(feet.x) * Mathf.Max(0, Mathf.Abs(feet.x) - .95f) * track;
            look = snap ? 0 : Mathf.MoveTowards(look, direction * .56f, 3.8f * Time.deltaTime);
            var falling = feet.y < -.08f;
            var ty = 2.13f + Mathf.Clamp((feet.y - .8f) * .12f, 0, .37f);
            if (falling) ty -= Mathf.Min(3.7f, .55f - feet.y * .71f);
            if (climb && !falling)
            {
                tx = Mathf.Clamp(feet.x * .22f, -2, .63f);
                ty = Mathf.Min(1.68f, 7.50f - height) + feet.y * .94f;
            }
            var target = new Vector2(tx + look, ty);
            var follow = falling ? 13f : 8f;
            focus = snap ? target : Vector2.Lerp(focus, target, 1 - Mathf.Exp(-follow * Time.deltaTime));
            // Fit the painted banks even after a window resize, and keep the keeper in view at both limits.
            focus.x = Mathf.Clamp(focus.x, Mathf.Max(-17.55f + width, feet.x + 1.3f - width),
                Mathf.Min((climb ? 13.75f : 13.38f) - width, feet.x - 1.3f + width));
            focus.y = Mathf.Clamp(focus.y, height - 6.08f, (climb ? 20.4f : 9.09f) - height);
            roomCamera.transform.position = new Vector3(focus.x, focus.y, -10);
            // Leave the broken dial a clear patch of sky to the left of the moving chains.
            var yParallax = climb ? Mathf.Clamp((focus.y - 2f) * .135f, -.1f, 1.45f) : focus.y * .1f - .19f;
            valley.transform.position = new Vector3(focus.x * .88f + (climb ? 3.65f : -.99f), focus.y - yParallax);
            var bounds = valley.sprite.bounds.size;
            var scale = Mathf.Max((width + .58f) * 2 / bounds.x, (height + (climb ? 1.48f : .42f)) * 2 / bounds.y);
            var padding = climb ? 4.1f : 1.6f;
            valley.transform.localScale = new Vector3(Mathf.Max(scale, (width + padding) * 2 / bounds.x), scale, 1);
        }
    }
}
