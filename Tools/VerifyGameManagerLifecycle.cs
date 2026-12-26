using System;
using System.Collections.Generic;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEngine;

// Isolated rule/view-boundary fixture; does not modify the active scene or match.
public static class VerifyGameManagerLifecycle
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void Verify(bool simultaneous)
    {
        var one = new Player("Lifecycle One");
        var two = new Player("Lifecycle Two");
        var board = new Board(one, two);
        var context = new GameContext(board);
        var turns = new TurnManager(board);
        turns.StartGame();
        one.CurrentMana = 10;
        var handOne = new PlayerHand(one, new List<CardData>());
        var handTwo = new PlayerHand(two, new List<CardData>());
        var combat = new CombatInputController(board, turns, one, two,
            () => false, () => true, () => true, null, null);
        var attacker = new Minion("Selected lifecycle attacker", 2, 2);
        attacker.ResetForNewTurn();
        one.BoardMinions.Add(attacker);
        combat.OnMinionClicked(attacker, one);
        Check(combat.SelectedAttacker == attacker, "Fixture attacker was not selected");

        int refreshes = 0;
        GameManager manager = null;
        manager = new GameManager(board, turns, one, two, handOne, handTwo,
            new AIController(handTwo, context, board), combat, null, null,
            () => true, () => true,
            () =>
            {
                refreshes++;
                Check(manager.GameOver, "HUD refreshed before the lethal result was committed");
                Check(!manager.CanUseHeroPower(one), "Lethal result still exposes a ready power");
                Check(!one.BoardMinions.Contains(attacker), "HUD refreshed before dead minions were removed");
                Check(combat.SelectedAttacker == null, "HUD refreshed with a dead attacker selected");
            });

        // Player One remains alive/affordable in the win case: power eligibility must
        // become false because the match ended, rather than because its owner died.
        attacker.CurrentHealth = 0;
        two.Health = 0;
        if (simultaneous) one.Health = 0;
        Check(!manager.CanUseHeroPower(one) && !manager.TryUseHeroPower(one, new Target(one)),
            "Lethal left a power usable before result processing");
        manager.OnEndTurnClicked();
        Check(turns.TurnNumber == 1 && two.FatigueDamage == 0 && refreshes == 0,
            "End Turn drew or refreshed after lethal");
        manager.AfterGameAction();
        Check(manager.GameOver && refreshes == 1, "Lethal action did not refresh exactly once");
        // A late health change must not reopen a result or allow another draw.
        one.Health = two.Health = 30;
        turns.EndTurn();
        manager.BeginFirstTurn();
        Check(manager.GameOver && !board.CanAct(one) && !board.TryCommitResult() &&
            turns.CurrentPlayer == one && turns.TurnNumber == 1 && one.FatigueDamage == 0,
            "A committed result was reopened");
    }

    static void VerifyTurnOwnership()
    {
        var one = new Player("Mage") { MaxMana = 3 };
        var two = new Player("Warrior") { CurrentMana = 4, MaxMana = 3 };
        var board = new Board(one, two);
        var turns = new TurnManager(board);
        turns.EndTurn();
        Check(turns.CurrentPlayer == null && one.MaxMana == 3, "A turn began before StartGame");
        turns.StartGame(one);
        bool rejected = false;
        try { new TurnManager(board).StartGame(two); }
        catch (InvalidOperationException) { rejected = true; }
        Check(rejected && board.CanAct(one) && !board.CanAct(two) && two.MaxMana == 3,
            "A second manager claimed the same board");

        var first = new PlayerHand(one, new List<CardData>());
        var second = new PlayerHand(two, new List<CardData>());
        var ai = new AIController(second, new GameContext(board), board);
        var combat = new CombatInputController(board, turns, one, two,
            () => board.GameOver, () => true, () => true, null, null);
        int powers = 0, refreshes = 0;
        var manager = new GameManager(board, turns, one, two, first, second, ai, combat,
            null, null, () => true, () => true, () => refreshes++);
        manager.HeroPowerUsed += (_, _, _) => powers++;
        var target = new Target(two);
        Check(!manager.TryUseHeroPower(two, target) && !manager.TryUseHeroPower(two, target, true) &&
            powers == 0 && refreshes == 0 && two.CurrentMana == 4 && two.Armor == 0,
            "Manual or AI power bypassed turn ownership");
        Check(manager.TryUseHeroPower(one, target) && powers == 1 && refreshes == 1 && two.Health == 29,
            "Legal Fireblast did not resolve once");
        manager.OnEndTurnClicked();
        Check(turns.CurrentPlayer == two && manager.TryUseHeroPower(two, target) &&
            !manager.TryUseHeroPower(two, target) && two.CurrentMana == 2 && two.Armor == 2 &&
            powers == 2 && refreshes == 3, "Manual Player Two power or event count changed");
    }

    static void VerifyAIStopsAtLethal(bool interrupt = false)
    {
        var damage = ScriptableObject.CreateInstance<DealDamageEffect>();
        var lethal = ScriptableObject.CreateInstance<CardData>();
        try
        {
            damage.damageAmount = 1;
            lethal.cardName = "Disposable lethal";
            lethal.cardType = CardType.Spell;
            lethal.targetRequirement = TargetRequirement.Any;
            lethal.onPlayEffect = damage;
            var one = new Player("Lifecycle victim", 1);
            var two = new Player("Lifecycle AI") { MaxMana = 3 };
            var board = new Board(one, two);
            var turns = new TurnManager(board);
            turns.StartGame();
            var handOne = new PlayerHand(one, new List<CardData>());
            var handTwo = new PlayerHand(two, new List<CardData> { lethal });
            if (interrupt)
                handTwo.CardPlayed += (_, _) => throw new InvalidOperationException("Injected lethal listener failure");
            var combat = new CombatInputController(board, turns, one, two,
                () => false, () => true, () => false, null, null);
            var manager = new GameManager(board, turns, one, two, handOne, handTwo,
                new AIController(handTwo, new GameContext(board), board), combat, null, null,
                () => true, () => false, null);
            int powers = 0;
            manager.HeroPowerUsed += (_, __, ___) => powers++;
            manager.OnEndTurnClicked();
            Check(manager.GameOver && one.Health == 0 && !board.TryCommitResult(), "AI lethal result was not committed once");
            Check(powers == 0 && two.Armor == 0 && !two.HasUsedHeroPowerThisTurn && two.CurrentMana == 4,
                "AI used Armor Up or spent its mana after ending the match");
            Check(!manager.OpponentTurnPendingCompletion && !manager.TryCompleteOpponentTurn() &&
                turns.CurrentPlayer == two && turns.TurnNumber == 2, "AI lethal left a pending or extra turn");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(lethal);
            UnityEngine.Object.DestroyImmediate(damage);
        }
    }

    static void VerifyInterruptedSweep(CardData spell, bool second, bool ai)
    {
        var one = new Player("One");
        var two = new Player("Two");
        var board = new Board(one, two);
        var context = new GameContext(board);
        var turns = new TurnManager(board);
        var caster = second ? two : one;
        var enemy = board.GetOpponent(caster);
        var attacker = new Minion("Ready", 2, 2);
        var taunt = new Minion("Last Taunt", 1, 1, true);
        caster.BoardMinions.Add(attacker);
        enemy.BoardMinions.Add(taunt);
        caster.MaxMana = 1;
        turns.StartGame(caster);

        var first = new PlayerHand(one, new List<CardData> { spell });
        var other = new PlayerHand(two, new List<CardData> { spell });
        var hand = second ? other : first;
        hand.AddCardToHand(spell);
        var copy = hand.Hand[0];
        var spare = hand.Deck[0];
        var combat = new CombatInputController(board, turns, one, two,
            () => board.GameOver, () => true, () => !ai, null, null);
        var manager = new GameManager(board, turns, one, two, first, other,
            new AIController(other, context, board), combat, null, null, () => true, () => !ai, null);

        // Assert outside the listeners. PlayCard deliberately isolates their exceptions.
        string order = "";
        hand.CardResolved += (_, _) =>
        {
            order += "R";
            throw new InvalidOperationException("Injected CardResolved listener failure");
        };
        hand.CardResolved += (card, target) =>
        {
            if (card == copy && target.TargetPlayer == caster && taunt.IsDead) order += "r";
        };
        hand.CardPlayed += (_, _) =>
        {
            order += "P";
            throw new InvalidOperationException("Injected CardPlayed listener failure");
        };
        hand.CardPlayed += (card, hits) =>
        {
            if (card == copy && hits.Count == 1 && hits[0] == taunt && board.GetOwnerOf(taunt) == enemy) order += "p";
        };

        manager.BeginFirstTurn(); // Draw the duplicate and run the whole turn for AI.
        if (!ai)
        {
            Check(hand.PlayCard(copy, context), "Interrupted cast reported failure");
            manager.AfterGameAction();
            Check(Combat.TryAttack(attacker, new Target(enemy), board, out var reason), reason);
        }
        Check(order == "RrPp", "Lost or repeated pre-sweep observers: " + order);
        Check(caster.CurrentMana == 0 && hand.Hand.Count == 1 && hand.Hand[0] == spare &&
            taunt.CurrentHealth == 0, "Wrong payment, copy or damage after listener failure");
        Check(board.GetOwnerOf(taunt) == null && enemy.Health == 28, "Sweep failed to unblock the next attack");
        Check(!manager.OpponentTurnPendingCompletion && turns.CurrentPlayer == (ai ? enemy : caster) &&
            turns.TurnNumber == (ai ? 2 : 1), "Interrupted cast lost or repeated the handoff");
    }

    // Opt in separately from Main because this check deliberately logs seven exceptions.
    public static string InterruptedCleanup()
    {
        var spell = ScriptableObject.CreateInstance<CardData>();
        var damage = ScriptableObject.CreateInstance<EnemyBoardDamageEffect>();
        try
        {
            spell.cardName = "Disposable sweep";
            spell.cardType = CardType.Spell;
            spell.manaCost = 2;
            spell.onPlayEffect = damage;
            VerifyInterruptedSweep(spell, second: false, ai: false);
            VerifyInterruptedSweep(spell, second: true, ai: false);
            VerifyInterruptedSweep(spell, second: true, ai: true);
            VerifyAIStopsAtLethal(interrupt: true);
            return "Both manual seats and AI retained lethal capture, payment, cleanup, follow-up attack and final result.";
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(damage);
            UnityEngine.Object.DestroyImmediate(spell);
        }
    }

    public static string Main()
    {
        VerifyTurnOwnership();
        Verify(false);
        Verify(true);
        VerifyAIStopsAtLethal();
        return "Single turn owner, manual powers and event counts, terminal win/draw, cleanup before HUD refresh and AI lethal without a power or extra turn passed.";
    }
}
