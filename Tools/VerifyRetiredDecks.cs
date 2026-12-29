using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

// Run in a disposable Play mode copy of the release, or the original catalogue
// with only its last 15 references active. All deck storage here is in memory.
public static class VerifyRetiredDecks
{
    const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    static void Check(bool result, string reason)
    {
        if (!result) throw new InvalidOperationException(reason);
    }

    static async Task Settle()
    {
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        Canvas.ForceUpdateCanvases();
    }

    public static async Task<string[]> Main()
    {
        var game = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(Application.isPlaying && game != null, "Requires the disposable retirement scene");
        var db = game.Database;
        bool simulated = db.Cards.Count == 26 && db.ActiveCards.SequenceEqual(db.Cards.Skip(11));
        var retired = simulated ? db.Cards.Take(11).ToArray() :
            new[] { db.ByLegacyName("TestCard_Boulderfist"), db.ByLegacyName("TestCard_Goblin"),
                db.ByLegacyName("TestCard_RiverCroc"), db.ByLegacyName("TestCard_Watchman"),
                db.ByLegacyName("TestCard_AncientColossus"), db.ByLegacyName("TestCard_Bear"),
                db.ByLegacyName("TestCard_ChargingRhino"), db.ByLegacyName("TestCard_MagePupil"),
                db.ByLegacyName("TestCard_Murloc"),
                db.ByLegacyName("TestCard_StoneGuardian"),
                db.ByLegacyName("TestCard_Warhorse"), db.ByLegacyName("ShieldedGuardian"), db.ByLegacyName("StormwindRider") };
        var additions = simulated ? new[] { db.ActiveCards[0] } :
            new[] { db.BySourceId("CS2_200"), db.BySourceId("CS2_121"), db.BySourceId("CS2_120"),
                db.BySourceId("CS2_172"), db.BySourceId("CS2_186"), db.BySourceId("CS2_119"),
                db.BySourceId("CS2_213"), db.ActiveCards.Single(c => c.isCustom && c.cardType == CardType.Minion),
                db.BySourceId("CS2_168"), db.BySourceId("CS1_069"),
                db.BySourceId("CS2_182"), db.BySourceId("CS2_179"), db.BySourceId("CS2_131") };
        Check(game.copiesPerCard == 2 && (simulated || db.Cards.Count == 39 && db.ActiveCards.Count == 26) &&
            db.Cards.Where(c => !db.IsActive(c)).SequenceEqual(retired) && additions.All(db.IsActive),
            "Unexpected retirement fixture");
        var front = game.frontEnd;
        var native = front.deckScreen.GetComponent<NativeCollectionPresentation>();
        // Keep two copies of every real retirement so the mixed deck retains one of each.
        var repeats = simulated ? retired.Take(4).ToArray() : retired;
        var originals = db.Cards.Take(26).Where(c => !repeats.Contains(c));
        var old = repeats.Concat(repeats).Concat(originals).Take(DeckSelection.DeckSize).ToArray();
        Check(repeats.All(c => old.Count(x => x == c) == 2), "Missing retired pair in old deck");
        var fresh = db.ActiveCards.Concat(db.ActiveCards).Take(30).ToArray();
        const string key = DeckArchive.CurrentKey;
        string bytes = new JObject { ["version"] = 2, ["selected"] = 0,
            ["slots"] = new JArray(new JObject { ["cards"] = new JArray(old.Select(c => c.DeckId)) }) }.ToString();
        var data = new Dictionary<string,string> { [key] = bytes, [key + ".recovery"] = "prior" };
        bool manual = game.manualControlMode;
        var first = game.startingPlayer;
        try
        {
            game.manualControlMode = true;
            game.startingPlayer = StartingPlayerSelection.PlayerOne;
            return await front.VerifyWithDeckPreferences(data, Verify);
        }
        finally
        {
            game.manualControlMode = manual;
            game.startingPlayer = first;
            game.copiesPerCard = 2;
        }

        async Task<string[]> Verify(Action reload)
        {
            Check(front.SavedDeck.SequenceEqual(old), "Legacy selection lost");
            await MatchReadiness.MenuReady(front);
            front.ChooseDeck();
            var timer = System.Diagnostics.Stopwatch.StartNew();
            while (!front.deckScreen.activeInHierarchy)
            {
                Check(timer.Elapsed.TotalSeconds < 30, "Book never opened");
                await Task.Delay(20);
            }
            await Settle();
            Check(front.BrowsingDecks && front.ClassCount(-1) == db.ActiveCards.Count &&
                front.ClassCount(4) == db.ActiveCards.Count(c => db.PrintFor(c).cardClass == CardClass.Mage) &&
                front.ClassCount(11) == db.ActiveCards.Count(c => db.PrintFor(c).cardClass == CardClass.Neutral),
                "Retired card counted in the book");
            foreach (var card in retired) front.AddCard(card);
            Check(front.BrowsingDecks, "Retired first click opened a draft");
            front.NewDeck();
            foreach (var card in retired) front.AddCard(card);
            Check(front.Draft.Count == 0, "Retired card entered a new deck");
            if (!simulated)
            {
                var custom = new[] { db.ByLegacyName("TestCard_VerdantGrowth"), db.ByLegacyName("TestCard_RebirthsTouch") };
                foreach (var card in additions.Concat(custom))
                {
                    front.FilterCollection(card.isCustom ? -1 : 11, card.manaCost, card.cardName);
                    await Settle();
                    var entry = front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>().Single();
                    Check(entry.view.Card.Data == card && entry.view.button.interactable, "Missing active choice " + card.cardName);
                    entry.view.button.onClick.Invoke();
                }
                Check(front.Draft.Cards.SequenceEqual(additions.Concat(custom)), "Wrong new deck identities");
            }
            front.backButton.onClick.Invoke();
            front.EditDeck(0);
            // Substring searches may still find an active card such as Boulderfist Ogre.
            foreach (var card in retired)
            {
                front.FilterCollection(-1, -1, card.cardName);
                await Settle();
                var hits = front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>();
                Check(hits.Length == front.ResultCount && hits.All(e => db.IsActive(e.view.Card.Data)),
                    "Retired card searchable: " + card.cardName);
                if (!simulated && card == db.ByLegacyName("TestCard_Boulderfist"))
                    Check(hits.Single().view.Card.Data == db.BySourceId("CS2_200"), "Wrong Boulderfist result");
                if (!simulated && card == db.ByLegacyName("TestCard_MagePupil"))
                    Check(hits.Single().view.Card.Data.cardType == CardType.Minion, "Search exposed the old Pupil spell");
                if (!simulated && card == db.ByLegacyName("TestCard_Murloc"))
                    Check(hits.Single().view.Card.Data == db.BySourceId("CS2_168"), "Murloc should only match Raider");
                if (card == db.ByLegacyName("TestCard_Bear"))
                    Check(hits.Single().view.Card.Data == db.BySourceId("EX1_405"), "Bear should only match Shieldbearer");
            }
            Check(front.Draft.Cards.SequenceEqual(old) && TrayMatches(old), "Search lost retained rows");
            front.clearButton.onClick.Invoke();
            front.backButton.onClick.Invoke();
            front.EditDeck(0);
            Check(front.Draft.Cards.SequenceEqual(old), "Back did not undo Clear");
            front.FilterCollection(-1, -1, "");
            front.clearButton.onClick.Invoke();
            foreach (var card in fresh) front.AddCard(card);
            front.saveButton.onClick.Invoke();
            await Settle();
            var losses = old.Where(c => retired.Contains(c)).ToArray();
            Check(TrayMatches(losses), "Review disagreed with the actual losses");
            var labels = native.LiveContent.GetComponentsInChildren<TMP_Text>();
            var count = labels.Single(t => t.name == "Original collection live " + front.deckCount.name);
            Check(count.text == losses.Length.ToString() && !count.canvasRenderer.cull && count.mesh.vertexCount > 0 && !count.isTextOverflowing,
                $"Removal count '{count.text}' in {count.rectTransform.rect}, overflow={count.isTextOverflowing}, culled={count.canvasRenderer.cull}, vertices={count.mesh.vertexCount}");
            foreach (string label in new[] { "Cards to remove", "Remove & Save", "Cancel" })
                Check(labels.Any(t => t.text == label &&
                    !t.canvasRenderer.cull && t.mesh.vertexCount > 0 && !t.isTextOverflowing), "Review label missing or clipped: " + label);
            front.saveButton.onClick.Invoke();
            Check(data[key] == bytes && data.Count == 2 && front.Draft.Cards.SequenceEqual(fresh), "Cancel saved or lost draft");
            front.backButton.onClick.Invoke();
            front.EditDeck(0);
            var edited = old.ToList();
            for (int i = 0; i < additions.Length; i++)
            {
                front.RemoveCard(retired[i]);
                front.AddCard(retired[i]);
                Check(front.Draft.Count == 29, "Removed copy could be added again");
                front.AddCard(additions[i]);
                edited.Remove(retired[i]);
                edited.Add(additions[i]);
            }
            await Settle();
            Check(front.Draft.Cards.SequenceEqual(edited) && TrayMatches(edited), "Mixed draft lost a saved identity");
            front.saveButton.onClick.Invoke();
            await Settle();
            Check(TrayMatches(retired.Take(additions.Length)) &&
                data[key] == bytes, "Review was stale or saved early");
            front.clearButton.onClick.Invoke();
            await MatchReadiness.MenuReady(front);
            reload();
            Check(front.SavedDeck.SequenceEqual(edited) && data[key + ".recovery"] == "prior" &&
                data[key + ".recovery.1"] == bytes, "Confirmed edit lost the original or altered selection");
            var current = data[key];
            data[key] = data[key + ".recovery.1"];
            reload();
            Check(front.SavedDeck.SequenceEqual(old), "Recovered deck lost its exact original cards");
            data[key] = current;
            reload();

            await MatchReadiness.Open(game);
            CheckMatch();
            await MatchReadiness.ConfirmAndSettle(game);
            var player = game.faceView.Player;
            game.copiesPerCard = 1;
            Check(!game.StartNewGame() && !game.StartNewGame(edited), "Short pool allowed");
            game.playAgainButton.onClick.Invoke();
            Check(game.faceView.Player == player && game.TurnTimerActive, "Rejected restart reset a live match");
            game.copiesPerCard = 2;
            var enemy = game.opponentFaceView.Player;
            enemy.TakeDamage(enemy.Health + enemy.Armor);
            ((GameManager)typeof(EffectTester).GetField("gameManager", Private).GetValue(game)).AfterGameAction();
            await MatchReadiness.PlayAgain(game);
            CheckMatch();
            await MatchReadiness.ReturnToMenu(game);
            return new[] { "Retired cards excluded from book, restored in tray, cancellation, exact review and backup",
                "Mixed selection, active-only opponent, short capacity rejection and Play Again" };

            bool TrayMatches(IEnumerable<CardData> cards)
            {
                var rows = native.LiveContent.GetComponentsInChildren<DeckListEntry>();
                var groups = cards.GroupBy(c => c).ToArray();
                return rows.Length == groups.Length && groups.All(g => rows.Any(row =>
                    row.cardName.text == g.Key.cardName && row.mana.text == g.Key.manaCost.ToString() &&
                    row.artwork.sprite == g.Key.artwork &&
                    row.quantity.text == "x" + g.Count()));
            }

            void CheckMatch()
            {
                CardData[] Cards(string field)
                {
                    var hand = (PlayerHand)typeof(EffectTester).GetField(field, Private).GetValue(game);
                    return hand.Hand.Concat(hand.Deck).Select(c => c.Data).ToArray();
                }
                var one = Cards("playerOneHand");
                var two = Cards("playerTwoHand");
                Check(one.Length == 30 && DeckSelection.IsValid(two, db.ActiveCards, 2) && db.Cards.All(c =>
                    one.Count(x => x == c) == edited.Count(x => x == c)), "Saved or opponent composition drifted");
            }
        }
    }
}
