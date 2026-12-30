using System;
using System.Linq;
using System.Collections.Generic;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class InstallOriginalOpening
{
 const string Coin="Assets/_Project/Art/NativeCoinOpening/";
 const string Summon="Assets/_Project/Art/NativeCoinSummon/";
 static void Material(string path,string shader,int kind=-1)
 {
  var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null)throw new Exception(path);
  m.shader=Shader.Find(shader);if(m.shader==null)throw new Exception(shader);
  if(kind>=0){m.SetFloat("_Kind",kind);m.SetFloat("_DstBlend",1);m.SetFloat("_CoverageSrc",0);m.SetFloat("_CoverageDst",1);}
  EditorUtility.SetDirty(m);AssetDatabase.SaveAssetIfDirty(m);
 }
 static NativeOpeningLibrary.Clip Clip(string path)
 {
  var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);var tracks=new Dictionary<string,NativeTurnTimerLibrary.Track>();var scalars=new List<NativeOpeningLibrary.Scalar>();
  foreach(var b in AnimationUtility.GetCurveBindings(clip))
  {
   var curve=AnimationUtility.GetEditorCurve(clip,b);
   if(b.type==typeof(Transform))
   {
    if(!tracks.TryGetValue(b.path,out var t)){t=new NativeTurnTimerLibrary.Track{path=b.path};tracks[b.path]=t;}
    var names=new Dictionary<string,string>{{"m_LocalPosition.x","px"},{"m_LocalPosition.y","py"},{"m_LocalPosition.z","pz"},{"m_LocalRotation.x","rx"},{"m_LocalRotation.y","ry"},{"m_LocalRotation.z","rz"},{"m_LocalRotation.w","rw"},{"m_LocalScale.x","sx"},{"m_LocalScale.y","sy"},{"m_LocalScale.z","sz"}};
    if(!names.TryGetValue(b.propertyName,out var field))throw new Exception("Unsupported source transform: "+b.propertyName);
    typeof(NativeTurnTimerLibrary.Track).GetField(field).SetValue(t,curve);
   }
   else scalars.Add(new NativeOpeningLibrary.Scalar{path=b.path,property=b.propertyName,classId=b.type==typeof(Material)?21:b.type==typeof(GameObject)?1:b.type==typeof(MeshRenderer)?23:0,curve=curve});
  }
  return new NativeOpeningLibrary.Clip{name=clip.name,duration=clip.length,transforms=tracks.Values.ToArray(),scalars=scalars.ToArray()};
 }
 public static string Main()
 {
  HearthSceneAuthoring.Require();
  AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  Material(Coin+"Source/MulliganCoinDrop1-mat_coin.mat","HearthClone/Original Coin Reflection");
  Material(Coin+"Source/MulliganCoinDrop1-mat_coinGlint_New.mat","HearthClone/Original Coin Glint");
  Material(Coin+"Source/MulliganCoinManaCap.mat","HearthClone/Original Coin Dissolve");
  Material(Coin+"Source/FX_GlowCoin.mat","HearthClone/Original Coin Fresnel");
  Material(Coin+"Source/MulliganCoinManaHoverGlow.mat","HearthClone/Original Coin Hover");
  foreach(var name in new[]{"CoinSpawn-cointrail1","CoinSpawn-cointrail2","CoinSpawn-coinstarburst1","CoinSpawn-cointstars"})Material(Coin+"Source/"+name+".mat","HearthClone/Original Mulligan Particles",0);
  foreach(var name in new[]{"GenFX_BlueMotes_Grave","GenFX_GoldMotes_Grave","GenFX_CoinBurstMote"})Material(Coin+"Source/"+name+".mat","HearthClone/Original Mulligan Particles",1);
  string path=Coin+"OriginalOpening.asset";var lib=AssetDatabase.LoadAssetAtPath<NativeOpeningLibrary>(path);if(lib==null){lib=ScriptableObject.CreateInstance<NativeOpeningLibrary>();AssetDatabase.CreateAsset(lib,path);}
  lib.coinPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Coin+"OriginalCoinRig.prefab");
  Material(Summon+"Source/GenFX_Card_Ability_Echo.mat","HearthClone/Original Mulligan Particles",0);
  Material(Summon+"Source/GenFX_BlueMotes_Grave.mat","HearthClone/Original Mulligan Particles",1);
  lib.summonPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Summon+"OriginalCoinSummon.prefab");
  lib.clips=AssetDatabase.FindAssets("t:AnimationClip",new[]{Coin,Summon}).Select(g=>Clip(AssetDatabase.GUIDToAssetPath(g))).ToArray();
  lib.coinBirth=AssetDatabase.LoadAssetAtPath<AudioClip>(Coin+"Source/the_coin_card.wav");
  lib.coinFlip=AssetDatabase.LoadAssetAtPath<AudioClip>(Coin+"Source/FX_MulliganCoin03_CoinFlip.wav");
  lib.coinCastStart=AssetDatabase.LoadAssetAtPath<AudioClip>(Coin+"Source/Holy_Targeted_Start_01.wav");
  lib.coinCastLoop=AssetDatabase.LoadAssetAtPath<AudioClip>(Coin+"Source/Holy_Targeted_Loop_01.wav");
  if(!lib.coinFlip||!lib.coinBirth||!lib.coinCastStart||!lib.coinCastLoop)
   throw new System.InvalidOperationException("Missing Coin audio in "+Coin+"Source");
  EditorUtility.SetDirty(lib);AssetDatabase.SaveAssetIfDirty(lib);
  var match=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var presentation=UnityEngine.Object.FindAnyObjectByType<MatchPresentation>();
  var sequence=match.GetComponent<NativeOpeningSequence>()??match.gameObject.AddComponent<NativeOpeningSequence>();
  var deal=match.GetComponent<NativeMulliganOpeningDeal>()??match.gameObject.AddComponent<NativeMulliganOpeningDeal>();
  sequence.match=match;sequence.Deal=deal;sequence.library=lib;sequence.layout=match.mulliganPanel.GetComponent<NativeMulliganPresentation>();sequence.boardCamera=match.handDisplay.drawPresentation.boardCamera;
  sequence.layout.openingDeal=deal;
  var old=match.mulliganPanel.parent.Find("Original opening Coin surface");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
  var go=new GameObject("Original opening Coin surface",typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeMulliganConfirmSurface));go.transform.SetParent(match.mulliganPanel.parent,false);go.transform.SetSiblingIndex(match.mulliganPanel.GetSiblingIndex()+1);
  sequence.surface=go.GetComponent<NativeMulliganConfirmSurface>();sequence.surface.raycastTarget=false;sequence.surface.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/NativeMulliganConfirm/SurfaceComposite_Compatibility.mat");go.SetActive(false);
  match.openingSequence=sequence;presentation.openingSequence=sequence;
  sequence.ambientShade=presentation.mulliganShade.GetComponent<Image>();
  presentation.mulliganShade.SetParent(match.mulliganPanel.parent,false);presentation.mulliganShade.SetSiblingIndex(Math.Min(match.handDisplay.handPanel.GetSiblingIndex(),match.opponentHandDisplay.handPanel.GetSiblingIndex()));
  EditorSceneManager.MarkSceneDirty(match.gameObject.scene);HearthSceneAuthoring.Save(match.gameObject.scene);
  return "Original Coin shader bindings and "+lib.clips.Length+" explicit curve sets prepared: "+string.Join(", ",lib.clips.Select(c=>c.name+"="+c.duration));
 }
}
