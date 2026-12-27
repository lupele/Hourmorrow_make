using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Hourmorrow.Porch
{
    public sealed partial class PorchCheck
    {
        bool ascent;
        float vineSpeed, glassSpeed;

        // Same Boot, keyboard, collisions and view as the playable version.
        void CheckAscent()
        {
            var m = room.Motor;
            var route = room.route;
            if (At(20) || At(78) || At(118) || At(192) || At(207) || At(220) ||
                At(242) || At(287) || At(497) || At(505) || At(556))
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
                Snap("echo");
            }
            if (At(118))
            {
                Require(m.StandingOn == Support.Terrace && m.CanDouble, "terrace");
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
            if (At(556))
            {
                Require(!m.Climbing && m.StandingOn == Support.Left && m.CanDouble && m.WallCount == 0, "return");
                Debug.Log($"[T02] slide={vineSpeed:F3} glass={glassSpeed:F3} boots=Left/Terrace/Summit/Left");
                End(true, "T02 full climb and smooth face");
                return;
            }

            var state = new KeyboardState();
            if (At(8) || At(548)) state.Set(Key.Tab, true);
            if (At(300)) state.Set(Key.R, true);
            if (At(309) || At(535)) state.Set(Key.F2, true);
            if (During(30,103) || During(150,213) || During(320,393) || During(440,510)) state.Set(Key.D, true);
            if (During(213,283)) state.Set(Key.A, true);
            if (During(30,48) || During(70,74) || During(130,150) || During(171,175) || During(213,217) ||
                During(235,239) || During(320,338) || During(360,364) || During(420,440) || During(461,465) || During(500,503))
                state.Set(Key.Space, true);
            InputSystem.QueueStateEvent(pad, state);
        }
    }
}
