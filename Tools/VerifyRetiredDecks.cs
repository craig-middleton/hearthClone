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

// Run only in a disposable Play mode copy with the last 15 of the original
// 26 references active. The scene and personal preferences are never edited here.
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
        Check(db.Cards.Count == 26 && db.ActiveCards.SequenceEqual(db.Cards.Skip(11)) && game.copiesPerCard == 2,
            "Set only the copy's activeCardPool to the last 15 cards before entering Play mode");
        var front = game.frontEnd;
        var native = front.deckScreen.GetComponent<NativeCollectionPresentation>();
        var old = db.Cards.Concat(db.Cards.Take(4)).ToArray();
        var fresh = db.ActiveCards.Concat(db.ActiveCards).ToArray();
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
            Check(front.BrowsingDecks && front.ClassCount(-1) == 15 &&
                front.ClassCount(4) == db.ActiveCards.Count(c => db.PrintFor(c).cardClass == CardClass.Mage),
                "Retired card counted in the book");
            front.AddCard(old[0]);
            Check(front.BrowsingDecks, "Retired first click opened a draft");
            front.NewDeck();
            front.AddCard(old[0]);
            Check(front.Draft.Count == 0, "Retired card entered a new deck");
            front.backButton.onClick.Invoke();
            front.EditDeck(0);
            front.FilterCollection(-1, -1, "Fireball");
            await Settle();
            Check(front.ResultCount == 0 && front.Draft.Cards.SequenceEqual(old) &&
                native.LiveContent.GetComponentsInChildren<DeckListEntry>().Length == 26, "Search lost retained rows");
            front.clearButton.onClick.Invoke();
            front.backButton.onClick.Invoke();
            front.EditDeck(0);
            Check(front.Draft.Cards.SequenceEqual(old), "Back did not undo Clear");
            front.FilterCollection(-1, -1, "");
            front.clearButton.onClick.Invoke();
            foreach (var card in fresh) front.AddCard(card);
            front.saveButton.onClick.Invoke();
            await Settle();
            var shown = native.LiveContent.GetComponentsInChildren<DeckListEntry>();
            Check(shown.Length == 11 && shown.All(row => old.Any(c => !db.IsActive(c) &&
                c.cardName == row.cardName.text && row.quantity.text == "x" + old.Count(x => x == c))),
                "Review disagreed with the actual losses");
            var labels = native.LiveContent.GetComponentsInChildren<TMP_Text>();
            var count = labels.Single(t => t.name == "Original collection live " + front.deckCount.name);
            Check(count.text == "15" && !count.canvasRenderer.cull && count.mesh.vertexCount > 0 && !count.isTextOverflowing,
                $"Removal count '{count.text}' in {count.rectTransform.rect}, overflow={count.isTextOverflowing}, culled={count.canvasRenderer.cull}, vertices={count.mesh.vertexCount}");
            foreach (string label in new[] { "Cards to remove", "Remove & Save", "Cancel" })
                Check(labels.Any(t => t.text == label &&
                    !t.canvasRenderer.cull && t.mesh.vertexCount > 0 && !t.isTextOverflowing), "Review label missing or clipped: " + label);
            front.saveButton.onClick.Invoke();
            Check(data[key] == bytes && data.Count == 2 && front.Draft.Cards.SequenceEqual(fresh), "Cancel saved or lost draft");
            front.backButton.onClick.Invoke();
            front.EditDeck(0);
            front.RemoveCard(old[0]);
            front.AddCard(old[0]);
            Check(front.Draft.Count == 29, "Removed copy could be added again");
            front.AddCard(fresh[0]);
            var edited = front.Draft.Copy();
            front.saveButton.onClick.Invoke();
            await Settle();
            Check(native.LiveContent.GetComponentsInChildren<DeckListEntry>().Single().quantity.text == "x1" &&
                data[key] == bytes, "Review was stale or saved early");
            front.clearButton.onClick.Invoke();
            await MatchReadiness.MenuReady(front);
            reload();
            Check(front.SavedDeck.SequenceEqual(edited) && data[key + ".recovery"] == "prior" &&
                data[key + ".recovery.1"] == bytes, "Confirmed edit lost the original or altered selection");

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

            void CheckMatch()
            {
                CardData[] Cards(string field)
                {
                    var hand = (PlayerHand)typeof(EffectTester).GetField(field, Private).GetValue(game);
                    return hand.Hand.Concat(hand.Deck).Select(c => c.Data).ToArray();
                }
                var one = Cards("playerOneHand");
                var two = Cards("playerTwoHand");
                Check(one.Length == 30 && two.Length == 30 && db.Cards.All(c =>
                    one.Count(x => x == c) == edited.Count(x => x == c) &&
                    two.Count(x => x == c) == (db.IsActive(c) ? 2 : 0)), "Saved or opponent composition drifted");
            }
        }
    }
}
