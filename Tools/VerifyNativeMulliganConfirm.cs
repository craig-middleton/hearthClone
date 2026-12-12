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
 static void NoPreviewCanvas()
 {
  Check(!Resources.FindObjectsOfTypeAll<GameObject>().Any(g=>g.name=="Temporary active Confirm text canvas"),"Editor glyph-bake canvas survived outside authoring");
 }
 static void CheckLayers(NativeMulliganConfirmPresentation n)
 {
  var background=n.input.GetComponent<Image>();
  Check(background!=null&&background.color.a==0,"Legacy input background adds a visible overlay");
  var graphics=n.input.GetComponentsInChildren<Graphic>(true);
  Check(graphics.Length==3&&graphics.Contains(background)&&graphics.Contains(n.paint)&&graphics.Contains(n.caption),"Unexpected extra Confirm graphic");
  Check(n.paint.color==Color.white&&n.paint.paint==AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/NativeMulliganConfirm/Source/Button_Floaty2.png"),"Body paint has an extra tint or substituted texture");
  Check(n.actor.GetComponentsInChildren<Renderer>(true).All(r=>!r.enabled),"World glow/disabled/body renderer duplicates the projected control");
  NoPreviewCanvas();
 }
 static async Task Frame(){int f=Time.frameCount;var t=System.Diagnostics.Stopwatch.StartNew();while(Time.frameCount==f){if(t.Elapsed.TotalSeconds>20)throw new Exception("No game frames");await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 static async Task Ready(EffectTester e){var opening=e.GetComponent<NativeOpeningSequence>();var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();var timer=System.Diagnostics.Stopwatch.StartNew();while(!opening.SelectionReady||!opening.Deal.VisualComplete||!n.isActiveAndEnabled||n.BirthAge<.95f){if(timer.Elapsed.TotalSeconds>30)throw new Exception("Source opening/Confirm did not settle");await Frame();}}
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying&&Time.timeScale==1,"Normal Play required");
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var old=e.startingPlayer;bool manual=e.manualControlMode;var random=UnityEngine.Random.state;
  try
  {
   NoPreviewCanvas();
   foreach(var starter in new[]{StartingPlayerSelection.PlayerOne,StartingPlayerSelection.PlayerTwo})
   {
    e.frontEnd.ShowMenu();e.startingPlayer=starter;e.manualControlMode=true;e.frontEnd.Play();await Ready(e);
    var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();
    Check(n!=null&&n.actor.gameObject.activeInHierarchy,"Original button is hidden");
    CheckLayers(n);
    Check(Vector3.Distance(n.actor.position,new Vector3(-7.740872f,2.87161303f,-8.0540152f))<.0001f,"Wrong source runtime position");
    Check(Quaternion.Angle(n.actor.rotation,Quaternion.Euler(90,90,90))<.001f&&Mathf.Abs(n.actor.localScale.x-1.1471478f)<.00001f,"Source orientation/scale lost");
    Check(n.paint.bodyMesh.vertexCount==128&&n.paint.glowMesh.vertexCount==4&&!n.body.enabled&&n.glow.name=="ButtonFloaty2Glow_mesh","Original body/glow meshes missing from depth surface");
    Check(n.caption.sourcePoints.Length==28&&n.caption.sourceGlyphUV0.Length==28&&n.caption.sourceGlyphUV0.Any(v=>v.w!=0),"Source Confirm caption has missing glyph data");
    Check(n.paint.Target!=null&&n.paint.Target.IsCreated()&&n.paint.canvasRenderer.GetMesh().vertexCount==4&&n.caption.canvasRenderer.GetMesh().vertexCount==28,"Overlay did not render owned body/glow surface and source glyphs");
    Check(!n.paint.raycastTarget&&!n.caption.raycastTarget,"Source visuals intercept input");
    Check(n.actor.GetComponentsInChildren<Component>(true).All(c=>c is Transform||c is MeshFilter||c is MeshRenderer||c is ParticleSystem||c is ParticleSystemRenderer),"Unsafe source behavior in actor");
    var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=n.boardCamera.WorldToScreenPoint(n.body.bounds.center)};
    var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
    Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==e.confirmMulliganButton,"Visible button centre does not hit Confirm");
    var resting=n.buttonBody.localPosition;
    ExecuteEvents.Execute(n.gameObject,pointer,ExecuteEvents.pointerEnterHandler);await Frame();
    Check(Vector3.Distance(n.buttonBody.position,n.mouseOverBone.position)<.0001f,"Hover is not original bone position");
    CheckLayers(n);
    ExecuteEvents.Execute(n.gameObject,pointer,ExecuteEvents.pointerExitHandler);await Frame();
    Check(Vector3.Distance(n.buttonBody.localPosition,resting)<.0001f,"Hover exit did not restore original pose");
    var owned=n.paint.Target;
    ExecuteEvents.Execute(e.confirmMulliganButton.gameObject,pointer,ExecuteEvents.pointerClickHandler);await Frame();
    Check(!e.confirmMulliganButton.gameObject.activeSelf&&!n.actor.gameObject.activeSelf,"Confirm left source button visible");
    Check(n.paint.Target==null&&(owned==null||!owned.IsCreated()),"Confirm retained its owned surface target");
    NoPreviewCanvas();
    e.frontEnd.ShowMenu();await Frame();Check(!n.actor.gameObject.activeInHierarchy,"Menu left original button visible");NoPreviewCanvas();

    // Exercise a real replacement as well as the keep-all exit above.
    e.frontEnd.Play();await Ready(e);CheckLayers(n);
    var cards=e.mulliganPanel.GetComponentsInChildren<CardView>();
    Check(cards.Length==(starter==StartingPlayerSelection.PlayerOne?3:4),"Wrong opening card count");
    var selected=cards[0];var replaced=selected.Card;var marker=selected.GetComponent<NativeMulliganCard>();
    var cardPointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=selected.transform.position};
    hits.Clear();EventSystem.current.RaycastAll(cardPointer,hits);
    Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==selected.button,"Opening card centre is not selectable");
    ExecuteEvents.Execute(selected.button.gameObject,cardPointer,ExecuteEvents.pointerClickHandler);await Frame();
    Check(marker.cross.activeSelf&&marker.replace.activeSelf&&(marker.keep==null||!marker.keep.activeSelf)&&!marker.readyOutline.enabled,"Replacement marks/glow incorrect");
    Check(cards.Skip(1).All(v=>{var mark=v.GetComponent<NativeMulliganCard>();return (mark.keep==null||!mark.keep.activeSelf)&&!mark.cross.activeSelf&&!mark.replace.activeSelf&&mark.readyOutline.enabled;}),"Replacement changed another card's kept state");
    ExecuteEvents.Execute(e.confirmMulliganButton.gameObject,pointer,ExecuteEvents.pointerClickHandler);await Frame();
    Check(!n.gameObject.activeInHierarchy&&!n.actor.gameObject.activeInHierarchy,"Replacement confirmation left the button visible");
    Check(!e.handDisplay.handPanel.GetComponentsInChildren<CardView>().Any(v=>ReferenceEquals(v.Card,replaced)),"Rejected card instance remains in hand");
    NoPreviewCanvas();
    e.frontEnd.ShowMenu();await Frame();e.frontEnd.ChooseDeck();await Frame();
    Check(!n.gameObject.activeInHierarchy&&!n.actor.gameObject.activeInHierarchy,"Deck screen left the button visible");NoPreviewCanvas();
    e.frontEnd.ShowMenu();await Frame();
   }
   return "PASS both starters: canonical body/glow/glyphs/source pose, owned perspective/depth target cleanup, transparent input background/no extra tint or graphics/world renderers, real card and Confirm centre raycasts, exact hover/restore, keep-all and replacement confirmation, menu/deck/restart cleanup and global editor-preview leak checks. Source effects have their own lifecycle fixture; full intro and exact visual parity remain separate.";
  }
  finally{e.frontEnd.ShowMenu();e.startingPlayer=old;e.manualControlMode=manual;UnityEngine.Random.state=random;}
 }
}
