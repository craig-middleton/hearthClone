using System;
using System.Collections.Generic;

namespace HearthstoneClone.Cards
{
    public enum CardIdentity { OutsidePool, Prototype, Identified, InvalidPrint, Custom }

    // One index per authored pool. Membership, keys and print metadata are captured together.
    // Keep the actual assets so deck references, effect bindings and card art stay intact.
    public sealed class CardDatabase
    {
        readonly Dictionary<string, CardData> deckIds = new(StringComparer.Ordinal);
        readonly Dictionary<string, CardData> legacyNames = new(StringComparer.Ordinal);
        readonly Dictionary<string, CardData> sourceIds = new(StringComparer.Ordinal);
        readonly Dictionary<int, CardData> dbfIds = new();
        readonly Dictionary<CardData, (CardIdentity identity, CardPrint print)> entries = new();

        public IReadOnlyList<CardData> Cards { get; }
        // Saved cards stay in Cards after they leave this release's book and random decks.
        readonly HashSet<CardData> activeSet = new();
        public IReadOnlyList<CardData> ActiveCards { get; } = Array.Empty<CardData>();
        public bool IsActive(CardData card) => card != null && activeSet.Contains(card);
        public bool CanBuildDeck(int copies) => copies > 0 && (long)ActiveCards.Count * copies >= DeckSelection.DeckSize;
        public IReadOnlyList<string> Issues { get; }

        public CardDatabase(IReadOnlyList<CardData> pool, CardData coin = null, IReadOnlyList<CardData> active = null)
        {
            var cards = new List<CardData>();
            var issues = new List<string>();
            Cards = cards.AsReadOnly();
            Issues = issues.AsReadOnly();
            if (pool == null || pool.Count == 0)
            {
                issues.Add("No cards in the authored pool.");
                return;
            }

            for (int i = 0; i < pool.Count; i++)
            {
                var card = pool[i];
                if (card == null || card == coin)
                {
                    issues.Add($"Pool entry {i} is missing or references the separate Coin.");
                    continue;
                }
                var identity = card.isCustom ? CardIdentity.Custom : CardIdentity.Prototype;
                if (!entries.TryAdd(card, (identity, default)))
                {
                    issues.Add($"Pool entry {i} repeats {card.name}.");
                    continue;
                }
                cards.Add(card);
                if (string.IsNullOrWhiteSpace(card.DeckId))
                    issues.Add($"Missing permanent deck ID on {card.name}.");
                else Register(deckIds, card.DeckId, card, "permanent deck ID");
                // New cards need no v1 alias. Never fall back to a mutable asset name.
                if (!string.IsNullOrWhiteSpace(card.LegacyDeckName))
                    Register(legacyNames, card.LegacyDeckName, card, "legacy name");

                if (string.IsNullOrEmpty(card.sourceCardId) && card.sourcePrint.IsEmpty) continue;
                entries[card] = (CardIdentity.InvalidPrint, default);
                if (!string.IsNullOrWhiteSpace(card.sourceCardId))
                    Register(sourceIds, card.sourceCardId, card, "source card ID");
                if (card.sourcePrint.dbfId > 0)
                    Register(dbfIds, card.sourcePrint.dbfId, card, "DBF ID");
            }

            // Resolve only after all claims have been seen. An ambiguous print has
            // no trusted metadata, but its independent deck ID can still load.
            foreach (var card in cards)
            {
                if (entries[card].identity != CardIdentity.InvalidPrint) continue;
                if (card.isCustom)
                {
                    issues.Add($"Custom card {card.name} cannot claim a source print.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(card.sourceCardId) || !card.sourcePrint.IsComplete ||
                    (card.cardType == CardType.Spell && card.sourcePrint.tribe != CardTribe.None))
                {
                    issues.Add($"Incomplete or inconsistent print on {card.name}.");
                    continue;
                }
                if (sourceIds[card.sourceCardId] == card && dbfIds[card.sourcePrint.dbfId] == card)
                    entries[card] = (CardIdentity.Identified, card.sourcePrint);
            }

            // Only legacy standalone pools omit a release list. The frontend supplies
            // an explicit list, even when it is empty. Never publish a partial release.
            if (active == null)
            {
                ActiveCards = Cards;
                activeSet.UnionWith(cards);
            }
            else
            {
                var ordered = new List<CardData>(active.Count);
                if (active.Count == 0) issues.Add("No active cards in this release.");
                foreach (var card in active)
                {
                    if (card == null || !entries.ContainsKey(card) || !activeSet.Add(card))
                        issues.Add($"Missing, repeated or outside active card at index {ordered.Count}.");
                    else if (card.artwork == null || card.manaCost < 0 ||
                        !(card.cardType == CardType.Minion ? card.health > 0 :
                            card.cardType == CardType.Spell && card.onPlayEffect != null))
                        issues.Add($"Missing artwork or invalid rules on active card {card.name}.");
                    ordered.Add(card);
                }
                if (issues.Count == 0) ActiveCards = ordered.AsReadOnly();
                else activeSet.Clear();
            }

            void Register<TKey>(Dictionary<TKey, CardData> index, TKey key, CardData card, string label)
            {
                if (index.TryAdd(key, card)) return;
                issues.Add($"Ambiguous {label} '{key}' on {card.name}.");
                index[key] = null;
            }
        }

        (CardIdentity identity, CardPrint print) EntryFor(CardData card) =>
            card != null && entries.TryGetValue(card, out var entry) ? entry : (CardIdentity.OutsidePool, default);

        public CardIdentity IdentityOf(CardData card) => EntryFor(card).identity;
        public CardPrint PrintFor(CardData card) => EntryFor(card).print;

        public CardData ByDeckId(string id) => Find(deckIds, id);
        public CardData ByLegacyName(string name) => Find(legacyNames, name);
        public CardData BySourceId(string id) => Identified(Find(sourceIds, id));
        public CardData ByDbfId(int id) => dbfIds.TryGetValue(id, out var card) ? Identified(card) : null;

        CardData Identified(CardData card) => IdentityOf(card) == CardIdentity.Identified ? card : null;
        static CardData Find(Dictionary<string, CardData> index, string key) =>
            key != null && index.TryGetValue(key, out var card) ? card : null;
    }
}
