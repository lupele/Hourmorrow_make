using UnityEngine;

namespace Hourmorrow.Porch
{
    public sealed class PorchView : MonoBehaviour
    {
        public Camera roomCamera;
        public SpriteRenderer valley, beaconLight, shadow;
        public KeeperActor actor;
        public PorchAutumn autumn;
        public PorchScenery scenery;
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
            echo.Draw(m, snap, dt);
            Refresh(room, dir, snap, dt, landing, reached);
            captions.Observe(room, reached, snap);
            wasAirborne = !onGround;
        }

        public void Refresh(PorchRoom room, int dir = 0, bool snap = false, float dt = 0,
            bool landing = false, bool reached = false)
        {
            var m = room.Motor;
            Frame(m.Feet, dir, snap, m.Climbing, dt);
            scenery.Draw(roomCamera, room.Elapsed);
            autumn.Draw(this, m, landing, reached, snap, room.Elapsed);
            if (!room.Magnified) return;
            // Inspect the same drawing, world, and contact at three times the play size.
            var c = roomCamera.transform;
            var center = new Vector3(m.Feet.x, m.Feet.y + .83f, -10);
            float half = roomCamera.orthographicSize;
            center.x = Mathf.Clamp(center.x, c.position.x - half * roomCamera.aspect * .66f,
                c.position.x + half * roomCamera.aspect * .66f);
            center.y = Mathf.Clamp(center.y, c.position.y - half * .66f, c.position.y + half * .66f);
            roomCamera.orthographicSize = half / 3;
            c.position = center;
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
            float bias = scenery.Night ? (climb ? 1.04f : -1.11f) : (climb ? .93f : -1.09f);
            if (scenery.Night) yParallax += climb ? .18f : .46f;
            if (scenery.Preview)
            {
                // Keep the upper skyline and the central gap visible across the wider studies.
                var size = valley.sprite.bounds.size;
                float fit = Mathf.Max((width + .33f) * 2 / size.x, (height + .38f) * 2 / size.y);
                float scroll = Mathf.Clamp((focus.y - 2) * .046f, -.14f, .46f);
                float down = (size.y * fit * .5f - height) * .8f + scroll;
                down = Mathf.Min(down, size.y * fit * .5f - height - .01f);
                valley.transform.position = new Vector3(focus.x * .94f, focus.y - down);
                valley.transform.localScale = new Vector3(fit, fit, 1);
                return;
            }
            valley.transform.position = new Vector3(focus.x * .88f + bias, focus.y - yParallax);
            var bounds = valley.sprite.bounds.size;
            float pad = Mathf.Abs(bias) + (climb ? .38f : .57f);
            float scale = Mathf.Max((width + pad) * 2 / bounds.x, (height + (climb ? 1.74f : .71f)) * 2 / bounds.y);
            valley.transform.localScale = new Vector3(scale, scale, 1);
        }
    }
}
