using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public static class VerifyDeckMigration
{
    const string Legacy = "HearthClone.SelectedDeck.v1";
    const string Current = "HearthClone.SelectedDeck.v2";

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static JObject LegacySlot(IEnumerable<CardData> cards) =>
        new JObject { ["cards"] = new JArray(cards.Select(c => c.LegacyDeckName)) };

    static JObject LegacyFile(CardData[][] decks, int selected)
    {
        var file = LegacySlot(decks[selected]);
        if (decks.Length > 1)
        {
            file["selected"] = selected;
            file["others"] = new JArray(decks.Where((_, index) => index != selected).Select(LegacySlot));
        }
        return file;
    }

    static void CheckDecks(DeckArchive archive, CardData[][] expected, int selected)
    {
        Check(archive.Count == expected.Length && archive.SelectedIndex == selected &&
            archive.Selected.SequenceEqual(expected[selected]), "Wrong slot count or selection");
        for (int i = 0; i < expected.Length; i++)
            Check(archive[i] != null && archive[i].SequenceEqual(expected[i]), $"Changed card order or copies in slot {i}");
    }

    public static string[] Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        Check(Application.isPlaying && game != null, "Run with the playable scene in Play mode");
        var pool = game.cardPool;
        Check(pool.All(c => c != null && !string.IsNullOrWhiteSpace(c.DeckId)) &&
            pool.Select(c => c.DeckId).Distinct().Count() == pool.Count, "Missing or ambiguous permanent ID");
        // Only the original roster existed in v1. VerifyCardDatabase pins its exact keys and order.
        const int legacyCount = 26;
        var legacyCards = pool.Take(legacyCount).ToArray();
        Check(legacyCards.Length == legacyCount && legacyCards.All(c => !string.IsNullOrWhiteSpace(c.LegacyDeckName)) &&
            legacyCards.Select(c => c.LegacyDeckName).Distinct().Count() == legacyCount &&
            pool.Skip(legacyCount).All(c => string.IsNullOrEmpty(c.LegacyDeckName)), "Changed v1 alias ownership");

        var data = new Dictionary<string, string>();
        int writes = 0;
        DeckArchive Open(IReadOnlyList<CardData> cards)
        {
            int before = writes;
            var archive = new DeckArchive(cards, game.copiesPerCard,
                key => data.TryGetValue(key, out var value) ? value : null,
                (key, value) => { writes++; data[key] = value; });
            Check(before == writes, "Loading the archive wrote preferences");
            return archive;
        }

        CardData[] Deck(int start) => Enumerable.Range(0, DeckSelection.DeckSize)
            .Select(i => legacyCards[(start + i / 2) % legacyCards.Length]).ToArray();

        foreach (int count in new[] { 1, 3, 27 })
        {
            var decks = Enumerable.Range(0, count).Select(Deck).ToArray();
            if (count == 27) Array.Reverse(decks[26]);
            int selected = count / 2;
            data.Clear();
            string original = LegacyFile(decks, selected).ToString();
            data[Legacy] = original;
            data[Legacy + ".recovery"] = "earlier recovery";
            var archive = Open(pool);
            CheckDecks(archive, decks, selected);
            Check(archive.Save(selected, decks[selected]), "Could not migrate a valid v1 deck");
            var payload = JObject.Parse(data[Current]);
            Check((int)payload["version"] == 2 && (int)payload["selected"] == selected, "Wrong version or persisted selection");
            for (int i = 0; i < count; i++)
                Check(payload["slots"][i]["cards"].Values<string>().SequenceEqual(decks[i].Select(c => c.DeckId)),
                    $"Slot {i} did not migrate to ordered permanent IDs");
            archive = Open(pool);
            CheckDecks(archive, decks, selected);
            if (count == 27)
            {
                int before = writes;
                Check(!archive.Save(27, Deck(0)) && writes == before, "A 28th slot was written");
                decks[26] = Deck(5);
                Check(archive.Save(26, decks[26]), "Could not edit the last slot");
                CheckDecks(Open(pool), decks, 26);
            }
            Check(data[Legacy] == original && data[Legacy + ".recovery"] == "earlier recovery", "Legacy bytes changed");
        }

        // Only the middle slot needs pool[0]. Its loss must not shift either neighbour.
        var three = new[] { Deck(1), Deck(0), Deck(2) };
        var missing = pool.Skip(1).ToArray();
        data.Clear();
        data[Legacy] = LegacyFile(three, 1).ToString();
        var partial = Open(missing);
        Check(partial.Count == 3 && partial.SelectedIndex == -1 && partial.Selected == null && partial[1] == null &&
            partial[0].SequenceEqual(three[0]) && partial[2].SequenceEqual(three[2]), "Missing card displaced a slot");
        Check(!partial.Save(1, three[0]) && partial.Save(2, three[2]), "Unavailable slot protection or sibling save failed");
        CheckDecks(Open(pool), three, 2);
        Check(Open(pool).Save(0, three[0]), "Could not persist restored deck");
        partial = Open(missing);
        Check(partial.SelectedIndex == 0 && partial[1] == null && partial.Save(2, three[2]), "Missing v2 card affected a valid deck");
        CheckDecks(Open(pool), three, 2);

        data.Clear();
        var broken = LegacyFile(three, 1);
        broken.Remove("cards");
        data[Legacy] = broken.ToString();
        partial = Open(pool);
        Check(partial.Selected == null && partial.Count == 3 && partial[1] == null &&
            partial[0].SequenceEqual(three[0]) && partial[2].SequenceEqual(three[2]), "Missing primary hid readable decks");
        broken = LegacyFile(three, 1);
        broken["others"][0] = new JObject { ["cards"] = 42 };
        data[Legacy] = broken.ToString();
        partial = Open(pool);
        Check(partial[0] == null && partial.SelectedIndex == 1 && partial.Selected.SequenceEqual(three[1]) &&
            partial[2].SequenceEqual(three[2]), "Malformed sibling affected selection or position");

        var clone = Object.Instantiate(pool[0]);
        try
        {
            var renamed = pool.ToArray();
            renamed[0] = clone;
            clone.name = pool[1].name;
            clone.cardName = pool[1].cardName;
            clone.sourceCardId = "changed-source-id";
            data[Legacy] = LegacySlot(three[1]).ToString();
            var expected = three[1].Select(card => card == pool[0] ? clone : card).ToArray();
            var archive = Open(renamed);
            Check(archive.Selected.SequenceEqual(expected) && archive.Save(0, expected), "Legacy rename or duplicate name failed");
            Check(Open(pool).Selected.SequenceEqual(three[1]), "Current names or source IDs leaked into v2");

            // This deck uses pool[1] but not pool[0], so the only failure can be an ambiguous key.
            Check(archive.Save(0, three[0]), "Could not prepare duplicate-key fixture");
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(CardData).GetField("legacyDeckName", flags).SetValue(clone, pool[1].LegacyDeckName);
            Check(Open(renamed).Selected.SequenceEqual(three[0]), "Legacy name ambiguity broke stable IDs");
            string stable = data[Current];
            data.Remove(Current);
            data[Legacy] = LegacySlot(three[0]).ToString();
            Check(Open(renamed).Selected == null, "Ambiguous legacy name resolved silently");
            data[Current] = stable;
            typeof(CardData).GetField("deckId", flags).SetValue(clone, pool[1].DeckId);
            Check(Open(renamed).Selected == null, "Ambiguous permanent ID resolved silently");
        }
        finally { Object.Destroy(clone); }

        // A failed primary write must leave both the selected slot and previous
        // backups recoverable. Retrying should reuse the exact saved bytes.
        const string recovery = Current + ".recovery";
        data.Clear();
        Check(Open(pool).Save(0, three[0]), "Could not seed the interruption fixture");
        string good = data[Current];
        var damaged = JObject.Parse(good);
        ((JArray)damaged["slots"]).Add(JValue.CreateNull());
        string partialBytes = damaged.ToString();
        data[Current] = partialBytes;
        data[recovery] = good;
        bool interrupt = true;
        var retry = new DeckArchive(pool, game.copiesPerCard,
            key => data.TryGetValue(key, out var value) ? value : null,
            (key, value) =>
            {
                if (key == Current && interrupt) throw new OperationCanceledException();
                data[key] = value;
            });
        try
        {
            retry.Save(0, three[2]);
            throw new InvalidOperationException("Failed to exercise the interrupted save");
        }
        catch (OperationCanceledException) { interrupt = false; }
        Check(data[recovery] == good && data[recovery + ".1"] == partialBytes &&
            data[Current] == partialBytes && retry.Selected.SequenceEqual(three[0]),
            "Interrupted write changed selection or overwrote a recovery copy");
        Check(retry.Save(0, three[2]) && !data.ContainsKey(recovery + ".2") &&
            Open(pool).Selected.SequenceEqual(three[2]), "Retry duplicated a backup or lost the edit");

        data[Current] = "{broken";
        var recovered = Open(pool);
        Check(recovered.SelectionUnavailable && recovered.Selected == null && recovered.Count == 2 &&
            recovered[0].SequenceEqual(three[0]), "Recovery skipped the latest backup or silently selected it");
        Check(!retry.Save(0, three[1]) && data[Current] == "{broken", "Stale session clobbered another write");
        Check(recovered.Save(0, three[0]) && data[recovery + ".2"] == "{broken", "Lost malformed JSON");
        data.Clear();
        data[Legacy] = "unreadable";
        string oldBackup = LegacySlot(three[1]).ToString();
        data[Legacy + ".recovery"] = oldBackup;
        recovered = Open(pool);
        Check(recovered.SelectionUnavailable && recovered[0].SequenceEqual(three[1]) &&
            recovered.Save(0, three[1]) && data[Legacy] == "unreadable" && data[Legacy + ".recovery"] == oldBackup,
            "Could not explicitly recover a v1 backup without rewriting it");

        data[Current] = "{\"version\":99,\"selected\":0,\"slots\":[]}";
        int writesBefore = writes;
        Check(!Open(pool).Save(0, three[0]) && writes == writesBefore, "Unknown version was overwritten");
        return new[]
        {
            "Unique IDs including prototypes, original v1 single, ordered multi and full 27-slot migration passed",
            "Exact selection, slot order, copies, recovery bytes and missing-card restoration across sibling saves passed",
            "Missing primary, malformed sibling, renames, ambiguous keys, read-only loads and future-version protection passed",
            "Interrupted writes, safe retry, stale writer rejection and v1/v2 recovery passed"
        };
    }
}
