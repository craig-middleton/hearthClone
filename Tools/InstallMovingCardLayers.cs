using System;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class InstallMovingCardLayers
{
 public static string Main()
 {
  HearthSceneAuthoring.Require();
  var match=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
  var shade=UnityEngine.Object.FindAnyObjectByType<MatchPresentation>().mulliganShade;
  var hand=match.handDisplay.handPanel;var other=match.opponentHandDisplay.handPanel;
  if(shade.parent!=hand.parent||hand.parent!=other.parent)throw new Exception("Expected shared table overlay");
  // Original card actors are unlit. Board ambient must not dim a kept card again
  // when its moving snapshot hands back to the persistent hand view.
  shade.SetSiblingIndex(Math.Min(hand.GetSiblingIndex(),other.GetSiblingIndex()));
  EditorSceneManager.MarkSceneDirty(shade.gameObject.scene);HearthSceneAuthoring.Save(shade.gameObject.scene);
  return "Ambient remains above board/hero HUD and below both hands/mulligan/cards; source framing, assets and timing unchanged.";
 }
}
