using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Independent CPU oracle transcribed from the original DXBC evidence, not the
// compatibility shader implementation. See Coin-opening-shader-oracle.md.
public static class VerifyOriginalOpeningShaders
{
 sealed class Fixture:IDisposable
 {
  public readonly Mesh mesh=new Mesh();
  public readonly RenderTexture target=new RenderTexture(32,32,24,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);
  readonly Texture2D cpu=new Texture2D(1,1,TextureFormat.RGBAFloat,false,true);
  readonly CommandBuffer cb=new CommandBuffer();
  readonly RenderTexture oldTarget=RenderTexture.active;
  readonly Matrix4x4 oldV=Shader.GetGlobalMatrix("unity_MatrixV"),oldP=Shader.GetGlobalMatrix("glstate_matrix_projection"),oldVP=Shader.GetGlobalMatrix("unity_MatrixVP");
  readonly Vector4 oldTime=Shader.GetGlobalVector("_Time");
  public readonly List<UnityEngine.Object> owned=new List<UnityEngine.Object>();
  public readonly Vector3[] vertices={new Vector3(-2,-2,0),new Vector3(-2,2,0),new Vector3(2,2,0),new Vector3(2,-2,0)};
  public Fixture(){target.Create();mesh.vertices=vertices;mesh.triangles=new[]{0,1,2,0,2,3};owned.Add(mesh);owned.Add(cpu);owned.Add(target);}
  public Material Material(string suffix){var shader=Shader.Find("HearthClone/Original Coin "+suffix);Check(shader!=null,"missing "+suffix+" shader");Check(shader.isSupported,"unsupported "+suffix+" shader");var m=new Material(shader);owned.Add(m);return m;}
  public Texture2D Texture(int variant)
  {
   var t=new Texture2D(8,8,TextureFormat.RGBAFloat,false,true){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Repeat};
   for(int y=0;y<8;y++)for(int x=0;x<8;x++)t.SetPixel(x,y,new Color(.08f+.08f*x,.11f+.07f*y,.13f+.025f*(x+y),.12f+.065f*x+.025f*y)*(variant==1?.7f:1));
   t.Apply();owned.Add(t);return t;
  }
  public void Inputs(Vector2 uv,Color color,Vector3 normal)
  {mesh.uv=new[]{uv,uv,uv,uv};mesh.colors=new[]{color,color,color,color};mesh.normals=new[]{normal,normal,normal,normal};}
  public Color Draw(Material material,Matrix4x4 pose,Color destination)
  {
   cb.Clear();cb.SetRenderTarget(target);cb.ClearRenderTarget(true,true,destination);
   var projection=GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-1,1,-1,1,-2,2),true);
   cb.SetViewProjectionMatrices(Matrix4x4.identity,projection);cb.SetGlobalMatrix("unity_MatrixVP",projection);
   // Deliberately different from each _SequenceTime: source-time adaptation is
   // explicitly supplied by the effect owner, not the unrelated Unity clock.
   cb.SetGlobalVector("_Time",new Vector4(2.13f,42.6f,85.2f,127.8f));
   cb.DrawMesh(mesh,pose,material,0,0);
   cb.SetViewProjectionMatrices(oldV,oldP);cb.SetGlobalMatrix("unity_MatrixVP",oldVP);cb.SetGlobalVector("_Time",oldTime);
   Graphics.ExecuteCommandBuffer(cb);RenderTexture.active=target;cpu.ReadPixels(new Rect(16,16,1,1),0,0);cpu.Apply();return cpu.GetPixel(0,0);
  }
  public void Dispose(){RenderTexture.active=oldTarget;Shader.SetGlobalVector("_Time",oldTime);cb.Release();target.Release();foreach(var o in owned)if(o!=null)UnityEngine.Object.DestroyImmediate(o);}
 }
 static void Check(bool value,string message){if(!value)throw new Exception("Original opening shaders: "+message);}
 static Color Uploaded(Color c){return c.linear;}
 static Color Saturate(Color c){for(int i=0;i<4;i++)c[i]=Mathf.Clamp01(c[i]);return c;}
 static int Wrap(int x){return (x%8+8)%8;}
 static Color Sample(Texture2D t,Vector2 uv)
 {
  float x=uv.x*8-.5f,y=uv.y*8-.5f;int ix=Mathf.FloorToInt(x),iy=Mathf.FloorToInt(y);
  return Color.LerpUnclamped(Color.LerpUnclamped(t.GetPixel(Wrap(ix),Wrap(iy)),t.GetPixel(Wrap(ix+1),Wrap(iy)),x-ix),Color.LerpUnclamped(t.GetPixel(Wrap(ix),Wrap(iy+1)),t.GetPixel(Wrap(ix+1),Wrap(iy+1)),x-ix),y-iy);
 }
 static Vector2 UV(Vector2 uv,Vector4 st){return new Vector2(uv.x*st.x+st.z,uv.y*st.y+st.w);}
 static Color Blend(Color source,Color destination,int kind)
 {
  // 0 opaque; 1 original One/OneMinusSrcAlpha; 2 straight RGB/coverage alpha;
  // 3 original SrcAlpha/One RGB with alpha Zero/One overlay adaptation.
  if(kind==0)return source;
  var result=destination;
  for(int c=0;c<3;c++)result[c]=kind==1?source[c]+destination[c]*(1-source.a):source[c]*source.a+destination[c]*(kind==2?1-source.a:1);
  result.a=kind==3?destination.a:source.a+destination.a*(1-source.a);return result;
 }
 static void Compare(string name,Color actual,Color expected)
 {for(int c=0;c<4;c++)Check(Mathf.Abs(actual[c]-expected[c])<.004f,name+" channel"+c+" expected "+expected+" actual "+actual);}
 public static string Main()
 {
  Check(QualitySettings.activeColorSpace==ColorSpace.Linear,"oracle requires the project's Linear colour space");
  Check(SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat),"linear HDR target unavailable");
  int count=0;
  using(var f=new Fixture())
  {
   var main=f.Texture(0);var fx=f.Texture(1);var spec=f.Texture(0);
   var uv=new Vector2(.237f,.391f);var vertex=new Color(.61f,.47f,.79f,.43f);var tint=new Color(.37f,.62f,.81f,.71f);var uploaded=Uploaded(tint);
   var dest=new Color(.071f,.137f,.193f,.29f);var st=new Vector4(.73f,1.17f,.13f,-.08f);
   var reflection=f.Material("Reflection");reflection.SetTexture("_MainTex",main);reflection.SetTexture("_SpecTex",spec);reflection.SetTexture("_ReflTex",fx);reflection.SetVector("_MainTex_ST",st);reflection.SetFloat("_LightingBlend",0);
   // Source fragment never references the stale material _Color; make it conspicuous.
   if(reflection.HasProperty("_Color"))reflection.SetColor("_Color",new Color(.04f,.93f,.17f,.08f));
   for(int i=0;i<4;i++)
   {
    float time=.13f*i,rotation=.4f-.09f*i,intensity=.7f+.4f*i;
    var pose=Matrix4x4.TRS(new Vector3(.03f,-.07f,.12f),Quaternion.Euler(0,0,13+11*i),new Vector3(1.2f,.83f,1.7f));var normal=new Vector3(.3f+.17f*i,.4f,.68f);
    f.Inputs(uv,vertex,normal);reflection.SetFloat("_SequenceTime",time);reflection.SetFloat("_ReflectionRotation",rotation);reflection.SetFloat("_ReflectionIntensity",intensity);
    var baseUV=UV(uv,st);var worldNormal=pose.MultiplyVector(normal);
    // World x of pixel centre16.5/32 under the fixed orthographic projection;
    // world z is constant on this XY plane, unaffected by Z-only rotation.
    var reflectUV=new Vector2(.14f*((16.5f/32*2-1)-.3f*baseUV.x*worldNormal.x)+4*time*rotation,.14f*(.12f-.3f*baseUV.x*worldNormal.z)+4*time*rotation);
    Color expected=Saturate(Sample(main,baseUV)+Sample(spec,baseUV)*Sample(fx,reflectUV)*(.5f*intensity));
    Compare("reflection world/rawnormal/time "+i,f.Draw(reflection,pose,dest),expected);count++;
   }
   var glint=f.Material("Glint");glint.SetTexture("_MainTex",main);glint.SetTexture("_FxTex",fx);glint.SetVector("_MainTex_ST",st);glint.SetFloat("_LightingBlend",0);
   for(int i=0;i<4;i++)
   {
    f.Inputs(uv,vertex,Vector3.forward);var color=tint;color.a=i==3?.09f:.71f;
    glint.SetColor("_Color",color);glint.SetFloat("_Intensity",1.3f);glint.SetFloat("_FxIntensity",2.2f);glint.SetFloat("_ScrollX",.11f+.19f*i);glint.SetFloat("_ScrollY",-.16f);glint.SetFloat("_ScaleX",1.4f);glint.SetFloat("_ScaleY",.72f);
    if(glint.HasProperty("_OffsetX"))glint.SetFloat("_OffsetX",20+i);
    glint.SetVector("_FxTex_ST",new Vector4(7,5,3,2));
    var baseUV=UV(uv,st);var sample=Sample(main,baseUV);var colour=Uploaded(color);
    Color original=new Color(sample.r*colour.r,sample.g*colour.g,sample.b*colour.b,sample.a*(colour.a-sample.a));
    original*=Sample(fx,new Vector2(baseUV.x*1.4f+.11f+.19f*i,baseUV.y*.72f-.16f))*vertex*(2*1.3f*2.2f);
    // Negative alpha is deliberately retained by source PS; clear-zero removes
    // driver-dependent out-of-range destination-factor behaviour from this case.
    Color background=i==3?Color.clear:dest;
    Compare("manual glint unsaturated/UV "+i,f.Draw(glint,Matrix4x4.identity,background),Blend(original,background,1));count++;
   }
   var dissolve=f.Material("Dissolve");dissolve.SetTexture("_MainTex",main);dissolve.SetTexture("_DissolveTex",fx);dissolve.SetVector("_MainTex_ST",st);dissolve.SetFloat("_LightingBlend",0);dissolve.SetColor("_Color",tint);
   var edge=new Color(.78f,.39f,.21f,.4f);dissolve.SetColor("_EdgeColor",edge);dissolve.SetFloat("_EdgeIntensity",1.1f);dissolve.SetFloat("_EdgeSize",.24f);dissolve.SetFloat("_DarkenSize",.67f);dissolve.SetFloat("_DarkenIntensity",.09f);dissolve.SetFloat("_Cutout",2.3f);dissolve.SetFloat("_ScrollX",.31f);dissolve.SetFloat("_ScrollY",-.22f);dissolve.SetFloat("_Scale",1.6f);
   for(int i=0;i<6;i++)
   {
    float time=.17f*i,amount=-.15f+.19f*i;bool defaultEdge=i==5;
    f.Inputs(uv,vertex,Vector3.forward);dissolve.SetFloat("_SequenceTime",time);dissolve.SetFloat("_Dissolve",amount);dissolve.SetTexture("_EdgeDetailTex",defaultEdge?null:spec);
    // These two STs are absent from original register use. Main ST drives BOTH
    // base and dissolve lookups; raw UV + source time drives edge detail.
    dissolve.SetVector("_DissolveTex_ST",new Vector4(5,3,.8f,.7f));dissolve.SetVector("_EdgeDetailTex_ST",new Vector4(4,7,.9f,.6f));
    var baseUV=UV(uv,st);Color sample=Sample(main,baseUV);float noise=Sample(fx,baseUV).r;float d=noise-amount;
    float alpha=sample.a*uploaded.a*(1-Mathf.Pow(Mathf.Clamp01(1-noise+amount),2.3f));float dark=Mathf.Clamp01(d+.24f*.67f),edgeMix=Mathf.Clamp01(d+.48f);
    float detail=defaultEdge?1:Sample(spec,(uv+new Vector2(.31f,-.22f)*time)*1.6f).r;var edgeColour=Uploaded(edge);
    var original=new Color(0,0,0,alpha);
    for(int c=0;c<3;c++){float e=edgeColour[c]*1.1f*detail;original[c]=edgeMix*(dark*(sample[c]*uploaded[c]+.09f)-.09f-e)+e;}
    original*=vertex;
    Compare("dissolve sourceUV/defaultedge/coverage "+i,f.Draw(dissolve,Matrix4x4.identity,dest),Blend(original,dest,2));count++;
   }
   var fresnel=f.Material("Fresnel");fresnel.SetColor("_Color",tint);fresnel.SetFloat("_ElectricityBrightness",1.7f);
   for(int i=0;i<4;i++)
   {
    float q=new[]{.23f,.71f,1.4f,-.3f}[i];var pose=Matrix4x4.TRS(new Vector3(.1f,-.12f,.2f),Quaternion.Euler(0,0,31),new Vector3(1.2f,.8f,1.7f));var camera=new Vector3(.4f,.8f,-3);
    f.Inputs(uv,vertex,Vector3.forward);var normals=new Vector3[4];for(int v=0;v<4;v++)normals[v]=(camera-pose.MultiplyPoint3x4(f.vertices[v])).normalized*q;f.mesh.normals=normals;fresnel.SetVector("_SourceCameraPosition",camera);
    // Each SOURCE raw normal has the same dot q with its vertex view vector.
    // This makes source vertex interpolation exactly constant, while incorrect
    // normal normalization/object-to-world adaptation remains observable.
    float facing=1-Mathf.Clamp01(1-q);Color original=Saturate(uploaded*(1.7f*facing*facing));
    Compare("fresnel raw normal/view "+i,f.Draw(fresnel,pose,dest),Blend(original,dest,3));count++;
   }
   var hover=f.Material("Hover");hover.SetTexture("_MainTex",main);hover.SetColor("_Color",tint);hover.SetFloat("_LightingBlend",0);
   for(int i=0;i<3;i++)
   {
    var transform=new Vector4(.7f+.2f*i,1.1f,.13f*i,-.07f);hover.SetVector("_MainTex_ST",transform);f.Inputs(uv,vertex,Vector3.forward);
    if(hover.HasProperty("_TintColor"))hover.SetColor("_TintColor",Color.red);
    var original=Sample(main,UV(uv,transform))*vertex*uploaded*2;
    Compare("hover 2Color/ST/coverage "+i,f.Draw(hover,Matrix4x4.identity,dest),Blend(original,dest,3));count++;
   }
  }
  return "PASS "+count+" independent original DXBC shader cases: Reflection raw transformed normals/world UV/time; unsaturated manual Glint; Dissolve main/noise/edge UV, default-white edge and cutout; Fresnel raw normals/view; Hover 2Color; Linear HDR RGB and adapted coverage alpha. No full original compositor claim.";
 }
}
