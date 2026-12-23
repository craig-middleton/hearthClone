using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HearthstoneClone.Cards
{
    // Only an explicit Save writes v2. Both v1 keys remain available for rollback.
    public sealed class DeckArchive
    {
        public const int Limit = 27;
        public const string CurrentKey = "HearthClone.SelectedDeck.v2";
        const string LegacyKey = "HearthClone.SelectedDeck.v1";
        const string RecoveryKey = CurrentKey + ".recovery";
        readonly Func<string, string> read;
        readonly Action<string, string> write;
        readonly CardDatabase database;
        readonly int copies;
        readonly List<IReadOnlyList<CardData>> decks = new();
        JArray slots = new();
        string original;
        bool needsBackup;
        string sourceKey, sourceBytes;

        public int Count => decks.Count;
        public int SelectedIndex { get; private set; } = -1;
        public IReadOnlyList<CardData> Selected => SelectedIndex < 0 ? null : decks[SelectedIndex];
        public IReadOnlyList<CardData> this[int index] => decks[index];
        public bool SelectionUnavailable { get; private set; }
        public bool ReadOnly { get; private set; }

        public DeckArchive(IReadOnlyList<CardData> pool, int copies, Func<string, string> read, Action<string, string> write)
            : this(new CardDatabase(pool), copies, read, write) { }

        public DeckArchive(CardDatabase database, int copies, Func<string, string> read, Action<string, string> write)
        {
            this.database = database ?? throw new ArgumentNullException(nameof(database));
            this.copies = copies;
            this.read = read;
            this.write = write;

            original = read(CurrentKey);
            if (original != null)
            {
                if (Load(original, false)) return;
                needsBackup = true;
                SelectionUnavailable = true;
            }

            // A backup may contain older choices. Show them for inspection, never
            // silently activate one after losing the user's primary selection.
            foreach (var backup in Backups().Reverse())
            {
                SelectionUnavailable = true;
                if (LoadFallback(backup.key, backup.value, false, true)) return;
            }
            string legacy = read(LegacyKey);
            if (legacy != null && LoadFallback(LegacyKey, legacy, true, false)) return;
            string recovery = read(LegacyKey + ".recovery");
            if (legacy != null || recovery != null) SelectionUnavailable = true;
            if (recovery != null) LoadFallback(LegacyKey + ".recovery", recovery, true, true);
        }

        // When migrating or recovering, the source of the selected slot can
        // change independently of the v2 primary. Never confirm a stale copy.
        bool LoadFallback(string key, string bytes, bool legacy, bool recovery)
        {
            if (!Load(bytes, legacy, recovery)) return false;
            sourceKey = key;
            sourceBytes = bytes;
            return true;
        }

        static JObject Parse(string data)
        {
            try
            {
                using var reader = new JsonTextReader(new StringReader(data)) { DateParseHandling = DateParseHandling.None };
                var root = JObject.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                return reader.Read() ? null : root;
            }
            catch (JsonException) { return null; }
        }

        bool Load(string data, bool legacy, bool recovery = false)
        {
            JObject root = Parse(data);
            if (root == null) return false;
            JToken version = root["version"];
            bool supported = legacy ? version == null || JToken.DeepEquals(version, new JValue(1))
                                    : JToken.DeepEquals(version, new JValue(2));
            if (!supported)
            {
                if (recovery) return false;
                // A newer client may own this format. Never replace it with a downgrade.
                ReadOnly = true;
                SelectionUnavailable = true;
                return true;
            }

            JToken selection = root["selected"];
            int selected = -1;
            if (legacy && selection == null) selected = 0;
            else if (selection?.Type == JTokenType.Integer && int.TryParse(selection.ToString(), out int index))
                selected = index;

            JArray entries;
            if (legacy)
            {
                // The active deck lived at the root, with all other slots in display order.
                entries = root["others"] as JArray ?? new JArray();
                if (root["cards"] == null && entries.Count == 0) return false;
                int position = Math.Clamp(selected, 0, entries.Count);
                entries.Insert(position, new JObject { ["cards"] = root["cards"] });
            }
            else
            {
                entries = root["slots"] as JArray;
                if (entries == null || entries.Count == 0) return false;
            }

            ReadOnly = entries.Count > Limit;
            foreach (JToken entry in entries.Take(Limit))
            {
                // Keep a missing or malformed slot in its exact position. A legacy
                // slot can be resolved later if its original card returns to the pool.
                JToken pending = legacy ? new JObject { ["legacy"] = entry } : entry;
                var item = pending as JObject;
                var old = item?["legacy"] as JObject;
                var cards = Resolve((old ?? item)?["cards"] as JArray, legacy: old != null);
                decks.Add(cards);
                slots.Add(cards == null ? pending : Encode(cards));
            }

            if (!SelectionUnavailable && selected >= 0 && selected < Count && decks[selected] != null)
                SelectedIndex = selected;
            SelectionUnavailable = SelectedIndex < 0;
            if (!legacy && (SelectionUnavailable || decks.Contains(null))) needsBackup = true;
            return true;
        }

        IReadOnlyList<CardData> Resolve(JArray references, bool legacy)
        {
            if (references?.Count != DeckSelection.DeckSize) return null;
            var cards = new List<CardData>(references.Count);
            foreach (var token in references)
            {
                if (token.Type != JTokenType.String) return null;
                var card = legacy ? database.ByLegacyName((string)token) : database.ByDeckId((string)token);
                if (card == null || !HasUniqueId(card)) return null;
                cards.Add(card);
            }
            return DeckSelection.IsValid(cards, database.Cards, copies) ? cards.AsReadOnly() : null;
        }

        bool HasUniqueId(CardData card) => database.ByDeckId(card.DeckId) == card;

        static JObject Encode(IEnumerable<CardData> cards) =>
            new JObject { ["cards"] = new JArray(cards.Select(card => card.DeckId)) };

        public sealed class RemovalReview
        {
            readonly DeckArchive owner;
            readonly JArray snapshot;
            readonly int index;
            readonly CardData[] draft;
            public IReadOnlyList<CardData> Removed { get; }

            internal RemovalReview(DeckArchive archive, int slot, IReadOnlyList<CardData> cards, List<CardData> removed)
            {
                owner = archive;
                snapshot = archive.slots;
                index = slot;
                draft = cards.ToArray();
                Removed = removed.AsReadOnly();
            }

            internal bool Matches(DeckArchive archive, int slot, IReadOnlyList<CardData> cards) =>
                owner == archive && ReferenceEquals(snapshot, archive.slots) && slot == index && draft.SequenceEqual(cards);
        }

        bool Validate(int index, IReadOnlyList<CardData> cards, out List<CardData> removed)
        {
            removed = null;
            if (ReadOnly || index < 0 || index > Count || index >= Limit ||
                (index < Count && decks[index] == null)) return false;
            return DeckSelection.TryGetRemovals(database, copies, index < Count ? decks[index] : null, cards, out removed);
        }

        public RemovalReview ReviewRemoval(int index, IReadOnlyList<CardData> cards) =>
            Validate(index, cards, out var removed) && removed.Count != 0
                ? new RemovalReview(this, index, cards, removed) : null;

        bool IsCurrent() => read(CurrentKey) == original && (sourceKey == null || read(sourceKey) == sourceBytes);

        public bool Save(int index, IReadOnlyList<CardData> cards, RemovalReview confirmation = null)
        {
            if (!Validate(index, cards, out var removed)) return false;
            if (confirmation == null ? removed.Count != 0 : !confirmation.Matches(this, index, cards)) return false;

            var updated = (JArray)slots.DeepClone();
            if (index == Count) updated.Add(Encode(cards));
            else updated[index] = Encode(cards);
            string payload = new JObject
            {
                ["version"] = 2,
                ["selected"] = index,
                ["slots"] = updated
            }.ToString(Formatting.None);

            if (!IsCurrent()) return false;
            // A v1 source remains untouched. For v2 preserve the complete original
            // bytes before removing even one retired copy from a healthy slot.
            if ((needsBackup || removed.Count != 0) && original != null &&
                (!PreserveOriginal() || !IsCurrent())) return false;
            write(CurrentKey, payload);
            if (read(CurrentKey) != payload) return false;

            // Publish the new selection only after persistence succeeds.
            var chosen = cards.ToList().AsReadOnly();
            if (index == Count) decks.Add(chosen);
            else decks[index] = chosen;
            slots = updated;
            original = payload;
            sourceKey = sourceBytes = null;
            needsBackup = false;
            SelectedIndex = index;
            SelectionUnavailable = false;
            return true;
        }

        static string BackupKey(int index) => index == 0 ? RecoveryKey : RecoveryKey + "." + index;

        IEnumerable<(string key, string value)> Backups()
        {
            for (int index = 0; ; index++)
            {
                string value = read(BackupKey(index));
                if (value == null) yield break;
                yield return (BackupKey(index), value);
            }
        }

        // Flush recovery first. A retry after interruption reuses the same backup.
        bool PreserveOriginal()
        {
            int count = 0;
            foreach (var previous in Backups())
            {
                if (previous.value == original) return true;
                count++;
            }
            string key = BackupKey(count);
            write(key, original);
            return read(key) == original;
        }
    }
}
