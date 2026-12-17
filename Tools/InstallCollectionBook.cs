using System;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// The tab atlas, header, rails and input anchors already live in the
// installed CollectionManager. Bind just the loose book assets here.
public static class InstallCollectionBook
{
    const string Source="Assets/_Project/Art/NativeCollection/Source/";
    const string Bundles="Assets/_Project/RecoveredInterface/AssetBundles/";
    const string Paint=Bundles+"essential_base_global-texture-0.unity3d/";

    static T Load<T>(string path) where T:UnityEngine.Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new InvalidOperationException(path);

    public static void Bind(NativeCollectionPresentation owner)
    {
        owner.bookArt=new NativeCollectionPresentation.BookArt
        {
            manaSingle=Load<Mesh>(Source+"ManaSortSingle_mesh.asset"),
            manaBase=Load<Mesh>(Source+"ManaSortDynamic_Base_mesh.asset"),
            manaCenter=Load<Mesh>(Source+"ManaSortDynamic_Center_mesh.asset"),
            manaEnd=Load<Mesh>(Source+"ManaSortDynamic_Endcap_mesh.asset"),
            manaGem=Load<Mesh>(Bundles+"essential_base_qualityhigh_global-content-0.unity3d/ManaGem.asset"),
            manaPaint=Load<Texture2D>(Bundles+"essential_base_global-texture-2.unity3d/GenFX_Gem_Mana_D.png"),
            socketPaint=Load<Texture2D>(Source+"b517bded_DeckTray_CardBars.png"),
            copyPaint=Load<Texture2D>(Source+"c9975b1b_ArrowsCardCounts.png"),
            minionShadow=Load<Texture2D>(Paint+"Card_Hand_Ally_SHadow.png"),
            spellShadow=Load<Texture2D>(Paint+"Card_Hand_Ability_Shadow.png")
        };
    }

    public static string Main()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.isDirty||scene.name!="HearthstoneTable")
            throw new InvalidOperationException("Clean HearthstoneTable in Edit mode required");
        var front=UnityEngine.Object.FindAnyObjectByType<EffectTester>().frontEnd;
        var owner=front.deckScreen.GetComponent<NativeCollectionPresentation>();
        Bind(owner);
        EditorUtility.SetDirty(owner);
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Book bindings not saved");
        return "Bound original filter meshes, mana paint, count atlas and both card shadows";
    }
}
