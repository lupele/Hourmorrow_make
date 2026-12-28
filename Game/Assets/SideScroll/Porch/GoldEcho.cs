using UnityEngine;

namespace Hourmorrow.Porch
{
    // Only the ink layers are copied. No body, input, playback or collision.
    sealed class GoldEcho
    {
        static readonly int Age = Shader.PropertyToID("_Age");
        readonly SpriteRenderer[] source, copies;
        readonly Transform root;
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        int seen;
        float time;
        Vector2 origin;

        public GoldEcho(PorchView view, Material material)
        {
            root = new GameObject("Borrowed light").transform;
            root.SetParent(view.transform, false);
            source = view.actor.Ink;
            copies = new SpriteRenderer[source.Length];
            for (int i = 0; i < source.Length; ++i)
            {
                var copy = new GameObject(source[i].name).AddComponent<SpriteRenderer>();
                copy.transform.SetParent(root, false);
                copy.sharedMaterial = material;
                copy.sprite = source[i].sprite;
                copy.sortingOrder = 4 + i;
                copies[i] = copy;
            }
            root.gameObject.SetActive(false);
        }

        public void Draw(PorchMotor motor, bool snap, float dt)
        {
            if (snap)
            {
                seen = motor.DoubleCount;
                root.gameObject.SetActive(false);
                return;
            }
            if (seen != motor.DoubleCount)
            {
                seen = motor.DoubleCount;
                time = 0;
                origin = motor.EchoOrigin;
                root.gameObject.SetActive(true);
                for (int i = 0; i < copies.Length; i++)
                {
                    var pose = source[i].transform;
                    copies[i].sprite = source[i].sprite;
                    copies[i].transform.SetLocalPositionAndRotation(pose.localPosition, pose.localRotation);
                    copies[i].transform.localScale = pose.localScale;
                }
            }
            if (!root.gameObject.activeSelf) return;
            time += dt;
            float t = Mathf.Clamp01(time / .42f);
            root.position = origin + Vector2.down * (.22f + .78f * t + 1.18f * t * t);
            block.SetFloat(Age, t);
            foreach (var copy in copies) copy.SetPropertyBlock(block);
            if (t >= 1) root.gameObject.SetActive(false);
        }
    }
}
