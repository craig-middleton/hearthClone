using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public static class VerifyOriginalDrawAndDecks
{
 static void Check(bool b,string m){if(!b)throw new Exception(m);}
 static async Task Until(Func<bool> done,string message)
 {var timer=System.Diagnostics.Stopwatch.StartNew();while(!done()){if(timer.Elapsed.TotalSeconds>60)throw new Exception(message);await Task.Delay(20);}}
 public static async Task<string> Main()
 {
  await Task.Delay(150);var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
  var oldStarter=e.startingPlayer;bool oldManual=e.manualControlMode;
  try
  {
  e.startingPlayer=StartingPlayerSelection.PlayerOne;e.manualControlMode=false;
  await MatchReadiness.Open(e);await MatchReadiness.Confirm(e);
  var m=e.handDisplay.drawPresentation;
  await Until(()=>m.ActiveCount==1&&!m.IsOpeningBusy,"Turn-one draw did not start after original opening");Check(m.ActiveCount==1,"Turn-one deck draw missing");
  var flags=BindingFlags.NonPublic|BindingFlags.Instance;
  var flights=(IDictionary)typeof(NativeCardDrawPresentation).GetField("flights",flags).GetValue(m);
  var f=flights.Values.Cast<object>().Single();var ft=f.GetType();var root=(GameObject)ft.GetField("root").GetValue(f);
  Check(root.GetComponent<Canvas>().renderMode==RenderMode.WorldSpace,"Draw lost original camera projection");
  Check(root.GetComponentsInChildren<Graphic>(true).All(g=>!g.raycastTarget),"Draw decorations intercept input");
  typeof(EffectTester).GetMethod("RefreshAll",flags).Invoke(e,null);
  Check(ReferenceEquals(f,flights.Values.Cast<object>().Single()),"Refresh restarted draw");
  var target=(CardView)ft.GetField("target").GetValue(f);var group=target.GetComponent<CanvasGroup>();
  Check(group.alpha==0&&!group.blocksRaycasts,"Hidden live card receives input");
  // Wait for the real slot before sampling the endpoint. During reveal
  // the hidden target deliberately takes no space in the hand.
  await Until(()=>(bool)ft.GetField("reflow").GetValue(f),"First draw never joined the hand");
  Check(group.alpha==0&&!group.blocksRaycasts,"Card became interactive during the final approach");
  // Compare all four corners at handoff, independently of source path evaluation.
  typeof(NativeCardDrawPresentation).GetMethod("Sample",flags).Invoke(m,new[]{f,(object)2f});
  var front=(GameObject)ft.GetField("front").GetValue(f);var a=new Vector3[4];var b=new Vector3[4];
  ((RectTransform)front.transform).GetWorldCorners(a);((RectTransform)target.transform).GetWorldCorners(b);
  for(int i=0;i<4;i++)Check(Vector2.Distance(m.Stage.Camera.WorldToScreenPoint(a[i]),b[i])<1.5f,"Draw-to-hand corner mismatch");
  await Until(()=>!m.IsBusy,"First card never landed");
  Check(group.alpha>0&&group.blocksRaycasts&&e.endTurnButton.interactable,"Draw failed to restore live input");
  var landed=new Vector3[4];((RectTransform)target.transform).GetWorldCorners(landed);
  for(int i=0;i<4;i++)Check(Vector2.Distance(b[i],landed[i])<1.5f,"Live card moved away from the projected slot");
  Check(e.handDisplay.handPanel.GetSiblingIndex()>e.faceView.transform.GetSiblingIndex(),"Hero labels paint over hand");
  foreach(var face in new[]{e.faceView,e.opponentFaceView})
  {
   var pile=face.nativeDeck;Check(pile!=null&&pile.states.Length==5,"Original deck states missing");
   foreach(int n in new[]{30,26,19,12,5,1,0}){pile.SetRemaining(n);Check(pile.states.Count(s=>s.activeSelf)==(n==0?0:1),"Deck state overlap/empty deck error");}
  }
  e.frontEnd.ShowMenu();Check(!m.IsBusy&&(root==null||!root.activeInHierarchy),"Menu left draw active");
  await MatchReadiness.Open(e);await MatchReadiness.Confirm(e);await Until(()=>m.ActiveCount==1&&!m.IsOpeningBusy,"Restart first draw did not start");Check(m.ActiveCount==1,"Restart lost draw");Check(e.endTurnButton.interactable,"Draw globally disabled End Turn");
  var hand=(HearthstoneClone.Cards.PlayerHand)typeof(EffectTester).GetField("playerOneHand",flags).GetValue(e);int remaining=hand.Deck.Count;await MatchReadiness.EndTurnReady(e);Check(m.IsBusy,"End Turn missed the draw window");e.endTurnButton.onClick.Invoke();await Until(()=>!e.IsOpponentTurn,"Opponent queue did not return control during draw");Check(hand.Deck.Count==remaining-1,"End Turn ignored during draw");
  e.frontEnd.ShowMenu();Check(!m.IsBusy,"Restart cancellation stuck");
  return "Turn-one draw, refresh continuity, nonblocking snapshot, hidden-card input, four-corner handoff, input restoration, hover draw order, both five-stage decks/empty state, menu and restart passed.";
  }
  finally{e.frontEnd.ShowMenu();e.startingPlayer=oldStarter;e.manualControlMode=oldManual;}
 }
}
