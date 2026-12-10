using UnityEngine;
namespace HearthstoneClone.UI
{
    public class NativeMulliganCard : MonoBehaviour
    {
        public GameObject keep,replace,cross;
        public UnityEngine.UI.Graphic readyOutline;
        public void SetSelected(bool selected)
        {
            if(readyOutline!=null)readyOutline.enabled=!selected;
            // Retain the serialized field for older authored views, but ordinary
            // desktop mulligan never displays a Keep badge.
            if(keep!=null)keep.SetActive(false);
            replace.SetActive(selected);
            cross.SetActive(selected);
        }
    }
}
