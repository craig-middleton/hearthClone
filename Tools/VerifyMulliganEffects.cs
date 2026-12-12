using System;
using System.Linq;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
public static class VerifyMulliganEffects
{
 static void Check(bool b,string s){if(!b)throw new Exception("Original mulligan effects: "+s);}
 static async Task Frame(){int frame=Time.frameCount;var timeout=System.Diagnostics.Stopwatch.StartNew();while(frame==Time.frameCount){if(timeout.Elapsed.TotalSeconds>20)throw new Exception("No Editor frames");await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 static async Task Age(NativeMulliganConfirmPresentation n,float age){var timeout=System.Diagnostics.Stopwatch.StartNew();while(n.BirthAge<age){if(timeout.Elapsed.TotalSeconds>30)throw new Exception("Birth not advancing");await Frame();}}
 static async Task FreezeNewChoice(EffectTester e)
 {
  var opening=e.GetComponent<NativeOpeningSequence>();bool frozen=false;
  // Capture the real activation frame after the full opening, without manually
  // resetting Birth or bypassing its source readiness/one-frame dispatch.
  Canvas.WillRenderCanvases freeze=()=>{if(!frozen&&opening.SelectionReady&&e.confirmMulliganButton.gameObject.activeInHierarchy){Time.timeScale=0;frozen=true;}};
  Canvas.willRenderCanvases+=freeze;
  try
  {
   Time.timeScale=1;e.frontEnd.Play();var timer=System.Diagnostics.Stopwatch.StartNew();
   while(!frozen){if(timer.Elapsed.TotalSeconds>30)throw new Exception("Opening did not activate fresh choice");await Frame();}
   await Frame();
  }
  finally{Canvas.willRenderCanvases-=freeze;}
 }
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying,"Play required");var e=Object.FindAnyObjectByType<EffectTester>();var old=e.startingPlayer;var random=UnityEngine.Random.state;float scale=Time.timeScale;
  try
  {
   foreach(var starter in new[]{StartingPlayerSelection.PlayerOne,StartingPlayerSelection.PlayerTwo})
   {
    e.frontEnd.ShowMenu();e.startingPlayer=starter;await FreezeNewChoice(e);
    var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();var b=e.mulliganPanel.GetComponent<NativeMulliganProjection>().banner;
    Check(n.sourceEffects&&n.BirthAge==0&&n.caption.color.a==0,"Birth should start hidden and respect scaled time");
    Check(n.echoAlpha.keys.Length==4&&Mathf.Abs(n.echoAlpha.Evaluate(.33333334f)-.5019608f)<.0001f,"Original Echo curve missing");
    Check(n.ParticleCount==0,"Confirm particles started before State2");
    Check(b.actor.GetComponentsInChildren<Component>(true).All(c=>c is Transform||c is MeshFilter||c is MeshRenderer||c is ParticleSystem||c is ParticleSystemRenderer),"Unsafe source component");
    Time.timeScale=.1f;await Age(n,.11f);Time.timeScale=0;await Frame();
    Check(n.BirthAge<.2f&&n.caption.color.a==0&&n.ParticleCount==0,"State4 exposed settled caption or particles");
    Time.timeScale=.1f;await Age(n,.4f);Time.timeScale=0;await Frame();
    Check(Mathf.Abs(n.caption.color.a-(n.BirthAge-.2f)/.4f)<.01f&&n.caption.color.a>0&&n.caption.color.a<1,"Original linear caption fade wrong");
    float paused=n.BirthAge;var systems=b.actor.GetComponentsInChildren<ParticleSystem>(true).Concat(n.actor.GetComponentsInChildren<ParticleSystem>(true)).ToArray();var times=systems.Select(p=>p.time).ToArray();await Frame();await Frame();
    Check(n.BirthAge==paused&&systems.Select((p,i)=>Mathf.Abs(p.time-times[i])<.00001f).All(x=>x),"Scaled-time pause moved birth/particles");
    Time.timeScale=1;await Age(n,2);
    Check(n.caption.color.a==1&&n.ParticleCount>0&&b.ParticleCount>0,"Settled source particles/caption absent");
    Check(systems.Length==6&&systems.All(p=>p.main.cullingMode==ParticleSystemCullingMode.AlwaysSimulate),"Original three+three particle systems missing");
    foreach(var ps in systems)
    {
     var r=ps.GetComponent<ParticleSystemRenderer>();Check(!r.enabled,"Source renderer duplicates overlay");
     var mesh=new Mesh();try{r.BakeMesh(mesh,n.boardCamera,ParticleSystemBakeMeshOptions.BakeRotationAndScale|ParticleSystemBakeMeshOptions.BakePosition);var v=mesh.vertices;if(v.Length>=4&&r.renderMode==ParticleSystemRenderMode.HorizontalBillboard)Check(Mathf.Abs(Vector3.Cross(v[1]-v[0],v[2]-v[0]).normalized.y)>.99f,"Horizontal billboard double-rotated");}finally{Object.DestroyImmediate(mesh);}
    }
    Check(!n.paint.raycastTarget&&!b.surface.raycastTarget,"Effects intercept card/button input");
    var bt=b.surface.Target;var ct=n.paint.Target;
    e.frontEnd.ShowMenu();await Frame();await Frame();
    Check(!b.actor.activeInHierarchy&&b.surface.Target==null&&n.paint.Target==null&&(bt==null||!bt.IsCreated())&&(ct==null||!ct.IsCreated()),"Menu left source stages/GPU targets active");
    Check(!Resources.FindObjectsOfTypeAll<Mesh>().Any(m=>m.name=="Owned original mulligan particle mesh"),"Menu leaked particle meshes");
    await FreezeNewChoice(e);Check(n.BirthAge==0,"New match reused old birth");e.frontEnd.ShowMenu();await Frame();await Frame();
    Check(!Resources.FindObjectsOfTypeAll<GameObject>().Any(g=>g.name=="Owned original Confirm particles"),"Cancelled birth leaked owned root");
   }
   return "PASS both starters: original Echo/caption/State4 timing, scaled-time pause, 3+3 original particle simulation/world billboards, no input/render duplicates, menu GPU/mesh/root cleanup, fresh restart and mid-birth cancellation.";
  }
  finally{Time.timeScale=scale;e.frontEnd.ShowMenu();e.startingPlayer=old;UnityEngine.Random.state=random;}
 }
}
