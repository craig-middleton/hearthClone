using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // A button-sized offscreen composition preserves source perspective and depth.
    // The target stores opaque body coverage plus additive light outside that body.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class NativeMulliganConfirmSurface : MaskableGraphic
    {
        public Mesh bodyMesh, glowMesh;
        public Texture paint;
        public Material sourceMaterial;
        public Vector4 bodyTextureST = new Vector4(.95f, .95f, .025f, .025f);
        public Color glowTint = new Color(.053825453f, .11775625f, .27450982f, .7019608f);
        public RenderTexture Target => target;
        public Rect ScreenBounds => screenBounds;
        public Vector2 presentationOffset; // Pixel-space group framing; normally zero.
        public override Texture mainTexture => target != null ? target : Texture2D.blackTexture;

        RenderTexture target;
        CommandBuffer commands;
        MaterialPropertyBlock properties;
        Rect screenBounds;

        public void Render(Camera camera, Transform body, Transform glow)
        {
            if (!isActiveAndEnabled || camera == null || body == null || glow == null ||
                bodyMesh == null || glowMesh == null || paint == null || sourceMaterial == null) return;
            var block=new MaterialPropertyBlock();block.SetTexture("_MainTex",paint);block.SetVector("_BodyTextureST",bodyTextureST);block.SetColor("_TintColor",glowTint);
            var list=new List<NativeMulliganParticleSet.Draw>{new NativeMulliganParticleSet.Draw{mesh=bodyMesh,pose=body.localToWorldMatrix,material=sourceMaterial,properties=block},new NativeMulliganParticleSet.Draw{mesh=glowMesh,pose=glow.localToWorldMatrix,material=sourceMaterial,properties=block,pass=1}};
            RenderDraws(camera,list);
        }
        public void RenderDraws(Camera camera,List<NativeMulliganParticleSet.Draw> list)
        {
            if(!isActiveAndEnabled||camera==null||list.Count==0)return;
            var min = new Vector2(float.MaxValue,float.MaxValue);var max=new Vector2(float.MinValue,float.MinValue);
            foreach(var draw in list)Include(camera,draw.pose,draw.mesh.bounds,ref min,ref max);
            // Whole pixels retain a one-to-one screen sampling grid and avoid edge crop.
            min = new Vector2(Mathf.Floor(min.x) - 2, Mathf.Floor(min.y) - 2);
            max = new Vector2(Mathf.Ceil(max.x) + 2, Mathf.Ceil(max.y) + 2);
            int width = Mathf.CeilToInt(Mathf.Max(1,max.x-min.x)/32)*32;
            int height = Mathf.CeilToInt(Mathf.Max(1,max.y-min.y)/32)*32;
            // Particle bounds vary each frame. Grow in buckets; release on disable.
            if(target!=null){width=Mathf.Max(width,target.width);height=Mathf.Max(height,target.height);}
            max=min+new Vector2(width,height);
            if (width > SystemInfo.maxTextureSize || height > SystemInfo.maxTextureSize) return;
            screenBounds = new Rect(min, max - min);
            EnsureTarget(width, height);
            var canvasCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            var parent = (RectTransform)rectTransform.parent;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenBounds.center+presentationOffset, canvasCamera, out var center);
            rectTransform.anchorMin = rectTransform.anchorMax = parent.pivot;
            rectTransform.pivot = Vector2.one * .5f;
            rectTransform.anchoredPosition = center;
            rectTransform.sizeDelta = screenBounds.size / (canvas != null ? canvas.rootCanvas.scaleFactor : 1);

            // Crop only the projection viewport; retain original camera geometry/depth.
            var viewport = camera.pixelRect;
            float left = (min.x - viewport.x) / viewport.width * 2 - 1;
            float right = (max.x - viewport.x) / viewport.width * 2 - 1;
            float bottom = (min.y - viewport.y) / viewport.height * 2 - 1;
            float top = (max.y - viewport.y) / viewport.height * 2 - 1;
            var crop = Matrix4x4.identity;
            crop.m00 = 2 / (right - left); crop.m03 = -(right + left) / (right - left);
            crop.m11 = 2 / (top - bottom); crop.m13 = -(top + bottom) / (top - bottom);
            var projection = GL.GetGPUProjectionMatrix(crop * camera.projectionMatrix, true);
            var view = camera.worldToCameraMatrix;
            var oldView = Shader.GetGlobalMatrix("unity_MatrixV");
            var oldProjection = Shader.GetGlobalMatrix("glstate_matrix_projection");
            var oldVP = Shader.GetGlobalMatrix("unity_MatrixVP");
            var oldTarget = RenderTexture.active;
            try
            {
                commands.Clear();
                commands.SetRenderTarget(target);
                commands.SetViewport(new Rect(0, 0, width, height));
                commands.ClearRenderTarget(true, true, Color.clear);
                commands.SetViewProjectionMatrices(view, projection);
                commands.SetGlobalMatrix("unity_MatrixVP", projection * view);
                foreach(var draw in list)commands.DrawMesh(draw.mesh,draw.pose,draw.material,draw.submesh,draw.pass,draw.properties);
                commands.SetViewProjectionMatrices(oldView, oldProjection);
                commands.SetGlobalMatrix("unity_MatrixVP", oldVP);
                Graphics.ExecuteCommandBuffer(commands);
            }
            finally
            {
                RenderTexture.active = oldTarget;
                Shader.SetGlobalMatrix("unity_MatrixV", oldView);
                Shader.SetGlobalMatrix("glstate_matrix_projection", oldProjection);
                Shader.SetGlobalMatrix("unity_MatrixVP", oldVP);
            }
            SetMaterialDirty(); SetVerticesDirty();
        }

        static void Include(Camera camera, Matrix4x4 pose, Bounds bounds, ref Vector2 min, ref Vector2 max)
        {
            for (int i = 0; i < 8; i++)
            {
                var sign = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
                var point = camera.WorldToScreenPoint(pose.MultiplyPoint3x4(bounds.center + Vector3.Scale(bounds.extents, sign)));
                min = Vector2.Min(min, point); max = Vector2.Max(max, point);
            }
        }

        void EnsureTarget(int width, int height)
        {
            if (commands == null) commands = new CommandBuffer { name = "Original Confirm body and settled glow" };
            if (properties == null) properties = new MaterialPropertyBlock();
            if (target != null && target.width == width && target.height == height) return;
            ReleaseTarget();
            target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
            {
                name = "Owned original Confirm surface", hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, antiAliasing = 1
            };
            target.Create();
        }

        void ReleaseTarget()
        {
            if (target == null) return;
            canvasRenderer.SetTexture(null);
            target.Release();
            if (Application.isPlaying) Destroy(target); else DestroyImmediate(target);
            target = null;
        }
        protected override void OnDisable()
        {
            ReleaseTarget(); commands?.Release(); commands = null;
            base.OnDisable();
        }
        protected override void OnDestroy()
        {
            ReleaseTarget(); commands?.Release(); commands = null;
            base.OnDestroy();
        }
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            if (target == null) return;
            var rect = rectTransform.rect; var tint = (Color32)color;
            helper.AddVert(new Vector3(rect.xMin, rect.yMin), tint, Vector2.zero);
            helper.AddVert(new Vector3(rect.xMin, rect.yMax), tint, Vector2.up);
            helper.AddVert(new Vector3(rect.xMax, rect.yMax), tint, Vector2.one);
            helper.AddVert(new Vector3(rect.xMax, rect.yMin), tint, Vector2.right);
            helper.AddTriangle(0, 1, 2); helper.AddTriangle(0, 2, 3);
        }
    }
}
