using System;
using System.IO;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only the supplied atlases and projected quads are needed to reinstall.
public static class InstallNativeTavern
{
    const string Folder="Assets/_Project/Art/NativeMenu/";
    const string Sequence=Folder+"MenuSequence.asset";

    static Texture2D Atlas(string name,int side)
    {
        string path=Folder+"Tavern"+name+".png";
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Default;
        importer.spriteImportMode=SpriteImportMode.None;
        importer.mipmapEnabled=false;
        importer.wrapMode=TextureWrapMode.Clamp;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(texture==null||texture.width!=side||texture.height!=side)throw new Exception("Unexpected atlas at "+path);
        return texture;
    }

    public static string Main()
    {
        if(EditorApplication.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
        string json=File.ReadAllText("Docs/Recovery/TavernLayers.json");
        var layers=JsonUtility.FromJson<NativeMenuLibrary.TavernLayers>(json);
        foreach(var quad in new[]{layers.title,layers.blue,layers.cyan,layers.upper,layers.lower})
            if(quad==null||quad.frame.z<=0||quad.frame.w<=0||quad.uv.z<=0||quad.uv.w<=0)
                throw new Exception("Incomplete tavern quad");
        var shader=Shader.Find("HearthClone/Original Mulligan Particles");
        if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("Missing additive shader");
        var doors=Atlas("Doors",1024);
        // Keep the approved title separate from the recovered TavernTitle.png.
        var title=Atlas("TitleMidGold",1024);
        var spirals=Atlas("Spirals",128);
        var light=Atlas("Light",128);
        var library=AssetDatabase.LoadAssetAtPath<NativeMenuLibrary>(Sequence);
        var materials=AssetDatabase.LoadAllAssetsAtPath(Sequence).OfType<Material>().ToArray();
        Material Additive(string name,Texture2D texture,Color tint)
        {
            var mat=materials.SingleOrDefault(m=>m.name==name);
            if(mat==null)
            {
                mat=new Material(shader){name=name};
                AssetDatabase.AddObjectToAsset(mat,library);
            }
            mat.shader=shader;
            mat.mainTexture=texture;
            mat.SetFloat("_Kind",1);
            mat.SetColor("_TintColor",tint);
            EditorUtility.SetDirty(mat);
            return mat;
        }
        library.tavernDoors=doors;
        library.tavernTitle=title;
        library.tavernLayers=layers;
        // Glow.UpdateAlpha uses white RGB. The animated alpha comes from each UI vertex.
        library.tavernSpirals=Additive("Tavern LogoGlows",spirals,Color.white);
        library.tavernLight=Additive("Tavern LoadingScreenGlows",light,new Color(.5f,.5f,.5f,.5f));
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssetIfDirty(library);
        return "Bound doors, mid-gold HearthClone title, two spiral pulses and both light planes to "+library.name;
    }
}
