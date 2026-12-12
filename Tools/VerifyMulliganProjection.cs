using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Object=UnityEngine.Object;
public static class VerifyMulliganProjection
{
 const BindingFlags B=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.FlattenHierarchy;
 static void Check(bool b,string s){if(!b)throw new Exception("Mulligan projection: "+s);}
 static async Task Frame(){int f=Time.frameCount;var t=System.Diagnostics.Stopwatch.StartNew();while(f==Time.frameCount){if(t.Elapsed.TotalSeconds>20)throw new Exception("No frames");await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 static async Task Ready(EffectTester e){var opening=e.GetComponent<NativeOpeningSequence>();var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();var timer=System.Diagnostics.Stopwatch.StartNew();while(!opening.SelectionReady||!opening.Deal.VisualComplete||!n.isActiveAndEnabled||n.BirthAge<.95f){if(timer.Elapsed.TotalSeconds>30)throw new Exception("Source opening/Confirm did not settle");await Frame();}}
 static bool Finite(Vector3 p)=>!float.IsNaN(p.x)&&!float.IsInfinity(p.x)&&!float.IsNaN(p.y)&&!float.IsInfinity(p.y);
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying,"Play required");
  var e=Object.FindAnyObjectByType<EffectTester>();var p=e.mulliganPanel.GetComponent<NativeMulliganProjection>();var original=e.startingPlayer;var random=UnityEngine.Random.state;
  var window=Resources.FindObjectsOfTypeAll<EditorWindow>().First(w=>w.GetType().FullName=="UnityEditor.GameView");var t=window.GetType();var selected=t.GetProperty("selectedSizeIndex",B);int old=(int)selected.GetValue(window);
  var sizes=typeof(Editor).Assembly.GetType("UnityEditor.GameViewSizes");var group=sizes.GetMethod("GetGroup",B).Invoke(sizes.GetProperty("instance",B).GetValue(null),new[]{t.GetProperty("currentSizeGroupType",B).GetValue(window)});var g=group.GetType();var added=new List<int>();
  var basePose=p.boardCamera.transform.localToWorldMatrix;var baseCot=1/Mathf.Tan(34.870445f*Mathf.Deg2Rad*.5f);int runs=0;
  try
  {
   foreach(var size in new[]{new Vector2Int(1240,700),new Vector2Int(1200,900),new Vector2Int(1920,1080)})
   {
    int count=(int)g.GetMethod("GetTotalCount",B).Invoke(group,null),index=-1;
    for(int i=0;i<count;i++){var item=g.GetMethod("GetGameViewSize",B).Invoke(group,new object[]{i});var it=item.GetType();if((int)it.GetProperty("width",B).GetValue(item)==size.x&&(int)it.GetProperty("height",B).GetValue(item)==size.y){index=i;break;}}
    if(index<0){index=count;var entry=Activator.CreateInstance(typeof(Editor).Assembly.GetType("UnityEditor.GameViewSize"),B,null,new object[]{Enum.Parse(typeof(Editor).Assembly.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),size.x,size.y,"Temporary projection verification"},null);g.GetMethod("AddCustomSize",B).Invoke(group,new[]{entry});added.Add(index);}
    selected.SetValue(window,index);window.Repaint();var resize=System.Diagnostics.Stopwatch.StartNew();while(Screen.width!=size.x||Screen.height!=size.y){if(resize.Elapsed.TotalSeconds>15)throw new Exception("Resize failed");await Task.Delay(20);}await Frame();await Frame();
    foreach(var starter in new[]{StartingPlayerSelection.PlayerOne,StartingPlayerSelection.PlayerTwo})
    {
     e.frontEnd.ShowMenu();e.startingPlayer=starter;e.frontEnd.Play();await Ready(e);
     Check(!p.projectionCamera.enabled&&p.projectionCamera.cullingMask==0&&p.projectionCamera.GetComponent<AudioListener>()==null,"Projection camera renders/listens");
     Check(p.row.boardCamera==p.projectionCamera&&p.confirm.boardCamera==p.projectionCamera&&p.banner.boardCamera==p.projectionCamera,"Visual consumers disagree");
     Check(e.handDisplay.drawPresentation.boardCamera==p.boardCamera,"Kept-card hand destination camera changed");
     Check(p.boardCamera.transform.localToWorldMatrix==basePose&&Mathf.Abs(p.boardCamera.projectionMatrix.m11-baseCot)<.00001f,"Normal board pose/framing changed");
     Check(Finite(p.headline.transform.position)&&Finite(p.caption.transform.position)&&Finite(p.banner.surface.transform.position),"Invalid header position");
     var corners=new Vector3[4];p.parchment.GetWorldCorners(corners);Check(Mathf.Abs(corners[1].y-Screen.height*.98f)<1,"Header top margin incorrect");
     p.headline.rectTransform.GetWorldCorners(corners);Check(corners.All(v=>Finite(v)&&v.x>=0&&v.x<=Screen.width&&v.y>=0&&v.y<=Screen.height),"Headline clips viewport");
     var cards=e.mulliganPanel.GetComponentsInChildren<CardView>();Check(cards.Length==(starter==StartingPlayerSelection.PlayerOne?3:4),"Wrong card count");
     foreach(var card in cards){var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=card.transform.position};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==card.button,"Enlarged card input misaligned");}
     if(size.x==1240&&cards.Length==3)
     {
      float[] x={165.23f,312.41f,459.58f};for(int i=0;i<3;i++)Check(Mathf.Abs(cards[i].transform.position.x*.5f-x[i])<.5f&&Mathf.Abs((700-cards[i].transform.position.y)*.5f-162.73f)<.5f,"Measured reference-fit card position changed");
     }
     var cache=p.bannerPoints;var position=p.headline.transform.position;try{p.bannerPoints=new Vector3[0];p.Apply();Check(p.headline.transform.position==position,"Missing cache displaced header");p.bannerPoints=new[]{new Vector3(float.NaN,0,0)};p.Apply();Check(Finite(p.headline.transform.position)&&p.headline.transform.position==position,"Invalid cache reached header");}finally{p.bannerPoints=cache;p.Apply();}
     e.confirmMulliganButton.onClick.Invoke();await Frame();Check(!p.isActiveAndEnabled,"Projection binding stayed active outside mulligan");Check(Mathf.Abs(p.boardCamera.projectionMatrix.m11-baseCot)<.00001f,"Confirmation altered normal camera");
     e.frontEnd.ShowMenu();await Frame();Check(p.banner.surface.Target==null&&p.confirm.paint.Target==null,"Projection stages leaked targets");runs++;
    }
   }
   return "PASS "+runs+" layouts (3viewports×both starters): measured card positions, all visual camera bindings, header/FX margin, headline visibility, card raycasts, invalid-cache guards, disabled/no-audio projector, unchanged normal board/draw camera and confirmation/menu cleanup.";
  }
  finally{e.frontEnd.ShowMenu();e.startingPlayer=original;UnityEngine.Random.state=random;selected.SetValue(window,old);foreach(int i in added.OrderByDescending(x=>x))g.GetMethod("RemoveCustomSize",B).Invoke(group,new object[]{i});window.Repaint();}
 }
}
