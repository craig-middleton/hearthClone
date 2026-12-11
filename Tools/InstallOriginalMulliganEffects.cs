using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class InstallOriginalMulliganEffects
{
 const string Banner="Assets/_Project/Art/NativeMulliganBannerEffects/";
 const string Confirm="Assets/_Project/Art/NativeMulliganConfirmEffects/";
 static Material Particle(string path,int kind)
 {
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);var texture=mat.GetTexture("_MainTex");
  mat.shader=Shader.Find("HearthClone/Original Mulligan Particles");mat.SetTexture("_MainTex",texture);mat.SetFloat("_Kind",kind);mat.SetFloat("_DstBlend",kind==2?10:1);mat.SetFloat("_CoverageSrc",kind==2?1:0);mat.SetFloat("_CoverageDst",kind==2?10:1);
  EditorUtility.SetDirty(mat);AssetDatabase.SaveAssetIfDirty(mat);return mat;
 }
 public static string Main()
 {
  if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
  AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  foreach(string folder in new[]{Banner,Confirm})
  {Particle(folder+"Source/GenFX_LightMotes1.mat",0);Particle(folder+"Source/GenFX_SmokeFattyAdd.mat",1);Particle(folder+"Source/GenFX_SmokeFatty.mat",2);}
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var p=UnityEngine.Object.FindAnyObjectByType<MatchPresentation>();var board=UnityEngine.Object.FindObjectsByType<NativeBoardPresentation>(FindObjectsInactive.Include).Single();
  var old=board.boardRoot.transform.Find("Original mulligan banner effects");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
  var actor=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Banner+"OriginalBannerEffects.prefab"),e.gameObject.scene);actor.transform.SetParent(board.boardRoot.transform,false);actor.name="Original mulligan banner effects";actor.transform.position=new Vector3(-7.7557516f,4.371788f,-1.8f);
  var glow=actor.GetComponentsInChildren<MeshRenderer>(true).Single(r=>r.name=="GlowOutline_Quad");
  var mat=AssetDatabase.LoadAssetAtPath<Material>(Banner+"Source/Mulligan_Banner_Glow.mat");mat.shader=Shader.Find("HearthClone/Original Mulligan Banner Glow");EditorUtility.SetDirty(mat);AssetDatabase.SaveAssetIfDirty(mat);
  foreach(var r in actor.GetComponentsInChildren<Renderer>(true))r.enabled=false;
  var heading=p.mulliganHeading.transform;var previous=heading.Find("Original banner glow and motes");if(previous!=null)UnityEngine.Object.DestroyImmediate(previous.gameObject);
  var go=new GameObject("Original banner glow and motes",typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeMulliganConfirmSurface),typeof(NativeMulliganBannerEffects));go.transform.SetParent(heading,false);go.transform.SetSiblingIndex(heading.Find("Original parchment banner").GetSiblingIndex()+1);
  var surface=go.GetComponent<NativeMulliganConfirmSurface>();surface.raycastTarget=false;surface.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/NativeMulliganConfirm/SurfaceComposite_Compatibility.mat");
  var fx=go.GetComponent<NativeMulliganBannerEffects>();fx.boardCamera=board.boardCamera;fx.actor=actor;fx.glow=glow.transform;fx.glowMesh=glow.GetComponent<MeshFilter>().sharedMesh;fx.glowMaterial=mat;fx.surface=surface;
  var body=actor.GetComponentsInChildren<MeshRenderer>(true).Single(r=>r.name=="BannerMulligan");fx.body=body.transform;fx.bodyMesh=body.GetComponent<MeshFilter>().sharedMesh;
  const string depthPath=Banner+"OriginalDepth_Compatibility.mat";var depth=AssetDatabase.LoadAssetAtPath<Material>(depthPath);if(depth==null){depth=new Material(Shader.Find("HearthClone/Original Mulligan Depth"));AssetDatabase.CreateAsset(depth,depthPath);}fx.depthMaterial=depth;AssetDatabase.SaveAssetIfDirty(depth);
  var n=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();
  n.particlePrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Confirm+"OriginalConfirmParticles.prefab");
  n.echo=n.body.transform.Find("ButtonFloaty2GlowEcho_mesh");n.echoMesh=n.echo.GetComponent<MeshFilter>().sharedMesh;
  var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/_Project/Art/NativeMulliganConfirm/Source/AllyInHandScryLines.anim");
  var binds=AnimationUtility.GetCurveBindings(clip);
  n.echoAlpha=AnimationUtility.GetEditorCurve(clip,binds.First(b=>b.propertyName.EndsWith("_TintColor.a")));n.echoEnabled=AnimationUtility.GetEditorCurve(clip,binds.First(b=>b.propertyName=="m_Enabled"));
  actor.SetActive(false);foreach(var c in actor.GetComponentsInChildren<Component>(true))if(c!=null&&PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
  EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);
  return "Original banner scrolling mesh+3 native particle systems and Confirm Echo curves/3 native particles installed; current pose/layout preserved, safe source components only.";
 }
}
