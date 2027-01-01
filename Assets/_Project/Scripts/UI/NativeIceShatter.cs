using UnityEngine;

namespace HearthstoneClone.UI
{
    // A thaw finishes at its original board position even if the view is rebuilt.
    public sealed class NativeIceShatter : MonoBehaviour
    {
        ParticleSystem shards;
        AudioSource voice;

        internal static void Play(GameObject prefab, Transform actor, Transform board,
            AudioClip[] sounds, System.Random random)
        {
            var root = Instantiate(prefab, actor, false);
            root.transform.SetParent(board, true);
            var effect = root.AddComponent<NativeIceShatter>();
            effect.shards = root.transform.Find("GameObjectContainer/FX_Shatter").GetComponent<ParticleSystem>();
            effect.shards.Play(true);
            effect.voice = root.GetComponentInChildren<AudioSource>();
            if (effect.voice != null && sounds != null && sounds.Length > 0)
            {
                effect.voice.clip = sounds[random.Next(sounds.Length)];
                effect.voice.pitch = 1f + .2f * (float)random.NextDouble();
                effect.voice.Play();
            }
        }

        void Update()
        {
            if (!shards.IsAlive(true) && (voice == null || !voice.isPlaying))
                Destroy(gameObject);
        }

        void OnDisable() => Destroy(gameObject);
    }
}
