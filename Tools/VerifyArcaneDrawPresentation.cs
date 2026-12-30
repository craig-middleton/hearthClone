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
        var pair = Cast(game, hand, spell);
        var draw = display.drawPresentation;
        var flights = Field<IDictionary>(draw, "flights");
        var original = flights[pair[0]];
        Check(original != null && draw.ActiveCount == 1, "Expected only the first copy in flight");
        // Force the hand fan to rebuild while one card travels and the other waits.
        var oldView = View(display, pair[0]);
        hand.AddCardToHand(game.Database.BySourceId("CS2_168"));
        Field<GameManager>(game, "gameManager").AfterGameAction();
        Check(View(display, pair[0]) != oldView && flights[pair[0]] == original, "Rebuild restarted the flight");
        CheckSlot(display, pair[1], true);

        foreach (var card in pair)
        {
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
            if (!draw.opponent && card == pair[0])
                Check(game.endTurnButton.IsInteractable() && View(display, hand.Hand.Last()).CanDragForPresentation,
                    "Second draw locked unrelated input");
        }
        Check(!draw.IsBusy && draw.Stage == null, "Draw stage remained active");
    }

    public static async Task<string> Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        var starter = game.startingPlayer;
        bool manual = game.manualControlMode;
        var random = UnityEngine.Random.state;
        var effect = ScriptableObject.CreateInstance<DrawCardsEffect>();
        var spell = ScriptableObject.CreateInstance<CardData>();
        try
        {
            spell.cardName = "Arcane Intellect";
            spell.cardType = CardType.Spell;
            spell.manaCost = 3;
            spell.spellSchool = SpellSchool.Arcane;
            spell.targetRequirement = TargetRequirement.Self;
            spell.onPlayEffect = effect;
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
            return "Ordered friendly and concealed draws, refresh, input, AI immediate play and menu cleanup passed";
        }
        finally
        {
            if (game.frontEnd.tableSurface.activeInHierarchy) game.frontEnd.ShowMenu();
            game.startingPlayer = starter;
            game.manualControlMode = manual;
            UnityEngine.Random.state = random;
            Object.Destroy(spell);
            Object.Destroy(effect);
        }
    }
}
