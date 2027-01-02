using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEngine;
using Object = UnityEngine.Object;

// Isolated Play mode only. Use real match event bindings and replace the hands after mulligan.
public static class VerifyArcaneDrawPresentation
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    static T Field<T>(object instance, string name) => (T)instance.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(instance);

    static CardView View(HandDisplay display, CardInstance card) =>
        display.handPanel.GetComponentsInChildren<CardView>().Single(view => view.Card == card);

    static bool InOrder(HandDisplay display, params CardInstance[] visible)
    {
        var fan = display.handPanel.GetComponent<HandFanLayout>();
        float width = Mathf.Min(fan.maxTotalWidth, fan.perCardStep * visible.Length);
        for (int i = 0; i < visible.Length; i++)
        {
            float x = width * (i / (visible.Length - 1f) - .5f);
            var rect = (RectTransform)View(display, visible[i]).transform;
            if (Mathf.Abs(rect.anchoredPosition.x - x) > .5f) return false;
        }
        return true;
    }

    static void CheckSlot(HandDisplay display, CardInstance card, bool hidden)
    {
        var view = View(display, card);
        var group = view.GetComponent<CanvasGroup>();
        if (hidden)
            Check(group != null && group.alpha == 0 && !group.blocksRaycasts && !group.interactable, "Draw slot leaked input or art");
        else
            Check(group == null || group.alpha == 1 && group.blocksRaycasts && group.interactable, "Draw slot was not restored");
        Check(view.nativeFace.minionFace.activeSelf != display.drawPresentation.opponent, "Hand revealed the wrong face");
    }

    static CardInstance[] Cast(EffectTester game, PlayerHand hand, CardData spell, bool spendFirst = false)
    {
        var yeti = game.Database.BySourceId("CS2_182");
        var pair = new[] { new CardInstance(spendFirst ? game.Database.BySourceId("CS2_168") : yeti), new CardInstance(yeti) };
        hand.Hand.Clear();
        hand.AddCardToHand(spell);
        hand.Deck.Clear();
        hand.Deck.AddRange(pair);
        hand.CorePlayer.CurrentMana = hand.CorePlayer.MaxMana = spendFirst ? 4 : 3;
        if (game.IsOpponentTurn)
            Field<AIController>(game, "aiController").TakeTurn();
        else
            Check(hand.PlayCard(hand.Hand.Single(), Field<GameContext>(game, "context")), "Friendly cast rejected");
        Field<GameManager>(game, "gameManager").AfterGameAction();
        Check(hand.Hand.SequenceEqual(pair.Skip(spendFirst ? 1 : 0)) && hand.Deck.Count == 0, "Unexpected drawn copies");
        return pair;
    }

    static async Task Pair(EffectTester game, HandDisplay display, PlayerHand hand, CardData spell)
    {
        var witness = new Minion("Hand arrival check", 0, 2);
        if (!display.drawPresentation.opponent) hand.CorePlayer.BoardMinions.Add(witness);
        var pair = Cast(game, hand, spell);
        var draw = display.drawPresentation;
        var flights = Field<IDictionary>(draw, "flights");
        var stage = draw.Stage;
        var original = flights[pair[0]];
        Check(original != null && draw.ActiveCount == 1, "Expected only the first copy in flight");
        // Same print, different instances. An unrelated hand change must keep
        // both bindings, even while only the first copy has a moving visual.
        var manager = Field<GameManager>(game, "gameManager");
        var active = View(display, pair[0]);
        var waiting = View(display, pair[1]);
        void RefreshAndCheck()
        {
            manager.AfterGameAction();
            Check(View(display, pair[0]) == active && View(display, pair[1]) == waiting &&
                flights[pair[0]] == original, "Compatible refresh replaced a draw or restarted its flight");
            foreach (var copy in pair) CheckSlot(display, copy, true);
        }
        await Awaitable.NextFrameAsync();
        hand.AddCardToHand(game.Database.BySourceId("CS2_168"));
        var extra = hand.Hand.Last();
        hand.AddCardToHand(extra.Data);
        RefreshAndCheck();
        var survivor = View(display, extra);
        hand.Hand.RemoveAt(hand.Hand.Count - 1);
        RefreshAndCheck();
        Check(View(display, extra) == survivor, "Removing an identical copy replaced the survivor");

        // A disabled destination really does need replacement. Both hidden
        // slots must rebind without restarting or revealing either copy.
        active.gameObject.SetActive(false);
        manager.AfterGameAction();
        Check(View(display, pair[0]) != active && flights[pair[0]] == original,
            "Unavailable destination was reused or its flight restarted");
        CheckSlot(display, pair[0], true);
        CheckSlot(display, pair[1], true);

        survivor = View(display, extra);
        var beforeLanding = game.boardDisplay.GetViewTransform(witness);
        foreach (var card in pair)
        {
            Check(stage != null && draw.Stage == stage, "Consecutive draws replaced their projection stage");
            var current = flights[card];
            Check(draw.ActiveCount == 1 && current != null && Field<CardView>(current, "target") == View(display, card),
                "Wrong draw order or stale hand target");
            CheckSlot(display, card, true);
            var front = Field<GameObject>(current, "front");
            var back = Field<GameObject>(current, "back");
            bool revealed = false;
            double deadline = Time.realtimeSinceStartupAsDouble + 10;
            while (flights.Contains(card))
            {
                Check(draw.ActiveCount == 1 && flights[card] == current, "Overlapping or restarted draw");
                Check(Time.realtimeSinceStartupAsDouble < deadline, "Draw never landed");
                if (draw.opponent) Check(!front.activeSelf && back.activeSelf, "Opponent draw exposed a face");
                else if (front.activeSelf) revealed = true;
                await Awaitable.NextFrameAsync();
            }
            Check(draw.opponent || revealed, "Friendly draw never showed its face");
            CheckSlot(display, card, false);
            if (card == pair[0])
            {
                CheckSlot(display, pair[1], true);
                if (!draw.opponent)
                {
                    Check(InOrder(display, pair[0], extra), "Waiting draw left a gap at the first landing");
                    Check(game.endTurnButton.IsInteractable() && survivor.CanDragForPresentation,
                        "Second draw locked unrelated input");
                }
            }
        }
        Check(!draw.IsBusy && draw.Stage == null, "Draw stage remained active");
        double settleBy = Time.realtimeSinceStartupAsDouble + 2;
        while (!InOrder(display, pair[0], pair[1], extra))
        {
            Check(Time.realtimeSinceStartupAsDouble < settleBy, "Draws did not settle into model order");
            await Awaitable.NextFrameAsync();
        }
        Check(View(display, extra) == survivor, "Landing replaced the unrelated card");
        if (!draw.opponent)
        {
            Check(beforeLanding != null && game.boardDisplay.GetViewTransform(witness) == beforeLanding,
                "Completing a draw replaced an unrelated minion");
            hand.CorePlayer.BoardMinions.Remove(witness);
        }
    }

    public static async Task<string> Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        var starter = game.startingPlayer;
        bool manual = game.manualControlMode;
        var random = UnityEngine.Random.state;
        var spell = game.Database.BySourceId("CS2_023");
        Check(spell != null && game.Database.IsActive(spell), "Missing active CS2_023");
        try
        {
            game.manualControlMode = false;
            game.startingPlayer = StartingPlayerSelection.PlayerOne;
            await MatchReadiness.Begin(game);
            await Pair(game, game.handDisplay, Field<PlayerHand>(game, "playerOneHand"), spell);

            // Switch owners without an automatic turn draw so only the two spell draws are queued.
            Field<TurnManager>(game, "turnManager").EndTurn();
            var bot = Field<PlayerHand>(game, "playerTwoHand");
            await Pair(game, game.opponentHandDisplay, bot, spell);
            var pair = Cast(game, bot, spell, spendFirst: true);
            var draw = game.opponentHandDisplay.drawPresentation;
            Check(draw.ActiveCount == 1 && Field<IDictionary>(draw, "flights").Contains(pair[1]) &&
                game.opponentHandDisplay.handPanel.GetComponentsInChildren<CardView>().Single().Card == pair[1],
                "AI spent the first draw before refresh but its view survived");
            await MatchReadiness.ReturnToMenu(game);
            Check(!draw.IsBusy && draw.Stage == null, "Menu failed to cancel an opponent draw");
            return "Friendly and concealed draw order, retained copies, rebind, progressive spacing, input, AI immediate play and cleanup passed";
        }
        finally
        {
            if (game.frontEnd.tableSurface.activeInHierarchy) game.frontEnd.ShowMenu();
            game.startingPlayer = starter;
            game.manualControlMode = manual;
            UnityEngine.Random.state = random;
        }
    }
}
