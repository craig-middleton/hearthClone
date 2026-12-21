using UnityEngine;

namespace HearthstoneClone.UI
{
    // Lives inside the match UI; the native hierarchy stays in world space.
    [ExecuteAlways]
    public class NativeBoardPresentation : MonoBehaviour
    {
        public GameObject boardRoot;
        public Camera boardCamera;
        public const float NativeVerticalFieldOfView = 34.870445f;
        public const float ReferenceAspect = 16f / 9f;
        [Tooltip("Preserve the reference board's vertical framing with a height-matched UI canvas.")]
        public bool matchReferenceHeight;

        void OnEnable()
        {
            if (boardRoot != null) boardRoot.SetActive(true);
            FitCamera();
        }

        void OnDisable()
        {
            if (boardRoot != null) boardRoot.SetActive(false);
        }

        public void ResetInteractions()
        {
            if (boardRoot == null) return;
            // Reuse the normal stop/restore/start hooks without disabling the camera,
            // the board itself or unrelated match presenters.
            foreach (var corner in boardRoot.GetComponentsInChildren<NativeCornerInteractions>())
                Restart(corner);
            foreach (var chimney in boardRoot.GetComponentsInChildren<NativeChimneyInteraction>())
                Restart(chimney);
        }

        static void Restart(MonoBehaviour interaction)
        {
            if (!interaction.isActiveAndEnabled) return;
            interaction.enabled = false;
            interaction.enabled = true;
        }

        void LateUpdate() => FitCamera();

        public void FitCamera()
        {
            if (boardCamera == null) return;
            boardCamera.ResetAspect();
            // Older scenes retain Expand; the reference scene preserves vertical framing.
            float widthFit = matchReferenceHeight?1f:Mathf.Max(1f, ReferenceAspect / boardCamera.aspect);
            boardCamera.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(
                NativeVerticalFieldOfView * Mathf.Deg2Rad * .5f) * widthFit) * Mathf.Rad2Deg;
        }
    }
}
