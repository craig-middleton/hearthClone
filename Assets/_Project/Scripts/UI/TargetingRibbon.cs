using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using HearthstoneClone.Core;
using System.Collections.Generic;

namespace HearthstoneClone.UI
{
    // A curved strip samples the native red targeting texture; it never receives input.
    [RequireComponent(typeof(CanvasRenderer))]
    public class TargetingRibbon : MaskableGraphic
    {
        public Sprite ribbon;
        public Image cursor;
        public Transform source;
        public GameObject hint;
        public NativeTargetingPresentation nativePresentation;
        public Action CancelRequested;
        public override Texture mainTexture => ribbon==null?base.mainTexture:ribbon.texture;
        public bool Visible => enabled;
        public bool HoverValid { get; private set; }
        public Target HoverTarget { get; private set; }
        [NonSerialized] public Vector2? PreviewPointer;
        InputAction cancelAction;
        object aimingOwner;
        Func<Transform> resolveOrigin;
        Func<Target,bool> validTarget;
        Func<bool> keepActive;
        readonly List<RaycastResult> pointerHits=new List<RaycastResult>();
        Vector2 start,end;
        protected override void OnEnable()
        {
            base.OnEnable();if(!Application.isPlaying)return;
            if(cancelAction==null)
            {
                cancelAction=new InputAction("Cancel Targeting",InputActionType.Button);
                cancelAction.AddBinding("<Mouse>/rightButton");cancelAction.AddBinding("<Keyboard>/escape");
                cancelAction.performed+=_=>CancelRequested?.Invoke();
            }
            cancelAction.Enable();
        }
        protected override void OnDisable(){if(cancelAction!=null)cancelAction.Disable();ClearSession();if(nativePresentation!=null)nativePresentation.Clear();base.OnDisable();}
        protected override void OnDestroy(){if(cancelAction!=null)cancelAction.Dispose();base.OnDestroy();}
        public void Show(Transform origin)=>ShowOwned(null,()=>origin,null,null);
        public void ShowOwned(object owner,Func<Transform> origin,Func<Target,bool> accepts,Func<bool> active)
        {
            aimingOwner=owner;resolveOrigin=origin;validTarget=accepts;keepActive=active;
            source=origin?.Invoke();PreviewPointer=null;HoverTarget=null;HoverValid=false;
            raycastTarget=false;
            foreach(var graphic in GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=false;
            enabled=true;
            if(cursor!=null)cursor.enabled=nativePresentation==null;
            if(hint!=null)hint.SetActive(true);
            transform.SetAsLastSibling();SetVerticesDirty();
        }
        public void SetPointer(object owner,Vector2 position)
        {if(Visible&&ReferenceEquals(aimingOwner,owner)){PreviewPointer=position;transform.SetAsLastSibling();}}
        internal bool IsOwnedBy(object owner) => isActiveAndEnabled && ReferenceEquals(aimingOwner, owner);
        public void HideOwned(object owner){if(ReferenceEquals(aimingOwner,owner))Hide();}
        void ClearSession(){source=null;PreviewPointer=null;resolveOrigin=null;validTarget=null;keepActive=null;aimingOwner=null;HoverTarget=null;HoverValid=false;pointerHits.Clear();}
        public void Hide(){enabled=false;ClearSession();if(nativePresentation!=null)nativePresentation.Clear();if(cursor!=null)cursor.enabled=false;if(hint!=null)hint.SetActive(false);}
        Target TargetAt(Vector2 position)
        {
            if(EventSystem.current==null)return null;
            pointerHits.Clear();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=position},pointerHits);
            // Match the real drop classifier's first minion / then first hero precedence.
            FaceView face=null;
            foreach(var hit in pointerHits)
            {
                var minion=hit.gameObject.GetComponentInParent<MinionView>();
                if(minion!=null)return minion.Minion!=null?new Target(minion.Minion):null;
                if(face==null)face=hit.gameObject.GetComponentInParent<FaceView>();
            }
            return face!=null&&face.Player!=null?new Target(face.Player):null;
        }
        void Update()
        {
            if(!enabled)return;
            if(keepActive!=null&&!keepActive()){Hide();return;}
            if(resolveOrigin!=null)source=resolveOrigin();
            if(source==null){Hide();return;}
            Vector2 pointer=PreviewPointer??(Mouse.current!=null?Mouse.current.position.ReadValue():(Vector2)source.position);
            HoverTarget=TargetAt(pointer);
            HoverValid=HoverTarget!=null&&(validTarget!=null?validTarget(HoverTarget):
                (HoverTarget.TargetMinion!=null?!HoverTarget.TargetMinion.IsDead:HoverTarget.TargetPlayer.Health>0));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,source.position,null,out start);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,pointer,null,out end);
            if(cursor!=null)cursor.rectTransform.position=pointer;
            if(nativePresentation!=null)
            {
                nativePresentation.Draw(start,end);
                // Original InputManager.ShowBullseyeIfNeeded uses target legality;
                // TargetReticleManager.ShowBullseye toggles the ring renderer only.
                if(nativePresentation.ring!=null&&nativePresentation.ring.gameObject.activeSelf)
                    nativePresentation.ring.gameObject.SetActive(HoverValid);
            }
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(nativePresentation!=null||source==null||ribbon==null)return;
            Vector2 delta=end-start;if(delta.sqrMagnitude<400)return;
            Vector2 normal=new Vector2(-delta.y,delta.x).normalized;
            Vector2 control=(start+end)*.5f+normal*Mathf.Min(80,delta.magnitude*.15f);
            Vector4 uv=DataUtility.GetOuterUV(ribbon);
            const int steps=32;
            for(int i=0;i<=steps;i++)
            {
                float t=i/(float)steps;Vector2 point=(1-t)*(1-t)*start+2*(1-t)*t*control+t*t*end;
                Vector2 tangent=(2*(1-t)*(control-start)+2*t*(end-control)).normalized;
                Vector2 side=new Vector2(-tangent.y,tangent.x)*(6+4*t);
                vh.AddVert(point-side,color,new Vector2(Mathf.Lerp(uv.x,uv.z,t),uv.y));
                vh.AddVert(point+side,color,new Vector2(Mathf.Lerp(uv.x,uv.z,t),uv.w));
                if(i>0){int n=i*2;vh.AddTriangle(n-2,n-1,n);vh.AddTriangle(n-1,n+1,n);}
            }
            Vector2 direction=(end-control).normalized;Vector2 wing=new Vector2(-direction.y,direction.x)*22;
            int head=vh.currentVertCount;vh.AddVert(end+direction*18,color,new Vector2(uv.x,uv.y));
            vh.AddVert(end-direction*20+wing,color,new Vector2(uv.z,uv.y));vh.AddVert(end-direction*20-wing,color,new Vector2(uv.z,uv.w));vh.AddTriangle(head,head+1,head+2);
        }
    }
}
