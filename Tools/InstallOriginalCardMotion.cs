using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InstallOriginalCardMotion
{
    public static string Main()
    {
        var scene = HearthSceneAuthoring.Require();
        var game = UnityEngine.Object.FindObjectsByType<EffectTester>(FindObjectsInactive.Include).Single();
        var camera = UnityEngine.Object.FindObjectsByType<NativeBoardPresentation>(FindObjectsInactive.Include).Single().boardCamera;
        foreach (var display in new[] { game.handDisplay, game.opponentHandDisplay })
        {
            var motion = display.GetComponent<NativeCardDrawPresentation>();
            if (motion == null) motion = display.gameObject.AddComponent<NativeCardDrawPresentation>();
            motion.boardCamera = camera; motion.opponent = display == game.opponentHandDisplay;
            display.drawPresentation = motion; EditorUtility.SetDirty(display); EditorUtility.SetDirty(motion);
        }
        EditorSceneManager.MarkSceneDirty(scene); HearthSceneAuthoring.Save(scene);
        return "Installed original friendly/opponent deck draw presentation using recovered board camera; saved playable scene.";
    }
}
