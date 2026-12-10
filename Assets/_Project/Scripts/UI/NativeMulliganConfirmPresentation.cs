using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace HearthstoneClone.UI
{
    // Original ordinary NormalButton actor; overlay Button retains game input.
    // Original source runtime pose, mesh depth, text/hover anchors are preserved.
    public sealed class NativeMulliganConfirmPresentation : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public Button input;
        public Camera boardCamera;
        public Transform actor,buttonBody,mouseOverBone;
        public Renderer body;
        public Transform glow;
        public NativeMulliganConfirmSurface paint;
        public NativeDamageSplatGraphic caption;
        public Transform textAnchor;
        Vector3 restingBody;
        bool hovered;
        void Awake(){if(buttonBody!=null)restingBody=buttonBody.localPosition;}
        void OnDisable(){hovered=false;if(actor!=null)actor.gameObject.SetActive(false);}
        public void OnPointerEnter(PointerEventData e){if(input!=null&&input.IsInteractable())hovered=true;}
        public void OnPointerExit(PointerEventData e){hovered=false;}
        void LateUpdate()
        {
            if(actor==null||input==null||boardCamera==null)return;
            actor.gameObject.SetActive(input.gameObject.activeInHierarchy);
            if(!actor.gameObject.activeSelf)return;
            // NormalButton.OnOver copies world position only; OnOut restores localpos.
            if(hovered&&input.IsInteractable())buttonBody.position=mouseOverBone.position;
            else buttonBody.localPosition=restingBody;
            // Project the original collider rather than keeping the legacy170x85 rect.
            Vector3 center=new Vector3(0,0,0);var min=new Vector2(float.MaxValue,float.MaxValue);var max=new Vector2(float.MinValue,float.MinValue);
            for(int i=0;i<8;i++)
            {
                var corner=new Vector3((i&1)==0?-.95f:.95f,(i&2)==0?-.45f:.45f,(i&4)==0?-.14f:.14f);
                var p=(Vector2)boardCamera.WorldToScreenPoint(actor.TransformPoint(center+corner));
                min=Vector2.Min(min,p);max=Vector2.Max(max,p);
            }
            var rect=(RectTransform)input.transform;var canvas=input.GetComponentInParent<Canvas>().rootCanvas;
            rect.position=(min+max)*.5f;rect.sizeDelta=(max-min)/canvas.scaleFactor;
            // Existing heroes/shade are overlay UI. Project the full source mesh
            // and glyph geometry into that same composition, retaining 3D pose.
            paint.Render(boardCamera,body.transform,glow);
            caption.Project(boardCamera,textAnchor.localToWorldMatrix,1,true);
        }
    }
}
