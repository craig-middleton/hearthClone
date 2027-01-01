using System.Linq;
using HearthstoneClone.Core;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Shared shield state and a separate Grizzly-only body animation.
    // NativeMinionPresentation evaluates both before projecting the live stats.
    public sealed class GrizzlyTauntPrototype : MonoBehaviour
    {
        public GrizzlyTauntPrototypeLibrary library;
        GrizzlyTauntPrototypeDirector director;
        Transform shield;
        Renderer shieldRenderer;
        Vector3 restingPosition, restingScale;
        Quaternion restingRotation;
        bool restingVisible;
        public bool IsPrototypeActive { get; private set; }
        public float SourceAge { get; private set; }

        // Only live views call this. Combat snapshots retain their captured pose.
        internal bool Apply(NativeMinionPresentation native, Minion minion)
        {
            bool hasShield = library != null && minion.HasTaunt;
            bool grizzly = hasShield && minion.MinionName == "Ironfur Grizzly" &&
                minion.Artwork == library.grizzlyArtwork;
            if (IsPrototypeActive && !grizzly && shield != null)
            {
                native.actor.localPosition = restingPosition;
                native.actor.localRotation = restingRotation;
            }
            IsPrototypeActive = grizzly;
            if (!hasShield)
            {
                if (shield != null)
                {
                    shield.localScale = restingScale;
                    shieldRenderer.enabled = restingVisible;
                }
                SourceAge = 0;
                return minion.HasTaunt;
            }
            if (director == null)
                director = native.stage.GetComponentInParent<GrizzlyTauntPrototypeDirector>();
            if (director == null) return true;
            if (shield == null)
            {
                shield = native.taunt.GetComponentsInChildren<Transform>(true)
                    .Single(t => t.name == "Taunt_Shield_mesh");
                shieldRenderer = shield.GetComponent<Renderer>();
                restingPosition = native.actor.localPosition;
                restingRotation = native.actor.localRotation;
                restingScale = shield.localScale;
                restingVisible = shieldRenderer.enabled;
            }
            SourceAge = director.Observe(minion, library);
            if (grizzly)
                ApplyOriginalSpawn(native.actor, Mathf.Min(SourceAge, library.spawnDuration));

            // Card_Play_Ally_Taunt uses this same delay and spring for every shield.
            float progress = (SourceAge - library.idleDelay) / library.scaleDuration;
            shieldRenderer.enabled = progress >= 0;
            float scale = progress >= 1 ? library.settledScale :
                Mathf.LerpUnclamped(library.initialScale, library.settledScale, SourceSpring(progress));
            shield.localScale = Vector3.one * scale;
            // The baked shield silhouette only fits once the shield reaches full size.
            return scale >= library.settledScale;
        }

        void ApplyOriginalSpawn(Transform actor, float time)
        {
            if (library.spawnChannels == null || library.spawnChannels.Length == 0) return;
            var position = Vector3.zero;
            var rotation = Quaternion.identity;
            foreach (var channel in library.spawnChannels)
            {
                string property = channel.property;
                int axis = property.EndsWith("x") ? 0 : property.EndsWith("y") ? 1 : property.EndsWith("w") ? 3 : 2;
                if (property.StartsWith("m_LocalPosition.")) position[axis] = channel.curve.Evaluate(time);
                else if (property.StartsWith("m_LocalRotation.")) rotation[axis] = channel.curve.Evaluate(time);
            }
            actor.localPosition = position;
            actor.localRotation = rotation.normalized;
        }

        // Exact installed Blizzard.T5.iTween::spring IL. Scale application snaps
        // to its target on completion separately, matching original iTween.
        public static float SourceSpring(float progress)
        {
            float t = Mathf.Clamp01(progress);
            return (Mathf.Sin(t * Mathf.PI * (.2f + 2.5f * t * t * t)) *
                    Mathf.Pow(1 - t, 2.2f) + t) * (1 + 1.2f * (1 - t));
        }
    }
}
