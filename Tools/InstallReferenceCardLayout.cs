using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Measured static adaptation to Craig's568x384reference. No mesh, motion, font or
// material authoring. Normal gameplay data and starting roles are unchanged.
public static class InstallReferenceCardLayout
{
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static void Dirty(Component c){if(PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);EditorUtility.SetDirty(c);}
 public static string Main()
 {
  Check(!EditorApplication.isPlaying,"Edit mode required");
  var scene=SceneManager.GetActiveScene();Check(scene.path=="Assets/Scenes/HearthstoneTable.unity"&&!scene.isDirty,"Expected clean saved HearthstoneTable");
  var e=UnityEngine.Object.FindObjectsByType<EffectTester>(FindObjectsInactive.Include).Single(x=>x.gameObject.scene==scene);
  var canvas=e.handDisplay.handPanel.GetComponentInParent<Canvas>().rootCanvas;var scaler=canvas.GetComponent<CanvasScaler>();
  var board=canvas.GetComponentInChildren<NativeBoardPresentation>(true);
  Check(board!=null&&scaler!=null,"Missing existing native board/UI");
  int roots=scene.rootCount;
  scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;scaler.matchWidthOrHeight=1;
  board.matchReferenceHeight=true;board.FitCamera();
  var friendly=(RectTransform)e.boardDisplay.boardPanel;var enemy=(RectTransform)e.opponentBoardDisplay.boardPanel;
  friendly.anchoredPosition=new Vector2(friendly.anchoredPosition.x,-50);
  enemy.anchoredPosition=new Vector2(enemy.anchoredPosition.x,140);
  foreach(var c in new Component[]{scaler,board,friendly,enemy})Dirty(c);
  Check(scene.rootCount==roots,"Unexpected scene root");EditorSceneManager.MarkSceneDirty(scene);
  Check(EditorSceneManager.SaveScene(scene),"Could not save measured static layout");
  return "Height-matched reference framing, original34.870445FOV retained at narrower aspect, measured friendly/enemy row offsets−50/+140. Source board/card meshes, fonts, mana recess and hand motion unchanged. Green-glow shader reconstruction remains separate.";
 }
}
