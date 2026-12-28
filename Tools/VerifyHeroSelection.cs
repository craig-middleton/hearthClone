using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Run from the idle hub in a disposable Editor Play mode session.
public static class VerifyHeroSelection
{
    static void Check(bool condition, string reason)
    {
        if (!condition) throw new InvalidOperationException(reason);
    }

    static async Task Click(Button button)
    {
        // Let the projected controls settle and send each press on a separate frame.
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        Canvas.ForceUpdateCanvases();
        Check(button.isActiveAndEnabled && button.IsInteractable(), "Unavailable " + button.name);
        var label = button.GetComponentInChildren<TMP_Text>();
        Check(label.isActiveAndEnabled && !label.isTextTruncated && label.textInfo.lineCount == 1 &&
            label.textBounds.size.x <= label.rectTransform.rect.width + 1, "Clipped " + button.name);
        var rect = (RectTransform)button.transform;
        var pointer = new PointerEventData(EventSystem.current)
        {
            position = rect.TransformPoint(rect.rect.center), button = PointerEventData.InputButton.Left
        };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        Check(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Button>() == button,
            "Missing or obstructed hit area for " + button.name);
        Check(ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, pointer, ExecuteEvents.pointerClickHandler) == button.gameObject,
            "Click missed " + button.name);
    }

    static async Task Opening(EffectTester game, HeroKind one, HeroKind two, CardData[] deck)
    {
        double deadline = Time.realtimeSinceStartupAsDouble + 60;
        while (game.frontEnd.gameObject.activeSelf || !game.openingSequence.SelectionReady ||
               !game.confirmMulliganButton.isActiveAndEnabled || !game.confirmMulliganButton.IsInteractable())
        {
            Check(Time.realtimeSinceStartupAsDouble < deadline, "No opening after Play");
            await Awaitable.NextFrameAsync();
        }
        Check(game.faceView.Player.Hero == one && game.opponentFaceView.Player.Hero == two,
            "Opening disagreed with the accepted hero choices");
        var selected = (List<CardData>)typeof(EffectTester)
            .GetField("selectedDeck", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);
        Check(deck == null ? selected == null : selected != null && selected.SequenceEqual(deck),
            "Launch used the wrong saved or random deck");
        if (deck == null) return;
        var hand = (PlayerHand)typeof(EffectTester)
            .GetField("playerOneHand", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);
        var dealt = hand.Deck.Concat(hand.Hand).Select(c => c.Data).ToArray();
        Check(dealt.Length == deck.Length && deck.Distinct().All(c => dealt.Count(d => d == c) == deck.Count(d => d == c)),
            "Dealt composition disagreed with the accepted deck");
    }

    public static async Task<string> Main()
    {
        Check(Application.isPlaying, "Requires Play mode");
        var game = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        var ui = game.frontEnd;
        var menu = ui.mainMenu.GetComponent<NativeMenuPresentation>();
        var one = game.playerOneHero;
        var two = game.playerTwoHero;
        var starter = game.startingPlayer;
        bool manual = game.manualControlMode;
        var random = UnityEngine.Random.state;
        const string key = DeckArchive.CurrentKey;
        var memory = new Dictionary<string, string>();
        var archive = new DeckArchive(game.Database, game.copiesPerCard,
            k => memory.TryGetValue(k, out var bytes) ? bytes : null, (k, bytes) => memory[k] = bytes);
        var active = game.Database.ActiveCards;
        var saved = active.Take(15).SelectMany(c => new[] { c, c }).ToArray();
        var other = active.Reverse().Take(15).SelectMany(c => new[] { c, c }).ToArray();
        Check(archive.Save(0, other), "Cannot seed recovery deck");
        string backup = memory[key + ".recovery"] = memory[key];
        Check(archive.Save(1, saved), "Cannot seed selected deck");
        string primary = memory[key];
        int starts = 0;
        void Started() => starts++;
        void Unchanged(string expected) => Check(memory.Count == 2 && memory[key] == expected &&
            memory[key + ".recovery"] == backup, "Hero selection changed deck preferences");
        Button Find(string name) => ui.mainMenu.GetComponentsInChildren<Button>(true).Single(b => b.name == name);
        Task Press(string name) => Click(Find(name));
        void CheckLabels(string first, string second)
        {
            Check(Find("Player One Hero").GetComponent<TMP_Text>().text.Contains(first) &&
                Find("Player Two Hero").GetComponent<TMP_Text>().text.Contains(second), "Hero and power labels disagree");
        }

        async Task Warn()
        {
            await Click(ui.playButton);
            ui.Play(); // A duplicate dispatch on the warning frame cannot confirm a random deck.
            Check(menu.InputReady && ui.menuDeckLabel.isActiveAndEnabled &&
                ui.menuDeckLabel.text.Contains("Press Play again"), "Missing warning or premature random launch");
        }

        try
        {
            game.playerOneHero = HeroKind.Jaina;
            game.playerTwoHero = HeroKind.Garrosh;
            game.startingPlayer = StartingPlayerSelection.PlayerTwo;
            game.manualControlMode = true;
            game.MatchReset += Started;
            return await ui.VerifyWithDeckPreferences(memory, async reload =>
            {
                await MatchReadiness.MenuReady(ui);
                await Press("Choose Heroes");
                await Press("Player Two Hero");
                CheckLabels("Jaina (Fireblast)", "Jaina (Fireblast)");
                await Click(ui.playButton);
                Check(menu.TransitionPlaying, "Play did not start a menu transition");
                Check(!Find("Player One Hero").gameObject.activeInHierarchy, "Live input during launch");
                await MatchReadiness.ReturnToMenu(game);
                await Press("Choose Heroes");
                ui.ChooseDeck();
                Check(menu.InputReady && !ui.deckScreen.activeInHierarchy, "Collection interrupted hero selection");
                await Press("Player One Hero");
                CheckLabels("Garrosh (Armor Up)", "Garrosh (Armor Up)");
                await Press("Back From Heroes");
                await MatchReadiness.MenuReady(ui);
                Check(starts == 0, "Cancelled launch started a match");

                await Press("Choose Heroes");
                CheckLabels("Jaina (Fireblast)", "Garrosh (Armor Up)");
                await Press("Player One Hero");
                await Press("Player Two Hero");
                CheckLabels("Garrosh (Armor Up)", "Jaina (Fireblast)");
                Check(game.playerOneHero == HeroKind.Jaina && game.playerTwoHero == HeroKind.Garrosh,
                    "Selection overwrote configured defaults");
                await Click(ui.playButton);
                ui.Play();
                ui.ChooseDeck();
                Check(menu.TransitionPlaying && !ui.tableSurface.activeInHierarchy, "Missing launch boundary");
                Unchanged(primary);
                // Simulate a different selection becoming available while the doors move.
                memory[key] = backup;
                reload();
                Check(ui.SavedDeck.SequenceEqual(other), "Late selection fixture failed");
                await Opening(game, HeroKind.Garrosh, HeroKind.Jaina, saved);
                Unchanged(backup);
                Check(starts == 1 && game.IsOpponentTurn, "Competing clicks changed the launch count or starter");
                await MatchReadiness.ConfirmAndSettle(game);
                var enemy = game.opponentFaceView.Player;
                enemy.TakeDamage(enemy.Health + enemy.Armor);
                var manager = (GameManager)typeof(EffectTester)
                    .GetField("gameManager", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);
                manager.AfterGameAction();
                game.startingPlayer = StartingPlayerSelection.PlayerOne;
                await MatchReadiness.PlayAgain(game);
                await Opening(game, HeroKind.Garrosh, HeroKind.Jaina, saved);
                Check(starts == 2 && !game.IsOpponentTurn, "Rematch changed the starter or launch count");
                Unchanged(backup);
                await MatchReadiness.ReturnToMenu(game);

                memory[key] = "{damaged";
                reload();
                await MatchReadiness.ReturnToMenu(game);
                Check(!ui.HasCustomDeck && ui.DeckCount == 1, "Recovery deck activated automatically");
                await Press("Choose Heroes");
                await Warn();
                await Press("Player One Hero");
                await Warn();
                await Press("Back From Heroes");
                await Warn();
                await Click(ui.playButton);
                game.playerOneHero = HeroKind.Garrosh;
                game.playerTwoHero = HeroKind.Jaina;
                await Opening(game, HeroKind.Jaina, HeroKind.Garrosh, null);
                Check(starts == 3, "Random fallback did not start exactly once");
                Unchanged("{damaged");
                return "Hero labels and hit areas, Back, cancelled and competing launches, captured deck, both starters, rematch and random confirmation passed.";
            });
        }
        finally
        {
            game.MatchReset -= Started;
            game.playerOneHero = one;
            game.playerTwoHero = two;
            game.startingPlayer = starter;
            game.manualControlMode = manual;
            UnityEngine.Random.state = random;
        }
    }
}
