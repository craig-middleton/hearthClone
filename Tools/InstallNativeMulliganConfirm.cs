using System;
using System.Collections.Generic;
using UnityEngine.TextCore.LowLevel;
using System.Linq;
using HearthstoneClone.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class InstallNativeMulliganConfirm
{
 const string F="Assets/_Project/Art/NativeMulliganConfirm/";
 public static string Main()
 {
  if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
  AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var board=UnityEngine.Object.FindObjectsByType<NativeBoardPresentation>(FindObjectsInactive.Include).Single();
  var previous=board.boardRoot.transform.Find("Original ordinary mulligan Confirm");if(previous!=null)UnityEngine.Object.DestroyImmediate(previous.gameObject);
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(F+"MulliganButton_Renderable.prefab");
  var actor=(GameObject)PrefabUtility.InstantiatePrefab(prefab,e.gameObject.scene);actor.name="Original ordinary mulligan Confirm";actor.transform.SetParent(board.boardRoot.transform,false);
  actor.transform.SetPositionAndRotation(new Vector3(-7.740872f,2.87161303f,-8.0540152f),Quaternion.Euler(90,90,90));
  var paint=AssetDatabase.LoadAssetAtPath<Texture2D>(F+"Source/Button_Floaty2.png");
  var mat=AssetDatabase.LoadAssetAtPath<Material>(F+"Body_Compatibility.mat");
  if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));AssetDatabase.CreateAsset(mat,F+"Body_Compatibility.mat");}
  mat.SetTexture("_BaseMap",paint);mat.SetColor("_BaseColor",Color.white);mat.SetTextureScale("_BaseMap",new Vector2(.95f,.95f));mat.SetTextureOffset("_BaseMap",new Vector2(.025f,.025f));EditorUtility.SetDirty(mat);AssetDatabase.SaveAssetIfDirty(mat);
  foreach(var r in actor.GetComponentsInChildren<MeshRenderer>(true)){r.sharedMaterial=mat;r.enabled=r.name=="ButtonFloaty2_mesh";}
  var moving=actor.transform.Find("Button_FloatyButton");moving.Find("GameObjectContainerDisabled").gameObject.SetActive(false);
  var body=moving.Find("GameObjectContainer/ButtonFloaty2_mesh").GetComponent<Renderer>();
  var textAnchor=moving.Find("UberText");if(textAnchor==null)throw new Exception("Original text anchor missing");
  var button=e.confirmMulliganButton;foreach(Transform child in button.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
  button.GetComponent<UnityEngine.UI.Image>().color=Color.clear;
  var surfaceMaterial=Material(F+"SettledSurface_Compatibility.mat","HearthClone/Original Confirm Surface");
  surfaceMaterial.SetTexture("_MainTex",paint);surfaceMaterial.SetVector("_BodyTextureST",new Vector4(.95f,.95f,.025f,.025f));
  surfaceMaterial.SetColor("_TintColor",new Color(.053825453f,.11775625f,.27450982f,.7019608f));
  EditorUtility.SetDirty(surfaceMaterial);AssetDatabase.SaveAssetIfDirty(surfaceMaterial);
  var compositeMaterial=Material(F+"SurfaceComposite_Compatibility.mat","HearthClone/UI/Original Confirm Composite");
  var surfaceObject=new GameObject("Original Confirm source surface",typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeMulliganConfirmSurface));surfaceObject.transform.SetParent(button.transform,false);
  var paintGraphic=surfaceObject.GetComponent<NativeMulliganConfirmSurface>();paintGraphic.raycastTarget=false;
  var glow=body.transform.Find("ButtonFloaty2Glow_mesh");
  paintGraphic.bodyMesh=body.GetComponent<MeshFilter>().sharedMesh;paintGraphic.glowMesh=glow.GetComponent<MeshFilter>().sharedMesh;
  paintGraphic.paint=paint;paintGraphic.sourceMaterial=surfaceMaterial;paintGraphic.material=compositeMaterial;
  foreach(var r in actor.GetComponentsInChildren<Renderer>(true))r.enabled=false;
  var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(F+"ConfirmFont.asset");
  if(font==null)
  {
   font=TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Art/NativeDamageSplats/Source/Belwe_Outline.ttf"),70,12,GlyphRenderMode.SDFAA,512,512,AtlasPopulationMode.Dynamic,false);
   if(!font.TryAddCharacters("Confirm"))throw new Exception("Original font lacks Confirm glyphs");
   font.name="Original Confirm Belwe Outline";font.atlasPopulationMode=AtlasPopulationMode.Static;
   AssetDatabase.CreateAsset(font,F+"ConfirmFont.asset");AssetDatabase.AddObjectToAsset(font.material,font);
   foreach(var atlas in font.atlasTextures)AssetDatabase.AddObjectToAsset(atlas,font);AssetDatabase.SaveAssetIfDirty(font);
  }
  var textMaterial=AssetDatabase.LoadAssetAtPath<Material>(F+"Caption_Compatibility.mat");
  if(textMaterial==null){textMaterial=new Material(font.material);AssetDatabase.CreateAsset(textMaterial,F+"Caption_Compatibility.mat");}
  textMaterial.SetFloat("_OutlineWidth",2f/(font.atlasPadding+1));textMaterial.SetColor("_OutlineColor",Color.black);textMaterial.EnableKeyword("OUTLINE_ON");EditorUtility.SetDirty(textMaterial);AssetDatabase.SaveAssetIfDirty(textMaterial);
  var textStage=new GameObject("Temporary active Confirm text canvas",typeof(RectTransform),typeof(Canvas));textStage.hideFlags=HideFlags.HideAndDontSave;textStage.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
  NativeDamageSplatGraphic captionGraphic=null;
  try
  {
  var generator=new GameObject("Temporary Confirm source glyph generator",typeof(RectTransform),typeof(TextMeshProUGUI));generator.transform.SetParent(textStage.transform,false);
  var text=generator.GetComponent<TextMeshProUGUI>();text.font=font;text.fontSharedMaterial=textMaterial;text.text="Confirm";text.fontStyle=FontStyles.Bold;
  text.color=Color.white;text.fontSize=40;text.alignment=TextAlignmentOptions.Center;text.enableAutoSizing=false;text.textWrappingMode=TextWrappingModes.NoWrap;text.overflowMode=TextOverflowModes.Overflow;Canvas.ForceUpdateCanvases();text.ForceMeshUpdate(true,true);
  var glyphMesh=text.mesh;int glyphVertices=text.textInfo.meshInfo[0].vertexCount;if(glyphVertices!=28)throw new Exception("Expected seven original Confirm glyphs, found "+glyphVertices+" vertices");float size=.005f;var bounds=text.textBounds;
  while((bounds.size.x*size>.81f||bounds.size.y*size>.47f)&&size>.001f)size=Mathf.Max(.001f,size*.95f);
  captionGraphic=Graphic(button.transform,"Original Confirm source glyphs");
  captionGraphic.sourcePoints=glyphMesh.vertices.Take(glyphVertices).Select(v=>(v-bounds.center)*size).ToArray();var uv0=new List<Vector4>();glyphMesh.GetUVs(0,uv0);
  captionGraphic.sourceGlyphUV0=uv0.Take(glyphVertices).ToArray();captionGraphic.sourceUV1=glyphMesh.uv2.Take(glyphVertices).ToArray();captionGraphic.sourceTriangles=glyphMesh.triangles.Take(glyphVertices/4*6).ToArray();
  captionGraphic.glyphUnitScale=size;captionGraphic.paint=font.atlasTexture;captionGraphic.material=textMaterial;
  }
  finally { UnityEngine.Object.DestroyImmediate(textStage); }
  var native=button.GetComponent<NativeMulliganConfirmPresentation>();if(native==null)native=button.gameObject.AddComponent<NativeMulliganConfirmPresentation>();
  native.input=button;native.boardCamera=board.boardCamera;native.actor=actor.transform;native.buttonBody=moving;native.mouseOverBone=actor.transform.Find("MouseOverBone");native.body=body;native.glow=glow;native.paint=paintGraphic;native.caption=captionGraphic;native.textAnchor=textAnchor;
  foreach(var t in actor.GetComponentsInChildren<Transform>(true))t.gameObject.layer=board.boardCamera.gameObject.layer;
  foreach(var c in actor.GetComponentsInChildren<Component>(true))if(c!=null&&PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
  actor.SetActive(false);EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);
  return "Correct ordinary MulliganButton source128vertexbody plus original persistent4vertexGlow, perspective/depth surface, runtimepose/textfont/hoverbone installed; projected sourcecollider input. Birth/particles remain separate.";
 }
 static Material Material(string path,string shaderName)
 {
  var shader=Shader.Find(shaderName);if(shader==null)throw new Exception("Missing compatibility shader: "+shaderName);
  var material=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}
  else if(material.shader!=shader){material.shader=shader;EditorUtility.SetDirty(material);}
  AssetDatabase.SaveAssetIfDirty(material);return material;
 }
 static NativeDamageSplatGraphic Graphic(Transform parent,string name)
 {
  var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeDamageSplatGraphic));go.transform.SetParent(parent,false);
  var rect=(RectTransform)go.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
  var graphic=go.GetComponent<NativeDamageSplatGraphic>();graphic.raycastTarget=false;return graphic;
 }
}
