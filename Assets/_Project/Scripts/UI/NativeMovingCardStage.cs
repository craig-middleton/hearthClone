using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
namespace HearthstoneClone.UI
{
    // Card-only offscreen pass. Normal Canvas rendering preserves TMP geometry,
    // stencil pop instructions and perspective-correct UVs. The transparent output
    // joins the existing UI above its ambient multiplier; no board art is captured.
    public sealed class NativeMovingCardStage : IDisposable
    {
        public GameObject Root { get; private set; }
        public Camera Camera { get; private set; }
        public RawImage Display { get; private set; }
        public RenderTexture Target { get; private set; }
        public Vector3 Offset { get; }
        readonly Material composite;
        const int Layer = 29;
        public NativeMovingCardStage(Transform overlayParent, Camera source, int slot)
        {
            Offset = new Vector3(2000 + slot * 2000, 2000, 2000);
            Root = new GameObject("Owned moving-card capture stage");
            Root.transform.position = Offset;
            var camera = new GameObject("Owned moving-card camera", typeof(Camera), typeof(UniversalAdditionalCameraData));
            camera.transform.SetParent(Root.transform, false);
            Camera = camera.GetComponent<Camera>();
            Camera.GetUniversalAdditionalCameraData().SetRenderer(1);
            var image = new GameObject("Owned moving-card overlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            image.transform.SetParent(overlayParent, false);
            Display = image.GetComponent<RawImage>(); Display.raycastTarget = false;
            composite = new Material(Shader.Find("HearthClone/UI/Original Confirm Composite")) { hideFlags = HideFlags.HideAndDontSave };
            Display.material = composite;
            var rect = Display.rectTransform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            Sync(source);
        }
        public void Attach(GameObject card)
        {
            card.transform.SetParent(Root.transform, false);
            foreach (var t in card.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
            var canvas = card.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace; canvas.worldCamera = Camera;
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal;
        }
        public void Sync(Camera source)
        {
            if (Root == null || source == null) return;
            Camera.CopyFrom(source);
            Camera.transform.SetPositionAndRotation(source.transform.position + Offset, source.transform.rotation);
            Camera.cullingMask = 1 << Layer; Camera.clearFlags = CameraClearFlags.SolidColor; Camera.backgroundColor = Color.clear;
            Camera.allowHDR = true; Camera.allowMSAA = false; Camera.depth = source.depth - 1;
            Camera.rect = new Rect(0, 0, 1, 1);
            int width = Mathf.Max(1, Screen.width), height = Mathf.Max(1, Screen.height);
            // Match the safe GameView budget, including accidental oversized windows.
            float fit = Mathf.Min(1, Mathf.Sqrt(2236962f / ((float)width * height)));
            width = Mathf.Max(1, Mathf.FloorToInt(width * fit)); height = Mathf.Max(1, Mathf.FloorToInt(height * fit));
            if (Target == null || Target.width != width || Target.height != height)
            {
                ReleaseTarget();
                Target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
                { name = "Owned moving-card colour and stencil", hideFlags = HideFlags.HideAndDontSave, antiAliasing = 1, filterMode = FilterMode.Bilinear };
                Target.Create(); Display.texture = Target;
            }
            Camera.targetTexture = Target; Camera.enabled = true;
            // CopyFrom retains the source custom projection, including mulligan fit.
            Camera.projectionMatrix = source.projectionMatrix;
        }
        void ReleaseTarget()
        {
            if (Target == null) return;
            if (Camera != null) Camera.targetTexture = null;
            if (Display != null) Display.texture = null;
            Target.Release(); UnityEngine.Object.Destroy(Target); Target = null;
        }
        public void Dispose()
        {
            if (Camera != null) Camera.enabled = false;
            ReleaseTarget();
            if (Display != null) { Display.gameObject.SetActive(false); UnityEngine.Object.Destroy(Display.gameObject); Display = null; }
            if (Root != null) { Root.SetActive(false); UnityEngine.Object.Destroy(Root); Root = null; }
            UnityEngine.Object.Destroy(composite); Camera = null;
        }
    }
}
