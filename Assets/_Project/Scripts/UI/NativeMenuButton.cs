using UnityEngine;
using UnityEngine.EventSystems;

namespace HearthstoneClone.UI
{
    // Original FSM pointer states. No substitute hover tween is introduced.
    public sealed class NativeMenuButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler
    {
        public NativeMenuPresentation owner;
        public string sourceName;
        public Transform visual;
        public bool sourceLargeButton;
        bool hover,pressed;
        float hoverAge;
        public void OnPointerEnter(PointerEventData e)
        {if(!owner.InputReady)return;hover=true;hoverAge=0;owner.PlaySound(sourceName+"/Hover State 1");}
        public void OnPointerExit(PointerEventData e){hover=false;if(!pressed)ResetPose();}
        public void OnPointerDown(PointerEventData e)
        {
            if(e.button!=PointerEventData.InputButton.Left||!owner.InputReady)return;
            pressed=true;owner.PlaySound(sourceName+"/Press State");
            if(sourceLargeButton&&visual!=null)visual.localPosition=new Vector3(0,.24f,0);
        }
        public void OnPointerUp(PointerEventData e)
        {if(e.button!=PointerEventData.InputButton.Left)return;pressed=false;ResetPose();}
        void OnDisable(){hover=false;pressed=false;ResetPose();}
        void ResetPose()
        {if(sourceLargeButton&&visual!=null){visual.localPosition=Vector3.zero;visual.localRotation=Quaternion.identity;}}
        void Update()
        {
            if(!owner.InputReady){if(hover||pressed){hover=false;pressed=false;ResetPose();}return;}
            if(!hover||pressed||!sourceLargeButton||visual==null)return;
            var clip=owner.library.Find("TavernBrawl_ButtonRollover");if(clip==null)return;
            hoverAge=Mathf.Min(clip.duration,hoverAge+Time.deltaTime);
            NativeTurnTimerLibrary.Apply(clip.transforms,visual,hoverAge);
        }
    }
}
