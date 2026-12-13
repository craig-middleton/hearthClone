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
        public bool PreviewVisible=>preview&&worldRoot!=null&&worldRoot.activeInHierarchy;
        public Camera sourceCamera;
        public Transform page;
        public Vector3 cardStart;
        public Binding[] bindings;
        public float cardScale=.73f,columnSpacing=1.65f,rowSpacing=2.6f;
        public int columns=4;
        public float sourceFieldOfView=20.7f;
        public float rowAspect;
        void OnEnable(){preview=false;if(backgroundRoot!=null)backgroundRoot.SetActive(true);if(worldRoot!=null)worldRoot.SetActive(true);}
        void OnDisable(){if(!preview&&worldRoot!=null)worldRoot.SetActive(false);}
        // Only original world geometry is exposed beneath the moving doors.
        // Overlay cards/text require the still-missing original page compositor.
        public void BeginPreview()
        {preview=true;if(backgroundRoot!=null)backgroundRoot.SetActive(false);if(worldRoot!=null)worldRoot.SetActive(true);}
        public void EndPreview()
        {preview=false;if(worldRoot!=null)worldRoot.SetActive(isActiveAndEnabled);if(backgroundRoot!=null)backgroundRoot.SetActive(true);}
        void LateUpdate(){RefreshLayout();}
        public void RefreshLayout()
        {
            if(worldRoot==null||sourceCamera==null||page==null||front==null)return;
            sourceCamera.ResetAspect();sourceCamera.fieldOfView=sourceFieldOfView;
            foreach(var binding in bindings??Array.Empty<Binding>())Project(binding);
            foreach(var row in front.selectedList.GetComponentsInChildren<DeckListEntry>())
            {var element=row.GetComponent<LayoutElement>();float height=front.selectedScroll.viewport.rect.width*rowAspect;if(Mathf.Abs(element.preferredHeight-height)>.01f)element.preferredHeight=height;}
            var canvas=front.collectionGrid.GetComponentInParent<Canvas>().rootCanvas;
            float scale=Mathf.Max(.001f,canvas.scaleFactor);int index=0;
            foreach(var entry in front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>())
            {
                var point=cardStart+new Vector3((index%columns-(columns-1)*.5f)*columnSpacing,0,-(index/columns)*rowSpacing);
                // NativeCardLayer's existing adapter centers the original actor at
                // (-.055,.041); retain that reference while projecting source slots.
                point+=new Vector3(-.055f,0,.041f)*cardScale;
                var center=sourceCamera.WorldToScreenPoint(page.TransformPoint(point));
                var left=sourceCamera.WorldToScreenPoint(page.TransformPoint(point-Vector3.right*(2.17f*cardScale*.5f)));
                var right=sourceCamera.WorldToScreenPoint(page.TransformPoint(point+Vector3.right*(2.17f*cardScale*.5f)));
                var rect=(RectTransform)entry.transform;rect.position=center;
                rect.localScale=Vector3.one*(Vector2.Distance(left,right)/(180*scale));
                index++;
            }
        }
        void Project(Binding b)
        {
            if(b.source==null||b.target==null||b.points==null||b.points.Length==0)return;
            if(b.hideWhenDisabled){var button=b.target.GetComponent<Button>();if(button!=null)b.source.gameObject.SetActive(button.interactable);}
            var lo=new Vector2(float.PositiveInfinity,float.PositiveInfinity);var hi=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
            foreach(var p in b.points)
            {var screen=(Vector2)sourceCamera.WorldToScreenPoint(b.source.TransformPoint(p));lo=Vector2.Min(lo,screen);hi=Vector2.Max(hi,screen);}
            b.target.position=(lo+hi)*.5f;
            float scale=b.target.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
            b.target.sizeDelta=(hi-lo)/Mathf.Max(.001f,scale);
        }
    }
}
