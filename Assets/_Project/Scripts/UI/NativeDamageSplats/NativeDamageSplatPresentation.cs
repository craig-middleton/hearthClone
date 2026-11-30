using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace HearthstoneClone.UI
{
    public sealed class NativeDamageSplatPresentation : MonoBehaviour
    {
        public NativeDamageSplatLibrary library;
        public RectTransform overlay;
        public Camera boardCamera;
        public int PlayedCount { get; private set; }
        public int ActiveCount => active.Count;
        public int LastSignedDamage { get; private set; }
        public bool LastHero { get; private set; }
        public string LastDisplayText { get; private set; }
        public Matrix4x4 LastActorPose { get; private set; }
        public sealed class Playback
        {
            public int SignedDamage { get; }
            public bool Hero { get; }
            public string DisplayText { get; }
            public Matrix4x4 ActorPose { get; internal set; }
            public float Age { get; internal set; }
            public bool Active { get; internal set; }
            internal Playback(int damage, bool hero, string text)
            { SignedDamage = damage; Hero = hero; DisplayText = text; Active = true; }
        }
        public IReadOnlyList<Playback> RecentSplats => recent;
        sealed class Splat
        {
            public GameObject root;
            public NativeDamageSplatGraphic paint, text;
            public Material textMaterial;
            public Matrix4x4 actor, rootTransform, textTransform;
            public Func<Vector2> follow;
            public Func<Matrix4x4?> actorPose;
            public bool hero;
            public float age;
            public bool latest;
            public bool yielded;
            public Playback playback;
        }
        readonly List<Splat> active = new List<Splat>();
        readonly List<Playback> recent = new List<Playback>();

        public bool TryShow(int signedDamage, bool hero, Vector2 screenPosition,
            Func<Vector2> follow = null, Func<Matrix4x4?> actorPose = null)
        {
            if (!isActiveAndEnabled || library == null || overlay == null || boardCamera == null ||
                library.font == null || library.textMaterial == null || signedDamage == 0) return false;
            var definition = hero ? library.hero : library.minion;
            var shape = signedDamage < 0 ? definition?.heal : definition?.standard;
            if (shape == null || shape.texture == null || shape.points == null) return false;
            var actor = actorPose?.Invoke();
            if (!actor.HasValue)
            {
                if (!TryAnchor(screenPosition, hero, out var initial)) return false;
                actor = initial;
            }

            var splat = new Splat { root = Rect("Original damage splat", overlay).gameObject,
                actor = actor.Value, rootTransform = definition.rootTransform, hero = hero, follow = follow, actorPose = actorPose };
            try
            {
                // Existing held targets sort1 and areaVFX sort10. Keep source
                // feedback above both in the overlay compatibility compositor.
                // This numeric Canvas order is not claimed as an original value.
                var canvas = splat.root.AddComponent<Canvas>();
                canvas.overrideSorting = true; canvas.sortingOrder = 11;
                var parentCanvas = overlay.GetComponentInParent<Canvas>();
                if (parentCanvas != null) canvas.sortingLayerID = parentCanvas.sortingLayerID;
                canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
                splat.paint = Rect(shape.source, splat.root.transform).gameObject.AddComponent<NativeDamageSplatGraphic>();
                splat.paint.raycastTarget = false; splat.paint.sourcePoints = shape.points;
                splat.paint.sourceUV = shape.uv; splat.paint.sourceTriangles = shape.triangles;
                splat.paint.paint = shape.texture; splat.paint.color = shape.color;
                string text = signedDamage < 0 ? "+" + (-(long)signedDamage) : "-" + signedDamage;
                BuildText(splat, definition, text);
                splat.playback = new Playback(signedDamage, hero, text);
                // Source one-frame async yield starts at scale zero; no blocking task
                // is held for the continuing 2s delay / 1s fade / .1s cleanup tail.
                foreach (var prior in active) prior.latest = false;
                splat.latest = true;
                LastSignedDamage = signedDamage; LastHero = hero; LastDisplayText = text;
                Project(splat, 0); active.Add(splat); PlayedCount++;
                recent.Add(splat.playback); if (recent.Count > 128) recent.RemoveAt(0);
                return true;
            }
            catch
            {
                Dispose(splat); throw;
            }
        }

        static RectTransform Rect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero; return rect;
        }
        void BuildText(Splat splat, NativeDamageSplatLibrary.Definition definition, string value)
        {
            var rect = Rect("Original Belwe outline glyph generator", splat.root.transform);
            var generator = rect.gameObject.AddComponent<TextMeshProUGUI>();
            try
            {
                generator.raycastTarget = false; generator.font = library.font;
                generator.fontSharedMaterial = library.textMaterial; generator.fontSize = definition.fontSize;
                generator.text = value; generator.alignment = TextAlignmentOptions.Center;
                generator.textWrappingMode = TextWrappingModes.NoWrap;
                generator.overflowMode = TextOverflowModes.Overflow;
                generator.enableAutoSizing = false; generator.richText = false; generator.color = definition.textColor;
                generator.ForceMeshUpdate(true, true);
                var mesh = generator.mesh;
                var points = mesh.vertices; var center = generator.textBounds.center;
                // UberText.SetupTextAndCharacterSize uses m_CharacterSize*.01;
                // TextMesh's font pixels use a further .1 unit convention. TMP
                // supplies safe glyph geometry from the exact original TTF here.
                float size = definition.characterSize * .001f;
                var bounds = generator.textBounds.size;
                int steps = 0;
                while ((bounds.x * size > definition.width || bounds.y * size > definition.height) && steps++ < 40)
                    size = Mathf.Max(definition.minimumCharacterSize * .001f, size * .95f);
                for (int i = 0; i < points.Length; i++) points[i] = (points[i] - center) * size;
                splat.text = Rect("Original Belwe damage text", splat.root.transform).gameObject.AddComponent<NativeDamageSplatGraphic>();
                splat.text.raycastTarget = false; splat.text.sourcePoints = points;
                var glyphUV = new List<Vector4>(); mesh.GetUVs(0, glyphUV);
                splat.text.sourceGlyphUV0 = glyphUV.ToArray(); splat.text.sourceUV1 = mesh.uv2;
                splat.text.sourceTriangles = mesh.triangles; splat.text.paint = library.font.atlasTexture;
                splat.text.glyphUnitScale = size;
                splat.text.color = definition.textColor;
                splat.textMaterial = new Material(library.textMaterial);
                splat.text.material = splat.textMaterial;
                splat.textTransform = definition.textTransform;
            }
            finally
            {
                generator.enabled = false; generator.canvasRenderer.Clear();
                rect.gameObject.SetActive(false); Destroy(rect.gameObject);
            }
        }
        bool TryAnchor(Vector2 screen, bool hero, out Matrix4x4 pose)
        {
            // Original actors are world-space; the existing hero HUD has no Card
            // actor, so use its accepted screen point and source board-height plane.
            var ray = boardCamera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.up, new Vector3(0, hero ? 2.48f : 1.3304632f, 0));
            if (!plane.Raycast(ray, out float distance)) { pose = default; return false; }
            pose = Matrix4x4.TRS(ray.GetPoint(distance), Quaternion.identity, Vector3.one); return true;
        }
        void LateUpdate()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var splat = active[i];
                if (!splat.yielded) { splat.yielded = true; continue; }
                splat.age += Time.deltaTime;
                if (splat.age >= library.fadeDelay + library.cleanupDelay)
                { Dispose(splat); active.RemoveAt(i); continue; }
                var pose = splat.actorPose?.Invoke();
                if (pose.HasValue) splat.actor = pose.Value;
                else if (splat.follow != null && TryAnchor(splat.follow(), splat.hero, out var anchor)) splat.actor = anchor;
                Project(splat, splat.age);
            }
        }
        void Project(Splat splat, float age)
        {
            if (splat.latest) LastActorPose = splat.actor;
            splat.playback.ActorPose = splat.actor; splat.playback.Age = age;
            var pose = splat.actor * splat.rootTransform * Matrix4x4.Scale(Vector3.one * NativeDamageSplatLibrary.SourceElastic(age / library.scaleDuration));
            float opacity = NativeDamageSplatLibrary.SourceOpacity(age, library.fadeDelay, library.fadeDuration);
            splat.paint.Project(boardCamera, pose, opacity);
            splat.text.Project(boardCamera, pose * splat.textTransform, opacity, true);
        }
        void Dispose(Splat splat)
        {
            if (splat.playback != null) splat.playback.Active = false;
            if (splat.root != null) { splat.root.SetActive(false); Destroy(splat.root); }
            if (splat.textMaterial != null) Destroy(splat.textMaterial);
        }
        public void ResetEffects()
        {
            foreach (var splat in active) Dispose(splat);
            active.Clear(); recent.Clear(); PlayedCount = 0; LastSignedDamage = 0;
            LastHero = false; LastDisplayText = null; LastActorPose = default;
        }
        void OnDisable() => ResetEffects();
        void OnDestroy() => ResetEffects();
    }
}
