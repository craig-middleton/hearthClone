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
        var copy=Configure(dest,texture.wrapMode);
        if(copy.width!=texture.width||copy.height!=texture.height)
            throw new InvalidOperationException("Wrong collection texture size "+dest);
        return new DeckCollectionEntry.Paint{source=texture,collection=copy};
    }

    static Texture2D Configure(string dest,TextureWrapMode wrap)
    {
        var settings=(TextureImporter)AssetImporter.GetAtPath(dest);
        settings.textureType=TextureImporterType.Default;
        settings.sRGBTexture=true;
        settings.alphaSource=TextureImporterAlphaSource.FromInput;
        settings.alphaIsTransparency=false;
        settings.textureCompression=TextureImporterCompression.Uncompressed;
        settings.mipmapEnabled=true;
        settings.filterMode=FilterMode.Trilinear;
        settings.mipMapBias=-.35f;
        settings.wrapMode=wrap;
        settings.SaveAndReimport();
        var copy=AssetDatabase.LoadAssetAtPath<Texture2D>(dest);
        if(copy==null||copy.mipmapCount<2)
            throw new InvalidOperationException("Missing collection texture mip chain "+dest);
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
        // Card_Inhand_RarityGem_Common and _Rare both use unit scale.
        return new[]{Project(rim,frame,0),Project(gem,common.mainTexture,0,common),Project(gem,rare.mainTexture,.5f,rare)};

        NativeCardMesh Project(Transform part,Texture paint,float offset,Material material=null)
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
                uv=mesh.uv.Select(uv=>uv+Vector2.right*offset).ToArray()
            };
        }
    }

    static void Details(DeckCollectionEntry entry,DeckCollectionEntry.Paint[] paint)
    {
        var atlas=Import(Textures+"2.unity3d/GenFX_RarityGems.png").collection;
        var study=entry.view.nativeFace.study.entries.First().library;
        // Same DiffuseAlphaMaskScroller, GenFX_clouds03, scales and speeds
        // as the attack gem. Use each recovered rarity material's own tint.
        var scroller=study.minion.Single(m=>m.source.EndsWith("/Gem_Attack [0]",StringComparison.Ordinal)).sourceMaterial;
        Material Stone(string name,Color tint)
        {
            var stone=new Material(scroller){mainTexture=atlas};
            stone.SetColor("_tint",tint);
            return Save(stone,name+".mat");
        }
        var common=Stone("Common",new Color(.54901963f,.54901963f,.54901963f));
        var rare=Stone("Rare",new Color(.15294117f,.49742758f,1));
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
        Material Stamp(string icon)
        {
            string path=Folder+"/"+icon+".png";
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var stamp=new Material(source);
            stamp.SetTexture("_SecondTex",Configure(path,TextureWrapMode.Clamp));
            return Save(stamp,icon+".mat");
        }
        entry.expertMark=Stamp("HallOfFameIcon");
        entry.lichKingMark=Stamp("RLKIcon");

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
        var paint=Sources.Select(Import).ToArray();
        var root=PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var entry=root.GetComponent<DeckCollectionEntry>();
            entry.framePaint=paint;
            Details(entry,paint);
            PrefabUtility.SaveAsPrefabAsset(root,Prefab,out var ok);
            if(!ok)throw new Exception("Collection prefab save failed");
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
        return "Verified and bound "+paint.Length+" frame textures plus rarity meshes, set icons and book lettering";
    }
}
