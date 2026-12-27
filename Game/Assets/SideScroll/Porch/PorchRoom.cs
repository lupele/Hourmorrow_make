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
        public ClimbRoute route;
        public PorchMotor Motor { get; private set; }
        public bool WaitingForRelease => controls.WaitingForRelease;
        public int Attempts { get; private set; }
        public long Steps { get; private set; }

        readonly PorchControls controls = new PorchControls();
        Rigidbody2D body, pan;
        Vector2 rest, spawn;
        double clock, remainder;

        public Vector2 Excursion(double time)
        {
            var phase = (float)(time % period / period) * (2 * Mathf.PI);
            return new Vector2(amplitude.x * Mathf.Sin(phase), amplitude.y * Mathf.Cos(phase));
        }

        void Start()
        {
            body = hero.attachedRigidbody;
            pan = dish.attachedRigidbody;
            rest = pan.position;
            spawn = body.position;
            pan.position = rest + Excursion(0);
            bool climb = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "--climb") >= 0;
            Enter(climb);
        }

        public void Enter(bool climb)
        {
            body.position = spawn;
            if (!climb) right.gameObject.SetActive(true);
            Motor = new PorchMotor(hero, left, right, climb ? route.Layout : default);
            route.Show(climb, this);
            if (!climb) pan.position = rest + Excursion(clock);
            controls.Clear(Keyboard.current);
            remainder = 0;
            Attempts = 1;
            view.Draw(this, 0, true);
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused || Motor == null) return;
            Motor.CancelJump();
            controls.Clear(Keyboard.current);
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Application.Quit();
            if (kb != null && kb.tabKey.wasPressedThisFrame)
            {
                Enter(!Motor.Climbing);
                return;
            }
            route.Read(kb, Motor);
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                Retry();
                return;
            }

            controls.Read(kb);
            remainder += Time.deltaTime;
            while (remainder >= PorchMotor.StepTime)
            {
                remainder -= PorchMotor.StepTime;
                Steps++;
                controls.PopJump(out var pressed, out var released);
                if (Motor.Climbing) Motor.Tick(controls.Direction, pressed, released, default, 0);
                else
                {
                    clock = (clock + PorchMotor.StepTime) % period;
                    var next = rest + Excursion(clock);
                    var rise = next.y - pan.position.y;
                    pan.position = next;
                    Motor.Tick(controls.Direction, pressed, released, dish.bounds, rise);
                }
                if (Motor.Feet.y < -4.6f)
                {
                    Retry();
                    return;
                }
            }
            body.position = Motor.Feet;
            view.Draw(this, controls.Direction, false);
        }

        void Retry()
        {
            controls.Clear(Keyboard.current);
            Attempts++;
            Motor.Reset();
            body.position = Motor.Feet;
            remainder = 0;
            view.Draw(this, 0, true);
        }
    }
}
