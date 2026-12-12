using System;
using HearthstoneClone.Cards;
using UnityEngine;
using UnityEngine.UI;
namespace HearthstoneClone.UI
{
 // The same recovered layered card used by normal draws. A camera-space affine
 // bridge projects every vertex through the scoped mulligan projector without
 // enabling a second camera or changing the normal board camera.
 public sealed class NativeOpeningCardVisual : IDisposable
 {
  const float Units=180f/2.17f;
  static readonly Vector3 Center=new Vector3(-.055f,0,.041f);
  static readonly Quaternion Plane=Quaternion.Euler(90,0,0);
  readonly GameObject bridge,root,front,back;
  readonly Camera renderCamera;
  CanvasGroup hidden;float oldAlpha;bool oldBlocks,oldInteractable;
  CardView target;
  public CardInstance Card {get;}
  public GameObject Root=>root;
  public NativeOpeningCardVisual(CardView view,Camera camera)
  {
   Card=view.Card;renderCamera=camera;
   bridge=new GameObject("Owned opening projection bridge");
   root=new GameObject("Original opening card",typeof(RectTransform),typeof(Canvas));root.transform.SetParent(bridge.transform,false);root.layer=camera.gameObject.layer;
   var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=camera;
   canvas.additionalShaderChannels=AdditionalCanvasShaderChannels.TexCoord1|AdditionalCanvasShaderChannels.Normal;
   ((RectTransform)root.transform).sizeDelta=new Vector2(180,270);
   front=Snapshot(view,false);back=Snapshot(view,true);back.transform.localRotation=Quaternion.Euler(0,180,0);
   Hide(view);
  }
  GameObject Snapshot(CardView view,bool rear)
  {
   var clone=UnityEngine.Object.Instantiate(view.gameObject,root.transform,false);clone.name=rear?"Original opening card back":"Original opening layered front";
   var r=(RectTransform)clone.transform;r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;r.sizeDelta=new Vector2(180,270);r.localPosition=new Vector3(Center.x*Units,Center.z*Units,0);r.localScale=Vector3.one;r.localRotation=Quaternion.identity;
   clone.GetComponent<CardView>().SetCard(view.Card,faceDown:rear);
   foreach(var b in clone.GetComponents<Behaviour>())if(b is CardView||b is CardHoverFan||b is Selectable||b is NativeHandCardPresentation)b.enabled=false;
   foreach(var g in clone.GetComponentsInChildren<Graphic>(true))g.raycastTarget=false;
   var group=clone.GetComponent<CanvasGroup>();if(group==null)group=clone.AddComponent<CanvasGroup>();group.alpha=1;group.interactable=false;group.blocksRaycasts=false;return clone;
  }
  public void Hide(CardView view,bool selectable=false)
  {
   if(target!=view){Restore();target=view;hidden=view.GetComponent<CanvasGroup>();if(hidden==null)hidden=view.gameObject.AddComponent<CanvasGroup>();oldAlpha=hidden.alpha;oldBlocks=hidden.blocksRaycasts;oldInteractable=hidden.interactable;}
   hidden.alpha=0;hidden.blocksRaycasts=selectable;hidden.interactable=selectable;
  }
  public void Pose(Camera projection,Vector3 position,Quaternion rotation,Vector3 scale,bool visible,bool selectable=false)
  {
   bridge.transform.SetPositionAndRotation(renderCamera.transform.position,renderCamera.transform.rotation);
   float ratio=Mathf.Tan(renderCamera.fieldOfView*Mathf.Deg2Rad*.5f)/Mathf.Tan(projection.fieldOfView*Mathf.Deg2Rad*.5f);
   bridge.transform.localScale=new Vector3(ratio,ratio,1);
   root.transform.localPosition=Quaternion.Inverse(projection.transform.rotation)*(position-projection.transform.position);
   root.transform.localRotation=Quaternion.Inverse(projection.transform.rotation)*rotation*Plane;
   // The original card's Y thickness is irrelevant to the existing layered plane.
   root.transform.localScale=new Vector3(scale.x,scale.z,scale.y)/Units;
   root.SetActive(visible);bool face=Vector3.Dot(rotation*Vector3.up,projection.transform.position-position)>=0;
   front.SetActive(face);back.SetActive(!face);
   foreach(var marker in front.GetComponentsInChildren<NativeMulliganCard>(true))if(marker.readyOutline!=null)marker.readyOutline.enabled=selectable;
  }
  public void Selection(CardView view,bool ready)
  {
   var original=view.GetComponent<NativeMulliganCard>();var marker=front.GetComponent<NativeMulliganCard>();
   if(original==null||marker==null)return;
   bool selected=original.cross!=null&&original.cross.activeSelf;
   marker.SetSelected(selected);if(marker.readyOutline!=null)marker.readyOutline.enabled=ready&&!selected;
  }
  public void TargetPose(CardView view,Camera projection,float depth,out Vector3 position,out Quaternion rotation,out Vector3 scale)
  {
   var rect=(RectTransform)view.transform;var screen=rect.TransformPoint(rect.rect.center);
   rotation=projection.transform.rotation*rect.rotation*Quaternion.Inverse(Plane);
   float height=2*depth*Mathf.Tan(projection.fieldOfView*Mathf.Deg2Rad*.5f);
   float s=Mathf.Min(rect.rect.height,rect.rect.width*1.5f)*rect.lossyScale.y/Screen.height*height/(270/Units);
   scale=Vector3.one*s;position=projection.ScreenToWorldPoint(new Vector3(screen.x,screen.y,depth))-rotation*(Center*s);
  }
  void Restore(){if(hidden!=null){hidden.alpha=oldAlpha;hidden.blocksRaycasts=oldBlocks;hidden.interactable=oldInteractable;}hidden=null;target=null;}
  public void Dispose(){Restore();if(bridge!=null){bridge.SetActive(false);UnityEngine.Object.Destroy(bridge);}}
 }
}
