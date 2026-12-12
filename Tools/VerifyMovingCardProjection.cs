using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;
using Object=UnityEngine.Object;

// A numeric projection oracle against original native mesh payloads. No original
// clip is sampled, no hand/deck is injected, and no scene is saved.
public static class VerifyMovingCardProjection
{
 const BindingFlags B=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.FlattenHierarchy;
 const float Units=180f/2.17f;
 static void Check(bool condition,string message){if(!condition)throw new Exception("Moving card projection: "+message);}
 static async Task Frame(){int frame=Time.frameCount;var watch=System.Diagnostics.Stopwatch.StartNew();while(frame==Time.frameCount){if(watch.Elapsed.TotalSeconds>30)throw new Exception("No Editor frames");await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 static async Task Until(Func<bool> ready,string message){var watch=System.Diagnostics.Stopwatch.StartNew();while(!ready()){if(watch.Elapsed.TotalSeconds>60)throw new Exception(message);await Frame();}}
 static Vector3 Point(Camera camera,Vector3 position,Quaternion rotation,Vector3 scale,Vector3 cardLocal)
 {
  // Native UI XY plane maps into the original actor's XZ plane. Compute this
  // directly rather than invoking the implementation's projection helper.
  Vector3 original=new Vector3(cardLocal.x*scale.x,-cardLocal.z*scale.y,cardLocal.y*scale.z)/Units;
  return camera.WorldToScreenPoint(position+rotation*original);
 }
 static int Geometry(NativeOpeningCardVisual card,Camera camera,Vector3 position,Quaternion rotation,Vector3 scale,bool front)
 {
  Canvas.ForceUpdateCanvases();
  var shown=front?card.Front:card.Back;
  Check(shown.activeSelf&&!(front?card.Back:card.Front).activeSelf,"Front/back dispatch is wrong");
  var layers=shown.GetComponentsInChildren<NativeCardLayer>(false).Where(l=>l.enabled).ToArray();
  Check(!front||layers.Length>0,"No active original native layers");int vertices=0;
  foreach(var layer in layers)
  {
   var definition=layer.Definition;var borrowed=layer.canvasRenderer.GetMesh();Check(borrowed!=null,"Native layer mesh missing");var mesh=Object.Instantiate(borrowed);
   try
   {
    var actual=mesh.vertices;
    Check(actual.Length==definition.points.Length,"Native vertex count changed: "+layer.name);
    var uv=mesh.uv;var secondary=mesh.uv2;var normals=mesh.normals;var colors=mesh.colors32;
    var rect=layer.rectTransform.rect;float fit=Mathf.Min(rect.width/180,rect.height/270);
    var relative=card.Root.transform.worldToLocalMatrix*layer.transform.localToWorldMatrix;
    var expectedColor=(Color32)layer.color;
    var crop=layer.artwork!=null?DataUtility.GetOuterUV(layer.artwork):new Vector4(0,0,1,1);
    for(int i=0;i<actual.Length;i++)
    {
     var local=(Vector3)(rect.center+definition.points[i]*fit);
     var expected=Point(camera,position,rotation,scale,relative.MultiplyPoint3x4(local));
     var shownPoint=(Vector2)card.Stage.Camera.WorldToScreenPoint(layer.transform.TransformPoint(actual[i]));
     Check(Vector2.Distance(expected,shownPoint)<.35f,"Projected vertex diverged: "+layer.name+"/"+i+" expected "+expected+" actual "+shownPoint);
     var expectedUV=definition.uv[i];if(definition.role==NativeCardRole.Artwork)expectedUV=new Vector2(Mathf.Lerp(crop.x,crop.z,expectedUV.x),Mathf.Lerp(crop.y,crop.w,expectedUV.y));
     Check(Vector2.Distance(expectedUV,uv[i])<.00001f,"Original UV changed");
     if(definition.secondaryUV!=null&&definition.secondaryUV.Length==actual.Length)Check(secondary.Length==actual.Length&&Vector2.Distance(secondary[i],definition.secondaryUV[i])<.00001f,"Secondary UV changed");
     if(definition.sourceNormals!=null&&definition.sourceNormals.Length==actual.Length)Check(normals.Length==actual.Length&&Vector3.Distance(normals[i],definition.sourceNormals[i])<.00001f,"Original shader normal changed");
     Check(colors[i].Equals(expectedColor),"Graphic colour changed");vertices++;
    }
    Check(mesh.triangles.SequenceEqual(definition.triangles),"Native triangle order changed");
    Check(layer.mainTexture!=null&&layer.materialForRendering!=null,"Native texture/material binding missing");
   }
   finally{Object.Destroy(mesh);}
  }
  foreach(var text in shown.GetComponentsInChildren<TMPro.TMP_Text>(false))
  {
   if(!text.enabled||string.IsNullOrEmpty(text.text))continue;
   var borrowed=text.canvasRenderer.GetMesh();if(borrowed==null)continue;var mesh=Object.Instantiate(borrowed);try
   {
    var relative=card.Root.transform.worldToLocalMatrix*text.transform.localToWorldMatrix;
    foreach(var vertex in mesh.vertices)
    {
     var expected=Point(camera,position,rotation,scale,relative.MultiplyPoint3x4(vertex));
     var actual=card.Stage.Camera.WorldToScreenPoint(text.transform.TransformPoint(vertex));
     Check(Vector2.Distance(expected,actual)<.35f,"TMP perspective diverged from native plane");vertices++;
    }
   }
   finally{Object.Destroy(mesh);}
  }
  if(!front)
  {
   var back=shown.GetComponent<CardView>().cardBackground;
   Check(back.enabled&&back.sprite!=null,"Original card back sprite missing");
   var borrowed=back.canvasRenderer.GetMesh();Check(borrowed!=null,"Original back mesh missing");var mesh=Object.Instantiate(borrowed);try
   {
    Check(mesh.vertexCount>=4,"Original back contour missing");
    var relative=card.Root.transform.worldToLocalMatrix*back.transform.localToWorldMatrix;
    foreach(var vertex in mesh.vertices)
    {
     var expected=Point(camera,position,rotation,scale,relative.MultiplyPoint3x4(vertex));
     var actual=card.Stage.Camera.WorldToScreenPoint(back.transform.TransformPoint(vertex));
     Check(Vector2.Distance(expected,actual)<.35f,"Back projection diverged from source camera");vertices++;
    }
   }
   finally{Object.Destroy(mesh);}
  }
  foreach(var graphic in shown.GetComponentsInChildren<Graphic>(true))Check(!graphic.raycastTarget,"Projected visual intercepts input");
  return vertices;
 }
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying,"Play required");
  var e=Object.FindAnyObjectByType<EffectTester>();var opening=e.openingSequence;
  var originalStarter=e.startingPlayer;var originalRandom=UnityEngine.Random.state;float oldTime=Time.timeScale;
  var window=Resources.FindObjectsOfTypeAll<EditorWindow>().First(w=>w.GetType().FullName=="UnityEditor.GameView");var selected=window.GetType().GetProperty("selectedSizeIndex",B);int oldSize=(int)selected.GetValue(window);
  var sizes=typeof(Editor).Assembly.GetType("UnityEditor.GameViewSizes");var group=sizes.GetMethod("GetGroup",B).Invoke(sizes.GetProperty("instance",B).GetValue(null),new[]{window.GetType().GetProperty("currentSizeGroupType",B).GetValue(window)});var g=group.GetType();var added=new List<int>();
  NativeOpeningCardVisual visual=null;NativeMovingCardStage stage=null;GameObject owner=null;int runs=0,vertices=0;
  try
  {
   Time.timeScale=1;e.frontEnd.ShowMenu();await Until(()=>e.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub return did not settle");e.startingPlayer=StartingPlayerSelection.PlayerOne;UnityEngine.Random.InitState(4739918);e.frontEnd.Play();
   await Until(()=>opening.SelectionReady&&opening.Deal.VisualComplete,"Opening did not settle");Time.timeScale=0;await Frame();
   var views=e.mulliganPanel.GetComponentsInChildren<CardView>();var view=views[0];
   var projector=e.mulliganPanel.GetComponent<NativeMulliganPresentation>().boardCamera;
   // This owner is a disposable sibling in the real overlay render hierarchy.
   owner=new GameObject("Temporary moving-card projection oracle",typeof(RectTransform));owner.transform.SetParent(e.mulliganPanel.parent,false);owner.transform.SetSiblingIndex(e.mulliganPanel.GetSiblingIndex()+1);var ownerRect=(RectTransform)owner.transform;ownerRect.anchorMin=Vector2.zero;ownerRect.anchorMax=Vector2.one;ownerRect.offsetMin=ownerRect.offsetMax=Vector2.zero;
   var ambient=Object.FindAnyObjectByType<MatchPresentation>().mulliganShade;
   Check(e.handDisplay.handPanel.GetSiblingIndex()>ambient.GetSiblingIndex()&&e.opponentHandDisplay.handPanel.GetSiblingIndex()>ambient.GetSiblingIndex(),"Static hands are below ambient at snapshot handoff");
   Check(owner.transform.parent==ambient.parent&&owner.transform.GetSiblingIndex()>ambient.GetSiblingIndex(),"Projection owner is below dimming layer");
   float originalAlpha=view.GetComponent<CanvasGroup>()!=null?view.GetComponent<CanvasGroup>().alpha:1;
   stage=new NativeMovingCardStage(owner.transform,projector,2);visual=new NativeOpeningCardVisual(view,stage);
   Check(visual.Root.transform.IsChildOf(stage.Root.transform),"Projected card escaped isolated capture hierarchy");
   Check(stage.Display.transform.IsChildOf(owner.transform)&&!stage.Display.raycastTarget&&stage.Display.GetComponentInParent<Canvas>().rootCanvas.renderMode==RenderMode.ScreenSpaceOverlay,"Card capture is not composed in the overlay");
   var sourcePose=projector.transform.localToWorldMatrix;var sourceMask=projector.cullingMask;
   var groupCheck=visual.Root.GetComponent<CanvasGroup>();if(groupCheck!=null)Check(!groupCheck.blocksRaycasts&&!groupCheck.interactable,"Visual canvas group intercepts input");
   Check(visual.Root.GetComponent<Canvas>().renderMode==RenderMode.WorldSpace,"Original native world-space graphic layout lost");
   var graphics=visual.Front.GetComponentsInChildren<Graphic>(true);var materials=graphics.Select(x=>x.material).ToArray();var textures=graphics.Select(x=>x.mainTexture).ToArray();
   foreach(var size in new[]{new Vector2Int(1240,700),new Vector2Int(1200,900),new Vector2Int(1920,1080)})
   {
    int count=(int)g.GetMethod("GetTotalCount",B).Invoke(group,null),index=-1;
    for(int i=0;i<count;i++){var item=g.GetMethod("GetGameViewSize",B).Invoke(group,new object[]{i});var t=item.GetType();if((int)t.GetProperty("width",B).GetValue(item)==size.x&&(int)t.GetProperty("height",B).GetValue(item)==size.y){index=i;break;}}
    if(index<0){index=count;var entry=Activator.CreateInstance(typeof(Editor).Assembly.GetType("UnityEditor.GameViewSize"),B,null,new object[]{Enum.Parse(typeof(Editor).Assembly.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),size.x,size.y,"Temporary moving-card oracle"},null);g.GetMethod("AddCustomSize",B).Invoke(group,new[]{entry});added.Add(index);}
    var oldTarget=stage.Target;int oldWidth=oldTarget.width,oldHeight=oldTarget.height;
    selected.SetValue(window,index);window.Repaint();await Until(()=>Screen.width==size.x&&Screen.height==size.y,"Resize did not apply");await Frame();
    stage.Sync(projector);await Frame();
    if(oldWidth!=Screen.width||oldHeight!=Screen.height)Check(oldTarget==null||!oldTarget.IsCreated(),"Resize retained old GPU allocation");
    Check(stage.Target!=null&&stage.Target.IsCreated()&&stage.Target.width==Screen.width&&stage.Target.height==Screen.height,"Card capture failed to resize to safe viewport");
    Check(Vector3.Distance(stage.Camera.transform.position,projector.transform.position+stage.Offset)<.00001f&&Quaternion.Angle(stage.Camera.transform.rotation,projector.transform.rotation)<.0001f,"Capture camera did not follow offset source pose");
    for(int r=0;r<4;r++)for(int c=0;c<4;c++)Check(Mathf.Abs(stage.Camera.projectionMatrix[r,c]-projector.projectionMatrix[r,c])<.00001f,"Capture changed source projection");
    // Recovered dimensions plus tilted/anisotropic cases expose loss of depth,
    // perspective, camera aspect or card-thickness-axis conversion.
    foreach(var rotation in new[]{Quaternion.identity,Quaternion.Euler(13,24,-7),Quaternion.Euler(163,21,11)})
    {
     bool front=Quaternion.Angle(rotation,Quaternion.identity)<90;
     var position=new Vector3(-7.740872f,2.87161303f,-4.751679f);var scale=new Vector3(1.1f,.28f,1.1f);
     visual.Pose(projector,position,rotation,scale,true);await Frame();vertices+=Geometry(visual,projector,position,rotation,scale,front);runs++;
    }
    for(int i=0;i<graphics.Length;i++)Check(graphics[i].material==materials[i]&&graphics[i].mainTexture==textures[i],"Projection replaced original material/texture");
   }
   visual.Pose(projector,new Vector3(-7.74f,2.87f,-4.75f),Quaternion.identity,new Vector3(1.1f,.28f,1.1f),false);await Frame();Check(!visual.Root.activeInHierarchy,"Hidden source card remains visible");
   var root=visual.Root;var captureRoot=stage.Root;var image=stage.Display;var target=stage.Target;
   visual.Dispose();visual=null;stage.Dispose();stage=null;await Frame();await Frame();
   Check(root==null&&captureRoot==null&&image==null&&(target==null||!target.IsCreated()),"Projection visual/camera/image/texture leaked");
   Check(view.GetComponent<CanvasGroup>()==null||Mathf.Abs(view.GetComponent<CanvasGroup>().alpha-originalAlpha)<.00001f,"Live card alpha not restored");
   Check(projector.transform.localToWorldMatrix==sourcePose&&projector.cullingMask==sourceMask,"Capture modified original camera pose/culling");
   return "PASS "+runs+" moving-card cases across3viewports: "+vertices+" original mesh vertices match independent source-world projection; front/back, original UV/UV1/normals/colour/triangles/material/texture, overlayaboveambient, no input, hiding, camera/image/texture/rootcleanup. No exact client compositor claim.";
  }
  finally
  {
   visual?.Dispose();stage?.Dispose();if(owner!=null)Object.Destroy(owner);Time.timeScale=1;e.frontEnd.ShowMenu();await Until(()=>e.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub return did not settle");e.startingPlayer=originalStarter;UnityEngine.Random.state=originalRandom;Time.timeScale=oldTime;
   selected.SetValue(window,oldSize);foreach(int i in added.OrderByDescending(x=>x))g.GetMethod("RemoveCustomSize",B).Invoke(group,new object[]{i});window.Repaint();
  }
 }
}
