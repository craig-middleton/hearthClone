using System;using System.Threading.Tasks;using HearthstoneClone.UI;using UnityEditor;using UnityEngine;
public static class VerifyCoinSurfaceOrder
{
 static void Check(bool x,string m){if(!x)throw new Exception(m);}
 static async Task Until(Func<bool> ready,string m){var watch=System.Diagnostics.Stopwatch.StartNew();while(!ready()){Check(watch.Elapsed.TotalSeconds<20,m);await Task.Delay(15);}}
 static async Task Frame(){int frame=Time.frameCount;await Until(()=>frame!=Time.frameCount,"No game frame");}
 static bool Behind(EffectTester game)=>game.openingSequence.surface.transform.GetSiblingIndex()<game.mulliganPanel.GetSiblingIndex();
 static async Task Open(EffectTester game,StartingPlayerSelection starter)
 {
  Time.timeScale=1;game.frontEnd.ShowMenu();await Until(()=>game.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub not ready");game.startingPlayer=starter;game.frontEnd.Play();await Until(()=>!game.frontEnd.gameObject.activeSelf,"Source leave failed");
 }
 static void Depth(EffectTester game)
 {
  var n=game.openingSequence;var row=game.mulliganPanel.GetComponent<NativeMulliganPresentation>();var camera=row.boardCamera;var body=n.CoinActor.transform.Find("GameObject/MulliganCoinDrop1");var mesh=body.GetComponent<MeshFilter>().sharedMesh;var bounds=mesh.bounds;
  float coinNear=float.MaxValue,cardFar=float.MinValue;var center=row.SourceCardPosition(3,4);float halfW=2.17f*row.sourceCardScale*.5f,halfH=3.255f*row.sourceCardScale*.5f;
  for(int i=0;i<8;i++)
  {var sign=new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1);coinNear=Mathf.Min(coinNear,camera.WorldToScreenPoint(body.TransformPoint(bounds.center+Vector3.Scale(bounds.extents,sign))).z);}
  for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)cardFar=Mathf.Max(cardFar,camera.WorldToScreenPoint(center+new Vector3(x*halfW,0,z*halfH)).z);
  Check(coinNear>cardFar,"Source settled physical Coin isn't entirely behind the fourth card");
 }
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying,"Play required");var game=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var starter=game.startingPlayer;var random=UnityEngine.Random.state;float timeScale=Time.timeScale;
  try
  {
   await Open(game,StartingPlayerSelection.PlayerTwo);var n=game.openingSequence;
   await Until(()=>n.Deal.Age>=3.4f,"Initial flip never ran");Time.timeScale=0;await Frame();Check(!Behind(game),"Initial flip was moved behind dealt cards");Check(n.CardStage==null||n.surface.transform.GetSiblingIndex()>n.CardStage.Display.transform.GetSiblingIndex(),"Initial Coin flip dropped below moving-card capture");
   Time.timeScale=1;await Until(()=>n.Deal.Age>=7.5f,"Four-card selection never settled");Time.timeScale=0;await Frame();
   Check(n.SelectionReady&&Behind(game),"Settled Coin still paints above the fourth selectable card");Depth(game);
   var body=n.CoinActor.transform.Find("GameObject/MulliganCoinDrop1");var position=body.position;var scale=body.localScale;var camera=game.mulliganPanel.GetComponent<NativeMulliganPresentation>().boardCamera;var matrix=camera.projectionMatrix;
   int index=n.surface.transform.GetSiblingIndex();await Frame();await Frame();Check(index==n.surface.transform.GetSiblingIndex(),"Coin/card siblings oscillate while paused");Check(body.position==position&&body.localScale==scale&&camera.projectionMatrix==matrix,"Ordering changed original pose/scale/projection");
   game.confirmMulliganButton.onClick.Invoke();await Frame();Check(Behind(game),"Physical Coin flashed above the kept cards at Confirm");Time.timeScale=1;
   await Until(()=>n.CardStage!=null,"Post-Confirm Coin-card Summon never started");await Frame();Check(!Behind(game)&&n.surface.transform.GetSiblingIndex()>n.CardStage.Display.transform.GetSiblingIndex(),"Post-Confirm Summon dropped below the Coin-card capture");
   game.frontEnd.ShowMenu();await Frame();Check(n.CoinActor==null&&!n.surface.gameObject.activeSelf&&n.surface.Target==null&&!Behind(game),"Menu retained Coin/order/GPU state");
   await Open(game,StartingPlayerSelection.PlayerOne);await Until(()=>n.Deal.Age>=7.5f,"Three-card selection never settled");Time.timeScale=0;await Frame();Check(!Behind(game),"First-player Coin stacking changed");
   return "Initial flip order preserved; source settled Coin depth is behind card4; four-card selection no longer overlays Coin, paused order stable without pose/scale/camera changes; Confirm has no foreground flash; Coin-card Summon order and menu/GPU reset preserved; first-player branch unchanged.";
  }
  finally{Time.timeScale=1;game.frontEnd.ShowMenu();game.startingPlayer=starter;UnityEngine.Random.state=random;Time.timeScale=timeScale;}
 }
}
