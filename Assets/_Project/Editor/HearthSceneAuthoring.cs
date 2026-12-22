using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Shared by the one-off scripts in Tools. No startup hooks or runtime dependencies.
public static class HearthSceneAuthoring
{
    public const string Table = "Assets/Scenes/HearthstoneTable.unity";
    public const string BoardProof = "Assets/Scenes/RecoveredOrgrimmarProof.unity";
    public const string CardProof = "Assets/Scenes/RecoveredInterfaceProof.unity";

    static void CheckIdentity(string path)
    {
        string guid = path switch
        {
            Table => "44c67c68182076832a181fd882ff6c03",
            BoardProof => "84e49139cf3b3eead99acfbd0cddbd5e",
            CardProof => "61c89e48ae63f180abb88ca1c2f4bfb0",
            _ => throw new InvalidOperationException("Unknown authoring target " + path)
        };
        if (!File.Exists(path) || AssetDatabase.AssetPathToGUID(path) != guid ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            throw new InvalidOperationException("Missing or unexpected scene asset " + path);
    }

    static Scene SingleScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            PrefabStageUtility.GetCurrentPrefabStage() != null || SceneManager.sceneCount != 1 ||
            !scene.IsValid() || !scene.isLoaded)
            throw new InvalidOperationException("Open only the intended scene in stopped Edit mode.");
        return scene;
    }

    public static Scene Require(string path = Table)
    {
        var scene = SingleScene();
        if (scene.path != path || scene.isDirty)
            throw new InvalidOperationException("Expected a clean active " + path + ". Preserve any unsaved work.");
        CheckIdentity(path);
        if (!AssetDatabase.IsOpenForEdit(path) || new FileInfo(path).IsReadOnly)
            throw new IOException("Scene is read-only " + path);
        return scene;
    }

    // Tools that open a proof as input must check it before touching the table.
    public static void RequireProof(string path)
    {
        if (path != BoardProof && path != CardProof) throw new InvalidOperationException("Expected a proof scene");
        CheckIdentity(path);
    }

    // The two historical stage installers consume committed source copies only.
    // Verify every manifest entry, including its imported identity, before editing.
    public static void CheckManifest(string folder)
    {
        int expected = folder switch
        {
            "Assets/_Project/Art/NativeMenu/" => 149,
            "Assets/_Project/Art/NativeCollection/" => 217,
            _ => throw new InvalidOperationException("Unknown source stage " + folder)
        };
        var manifest = JObject.Parse(File.ReadAllText(folder + "SourceManifest.json"));
        if (manifest["unresolved"] is not JArray missing || missing.Count != 0 ||
            manifest["files"] is not JArray files || files.Count != expected)
            throw new InvalidDataException("Incomplete source manifest in " + folder);
        var seen = new HashSet<string>();
        foreach (var entry in files)
        {
            var path = (string)(entry["asset"] ?? entry["reused"]);
            var guid = (string)entry["guid"];
            if (string.IsNullOrEmpty(guid) || !seen.Add(guid) || string.IsNullOrEmpty(path) ||
                !path.StartsWith(folder + "Source/", StringComparison.Ordinal) || path.Contains("..") ||
                !File.Exists(path) || AssetDatabase.GUIDToAssetPath(guid) != path ||
                AssetDatabase.LoadMainAssetAtPath(path) == null)
                throw new InvalidDataException("Missing, duplicate or mismatched source asset " + path);
        }
    }

    public static void Save(Scene scene, string path = Table)
    {
        if (scene != SingleScene() || scene.path != path)
            throw new InvalidOperationException("Refusing to save a different scene.");
        CheckIdentity(path);
        if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Save failed for " + path);
    }

    public static void SaveNewProof(Scene scene, string path)
    {
        RequireProof(path);
        if (scene != SingleScene() || !string.IsNullOrEmpty(scene.path))
            throw new InvalidOperationException("Only a new untitled proof can replace a proof scene.");
        if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException("Proof save failed for " + path);
    }
}
