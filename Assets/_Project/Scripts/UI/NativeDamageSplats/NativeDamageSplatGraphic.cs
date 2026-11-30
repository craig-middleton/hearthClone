using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // Projects individual recovered meshes/TMP glyphs through the real board camera.
    // UI composition adapts the missing source transparent shader; it is not art.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class NativeDamageSplatGraphic : MaskableGraphic
    {
        public Vector3[] sourcePoints;
        public Vector2[] sourceUV, sourceUV1;
        public Vector4[] sourceGlyphUV0;
        public int[] sourceTriangles;
        public Texture paint;
        public float glyphUnitScale = 1;
        public override Texture mainTexture => paint != null ? paint : Texture2D.whiteTexture;
        Vector3[] projected;
        float sdfScale = 1;

        public void Project(Camera boardCamera, Matrix4x4 pose, float alpha, bool sdf = false)
        {
            if (sourcePoints == null) return;
            if (projected == null || projected.Length != sourcePoints.Length) projected = new Vector3[sourcePoints.Length];
            var canvasCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            for (int i = 0; i < sourcePoints.Length; i++)
            {
                var screen = boardCamera.WorldToScreenPoint(pose.MultiplyPoint3x4(sourcePoints[i]));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screen, canvasCamera, out var local);
                projected[i] = local;
            }
            if (sdf)
            {
                var screen0 = boardCamera.WorldToScreenPoint(pose.MultiplyPoint3x4(Vector3.zero));
                var screen1 = boardCamera.WorldToScreenPoint(pose.MultiplyPoint3x4(Vector3.right));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screen0, canvasCamera, out var a);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screen1, canvasCamera, out var b);
                sdfScale = Vector2.Distance(a, b) * glyphUnitScale;
            }
            var tint = color; tint.a = alpha; color = tint;
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            if (projected == null || sourceTriangles == null) return;
            for (int i = 0; i < projected.Length; i++)
            {
                var vertex = UIVertex.simpleVert;
                vertex.position = projected[i]; vertex.color = color;
                if (sourceGlyphUV0 != null && i < sourceGlyphUV0.Length)
                {
                    // Current TMP puts atlas index in UV0.z and signed SDF scale
                    // in UV0.w. Preserve both; Mesh.uv truncates them to Vector2.
                    var uv = sourceGlyphUV0[i]; uv.w *= sdfScale; vertex.uv0 = uv;
                }
                else vertex.uv0 = sourceUV != null && i < sourceUV.Length ? sourceUV[i] : Vector2.zero;
                if (sourceUV1 != null && i < sourceUV1.Length)
                {
                    // UV1 is current TMP's normalized face/outline mapping,
                    // not the older TMP layout's SDF-scale carrier.
                    vertex.uv1 = sourceUV1[i];
                }
                helper.AddVert(vertex);
            }
            for (int i = 0; i < sourceTriangles.Length; i += 3)
                helper.AddTriangle(sourceTriangles[i], sourceTriangles[i + 1], sourceTriangles[i + 2]);
        }
    }
}
