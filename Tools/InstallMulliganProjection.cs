using System;
using System.Linq;
using HearthstoneClone.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class InstallMulliganProjection
{
 public static string Main()
 {
  if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var board=UnityEngine.Object.FindObjectsByType<NativeBoardPresentation>(FindObjectsInactive.Include).Single();
  var projection=e.mulliganPanel.GetComponent<NativeMulliganProjection>();if(projection==null)projection=e.mulliganPanel.gameObject.AddComponent<NativeMulliganProjection>();
  var camera=board.boardRoot.transform.Find("Mulligan reference projection");
  if(camera==null){var go=new GameObject("Mulligan reference projection",typeof(Camera));go.transform.SetParent(board.boardRoot.transform,false);camera=go.transform;}
  projection.boardCamera=board.boardCamera;projection.projectionCamera=camera.GetComponent<Camera>();projection.projectionCamera.enabled=false;projection.designAspect=4f/3f;
  projection.row=e.mulliganPanel.GetComponent<NativeMulliganPresentation>();projection.confirm=e.confirmMulliganButton.GetComponent<NativeMulliganConfirmPresentation>();projection.banner=UnityEngine.Object.FindObjectsByType<NativeMulliganBannerEffects>(FindObjectsInactive.Include).Single();
  var heading=UnityEngine.Object.FindAnyObjectByType<MatchPresentation>().mulliganHeading.transform;
  projection.parchment=(RectTransform)heading.Find("Original parchment banner");projection.headline=heading.Find("Starting Hand").GetComponent<TMP_Text>();projection.caption=heading.Find("Original caption").GetComponent<TMP_Text>();
  var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/NativeMulligan/OriginalChooseBanner.prefab");
  var body=original.transform.Find("BannerMulligan");
  Vector3[] Corners(string name,float w,float h)
  {
   var anchor=body.Find(name);return new[]{new Vector3(-w*.5f,-h*.5f,0),new Vector3(-w*.5f,h*.5f,0),new Vector3(w*.5f,h*.5f,0),new Vector3(w*.5f,-h*.5f,0)}.Select(v=>body.InverseTransformPoint(anchor.TransformPoint(v))).ToArray();
  }
  projection.bannerPoints=projection.banner.bodyMesh.vertices;
  projection.headlineCorners=Corners("HeadlineText",1.82f,.24f);projection.captionCorners=Corners("CaptionText",2.68f,.22f);
  projection.Apply();EditorSceneManager.MarkSceneDirty(e.gameObject.scene);EditorSceneManager.SaveScene(e.gameObject.scene);
  return "Reference-derived4:3width framing installed for mulligan only. Original geometry/anchors shared across cards/banner/Confirm/effects/input; normal board camera and draw destination unchanged. Not an original runtime camera-law claim.";
 }
}
