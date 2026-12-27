using UnityEngine;
using UnityEngine.InputSystem;

namespace Hourmorrow.Porch
{
    /// <summary>Local room captions. F1 cycles between showing and hiding the controls.</summary>
    public sealed class PorchCaptions : MonoBehaviour
    {
        public Texture2D wash;
        public Camera roomCamera;
        GUIStyle lettering;
        Font titleFont, readingFont;
        float arrivedAt = -10, fadeAt = 14;
        bool falling, pinned, hidden, waiting, first = true;

        public void Observe(PorchRoom room, bool reached, bool snap)
        {
            var motor = room.Motor;
            falling = motor.Feet.y < -.08f;
            waiting = room.WaitingForRelease && motor.StandingOn == Support.Left;
            if (snap)
            {
                arrivedAt = -10;
                fadeAt = first ? 14 : Time.timeSinceLevelLoad + 4;
                first = false;
            }
            if (reached) arrivedAt = Time.timeSinceLevelLoad;
            if (motor.StandingOn != Support.Left)
                fadeAt = Mathf.Min(fadeAt, Time.timeSinceLevelLoad + .26f);
            if (!snap && Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            {
                bool visible = pinned || (!hidden && (waiting || Time.timeSinceLevelLoad < fadeAt));
                pinned = !visible;
                hidden = visible;
            }
        }

        void OnGUI()
        {
            if (falling || Event.current.type != EventType.Repaint) return;
            var t = Time.timeSinceLevelLoad;
            var win = t - arrivedAt;
            var alpha = pinned ? 1 : hidden ? 0 : waiting ? 1 : Mathf.Clamp01((fadeAt - t) * 1.9f);
            var titleAlpha = hidden ? 0 : Mathf.Min(Mathf.Clamp01((5 - t) * 1.2f), alpha);
            bool success = win < 3.3f;
            if (!success && alpha <= 0) return;
            if (lettering == null)
            {
                titleFont = Font.CreateDynamicFontFromOSFont(new[] { "KaiTi", "STKaiti", "SimSun", "Microsoft YaHei" }, 36);
                readingFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei" }, 18);
                lettering = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset() };
            }
            var viewport = roomCamera.pixelRect;
            var s = Mathf.Min(viewport.height / 720f, viewport.width / 1020f);
            var x = viewport.center.x;
            var bottom = Screen.height - viewport.yMin;
            var ink = new Color(.085f, .202f, .209f);
            var cream = new Color(1, .988f, .9f);
            var gold = new Color(1, .84f, .5f);
            var original = GUI.color;

            void Text(string message, float dx, float dy, float size, Color color, float a, bool title = false)
            {
                lettering.font = title ? titleFont : readingFont;
                lettering.fontSize = Mathf.Max(10, Mathf.RoundToInt(size * s));
                lettering.normal.textColor = new Color(color.r, color.g, color.b, a);
                GUI.Label(new Rect(x + (dx - 258) * s, bottom - (dy + 24) * s, 516 * s, 48 * s), message, lettering);
            }

            void Brush(float width, float y, float height, float a)
            {
                GUI.color = new Color(ink.r, ink.g, ink.b, a * .91f);
                GUI.DrawTexture(new Rect(x - width * s / 2, bottom - (y + height * .5f) * s, width * s, height * s), wash);
                GUI.color = original;
            }

            if (success)
            {
                var a = Mathf.Clamp01((3.3f - win) * 2);
                Brush(438, 83, 116, a);
                Text("灯火已亮  ·  抵达右岸", 0, 95, 24, cream, a, true);
                Text("按  R  回到左岸", 0, 66, 15, gold, a);
                return;
            }

            if (waiting)
            {
                Brush(525, 54, 74, alpha);
                Text("先松开刚才的按键，再按就能重试", 0, 54, 17, cream, alpha);
                return;
            }
            if (titleAlpha > 0)
            {
                Text("镜 影 门 廊", 0, 138, 32, ink, titleAlpha, true);
                Text("H O U R M O R R O W", 0, 109, 12, ink, titleAlpha);
            }
            Brush(885, 54, 72, alpha);
            Text("A   D", -264, 54, 18, gold, alpha);
            Text("移动", -209, 54, 16, cream, alpha);
            Text("空格", -131, 54, 17, gold, alpha);
            Text("轻点小跳，按住蓄力，松开起跳", 21, 54, 16, cream, alpha);
            Text("R", 207, 54, 18, gold, alpha);
            Text("重试", 251, 54, 16, cream, alpha);
        }

        void OnDestroy()
        {
            if (titleFont) Destroy(titleFont);
            if (readingFont) Destroy(readingFont);
        }
    }
}
