using System;

namespace HearthstoneClone.Cards
{
    // Serialized project values. Never infer these from tab order or cast raw DBF tags.
    // Zero must stay unknown for older assets that omit the entire print.
    public enum CardClass
    {
        Unknown = 0, Neutral = 1, Mage = 2, Warrior = 3, Druid = 4, Hunter = 5,
        Paladin = 6, Priest = 7, Rogue = 8, Shaman = 9, Warlock = 10,
        DemonHunter = 11, DeathKnight = 12
    }

    public enum CardSet { Unknown = 0, Basic = 1, Expert1 = 2, ReturnOfTheLichKing = 3 }
    public enum CardRarity { Unknown = 0, Free = 1, Common = 2, Rare = 3 }
    public enum CardTribe { Unknown = 0, None = 1, Beast = 2, Draenei = 3, Undead = 4, Murloc = 5 }

    // One exact collectible print for CardData.sourceCardId. The owning CardData
    // already holds type, stats, text, targeting and executable rules.
    [Serializable]
    public struct CardPrint
    {
        public int dbfId;
        public CardClass cardClass;
        public CardSet set;
        public CardRarity rarity;
        public CardTribe tribe;

        internal bool IsEmpty => dbfId == 0 && cardClass == CardClass.Unknown && set == CardSet.Unknown &&
            rarity == CardRarity.Unknown && tribe == CardTribe.Unknown;

        internal bool IsComplete => dbfId > 0 &&
            cardClass != CardClass.Unknown && Enum.IsDefined(typeof(CardClass), cardClass) &&
            set != CardSet.Unknown && Enum.IsDefined(typeof(CardSet), set) &&
            rarity != CardRarity.Unknown && Enum.IsDefined(typeof(CardRarity), rarity) &&
            tribe != CardTribe.Unknown && Enum.IsDefined(typeof(CardTribe), tribe);
    }
}
