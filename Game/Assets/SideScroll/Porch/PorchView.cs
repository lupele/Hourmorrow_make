using UnityEngine;

namespace Hourmorrow.Porch
{
    public sealed class PorchView : MonoBehaviour
    {
        public Camera roomCamera;
        public SpriteRenderer valley, beaconLight, shadow;
        public KeeperActor actor;
        public PorchAutumn autumn;
        public PorchCaptions captions;
        float look;
        bool wasAirborne, arrived;
        Vector2 focus;
        GoldEcho echo;
        public Vector3 GoalPosition { get; private set; }

        public void Draw(PorchRoom room, int dir, bool snap, float dt = 0)
        {
            var m = room.Motor;
            echo ??= new GoldEcho(this, room.route.echoMaterial);
            var feet = m.Feet;
            var onGround = m.StandingOn != Support.Air;
            bool landing = wasAirborne && onGround && !snap;
            bool reached = !arrived && m.Arrived;
            var t = room.Elapsed;
            actor.Draw(m, t);
            shadow.enabled = onGround;
            if (onGround) shadow.transform.position = actor.Foot + Vector3.up * .006f;

            arrived = m.Arrived;
            var beacon = m.Climbing ? room.route.bellGlow : beaconLight;
            GoalPosition = beacon.transform.position;
            beacon.color = new Color(1, 1, 1, (arrived ? .81f : .32f) + .055f * Mathf.Sin(t * 3));
            beacon.transform.localScale = Vector3.one * (arrived ? 1.24f : .66f);
            Frame(feet, dir, snap, m.Climbing, dt);
            echo.Draw(m, snap, dt);
            autumn.Draw(this, m, landing, reached, snap, t);
            captions.Observe(room, reached, snap);
            wasAirborne = !onGround;
        }

        void Frame(Vector2 feet, int direction, bool snap, bool climb, float dt)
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
            look = snap ? 0 : Mathf.MoveTowards(look, direction * .56f, 3.8f * dt);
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
            focus = snap ? target : Vector2.Lerp(focus, target, 1 - Mathf.Exp(-follow * dt));
            // Fit the painted banks even after a window resize, and keep the keeper in view at both limits.
            focus.x = Mathf.Clamp(focus.x, Mathf.Max(-17.55f + width, feet.x + 1.3f - width),
                Mathf.Min((climb ? 13.75f : 13.38f) - width, feet.x - 1.3f + width));
            focus.y = Mathf.Clamp(focus.y, height - 6.08f, (climb ? 20.4f : 9.09f) - height);
            roomCamera.transform.position = new Vector3(focus.x, focus.y, -10);
            // Keep the painted skyline in view with foreground-independent parallax.
            var yParallax = climb ? Mathf.Clamp((focus.y - 2f) * .135f, -.1f, 1.45f) : focus.y * .1f - .19f;
            valley.transform.position = new Vector3(focus.x * .88f + (climb ? .93f : -1.09f), focus.y - yParallax);
            var bounds = valley.sprite.bounds.size;
            var scale = Mathf.Max((width + .58f) * 2 / bounds.x, (height + (climb ? 1.48f : .42f)) * 2 / bounds.y);
            const float padding = 1.6f;
            valley.transform.localScale = new Vector3(Mathf.Max(scale, (width + padding) * 2 / bounds.x), scale, 1);
        }
    }
}
