using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Hourmorrow.Porch
{
    public sealed partial class PorchCheck
    {
        bool ascent, climbFilm;
        long leftAt;
        float vineSpeed, glassSpeed;

        // Same Boot, keyboard, collisions and view as the playable version.
        void CheckAscent()
        {
            var m = room.Motor;
            var route = room.route;
            var cam = room.view.roomCamera;
            if (During(20, 287))
            {
                Margin(cam, m.Feet.x, m.Feet.y);
                Margin(cam, m.Feet.x, room.hero.bounds.max.y);
            }
            if (During(30, 113)) Margin(cam, route.Layout.Terrace.min.x, route.Layout.Terrace.max.y);
            if (During(185, 287))
            {
                Margin(cam, route.Layout.Summit.max.x, route.Layout.Summit.max.y);
                Margin(cam, room.view.GoalPosition.x, room.view.GoalPosition.y);
            }
            if (At(20) || At(78) || At(118) || At(192) || At(207) || At(220) ||
                At(242) || At(287) || At(497) || At(505) || At(556) || At(600) || At(616))
            {
                Debug.Log($"[T02] t={now:F1} feet={m.Feet:F3} vy={m.VerticalSpeed:F3} on={m.StandingOn} slide={m.Sliding} ready={m.CanDouble} jumps={m.GroundCount}/{m.DoubleCount}/{m.WallCount}");
            }
            if (At(20))
            {
                Require(m.Climbing && m.StandingOn == Support.Left, "entry");
                CheckScene();
                Snap("garden");
            }
            if (At(78))
            {
                Require(!m.CanDouble && m.DoubleCount == 1 && m.VerticalSpeed > 0, "second jump");
                var echo = room.view.transform.Find("Borrowed light");
                Require(echo && echo.gameObject.activeInHierarchy && echo.position.y < m.EchoOrigin.y &&
                    !echo.GetComponentInChildren<Collider2D>() && !room.view.actor.ring.gameObject.activeSelf, "falling echo");
                Snap("echo");
            }
            if (At(118))
            {
                Require(m.StandingOn == Support.Terrace && m.CanDouble, "terrace");
                Require(!room.view.transform.Find("Borrowed light").gameObject.activeSelf &&
                    room.view.actor.ring.gameObject.activeSelf, "echo lifetime");
                Snap("terrace");
            }
            if (At(192)) Require(m.OnVine && !m.CanDouble, "touch should not refill");
            if (At(207))
            {
                Require(m.Sliding && !m.CanDouble && m.WallCount == 0, "slide");
                vineSpeed = -m.VerticalSpeed;
                Snap("slide");
            }
            if (At(220))
            {
                Require(m.WallCount == 1 && m.CanDouble && m.VerticalSpeed > 0, "wall kick");
                Snap("kick");
            }
            if (At(242))
            {
                Require(m.DoubleCount == 3 && !m.CanDouble, "borrow after kick");
                Snap("second");
            }
            if (At(287))
            {
                Require(m.StandingOn == Support.Summit && m.Arrived && m.CanDouble, "bell");
                Snap("bell");
            }
            if (At(497))
            {
                glassSpeed = -m.VerticalSpeed;
                Require(!m.Grippy && !m.CanDouble && !m.Sliding && glassSpeed > vineSpeed + 2 &&
                        Mathf.Abs(m.Feet.x + room.hero.bounds.extents.x - route.Layout.Wall.min.x)<.001f, "glass");
                Snap("glass");
            }
            if (At(505)) Require(m.WallCount == 0 && !m.CanDouble && m.VerticalSpeed < 0, "glass kick");
            if (At(522)) Require(!m.CornerAssist && !m.ApexAssist, "assists off");
            if (At(532)) Require(m.CornerAssist && m.ApexAssist, "assists on");
            if (At(556)) Require(m.Grippy && m.Climbing && m.StandingOn == Support.Left && m.CanDouble, "retry");
            if (During(560, 600) && leftAt == 0 && m.StandingOn == Support.Air)
            {
                leftAt = room.Steps;
                Require(m.Charge == 1 && m.GroundCount == 0, "charged step off");
            }
            if (At(600)) Require(leftAt > 0 && m.GroundCount == 1 && m.CanDouble && m.VerticalSpeed > 0, "charged grace");
            if (At(616)) Require(!m.CanDouble && m.DoubleCount == 1 && m.VerticalSpeed > 0, "air jump after grace");
            if (At(642))
            {
                Require(!m.Climbing && m.StandingOn == Support.Left && m.CanDouble && m.WallCount == 0, "return");
                Require(minimumMargin > .035f, "view margin");
                Debug.Log($"[T02] slide={vineSpeed:F3} glass={glassSpeed:F3} margin={minimumMargin:F3} echoFellAndFaded=True chargedGrace=True toggles=True boots=Left/Terrace/Summit/Left");
                End(true, "T02 full climb and smooth face");
                return;
            }

            var state = new KeyboardState();
            if (At(8) || At(632)) state.Set(Key.Tab, true);
            if (At(300) || At(548)) state.Set(Key.R, true);
            if (At(309) || At(535)) state.Set(Key.F2, true);
            if (At(514) || At(526)) state.Set(Key.F3, true);
            if (At(516) || At(528)) state.Set(Key.F4, true);
            if (During(30,103) || During(150,213) || During(320,393) || During(440,510) || During(560,623)) state.Set(Key.D, true);
            if (During(213,283)) state.Set(Key.A, true);
            if (During(30,48) || During(70,74) || During(130,150) || During(171,175) || During(213,217) ||
                During(235,239) || During(320,338) || During(360,364) || During(420,440) || During(461,465) || During(500,503) ||
                During(560,600) && (leftAt == 0 || room.Steps - leftAt < 10) || During(608,612))
                state.Set(Key.Space, true);
            InputSystem.QueueStateEvent(pad, state);
        }

        // A single take. Fail to grip glass, try the vine at the same spot, and reach the bell.
        void CaptureAscent()
        {
            var m = room.Motor;
            if (++frame > 435)
            {
                Require(m.Arrived && m.StandingOn == Support.Summit && m.WallCount == 1, "film ending");
                End(true, "435 frames, glass, vine and bell");
                return;
            }
            Snap(frame.ToString("D4"));
            now = frame;
            if (frame == 132) Require(m.StandingOn == Support.Terrace, "film terrace");
            if (frame == 177) Require(!m.Grippy && !m.Sliding && m.WallCount == 0 && m.VerticalSpeed < 0, "film glass");
            if (frame == 296) Require(m.Sliding && !m.CanDouble, "film slide");
            if (frame == 309) Require(m.WallCount == 1 && m.CanDouble, "film kick");
            var state = new KeyboardState();
            if (frame == 39) state.Set(Key.Tab, true);
            if (frame == 49 || frame == 211) state.Set(Key.F2, true);
            if (During(85,122) || During(151,198) || During(265,304)) state.Set(Key.D, true);
            if (During(304,339)) state.Set(Key.A, true);
            if (During(85,94) || During(105,107) || During(140,151) || During(162,164) ||
                During(180,182) || During(249,265) || During(276,278) || During(304,306) || During(315,317))
                state.Set(Key.Space, true);
            InputSystem.QueueStateEvent(pad, state);
        }
    }
}
