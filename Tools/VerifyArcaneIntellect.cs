using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEngine;

// Play mode. Only temporary hands and a temporary spell until the joint Mage release.
public static class VerifyArcaneIntellect
{
    static void Check(bool ok, string reason)
    {
        if (!ok) throw new InvalidOperationException(reason);
    }

    static void Cast(CardData spell, CardData filler, bool second, int handSize, int deckSize, int kept,
        (int hp, int armor, int fatigue) start, (int hp, int armor, int fatigue) end, bool interrupt = false)
    {
        var board = new Board(new Player("One"), new Player("Two"));
        var caster = second ? board.PlayerTwo : board.PlayerOne;
        var other = board.GetOpponent(caster);
        var turns = new TurnManager(board);
        turns.StartGame(caster);
        var context = new GameContext(board);
        (caster.Health, caster.Armor, caster.FatigueDamage) = start;
        var label = $"{caster.PlayerName}, hand {handSize}, deck {deckSize}, start {start}";
        // Identical definitions must still move the exact top copies, in order.
        var hand = new PlayerHand(caster, Enumerable.Repeat(filler, deckSize).ToList());
        for (int i = 1; i < handSize; i++) hand.AddCardToHand(filler);
        var prior = hand.Hand.ToArray();
        var deck = hand.Deck.ToArray();
        hand.AddCardToHand(spell);
        var copy = hand.Hand.Last();
        var original = hand.Hand.ToArray();
        var expected = prior.Concat(deck.Take(kept)).ToArray();
        bool FinalState() => hand.Hand.SequenceEqual(expected) && hand.Deck.SequenceEqual(deck.Skip(2)) &&
            (caster.Health, caster.Armor, caster.FatigueDamage) == end && caster.CurrentMana == 0;

        // Check outside the callbacks because observer exceptions are isolated by the hand.
        int draws = 0, resolved = 0, played = 0, injected = 0;
        bool valid = true;
        if (interrupt)
            hand.CardDrawn += (_, _) =>
            {
                if (++injected == 1) throw new InvalidOperationException("Injected first CardDrawn listener failure");
            };
        hand.CardDrawn += (card, remaining) =>
        {
            int i = draws++;
            valid &= board.IsResolvingAction && caster.CurrentMana == 0 && resolved == 0 && played == 0 &&
                i < kept && card == deck[i] && remaining == deckSize - i - 1 && remaining == hand.Deck.Count &&
                hand.Hand.SequenceEqual(expected.Take(prior.Length + draws)) && hand.Deck.SequenceEqual(deck.Skip(draws));
            // The drawn Coin is affordable, so only the action boundary prevents a nested cast.
            valid &= !hand.PlayCard(card, context);
            turns.EndTurn();
            valid &= turns.CurrentPlayer == caster;
        };
        hand.CardResolved += (card, target) =>
        {
            resolved++;
            valid &= board.IsResolvingAction && card == copy && target.TargetPlayer == caster &&
                draws == kept && played == 0 && FinalState() && !board.TryCommitResult();
        };
        hand.CardPlayed += (card, hits) =>
        {
            played++;
            valid &= board.IsResolvingAction && resolved == 1 && card == copy && hits == null && FinalState();
        };

        caster.CurrentMana = 2;
        Check(!hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context) && caster.CurrentMana == 2,
            "Underpaid cast " + label);
        caster.CurrentMana = caster.MaxMana = 3;
        Check(hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context, new Target(other)) &&
            hand.Hand.SequenceEqual(original) && hand.Deck.SequenceEqual(deck) && caster.CurrentMana == 3 &&
            (caster.Health, caster.Armor, caster.FatigueDamage) == start && draws + resolved + played == 0,
            "Rejected cast mutated state " + label);
        Check(hand.PlayCard(copy, context) && FinalState() && valid && draws == kept && resolved == 1 && played == 1 &&
            injected == (interrupt ? kept : 0) && !board.IsResolvingAction && caster.MaxMana == 3 &&
            other.Health == 30 && other.FatigueDamage == 0, "Draw order, notifications or state " + label);
        bool lethal = end.hp <= 0;
        Check(board.GameOver == lethal && board.CanAct(caster) == !lethal &&
            board.TryCommitResult() == lethal && !board.TryCommitResult(), "Result boundary " + label);
    }

    static string[] Run(bool interrupt)
    {
        var game = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(game.Database.BySourceId("CS2_023") == null && game.Database.ByDbfId(555) == null,
            "Arcane Intellect entered the catalogue early");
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
            var normal = (30, 0, 0);
            foreach (bool second in new[] { false, true })
            {
                Cast(spell, game.coinCard, second, 5, 3, 2, normal, normal, interrupt);
                if (interrupt) continue;
                Cast(spell, game.coinCard, second, 9, 2, 2, normal, normal);
                Cast(spell, game.coinCard, second, 10, 3, 1, normal, normal);
                Cast(spell, game.coinCard, second, 10, 1, 1, normal, (29, 0, 1));
                Cast(spell, game.coinCard, second, 1, 1, 1, (1, 0, 0), (0, 0, 1));
                Cast(spell, game.coinCard, second, 1, 0, 0, normal, (27, 0, 2));
                Cast(spell, game.coinCard, second, 1, 0, 0, (30, 4, 2), (27, 0, 4));
                Cast(spell, game.coinCard, second, 1, 0, 0, (1, 0, 0), (0, 0, 1));
                Cast(spell, game.coinCard, second, 1, 0, 0, (2, 1, 0), (0, 0, 2));
            }
            return new[] { interrupt
                ? "Both seats completed both draws and later observers after a first-draw exception"
                : "Both seats passed payment, ordered copies, burn, fatigue, armour, lethal cutoff and single-action checks" };
        }
        finally
        {
            UnityEngine.Object.Destroy(spell);
            UnityEngine.Object.Destroy(effect);
        }
    }

    public static string[] Main() => Run(false);

    // Run separately. Exactly two intentional exception logs, one per seat.
    public static string[] Interrupted() => Run(true);
}
