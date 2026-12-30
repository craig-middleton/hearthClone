using HearthstoneClone.Cards;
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
        public NativeCardLibrary rarity;
        public Material expertMark, lichKingMark, statInk, rulesInk;
        public CardView view;
        public TMP_Text copies;
        // Runtime only. Never serialize a link from input to a world copy.
        internal DeckCollectionEntry Projection { get; set; }

        internal Material BindDetails(NativeCardLayer[] layers, CardPrint print)
        {
            return view.nativeFace.BindDetails(layers,print,rarity,expertMark,lichKingMark,
                statInk,rulesInk,view.Card.Data.spellSchool!=SpellSchool.None);
        }
    }
}
