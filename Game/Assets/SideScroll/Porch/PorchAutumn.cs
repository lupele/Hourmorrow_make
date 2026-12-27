using UnityEngine;

namespace Hourmorrow.Porch
{
    /// <summary>All motion is on the drawing plane. No particle meshes, lights or colliders.</summary>
    public sealed class PorchAutumn : MonoBehaviour
    {
        public Sprite bough, shrub, star;
        public Sprite[] leaves;
        readonly SpriteRenderer[] drifting = new SpriteRenderer[19];
        readonly SpriteRenderer[] sparks = new SpriteRenderer[14];
        SpriteRenderer branch, thicket, glint;
        float landedAt, arrivedAt, fullAt;
        Vector2 contact;
        int seenKicks;
        bool full, wallBurst;

        SpriteRenderer Illustration(Sprite art, int order)
        {
            var image = new GameObject(art.name).AddComponent<SpriteRenderer>();
            image.transform.SetParent(transform, false);
            image.sprite = art;
            image.sortingOrder = order;
            return image;
        }

        void Awake()
        {
            branch = Illustration(bough, 20);
            thicket = Illustration(shrub, 21);
            glint = Illustration(star, 16);
            for (int i = 0; i < drifting.Length; ++i)
                drifting[i] = Illustration(leaves[i % leaves.Length], i % 4 == 1 ? 6 : -6);
            for (int i = 0; i < sparks.Length; ++i)
                sparks[i] = Illustration(star, 15);
        }

        static void Place(SpriteRenderer image, float x, float y, float width, float degrees, float opacity = 1)
        {
            var scale = width / image.sprite.bounds.size.x;
            image.transform.localScale = new Vector3(scale, scale, 1);
            image.transform.SetPositionAndRotation(new Vector3(x, y), Quaternion.Euler(0, 0, degrees));
            image.color = new Color(1, 1, 1, opacity);
        }

        public void Draw(PorchView view, PorchMotor motor, bool landed, bool reached, bool snap)
        {
            var t = Time.time;
            var cam = view.roomCamera;
            var eye = cam.transform.position;
            var h = cam.orthographicSize;
            var w = h * cam.aspect;
            var left = eye.x - w;
            var drift = Mathf.Clamp(eye.x * .38f, -.95f, 2);
            var top = Mathf.Max(eye.y, 2.13f) + h;
            Place(branch, left - 1.6f - drift, top + 1.43f, w * .99f, -.6f + Mathf.Sin(t * .48f) * .52f);
            Place(thicket, left - 1.55f - drift, eye.y - h - .22f, w * .51f, 0, .89f);

            for (int i = 0; i < drifting.Length; ++i)
            {
                float flow = .044f + .022f * Mathf.Repeat(i * .33f, 1);
                float age = Mathf.Repeat(i * .618034f + t * flow, 1);
                float a = i * 7.31f + t * (1.14f + i * .028f);
                float x = -11.9f + i * 1.33f + (age - .5f) * 3.2f + .63f * Mathf.Sin(a);
                float y = 9.1f - 15.5f * age + .22f * Mathf.Cos(a * 1.7f);
                if (motor.Climbing) y += (eye.y - 2) * .92f;
                var size = .14f + .14f * Mathf.Repeat(.731f * i, 1);
                var alpha = Mathf.Clamp01(15 * Mathf.Min(age, 1 - age)) * .92f;
                Place(drifting[i], x, y, size, -11 + 40 * Mathf.Cos(a), alpha);
            }

            if (snap)
            {
                landedAt = arrivedAt = fullAt = -10;
                seenKicks = motor.WallCount;
            }
            if (landed || seenKicks != motor.WallCount)
            {
                landedAt = t;
                wallBurst = !landed;
                contact = wallBurst ? motor.KickContact : motor.Feet;
                seenKicks = motor.WallCount;
            }
            if (reached) arrivedAt = t;
            if (!full && motor.Charge >= 1) fullAt = t;
            full = motor.Charge >= 1;
            glint.enabled = full;
            if (full)
            {
                var pulse = Mathf.Max(0, 1 - (t - fullAt) * 5);
                var pos = view.glow.transform.position;
                Place(glint, pos.x, pos.y, .19f + pulse * .21f + .03f * Mathf.Sin(t * 8), 10 * Mathf.Sin(t * 4));
            }

            var beacon = view.GoalPosition;
            for (int i = 0; i < sparks.Length; ++i)
            {
                var foot = i < 6;
                float age = foot ? (t - landedAt) * 2.65f : (t - arrivedAt - (i - 6) * .098f) * .65f;
                var spark = sparks[i];
                spark.enabled = age >= 0 && age < 1;
                if (!spark.enabled) continue;
                var angle = i * 2.39996f;
                var origin = foot ? contact : (Vector2)beacon;
                float x = origin.x + (foot ? (i % 2 == 1 ? 1 : -1) * (.084f + age * (.39f + i * .066f))
                    : Mathf.Sin(angle + age) * (.3f + age * .54f));
                float y = origin.y + (foot ? (.78f + .52f * Mathf.Sin(angle)) * age * (1 - age) : age * 1.77f - .42f);
                if (foot && wallBurst)
                {
                    x = contact.x - age * (.14f + i * .105f);
                    y = contact.y + Mathf.Sin(angle) * age * .82f - age * age * .55f;
                }
                var fade = Mathf.Sin(age * Mathf.PI);
                Place(spark, x, y, (foot ? .082f : .129f) * fade, angle * 30 + age * 44, fade);
            }
        }
    }
}
