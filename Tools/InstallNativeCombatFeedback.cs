using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only binds the already-baked source libraries to existing playable components.
// No broad art installer, source actor instantiation or unrelated asset save.
public static class InstallNativeCombatFeedback
{
    const string ScenePath="Assets/Scenes/HearthstoneTable.unity";
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static void Dirty(Component component)
    {
        if(PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        EditorUtility.SetDirty(component);
    }
    public static string Main()
    {
        Check(!EditorApplication.isPlaying,"Edit mode required");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        Check(scene.isLoaded&&scene==SceneManager.GetActiveScene()&&!scene.isDirty,"Expected clean active HearthstoneTable; preserve unrelated scene work");
        var match=UnityEngine.Object.FindObjectsByType<EffectTester>(FindObjectsInactive.Include).Single(e=>e.gameObject.scene==scene);
        var board=UnityEngine.Object.FindObjectsByType<NativeBoardPresentation>(FindObjectsInactive.Include).Single(e=>e.gameObject.scene==scene);
        Check(match.battleEffects!=null&&match.battleEffects.overlay!=null&&match.areaSpellAnimator!=null,"Expected existing combat/area/overlay bindings");
        Check(board.boardRoot!=null&&board.boardCamera!=null,"Expected original native board/camera");
        var impacts=AssetDatabase.LoadAssetAtPath<NativeAttackImpactLibrary>("Assets/_Project/Art/NativeAttackImpacts/NativeAttackImpacts.asset");
        var splats=AssetDatabase.LoadAssetAtPath<NativeDamageSplatLibrary>("Assets/_Project/Art/NativeDamageSplats/NativeDamageSplats.asset");
        Check(impacts!=null&&impacts.entries.Length==3&&splats!=null,"Bake both intended original feedback libraries first");
        foreach(var entry in impacts.entries)
        {
            Check(entry.prefab!=null,"Missing playable original impact prefab");
            foreach(var renderer in entry.prefab.GetComponentsInChildren<Renderer>(true))
                Check((board.boardCamera.cullingMask&(1<<renderer.gameObject.layer))!=0,"Original impact layer is outside native camera mask");
        }
        int roots=scene.rootCount;
        var fx=match.battleEffects;
        var impactPresentation=fx.GetComponent<NativeAttackImpacts>();
        if(impactPresentation==null)impactPresentation=fx.gameObject.AddComponent<NativeAttackImpacts>();
        impactPresentation.library=impacts;impactPresentation.boardRoot=board.boardRoot.transform;
        var splatPresentation=fx.GetComponent<NativeDamageSplatPresentation>();
        if(splatPresentation==null)splatPresentation=fx.gameObject.AddComponent<NativeDamageSplatPresentation>();
        splatPresentation.library=splats;splatPresentation.overlay=fx.overlay;splatPresentation.boardCamera=board.boardCamera;
        fx.originalAttackImpacts=impactPresentation;fx.originalDamageSplats=splatPresentation;
        match.areaSpellAnimator.originalDamageSplats=splatPresentation;
        foreach(var component in new Component[]{impactPresentation,splatPresentation,fx,match.areaSpellAnimator})Dirty(component);
        Check(scene.rootCount==roots,"Feedback authoring introduced an unexpected scene root");
        EditorSceneManager.MarkSceneDirty(scene);
        Check(EditorSceneManager.SaveScene(scene),"Could not save intended combat feedback bindings");
        return "Original impact/splat libraries bound to existing combat and area presentation; native board/camera/overlay reused, no new scene roots. Missing6–7 impact remains explicit. Shared targeting is composition-wired in code.";
    }
}
