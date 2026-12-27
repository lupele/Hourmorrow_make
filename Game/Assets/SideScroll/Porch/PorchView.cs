using UnityEngine;

namespace Hourmorrow.Porch
{
    public sealed class PorchView : MonoBehaviour
    {
        public Camera roomCamera;
        public SpriteRenderer valley, glow, beaconLight, shadow;
        public Transform pose, bootA, bootB, hood, cloak, ring;
        float gait, arrivalTime;
        bool arrived, falling;
        Vector2 focus;
        float look;
        GUIStyle label;
        Font font;

        public void Draw(PorchRoom room, int dir, bool snap)
        {
            var m = room.Motor;
            var feet = m.Feet;
            var onGround = m.StandingOn != Support.Air;
            var running = onGround && dir != 0;
            var t = Time.time;
            if (running) gait += Time.deltaTime * 21;
            var stride = running ? Mathf.Sin(gait) : onGround ? 0 : .64f;
            var crouch = m.Charge * (running ? .055f : .17f);
            var bob = (running ? Mathf.Abs(Mathf.Sin(gait)) * .045f : Mathf.Sin(t * 3) * .014f) - crouch;
            pose.localScale = new Vector3(m.Facing, 1, 1);
            bootA.localPosition = new Vector3(-.083f - stride * .17f, .23f + Mathf.Max(0, stride) * .10f);
            bootB.localPosition = new Vector3(.083f + stride * .17f, .23f + Mathf.Max(0, -stride) * .10f);
            hood.localPosition = new Vector3(.04f + (running ? .09f : 0), 1.105f + bob);
            cloak.localPosition = new Vector3(-.142f, .55f + bob * .58f);
            cloak.localRotation = Quaternion.Euler(0, 0, running ? -12 : Mathf.Clamp(m.VerticalSpeed, -13, 8));
            ring.localPosition = new Vector3(-.195f, 1.22f + bob + .028f * Mathf.Sin(2.7f * t));
            ring.localRotation = Quaternion.Euler(0, 0, 6 * Mathf.Sin(t * 1.4f) - 75 * m.Charge);
            glow.transform.localPosition = new Vector3(.095f, .705f + bob * .57f);
            glow.color = new Color(1, 1, 1, .21f + .77f * m.Charge);
            glow.transform.localScale = Vector3.one * (.13f + .34f * m.Charge);
            shadow.enabled = onGround;
            if (onGround) shadow.transform.position = new Vector3(feet.x, feet.y + .005f);

            if (!arrived && m.Arrived) arrivalTime = t;
            arrived = m.Arrived;
            beaconLight.color = new Color(1, 1, 1, (arrived ? 1 : .72f) + .05f * Mathf.Sin(t * 3));
            beaconLight.transform.localScale = Vector3.one * (arrived ? 1.46f : .86f);

            Frame(room, dir, snap);
        }

        void Frame(PorchRoom room, int direction, bool snap)
        {
            var feet = room.Motor.Feet;
            var screen = Mathf.Max(1, Screen.width) / (float)Mathf.Max(1, Screen.height);
            var w = Mathf.Clamp(screen, 4f / 3f, 2.1f);
            var widthRatio = Mathf.Min(1, w / screen);
            var heightRatio = Mathf.Min(1, screen / w);
            roomCamera.rect = new Rect((1 - widthRatio) * .5f, (1 - heightRatio) * .5f, widthRatio, heightRatio);
            var height = roomCamera.orthographicSize = Mathf.Max(5.4f, 8.55f / w);
            // Rest over the moving support instead of following every reversal.
            var tx = .30f + Mathf.Sign(feet.x) * Mathf.Max(0, Mathf.Abs(feet.x) - .95f) * .32f;
            look = snap ? 0 : Mathf.MoveTowards(look, direction * .62f, 3.8f * Time.deltaTime);
            falling = feet.y < -.08f;
            var ty = 2 + Mathf.Clamp((feet.y - .8f) * .12f, 0, .37f);
            if (falling) ty -= Mathf.Min(3.7f, .55f - feet.y * .71f);
            var target = new Vector2(tx + look, ty);
            float follow = falling ? 13f : 8f;
            focus = snap ? target : Vector2.Lerp(focus, target, 1 - Mathf.Exp(-follow * Time.deltaTime));
            roomCamera.transform.position = new Vector3(focus.x, focus.y, -10);
            valley.transform.position = new Vector3(focus.x * .88f, focus.y * .9f + .19f);
            var bounds = valley.sprite.bounds.size;
            valley.transform.localScale = Vector3.one * Mathf.Max((height * w + .6f) * 2 / bounds.x, (height + .42f) * 2 / bounds.y);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || falling) return;
            if (label == null)
            {
                font = Font.CreateDynamicFontFromOSFont(new[] {"Microsoft YaHei UI", "Microsoft YaHei", "SimHei"}, 24);
                label = new GUIStyle(GUI.skin.label) { font = font, alignment = TextAnchor.MiddleCenter, padding = new RectOffset() };
            }
            var viewport = roomCamera.pixelRect;
            var s = Mathf.Min(viewport.height / 720f, viewport.width / 1060f);
            var x = Screen.width * .5f;
            var y = Screen.height - viewport.yMin - s * 53;
            void Text(string message, float cx, float cy, float size, Color color)
            {
                label.fontSize = Mathf.RoundToInt(size * s);
                label.normal.textColor = color;
                GUI.Label(new Rect(cx - 340 * s, cy - 24 * s, 680 * s, 48 * s), message, label);
            }
            void Fill(float cx, float cy, float width, float height, Color color)
            {
                GUI.color = color;
                GUI.DrawTexture(new Rect(cx - width * s / 2, cy - height * s / 2, width * s, height * s), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }

            var gold = new Color(1, .866f, .585f);
            var ink = new Color(.06f, .145f, .165f, .88f);
            if (arrived && Time.time - arrivalTime < 3)
            {
                Fill(x, viewport.yMin + 110 * s, 326, 78, ink);
                Text("灯火已亮  ·  抵达右岸", x, viewport.yMin + 96 * s, 22, gold);
                Text("按 R 再试一次", x, viewport.yMin + 127 * s, 15, Color.white);
            }
            else if (Time.timeSinceLevelLoad < 4)
            {
                var title = viewport.xMin + s * 147;
                var shade = Mathf.Clamp01((4 - Time.timeSinceLevelLoad) * 1.5f);
                var opaque = new Color(.08f, .16f, .17f, shade);
                Text("镜 影 门 廊", title, viewport.yMin + 48 * s, 26, opaque);
                Text("H O U R M O R R O W", title, viewport.yMin + 77 * s, 12, opaque);
            }
            Fill(x, y, 624, 48, ink);
            Text("A   D", x - 260 * s, y, 18, gold);
            Text("移动", x - 206 * s, y, 17, Color.white);
            Text("空格", x - 126 * s, y, 17, gold);
            Text("轻点小跳，按住蓄力，松开起跳", x + 25 * s, y, 17, Color.white);
            Text("R", x + 210 * s, y, 18, gold);
            Text("重试", x + 253 * s, y, 17, Color.white);
        }

        void OnDestroy()
        {
            if (font) Destroy(font);
        }
    }
}
