using TMPro;
using UnityEngine;

namespace HearthstoneClone.UI
{
    public class DeckCollectionEntry : MonoBehaviour
    {
        // Original RGB and effect masks, imported for the smaller book cards.
        [System.Serializable] public struct Paint
        {
            public Texture2D source;
            public Texture2D collection;
        }
        public Paint[] framePaint;
        public CardView view;
        public TMP_Text copies;
    }
}
