using System;
using HearthstoneClone.Cards;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace HearthstoneClone.UI
{
    // The stage persists between visits. Build its controls once. Only the
    // labels, cards and tray copies belong to a particular live page.
    internal sealed class NativeCollectionBook : IDisposable
    {
        // CollectionPageManager.s_classTextureOffsets, in desktop tab order.
        // ClassHeaderQuad already spans a single cell of the 2 by 8 atlas.
        [NoAutoStaticsCleanup] // Fixed atlas data shared across Play sessions.
        static readonly (CardClass cardClass,string name,float u,float v,int header)[] Classes={
            (CardClass.DeathKnight,"Death Knight",.392f,-.4f,14), (CardClass.DemonHunter,"Demon Hunter",.205f,-.4f,12),
            (CardClass.Druid,"Druid",.392f,-.2f,4), (CardClass.Hunter,"Hunter",.58f,-.2f,5),
            (CardClass.Mage,"Mage",0,0,3), (CardClass.Paladin,"Paladin",.205f,0,2), (CardClass.Priest,"Priest",.392f,0,8),
            (CardClass.Rogue,"Rogue",.58f,0,6), (CardClass.Shaman,"Shaman",.774f,0,1), (CardClass.Warlock,"Warlock",0,-.2f,9),
            (CardClass.Warrior,"Warrior",.205f,-.2f,7), (CardClass.Neutral,"Neutral",.774f,-.2f,0)
        };
        internal static int ClassCount => Classes.Length;
        internal static bool MatchesClass(int tab, CardClass cardClass) =>
            tab >= 0 && tab < Classes.Length && Classes[tab].cardClass == cardClass;

        readonly NativeCollectionPresentation owner;
        readonly FrontEndController front;
        readonly Transform[] tabs=new Transform[Classes.Length], sockets=new Transform[8];
        readonly RectTransform[] classHits=new RectTransform[Classes.Length], manaHits=new RectTransform[8];
        readonly Transform clearMark,empty;
        readonly Renderer header;
        readonly RectTransform clearHit;
        readonly TMP_InputField field;
        readonly Material socketPaint,gemPaint,shadow;
        readonly MaterialPropertyBlock properties=new();
        NativeCollectionPresentation.BookArt Art=>owner.bookArt;
        public string Title=>front.ClassFilter<0?"Collection":Classes[front.ClassFilter].name;

        public NativeCollectionBook(NativeCollectionPresentation owner)
        {
            this.owner=owner;
            front=owner.front;
            var manager=owner.page.parent;
            header=owner.page.Find("ClassName/ClassFlavorHeader").GetComponent<Renderer>();
            // Match the supplied parchment exposure in the linear unlit pass.
            // Keep this adjustment local to the open book.
            properties.SetVector("_Color",new Vector4(1.25f,1.25f,1.25f,1));
            owner.page.Find("BasePage").GetComponent<Renderer>().SetPropertyBlock(properties);
            empty=owner.page.Find("NoMatchFound");
            var container=manager.Find("ClassTabContainer");
            var template=container.Find("DeckTemplateTab");
            foreach(var unused in new[]{"ZilliaxComponents","ZilliaxBlueprints","ShowDiamondCheckbox"})
                container.Find(unused)?.gameObject.SetActive(false);
            container.gameObject.SetActive(true);
            for(int i=0;i<tabs.Length;i++)
            {
                int index=i;
                var tab=tabs[i]=Object.Instantiate(template,container,false);
                tab.name=Classes[i].name;
                tab.Find("ClassTab_Spawn_VFX").gameObject.SetActive(false);
                tab.Find("ClassTab_Glow").gameObject.SetActive(false);
                tab.Find("ClassTabGlow_mesh").gameObject.SetActive(false);
                tab.Find("NewItemCountBg").gameObject.SetActive(front.ClassCount(i)>0);
                tab.gameObject.SetActive(true);
                properties.Clear();
                properties.SetVector("_MainTex_ST",new Vector4(1,1,Classes[i].u,Classes[i].v));
                tab.GetComponent<Renderer>().SetPropertyBlock(properties,1);
                classHits[i]=Button("Class "+tab.name,()=>front.FilterCollection(
                    front.ClassFilter==index?-1:index,front.ManaFilter,front.SearchFilter));
            }

            // Keep the source strips together. Use the unused set-selector
            // space at left to make room for both deck actions at right.
            var book=manager.parent.Find("BookBack");
            var mana=book.Find("ManaTabManager");
            var search=book.Find("Search");
            mana.position+=Vector3.left*8.53f;
            search.position+=Vector3.left*10.17f;
            mana.gameObject.SetActive(true);
            search.gameObject.SetActive(true);
            // UIElements has separate red and amber panels. The source
            // normal background uses a rotated UV island for the red one.
            properties.Clear();
            properties.SetVector("_MainTex_ST",new Vector4(1,1,0,0));
            search.Find("SearchBackground/Background_Top_Normal").GetComponent<Renderer>().SetPropertyBlock(properties);
            clearMark=search.Find("Mulligan_X_Mark");
            field=SearchField();
            clearHit=Button("Clear search",()=>field.text="");

            var source=template.GetComponent<Renderer>().sharedMaterial;
            socketPaint=new Material(source){mainTexture=Art.socketPaint};
            gemPaint=new Material(source){mainTexture=Art.manaPaint};
            // Share the badge's UI queue so the card shadow falls over the
            // top of the gold rim, following the canvas sibling order.
            shadow=new Material(source){renderQueue=(int)UnityEngine.Rendering.RenderQueue.Transparent};
            // Recovered shadow masks store coverage in RGB over black.
            shadow.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.Zero);
            shadow.SetFloat("_DstBlend",(float)UnityEngine.Rendering.BlendMode.OneMinusSrcColor);
            shadow.SetFloat("_ZWrite",0);
            var rail=mana.Find("ManaCrystalContainer");
            for(int i=0;i<8;i++)
            {
                int index=i;
                var socket=sockets[i]=Socket(rail,i);
                manaHits[i]=Button(socket.name,()=>front.FilterCollection(front.ClassFilter,
                    front.ManaFilter==index?-1:index,front.SearchFilter));
            }
        }

        Transform Part(Transform parent,string name,Mesh mesh,Material paint,Vector3 position)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            go.layer=parent.gameObject.layer;
            go.transform.SetParent(parent,false);
            go.transform.localPosition=position;
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=paint;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            return go.transform;
        }

        Transform Socket(Transform rail,int cost)
        {
            // ManaSortSingle and the separate expandable 7+ socket.
            bool last=cost==7;
            var t=Part(rail,"Mana "+cost+(last?"+":""),last?Art.manaBase:Art.manaSingle,
                socketPaint,Vector3.zero);
            t.localRotation=Quaternion.Euler(0,180,0);
            if(last)
            {
                var middle=Part(t,"Center",Art.manaCenter,socketPaint,new Vector3(-1.8844042f,.031227361f,.035287857f));
                middle.localScale=new Vector3(1.41f,1,1);
                Part(t,"Endcap",Art.manaEnd,socketPaint,new Vector3(-1.9747243f,.03127284f,.03588098f));
            }
            var gem=Part(t,"Gem_Mana",Art.manaGem,gemPaint,
                last?new Vector3(-.8515091f,.2688f,.04404422f):new Vector3(.078044884f,.12147f,.068904884f));
            gem.localRotation=Quaternion.Euler(0,180,0);
            gem.localScale=2.85f*new Vector3(1.2f,last?.19237456f:.20335191f,1.2f);
            return t;
        }

        RectTransform Target(string name)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));
            go.transform.SetParent(owner.transform,false);
            go.GetComponent<Image>().color=Color.clear;
            return (RectTransform)go.transform;
        }

        RectTransform Button(string name,UnityEngine.Events.UnityAction action)
        {
            var hit=Target(name);
            var button=hit.gameObject.AddComponent<Button>();
            button.transition=Selectable.Transition.None;
            button.navigation=new Navigation{mode=Navigation.Mode.None};
            button.onClick.AddListener(action);
            return hit;
        }

        TMP_InputField SearchField()
        {
            // Keep keyboard selection, cursor, IME and clipboard handling on
            // the actual TMP input. This child only renders on the open book.
            var rect=Target("Search cards");
            rect.gameObject.SetActive(false);
            rect.gameObject.AddComponent<CanvasGroup>().ignoreParentGroups=true;
            var canvas=rect.gameObject.AddComponent<Canvas>();
            canvas.overrideSorting=true;
            canvas.sortingOrder=front.deckScreen.GetComponentInParent<Canvas>().sortingOrder+1;
            rect.gameObject.AddComponent<GraphicRaycaster>();
            var input=rect.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic=rect.GetComponent<Image>();
            input.transition=Selectable.Transition.None;
            input.characterLimit=64;
            input.richText=false;
            var viewport=new GameObject("Viewport",typeof(RectTransform),typeof(RectMask2D)).GetComponent<RectTransform>();
            viewport.SetParent(rect,false);
            viewport.anchorMin=Vector2.zero;viewport.anchorMax=Vector2.one;
            viewport.offsetMin=viewport.offsetMax=Vector2.zero;
            input.textViewport=viewport;
            TMP_Text Text(string value,Color color)
            {
                var label=Object.Instantiate(front.deckCount,viewport,false);
                label.text=value;label.name=value==""?"Query":"Placeholder";
                label.color=color;label.raycastTarget=false;
                label.richText=false;label.enableAutoSizing=false;
                label.alignment=TextAlignmentOptions.MidlineLeft;
                label.overflowMode=TextOverflowModes.Overflow;
                var r=label.rectTransform;
                r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;
                r.offsetMin=r.offsetMax=Vector2.zero;
                return label;
            }
            input.textComponent=Text("",Color.white);
            input.placeholder=Text("Search",new Color(.88f,.70f,.60f));
            input.onValueChanged.AddListener(q=>front.FilterCollection(front.ClassFilter,front.ManaFilter,q));
            rect.gameObject.SetActive(true);
            return input;
        }

        // The camera's vertical field of view is fixed. These measurements
        // are in the 1080-high source projection, centred for other aspects.
        Vector2 ScreenPoint(float x,float y)
        {
            float k=Screen.height/1080f;
            return new Vector2(Screen.width*.5f+(x-960)*k,(1080-y)*k);
        }
        Vector3 At(float x,float y,float plane)
        {
            var ray=owner.sourceCamera.ScreenPointToRay(ScreenPoint(x,y));
            return ray.GetPoint((plane-ray.origin.y)/ray.direction.y);
        }
        void Fit(RectTransform rect,float x,float y,float width,float height)
        {
            rect.position=ScreenPoint(x,y);
            rect.sizeDelta=new Vector2(width,height)*(Screen.height/1080f/front.deckCount.canvas.rootCanvas.scaleFactor);
        }

        const float FirstCost=275, CostSpacing=50;
        static float CostX(int i)=>FirstCost+i*CostSpacing;
        public void Refresh()
        {
            int cell=front.ClassFilter<0?0:Classes[front.ClassFilter].header;
            properties.Clear();
            properties.SetColor("_Color",new Color(1,1,1,.81960785f));
            properties.SetVector("_MainTex_ST",new Vector4(1,1,cell>=8?.5f:0,-(cell%8)/8f));
            header.SetPropertyBlock(properties);
            empty.gameObject.SetActive(front.ResultCount==0);
            // Keep the last tab beside the cosmetic tabs. At 4:3 the viewport
            // starts at x=240 in this projection, six units inside the first tab.
            const float start=234;
            float left=960-540f*Screen.width/Screen.height;
            float inset=Mathf.Clamp(left+8-start,0,14);
            float x=start+inset;
            for(int i=0;i<tabs.Length;i++)
            {
                var t=tabs[i];
                bool selected=front.ClassFilter==i;
                float width=(selected?94:front.ClassFilter<0?67.5f:65)-inset/tabs.Length;
                t.localScale=Vector3.one*(selected?.66f:.44f);
                t.localPosition=Vector3.up*(selected?.1259841f:0);
                t.position=At(x+width*.5f,selected?38:41,t.position.y);
                Fit(classHits[i],x+width*.5f,35,width,58);
                x+=width;
            }
            for(int i=0;i<sockets.Length;i++)
            {
                var socket=sockets[i];
                bool selected=front.ManaFilter==i;
                float center=CostX(i);
                socket.position=At(center-(i==7?24:0),989,-16.95f);
                socket.localScale=Vector3.one*(selected?1.08f:1);
                Fit(manaHits[i],center+(i==7?17:0),989,i==7?83:50,55);
                properties.Clear();
                float gain=selected?2.2f:front.ManaFilter<0?1.55f:.36f;
                properties.SetVector("_Color",new Vector4(gain,gain,gain,1));
                socket.Find("Gem_Mana").GetComponent<Renderer>().SetPropertyBlock(properties);
            }
            if(field.text!=front.SearchFilter)field.SetTextWithoutNotify(front.SearchFilter);
            bool hasQuery=front.SearchFilter.Length>0;
            clearMark.gameObject.SetActive(hasQuery);
            clearHit.gameObject.SetActive(hasQuery);
            Fit(clearHit,922,989,38,44);
            Fit((RectTransform)field.transform,hasQuery?827:842,989,hasQuery?144:174,44);
            float size=((RectTransform)field.transform).rect.height*.53f;
            field.textComponent.fontSize=size;
            ((TMP_Text)field.placeholder).fontSize=size;
        }

        public GameObject DrawLabels(Transform root)
        {
            var go=new GameObject("Book lettering",typeof(RectTransform),typeof(Canvas));
            go.transform.SetParent(root,false);go.layer=30;
            var canvas=go.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=owner.sourceCamera;
            canvas.additionalShaderChannels|=AdditionalCanvasShaderChannels.TexCoord1|AdditionalCanvasShaderChannels.Normal;
            var rect=(RectTransform)go.transform;
            rect.sizeDelta=new Vector2(1920,1080);
            rect.SetPositionAndRotation(At(960,540,-12.4f),Quaternion.Euler(90,0,0));
            rect.localScale=Vector3.one*Vector3.Distance(At(0,540,-12.4f),rect.position)/960;
            var outlined=front.mainMenu.GetComponent<NativeMenuPresentation>().library.trayLettering;
            void Ink(string text,float x,float y,float size,bool outline=true)
            {
                var label=Object.Instantiate(front.deckCount,rect,false);
                label.name=text;label.text=text;
                label.raycastTarget=false;label.enableAutoSizing=false;
                label.fontSize=size;label.alignment=TextAlignmentOptions.Center;
                label.color=outline?Color.white:new Color(.165f,.094f,.004f);
                label.fontSharedMaterial=outline?outlined:label.font.material;
                label.rectTransform.sizeDelta=new Vector2(300,48);
                label.rectTransform.anchoredPosition=new Vector2(x-960,540-y);
            }
            for(int i=0;i<tabs.Length;i++)
            {
                int count=front.ClassCount(i);
                if(count==0)continue;
                var p=owner.sourceCamera.WorldToScreenPoint(tabs[i].Find("NewItemCountBg/NewItemCount").position);
                Ink(count.ToString(),960+(p.x-Screen.width*.5f)*1080/Screen.height,1080-p.y*1080/Screen.height,
                    front.ClassFilter==i?23:16);
            }
            for(int i=0;i<8;i++)Ink(i.ToString(),CostX(i)-(i==7?0:2),990,front.ManaFilter==i?25:22);
            Ink("+",662,989,23);
            if(front.ResultCount==0)Ink("No matches",759,663,27,false);
            return go;
        }

        public void Decorate(DeckCollectionEntry entry)
        {
            var data=entry.view.Card.Data;
            var shade=new GameObject("Card shadow",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            shade.transform.SetParent(entry.transform,false);
            shade.transform.SetAsFirstSibling();
            shade.texture=data.cardType==CardType.Spell?Art.spellShadow:Art.minionShadow;
            shade.material=shadow;
            shade.color=new Color(.84f,.84f,.84f);
            shade.rectTransform.anchoredPosition=new Vector2(3,9);
            shade.rectTransform.sizeDelta=new Vector2(332,323);
            var copies=entry.copies;
            var badge=copies.transform.parent.GetComponent<Image>();
            badge.enabled=false;
            badge.transform.SetAsFirstSibling();
            var rim=new GameObject("Copy frame",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            rim.transform.SetParent(badge.transform,false);
            rim.transform.SetAsFirstSibling();
            rim.texture=Art.copyPaint;
            // Narrow gold frame on the copy-count row of ArrowsCardCounts.
            rim.uvRect=new Rect(.474f,.251f,.308f,.193f);
            rim.color=new Color(.85f,.76f,.61f);
            rim.rectTransform.anchoredPosition=new Vector2(0,6);
            rim.rectTransform.sizeDelta=new Vector2(65,39);
            ((RectTransform)badge.transform).anchoredPosition=new Vector2(0,-143);
            // The prefab forces bold. Use the regular Belwe glyphs and
            // centre their visible ink in the exposed part of the frame.
            copies.fontStyle=FontStyles.Normal;
            copies.rectTransform.anchoredPosition=new Vector2(0,13.5f);
            copies.color=new Color32(79,68,54,255);
            copies.fontSize=24.5f;
        }

        public void Dispose()
        {
            Object.Destroy(gemPaint);
            Object.Destroy(socketPaint);
            Object.Destroy(shadow);
        }
    }
}
