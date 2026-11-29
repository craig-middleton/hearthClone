using System;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Baked from selected original channels, never sampled as a mixed exported clip.
    public sealed class NativeAttackLibrary : ScriptableObject
    {
        [Serializable] public sealed class Pose
        {
            public AnimationCurve px, py, pz, rx, ry, rz, rw, sx, sy, sz;
            static float Value(AnimationCurve c, float t, float fallback)
                => c != null && c.length > 0 ? c.Evaluate(t) : fallback;
            public void Apply(Transform target, float time)
            {
                var p = target.localPosition; var q = target.localRotation; var s = target.localScale;
                target.localPosition = new Vector3(Value(px,time,p.x),Value(py,time,p.y),Value(pz,time,p.z));
                target.localRotation = new Quaternion(Value(rx,time,q.x),Value(ry,time,q.y),Value(rz,time,q.z),Value(rw,time,q.w)).normalized;
                target.localScale = new Vector3(Value(sx,time,s.x),Value(sy,time,s.y),Value(sz,time,s.z));
            }
        }
        public Pose ready, finish;
        public float birthDuration, travelDuration, returnDuration, finishEventTime, sourceImpactOffset;
        public AudioClip launch;

        // AttackSpellController.ComputeImpactOffset: recentered source mesh AABB,
        // full diameter along the target-to-source ray, scaled by .5-offset.
        public static Vector3 ContactOffset(Bounds meshBounds, Vector3 source, Vector3 target, float offset)
        {
            meshBounds.center = source;
            var ray = new Ray(target, source - target);
            if (!meshBounds.IntersectRay(ray, out float distance)) return Vector3.zero;
            Vector3 edge = ray.GetPoint(distance);
            return ((source * 2 - edge) - edge) * (.5f - offset);
        }
    }
}
