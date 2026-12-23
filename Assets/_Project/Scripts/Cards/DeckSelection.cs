using System.Collections.Generic;
using System.Linq;

namespace HearthstoneClone.Cards
{
    // One validation boundary for the deck editor, saved decks and match initialization.
    public sealed class DeckSelection
    {
        public const int DeckSize = 30;
        readonly HashSet<CardData> allowed;
        readonly CardDatabase database;
        readonly int copyLimit;
        readonly List<CardData> cards = new List<CardData>();
        public IReadOnlyList<CardData> Cards => cards.AsReadOnly();
        public int Count => cards.Count;
        public bool Complete => Count == DeckSize;
        public DeckSelection(IEnumerable<CardData> pool, int copies)
        { allowed = new HashSet<CardData>(pool.Where(c=>c!=null)); copyLimit = copies; }
        public DeckSelection(CardDatabase database, int copies) : this(database.ActiveCards, copies)
        { this.database = database; }

        // Restore the complete ordered slot atomically. This grants no new additions.
        public bool TryRestore(IReadOnlyList<CardData> saved)
        {
            if (database == null || !IsValid(saved, database.Cards, copyLimit) ||
                saved.Any(c => database.ByDeckId(c.DeckId) != c)) return false;
            var restored = saved.ToArray();
            cards.Clear();
            cards.AddRange(restored);
            return true;
        }

        // Retired copies are an allowance belonging to one persisted slot. A new
        // slot starts with none. Consume each exact reference at most once.
        internal static bool TryGetRemovals(CardDatabase db, int copies, IReadOnlyList<CardData> previous,
            IReadOnlyList<CardData> proposed, out List<CardData> removed)
        {
            removed = new List<CardData>();
            if (db.ActiveCards.Count == 0 || !IsValid(proposed, db.Cards, copies)) return false;
            if (previous != null)
                foreach (var card in previous)
                    if (!db.IsActive(card)) removed.Add(card);
            foreach (var card in proposed)
                if (db.ByDeckId(card.DeckId) != card || (!db.IsActive(card) && !removed.Remove(card))) return false;
            return true;
        }

        public int CountOf(CardData card) => cards.Count(c=>c==card);
        public bool CanAdd(CardData card) => card!=null && allowed.Contains(card) && Count<DeckSize && CountOf(card)<copyLimit;
        public bool Add(CardData card) { if(!CanAdd(card))return false;cards.Add(card);return true; }
        public bool Remove(CardData card) => cards.Remove(card);
        public void Clear() => cards.Clear();
        public List<CardData> Copy() => new List<CardData>(cards);
        public static bool IsValid(IReadOnlyList<CardData> deck, IEnumerable<CardData> pool, int copies)
        {
            if(deck==null || deck.Count!=DeckSize)return false;
            var allowed = new HashSet<CardData>(pool.Where(c=>c!=null));
            return deck.All(c=>c!=null&&allowed.Contains(c)) && deck.GroupBy(c=>c).All(g=>g.Count()<=copies);
        }
    }
}
