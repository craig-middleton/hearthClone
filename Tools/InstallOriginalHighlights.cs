using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Narrow authoring pass: source highlight inputs only. Never SaveAssets (which
// would write unrelated dirty recovered materials/fonts). No board/layout changes.
public static class InstallOriginalHighlights
{
    const string Source="Assets/_Project/Art/NativeHighlights/Source/";
    const string Interface="Assets/_Project/RecoveredInterface/AssetBundles/";
    const string Minions="Assets/_Project/Art/NativeMinions/";
    const string Cards="Assets/_Project/Prefabs/HearthstoneTable/TableCard.prefab";
    static T Load<T>(string path) where T:UnityEngine.Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new Exception("Missing highlight source: "+path);
    static Material Configure(string path,Material original,string shader,Texture mask)
    {
        var material=Load<Material>(path);material.shader=Shader.Find(shader);
        if(material.shader==null||!material.shader.isSupported)throw new Exception("Unsupported highlight shader: "+shader);
        foreach(var property in new[]{"_Color","_HiColor","_Colorize"})
            material.SetVector(property,SourceMaterialProperties.Color(original,property));
        foreach(var property in new[]{"_Intensity","_ColorIntensity","_FlareIntensity","_UflareScale",
            "_VflareScale","_VflareSpeed","_Seed","_ColorAlphaWeight","_TexCoordTwoWeight"})
            material.SetFloat(property,SourceMaterialProperties.Float(original,property));
        material.SetTexture("_FlareTex",Load<Texture2D>(Source+"GenFX_Lines.png"));
        material.SetTexture("_MainTex",mask);
        material.SetTextureScale("_MainTex",SourceMaterialProperties.Scale(original,"_MainTex"));
        material.SetTextureOffset("_MainTex",SourceMaterialProperties.Offset(original,"_MainTex"));
        EditorUtility.SetDirty(material);AssetDatabase.SaveAssetIfDirty(material);return material;
    }
    static NativeHandHighlightGraphic Hand(Transform parent,string actor,string texture,Material material)
    {
        var old=parent.Find("Original ready silhouette");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
        // Read the sanitized source prefab asset directly; never instantiate its scripts.
        var recipe=NativeHandHighlightBaker.Bake(Load<GameObject>(Interface+"essential_base_global-prefab-0.unity3d/"+actor+".prefab"),Load<Texture2D>(Source+texture));
        var child=new GameObject("Original ready silhouette",typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeHandHighlightGraphic));
        child.transform.SetParent(parent,false);child.transform.SetAsFirstSibling();
        var rect=(RectTransform)child.transform;rect.sizeDelta=new Vector2(180,270);
        var graphic=child.GetComponent<NativeHandHighlightGraphic>();graphic.definition=recipe.geometry;
        graphic.sourceColors=recipe.sourceColors;graphic.material=material;graphic.raycastTarget=false;graphic.enabled=false;
        return graphic;
    }
    static void ImportSourceTextures()
    {
        foreach(var name in new[]{"GenFX_Lines","GenFX_Black32x32","Card_InHand_Ally_Silhouette","Card_Inhand_Ability_Silhouette","Hero_Power_Silhouette"})
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(Source+name+".png");
            bool lines=name.StartsWith("GenFX_");
            importer.sRGBTexture=true;importer.mipmapEnabled=false;importer.wrapMode=TextureWrapMode.Repeat;
            importer.filterMode=lines?FilterMode.Trilinear:FilterMode.Bilinear;importer.mipMapBias=lines?-.5f:0;
            importer.anisoLevel=1;importer.alphaIsTransparency=true;
            // Do not introduce an extra lossy compression of decoded original PNGs.
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        }
    }
    static void BakeMinions()
    {
        var actor=UnityEngine.Object.Instantiate(Load<GameObject>(Minions+"Card_Play_Ally_Renderable.prefab"));
        try
        {
            actor.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);actor.transform.localScale=Vector3.one;
            var plane=actor.GetComponentsInChildren<MeshRenderer>(true).Single(r=>r.name=="Highlight_Card_Plane");
            var core=actor.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.name=="Mesh").ToArray();
            // Original body portrait/frame shaders have Highlight=true; original
            // attack/health-gem shaders do not. Gems must NOT enter the capture.
            if(core.Length!=1)throw new Exception("Expected the original two-submesh body capture renderer");
            NativeHighlightBaker.Bake(actor.transform,plane,core,Minions+"InPlay-source-silhouette.png");
            var taunt=UnityEngine.Object.Instantiate(Load<GameObject>(Minions+"Card_Play_Ally_Taunt_Renderable.prefab"),actor.transform);
            var shield=taunt.GetComponentsInChildren<MeshRenderer>(true).Single(r=>r.name=="Taunt_Shield_mesh");
            shield.enabled=true;
            NativeHighlightBaker.Bake(actor.transform,plane,core.Concat(new[]{shield}),Minions+"InPlay-taunt-source-silhouette.png");
        }
        finally{UnityEngine.Object.DestroyImmediate(actor);}
    }
    public static string Main()
    {
        if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit mode required");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ImportSourceTextures();
        BakeMinions();
        var handSource=Load<Material>(Interface+"essential_base_global-material-0.unity3d/GenFX_HighlightGreen.mat");
        var inPlay=Load<Material>(Minions+"HighlightGreenInPlay.mat");
        var hand=Configure(Minions+"OriginalHandOutline_Compatibility.mat",handSource,"HearthClone/UI/Source Hand Silhouette",Load<Texture2D>(Source+"Card_InHand_Ally_Silhouette.png"));
        var root=PrefabUtility.LoadPrefabContents(Cards);
        try
        {
            var face=root.GetComponent<NativeCardFace>();var style=root.GetComponent<NativeHandCardPresentation>();
            style.minionOutline=Hand(face.minionFace.transform,"Card_Hand_Ally","Card_InHand_Ally_Silhouette.png",hand);
            style.spellOutline=Hand(face.spellFace.transform,"Card_Hand_Ability","Card_Inhand_Ability_Silhouette.png",hand);
            PrefabUtility.SaveAsPrefabAsset(root,Cards);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
        Configure(Minions+"HighlightGreenInPlay_Compatibility.mat",inPlay,"HearthClone/Compatibility/Source Selection Highlight",Load<Texture2D>(Minions+"InPlay-source-silhouette.png"));
        foreach(var button in new[]{"HeroPowerButton","OpponentHeroPowerButton"})
            Configure("Assets/_Project/Art/NativeHeroEffects/"+button+"_GenFX_HighlightGreen_Compatibility.mat",inPlay,
                "HearthClone/Compatibility/Source Selection Highlight",Load<Texture2D>(Source+"Hero_Power_Silhouette.png"));
        return "Original source ready profiles, planar/perimeter hand mesh UVs, vertex weights, flare texture and static power silhouette installed; no board/layout/scene change or broad SaveAssets.";
    }
}
