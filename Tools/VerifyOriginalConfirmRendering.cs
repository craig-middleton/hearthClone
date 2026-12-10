using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
// Independent arithmetic oracle transcribed from original Hero/Additive/Additive DXBC.
// Diagnostic geometry/textures are disposable test data; no recovered asset is changed.
public static class VerifyOriginalConfirmRendering
{
 static void Check(bool value,string message){if(!value)throw new Exception("Original Confirm GPU: "+message);}
 static Color Draw(Material material,Mesh quad,Texture texture,Color tint,Color destination,int pass)
 {
  var target=new RenderTexture(8,8,24,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear){hideFlags=HideFlags.HideAndDontSave};
  var cpu=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true){hideFlags=HideFlags.HideAndDontSave};
  var cmd=new CommandBuffer();var old=RenderTexture.active;
  var oldV=Shader.GetGlobalMatrix("unity_MatrixV");var oldP=Shader.GetGlobalMatrix("glstate_matrix_projection");var oldVP=Shader.GetGlobalMatrix("unity_MatrixVP");
  try
  {
   target.Create();cmd.SetRenderTarget(target);cmd.ClearRenderTarget(true,true,destination);
   var view=Matrix4x4.identity;var projection=GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-1,1,-1,1,-1,1),true);
   cmd.SetViewProjectionMatrices(view,projection);cmd.SetGlobalMatrix("unity_MatrixVP",projection);
   var block=new MaterialPropertyBlock();block.SetTexture("_MainTex",texture);block.SetColor("_TintColor",tint);block.SetVector("_BodyTextureST",new Vector4(1,1,0,0));
   cmd.DrawMesh(quad,Matrix4x4.identity,material,0,pass,block);
   cmd.SetViewProjectionMatrices(oldV,oldP);cmd.SetGlobalMatrix("unity_MatrixVP",oldVP);Graphics.ExecuteCommandBuffer(cmd);
   RenderTexture.active=target;cpu.ReadPixels(new Rect(4,4,1,1),0,0);cpu.Apply();return cpu.GetPixel(0,0);
  }
  finally{RenderTexture.active=old;Shader.SetGlobalMatrix("unity_MatrixV",oldV);Shader.SetGlobalMatrix("glstate_matrix_projection",oldP);Shader.SetGlobalMatrix("unity_MatrixVP",oldVP);cmd.Release();target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(cpu);}
 }
 public static string Main()
 {
  var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/NativeMulliganConfirm/SettledSurface_Compatibility.mat");Check(material!=null,"Install surface first");
  var texture=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true){hideFlags=HideFlags.HideAndDontSave};
  var quad=new Mesh{hideFlags=HideFlags.HideAndDontSave};quad.vertices=new[]{new Vector3(-1,-1),new Vector3(-1,1),new Vector3(1,1),new Vector3(1,-1)};quad.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};quad.triangles=new[]{0,1,2,0,2,3};
  var dest=new Color(.07f,.11f,.19f,.63f);int count=0;
  try
  {
   foreach(var tex in new[]{new Color(.2f,.4f,.7f,.3f),new Color(.8f,.1f,.3f,1)})
   foreach(var tint in new[]{new Color(.053825453f,.11775625f,.27450982f,.7019608f),new Color(.17f,.32f,.68f,0),new Color(.1f,.3f,.2f,.2f)})
   {
    texture.SetPixel(0,0,tex);texture.Apply();var actual=Draw(material,quad,texture,tint,dest,1);
    // Unity converts original Color-type RGB on upload in this Linear project.
    // Alpha is unchanged. This oracle conversion is independent of the render shader.
    var uploaded=QualitySettings.activeColorSpace==ColorSpace.Linear?tint.linear:tint;
    float sourceAlpha=tex.a*2*uploaded.a;var expected=dest;
    for(int i=0;i<3;i++)expected[i]+=tex[i]*2*uploaded[i]*sourceAlpha;
    // Surface adapter keeps source body coverage, not additive alpha accumulation.
    for(int i=0;i<4;i++)Check(Mathf.Abs(actual[i]-expected[i])<.002f,"Case"+count+" channel"+i+" expected="+expected+" actual="+actual);
    count++;
   }
   return "PASS "+count+" independent original additive texture/tint/alpha cases; zero-alpha echo contributes zero, settled source Color-property upload preserved, body-coverage alpha retained. Does not certify full source compositor or particles.";
  }
  finally{UnityEngine.Object.DestroyImmediate(quad);UnityEngine.Object.DestroyImmediate(texture);}
 }
}
