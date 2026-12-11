using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
public static class VerifyMulliganEffectShaders
{
 static void Check(bool b,string s){if(!b)throw new Exception("Original mulligan shaders: "+s);}
 public static string Main()
 {
  var tex=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true);var fx=new Texture2D(8,8,TextureFormat.RGBAFloat,false,true){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Repeat};
  for(int y=0;y<8;y++)for(int x=0;x<8;x++)fx.SetPixel(x,y,new Color(.1f+.07f*x,.2f+.05f*y,.3f,.4f));fx.Apply();
  var mesh=new Mesh();mesh.vertices=new[]{new Vector3(-1,-1,0),new Vector3(-1,1,0),new Vector3(1,1,0),new Vector3(1,-1,0)};mesh.triangles=new[]{0,1,2,0,2,3};mesh.uv=new[]{new Vector2(.23f,.31f),new Vector2(.23f,.31f),new Vector2(.23f,.31f),new Vector2(.23f,.31f)};
  Color vertex=new Color(.6f,.4f,.8f,.35f);mesh.colors=new[]{vertex,vertex,vertex,vertex};
  var particle=new Material(Shader.Find("HearthClone/Original Mulligan Particles"));var banner=new Material(Shader.Find("HearthClone/Original Mulligan Banner Glow"));
  var target=new RenderTexture(8,8,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);var cpu=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true);var cb=new CommandBuffer();var oldTarget=RenderTexture.active;
  var oldV=Shader.GetGlobalMatrix("unity_MatrixV");var oldP=Shader.GetGlobalMatrix("glstate_matrix_projection");var oldVP=Shader.GetGlobalMatrix("unity_MatrixVP");var oldTime=Shader.GetGlobalVector("_Time");int count=0;
  Color original=new Color(.23f,.47f,.68f,.3f),tint=new Color(.7f,.4f,.6f,.45f),dest=new Color(.07f,.13f,.19f,.37f);
  try
  {
   target.Create();tex.SetPixel(0,0,original);tex.Apply();
   for(int mode=0;mode<4;mode++)for(int clock=0;clock<3;clock++)
   {
    Material m=mode==3?banner:particle;float time=clock*.43f;var uploaded=tint.linear;Color src;
    m.SetTexture("_MainTex",tex);m.SetColor(mode==0||mode==3?"_Color":"_TintColor",tint);
    if(mode<3)
    {
     m.SetFloat("_Kind",mode);m.SetFloat("_ColorMul",2);m.SetFloat("_Intensity",.8f);m.SetFloat("_Alpha",.7f);m.SetFloat("_DstBlend",mode==2?10:1);m.SetFloat("_CoverageSrc",mode==2?1:0);m.SetFloat("_CoverageDst",mode==2?10:1);
     src=original*vertex*uploaded*2;if(mode==2){src.r*=.8f;src.g*=.8f;src.b*=.8f;src.a*=.7f;}
    }
    else
    {
     m.SetTexture("_FxTex",fx);m.SetFloat("_Intensity",1);m.SetFloat("_FxIntensity",2.22f);m.SetFloat("_ScrollX",1);m.SetFloat("_ScrollY",1);m.SetFloat("_ScaleX",1);m.SetFloat("_ScaleY",1);
     // Independent original register equation and bilinear source-cloud lookup.
     float u=(.23f+time)*8-.5f,v=(.31f+time)*8-.5f;int x=(int)Mathf.Floor(u),y=(int)Mathf.Floor(v);float ax=u-x,ay=v-y;
     Color a=Color.LerpUnclamped(fx.GetPixel((x%8+8)%8,(y%8+8)%8),fx.GetPixel(((x+1)%8+8)%8,(y%8+8)%8),ax);
     Color b=Color.LerpUnclamped(fx.GetPixel((x%8+8)%8,((y+1)%8+8)%8),fx.GetPixel(((x+1)%8+8)%8,((y+1)%8+8)%8),ax);
     var noise=Color.LerpUnclamped(a,b,ay);src=new Color(original.r*uploaded.r,original.g*uploaded.g,original.b*uploaded.b,original.a*(uploaded.a-original.a))*noise*vertex*(2*uploaded.a*2.22f);for(int c=0;c<4;c++)src[c]=Mathf.Clamp01(src[c]);
    }
    var expect=dest;for(int c=0;c<3;c++)expect[c]=mode==3?src[c]+dest[c]*(1-src.a):src[c]*src.a+dest[c]*(mode==2?1-src.a:1);expect.a=mode==2||mode==3?src.a+dest.a*(1-src.a):dest.a;
    cb.Clear();cb.SetRenderTarget(target);cb.ClearRenderTarget(true,true,dest);var projection=GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-1,1,-1,1,-1,1),true);cb.SetViewProjectionMatrices(Matrix4x4.identity,projection);cb.SetGlobalMatrix("unity_MatrixVP",projection);cb.SetGlobalVector("_Time",new Vector4(time,time*20,time*40,time*60));cb.DrawMesh(mesh,Matrix4x4.identity,m);cb.SetViewProjectionMatrices(oldV,oldP);cb.SetGlobalMatrix("unity_MatrixVP",oldVP);cb.SetGlobalVector("_Time",oldTime);Graphics.ExecuteCommandBuffer(cb);
    RenderTexture.active=target;cpu.ReadPixels(new Rect(4,4,1,1),0,0);cpu.Apply();var actual=cpu.GetPixel(0,0);for(int c=0;c<4;c++)Check(Mathf.Abs(actual[c]-expect[c])<.002f,"mode"+mode+" clock"+clock+" expected "+expect+" actual "+actual);count++;
   }
   return "PASS "+count+" independent original DXBC cases: motes ColorMul RGBA, additive tint, transparent intensity/alpha and coverage, banner cloud UV/time/colour/saturation and premultiplied blending.";
  }
  finally{RenderTexture.active=oldTarget;Shader.SetGlobalVector("_Time",oldTime);cb.Release();target.Release();foreach(var o in new UnityEngine.Object[]{tex,fx,mesh,particle,banner,target,cpu})UnityEngine.Object.DestroyImmediate(o);}
 }
}
