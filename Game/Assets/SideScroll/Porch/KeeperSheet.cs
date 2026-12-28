using UnityEngine;

namespace Hourmorrow.Porch
{
    public enum HoodFrame { Watch, Front, Profile, Forward, LookUp, LookDown }
    public enum ClothFrame { Rest, Pivot, Gather, Drive, Stream, Lift, Leap, Float, Impact }
    public enum HemFrame { Still, Flare, Sweep, Bell }

    [CreateAssetMenu(menuName="Hourmorrow/Keeper drawings")]
    public sealed class KeeperSheet : ScriptableObject
    {
        // Pivots at chin, clasp, and lowest opaque fold respectively.
        public Sprite[] hoods, mantles, hems;
        public Sprite calf, sideShoe, frontShoe, core, ring;
    }
}
