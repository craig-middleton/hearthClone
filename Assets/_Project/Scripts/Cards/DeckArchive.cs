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
        readonly IReadOnlyList<CardData> pool;
        readonly int copies;
        readonly Dictionary<string, CardData> ids;
        readonly Dictionary<string, CardData> names;
        readonly List<IReadOnlyList<CardData>> decks = new();
        JArray slots = new();
        string original;
        bool needsBackup;

        public int Count => decks.Count;
        public int SelectedIndex { get; private set; } = -1;
        public IReadOnlyList<CardData> Selected => SelectedIndex < 0 ? null : decks[SelectedIndex];
        public IReadOnlyList<CardData> this[int index] => decks[index];
        public bool SelectionUnavailable { get; private set; }
        public bool ReadOnly { get; private set; }

        public DeckArchive(IReadOnlyList<CardData> pool, int copies, Func<string, string> read, Action<string, string> write)
        {
            this.pool = pool;
            this.copies = copies;
            this.read = read;
            this.write = write;
            ids = Index(pool, card => card.DeckId);
            names = Index(pool, card => card.LegacyDeckName);

            original = read(CurrentKey);
            if (original != null)
            {
                if (Load(original, false)) return;
                needsBackup = true;
                SelectionUnavailable = true;
            }

            // A backup may contain older choices. Show them for inspection, never
            // silently activate one after losing the user's primary selection.
            foreach (string backup in Backups().Reverse())
            {
                SelectionUnavailable = true;
                if (Load(backup, false, recovery: true)) return;
            }
            string legacy = read(LegacyKey);
            if (legacy != null && Load(legacy, true)) return;
            string recovery = read(LegacyKey + ".recovery");
            if (legacy != null || recovery != null) SelectionUnavailable = true;
            if (recovery != null) Load(recovery, true, recovery: true);
        }

        // A collision disables only that identifier. Never choose a card by pool order.
        static Dictionary<string, CardData> Index(IEnumerable<CardData> pool, Func<CardData, string> key)
        {
            var result = new Dictionary<string, CardData>(StringComparer.Ordinal);
            foreach (var card in pool.Where(c => c != null).Distinct())
            {
                string value = key(card);
                if (string.IsNullOrWhiteSpace(value)) continue;
                if (!result.TryAdd(value, card)) result[value] = null;
            }
            return result;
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
                var cards = Resolve((old ?? item)?["cards"] as JArray, old == null ? ids : names);
                decks.Add(cards);
                slots.Add(cards == null ? pending : Encode(cards));
            }

            if (!SelectionUnavailable && selected >= 0 && selected < Count && decks[selected] != null)
                SelectedIndex = selected;
            SelectionUnavailable = SelectedIndex < 0;
            if (!legacy && (SelectionUnavailable || decks.Contains(null))) needsBackup = true;
            return true;
        }

        IReadOnlyList<CardData> Resolve(JArray references, Dictionary<string, CardData> lookup)
        {
            if (references?.Count != DeckSelection.DeckSize) return null;
            var cards = new List<CardData>(references.Count);
            foreach (var token in references)
            {
                if (token.Type != JTokenType.String || !lookup.TryGetValue((string)token, out var card) ||
                    card == null || !HasUniqueId(card)) return null;
                cards.Add(card);
            }
            return DeckSelection.IsValid(cards, pool, copies) ? cards.AsReadOnly() : null;
        }

        bool HasUniqueId(CardData card) => !string.IsNullOrWhiteSpace(card.DeckId) &&
            ids.TryGetValue(card.DeckId, out var registered) && registered == card;

        static JObject Encode(IEnumerable<CardData> cards) =>
            new JObject { ["cards"] = new JArray(cards.Select(card => card.DeckId)) };

        public bool Save(int index, IReadOnlyList<CardData> cards)
        {
            if (ReadOnly || index < 0 || index > Count || index >= Limit ||
                (index < Count && decks[index] == null) ||
                !DeckSelection.IsValid(cards, pool, copies) || !cards.All(HasUniqueId)) return false;

            var updated = (JArray)slots.DeepClone();
            if (index == Count) updated.Add(Encode(cards));
            else updated[index] = Encode(cards);
            string payload = new JObject
            {
                ["version"] = 2,
                ["selected"] = index,
                ["slots"] = updated
            }.ToString(Formatting.None);

            if (read(CurrentKey) != original) return false;
            if (needsBackup && original != null) PreserveOriginal();
            write(CurrentKey, payload);

            // Publish the new selection only after persistence succeeds.
            var chosen = cards.ToList().AsReadOnly();
            if (index == Count) decks.Add(chosen);
            else decks[index] = chosen;
            slots = updated;
            original = payload;
            needsBackup = false;
            SelectedIndex = index;
            SelectionUnavailable = false;
            return true;
        }

        static string BackupKey(int index) => index == 0 ? RecoveryKey : RecoveryKey + "." + index;

        IEnumerable<string> Backups()
        {
            for (int index = 0; ; index++)
            {
                string value = read(BackupKey(index));
                if (value == null) yield break;
                yield return value;
            }
        }

        // Flush recovery first. A retry after interruption reuses the same backup.
        void PreserveOriginal()
        {
            int count = 0;
            foreach (string previous in Backups())
            {
                if (previous == original) return;
                count++;
            }
            write(BackupKey(count), original);
        }
    }
}
