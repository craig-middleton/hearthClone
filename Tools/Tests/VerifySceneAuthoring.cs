// Compile together with the scene tools in a disposable Editor project only.
// Never opens Play mode or invokes a successful installer.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class VerifySceneAuthoring
{
    static void Refused(Action call, string expected)
    {
        try { call(); }
        catch (Exception ex) when (ex.GetBaseException() is InvalidOperationException error &&
                                   error.Message.Contains(expected)) { return; }
        throw new Exception("Missing refusal for " + expected);
    }

    static void CheckWriters(string expected)
    {
        // The scratch runner copies only the 33 scene writers into this directory.
        var paths = Directory.GetFiles("Assets/_Project/Editor/Batch8", "*.cs");
        if (paths.Length != 33) throw new Exception("Incomplete scene writer fixture");
        foreach (var path in paths)
        {
            var type = typeof(VerifySceneAuthoring).Assembly.GetType(Path.GetFileNameWithoutExtension(path), true);
            var main = type.GetMethod("Main", BindingFlags.Public | BindingFlags.Static);
            object[] args = main.GetParameters().Select(p => p.HasDefaultValue ? p.DefaultValue : null).ToArray();
            Refused(() => main.Invoke(null, args), expected);
        }
        Debug.Log("33 scene writers refused " + expected);
    }

    public static void Run()
    {
        if (!Application.isBatchMode || PlayerSettings.productName != "HearthCloneAuthoringScratch")
            throw new Exception("Use the disposable authoring fixture only");
        EditorSceneManager.OpenScene("Assets/Scenes/TestScene.unity");
        CheckWriters("Expected a clean active");
        var table = EditorSceneManager.OpenScene(HearthSceneAuthoring.Table);
        HearthSceneAuthoring.Require();
        HearthSceneAuthoring.CheckManifest("Assets/_Project/Art/NativeMenu/");
        HearthSceneAuthoring.CheckManifest("Assets/_Project/Art/NativeCollection/");
        Refused(() => InstallNativeMenu.Main(), "Regeneration only");
        Refused(() => InstallNativeCollection.Main(), "Regeneration only");
        Refused(() => InstallNativePlayableBoard.Main(), "Regeneration only");
        Refused(() => HearthSceneAuthoring.Save(table, HearthSceneAuthoring.CardProof), "different scene");
        Refused(() => HearthSceneAuthoring.SaveNewProof(table, HearthSceneAuthoring.Table), "Expected a proof");
        if (table.isDirty) throw new Exception("Preflight dirtied the table");
        var other = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(table);
        EditorSceneManager.MarkSceneDirty(other);
        CheckWriters("Open only");
        Refused(() => HearthSceneAuthoring.Save(table), "Open only");
        if (!other.isDirty || table.isDirty) throw new Exception("Changed unrelated scene state");
        EditorSceneManager.CloseScene(other, true);
        EditorSceneManager.MarkSceneDirty(table);
        CheckWriters("Expected a clean active");
        if (!table.isDirty) throw new Exception("Saved pending work");
        EditorSceneManager.OpenScene(HearthSceneAuthoring.BoardProof);
        Refused(() => CreateRecoveredBoardProof.Main(), "Regeneration only");
        EditorSceneManager.OpenScene(HearthSceneAuthoring.CardProof);
        Refused(() => CreateRecoveredCardProof.Main(), "Regeneration only");
        Debug.Log("AUTHORING PASS clean preflight, both manifests, wrong/dirty/additive scenes, save targets and five regeneration defaults");
    }
}
