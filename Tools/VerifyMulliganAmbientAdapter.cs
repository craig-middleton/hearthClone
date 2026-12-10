using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public static class VerifyMulliganAmbientAdapter
{
 static void Check(bool b,string s){if(!b)throw new Exception("Mulligan ambient: "+s);}
 public static string Main()
 {
  var p=UnityEngine.Object.FindObjectsByType<MatchPresentation>(FindObjectsInactive.Include).Single();
  var image=p.mulliganShade.GetComponent<Image>();var source=image.material;
  Check(source.shader.name=="HearthClone/UI/Mulligan Ambient Adapter"&&image.color==Color.white&&!image.raycastTarget,"Wrong live dimmer or input interception");
  var expected=new Color(.1607843f,.1921569f,.282353f,1).linear;
  var factor=source.GetVector("_AmbientRGB");for(int i=0;i<3;i++)Check(Mathf.Abs(factor[i]-expected[i])<.000001f,"Source ambient/conversion changed");
  var material=new Material(source){hideFlags=HideFlags.HideAndDontSave};
  var target=new RenderTexture(32,32,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear){hideFlags=HideFlags.HideAndDontSave};
  var cpu=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true){hideFlags=HideFlags.HideAndDontSave};
  var mesh=new Mesh{hideFlags=HideFlags.HideAndDontSave};mesh.vertices=new[]{new Vector3(-1,-1,0),new Vector3(-1,1,0),new Vector3(1,1,0),new Vector3(1,-1,0)};mesh.triangles=new[]{0,1,2,0,2,3};
  var old=RenderTexture.active;var oldView=Shader.GetGlobalMatrix("unity_MatrixV");var oldProjection=Shader.GetGlobalMatrix("glstate_matrix_projection");var oldVP=Shader.GetGlobalMatrix("unity_MatrixVP");
  var commands=new CommandBuffer{name="Disposable source ambient blend check"};
  try
  {
   target.Create();var destination=new Color(.2f,.4f,.7f,.63f);
   foreach(int clip in new[]{0,1,2})
   {
    material.SetInt("_StencilComp",8);material.SetVector("_ClipRect",clip==2?new Vector4(2,2,3,3):new Vector4(-2,-2,2,2));
    if(clip==0)material.DisableKeyword("UNITY_UI_CLIP_RECT");else material.EnableKeyword("UNITY_UI_CLIP_RECT");
    commands.Clear();commands.SetRenderTarget(target);commands.ClearRenderTarget(true,true,destination);
    var view=Matrix4x4.Translate(new Vector3(0,0,-5));var projection=GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-1,1,-1,1,.1f,10),true);
    commands.SetViewProjectionMatrices(view,projection);commands.SetGlobalMatrix("unity_MatrixVP",projection*view);
    commands.DrawMesh(mesh,Matrix4x4.identity,material,0,0);
    commands.SetViewProjectionMatrices(oldView,oldProjection);commands.SetGlobalMatrix("unity_MatrixVP",oldVP);Graphics.ExecuteCommandBuffer(commands);
    RenderTexture.active=target;cpu.ReadPixels(new Rect(16,16,1,1),0,0);cpu.Apply();var actual=cpu.GetPixel(0,0);
    for(int c=0;c<4;c++){float wanted=destination[c]*(clip==2||c==3?1:expected[c]);Check(Mathf.Abs(actual[c]-wanted)<.0002f,"Blend/clip/alpha mismatch case"+clip+" channel"+c+": "+actual);}
   }
   return "PASS recovered ambient values, explicit Linear conversion, multiplicative RGB/no double alpha attenuation, clip inside/outside identity and nonblocking live shade. Full source lighting/raise sequence remains separate.";
  }
  finally{RenderTexture.active=old;commands.Release();target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(cpu);UnityEngine.Object.DestroyImmediate(mesh);UnityEngine.Object.DestroyImmediate(material);}
 }
}
