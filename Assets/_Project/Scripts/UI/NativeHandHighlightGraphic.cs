using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // The original highlight plane has separate planar and perimeter UVs. A quad
    // cannot retain its authored radial coordinates or vertex-red flare weight.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class NativeHandHighlightGraphic : MaskableGraphic
    {
        public NativeCardMesh definition;
        public Color[] sourceColors;
        float sourceSeed;
        public float SourceSeed => sourceSeed;
        public override Texture mainTexture => definition != null && definition.paint != null
            ? definition.paint : Texture2D.blackTexture;

        protected override void Awake()
        {
            base.Awake();
            // Source HighlightRender chooses one Random.value per actor. Keep it
            // through readiness enable cycles without making a material instance.
            sourceSeed = Random.value;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            raycastTarget = false;
            EnsureChannels();
        }

        protected override void OnCanvasHierarchyChanged()
        {
            base.OnCanvasHierarchyChanged();
            EnsureChannels();
        }

        void EnsureChannels()
        {
            if (canvas == null) return;
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            var root = canvas.rootCanvas;
            if (root != null) root.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            var data = definition;
            if (data == null || data.points == null || data.uv == null || data.secondaryUV == null ||
                data.triangles == null || sourceColors == null || data.uv.Length != data.points.Length ||
                data.secondaryUV.Length != data.points.Length || sourceColors.Length != data.points.Length) return;

            // Same 180x270 card-space convention as NativeCardLayer. The parent
            // NativeCardFace applies the existing card/hand transform unchanged.
            var rect = rectTransform.rect;
            float scale = Mathf.Min(rect.width / 180, rect.height / 270);
            bool normals = data.sourceNormals != null && data.sourceNormals.Length == data.points.Length;
            for (int i = 0; i < data.points.Length; i++)
            {
                var vertex = UIVertex.simpleVert;
                vertex.position = rect.center + data.points[i] * scale;
                vertex.uv0 = data.uv[i];
                vertex.uv1 = new Vector4(data.secondaryUV[i].x, data.secondaryUV[i].y, sourceSeed, 0);
                vertex.color = sourceColors[i] * color;
                vertex.normal = normals ? data.sourceNormals[i] : Vector3.back;
                helper.AddVert(vertex);
            }
            for (int i = 0; i < data.triangles.Length; i += 3)
                helper.AddTriangle(data.triangles[i], data.triangles[i + 1], data.triangles[i + 2]);
        }
    }
}
