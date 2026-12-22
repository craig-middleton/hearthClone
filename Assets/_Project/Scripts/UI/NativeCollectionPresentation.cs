using System;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // Original collection world geometry with projected UI input/data. The shared
    // match card prefab and saved-deck model remain owned by the existing frontend.
    public sealed class NativeCollectionPresentation : MonoBehaviour
    {
        [Serializable] public sealed class Binding
        {
            public Transform source;
            public Vector3[] points;
            public RectTransform target;
            public bool hideWhenDisabled;
        }
        public FrontEndController front;
        public GameObject worldRoot,backgroundRoot;
        bool preview;
        NativeCollectionWorldContent live;
        public GameObject LiveContent=>live?.Root;
        public bool PreviewVisible=>preview&&worldRoot!=null&&worldRoot.activeInHierarchy;
        public Camera sourceCamera;
        public Transform page;
        public Vector3 cardStart;
        public Binding[] bindings;
        public float cardScale=.73f,columnSpacing=1.65f,rowSpacing=2.6f;
        public int columns=4;
        public float sourceFieldOfView=20.7f;
        public float rowAspect;
        [Serializable] public sealed class BookArt
        {
            public Mesh manaSingle,manaBase,manaCenter,manaEnd,manaGem;
            public Texture2D manaPaint,socketPaint,copyPaint,minionShadow,spellShadow;
        }
        public BookArt bookArt;
        public RectTransform deckTiles;
        Transform scrollThumb;
        Renderer trayShadow;
        Material originalShadow,browserShadow;
        float scrollTop,scrollBottom;
        internal NativeCollectionBook Book { get; private set; }
        bool contentDirty, libraryDirty, draftDirty;
        Vector2Int contentSize;

        void OnEnable()
        {
            preview=false;
            if(backgroundRoot!=null)backgroundRoot.SetActive(true);
            if(worldRoot!=null)worldRoot.SetActive(true);
            if(!Application.isPlaying)return;
            // The reused crafting button now saves a deck. Its dust bottle
            // would obscure the adjoining Clear action.
            var save=Array.Find(bindings,b=>b.target==front.saveButton.transform);
            save.source.parent.Find("Bottle").gameObject.SetActive(false);
            if(Book==null)Book=new NativeCollectionBook(this);
            // Keep the original overlay's raycasts, buttons and scroll behaviour.
            // Only the depth-tested copies draw, including after the camera switch.
            var inputOnly=GetComponent<CanvasGroup>();
            if(inputOnly==null)inputOnly=gameObject.AddComponent<CanvasGroup>();
            inputOnly.alpha=0;
        }

        void OnDisable()
        {
            if(preview)return;
            ReleaseContent();
            if(worldRoot!=null)worldRoot.SetActive(false);
        }

        public void BeginPreview()
        {
            // Flush while the layout and its input canvas are still enabled.
            UpdateContent();
            preview=true;
            if(backgroundRoot!=null)backgroundRoot.SetActive(false);
            if(worldRoot!=null)worldRoot.SetActive(true);
        }

        public void EndPreview()
        {
            preview=false;
            if(!isActiveAndEnabled)ReleaseContent();
            if(worldRoot!=null)worldRoot.SetActive(isActiveAndEnabled);
            if(backgroundRoot!=null)backgroundRoot.SetActive(true);
        }

        void ReleaseContent()
        {
            live?.Dispose();
            live=null;
            if (front != null) front.ReleaseLibrary();
            contentDirty=libraryDirty=draftDirty=false;
        }

        void OnDestroy()
        {
            ReleaseContent();
            Book?.Dispose();
            if(trayShadow!=null)trayShadow.sharedMaterial=originalShadow;
            if(browserShadow!=null)Destroy(browserShadow);
        }
        public void InvalidateContent()=>contentDirty=true;
        internal void InvalidateLibrary()=>libraryDirty=true;
        internal void InvalidateDraft()=>draftDirty=true;
        public void RefreshTray()
        {
            live?.SyncScroll();
            if(scrollThumb==null)return;
            var scroll=front.selectedScroll;
            bool overflow=scroll.vertical&&scroll.content.rect.height>scroll.viewport.rect.height+.5f;
            // The two faces of DeckTrayV3_ScrollBar are the track and its
            // wooden cover. Use the settled FlipBlank / FlipScroll poses.
            scrollThumb.parent.localRotation=front.BrowsingDecks&&!overflow
                ? Quaternion.Euler(0,0,180) : Quaternion.identity;
            scrollThumb.gameObject.SetActive(overflow);
            if(overflow)
            {
                var position=scrollThumb.localPosition;
                position.z=Mathf.Lerp(scrollBottom,scrollTop,scroll.verticalNormalizedPosition);
                scrollThumb.localPosition=position;
            }
        }

        // These are the input rows. Surface() also projects a non-interactive
        // copy of the same layout onto the original tray beneath the doors.
        internal void BuildDeckBrowser()
        {
            int count=front.DeckCount;
            int rows=Math.Max(9,Math.Min(count+1,FrontEndController.DeckLimit));
            for(int i=0;i<rows;i++)
            {
                int index=i;
                bool add=i==count && front.CanCreateDeck;
                var template=deckTiles.Find(i<count?"Saved":add?"New":"Empty");
                var tile=Instantiate(template,front.selectedList,false);
                if(i>=count && !add)continue;
                bool available = add || front.DeckAvailable(i);
                tile.name = add ? "New Deck" : available ? FrontEndController.DeckName(i) : "Unavailable";
                tile.GetComponentInChildren<TMPro.TMP_Text>().text=tile.name;
                var button=tile.GetComponent<Button>();
                if (!available)
                {
                    button.interactable = false;
                    continue;
                }
                if(add)button.onClick.AddListener(front.NewDeck);
                else button.onClick.AddListener(()=>front.EditDeck(index));
            }
        }

        void LayoutTray()
        {
            var scroll=front.selectedScroll;
            bool browse=front.BrowsingDecks;
            if(scrollThumb==null)
            {
                var bounds=Array.Find(bindings,b=>b.target==scroll.transform).source;
                var tray=bounds.parent.parent;
                scrollThumb=tray.Find("ScrollBar/ScrollBarSliderThumb");
                scrollTop=scrollThumb.localPosition.z;
                scrollBottom=2*scrollThumb.parent.Find("ScrollTrack").localPosition.z-scrollTop;

                // Draw the original multiply pass after the world-space tiles.
                // The card editor keeps its original depth and draw order.
                trayShadow=tray.parent.Find("DeckTrayInnerShadow").GetComponent<Renderer>();
                originalShadow=trayShadow.sharedMaterial;
                browserShadow=new Material(originalShadow)
                {
                    renderQueue=(int)UnityEngine.Rendering.RenderQueue.Transparent+1
                };
            }
            trayShadow.sharedMaterial=browse?browserShadow:originalShadow;
            // In the supplied desktop view the first eight tiles are fully
            // visible, with part of the next empty slot below the tray lip.
            scroll.vertical=!browse||front.DeckCount>=8;
            var layout=scroll.content.GetComponent<VerticalLayoutGroup>();
            float width=scroll.viewport.rect.width;
            float pitch=browse?width*136f/325f:width*rowAspect;
            foreach(RectTransform row in scroll.content)
            {
                var element=row.GetComponent<LayoutElement>();
                float height=browse?pitch-layout.spacing:pitch;
                if(Mathf.Abs(element.preferredHeight-height)>.01f)element.preferredHeight=height;
            }
        }
        void LateUpdate()=>UpdateContent();

        void UpdateContent()
        {
            var size=new Vector2Int(Screen.width,Screen.height);
            bool full = contentDirty || live == null || size != contentSize;
            if (!full && !libraryDirty && !draftDirty) return;
            // A mode or viewport change replaces surfaces. Coalesce successive
            // edits until layout settles, including the final frame of a preview.
            if (size != contentSize) Canvas.ForceUpdateCanvases();
            if (full || libraryDirty) RefreshLayout();
            else LayoutTray();
            Canvas.ForceUpdateCanvases();
            if (live == null) live = new NativeCollectionWorldContent(this);
            if (full) live.Rebuild();
            else
            {
                if (libraryDirty) live.RefreshLibrary();
                if (draftDirty) live.RefreshDraft();
            }
            RefreshTray();
            contentSize=size;
            contentDirty=libraryDirty=draftDirty=false;
        }

        // NativeCardLayer's existing actor centre is shared by input and art.
        public Vector3 SlotPosition(int index)=>cardStart+
            new Vector3((index%columns-(columns-1)*.5f)*columnSpacing,0,-(index/columns)*rowSpacing)+
            new Vector3(-.055f,0,.041f)*cardScale;

        public void RefreshLayout()
        {
            if(worldRoot==null||sourceCamera==null||page==null||front==null)return;
            sourceCamera.ResetAspect();sourceCamera.fieldOfView=sourceFieldOfView;
            foreach(var binding in bindings??Array.Empty<Binding>())Project(binding);
            // The tray has one count recess. Move the Clear action and its
            // hit area together onto the book's footer, beside Save Deck.
            Book?.Refresh();
            var save=(RectTransform)front.saveButton.transform;
            var clear=(RectTransform)front.clearButton.transform;
            clear.sizeDelta=save.sizeDelta;
            clear.position=save.TransformPoint(Vector3.left*save.rect.width*1.55f);
            LayoutTray();
            var canvas=front.collectionGrid.GetComponentInParent<Canvas>().rootCanvas;
            float scale=Mathf.Max(.001f,canvas.scaleFactor);int index=0;
            foreach(var entry in front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>())
            {
                var point=SlotPosition(index);
                var center=sourceCamera.WorldToScreenPoint(page.TransformPoint(point));
                var left=sourceCamera.WorldToScreenPoint(page.TransformPoint(point-Vector3.right*(2.17f*cardScale*.5f)));
                var right=sourceCamera.WorldToScreenPoint(page.TransformPoint(point+Vector3.right*(2.17f*cardScale*.5f)));
                var rect=(RectTransform)entry.transform;rect.position=center;
                rect.localScale=Vector3.one*(Vector2.Distance(left,right)/(180*scale));
                index++;
            }
        }
        void PlaceArrow(Transform arrow)
        {
            // Keep the source bone's horizontal position and depth. Centre the
            // painted arrow between rows even on a partially filled last page.
            var upper=sourceCamera.WorldToScreenPoint(page.TransformPoint(SlotPosition(0)));
            var lower=sourceCamera.WorldToScreenPoint(page.TransformPoint(SlotPosition(columns)));
            var anchor=sourceCamera.WorldToScreenPoint(arrow.parent.position);
            anchor.y=(upper.y+lower.y)*.5f;
            arrow.position=sourceCamera.ScreenToWorldPoint(anchor);
            arrow.localScale=Vector3.one*.70f;
        }

        void Project(Binding b)
        {
            if(b.source==null||b.target==null||b.points==null||b.points.Length==0)return;
            if(b.hideWhenDisabled){var button=b.target.GetComponent<Button>();if(button!=null)b.source.gameObject.SetActive(button.interactable);}
            bool arrow=b.target==front.previousButton.transform||b.target==front.nextButton.transform;
            if(arrow&&Application.isPlaying)PlaceArrow(b.source);
            var lo=new Vector2(float.PositiveInfinity,float.PositiveInfinity);var hi=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
            foreach(var p in b.points)
            {var screen=(Vector2)sourceCamera.WorldToScreenPoint(b.source.TransformPoint(p));lo=Vector2.Min(lo,screen);hi=Vector2.Max(hi,screen);}
            b.target.position=(lo+hi)*.5f;
            float scale=b.target.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
            // Exclude the transparent border of the arrow quad from hit testing.
            b.target.sizeDelta=(hi-lo)*(arrow?.82f:1f)/Mathf.Max(.001f,scale);
        }
    }
}
