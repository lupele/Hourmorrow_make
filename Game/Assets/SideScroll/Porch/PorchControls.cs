using UnityEngine.InputSystem;

namespace Hourmorrow.Porch
{
    /// <summary>Keep short key edges until a simulation step, even on fast displays.</summary>
    public sealed class PorchControls
    {
        const int A = 1, Left = 2, D = 4, Right = 8, Jump = 16;
        int held, ignored;
        bool pressed, released;
        public int Direction { get; private set; }
        public bool WaitingForRelease => ignored != 0;

        public void Read(Keyboard kb)
        {
            var buttons = Buttons(kb);
            ignored &= buttons;
            int now = buttons & ~ignored;
            var added = now & ~held;
            var l = (now & (A | Left)) != 0;
            var r = (now & (D | Right)) != 0;
            if (l && r)
            {
                if ((added & (A | Left)) != 0) Direction = -1;
                if ((added & (D | Right)) != 0) Direction = 1;
            }
            else Direction = l ? -1 : r ? 1 : 0;

            if ((added & Jump) != 0 || (kb != null && kb.spaceKey.wasPressedThisFrame && (ignored & Jump) == 0))
                pressed = true;
            if ((now & Jump) == 0 && ((held & Jump) != 0 || pressed)) released = true;
            held = now;
        }

        public void PopJump(out bool press, out bool release)
        {
            press = pressed;
            release = released;
            pressed = released = false;
        }

        public void Resume(Keyboard kb, PorchMotor motor)
        {
            // Ignore an input begun while stopped. Releasing a charge in inspection cannot fire it.
            int buttons = Buttons(kb);
            if ((buttons & Jump) == 0 && (held & Jump) != 0) motor.CancelJump();
            ignored = (ignored & buttons) | (buttons & Jump & ~held);
            held &= buttons;
            pressed = released = false;
        }

        public void Clear(Keyboard kb)
        {
            ignored = Buttons(kb);
            held = Direction = 0;
            pressed = released = false;
        }

        static int Buttons(Keyboard kb)
        {
            if (kb == null) return 0;
            return (kb.aKey.isPressed ? A : 0) | (kb.leftArrowKey.isPressed ? Left : 0)
                | (kb.dKey.isPressed ? D : 0) | (kb.rightArrowKey.isPressed ? Right : 0)
                | (kb.spaceKey.isPressed ? Jump : 0);
        }
    }
}
