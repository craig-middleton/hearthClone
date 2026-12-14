using System;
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
        public GameObject Root { get; private set; }

        public NativeCollectionWorldContent(NativeCollectionPresentation owner){this.owner=owner;}

        void MakeVisual(GameObject go)
        {
            var canvas=go.GetComponent<Canvas>();
            if(canvas==null)canvas=go.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=owner.sourceCamera;
            canvas.additionalShaderChannels|=AdditionalCanvasShaderChannels.TexCoord1|AdditionalCanvasShaderChannels.Normal;
            foreach(var t in go.GetComponentsInChildren<Transform>(true))t.gameObject.layer=30;
            foreach(var b in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if(b is Graphic graphic)graphic.raycastTarget=false;
                else if(!(b is BaseMeshEffect||b is Mask||b is RectMask2D||b is LayoutElement||b is LayoutGroup||b is ContentSizeFitter))
                    b.enabled=false;
            }
        }

        public void Rebuild()
        {
            Dispose();
            Root=new GameObject("Owned original collection live content");
            Root.transform.SetParent(owner.worldRoot.transform,false);
            int index=0;
            foreach(var entry in owner.front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>())
            {
                var clone=Object.Instantiate(entry,owner.page,false);
                clone.name="Original collection card "+index;
                clone.view.SetCard(entry.view.Card,canDragPredicate:()=>false);
                var rect=(RectTransform)clone.transform;
                rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.one*.5f;
                rect.sizeDelta=new Vector2(180,270);
                rect.localPosition=owner.SlotPosition(index++);
                rect.localRotation=PageRotation;
                rect.localScale=Vector3.one*(owner.cardScale/Units);
                rect.SetParent(Root.transform,true);
                MakeVisual(clone.gameObject);
            }
            var front=owner.front;
            var count=Array.Find(owner.bindings,b=>b.target==front.deckCount.rectTransform);
            var done=Array.Find(owner.bindings,b=>b.target==front.backButton.transform);
            var clear=Array.Find(owner.bindings,b=>b.target==front.clearButton.transform);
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
                // Clear uses CountLabelText for its bounds. Its lower edge crosses
                // the tray bevel, so draw on the adjoining Done button's ink plane.
                if(target==front.clearButton.transform)anchor=done.source.Find("ButtonText");
                var surface=Surface(target,anchor);
                if(tray)trayContent=surface.GetComponent<ScrollRect>().content;
                if(binding==count)
                {
                    // Both source text boxes are upper-centred. Keep the count
                    // between their anchors so it clears the second line.
                    var position=surface.transform.position;
                    position.z=(count.source.position.z+clear.source.position.z)*.5f;
                    surface.transform.position=position;
                }
            }
            SyncScroll();
        }

        public void SyncScroll()
        {
            if(trayContent!=null)trayContent.anchoredPosition=owner.front.selectedScroll.content.anchoredPosition;
        }

        GameObject Surface(RectTransform source,Transform anchor)
        {
            // Preserve the projected hit bounds but place ink on the authored
            // text plane. A button's mesh centre can be inside its opaque face.
            var camera=owner.sourceCamera;
            var plane=new Plane(Vector3.up,anchor.position);
            Vector3 Point(Vector2 screen)
            {
                var ray=camera.ScreenPointToRay(screen);
                if(!plane.Raycast(ray,out float distance))throw new InvalidOperationException("Collection plane behind camera");
                return ray.GetPoint(distance);
            }
            var origin=Point(source.position);
            // Measure across the whole rectangle. A one-pixel ray difference
            // loses precision at the source box's large world coordinates.
            var corners=new Vector3[4];
            source.GetWorldCorners(corners);
            var bottomLeft=Point(corners[0]);
            var width=Vector3.Distance(bottomLeft,Point(corners[3]));
            var height=Vector3.Distance(bottomLeft,Point(corners[1]));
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
            trayContent=null;
            if(Root==null)return;
            Root.SetActive(false);
            Object.Destroy(Root);
            Root=null;
        }
    }
}
