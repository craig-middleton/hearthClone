using System.Collections.Generic;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Independent world-space tails. Combat action timing remains with the caller.
    public sealed class NativeAttackImpacts : MonoBehaviour
    {
        public NativeAttackImpactLibrary library;
        public Transform boardRoot;
        public int ActiveCount => active.Count;
        public int PlayedCount { get; private set; }
        public int MissingTierCount { get; private set; }
        public string LastPlayedTier { get; private set; }

        sealed class Live
        {
            public GameObject root;
            public NativeAttackImpactLibrary.Entry entry;
            public float age;
            public bool[] events, sounds;
            public Renderer[] renderers;
            public AudioSource[] audio;
        }
        readonly List<Live> active = new List<Live>();
        MaterialPropertyBlock paint;

        static Transform At(Transform root, string path) => string.IsNullOrEmpty(path) ? root : root.Find(path);

        public bool TryPlay(int sourceAttack, Vector3 sourceCardPosition, Vector3 targetCardPosition)
        {
            if (!isActiveAndEnabled) return false;
            var entry = library != null ? library.Find(sourceAttack) : null;
            if (entry == null || entry.prefab == null || boardRoot == null)
            {
                if (sourceAttack >= 6 && sourceAttack <= 7) MissingTierCount++;
                return false;
            }
            Vector3 direction = targetCardPosition - sourceCardPosition;
            if (direction.sqrMagnitude < Mathf.Epsilon) return false;
            // A block created while the component was installed in Edit mode
            // must not carry its native handle into the runtime lifecycle.
            if (active.Count == 0 || paint == null) paint = new MaterialPropertyBlock();
            var live = new Live { entry = entry };
            try
            {
                live.root = Instantiate(entry.prefab, boardRoot, false);
                var root = live.root;
                root.name = "Original attack impact " + entry.tier;
                // Original AttackSpellController.ActivateImpactEffects world placement.
                root.transform.position = targetCardPosition;
                root.transform.rotation = Quaternion.LookRotation(direction);
                foreach (var particle in root.GetComponentsInChildren<ParticleSystem>(true))
                    particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                foreach (var particle in entry.particles)
                {
                    var system = At(root.transform, particle.path).GetComponent<ParticleSystem>();
                    var main = system.main;
                    main.simulationSpeed = particle.simulationSpeed;
                    if (particle.playOnAwake) system.Play(false);
                }
                live.events = new bool[entry.events.Length];
                live.sounds = new bool[entry.sounds.Length];
                live.renderers = new Renderer[entry.curves.Length];
                live.audio = new AudioSource[entry.sounds.Length];
                for (int i = 0; i < live.renderers.Length; i++)
                    live.renderers[i] = At(root.transform, entry.curves[i].path).GetComponent<Renderer>();
                for (int i = 0; i < live.audio.Length; i++)
                {
                    var sound = entry.sounds[i];
                    var audio = At(root.transform, sound.path).gameObject.AddComponent<AudioSource>();
                    audio.playOnAwake = false;
                    audio.spatialBlend = sound.spatialBlend;
                    audio.panStereo = sound.pan;
                    audio.dopplerLevel = sound.doppler;
                    audio.minDistance = sound.minDistance;
                    audio.maxDistance = sound.maxDistance;
                    audio.priority = sound.priority;
                    audio.rolloffMode = (AudioRolloffMode)sound.rolloff;
                    live.audio[i] = audio;
                }
                Apply(live); // Source events at frame zero must run at contact.
                active.Add(live);
                PlayedCount++;
                LastPlayedTier = entry.tier;
                return true;
            }
            catch
            {
                active.Remove(live);
                Release(live);
                throw;
            }
        }

        void Update()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var live = active[i];
                if (live.root == null) { active.RemoveAt(i); continue; }
                try
                {
                    live.age += Time.deltaTime;
                    Apply(live);
                }
                catch
                {
                    // A failed tail cannot remain active and repeat the same
                    // exception every frame, or leave its audio unowned.
                    active.RemoveAt(i);
                    Release(live);
                    throw;
                }
                if (live.age >= live.entry.lifetime)
                {
                    Release(live);
                    active.RemoveAt(i);
                }
            }
        }

        void Apply(Live live)
        {
            if (paint == null) paint = new MaterialPropertyBlock();
            for (int i = 0; i < live.events.Length; i++)
            {
                var command = live.entry.events[i];
                if (live.events[i] || live.age < command.time) continue;
                At(live.root.transform, command.path).GetComponent<ParticleSystem>().Play(command.children);
                live.events[i] = true;
            }
            for (int i = 0; i < live.sounds.Length; i++)
            {
                var sound = live.entry.sounds[i];
                if (live.sounds[i] || live.age < sound.delay) continue;
                float total = 0;
                foreach (float weight in sound.weights) total += weight;
                float pick = Random.value * total;
                int index = sound.weights.Length - 1;
                for (int j = 0; j < sound.weights.Length; j++)
                { pick -= sound.weights[j]; if (pick <= 0) { index = j; break; } }
                var audio = live.audio[i];
                audio.clip = sound.clips[index];
                audio.pitch = Random.Range(sound.pitchMin, sound.pitchMax);
                audio.volume = sound.baseVolume * Random.Range(sound.volumeMin, sound.volumeMax);
                audio.Play();
                live.sounds[i] = true;
            }
            for (int i = 0; i < live.renderers.Length; i++)
            {
                var renderer = live.renderers[i];
                var curve = live.entry.curves[i];
                // Preparation admits only the evidenced Material._Color.a channel.
                renderer.GetPropertyBlock(paint);
                Color color = renderer.sharedMaterial.GetColor("_Color");
                color.a = curve.curve.Evaluate(live.age);
                paint.SetColor("_Color", color);
                renderer.SetPropertyBlock(paint);
                paint.Clear();
            }
        }

        void Release(Live live)
        {
            if (live.root == null) return;
            // Includes a source added just before setup failed, before it could
            // be entered into the completed per-sound array.
            foreach (var audio in live.root.GetComponentsInChildren<AudioSource>(true)) audio.Stop();
            live.root.SetActive(false);
            Destroy(live.root);
        }
        public void ResetEffects()
        {
            foreach (var live in active) Release(live);
            active.Clear();
            PlayedCount = 0;
            MissingTierCount = 0;
            LastPlayedTier = null;
        }
        void OnEnable() { paint = new MaterialPropertyBlock(); }
        void OnDisable() { ResetEffects(); paint = null; }
        void OnDestroy() => ResetEffects();
    }
}
