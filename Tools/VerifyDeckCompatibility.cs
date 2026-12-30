using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

// Play mode only. All writes target an in-memory dictionary. Only clones are modified.
public static class VerifyDeckCompatibility
{
    const string Legacy = "HearthClone.SelectedDeck.v1";
    const string Current = DeckArchive.CurrentKey;
    const string Recovery = Current + ".recovery";

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public static string[] Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        Check(Application.isPlaying && game != null, "Use the playable scene in Play mode");
        var original = game.cardPool.Where(c => !string.IsNullOrEmpty(c.LegacyDeckName)).ToArray();
        var retired = original.Where(c => game.Database.IdentityOf(c) == CardIdentity.Prototype).ToArray();
        var originalCustom = original.Where(c => game.Database.IdentityOf(c) == CardIdentity.Custom).ToArray();
        Check(original.Length == 26 && retired.Length == 13 && originalCustom.Length == 2 &&
            originalCustom.All(game.Database.IsActive), "Unexpected original or custom identities");
        var released = new[] { "CS2_026", "CS2_023", "EX1_277" }.Select(game.Database.BySourceId).ToList();
        Check(game.Database.Cards.Count == 42 && game.Database.ActiveCards.Count == 29 &&
            released.All(c => c != null && game.Database.IsActive(c)), "Missing released Mage spells");
        VerifySlots(game.Database, retired, originalCustom, released, game.coinCard);

        var additions = new List<CardData>();
        try
        {
            // Preserve display names deliberately. No added card may claim a v1 alias.
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            // Keep the same-name collision and reordered-catalogue stress test separate from the live run.
            var minion = game.Database.ActiveCards.Single(c => c.isCustom && c.cardType == CardType.Minion);
            var pupil = game.Database.ByLegacyName("TestCard_MagePupil");
            foreach (var card in retired.Concat(new[] { pupil, pupil }))
            {
                var clone = Object.Instantiate(card);
                additions.Add(clone);
                typeof(CardData).GetField("deckId", flags).SetValue(clone, "fixture-" + additions.Count);
                typeof(CardData).GetField("legacyDeckName", flags).SetValue(clone, "");
                clone.sourceCardId = "fixture-" + additions.Count;
                clone.sourcePrint = new CardPrint { dbfId = 1000000 + additions.Count, cardClass =
                    card.cardType == CardType.Spell ? CardClass.Mage : CardClass.Neutral,
                    set = CardSet.Basic, rarity = CardRarity.Free, tribe = CardTribe.None };
            }
            var active = original.Except(retired).Append(minion).Concat(additions).ToArray();
            var db = new CardDatabase(original.Append(minion).Concat(additions).Reverse().ToArray(), game.coinCard, active);
            Check(db.Issues.Count == 0 && db.Cards.Count == 42 && db.ActiveCards.Count == 29 &&
                db.ActiveCards.SequenceEqual(active) && originalCustom.All(db.IsActive) && db.IsActive(minion) &&
                retired.All(c => !db.IsActive(c)) && additions.All(c => db.IsActive(c)), "Invalid simulated release");
            VerifySlots(db, retired, originalCustom, additions, game.coinCard);
        }
        finally { foreach (var clone in additions) Object.Destroy(clone); }
        return new[]
        {
            "Live and reordered catalogues passed with 42 definitions, 29 active, three custom and 13 retired",
            "Atomic restore, v1/v2 selection at 27 slots, destination limits and exact removal review passed",
            "Backup and primary interruption, retry, stale writer and retired deck recovery passed"
        };
    }

    static void VerifySlots(CardDatabase db, CardData[] retired, CardData[] custom, List<CardData> additions, CardData coin)
    {
        var data = new Dictionary<string, string>();
        var writes = new List<string>();
        string fail = null;
        DeckArchive Open() => new DeckArchive(db, 2, k => data.TryGetValue(k, out var s) ? s : null, (k, s) =>
        {
            writes.Add(k);
            if (k == fail) throw new OperationCanceledException();
            data[k] = s;
        });
        var half = retired.Concat(custom).ToArray();
        var old = half.Concat(half.Reverse()).ToArray();
        var fresh = db.ActiveCards.Append(custom[0]).ToArray();
        var draft = new DeckSelection(db, 2);
        Check(!draft.Add(old[0]) && draft.TryRestore(old) && draft.Cards.SequenceEqual(old), "Retired draft restore");
        Check(!draft.TryRestore(old.Take(29).Append(coin).ToArray()) && draft.Cards.SequenceEqual(old),
            "Invalid restore displaced the draft");
        Check(draft.Remove(old[0]) && !draft.Add(old[0]) && draft.Add(fresh[0]), "Retired card re-added");
        var empty = Open();
        Check(!empty.Save(0, old) && writes.Count == 0 && empty.Save(0, fresh) &&
            Open().Selected.SequenceEqual(fresh), "New slot admission or unaliased reload");

        data.Clear();
        writes.Clear();
        JObject Slot() => new JObject { ["cards"] = new JArray(old.Select(c => c.LegacyDeckName)) };
        var legacy = Slot();
        legacy["selected"] = 13;
        legacy["others"] = new JArray(Enumerable.Range(0, 26).Select(i => Slot()));
        string v1 = data[Legacy] = legacy.ToString();
        data[Legacy + ".recovery"] = "earlier v1";
        var migrated = Open();
        Check(writes.Count == 0 && migrated.Count == 27 && migrated.SelectedIndex == 13 &&
            migrated.Selected.SequenceEqual(old) && migrated.Save(26, old), "Legacy reselection at capacity");
        var archive = Open();
        Check(archive.SelectedIndex == 26 && archive.Selected.SequenceEqual(old) && archive.Save(13, old) &&
            !archive.Save(27, fresh) && !data.ContainsKey(Recovery), "V2 reselection at capacity");
        string original = data[Current];
        data[Recovery] = "earlier v2";
        writes.Clear();

        var edit = old.ToArray();
        edit[0] = edit[29] = additions[0];
        edit[1] = additions[1];
        var review = archive.ReviewRemoval(13, edit);
        Check(review != null && review.Removed.Count == 3 && review.Removed.Count(c => c == retired[0]) == 2 &&
            review.Removed.Contains(retired[1]), "Wrong removal identities or quantities");
        Check(!archive.Save(13, edit) && !archive.Save(26, edit, review) && !Open().Save(13, edit, review),
            "Missing, wrong-slot or foreign review accepted");
        (edit[2], edit[3]) = (edit[3], edit[2]);
        Check(!archive.Save(13, edit, review) && writes.Count == 0, "Review survived a draft change");

        // Simulate failures before storage accepts a write. Selection and original bytes must survive both.
        foreach (string key in new[] { Recovery + ".1", Current })
        {
            fail = key;
            try
            {
                archive.Save(13, edit, archive.ReviewRemoval(13, edit));
                throw new InvalidOperationException("Did not reach the interrupted write");
            }
            catch (OperationCanceledException) { }
            Check(writes.Last() == key && data[Current] == original && archive.Selected.SequenceEqual(old) &&
                data[Recovery] == "earlier v2", "Interruption changed primary, selection or recovery");
        }
        fail = null;
        Check(data[Recovery + ".1"] == original && archive.Save(13, edit, archive.ReviewRemoval(13, edit)) &&
            writes.SequenceEqual(new[] { Recovery + ".1", Recovery + ".1", Current, Current }),
            "Retry lost the original, skipped backup or duplicated recovery");
        archive = Open();
        Check(archive.SelectedIndex == 13 && archive.Selected.SequenceEqual(edit) && archive[26].SequenceEqual(old) &&
            data[Legacy] == v1 && data[Legacy + ".recovery"] == "earlier v1", "Mixed deck or sibling drift");
        writes.Clear();
        var swap = edit.ToArray();
        swap[0] = retired[0];
        swap[2] = additions[0];
        Check(!archive.Save(13, archive[26]) && archive.ReviewRemoval(13, swap) == null &&
            !archive.Save(13, swap) && writes.Count == 0, "Retired allowance transferred across slots or IDs");
        review = archive.ReviewRemoval(13, fresh);
        data[Current] = "{broken";
        Check(review != null && !archive.Save(13, fresh, review) && writes.Count == 0, "Stale review wrote data");
        var recovered = Open();
        Check(recovered.SelectionUnavailable && recovered.Selected == null && recovered[13].SequenceEqual(old) &&
            writes.Count == 0, "Backup lost retired cards or activated silently");
    }
}
