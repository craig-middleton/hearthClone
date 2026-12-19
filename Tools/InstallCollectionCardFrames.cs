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

    static DeckCollectionEntry.Paint Import(string path,bool mipmaps=true)
    {
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(texture==null)throw new InvalidOperationException("Missing original "+path);
        string dest=Folder+"/"+Path.GetFileName(path);
        if(!File.Exists(dest))File.Copy(path,dest);
        if(!File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(dest)))
            throw new InvalidOperationException("Collection paint differs from "+path);
        AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport);
        var copy=Configure(dest,texture.wrapMode,mipmaps,FilterMode.Trilinear,mipmaps?-.35f:-.5f);
        if(copy.width!=texture.width||copy.height!=texture.height)
            throw new InvalidOperationException("Wrong collection texture size "+dest);
        return new DeckCollectionEntry.Paint{source=texture,collection=copy};
    }

    static Texture2D Configure(string dest,TextureWrapMode wrap,bool mipmaps,FilterMode filter,float bias)
    {
        var settings=(TextureImporter)AssetImporter.GetAtPath(dest);
        settings.textureType=TextureImporterType.Default;
        settings.sRGBTexture=true;
        settings.alphaSource=TextureImporterAlphaSource.FromInput;
        settings.alphaIsTransparency=false;
        settings.textureCompression=TextureImporterCompression.Uncompressed;
        settings.mipmapEnabled=mipmaps;
        settings.filterMode=filter;
        settings.mipMapBias=bias;
        settings.wrapMode=wrap;
        settings.SaveAndReimport();
        var copy=AssetDatabase.LoadAssetAtPath<Texture2D>(dest);
        if(copy==null||(copy.mipmapCount>1)!=mipmaps)
            throw new InvalidOperationException("Unexpected collection texture mip count "+dest);
        return copy;
    }

    static T Save<T>(T value,string name) where T:UnityEngine.Object
    {
        string path=Folder+"/"+name;
        var existing=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!existing){AssetDatabase.CreateAsset(value,path);return value;}
        value.name=existing.name;
        EditorUtility.CopySerializedIfDifferent(value,existing);
        UnityEngine.Object.DestroyImmediate(value);
        AssetDatabase.SaveAssetIfDirty(existing);
        return existing;
    }

    // The same top-facing projection as InstallNativeCards.Geometry. These
    // optional meshes are disabled on the unbound recovered prefabs.
    static NativeCardMesh[] Gems(bool spell,Texture frame,Material common,Material rare)
    {
        string prefab=spell?"Card_Hand_Ability":"Card_Hand_Ally";
        var actor=AssetDatabase.LoadAssetAtPath<GameObject>(Source+"AssetBundles/essential_base_global-prefab-0.unity3d/"+prefab+".prefab");
        var rim=actor.transform.Find(spell?"RootObject/NonQuestObjects/Mesh/Description_mesh/RarityFrame_mesh":
            "RootObject/Mesh/PortraitFrame_mesh/RarityGemFrame");
        var gem=rim.Find("RarityGem");
        // Both stones use the same original UVs. The material offsets only
        // its atlas lookup so the cloud reflection stays on the source UVs.
        return new[]{Project(rim,frame),Project(gem,common.mainTexture,common),Project(gem,rare.mainTexture,rare)};

        NativeCardMesh Project(Transform part,Texture paint,Material material=null)
        {
            var mesh=part.GetComponent<MeshFilter>().sharedMesh;
            var world=mesh.vertices.Select(part.TransformPoint).ToArray();
            var indices=mesh.GetTriangles(0);
            for(int i=0;i<indices.Length;i+=3)
            {
                var a=world[indices[i]];
                if(Vector3.Cross(world[indices[i+1]]-a,world[indices[i+2]]-a).y<=.00000001f)
                    throw new InvalidOperationException("Unexpected back face on "+part.name);
            }
            var origin=actor.transform.position+new Vector3(-.055f,0,.041f);
            return new NativeCardMesh{
                source=AnimationUtility.CalculateTransformPath(part,actor.transform)+" [0]",
                role=NativeCardRole.Paint,paint=paint,sourceMaterial=material,triangles=indices,
                points=world.Select(v=>new Vector2(v.x-origin.x,v.z-origin.z)*(180f/2.17f)).ToArray(),
                uv=mesh.uv
            };
        }
    }

    static void Details(DeckCollectionEntry entry,DeckCollectionEntry.Paint[] paint)
    {
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(Folder+"/CollectionDetail.shader");
        if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))
            throw new InvalidOperationException("Collection detail shader unavailable");
        var atlas=Import(Textures+"2.unity3d/GenFX_RarityGems.png",mipmaps:false).collection;
        var study=entry.view.nativeFace.study.entries.First().library;
        // Same DiffuseAlphaMaskScroller, GenFX_clouds03, scales and speeds
        // as the attack gem. Use each recovered rarity material's own tint.
        var scroller=study.minion.Single(m=>m.source.EndsWith("/Gem_Attack [0]",StringComparison.Ordinal)).sourceMaterial;
        Material Stone(string name,float atlasOffset,Color tint)
        {
            var stone=new Material(shader){mainTexture=atlas,mainTextureOffset=Vector2.right*atlasOffset};
            stone.SetFloat("_SurfaceMode",2);
            stone.SetTexture("_ScrollingTex",scroller.GetTexture("_ScrollingTex"));
            foreach(string key in new[]{"_Intensity","_ScaleX","_ScaleY","_XSpeed","_YSpeed"})
                stone.SetFloat(key,scroller.GetFloat(key));
            stone.SetVector("_tint",tint);
            return Save(stone,name+".mat");
        }
        var common=Stone("Common",0,new Color(.54901963f,.54901963f,.54901963f));
        var rare=Stone("Rare",.5f,new Color(.15294117f,.49742758f,1));
        // The default Ally prefab's frame UVs select the silver fitting
        // inside this atlas. The same region on Generic is empty.
        var rim=AssetDatabase.LoadAssetAtPath<Texture2D>(Textures+"2.unity3d/Card_Inhand_Minion_Warlock.png");
        if(!rim)throw new InvalidOperationException("Missing Ally rarity fitting");
        var library=ScriptableObject.CreateInstance<NativeCardLibrary>();
        library.minion=Gems(false,rim,common,rare);
        library.spell=Gems(true,paint.Single(p=>p.source.name=="Card_Inhand_Ability_Mage").collection,common,rare);
        library.names=Array.Empty<NativeCardName>();
        entry.rarity=Save(library,"Rarity.asset");

        // The study's two description materials share shader, tint, UV2
        // transform and blend. NativeCardLayer supplies the card-specific RGB.
        var source=study.minion.Single(m=>m.source.EndsWith("/Description_mesh [0]",StringComparison.Ordinal)).sourceMaterial;
        Material Stamp(string icon,bool mipmaps)
        {
            string path=Folder+"/"+icon+".png";
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var stamp=new Material(shader){mainTexture=source.mainTexture};
            stamp.SetTexture("_SecondTex",Configure(path,TextureWrapMode.Clamp,mipmaps,
                mipmaps?FilterMode.Bilinear:FilterMode.Trilinear,mipmaps?0:-.5f));
            stamp.SetTextureScale("_SecondTex",source.GetTextureScale("_SecondTex"));
            stamp.SetTextureOffset("_SecondTex",source.GetTextureOffset("_SecondTex"));
            stamp.SetVector("_SecondTint",source.GetColor("_SecondTint"));
            stamp.SetFloat("_BlendIntensity",source.GetFloat("_BlendIntensity"));
            return Save(stamp,icon+".mat");
        }
        // Recovered samples: Hall of Fame has one level and RLK has a mip chain.
        entry.expertMark=Stamp("HallOfFameIcon",mipmaps:false);
        entry.lichKingMark=Stamp("RLKIcon",mipmaps:true);
    }

    static void Lettering(DeckCollectionEntry entry)
    {
        var stat=new Material(AssetDatabase.LoadAssetAtPath<Material>(Source+"Proof/BelweOutlined.mat"));
        stat.SetFloat("_FaceDilate",.182f);
        stat.SetFloat("_OutlineWidth",.25f);
        entry.statInk=Save(stat,"BelweStats.mat");
        var rules=new Material(AssetDatabase.LoadAssetAtPath<Material>(Source+"Proof/FranklinGothicInk.mat"));
        rules.SetFloat("_FaceDilate",.165f);
        rules.SetFloat("_WeightBold",.68f);
        entry.rulesInk=Save(rules,"FranklinRules.mat");
    }

    public static string Main()
    {
        if(EditorApplication.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit mode required");
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/_Project/Art/NativeCollection","CardFrames");
        var paint=Sources.Select(path=>Import(path)).ToArray();
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var entry=root.GetComponent<DeckCollectionEntry>();
            entry.framePaint=paint;
            Details(entry,paint);
            Lettering(entry);
            PrefabUtility.SaveAsPrefabAsset(root,Prefab,out var ok);
            if(!ok)throw new Exception("Collection prefab save failed");
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
        return "Verified and bound "+paint.Length+" frame textures plus rarity meshes, set icons and book lettering";
    }
}
