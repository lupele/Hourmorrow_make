using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hourmorrow.Temple
{
    /// <summary>Runtime pose for the 0.32 scale temple rig. The actor parent supplies world motion.</summary>
    public sealed class TempleRigMotion
    {
        enum Motion { Idle, Walk, Turn, Salute }

        const float OriginalStride = 1.18f * .32f;
        const float CrossFade = .106f;
        readonly GameObject model;
        readonly Transform actor, root, hips;
        readonly AnimationClip[] clips;
        readonly Transform[] joints;
        readonly Pose[] source, pose, bind;
        readonly Pose modelPose;
        readonly Vector3 modelScale;
        readonly Quaternion rootIdle;
        readonly float turnSign;
        readonly Leg left, right;
        readonly Accent[] accents;
        readonly HemPanel[] hem;
        public float HemLift { get; private set; }

        Motion motion;
        float transition, phase = .25f, idleTime, turnProgress, turnDirection;
        bool initialized;
        public float GazeWeight { get; set; }
        public float StrideMeters { get; set; } = .80f;
        public string CurrentClip => clips[(int)motion].name;
        public float NormalizedTime { get; private set; }
        public Vector3 LeftSole => left.sole;
        public Vector3 RightSole => right.sole;
        public float SupportGap => Mathf.Min(left.gap, right.gap);
        public float AnkleError => Mathf.Max(left.error, right.error);
        public float PelvisOffset { get; private set; }
        public float PelvisY => hips.position.y;
        public float ClipTurnSign => turnSign;
        public int SoleSamples => left.samples.Length + right.samples.Length;

        Transform Joint(string name)
        {
            foreach (var t in joints)
                if (t.name == name) return t;
            throw new ArgumentException("Missing temple joint " + name + ". Keep imported transforms.");
        }

        public TempleRigMotion(GameObject model, AnimationClip idle, AnimationClip walk,
            AnimationClip turn, AnimationClip salute)
        {
            if (!model || !model.transform.parent || !idle || !walk || !turn || !salute)
                throw new ArgumentException("TempleRigMotion needs an actor parent, model and all four clips.");
            this.model = model;
            actor = model.transform.parent;
            modelPose = Local(model.transform);
            modelScale = model.transform.localScale;
            clips = new[] { idle, walk, turn, salute };
            joints = model.GetComponentsInChildren<Transform>(true);
            source = new Pose[joints.Length];
            pose = new Pose[joints.Length];
            bind = new Pose[joints.Length];
            for (int i = 0; i < joints.Length; i++) bind[i] = Local(joints[i]);
            root = Joint("Root");
            hips = Joint("Pelvis");

            // Positive Blender X may be mirrored in FBX import. Rotational axes are axial vectors.
            float mirror = Mathf.Sign(Vector3.Dot(Joint("Foot.R").position - Joint("Foot.L").position, actor.right));
            var x = actor.right;
            var y = -mirror * actor.forward;
            var up = actor.up;
            Accent A(string bone, Vector3 axis, float angle) => new Accent(Joint(bone), axis, angle);
            accents = new[] {
                A("Chest", up, 7), A("Hood", up, 40), A("Halo", up, 5),
                A("Mantle", x, 4.75f),
                A("Hem.L", .54f*x+y, 19), A("Hem.R", .87f*x-y, 13.604f),
                A("Veil.L", .82f*x+y, 9.12f), A("Veil.R", .91f*x-y, 6.08f),
                A("Apron.L", y, 11.02f), A("Apron.R", -y, 10.07f)
            };
            Sample(idle, 0);
            rootIdle = root.localRotation;
            left = new Leg(this, ".L");
            right = new Leg(this, ".R");
            hem = new[] {
                new HemPanel(Joint("Hem.L")), new HemPanel(Joint("Hem.R")),
                new HemPanel(Joint("Apron.L")), new HemPanel(Joint("Apron.R"))
            };
            ReadContactPoints();
            Sample(turn, .998f);
            turnSign = Mathf.Sign(RootYaw());
            Sample(idle, 0);
        }

        void ReadContactPoints()
        {
            var skin = model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (!skin) return;
            var baked = new Mesh();
            try
            {
                // In this imported FBX the root carries the 0.32 scale. Ask for unscaled
                // skin-local coordinates before applying the full local-to-world matrix.
                skin.BakeMesh(baked, true);
                Vector3[] vertices = baked.vertices;
                var toWorld = skin.transform.localToWorldMatrix;
                for (int i = 0; i < vertices.Length; i++) vertices[i] = toWorld.MultiplyPoint3x4(vertices[i]);
                left.SetSole(vertices, actor.position.y);
                right.SetSole(vertices, actor.position.y);
                // Reuse the idle skin bake. No readable copy of the entire FBX is needed at runtime.
                var origin = actor.position;
                var inverse = Quaternion.Inverse(actor.rotation);
                float sign = Mathf.Sign((inverse * (Joint("Foot.L").position - origin)).x);
                foreach (Vector3 p in vertices)
                {
                    var d = inverse * (p - origin);
                    if (d.y > .206f || d.x * d.x + d.z * d.z < .128f * .128f) continue;
                    int side = sign * d.x > 0 ? 0 : 1;
                    hem[side].Add(p);
                    if (Mathf.Abs(d.x) < .287f) hem[2 + side].Add(p);
                }
            }
            finally
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(baked);
                else UnityEngine.Object.DestroyImmediate(baked);
            }
        }

        readonly struct Accent
        {
            readonly Transform joint;
            readonly Vector3 axis;
            readonly float angle;
            public Accent(Transform joint, Vector3 worldAxis, float angle)
            {
                this.joint = joint;
                this.angle = angle;
                axis = joint.parent.InverseTransformDirection(worldAxis.normalized);
            }
            public void Apply(float weight)
            {
                joint.localRotation = Quaternion.AngleAxis(angle * weight, axis) * joint.localRotation;
            }
        }

        static Pose Local(Transform t) => new Pose(t.localPosition, t.localRotation);

        void Sample(AnimationClip clip, float time)
        {
            // Re-apply the bind pose to avoid accumulating corrections on constant tracks.
            for (int i = 0; i < joints.Length; i++)
                joints[i].SetLocalPositionAndRotation(bind[i].position, bind[i].rotation);
            // Some import settings write a root transform even for an in-place clip.
            clip.SampleAnimation(model, time * clip.length);
            model.transform.SetLocalPositionAndRotation(modelPose.position, modelPose.rotation);
            model.transform.localScale = modelScale;
        }

        float RootYaw()
        {
            Quaternion rest = root.parent.rotation * rootIdle;
            Vector3 direction = root.rotation * Quaternion.Inverse(rest) * actor.forward;
            return Vector3.SignedAngle(actor.forward, Vector3.ProjectOnPlane(direction, actor.up), actor.up);
        }

        /// <summary>Call after movement, including while stationary. Ground heights use world metres.</summary>
        public void Step(float dt, float metersMoved, float signedYawDelta, bool interacting,
            float interactionSeconds, Func<Vector3, float> groundY)
        {
            dt = Mathf.Max(0, dt);
            float distance = Mathf.Abs(metersMoved);
            float stride = Mathf.Clamp(StrideMeters, OriginalStride, .86f);
            float yaw = Mathf.Abs(signedYawDelta);
            bool rotate = yaw > .001f && (distance <= .00001f || yaw > 125 * dt);
            Motion next = interacting ? Motion.Salute : rotate ? Motion.Turn
                : distance > .00001f ? Motion.Walk : Motion.Idle;
            float sign = Mathf.Sign(signedYawDelta);
            if (!initialized || next != motion || (next == Motion.Turn && turnDirection != sign))
            {
                Array.Copy(pose, source, pose.Length);
                transition = initialized ? 0 : 1;
                initialized = true;
                motion = next;
                turnProgress = 0;
                turnDirection = sign;
                if (next == Motion.Walk) phase = phase < .5f ? .25f : .75f;
            }
            idleTime = Mathf.Repeat(idleTime + dt, clips[0].length);
            switch (motion)
            {
                case Motion.Salute:
                    NormalizedTime = Mathf.Clamp01(interactionSeconds / clips[3].length);
                    break;
                case Motion.Turn:
                    turnProgress = Mathf.Repeat(turnProgress + yaw / 90f, 1);
                    NormalizedTime = turnDirection == turnSign ? turnProgress : 1 - turnProgress;
                    break;
                case Motion.Walk:
                    phase = Mathf.Repeat(phase + distance / stride, 1);
                    NormalizedTime = phase;
                    break;
                default:
                    NormalizedTime = idleTime / clips[0].length;
                    break;
            }
            Sample(clips[(int)motion], NormalizedTime);
            if (motion == Motion.Turn)
                root.rotation = Quaternion.AngleAxis(-RootYaw(), actor.up) * root.rotation;
            if (motion == Motion.Walk)
            {
                left.Lengthen(actor, stride);
                right.Lengthen(actor, stride);
                // Centre the longer step under the hips, lowering them only as far as the
                // extended legs require. This preserves the original 2 cm vertical rhythm.
                float swing = stride * .25f;
                float dip = Mathf.Max(0, .410f - Mathf.Sqrt(.434f * .434f - swing * swing));
                hips.position -= Vector3.up * dip;
            }
            transition = Mathf.Min(1, transition + dt / CrossFade);
            float w = Mathf.SmoothStep(0, 1, transition);
            for (int i = 0; i < joints.Length; i++)
            {
                Transform t = joints[i];
                var p = Local(t);
                if (w < 1)
                {
                    p = new Pose(Vector3.Lerp(source[i].position, p.position, w),
                        Quaternion.Slerp(source[i].rotation, p.rotation, w));
                    t.SetLocalPositionAndRotation(p.position, p.rotation);
                }
                pose[i] = p;
            }
            float gaze = Mathf.Clamp01(GazeWeight);
            if (gaze > 0)
            {
                float wind = gaze * (.906f + .094f * Mathf.Cos(2 * Mathf.PI * idleTime / clips[0].length));
                for (int i = 0; i < accents.Length; i++) accents[i].Apply(i < 3 ? gaze : wind);
            }
            left.Measure(actor, groundY);
            right.Measure(actor, groundY);
            // Cross-fades can temporarily lift both feet. Always keep one sole in contact.
            float common = Mathf.Min(left.lift, right.lift);
            float gait = motion == Motion.Walk ? w : 0;
            left.Target(common, actor, phase * 2 - 1, stride, gait, groundY);
            right.Target(common, actor, phase * 2, stride, gait, groundY);
            float bed = (left.bed + right.bed) * .5f - actor.position.y;
            PelvisOffset = Mathf.Min(bed, Mathf.Min(left.ReachLimit(), right.ReachLimit()));
            hips.position += Vector3.up * PelvisOffset;
            left.Solve(actor.forward);
            right.Solve(actor.forward);
            float lift = Mathf.Max(0, HemLift - .212f * dt);
            foreach (var panel in hem) lift = panel.Required(groundY, lift);
            HemLift = lift;
            if (lift > 0) foreach (var panel in hem) panel.Lift(lift);
        }

        // Cache the lower drape in the local frames of the four cloth bones. The
        // two layers meet along a weighted seam, so they share the lift. Look up
        // the neighbouring treads before the edge arrives and let it settle slowly.
        sealed class HemPanel
        {
            readonly Transform bone;
            readonly List<Vector3> samples = new List<Vector3>(256);
            public HemPanel(Transform bone) => this.bone = bone;
            public void Add(Vector3 point) => samples.Add(bone.InverseTransformPoint(point));
            public void Lift(float distance) => bone.position += Vector3.up * distance;

            public float Required(Func<Vector3,float> groundY, float lift)
            {
                var m = bone.localToWorldMatrix;
                for (int i = 0; i < samples.Count; ++i)
                {
                    Vector3 p = m.MultiplyPoint3x4(samples[i]);
                    float h = groundY(p);
                    var next = p + Vector3.forward * .081f;
                    h = Mathf.Max(h, groundY(next) - .013f);
                    h = Mathf.Max(h, groundY(next + Vector3.right * .062f) - .023f);
                    h = Mathf.Max(h, groundY(next - Vector3.right * .062f) - .023f);
                    lift = Mathf.Max(lift, h + .009f - p.y);
                }
                return lift;
            }
        }

        sealed class Leg
        {
            readonly Transform hip, knee, foot, pole;
            readonly Vector3 ankleLocal;
            readonly Quaternion neutral;
            public Vector3[] samples = Array.Empty<Vector3>();
            Vector3[] edgeSamples = Array.Empty<Vector3>();
            readonly float upper, lower, ankleHeight, ankleZ;
            Vector3 ankle, probe;
            public float lift, floor, bed, gap, error;
            public Vector3 sole;

            public Leg(TempleRigMotion driver, string side)
            {
                hip = driver.Joint("Thigh" + side);
                knee = driver.Joint("Shin" + side);
                foot = driver.Joint("Foot" + side);
                pole = driver.Joint("Pole" + side);
                Transform a = driver.actor;
                ankleLocal = knee.InverseTransformPoint(foot.position);
                upper = Vector3.Distance(hip.position, knee.position);
                lower = Vector3.Distance(knee.position, foot.position);
                neutral = Quaternion.Inverse(a.rotation) * foot.rotation;
                ankleHeight = foot.position.y - a.position.y;
                ankleZ = Vector3.Dot(foot.position - a.position, a.forward);
            }

            // Bake once at idle. Only the tread needs testing, and only when a step
            // cuts the footprint. The curled toe does not fill a rectangular sole.
            public void SetSole(Vector3[] vertices, float y)
            {
                var origin = foot.position;
                var inverse = Quaternion.Inverse(foot.rotation);
                var points = new List<Vector3>(384);
                var upperLeather = new List<Vector3>(896);
                foreach (var p in vertices)
                {
                    var d = p - origin;
                    if (p.y < y - .0005f || p.y > y + .071f ||
                        d.x * d.x + d.z * d.z > .068f * .068f) continue;
                    // During a pivot, the curved leather outside the sole can sweep into a riser.
                    if (p.y <= y + .008f) points.Add(inverse * d);
                    else upperLeather.Add(inverse * d);
                }
                if (points.Count >= 12) samples = points.ToArray();
                edgeSamples = upperLeather.ToArray();
            }

            float Midpoint(float stride) =>
                Mathf.Lerp(ankleZ, .00576f, Mathf.InverseLerp(OriginalStride, .80f, stride));

            public void Lengthen(Transform actor, float stride)
            {
                float z = Vector3.Dot(foot.position - actor.position, actor.forward);
                float extension = (z - ankleZ) * (stride / OriginalStride);
                float limit = stride * .25f;
                // Leave the planted half exact. Ease only the airborne overshoot at each reversal.
                float excess = Mathf.Abs(extension) - limit;
                if (excess > 0 && stride > OriginalStride)
                    extension = Mathf.Sign(extension) * (limit + .004f * (1 - Mathf.Exp(-excess / .004f)));
                foot.position += actor.forward * (Midpoint(stride) + extension - z);
            }

            public void Measure(Transform actor, Func<Vector3, float> groundY)
            {
                ankle = foot.position;
                lift = Mathf.Max(0, ankle.y - actor.position.y - ankleHeight);
                var delta = foot.rotation * Quaternion.Inverse(actor.rotation * neutral);
                Vector3 down = delta * (Vector3.down * ankleHeight);
                Vector3 toe = delta * actor.forward;
                Vector3 side = delta * actor.right * .032f;
                floor = groundY(ankle + down);
                probe = down;
                bool flat = groundY(ankle + down + toe * .072f + side) == floor &&
                    groundY(ankle + down + toe * .072f - side) == floor &&
                    groundY(ankle + down - toe * .031f + side) == floor &&
                    groundY(ankle + down - toe * .031f - side) == floor;
                if (flat)
                {
                    // An airborne sole can be pitched toward the next tread.
                    if (Mathf.Abs(toe.y) + Mathf.Abs(side.y) > .001f)
                    {
                        var q = foot.rotation;
                        for (int i = 0; i < samples.Length; i++)
                        {
                            var p = q * samples[i];
                            if (p.y < probe.y) probe = p;
                        }
                    }
                    return;
                }

                if (samples.Length != 0)
                {
                    Quaternion rotation = foot.rotation;
                    floor = float.NegativeInfinity;
                    for (int i = 0; i < samples.Length; i++) Inspect(rotation * samples[i], groundY);
                    for (int i = 0; i < edgeSamples.Length; i++) Inspect(rotation * edgeSamples[i], groundY);
                }
                else
                {
                    // Measured fallback when previewing a bare armature without the mesh.
                    Inspect(down + toe * .053f, groundY);
                    Inspect(down - toe * .015f, groundY);
                    Inspect(down + toe * .035f + side * .5f, groundY);
                    Inspect(down + toe * .035f - side * .5f, groundY);
                }
            }

            void Inspect(Vector3 offset, Func<Vector3, float> groundY)
            {
                float h = groundY(ankle + offset);
                if (h - offset.y <= floor - probe.y) return;
                floor = h;
                probe = offset;
            }

            public void Target(float common, Transform actor, float flight, float stride,
                float gait, Func<Vector3, float> groundY)
            {
                // The swinging boot travels a full stride between its two planted positions.
                // Interpolate their heights; the sole probes still guard against the riser.
                bed = floor;
                float clearance = Mathf.Max(0, lift - common);
                if (gait > 0 && flight > 0 && flight < 1)
                {
                    Vector3 f = actor.forward;
                    var start = ankle + f * (Midpoint(stride) - stride * (.25f + .5f * flight)
                        - Vector3.Dot(ankle - actor.position, f));
                    float a = groundY(start);
                    float b = groundY(start + f * stride);
                    float t = Mathf.SmoothStep(0, 1, flight);
                    bed = Mathf.Lerp(floor, Mathf.Lerp(a, b, t), gait);
                    clearance += Mathf.Min(.017f, Mathf.Abs(a - b) * .25f) * 4 * t * (1 - t) * gait;
                }
                ankle.y = Mathf.Max(floor, bed + clearance) - probe.y;
                sole = ankle + probe;
                gap = sole.y - floor;
            }

            public float ReachLimit()
            {
                Vector3 d = hip.position - ankle;
                float reach = upper + lower - .0012f;
                return Mathf.Sqrt(Mathf.Max(0, reach * reach - d.x * d.x - d.z * d.z)) - d.y;
            }

            public void Solve(Vector3 forward)
            {
                Vector3 h = hip.position;
                var line = ankle - h;
                float distance = Mathf.Max(line.magnitude, .0001f);
                var axis = line / distance;
                var bend = Vector3.ProjectOnPlane(pole.position - h, axis);
                if (bend.sqrMagnitude < .0001f) bend = Vector3.ProjectOnPlane(forward, axis);
                float along = (upper * upper + distance * distance - lower * lower) / (2 * distance);
                float outwards = Mathf.Sqrt(Mathf.Max(0, upper * upper - along * along));
                var goal = h + axis * along + bend.normalized * outwards;
                hip.rotation = Quaternion.FromToRotation(knee.position - h, goal - h) * hip.rotation;
                var actual = knee.TransformVector(ankleLocal);
                knee.rotation = Quaternion.FromToRotation(actual, ankle - knee.position) * knee.rotation;
                foot.position = ankle;
                error = Vector3.Distance(knee.TransformPoint(ankleLocal), ankle);
            }
        }
    }
}
