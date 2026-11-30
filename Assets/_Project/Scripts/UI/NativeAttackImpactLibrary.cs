using System;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Selected original data only: no exported client component is executable.
    public sealed class NativeAttackImpactLibrary : ScriptableObject
    {
        [Serializable] public sealed class Key
        {
            public float time, value, inSlope, outSlope, inWeight, outWeight;
            public int weightedMode;
        }
        [Serializable] public sealed class Curve
        {
            public string path, property, clip;
            public Key[] keys;
            public AnimationCurve curve;
        }
        [Serializable] public sealed class Particle
        {
            public string path;
            public bool playOnAwake;
            public float simulationSpeed;
        }
        [Serializable] public sealed class Event
        {
            public string path, sourceEvent;
            public float time;
            public bool children;
        }
        [Serializable] public sealed class Sound
        {
            public string path;
            public string[] clipPaths;
            public AudioClip[] clips;
            public float[] weights;
            public float delay, pitchMin, pitchMax, volumeMin, volumeMax, baseVolume;
            public float spatialBlend, pan, doppler, minDistance, maxDistance;
            public int priority, rolloff;
            public bool scenarioAlternativesOmitted;
        }
        [Serializable] public sealed class Entry
        {
            public string tier, sourcePrefab, source, sourceSha256;
            public int minimumAttack, maximumAttack;
            public GameObject prefab;
            public float lifetime;
            public Particle[] particles;
            public Curve[] curves;
            public Event[] events;
            public Sound[] sounds;
        }
        public Entry[] entries;

        // Source ranges use ATK on the attacking entity. A locally absent asset
        // does not qualify for the source controller's no-range-match fallback.
        public Entry Find(int sourceAttack)
        {
            if (entries == null) return null;
            Entry fallback = null;
            foreach (var entry in entries)
            {
                if (entry.tier == "medium") fallback = entry;
                if (sourceAttack >= entry.minimumAttack && sourceAttack <= entry.maximumAttack)
                    return entry;
            }
            if (sourceAttack >= 6 && sourceAttack <= 7) return null;
            return fallback;
        }
    }
}
