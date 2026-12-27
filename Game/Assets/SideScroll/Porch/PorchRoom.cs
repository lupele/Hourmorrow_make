using UnityEngine;
using UnityEngine.InputSystem;

namespace Hourmorrow.Porch
{
    public sealed class PorchRoom : MonoBehaviour
    {
        [Header("Foot and platform origins are on the top surface")]
        public BoxCollider2D hero, left, right, dish;
        public Vector2 amplitude = new Vector2(.82f, .22f);
        [Min(1)] public float period = 4.8f;
        public PorchView view;
        public PorchMotor Motor { get; private set; }
        public int Attempts { get; private set; }

        Vector2 rest;
        double clock, remainder;
        bool pressed, released, lockJump, lockLeft, lockRight;

        void Start()
        {
            rest = dish.attachedRigidbody.position;
            Motor = new PorchMotor(hero, left, right);
            Attempts = 1;
            view.Draw(this, 0, true);
        }

        void Update()
        {
            var kb = Keyboard.current;
            var l = kb != null && (kb.aKey.isPressed || kb.leftArrowKey.isPressed);
            var r = kb != null && (kb.dKey.isPressed || kb.rightArrowKey.isPressed);
            var jump = kb != null && kb.spaceKey.isPressed;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Application.Quit();
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                Retry(l, r, jump);
                return;
            }
            lockLeft &= l;
            lockRight &= r;
            if (!lockJump && kb != null)
            {
                pressed |= kb.spaceKey.wasPressedThisFrame;
                released |= kb.spaceKey.wasReleasedThisFrame;
            }
            lockJump &= jump;
            var dir = (r && !lockRight ? 1 : 0) - (l && !lockLeft ? 1 : 0);

            remainder += Time.deltaTime;
            while (remainder >= PorchMotor.StepTime)
            {
                remainder -= PorchMotor.StepTime;
                clock = (clock + PorchMotor.StepTime) % period;
                var phase = (float)(clock / period) * Mathf.PI * 2;
                var position = rest + new Vector2(amplitude.x * Mathf.Sin(phase), amplitude.y * Mathf.Cos(phase));
                var pan = dish.attachedRigidbody;
                var delta = position - pan.position;
                pan.position = position;
                Motor.Tick(dir, pressed, released, dish.bounds, delta);
                pressed = released = false;
                if (Motor.Feet.y < -4.6f)
                {
                    Retry(l, r, jump);
                    return;
                }
                hero.attachedRigidbody.position = Motor.Feet;
            }
            view.Draw(this, dir, false);
        }

        void Retry(bool l, bool r, bool jump)
        {
            lockLeft = l;
            lockRight = r;
            lockJump = jump;
            pressed = released = false;
            Attempts++;
            Motor.Reset();
            hero.attachedRigidbody.position = Motor.Feet;
            remainder = 0;
            view.Draw(this, 0, true);
        }
    }
}
