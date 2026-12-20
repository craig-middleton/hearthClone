using System;
using System.IO;
using System.Linq;
using HearthstoneClone.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

// Pass the local Collection-source export's Assets/AssetBundles directory.
// Bake only the visible desktop submeshes, as for the existing deck card bars.
public static class InstallCollectionDecks
{
    const string Art="Assets/_Project/Art/NativeCollection/";
    const string Folder=Art+"DeckBrowser/";
    const string MeshBundle="initial_base_global-1982ed8a-mesh-0.unity3d/";
    const string Prefab="Assets/_Project/Prefabs/HearthstoneTable/DeckTiles.prefab";

    static T Load<T>(string path) where T:Object =>
        AssetDatabase.LoadAssetAtPath<T>(path)??throw new FileNotFoundException(path);

    static Texture2D Texture(string source)
    {
        string path=Folder+Path.GetFileName(source);
        File.Copy(source,path,true);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Default;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled=false;
        importer.alphaIsTransparency=false;
        importer.wrapMode=TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return Load<Texture2D>(path);
    }

    static RectTransform Child(Transform parent,string name)
    {
        var rect=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        rect.SetParent(parent,false);
        rect.anchorMin=Vector2.zero;
        rect.anchorMax=Vector2.one;
        rect.offsetMin=rect.offsetMax=Vector2.zero;
        return rect;
    }

    static RectTransform Row(Transform root,string name)
    {
        var row=Child(root,name);
        row.gameObject.AddComponent<LayoutElement>();
        if(name=="Empty")return row;
        var hit=row.gameObject.AddComponent<Image>();
        hit.color=Color.clear;
        var button=row.gameObject.AddComponent<Button>();
        button.targetGraphic=hit;
        button.transition=Selectable.Transition.None;
        button.navigation=new Navigation{mode=Navigation.Mode.None};
        return row;
    }

    // Map the source deck's -X/-Z face into the projected ScrollRect.
    // Sizes are relative to its width in Craig's 2549 x 1435 book reference.
    static NativeCollectionBar Layer(RectTransform parent,Mesh mesh,int sub,Texture paint,
        float width,float height,float y=0,float x=0,Bounds? sharedBounds=null)
    {
        var layer=Child(parent,mesh.name+" "+sub);
        layer.gameObject.AddComponent<CanvasRenderer>();
        var part=layer.gameObject.AddComponent<NativeCollectionBar>();
        part.raycastTarget=false;
        var bounds=sharedBounds??mesh.GetSubMesh(sub).bounds;
        var vertices=mesh.vertices;
        var indices=mesh.GetTriangles(sub);
        var used=indices.Distinct().ToList();
        var uv=mesh.uv;
        part.triangles=indices.Select(i=>used.IndexOf(i)).ToArray();
        part.points=used.Select(i=>{
            var v=bounds.center-vertices[i];
            return new Vector2(x+v.x*width/bounds.size.x,y+v.z*height/bounds.size.z)/325f;
        }).ToArray();
        part.uv=used.Select(i=>uv[i]).ToArray();
        part.paint=paint;
        return part;
    }

    static void Caption(RectTransform row,FrontEndController front,bool add)
    {
        var text=Object.Instantiate(front.deckCount,row,false);
        text.name="Caption";
        text.text=add?"New Deck":"Mage Deck";
        text.raycastTarget=false;
        text.fontStyle=FontStyles.Normal;
        text.fontSharedMaterial=add?text.font.material:front.mainMenu.GetComponent<NativeMenuPresentation>().library.trayLettering;
        text.color=add?new Color(.22f,.16f,.115f):Color.white;
        text.alignment=add?TextAlignmentOptions.Center:TextAlignmentOptions.Left;
        text.enableAutoSizing=true;
        text.fontSizeMin=10;
        text.fontSizeMax=add?29:23;
        text.textWrappingMode=TextWrappingModes.NoWrap;
        var r=text.rectTransform;
        r.anchorMin=add?new Vector2(.1f,.24f):new Vector2(.125f,.19f);
        r.anchorMax=add?new Vector2(.9f,.76f):new Vector2(.88f,.48f);
        r.offsetMin=r.offsetMax=Vector2.zero;
    }

    public static string Main(string bundles)
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.isDirty||scene.name!="HearthstoneTable")
            throw new InvalidOperationException("Open clean HearthstoneTable in Edit mode.");
        var front=Object.FindAnyObjectByType<EffectTester>().frontEnd;
        var native=front.deckScreen.GetComponent<NativeCollectionPresentation>();
        if(!AssetDatabase.IsValidFolder(Folder.TrimEnd('/')))AssetDatabase.CreateFolder(Art.TrimEnd('/'),"DeckBrowser");
        var scratch=AssetDatabase.CreateFolder("Assets","DeckTileBake");
        var root=new GameObject("DeckTiles",typeof(RectTransform));
        Mesh Read(string asset)
        {
            string path=AssetDatabase.GUIDToAssetPath(scratch)+"/"+Path.GetFileName(asset);
            File.Copy(Path.Combine(bundles,asset),path);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            return Load<Mesh>(path);
        }
        try
        {
            var frame=Read(MeshBundle+"CustomDeckFrame_mesh.asset");
            var trim=Read(MeshBundle+"DeckTrayV2_SectionMidDoor_mesh.asset");
            var gradient=Read("initial_base_qualityhigh_global-997577e7-mesh-0.unity3d/NameGradient.asset");
            var gold=Texture(Path.Combine(bundles,"essential_base_global-texture-2.unity3d/CustomDeckV2.png"));
            var door=Texture(Path.Combine(bundles,"initial_base_global-8411aad9-texture-5.unity3d/decktraydoor_trim.png"));
            var fade=Texture(Path.Combine(bundles,"initial_base_qualityhigh_global-8411aad9-texture-0.unity3d/Practice_Tray.png"));
            var saved=Row(root.transform,"Saved");
            var hero=Load<Texture2D>("Assets/_Project/Art/HearthstoneTable/DT_Mage_Jaina.png");
            var face=Layer(saved,frame,0,hero,304,122,sharedBounds:frame.bounds);
            // HERO_08_CustomDeck_Portrait._MainTex_ST
            face.uv=face.uv.Select(p=>p*.9666667f+new Vector2(-.09252262f,.025846481f)).ToArray();
            Layer(saved,gradient,0,fade,261,36,-20);
            Layer(saved,frame,1,gold,304,122,sharedBounds:frame.bounds);
            Caption(saved,front,false);
            var add=Row(root.transform,"New");
            var button=Load<Texture2D>(Art+"Source/88e1e4fd_Button_NewDeck.png");
            var mount=Load<Mesh>(Art+"Source/1b61ef37_Button_NewDeckBase_mesh.asset");
            Layer(add,mount,0,button,306,122);
            Layer(add,Load<Mesh>(Art+"Source/2fa5ab14_Button_NewDeck_mesh.asset"),0,button,288,103);
            Caption(add,front,true);
            var empty=Layer(Row(root.transform,"Empty"),trim,1,door,292,126,x:-10);
            // DeckTray_Transparent's linear tint goes through a UI vertex colour.
            empty.color=new Color(.39607844f,.39607844f,.39607844f,1).gamma;
            empty.material=Load<Material>(Folder+"DeckSlotTrim.mat");
            var asset=PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            Object.DestroyImmediate(root);
            native.deckTiles=asset.GetComponent<RectTransform>();
            EditorUtility.SetDirty(native);
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save deck tile binding");
            return Prefab;
        }
        finally
        {
            if(root!=null)Object.DestroyImmediate(root);
            AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(scratch));
        }
    }
}
