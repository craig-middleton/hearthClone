using System;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
// Full-camera GPU reference is cropped only AFTER rendering and CPU readback.
// It shares no viewport-crop projection code with NativeMulliganConfirmSurface.
public static class VerifyOriginalConfirmProjection
{
 static void Check(bool value,string message){if(!value)throw new Exception("Original Confirm projection: "+message);}
 static async Task Frame(){int before=Time.frameCount;var timeout=System.Diagnostics.Stopwatch.StartNew();while(before==Time.frameCount){if(timeout.Elapsed.TotalSeconds>20)throw new Exception("No Play frames");await Task.Delay(20);}Canvas.ForceUpdateCanvases();}
 static Color[] Read(RenderTexture target)
 {
  var old=RenderTexture.active;var cpu=new Texture2D(target.width,target.height,TextureFormat.RGBAFloat,false,true){hideFlags=HideFlags.HideAndDontSave};
  try{RenderTexture.active=target;cpu.ReadPixels(new Rect(0,0,target.width,target.height),0,0);cpu.Apply();return cpu.GetPixels();}
  finally{RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(cpu);}
 }
 public static async Task<string> Main()
 {
  Check(EditorApplication.isPlaying,"Play required");
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();e.frontEnd.ShowMenu();e.frontEnd.Play();await Frame();await Frame();
  var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();var surface=n.paint;var camera=n.boardCamera;bool effects=n.sourceEffects;n.sourceEffects=false;await Frame();await Frame();
  RenderTexture whole=null;CommandBuffer cmd=null;var old=RenderTexture.active;
  var oldV=Shader.GetGlobalMatrix("unity_MatrixV");var oldP=Shader.GetGlobalMatrix("glstate_matrix_projection");var oldVP=Shader.GetGlobalMatrix("unity_MatrixVP");
  try
  {
   Check(surface.Target!=null&&surface.Target.IsCreated(),"Surface not rendered");
   int width=Screen.width,height=Screen.height;
   whole=new RenderTexture(width,height,24,RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear){hideFlags=HideFlags.HideAndDontSave};whole.Create();
   cmd=new CommandBuffer{name="Independent full-camera original Confirm reference"};cmd.SetRenderTarget(whole);cmd.SetViewport(new Rect(0,0,width,height));cmd.ClearRenderTarget(true,true,Color.clear);
   var projection=GL.GetGPUProjectionMatrix(camera.projectionMatrix,true);var view=camera.worldToCameraMatrix;
   cmd.SetViewProjectionMatrices(view,projection);cmd.SetGlobalMatrix("unity_MatrixVP",projection*view);
   var properties=new MaterialPropertyBlock();properties.SetTexture("_MainTex",surface.paint);properties.SetVector("_BodyTextureST",surface.bodyTextureST);properties.SetColor("_TintColor",surface.glowTint);
   cmd.DrawMesh(surface.bodyMesh,n.body.transform.localToWorldMatrix,surface.sourceMaterial,0,0,properties);
   cmd.DrawMesh(surface.glowMesh,n.glow.localToWorldMatrix,surface.sourceMaterial,0,1,properties);
   cmd.SetViewProjectionMatrices(oldV,oldP);cmd.SetGlobalMatrix("unity_MatrixVP",oldVP);Graphics.ExecuteCommandBuffer(cmd);
   var reference=Read(whole);var actual=Read(surface.Target);var bounds=surface.ScreenBounds;
   int x0=Mathf.RoundToInt(bounds.xMin),y0=SystemInfo.graphicsUVStartsAtTop?height-Mathf.RoundToInt(bounds.yMax):Mathf.RoundToInt(bounds.yMin);
   Check(x0>=0&&y0>=0&&x0+surface.Target.width<=width&&y0+surface.Target.height<=height,"Reference button outside screen");
   double total=0;int large=0;float largest=0;int visible=0;bool additiveOutside=false;
   for(int y=0;y<surface.Target.height;y++)for(int x=0;x<surface.Target.width;x++)
   {
    var expected=reference[(y0+y)*width+x0+x];var got=actual[y*surface.Target.width+x];float maximum=0;
    for(int c=0;c<4;c++){float error=Mathf.Abs(got[c]-expected[c]);Check(!float.IsNaN(error)&&!float.IsInfinity(error),"Nonfinite target");total+=error;maximum=Mathf.Max(maximum,error);}
    if(maximum>.02f)large++;largest=Mathf.Max(largest,maximum);if(expected.a>.99f)visible++;
    if(expected.a==0&&expected.r+expected.g+expected.b>.0001f)additiveOutside=true;
   }
   double mean=total/(actual.Length*4);Check(mean<.003&&large<=Mathf.Max(4,actual.Length/100),"Full-camera/cropped mismatch mean="+mean+", large="+large+", max="+largest);
   Check(visible>actual.Length/5,"Original opaque body absent");Check(additiveOutside,"Persistent source glow contributes no outside-body light");
   var corners=new Vector3[4];surface.rectTransform.GetWorldCorners(corners);
   Check(Vector2.Distance(corners[0],bounds.min)<.6f&&Vector2.Distance(corners[2],bounds.max)<.6f,"UI surface does not cover original source screen bounds");
   var first=surface.Target;surface.enabled=false;Check(surface.Target==null&&!first.IsCreated(),"Disable failed to release GPU allocation");await Frame();await Frame();Check(first==null,"Disable failed to destroy owned target");
   surface.enabled=true;await Frame();await Frame();Check(surface.Target!=null&&surface.Target.IsCreated(),"Re-enable did not rebuild target");
   return "PASS full-camera body+glow perspective/depth vs cropped surface: "+width+"x"+height+", "+actual.Length+" pixels, mean error "+mean.ToString("F6")+", "+large+" large-error edge pixels, max "+largest.ToString("F6")+"; outside-body additive light/body coverage, UI bounds, disable GPU release/deferred destroy/re-enable verified. Source arithmetic has separate oracle.";
  }
  finally
  {
   RenderTexture.active=old;Shader.SetGlobalMatrix("unity_MatrixV",oldV);Shader.SetGlobalMatrix("glstate_matrix_projection",oldP);Shader.SetGlobalMatrix("unity_MatrixVP",oldVP);
   cmd?.Release();if(whole!=null){whole.Release();UnityEngine.Object.DestroyImmediate(whole);}surface.enabled=true;n.sourceEffects=effects;e.frontEnd.ShowMenu();
  }
 }
}
