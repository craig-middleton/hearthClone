using System;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// TavernDoors.png is the unmodified desktop export Texture2D/LoadingScreen.png.
public static class InstallNativeTavern
{
    const string Folder="Assets/_Project/Art/NativeMenu/";
    const string Path=Folder+"TavernDoors.png";

    public static string Main()
    {
        if(EditorApplication.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
        AssetDatabase.ImportAsset(Path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(Path);
        importer.textureType=TextureImporterType.Default;
        importer.spriteImportMode=SpriteImportMode.None;
        importer.mipmapEnabled=false;
        importer.wrapMode=TextureWrapMode.Clamp;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        if(texture==null||texture.width!=1024||texture.height!=1024)throw new Exception("Expected 1024 square LoadingScreen atlas");
        var library=AssetDatabase.LoadAssetAtPath<NativeMenuLibrary>(Folder+"MenuSequence.asset");
        library.tavernDoors=texture;
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssetIfDirty(library);
        return "Bound "+texture.name+" to "+library.name;
    }
}
