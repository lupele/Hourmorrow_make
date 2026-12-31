using UnityEngine;
using UnityEngine.InputSystem;

namespace Hourmorrow.Porch
{
    public sealed class ClimbRoute : MonoBehaviour
    {
        public GameObject garden;
        public BoxCollider2D terrace, wall, summit;
        [Min(0)] public float gripHeight = 6.25f;
        public SpriteRenderer pier, bellGlow;
        public Sprite vines, glass;
        public Material echoMaterial;
        public bool Active => garden.activeSelf;
        public bool Grippy { get; private set; } = true;
        public bool Corners { get; private set; } = true;
        public bool Apex { get; private set; } = true;
        public string Notice { get; private set; }
        PorchRoom current;
        public float NoticeUntil { get; private set; }

        public ClimbLayout Layout
        {
            get
            {
                var face = Box(wall);
                return new ClimbLayout(Box(terrace), face, Box(summit),
                    face.min.y + wall.transform.lossyScale.y * gripHeight);
            }
        }

        // The second layout starts inactive. Read its authored axis-aligned boxes even in edit mode.
        static Bounds Box(BoxCollider2D c) => new Bounds(c.transform.TransformPoint(c.offset),
            Vector3.Scale(c.size, c.transform.lossyScale));

        public void Show(bool climbing, PorchRoom room)
        {
            current = room;
            garden.SetActive(climbing);
            room.right.gameObject.SetActive(!climbing);
            room.dish.gameObject.SetActive(!climbing);
            NoticeUntil = 0;
            Apply(room.Motor);
        }

        public void Read(Keyboard kb, PorchMotor motor)
        {
            if (kb == null || !Active) return;
            if (!kb.f2Key.wasPressedThisFrame && !kb.f3Key.wasPressedThisFrame &&
                !kb.f4Key.wasPressedThisFrame) return;
            if (kb.f2Key.wasPressedThisFrame)
            {
                Grippy = !Grippy;
                Hint(Grippy ? "藤墙  ·  按住 D 贴墙，再按空格蹬离" : "釉面  ·  无法抓握，按 F2 换回藤墙");
            }
            if (kb.f3Key.wasPressedThisFrame)
            {
                Corners = !Corners;
                Hint(Corners ? "边角修正  ·  开" : "边角修正  ·  关");
            }
            if (kb.f4Key.wasPressedThisFrame)
            {
                Apex = !Apex;
                Hint(Apex ? "顶点缓降  ·  开" : "顶点缓降  ·  关");
            }
            Apply(motor);
        }

        void Apply(PorchMotor motor)
        {
            motor.Grippy = Grippy;
            motor.CornerAssist = Corners;
            motor.ApexAssist = Apex;
            pier.sprite = Grippy ? vines : glass;
        }

        void Hint(string message)
        {
            Notice = message;
            NoticeUntil = current.Elapsed + 2.3f;
        }
    }
}
