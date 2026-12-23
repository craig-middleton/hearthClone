using System;
using System.Collections.Generic;
using HearthstoneClone.Cards;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace HearthstoneClone.UI
{
    // World-space copies share the original collection camera and depth buffer
    // with the box doors. All input and deck state stay on the frontend.
    public sealed class NativeCollectionWorldContent : IDisposable
    {
        readonly NativeCollectionPresentation owner;
        const float Units=180f/2.17f;
        static readonly Quaternion PageRotation=Quaternion.Euler(90,0,0);
        RectTransform trayContent;
        GameObject labels;
        TMP_Text heading, pageNumber, countText, clearText, saveText, emptyHint;
        readonly List<(DeckListEntry input, DeckListEntry visual)> rows = new();
        public GameObject Root { get; private set; }

        public NativeCollectionWorldContent(NativeCollectionPresentation owner){this.owner=owner;}

        void MakeVisual(GameObject go)
        {
            var canvas=go.GetComponent<Canvas>();
            if(canvas==null)canvas=go.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=owner.sourceCamera;
            canvas.additionalShaderChannels|=AdditionalCanvasShaderChannels.TexCoord1|AdditionalCanvasShaderChannels.Normal;
            DisableInput(go);
        }

        static void DisableInput(GameObject go)
        {
            foreach(var t in go.GetComponentsInChildren<Transform>(true))t.gameObject.layer=30;
            foreach(var b in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if(b is Graphic graphic)graphic.raycastTarget=false;
                else if(!(b is BaseMeshEffect||b is Mask||b is RectMask2D||b is LayoutElement||b is LayoutGroup||b is ContentSizeFitter))
                    b.enabled=false;
            }
        }

        // Each open book owns one copy per source library, shared by all
        // its pages. Never replace the paint used by the hand or mulligan.
        readonly Dictionary<NativeCardLibrary,NativeCardLibrary> bookLibraries=new();
        NativeCardLibrary BookLibrary(NativeCardLibrary source,DeckCollectionEntry.Paint[] paint)
        {
            if(bookLibraries.TryGetValue(source,out var copy))return copy;
            copy=Object.Instantiate(source);
            copy.name=source.name+" (collection)";
            bookLibraries.Add(source,copy);
            Replace(copy.minion);
            Replace(copy.spell);
            return copy;

            void Replace(NativeCardMesh[] meshes)
            {
                foreach(var mesh in meshes)
                    if(mesh.role==NativeCardRole.Paint)
                        foreach(var item in paint)
                            if(mesh.paint==item.source){mesh.paint=item.collection;break;}
            }
        }

        void BindFrame(DeckCollectionEntry entry)
        {
            var face=entry.view.nativeFace;
            if(face==null||entry.framePaint==null||entry.framePaint.Length==0)return;
            var card=entry.view.Card.Data;
            var layers=face.GetComponentsInChildren<NativeCardLayer>();
            var mark=entry.BindDetails(layers, owner.front.PrintFor(card));
            NativeCardStudy.Entry school=null;
            if(card.cardType==CardType.Spell&&card.spellSchool!=SpellSchool.None&&face.study!=null)
            {
                // The recovered school plaque has its own two submeshes and
                // RaceUberText anchor. Keep this card's own school text.
                school=Array.Find(face.study.entries,e=>e.useOriginalSchoolAnchor);
                if(school!=null)
                    foreach(var label in face.labels)
                        if(label.role==NativeCardRole.School)label.text.rectTransform.anchoredPosition=school.schoolPosition;
            }
            foreach(var layer in layers)
            {
                var mesh=layer.Definition;
                if(mesh.role!=NativeCardRole.Paint)continue;
                var source=layer.library;
                if(school!=null&&mesh.source.Contains("/Description_mesh ["))
                    source=school.library;
                // Only description submesh zero carries the set stamp.
                // The study's default spiral is not a card-specific watermark.
                bool description=mesh.source.EndsWith("/Description_mesh [0]",StringComparison.Ordinal);
                if(description)
                {
                    if(mark!=null&&!layer.spell)
                        source=Array.Find(face.study.entries,e=>e.card.cardType==CardType.Minion).library;
                    layer.material=mark!=null?mark:face.study.baselinePaint;
                }
                var book=BookLibrary(source,entry.framePaint);
                if(!description&&(layer.spell?book.spell:book.minion)[layer.layerIndex].paint==mesh.paint)continue;
                layer.library=book;
                layer.SetVerticesDirty();
                layer.SetMaterialDirty();
            }
        }

        public void RefreshLibrary()
        {
            int index = 0;
            foreach (var entry in owner.front.LibraryEntries)
            {
                if (!entry.gameObject.activeSelf) continue;
                var clone = entry.Projection;
                if (clone == null)
                {
                    clone = Object.Instantiate(entry, owner.page, false);
                    clone.view.SetCard(entry.view.Card, canDragPredicate: () => false);
                    BindFrame(clone);
                    owner.Book.Decorate(clone);
                    MakeVisual(clone.gameObject);
                    entry.Projection = clone;
                }
                clone.name = "Original collection card " + index;
                clone.copies.text = entry.copies.text;
                var rect = (RectTransform)clone.transform;
                rect.SetParent(owner.page, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
                rect.sizeDelta = new Vector2(180, 270);
                rect.localPosition = owner.SlotPosition(index);
                rect.localRotation = PageRotation;
                rect.localScale = Vector3.one * (owner.cardScale / Units);
                rect.SetParent(Root.transform, true);
                rect.SetSiblingIndex(index++);
                clone.gameObject.SetActive(true);
            }
            if (labels != null)
            {
                labels.SetActive(false);
                Object.Destroy(labels);
            }
            labels = owner.Book.DrawLabels(Root.transform);
            if (heading != null) heading.text = owner.Book.Title;
            if (pageNumber != null) pageNumber.text = owner.front.pageLabel.text;
        }

        public void Rebuild()
        {
            ReleasePage();
            Root=new GameObject("Owned original collection live content");
            Root.transform.SetParent(owner.worldRoot.transform,false);
            RefreshLibrary();
            var front=owner.front;
            var count=Array.Find(owner.bindings,b=>b.target==front.deckCount.rectTransform);
            var save=Array.Find(owner.bindings,b=>b.target==front.saveButton.transform);
            var back=Array.Find(owner.bindings,b=>b.target==front.backButton.transform);
            var lettering=front.mainMenu.GetComponent<NativeMenuPresentation>().library.trayLettering;
            var clear=Array.Find(owner.bindings,b=>b.target==front.clearButton.transform);
            // Repeat the original bracket and face at the projected input
            // position. No new button graphics or separate event handlers.
            var bracket=Object.Instantiate(save.source.parent,Root.transform,true);
            bracket.name="Clear deck frame";
            bracket.position+=OnPlane(clear.target.position,save.source)-save.source.position;
            foreach(var binding in owner.bindings)
            {
                var target=binding.target;
                // The original arrow meshes already render. Their overlay is hit-only.
                if(binding.hideWhenDisabled||target==null||!target.gameObject.activeInHierarchy)continue;
                var label=binding.source.Find("ButtonText");
                var anchor=label!=null?label:binding.source;
                bool tray=target==owner.front.selectedScroll.transform;
                // ScrollBounds is an input volume behind the tray shadow. Use the
                // tray's own text plane for the visible bars and their clip mask.
                if(tray)anchor=count.source;
                if(binding==clear)anchor=save.source.Find("ButtonText");
                var surface=Surface(target,anchor);
                if(tray)
                {
                    var scroll=surface.GetComponent<ScrollRect>();
                    trayContent=scroll.content;
                    var panel=(RectTransform)surface.transform;
                    string title = front.ReviewingRemoval ? "Cards to remove" : front.BrowsingDecks ? "My Decks" : "My Deck";
                    var name=Caption(panel,title,new Vector2(.5f,1.075f),front.ReviewingRemoval?17:front.BrowsingDecks?24:21,Ink);
                    if(front.BrowsingDecks)name.fontStyle=FontStyles.Normal;
                    // The nameplate projects above the scrollable tray.
                    name.transform.position=OnPlane(owner.sourceCamera.WorldToScreenPoint(name.transform.position),
                        back.source.Find("ButtonText"));
                    if(front.BrowsingDecks)continue;
                    emptyHint = Caption(panel,"Choose cards\nfor your deck",new Vector2(.5f,.53f),23,new Color(1,.89f,.68f),lettering);
                    emptyHint.gameObject.SetActive(front.Draft.Count == 0);
                    // The initial Surface clone already contains every input row.
                    for (int i = 0; i < trayContent.childCount; i++)
                    {
                        var row = trayContent.GetChild(i).GetComponent<DeckListEntry>();
                        StyleRow(row, lettering);
                        rows.Add((front.selectedList.GetChild(i).GetComponent<DeckListEntry>(), row));
                    }
                }
                else if(binding==count)
                {
                    // Centre the count between the two original tray anchors.
                    var position=surface.transform.position;
                    position.z=(count.source.position.z+clear.source.position.z)*.5f;
                    surface.transform.position=position;
                    var number=surface.GetComponent<TMP_Text>();
                    countText = number;
                    number.fontSharedMaterial=lettering;
                    if(front.ReviewingRemoval)
                    {
                        number.enableAutoSizing=true;
                        number.fontSizeMin=10;
                        number.fontSizeMax=24;
                    }
                    else if(front.BrowsingDecks)
                    {
                        number.fontStyle=FontStyles.Normal;
                        number.enableAutoSizing=false;
                        number.fontSize=25;
                        number.rectTransform.position=count.source.position;
                        var decks=Caption(number.rectTransform,"Decks",Vector2.one*.5f,14,Color.white,lettering);
                        decks.fontStyle=FontStyles.Normal;
                        decks.rectTransform.position=clear.source.position;
                    }
                }
                else if(target==front.backButton.transform||binding==save||binding==clear)
                {
                    var text=surface.GetComponentInChildren<TMP_Text>();
                    if (binding == clear) clearText = text;
                    if (binding == save) saveText = text;
                    if(binding==clear)text.text=front.ReviewingRemoval?"Remove & Save":"Clear Deck";
                    text.fontSizeMax=binding==save||binding==clear?18.5f:24;
                    text.textWrappingMode=TextWrappingModes.NoWrap;
                    text.color=(binding==save||binding==clear)&&!target.GetComponent<Button>().interactable?DisabledInk:Ink;
                    text.fontSharedMaterial=text.font.material;
                }
                else if(target.name=="Heading")
                {
                    heading=surface.GetComponent<TMP_Text>();
                    heading.text=owner.Book.Title;
                    heading.fontSizeMax=30;
                    heading.margin=new Vector4(0,-52,0,0);
                    // The original footer now holds the cost and search controls.
                    pageNumber=Caption(heading.rectTransform,front.pageLabel.text,Vector2.one*.5f,21,Ink);
                    pageNumber.transform.position=owner.page.Find("PageCountText").position;
                }
            }
            SyncScroll();
        }

        static void StyleRow(DeckListEntry row, Material lettering)
        {
            foreach (var part in row.GetComponentsInChildren<NativeCollectionBar>())
                if (part.artworkSource != null) part.color = new Color(.58f, .58f, .58f, 1);
            foreach (var text in new[] { row.cardName, row.mana, row.quantity })
            {
                text.fontSharedMaterial = lettering;
                text.fontSizeMax = 20;
                text.ForceMeshUpdate();
                text.RecalculateClipping();
            }
        }

        public void RefreshDraft()
        {
            var front = owner.front;
            foreach (var entry in front.LibraryEntries)
                if (entry.gameObject.activeSelf) entry.Projection.copies.text = entry.copies.text;

            countText.text = front.deckCount.text;
            emptyHint.gameObject.SetActive(front.Draft.Count == 0);
            saveText.text = front.saveButton.GetComponentInChildren<TMP_Text>().text;
            saveText.color = front.saveButton.interactable ? Ink : DisabledInk;
            clearText.color = front.clearButton.interactable ? Ink : DisabledInk;

            // Retained rows stay in cost/name order. Drop detached inputs before
            // inserting any replacements, even after clear + refill in one frame.
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                var (input, visual) = rows[i];
                if (input != null && input.transform.parent == front.selectedList) continue;
                visual.gameObject.SetActive(false);
                visual.transform.SetParent(null, false);
                Object.Destroy(visual.gameObject);
                rows.RemoveAt(i);
            }
            for (int i = 0; i < front.selectedList.childCount; i++)
            {
                var input = front.selectedList.GetChild(i).GetComponent<DeckListEntry>();
                if (i < rows.Count && rows[i].input == input)
                {
                    rows[i].visual.quantity.text = input.quantity.text;
                    continue;
                }
                var visual = Object.Instantiate(input, trayContent, false);
                visual.transform.SetSiblingIndex(i);
                DisableInput(visual.gameObject);
                StyleRow(visual, front.mainMenu.GetComponent<NativeMenuPresentation>().library.trayLettering);
                rows.Insert(i, (input, visual));
            }
        }

        static readonly Color DisabledInk = new Color(.4f,.3f,.2f);
        static readonly Color Ink=new Color(.165f,.094f,.004f);

        TMP_Text Caption(RectTransform parent,string text,Vector2 anchor,float size,Color color,Material material=null)
        {
            // Use the existing Belwe glyphs and keep the text under the
            // depth-tested canvas so the closing doors cover it.
            var label=Object.Instantiate(owner.front.deckCount,parent,false);
            label.name=text;
            label.text=text;
            label.raycastTarget=false;
            label.color=color;
            label.fontSharedMaterial=material!=null?material:label.font.material;
            label.enableAutoSizing=false;
            label.fontSize=size;
            label.alignment=TextAlignmentOptions.Center;
            var rect=label.rectTransform;
            rect.anchorMin=rect.anchorMax=anchor;
            rect.anchoredPosition=Vector2.zero;
            rect.sizeDelta=new Vector2(210,72);
            return label;
        }

        public void SyncScroll()
        {
            if(trayContent!=null)trayContent.anchoredPosition=owner.front.selectedScroll.content.anchoredPosition;
        }

        Vector3 OnPlane(Vector2 screen,Transform anchor)
        {
            var plane=new Plane(Vector3.up,anchor.position);
            var ray=owner.sourceCamera.ScreenPointToRay(screen);
            if(!plane.Raycast(ray,out float distance))throw new InvalidOperationException("Collection plane behind camera");
            return ray.GetPoint(distance);
        }

        GameObject Surface(RectTransform source,Transform anchor)
        {
            // Preserve the projected hit bounds but place ink on the authored
            // text plane. A button's mesh centre can be inside its opaque face.
            var origin=OnPlane(source.position,anchor);
            // Measure across the whole rectangle. A one-pixel ray difference
            // loses precision at the source box's large world coordinates.
            var corners=new Vector3[4];
            source.GetWorldCorners(corners);
            var bottomLeft=OnPlane(corners[0],anchor);
            var width=Vector3.Distance(bottomLeft,OnPlane(corners[3],anchor));
            var height=Vector3.Distance(bottomLeft,OnPlane(corners[1],anchor));
            var rect=Object.Instantiate(source,Root.transform,false);
            rect.name="Original collection live "+source.name;
            rect.anchorMin=rect.anchorMax=Vector2.one*.5f;
            rect.sizeDelta=source.rect.size;
            rect.SetPositionAndRotation(origin,PageRotation);
            rect.localScale=new Vector3(width/source.rect.width,height/source.rect.height,1);
            MakeVisual(rect.gameObject);
            return rect.gameObject;
        }

        public void Dispose()
        {
            ReleasePage();
            foreach(var copy in bookLibraries.Values)Object.Destroy(copy);
            bookLibraries.Clear();
        }

        void ReleasePage()
        {
            trayContent=null;
            rows.Clear();
            labels=null;
            heading=pageNumber=countText=clearText=saveText=emptyHint=null;
            if(Root==null)return;
            foreach(var entry in owner.front.LibraryEntries) entry.Projection=null;
            Root.SetActive(false);
            Object.Destroy(Root);
            Root=null;
        }
    }
}
