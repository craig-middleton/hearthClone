using System;
using UnityEngine;
using UnityEngine.Rendering;
public static class VerifyMulliganDepth
{
 public static string Main()
 {
  var depth=new Material(Shader.Find("HearthClone/Original Mulligan Depth"));var paint=new Material(Shader.Find("HearthClone/Original Mulligan Particles"));paint.SetFloat("_Kind",0);paint.SetFloat("_ColorMul",1);paint.SetColor("_Color",Color.white);
  var mesh=new Mesh();mesh.vertices=new[]{new Vector3(-1,-1,0),new Vector3(-1,1,0),new Vector3(1,1,0),new Vector3(1,-1,0)};mesh.triangles=new[]{0,1,2,0,2,3};mesh.colors=new[]{Color.white,Color.white,Color.white,Color.white};mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
  var target=new RenderTexture(8,8,24,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);var cpu=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true);var cmd=new CommandBuffer();var old=RenderTexture.active;var v=Shader.GetGlobalMatrix("unity_MatrixV");var p=Shader.GetGlobalMatrix("glstate_matrix_projection");var vp=Shader.GetGlobalMatrix("unity_MatrixVP");
  try
  {
   target.Create();foreach(int z in new[]{-1,1})
   {
    cmd.Clear();cmd.SetRenderTarget(target);cmd.ClearRenderTarget(true,true,new Color(.1f,.2f,.3f,.4f));var view=Matrix4x4.Translate(new Vector3(0,0,-5));var projection=GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-1,1,-1,1,.1f,10),true);cmd.SetViewProjectionMatrices(view,projection);cmd.SetGlobalMatrix("unity_MatrixVP",projection*view);cmd.DrawMesh(mesh,Matrix4x4.identity,depth);cmd.DrawMesh(mesh,Matrix4x4.Translate(new Vector3(0,0,z)),paint);cmd.SetViewProjectionMatrices(v,p);cmd.SetGlobalMatrix("unity_MatrixVP",vp);Graphics.ExecuteCommandBuffer(cmd);RenderTexture.active=target;cpu.ReadPixels(new Rect(4,4,1,1),0,0);cpu.Apply();var c=cpu.GetPixel(0,0);float expected=z<0?.1f:1.1f;if(Mathf.Abs(c.r-expected)>.002f||Mathf.Abs(c.a-.4f)>.002f)throw new Exception("Original banner depth failed front/back "+z+": "+c);
   }
   return "PASS original banner depth writes without colour/coverage change; behind particles occluded, front particles retain additive light.";
  }
  finally{RenderTexture.active=old;cmd.Release();target.Release();foreach(var o in new UnityEngine.Object[]{depth,paint,mesh,target,cpu})UnityEngine.Object.DestroyImmediate(o);}
 }
}
