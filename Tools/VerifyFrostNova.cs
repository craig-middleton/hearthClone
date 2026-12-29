using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

// Play mode. Keep this temporary definition out of the catalogue until the Mage spell release.
public static class VerifyFrostNova
{
    static void Check(bool ok, string reason)
    {
        if (!ok) throw new InvalidOperationException(reason);
    }

    static void Cast(CardData nova, bool second, params Minion[] enemies)
    {
        var board = new Board(new Player("One"), new Player("Two"));
        var caster = second ? board.PlayerTwo : board.PlayerOne;
        var other = board.GetOpponent(caster);
        var turns = new TurnManager(board);
        turns.StartGame(caster);
        var context = new GameContext(board);
        var ally = new Minion("Friendly", 2, 3, hasCharge: true);
        caster.BoardMinions.Add(ally);
        other.BoardMinions.AddRange(enemies);
        var living = enemies.Where(m => m != null && !m.IsDead).ToArray();
        var before = enemies.Where(m => m != null).Select(m => (body: m, hp: m.CurrentHealth, frozen: m.IsFrozen)).ToArray();
        var hand = new PlayerHand(caster, new List<CardData>());
        hand.AddCardToHand(nova);
        var copy = hand.Hand.Single();
        int resolved = 0, played = 0;
        hand.CardResolved += (card, target) =>
        {
            if (card == copy && target.TargetPlayer == caster && living.All(m => m.IsFrozen)) resolved++;
        };
        hand.CardPlayed += (card, hits) => { if (card == copy && hits == null) played++; };

        caster.CurrentMana = 2;
        Check(!hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context) && caster.CurrentMana == 2,
            "Cast without three mana");
        caster.CurrentMana = caster.MaxMana = 3;
        Check(hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context, new Target(other)) &&
            !hand.PlayCard(copy, context, new Target(ally)) && caster.CurrentMana == 3 && hand.Hand.Single() == copy &&
            before.All(x => x.body.IsFrozen == x.frozen) && resolved == 0 && played == 0, "Rejected cast mutated state");
        Check(hand.PlayCard(copy, context) && hand.Hand.Count == 0 && caster.CurrentMana == 0 && caster.MaxMana == 3 &&
            resolved == 1 && played == 1 && !board.IsResolvingAction, "Payment, default target or play events");
        Check(other.BoardMinions.SequenceEqual(enemies) && before.All(x => x.body.CurrentHealth == x.hp &&
            x.body.IsFrozen == (x.frozen || !x.body.IsDead)), "Enemy health, membership or Freeze");
        Check(ally.CanAttack && ally.CurrentHealth == 3 && !ally.IsFrozen && !caster.IsFrozen && !other.IsFrozen &&
            caster.Health == 30 && other.Health == 30, "Affected friendly minion or hero");

        // The missing entry tests the effect only. Normal turn processing requires real bodies.
        other.BoardMinions.Remove(null);
        board.RemoveDeadMinions();
        turns.EndTurn();
        var face = new Target(caster);
        Check(turns.CurrentPlayer == other && living.All(m => m.IsFrozen && !m.CanAttack &&
            !Combat.TryAttack(m, face, board, out _)), "Missed Freeze during the next owner turn");
        if (living.Length < 7)
        {
            var late = new Minion("Later summon", 1, 1, hasCharge: true);
            other.BoardMinions.Add(late);
            Check(Combat.TryAttack(late, face, board, out _), "Freeze leaked to a later summon");
        }
        turns.EndTurn();
        Check(living.All(m => !m.IsFrozen), "Freeze extended past the missed owner turn");
        turns.EndTurn();
        foreach (var m in living.Where(m => m.CurrentAttack > 0))
            Check(Combat.TryAttack(m, face, board, out _), "Attack still blocked after thaw");
    }

    static void Bot(CardData nova, CardData setup, int mana)
    {
        var opponent = new Player("Opponent");
        var bot = new Player("Bot");
        var board = new Board(opponent, bot);
        new TurnManager(board).StartGame(bot);
        bot.HasUsedHeroPowerThisTurn = true;
        bot.CurrentMana = bot.MaxMana = mana;
        var hand = new PlayerHand(bot, new List<CardData>());
        if (setup != null) hand.AddCardToHand(setup);
        hand.AddCardToHand(nova);
        var ai = new AIController(hand, new GameContext(board), board);
        if (setup == null || setup.cardType == CardType.Spell)
        {
            var original = hand.Hand.ToArray();
            ai.TakeTurn();
            Check(hand.Hand.SequenceEqual(original) && bot.CurrentMana == mana, "AI spent resources on an empty board");
            var frozen = new Minion("Frozen", 2, 2) { IsFrozen = true };
            var dead = new Minion("Dead", 2, 0);
            opponent.BoardMinions.AddRange(new[] { frozen, dead });
            ai.TakeTurn();
            Check(hand.Hand.SequenceEqual(original) && bot.CurrentMana == mana && !dead.IsFrozen,
                "AI spent resources with no fresh enemy");
        }
        var fresh = new Minion("Fresh", 3, 4);
        opponent.BoardMinions.Add(fresh);
        ai.TakeTurn();
        Check(fresh.IsFrozen && fresh.CurrentHealth == 4 && hand.Hand.Count == 0 && bot.CurrentMana == 0 &&
            bot.MaxMana == mana, "AI missed a useful Freeze or paid incorrectly");
        if (setup != null && setup.cardType == CardType.Minion)
            Check(bot.BoardMinions.Single().MinionName == setup.cardName, "Missing Mage Pupil");
    }

    public static string[] Main()
    {
        var game = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        var db = game.Database;
        var effect = AssetDatabase.LoadAssetAtPath<FreezeAllEffect>(
            "Assets/_Project/ScriptableObjects/Effects/Effect_FreezeAll1.asset");
        Check(effect != null && db.BySourceId("CS2_026") == null && db.ByDbfId(587) == null &&
            db.BySourceId("CS2_028").onPlayEffect is EnemyBoardFrostDamageEffect, "Spell release or Blizzard drift");
        var nova = ScriptableObject.CreateInstance<CardData>();
        try
        {
            nova.cardName = "Frost Nova";
            nova.cardType = CardType.Spell;
            nova.manaCost = 3;
            nova.spellSchool = SpellSchool.Frost;
            nova.visualShape = SpellVisualShape.BoardSweep;
            nova.targetRequirement = TargetRequirement.Self;
            nova.onPlayEffect = effect;
            foreach (bool second in new[] { false, true })
            {
                Cast(nova, second);
                Cast(nova, second, new Minion("Charge", 2, 3, hasCharge: true));
                Cast(nova, second, new Minion("Frozen", 2, 3) { IsFrozen = true });
                Cast(nova, second, null, new Minion("Dead", 1, 0), new Minion("Living", 2, 1));
                var full = Enumerable.Range(0, 7).Select(i => new Minion("Enemy " + i, i % 3, i + 1)).ToArray();
                full[1].Freeze();
                full[2].HasAttackedThisTurn = true;
                Cast(nova, second, full);
            }
            Bot(nova, null, 3);
            Bot(nova, game.coinCard, 2);
            Bot(nova, db.ByDeckId("8ecf0c9dbe0d4c8f96a7be302e8245a3"), 4);
            return new[] { "Both seats passed ten Freeze-only casts, payment, thaw and attack checks",
                "AI retained redundant casts and used fresh targets at three mana, with the Coin and after Mage Pupil" };
        }
        finally { UnityEngine.Object.Destroy(nova); }
    }
}
