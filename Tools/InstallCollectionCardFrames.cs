using System;
using System.IO;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Run in clean Edit mode. The collection needs the original colour even
// where the gem's effect mask is zero. Don't reimport the shared textures.
public static class InstallCollectionCardFrames
{
    const string Folder="Assets/_Project/Art/NativeCollection/CardFrames";
    const string Prefab="Assets/_Project/Prefabs/HearthstoneTable/DeckCollectionEntry.prefab";
    const string Source="Assets/_Project/RecoveredInterface/";
    const string Textures=Source+"AssetBundles/essential_base_global-texture-";
    static readonly string[] Sources={
        Source+"SourcePaint/Card_Inhand_Generic.png",
        Textures+"0.unity3d/Card_Inhand_Ability_Mage.png",
        Textures+"2.unity3d/GenFX_Card_InHand_BannerAtlas.png",
        Textures+"2.unity3d/GenFX_Gem_Attack_D.png",
        Textures+"2.unity3d/GenFX_Gem_Health_D.png"
    };

    static DeckCollectionEntry.Paint Import(string path)
    {
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(texture==null)throw new InvalidOperationException("Missing original "+path);
        string dest=Folder+"/"+Path.GetFileName(path);
        if(!File.Exists(dest))File.Copy(path,dest);
        if(!File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(dest)))
            throw new InvalidOperationException("Collection paint differs from "+path);
        AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport);
        var settings=(TextureImporter)AssetImporter.GetAtPath(dest);
        settings.textureType=TextureImporterType.Default;
        settings.sRGBTexture=true;
        settings.alphaSource=TextureImporterAlphaSource.FromInput;
        settings.alphaIsTransparency=false;
        settings.textureCompression=TextureImporterCompression.Uncompressed;
        settings.mipmapEnabled=true;
        settings.filterMode=FilterMode.Trilinear;
        settings.mipMapBias=-.35f;
        settings.wrapMode=texture.wrapMode;
        settings.SaveAndReimport();
        var copy=AssetDatabase.LoadAssetAtPath<Texture2D>(dest);
        if(copy==null||copy.width!=texture.width||copy.height!=texture.height||copy.mipmapCount<2)
            throw new InvalidOperationException("Wrong collection texture size or mip chain "+dest);
        return new DeckCollectionEntry.Paint{source=texture,collection=copy};
    }

    public static string Main()
    {
        if(EditorApplication.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit mode required");
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/_Project/Art/NativeCollection","CardFrames");
        var paint=Sources.Select(Import).ToArray();
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var entry=root.GetComponent<DeckCollectionEntry>();
            if(entry.framePaint==null||!entry.framePaint.SequenceEqual(paint))
            {
                entry.framePaint=paint;
                PrefabUtility.SaveAsPrefabAsset(root,Prefab,out var ok);
                if(!ok)throw new Exception("Collection prefab save failed");
            }
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
        return "Verified and bound "+paint.Length+" original collection textures";
    }
}
