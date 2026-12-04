using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public static class VerifyNativeMulliganConfirm
{
 static void Check(bool ok,string message){if(!ok)throw new Exception("Native Confirm: "+message);}
 static async Task Frame(){int f=Time.frameCount;var t=System.Diagnostics.Stopwatch.StartNew();while(Time.frameCount==f){if(t.Elapsed.TotalSeconds>20)throw new Exception("No game frames");await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying&&Time.timeScale==1,"Normal Play required");
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var old=e.startingPlayer;bool manual=e.manualControlMode;var random=UnityEngine.Random.state;
  try
  {
   foreach(var starter in new[]{StartingPlayerSelection.PlayerOne,StartingPlayerSelection.PlayerTwo})
   {
    e.frontEnd.ShowMenu();e.startingPlayer=starter;e.manualControlMode=true;e.frontEnd.Play();await Frame();await Frame();
    var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();
    Check(n!=null&&n.actor.gameObject.activeInHierarchy,"Original button is hidden");
    Check(Vector3.Distance(n.actor.position,new Vector3(-7.740872f,2.87161303f,-8.0540152f))<.0001f,"Wrong source runtime position");
    Check(Quaternion.Angle(n.actor.rotation,Quaternion.Euler(90,90,90))<.001f&&Mathf.Abs(n.actor.localScale.x-1.1471478f)<.00001f,"Source orientation/scale lost");
    Check(n.paint.sourcePoints.Length==128&&n.paint.sourceTriangles.Length>0&&!n.body.enabled,"Original depth mesh not projected into overlay");
    Check(n.caption.sourcePoints.Length==28&&n.caption.sourceGlyphUV0.Length==28&&n.caption.sourceGlyphUV0.Any(v=>v.w!=0),"Source Confirm caption has missing glyph data");
    Check(n.paint.canvasRenderer.GetMesh().vertexCount==128&&n.caption.canvasRenderer.GetMesh().vertexCount==28,"Overlay did not render source body/glyphs");
    Check(!n.paint.raycastTarget&&!n.caption.raycastTarget,"Source visuals intercept input");
    Check(n.actor.GetComponentsInChildren<Component>(true).All(c=>c is Transform||c is MeshFilter||c is MeshRenderer),"Unsafe source behavior in actor");
    var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=n.boardCamera.WorldToScreenPoint(n.body.bounds.center)};
    var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
    Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==e.confirmMulliganButton,"Visible button centre does not hit Confirm");
    var resting=n.buttonBody.localPosition;
    ExecuteEvents.Execute(n.gameObject,pointer,ExecuteEvents.pointerEnterHandler);await Frame();
    Check(Vector3.Distance(n.buttonBody.position,n.mouseOverBone.position)<.0001f,"Hover is not original bone position");
    ExecuteEvents.Execute(n.gameObject,pointer,ExecuteEvents.pointerExitHandler);await Frame();
    Check(Vector3.Distance(n.buttonBody.localPosition,resting)<.0001f,"Hover exit did not restore original pose");
    ExecuteEvents.Execute(e.confirmMulliganButton.gameObject,pointer,ExecuteEvents.pointerClickHandler);await Frame();
    Check(!e.confirmMulliganButton.gameObject.activeSelf&&!n.actor.gameObject.activeSelf,"Confirm left source button visible");
    e.frontEnd.ShowMenu();Check(!n.actor.gameObject.activeInHierarchy,"Menu left original button visible");
   }
   return "PASS both starters: canonical128vertex body/source pose/scale,28 original-font glyph vertices, live overlay meshes, real centre raycast/click, exact hover/restore, Confirm/menu/restart cleanup; source particles/intro remain separate.";
  }
  finally{e.frontEnd.ShowMenu();e.startingPlayer=old;e.manualControlMode=manual;UnityEngine.Random.state=random;}
 }
}
