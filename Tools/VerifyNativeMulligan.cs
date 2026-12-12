using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TMPro;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public static class VerifyNativeMulligan
{
 static void Check(bool b,string message){if(!b)throw new Exception(message);}
 static void Click(Button button)=>ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=button.transform.position},ExecuteEvents.pointerClickHandler);
 static async Task Until(Func<bool> condition,string message){var timer=System.Diagnostics.Stopwatch.StartNew();while(!condition()){Check(timer.Elapsed.TotalSeconds<30,message);await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 static async Task Ready(EffectTester e){var opening=e.GetComponent<NativeOpeningSequence>();var confirm=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();await Until(()=>opening.SelectionReady&&opening.Deal.VisualComplete&&confirm.isActiveAndEnabled&&confirm.BirthAge>=.95f,"Opening did not reach settled source choice/Confirm");}
 public static async Task<string> Main()
 {
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var oldStarter=e.startingPlayer;
  try
  {
  e.startingPlayer=StartingPlayerSelection.PlayerOne;
  await Task.Delay(150);e.frontEnd.ShowMenu();e.frontEnd.Play();await Ready(e);
  var views=e.mulliganPanel.GetComponentsInChildren<CardView>();Check(views.Length==3,"Starting hand count changed");
  var style=e.mulliganPanel.GetComponent<NativeMulliganPresentation>();Check(style!=null&&style.library.shapes.Length==5,"Native source art missing");
  var threeOffsets=new[]{-1f/3,0,1f/3};var fourOffsets=new[]{-3f/8,-1f/8,1f/8,3f/8};
  foreach(var offsets in new[]{threeOffsets,fourOffsets})for(int i=0;i<offsets.Length;i++)
   Check(Mathf.Abs(style.SourceCardPosition(i,offsets.Length).x-(style.sourceZoneCenter.x+style.sourceZoneSize.x*offsets[i]))<.0001f,"Mulligan spacing is not the source settled three/four-card endpoint");
  foreach(var view in views){var marker=view.GetComponent<NativeMulliganCard>();Check(marker!=null&&(marker.keep==null||!marker.keep.activeSelf)&&!marker.replace.activeSelf&&!marker.cross.activeSelf&&marker.readyOutline.enabled,"Initial card should show only its selectable glow, without a Keep/Replace badge");var rect=(RectTransform)view.transform;var expected=style.SourceCardSize(style.SourceCardPosition(Array.IndexOf(views,view),views.Length));Check(Vector2.Distance(rect.rect.size,expected)<.5f,"Mulligan card lost original desktop scale");Check(Vector2.Distance(rect.anchoredPosition,style.Project(style.SourceCardPosition(Array.IndexOf(views,view),views.Length)))<.5f,"Mulligan card not aligned to original StartingHandZone slot");}
  Check(style.compositionOffset==Vector2.zero,"Historical card lift displaced source world centres");
  for(int i=0;i<views.Length;i++)Check(Vector2.Distance(views[i].transform.position,style.boardCamera.WorldToScreenPoint(style.SourceCardPosition(i,views.Length)))<.5f,"Card centre differs from independent source camera projection");
  Check(style.boardCamera!=null&&!e.mulliganPanel.GetComponent<HorizontalLayoutGroup>().enabled,"Source projection is being overwritten by layout group");
  var selected=views[1];var instance=selected.Card;Click(selected.button);var mark=selected.GetComponent<NativeMulliganCard>();
  Check(mark.readyOutline!=null&&!mark.readyOutline.enabled&&!mark.readyOutline.raycastTarget,"Replacement retained selectable glow or blocked input");
  Check(views.Where(v=>v!=selected).All(v=>v.GetComponent<NativeMulliganCard>().readyOutline.enabled),"Kept cards lost their original selectable outline");
  Check(mark.cross.activeSelf&&mark.replace.activeSelf&&(mark.keep==null||!mark.keep.activeSelf),"Replace click did not show source X/badge");
  Check(views.Where(v=>v!=selected).All(v=>{var m=v.GetComponent<NativeMulliganCard>();return (m.keep==null||!m.keep.activeSelf)&&!m.replace.activeSelf&&!m.cross.activeSelf;}),"Replace click changed another card");
  Check(new[]{mark.keep,mark.replace,mark.cross}.Where(o=>o!=null).SelectMany(o=>o.GetComponentsInChildren<Graphic>(true)).All(g=>!g.raycastTarget),"Mulligan marks intercept input");
  Click(selected.button);Check(!mark.cross.activeSelf&&!mark.replace.activeSelf&&(mark.keep==null||!mark.keep.activeSelf)&&mark.readyOutline.enabled,"Returning to keep should clear badges and restore the source glow");
  Click(selected.button);
  var overlay=UnityEngine.Object.FindAnyObjectByType<MatchPresentation>();
  var headline=overlay.mulliganHeading.transform.Find("Starting Hand").GetComponent<TMP_Text>();
  var parchment=(RectTransform)overlay.mulliganHeading.transform.Find("Original parchment banner");
  headline.ForceMeshUpdate();Check(headline.textInfo.characterCount==headline.text.Length&&headline.fontSize>20,"Starting Hand text missing or unreadably small");
  Check(parchment.rect.Contains((Vector2)parchment.InverseTransformPoint(headline.rectTransform.position)),"Headline has left the original banner geometry");
  Check(style.library.Get("header").source.StartsWith("OriginalChooseBanner/"),"Standalone banner mesh lost original wrapper transform");
  Check(overlay.mulliganShade.rect.width>=((RectTransform)overlay.mulliganShade.GetComponentInParent<Canvas>().rootCanvas.transform).rect.width-1,"Dimming leaves viewport edge uncovered");
  Click(e.confirmMulliganButton);await Until(()=>!e.mulliganPanel.gameObject.activeSelf,"Confirmed source Coin/board sequence did not finish");await Task.Delay(50);Check(!overlay.mulliganHeading.activeSelf,"Confirm did not dismiss native presentation");
  Check(!e.handDisplay.handPanel.GetComponentsInChildren<CardView>().Any(v=>ReferenceEquals(v.Card,instance)),"Chosen instance was not replaced");
  e.frontEnd.ShowMenu();e.frontEnd.Play();await Ready(e);Check(e.mulliganPanel.GetComponentsInChildren<CardView>().Length==3,"Restart duplicates/misses cards");
  Click(e.confirmMulliganButton);await Task.Delay(50);e.frontEnd.ShowMenu();Check(!overlay.mulliganHeading.activeInHierarchy,"Menu left mulligan overlay active");
  return "Original banner/confirm/replace-X art, no ordinary Keep labels, settled three/four-card spacing, source camera/desktop scale, real replacement and deselection/per-copy identity, full viewport shade, confirm cleanup, and restart/menu passed.";
  }
  finally{e.frontEnd.ShowMenu();e.startingPlayer=oldStarter;}
 }
}
