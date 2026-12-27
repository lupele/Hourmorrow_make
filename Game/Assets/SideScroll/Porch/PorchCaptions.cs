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
        bool climbing;
        string hint;
        float lastEntry;

        public void Observe(PorchRoom room, bool reached, bool snap)
        {
            var motor = room.Motor;
            climbing = motor.Climbing;
            falling = motor.Feet.y < -.08f;
            waiting = room.WaitingForRelease && motor.StandingOn == Support.Left;
            if (snap)
            {
                lastEntry = Time.timeSinceLevelLoad;
                arrivedAt = -10;
                fadeAt = first ? 14 : Time.timeSinceLevelLoad + 4;
                first = false;
            }
            if (climbing)
            {
                var route = room.route;
                hint = Time.time < route.NoticeUntil ? route.Notice : ClimbHint(motor);
                if (!motor.Arrived) arrivedAt = -10;
            }
            if (reached) arrivedAt = Time.timeSinceLevelLoad;
            if (!climbing && motor.StandingOn != Support.Left)
                fadeAt = Mathf.Min(fadeAt, Time.timeSinceLevelLoad + .26f);
            if (climbing) fadeAt = Time.timeSinceLevelLoad + 2;
            if (!snap && Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            {
                bool visible = pinned || (!hidden && (waiting || Time.timeSinceLevelLoad < fadeAt));
                pinned = !visible;
                hidden = visible;
            }
        }

        static string ClimbHint(PorchMotor m)
        {
            if (m.Arrived) return "Tab  回门廊      R  再登一次";
            if (!m.Grippy) return "蓝釉墙不能借力  ·  按 F2 换回藤墙";
            if (m.Sliding || m.OnVine && !m.CanDouble)
                return "先按空格蹬墙  ·  再按住 A 向左，空中再跳";
            if (m.LeavingWall) return m.CanDouble
                ? "按住 A 向左  ·  最高处再按空格登上钟台"
                : "继续按 A 向左  ·  落上钟台后松手";
            if (m.StandingOn == Support.Terrace)
                return "按住空格蓄满  ·  向右跳，在最高处再按空格贴墙";
            if (m.StandingOn == Support.Left)
                return "按住 D 和空格  ·  松开空格起跳  ·  最高处再按空格";
            if (m.LastSupport == Support.Left)
                return m.CanDouble ? "继续向右  ·  最高处再按一次空格" : "落到白花平台中间，松开 D";
            return m.CanDouble ? "按住 D 贴墙  ·  再按空格向上跳" : "继续按 D 贴墙  ·  按空格蹬离，向左跳";
        }

        void OnGUI()
        {
            if (falling || Event.current.type != EventType.Repaint) return;
            var t = Time.timeSinceLevelLoad;
            var win = t - arrivedAt;
            var alpha = pinned ? 1 : hidden ? 0 : waiting ? 1 : Mathf.Clamp01((fadeAt - t) * 1.9f);
            var titleAlpha = hidden || (climbing && roomCamera.transform.position.y > 3.2f) ? 0 :
                Mathf.Min(Mathf.Clamp01((4 - (t - lastEntry)) * 1.2f), alpha);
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
                Text(climbing ? "登上钟台" : "灯火已亮  ·  抵达右岸", 0, 95, 24, cream, a, true);
                Text(climbing ? "R  再试一次    Tab  回门廊" : "按 Tab 前往高台    R 重试", 0, 66, 15, gold, a);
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
                if (!climbing) Text("镜 影 门 廊", 0, 138, 32, ink, titleAlpha, true);
                if (!climbing) Text("Tab  前往高台练习", 0, 109, 15, ink, titleAlpha);
            }
            if (climbing)
            {
                Brush(755, 55, 98, alpha);
                Text(hint, 0, 66, 17, cream, alpha);
                Text("F2 换墙    F3 边角    F4 缓降    R 重试    Tab 回门廊    F1 提示", 0, 42, 13, gold, alpha);
                return;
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
