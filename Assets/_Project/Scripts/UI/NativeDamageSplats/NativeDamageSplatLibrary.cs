using System;
using TMPro;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Original mesh/text transforms and paint; no original gameplay component runs.
    public sealed class NativeDamageSplatLibrary : ScriptableObject
    {
        [Serializable] public sealed class Shape
        {
            public string source;
            public Vector3[] points;
            public Vector2[] uv;
            public int[] triangles;
            public Texture texture;
            public Color color = Color.white;
        }
        [Serializable] public sealed class Definition
        {
            public string source;
            public Shape standard, heal;
            public Matrix4x4 rootTransform;
            public Matrix4x4 textTransform;
            public float fontSize, characterSize, minimumCharacterSize, width, height;
            public Color textColor = Color.white;
        }
        public Definition minion, hero;
        public TMP_FontAsset font;
        public Material textMaterial;
        public float scaleDuration = 1, fadeDelay = 2, fadeDuration = 1, cleanupDelay = 1.1f;

        // Blizzard.T5.iTween.dll iTween.easeOutElastic IL0000-0092, start0/end1.
        public static float SourceElastic(float progress)
        {
            if (progress <= 0) return 0;
            if (progress >= 1) return 1;
            return Mathf.Pow(2, -10 * progress) * Mathf.Sin((progress - .075f) * 6.283185f / .3f) + 1;
        }
        // FadeTo uses default easeOutExpo; retain the source's non-special endpoint.
        public static float SourceOpacity(float elapsed, float delay = 2, float duration = 1)
            => elapsed <= delay ? 1 : Mathf.Pow(2, -10 * Mathf.Clamp01((elapsed - delay) / duration));
    }
}
