using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HearthstoneClone.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class InstallNativeCollection
{
    const string Folder="Assets/_Project/Art/NativeCollection/";
    const string Prefabs="Assets/_Project/Prefabs/HearthstoneTable/";
    [Serializable] sealed class Volume {public string path=null;public Vector3 center=default,size=default;}
    [Serializable] sealed class Config {public NativeMenuSourceMaterial[] materials=null;public Volume scrollBounds=null;}
    static Config config;
    static Transform Find(Transform root,string name)=>root.GetComponentsInChildren<Transform>(true).Single(t=>t.name==name);
    static void Hide(Transform root,params string[] names)
    {foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>names.Contains(t.name)))t.gameObject.SetActive(false);}
    static Material Map(Material source)
    {
        var id=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source));var info=config.materials.SingleOrDefault(x=>x.guid==id);
        string shader=info?.sourceShader??"";
        bool shadow=shader.Contains("Multiply")&&!shader.Contains("AddMultiply");
        bool transparent=shader.Contains("Transparent");
        bool supported=!shader.Contains("Selection")&&!shader.Contains("Additive")&&!shader.Contains("AddMultiply")&&!shader.Contains("Particle")&&!shader.Contains("MaskUV")&&shader!="unresolved";
        Texture paint=null;try{paint=SourceMaterialProperties.Texture(source,"_MainTex");}catch(InvalidOperationException){supported=false;}if(paint==null)supported=false;
        string path=Folder+id+"_Compatibility.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        var target=Shader.Find(shadow?"HearthClone/Compatibility/Source White Neutral Shadow":"HearthClone/Compatibility/Source Menu Surface");
        if(material==null){material=new Material(target);AssetDatabase.CreateAsset(material,path);}material.shader=target;
        material.SetTexture("_MainTex",paint!=null?paint:Texture2D.whiteTexture);
        if(shadow)material.SetFloat("_Opacity",supported?SourceMaterialProperties.Color(source,"_Color").a:0);
        else
        {
            Color color=Color.white;try{color=SourceMaterialProperties.Color(source,"_Color");}catch(InvalidOperationException){if(!shader.EndsWith("Unlit_Texture",StringComparison.Ordinal))supported=false;}if(shader.EndsWith("Unlit_Texture",StringComparison.Ordinal))color=Color.white;
            // Our unlit surface shows PageA directly. Use its painted colour
            // and cutout rather than darkening it with the BasePage shader tint.
            bool page=shader=="Custom/BasePage"&&supported;
            if(page)color=Color.white;
            material.SetColor("_Color",supported?color:Color.clear);
            material.SetTextureScale("_MainTex",SourceMaterialProperties.Scale(source,"_MainTex"));material.SetTextureOffset("_MainTex",SourceMaterialProperties.Offset(source,"_MainTex"));
            material.SetFloat("_SrcBlend",transparent||!supported?5:1);material.SetFloat("_DstBlend",transparent||!supported?10:0);
            material.SetFloat("_ZWrite",transparent||!supported?0:1);material.SetFloat("_UseAlpha",page||transparent||!supported?1:0);
            material.SetFloat("_Cutoff",page?SourceMaterialProperties.Float(source,"_Cutoff"):0);
        }
        material.renderQueue=!supported||transparent?3000:shadow?2450:2000;EditorUtility.SetDirty(material);return material;
    }
    static void Materials(GameObject root)
    {
        foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=30;
        foreach(var r in root.GetComponentsInChildren<Renderer>(true))
        {r.sharedMaterials=r.sharedMaterials.Select(m=>m!=null?Map(m):null).ToArray();r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
    }
    static Vector3[] Points(Transform root)
    {return root.GetComponentsInChildren<MeshFilter>(true).SelectMany(f=>f.sharedMesh.vertices.Select(p=>root.InverseTransformPoint(f.transform.TransformPoint(p)))).ToArray();}
    static NativeCollectionPresentation.Binding Bind(Transform source,RectTransform target)
    {return new NativeCollectionPresentation.Binding{source=source,points=Points(source),target=target};}
    static void Label(Button button,string text)
    {
        var image=button.GetComponent<Image>();image.sprite=null;image.color=Color.clear;image.raycastTarget=true;button.transition=Selectable.Transition.None;
        var contour=button.GetComponent<AtlasContour>();if(contour!=null)UnityEngine.Object.DestroyImmediate(contour);
        var label=button.GetComponentInChildren<TMP_Text>(true);label.text=text;label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/RecoveredInterface/Proof/Belwe.asset");
        label.fontSharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/RecoveredInterface/Proof/BelweOutlined.mat");
        label.color=new Color(.96f,.85f,.62f);label.fontStyle=FontStyles.Normal;label.enableAutoSizing=true;label.fontSizeMin=12;label.fontSizeMax=30;
        var rect=label.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;
    }
    static void CollectionPrefab()
    {
        string path=Prefabs+"DeckCollectionEntry.prefab";var root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            var entry=root.GetComponent<DeckCollectionEntry>();entry.view.transform.localPosition=Vector3.zero;entry.view.transform.localScale=Vector3.one;
            ((RectTransform)root.transform).sizeDelta=new Vector2(180,270);
            var badge=entry.copies.transform.parent.GetComponent<Image>();if(badge!=null){badge.sprite=null;badge.color=Color.clear;}
            var rect=(RectTransform)entry.copies.transform.parent;rect.anchoredPosition=new Vector2(0,-148);rect.sizeDelta=new Vector2(140,30);
            entry.copies.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/RecoveredInterface/Proof/Belwe.asset");entry.copies.color=new Color(.2f,.12f,.065f);entry.copies.fontSize=20;
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
    }
    static float RowPrefab()
    {
        var source=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Source/DeckCardBarNew.prefab"));
        string path=Prefabs+"DeckListEntry.prefab";var root=PrefabUtility.LoadPrefabContents(path);float rowAspect=0;
        try
        {
            foreach(var legacy in root.GetComponentsInChildren<NativeTargetPart>(true))UnityEngine.Object.DestroyImmediate(legacy.gameObject);
            foreach(var old in root.GetComponentsInChildren<NativeCollectionBar>(true))UnityEngine.Object.DestroyImmediate(old.gameObject);
            var entry=root.GetComponent<DeckListEntry>();var image=root.GetComponent<Image>();image.sprite=null;image.color=Color.clear;
            var filter=source.GetComponent<MeshFilter>();var mesh=filter!=null?filter.sharedMesh:source.GetComponent<SkinnedMeshRenderer>().sharedMesh;
            var points=mesh.vertices.Select(source.transform.TransformPoint).Select(v=>new Vector2(v.x,v.z)).ToArray();
            var low=new Vector2(points.Min(v=>v.x),points.Min(v=>v.y));var high=new Vector2(points.Max(v=>v.x),points.Max(v=>v.y));var center=(low+high)*.5f;
            const float width=420;float scale=width/(high.x-low.x);float height=(high.y-low.y)*scale;rowAspect=height/width;
            root.GetComponent<LayoutElement>().preferredHeight=height;((RectTransform)root.transform).sizeDelta=new Vector2(width,height);
            for(int sub=0;sub<mesh.subMeshCount;sub++)
            {
                var paint=source.GetComponent<Renderer>().sharedMaterials[sub];if(paint==null)continue;
                var go=new GameObject("Original deck bar "+sub,typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeCollectionBar));go.transform.SetParent(root.transform,false);go.transform.SetAsFirstSibling();
                var part=go.GetComponent<NativeCollectionBar>();part.points=points.Select(p=>(p-center)/(high.x-low.x)).ToArray();var rect=(RectTransform)go.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;part.sourceColors=mesh.colors32;part.uv=mesh.uv.Select(v=>Vector2.Scale(v,SourceMaterialProperties.Scale(paint,"_MainTex"))+SourceMaterialProperties.Offset(paint,"_MainTex")).ToArray();part.triangles=mesh.GetTriangles(sub);part.paint=SourceMaterialProperties.Texture(paint,"_MainTex");
                part.raycastTarget=false;part.material=null;
            }
            var portrait=Find(source.transform,"DeckCardBar_Portrait_mesh");
            if(portrait==null)throw new Exception("Original deck bar portrait layer missing");
            var portraitMesh=portrait.GetComponent<MeshFilter>().sharedMesh;
            var portraitObject=new GameObject("Original deck portrait",typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeCollectionBar));portraitObject.transform.SetParent(root.transform,false);portraitObject.transform.SetSiblingIndex(mesh.subMeshCount);
            var portraitPart=portraitObject.GetComponent<NativeCollectionBar>();var portraitRect=(RectTransform)portraitObject.transform;Stretch(portraitRect,Vector2.zero,Vector2.one);
            portraitPart.points=portraitMesh.vertices.Select(p=>(new Vector2(portrait.TransformPoint(p).x,portrait.TransformPoint(p).z)-center)/(high.x-low.x)).ToArray();
            portraitPart.uv=portraitMesh.uv;portraitPart.sourceColors=portraitMesh.colors32;portraitPart.triangles=portraitMesh.triangles;portraitPart.artworkSource=entry.artwork;portraitPart.raycastTarget=false;
            entry.artwork.enabled=false;
            Stretch(entry.artwork.rectTransform,new Vector2(.15f,.1f),new Vector2(.94f,.9f));entry.artwork.transform.SetAsFirstSibling();
            foreach(var text in new[]{entry.cardName,entry.mana,entry.quantity})
            {text.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/RecoveredInterface/Proof/Belwe.asset");text.color=Color.white;text.enableAutoSizing=true;text.fontSizeMin=12;text.fontStyle=FontStyles.Normal;text.fontSizeMax=22;text.textWrappingMode=TextWrappingModes.NoWrap;}
            Stretch(entry.cardName.rectTransform,new Vector2(.14f,0),new Vector2(.86f,1));
            Stretch(entry.quantity.rectTransform,new Vector2(.86f,0),Vector2.one);
            var gem=(RectTransform)entry.mana.rectTransform.parent;gem.GetComponent<Image>().enabled=false;
            Stretch(gem,Vector2.zero,new Vector2(.14f,1));Stretch(entry.mana.rectTransform,Vector2.zero,Vector2.one);
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally{PrefabUtility.UnloadPrefabContents(root);UnityEngine.Object.DestroyImmediate(source);}
        return rowAspect;
    }
    static void Stretch(RectTransform rect,Vector2 low,Vector2 high){rect.anchorMin=low;rect.anchorMax=high;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;}
    public static string Main(bool regenerate = false)
    {
        HearthSceneAuthoring.Require();
        if (!regenerate) throw new InvalidOperationException("Regeneration only. Review Tools/README.md before explicitly opting in.");
        config=Newtonsoft.Json.JsonConvert.DeserializeObject<Config>(File.ReadAllText(Folder+"SourceConfiguration.json"));
        var front=UnityEngine.Object.FindAnyObjectByType<EffectTester>().frontEnd;var menu=front.mainMenu.GetComponent<NativeMenuPresentation>();
        HearthSceneAuthoring.CheckManifest(Folder);
        var managerPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Source/CollectionManager.prefab");
        if(config?.materials==null || config.materials.Length==0 || string.IsNullOrEmpty(config.scrollBounds?.path) ||
            managerPrefab==null || managerPrefab.transform.Find(config.scrollBounds.path)==null ||
            menu==null || menu.menuRoot==null || menu.library==null || menu.library.rig==null)
            throw new InvalidDataException("Incomplete book configuration, scroll bounds or menu stage");
        foreach(var path in new[]{Prefabs+"DeckCollectionEntry.prefab",Prefabs+"DeckListEntry.prefab",
            Folder+"Source/CollectionPage.prefab",Folder+"Source/PagingArrow.prefab",Folder+"Source/DeckCardBarNew.prefab"})
            if(AssetDatabase.LoadAssetAtPath<GameObject>(path)==null)throw new InvalidDataException("Missing prefab "+path);
        CollectionPrefab();float rowAspect=RowPrefab();
        var old=front.deckScreen.GetComponent<NativeCollectionPresentation>();if(old!=null&&old.worldRoot!=null)UnityEngine.Object.DestroyImmediate(old.worldRoot);
        var world=new GameObject("Original Collection Stage");
        var background=UnityEngine.Object.Instantiate(menu.menuRoot,world.transform);background.name="Original open box background";
        var rig=menu.library.rig;
        background.transform.Find(rig.leftDoor).localRotation=Quaternion.Euler(0,0,-180);background.transform.Find(rig.rightDoor).localRotation=Quaternion.Euler(0,0,180);
        background.transform.Find(rig.disk).localRotation=Quaternion.identity;
        background.transform.Find(rig.drawer).position=background.transform.Find(rig.openBoxDrawer).position;
        var camera=background.transform.Find(rig.camera).GetComponent<Camera>();var bone=background.transform.Find(rig.openCamera);camera.transform.SetPositionAndRotation(bone.position,bone.rotation);
        var manager=UnityEngine.Object.Instantiate(managerPrefab,world.transform);manager.name="CollectionManager";manager.transform.position+=menu.menuRoot.transform.position;Materials(manager);
        var pageManager=Find(manager.transform,"CollectionPageManager");var page=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Source/CollectionPage.prefab"),pageManager,false);page.name="Current source page";page.transform.localPosition=new Vector3(0,.25f,0);Materials(page);
        Hide(manager.transform,"ClassTabContainer","RuneFilterBanner","Search","ManaTabManager","PageTurn","DeckContainer","CardBackContainer","RuneIndicator_DKOnly","ETCCollectionDeckSideboardTray","BeatrixCollectionDeckSideboardTray","KingOfTheUnderbellyCollectionDeckSideboardTray","ZilliaxSideboardDeckTray");
        Hide(page.transform,"HeroSkinsDecor","NoMatchFound","DeckTemplateContainer","OtherSetHint","ManaHint","CraftingHint","TouristHint","CollectionHeroPickerButtons","TouristStamp");
        Find(manager.transform,"CardContainer").gameObject.SetActive(true);
        foreach(var name in new[]{"CollectionPage","Heading","Rules","DeckPaper","DeckHeader","DeckTitle","Hint"})
        {var t=front.deckScreen.transform.Find(name);if(t!=null)t.gameObject.SetActive(false);}
        var layout=front.collectionGrid.GetComponent<GridLayoutGroup>();if(layout!=null)layout.enabled=false;
        var native=old!=null?old:front.deckScreen.AddComponent<NativeCollectionPresentation>();native.rowAspect=rowAspect;native.front=front;native.worldRoot=world;native.backgroundRoot=background;native.sourceCamera=camera;native.page=page.transform;native.cardStart=Find(page.transform,"CollectionCardStartPosition").localPosition;
        Label(front.backButton,"Back");Label(front.saveButton,"Save Deck");Label(front.clearButton,"Clear Deck");Label(front.previousButton,"");Label(front.nextButton,"");
        var list=new List<NativeCollectionPresentation.Binding>();
        list.Add(Bind(Find(manager.transform,"DoneButton").Find("Button"),(RectTransform)front.backButton.transform));
        list.Add(Bind(Find(manager.transform,"CraftingModeButton").Find("Button"),(RectTransform)front.saveButton.transform));
        foreach(var tuple in new[]{(name:"PageLeftArrowBone",button:front.previousButton),(name:"PageRightArrowBone",button:front.nextButton)})
        {
            var parent=Find(manager.transform,tuple.name);var arrow=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Source/PagingArrow.prefab"),parent,false);arrow.transform.localPosition=Vector3.zero;arrow.transform.localRotation=Quaternion.identity;Materials(arrow);
            var arrowBinding=Bind(arrow.transform,(RectTransform)tuple.button.transform);arrowBinding.hideWhenDisabled=true;list.Add(arrowBinding);
        }
        var volume=config.scrollBounds;var volumeTransform=manager.transform.Find(volume.path);var corners=new List<Vector3>();
        for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)corners.Add(volume.center+Vector3.Scale(volume.size,new Vector3(x,y,z))*.5f);
        list.Add(new NativeCollectionPresentation.Binding{source=volumeTransform,points=corners.ToArray(),target=(RectTransform)front.selectedScroll.transform});
        front.selectedScroll.viewport.anchorMin=Vector2.zero;front.selectedScroll.viewport.anchorMax=Vector2.one;front.selectedScroll.viewport.offsetMin=Vector2.zero;front.selectedScroll.viewport.offsetMax=Vector2.zero;
        // Original UberText width/height and upper-center anchor, source metadata.
        var title=Find(page.transform,"ClassNameText");var heading=front.deckScreen.transform.Find("Heading").GetComponent<TMP_Text>();heading.gameObject.SetActive(true);heading.text="Collection";
        heading.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/RecoveredInterface/Proof/Belwe.asset");heading.fontStyle=FontStyles.Normal;heading.color=new Color(.16470589f,.09411765f,.003921569f);heading.fontSize=35;heading.enableAutoSizing=true;heading.fontSizeMin=20;heading.fontSizeMax=35;heading.textWrappingMode=TextWrappingModes.NoWrap;
        list.Add(new NativeCollectionPresentation.Binding{source=title,points=new[]{new Vector3(-6.2f,-3,0),new Vector3(6.2f,0,0)},target=heading.rectTransform});
        list.Add(new NativeCollectionPresentation.Binding{source=Find(manager.transform,"CountText"),points=new[]{new Vector3(-3.545f,-2.14f,0),new Vector3(3.545f,0,0)},target=front.deckCount.rectTransform});
        front.deckCount.textWrappingMode=TextWrappingModes.NoWrap;front.deckCount.font=heading.font;front.deckCount.fontSize=28;front.deckCount.color=Color.white;
        front.clearButton.gameObject.SetActive(true);front.clearButton.GetComponentInChildren<TMP_Text>().text="Clear";
        list.Add(new NativeCollectionPresentation.Binding{source=Find(manager.transform,"CountLabelText"),points=new[]{new Vector3(-3.53f,-1.34f,0),new Vector3(3.53f,0,0)},target=(RectTransform)front.clearButton.transform});
        front.pageLabel.gameObject.SetActive(false);front.deckHint.gameObject.SetActive(false);
        native.bindings=list.ToArray();native.RefreshLayout();world.SetActive(false);
        AssetDatabase.SaveAssets();EditorUtility.SetDirty(native);EditorSceneManager.MarkSceneDirty(front.gameObject.scene);HearthSceneAuthoring.Save(front.gameObject.scene);
        return "Original collection manager/book/page/deck-tray/arrow/button geometry installed; source 4x2 card layout projected onto existing data-bound cards, deck save identity retained. Cover and captured page-turn sequence remain unbound source dependencies.";
    }
}
