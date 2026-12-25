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

    static void VerifyAIStopsAtLethal()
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
            var combat = new CombatInputController(board, turns, one, two,
                () => false, () => true, () => false, null, null);
            var manager = new GameManager(board, turns, one, two, handOne, handTwo,
                new AIController(handTwo, new GameContext(board), board), combat, null, null,
                () => true, () => false, null);
            int powers = 0;
            manager.HeroPowerUsed += (_, __, ___) => powers++;
            manager.OnEndTurnClicked();
            Check(manager.GameOver && one.Health <= 0, "AI lethal did not end the match");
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

    public static string Main()
    {
        VerifyTurnOwnership();
        Verify(false);
        Verify(true);
        VerifyAIStopsAtLethal();
        return "Single turn owner, manual powers and event counts, terminal win/draw, cleanup before HUD refresh and AI lethal without a power or extra turn passed.";
    }
}
