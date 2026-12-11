using TMPro;
using UnityEngine;
namespace HearthstoneClone.UI
{
 // Reference-derived framing adapter. Original world geometry/anchors remain;
 // this is not a recovered client camera override. The normal board is untouched.
 [DefaultExecutionOrder(-200)]
 public sealed class NativeMulliganProjection : MonoBehaviour
 {
  public Camera boardCamera,projectionCamera;
  public float designAspect=4f/3f;
  [Range(0,.1f)] public float bannerTopMargin=.02f;
  public NativeMulliganPresentation row;
  public NativeMulliganConfirmPresentation confirm;
  public NativeMulliganBannerEffects banner;
  public RectTransform parchment;
  public TMP_Text headline,caption;
  public Vector3[] bannerPoints,headlineCorners,captionCorners;
  void OnEnable()=>Apply();
  void LateUpdate()=>Apply();
  public void Apply()
  {
   if(boardCamera==null||projectionCamera==null)return;
   projectionCamera.CopyFrom(boardCamera);projectionCamera.enabled=false;projectionCamera.cullingMask=0;projectionCamera.targetTexture=null;
   projectionCamera.transform.SetPositionAndRotation(boardCamera.transform.position,boardCamera.transform.rotation);
   projectionCamera.ResetAspect();projectionCamera.ResetProjectionMatrix();
   float fit=designAspect/Mathf.Max(.01f,projectionCamera.aspect);
   projectionCamera.fieldOfView=2*Mathf.Atan(Mathf.Tan(NativeBoardPresentation.NativeVerticalFieldOfView*Mathf.Deg2Rad*.5f)*fit)*Mathf.Rad2Deg;
   if(row!=null)row.boardCamera=projectionCamera;
   if(confirm!=null)confirm.boardCamera=projectionCamera;
   if(banner==null||banner.body==null||bannerPoints==null||bannerPoints.Length==0)return;banner.boardCamera=projectionCamera;
   var vertices=bannerPoints;
   float highest=float.MinValue;foreach(var point in vertices){if(!Valid(point))return;var world=banner.body.TransformPoint(point);if(!Valid(world))return;var screen=projectionCamera.WorldToScreenPoint(world);if(!Valid(screen))return;highest=Mathf.Max(highest,screen.y);}
   // Reference-derived top anchoring translates the entire header, including FX.
   if(float.IsNaN(highest)||float.IsInfinity(highest)||highest==float.MinValue)return;
   banner.surface.presentationOffset=new Vector2(0,projectionCamera.pixelRect.yMax-bannerTopMargin*projectionCamera.pixelHeight-highest);
   BoundsRect(parchment,vertices,banner.body.localToWorldMatrix);
   TextRect(headline,headlineCorners,.82f);TextRect(caption,captionCorners,.88f);
  }
  static bool Valid(Vector3 v)=>!float.IsNaN(v.x)&&!float.IsNaN(v.y)&&!float.IsNaN(v.z)&&!float.IsInfinity(v.x)&&!float.IsInfinity(v.y)&&!float.IsInfinity(v.z);
  void TextRect(TMP_Text text,Vector3[] corners,float fontRatio)
  {
   if(text==null||corners==null||corners.Length!=4)return;
   BoundsRect(text.rectTransform,corners,banner.body.localToWorldMatrix);
   float size=text.rectTransform.rect.height*fontRatio;text.fontSizeMax=size;text.fontSizeMin=size*.6f;text.fontSize=size;
  }
  void BoundsRect(RectTransform target,Vector3[] points,Matrix4x4 matrix)
  {
   if(target==null||points==null||points.Length==0)return;
   var parent=(RectTransform)target.parent;var canvas=target.GetComponentInParent<Canvas>().rootCanvas;
   var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
   var min=new Vector2(float.MaxValue,float.MaxValue);var max=new Vector2(float.MinValue,float.MinValue);
   foreach(var point in points)
   {
    if(!Valid(point))return;var world=matrix.MultiplyPoint3x4(point);if(!Valid(world))return;
    var screen=projectionCamera.WorldToScreenPoint(world)+(Vector3)banner.surface.presentationOffset;
    if(float.IsNaN(screen.x)||float.IsNaN(screen.y)||float.IsInfinity(screen.x)||float.IsInfinity(screen.y))return;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,screen,camera,out var local);min=Vector2.Min(min,local);max=Vector2.Max(max,local);
   }
   target.anchorMin=target.anchorMax=target.pivot=Vector2.one*.5f;target.anchoredPosition=(min+max)*.5f;target.sizeDelta=max-min;
  }
 }
}
