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
        public float Elapsed => (float)(Steps * PorchMotor.StepTime);
        public bool Paused { get; private set; }
        public bool CatchLanding { get; private set; }
        public bool Magnified { get; private set; }
        internal Keyboard ReplayKeyboard { get; set; }
        internal Keyboard Keys => ReplayKeyboard ?? Keyboard.current;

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
            view.scenery.Setup(this);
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
            controls.Clear(Keys);
            remainder = 0;
            Attempts = 1;
            ShowStart();
        }

        public Bounds Surface(Support support) => support switch
        {
            Support.Left => left.bounds,
            Support.Dish => dish.bounds,
            Support.Right => right.bounds,
            Support.Terrace => route.terrace.bounds,
            Support.Summit => route.summit.bounds,
            _ => default
        };

        // Rigidbody2D.position updates the collider immediately. Its Transform may still show
        // the previous fixed tick when the room draws between physics updates.
        void PresentBodies()
        {
            body.transform.position = body.position;
            if (!Motor.Climbing) pan.transform.position = pan.position;
        }

        void ShowStart()
        {
            PresentBodies();
            Paused = CatchLanding = Magnified = false;
            view.actor.Tick(Motor, Surface(Motor.StandingOn), true);
            view.Draw(this, 0, true);
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused || Motor == null || ReplayKeyboard != null) return;
            Motor.CancelJump();
            controls.Clear(Keys);
        }

        void Update()
        {
            var kb = Keys;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Application.Quit();
            if (kb != null && kb.tabKey.wasPressedThisFrame)
            {
                Enter(!Motor.Climbing);
                return;
            }
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                Retry();
                return;
            }

            if (kb != null && kb.f5Key.wasPressedThisFrame)
            {
                view.scenery.MainSetting();
                view.Refresh(this);
            }
            if (kb != null && kb.f6Key.wasPressedThisFrame)
            {
                view.scenery.NextStudy(kb.shiftKey.isPressed);
                view.Refresh(this);
            }
            if (kb != null && kb.pKey.wasPressedThisFrame)
            {
                Paused = !Paused;
                CatchLanding = false;
                remainder = 0;
                Magnified = false;
                view.Refresh(this);
                if (!Paused) controls.Resume(kb, Motor);
                return;
            }
            if (Paused)
            {
                if (kb != null && kb.vKey.wasPressedThisFrame)
                {
                    Magnified = !Magnified;
                    view.Refresh(this);
                }
                if (kb == null || !kb.periodKey.wasPressedThisFrame) return;
                controls.Resume(kb, Motor);
            }
            else
            {
                if (kb != null && kb.lKey.wasPressedThisFrame) CatchLanding = !CatchLanding;
                route.Read(kb, Motor);
            }
            var before = Steps;
            controls.Read(kb);
            remainder += Paused ? 2 * PorchMotor.StepTime : Time.deltaTime;
            while (remainder >= PorchMotor.StepTime)
            {
                remainder -= PorchMotor.StepTime;
                Steps++;
                var air = Motor.StandingOn == Support.Air;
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
                view.actor.Tick(Motor, Surface(Motor.StandingOn), false);
                if (CatchLanding && air && Motor.StandingOn != Support.Air)
                {
                    CatchLanding = false;
                    Paused = true;
                    remainder = 0;
                    break;
                }
            }
            body.position = Motor.Feet;
            PresentBodies();
            view.Draw(this, controls.Direction, false, (float)((Steps - before) * PorchMotor.StepTime));
        }

        void Retry()
        {
            controls.Clear(Keys);
            Attempts++;
            Motor.Reset();
            body.position = Motor.Feet;
            remainder = 0;
            ShowStart();
        }
    }
}
