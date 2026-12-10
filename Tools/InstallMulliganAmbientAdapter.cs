using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class InstallMulliganAmbientAdapter
{
 public static string Main()
 {
  if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
  var p=UnityEngine.Object.FindObjectsByType<MatchPresentation>(FindObjectsInactive.Include).Single();
  var shader=Shader.Find("HearthClone/UI/Mulligan Ambient Adapter");if(shader==null||!shader.isSupported)throw new Exception("Ambient adapter shader unavailable");
  const string path="Assets/_Project/Art/NativeMulligan/MulliganAmbientAdapter.mat";
  var material=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(material==null){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}
  // Board.SetMulliganLighting recovered ambient. Colour conversion adapts the
  // source-visible colour to our Linear canvas; this is not a full lit shader port.
  var ambient=new Color(.1607843f,.1921569f,.282353f,1).linear;
  material.SetVector("_AmbientRGB",new Vector4(ambient.r,ambient.g,ambient.b,1));
  EditorUtility.SetDirty(material);AssetDatabase.SaveAssetIfDirty(material);
  var style=p.mulliganPanel.GetComponent<NativeMulliganPresentation>();
  style.compositionOffset=Vector2.zero; // Remove historical card lift; use source world projection.
  var shade=p.mulliganShade.GetComponent<Image>();shade.material=material;shade.color=Color.white;shade.raycastTarget=false;
  EditorSceneManager.MarkSceneDirty(p.gameObject.scene);EditorSceneManager.SaveScene(p.gameObject.scene);
  return "Source blue ambient compatibility multiplier installed on existing shade, affecting board/hero/HUD below cards. No replacement art, source lighting shader or raise-lights sequence claimed.";
 }
}
