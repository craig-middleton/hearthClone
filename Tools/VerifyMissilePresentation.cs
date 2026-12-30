using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEngine;
using Object = UnityEngine.Object;

// Isolated Play mode. Exercise the real scene observers with disposable hands after the opening.
public static class VerifyMissilePresentation
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    static T Field<T>(EffectTester game, string name) => (T)typeof(EffectTester)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);

    static async Task<NativeMinionPresentation> Cast(EffectTester game, CardData spell)
    {
        var hand = Field<PlayerHand>(game, "playerOneHand");
        var manager = Field<GameManager>(game, "gameManager");
        var enemy = game.opponentFaceView.Player;
        int health = enemy.Health;
        var pupil = game.Database.ByDeckId("8ecf0c9dbe0d4c8f96a7be302e8245a3");
        var body = new Minion(pupil.cardName, pupil.attack, pupil.health, artwork: pupil.artwork);
        enemy.BoardMinions.Add(body);
        manager.AfterGameAction();
        await Awaitable.NextFrameAsync();
        var source = game.opponentBoardDisplay.GetViewTransform(body).GetComponent<NativeMinionPresentation>();
        hand.Hand.Clear();
        hand.AddCardToHand(spell);
        // Hit the only minion twice, then the hero. Refresh immediately after payment.
        var context = new GameContext(Field<Board>(game, "board"), count => count - 1);
        Check(hand.PlayCard(hand.Hand.Single(), context), "Missile cast rejected");
        manager.AfterGameAction();
        Check(body.CurrentHealth == 0 && enemy.BoardMinions.Count == 0 && enemy.Health == health - 1 &&
            game.battleEffects.IsBusy && !game.endTurnButton.interactable, "Wrong damage, cleanup or input lock");
        var snapshot = game.battleEffects.overlay.GetComponentsInChildren<NativeMinionPresentation>(true)
            .Single(view => view.name == "CombatSnapshot");
        Check(snapshot.stage != null && snapshot.stage != source.stage, "Lethal snapshot shares its source stage");
        return snapshot;
    }

    static async Task Watch(EffectTester game, NativeMinionPresentation snapshot = null)
    {
        var battle = game.battleEffects;
        var splats = battle.originalDamageSplats;
        int before = splats.PlayedCount;
        bool ai = game.IsOpponentTurn;
        var projectiles = new HashSet<Transform>();
        double until = Time.realtimeSinceStartupAsDouble + 20;
        while (battle.IsBusy)
        {
            Check(Time.realtimeSinceStartupAsDouble < until, "Missile queue stalled");
            Check(game.IsOpponentTurn == ai && !game.endTurnButton.interactable, "Turn released mid-cast");
            int impacts = splats.PlayedCount - before;
            if (!ai && impacts < 2)
                Check(snapshot != null && snapshot.stage != null && snapshot.stage.gameObject.activeInHierarchy,
                    "Repeated target disappeared before its lethal hit");
            foreach (Transform child in battle.overlay)
            {
                if (child.name != "NativeSpellProjectile") continue;
                projectiles.Add(child);
                if (!ai && impacts == 2) Check(snapshot == null, "Dead minion survived into the hero missile");
            }
            await Awaitable.NextFrameAsync();
        }
        var hits = splats.RecentSplats.Skip(before).ToArray();
        Check(projectiles.Count == 3 && hits.All(hit => hit.SignedDamage == 1) &&
            hits.Select(hit => hit.Hero).SequenceEqual(new[] { ai, ai, true }),
            "Extra projectile, duplicate damage indicator or incorrect impact order");
        Check(snapshot == null, "Missile snapshot leaked");
    }

    public static async Task<string> Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        var starter = game.startingPlayer;
        bool manual = game.manualControlMode;
        var spell = ScriptableObject.CreateInstance<CardData>();
        var effect = ScriptableObject.CreateInstance<RandomMissileEffect>();
        try
        {
            spell.cardName = "Arcane Missiles";
            spell.manaCost = 1;
            spell.cardType = CardType.Spell;
            spell.spellSchool = SpellSchool.Arcane;
            spell.targetRequirement = TargetRequirement.Self;
            spell.onPlayEffect = effect;
            game.startingPlayer = StartingPlayerSelection.PlayerOne;
            game.manualControlMode = false;
            await MatchReadiness.Begin(game);
            var one = game.faceView.Player;
            var two = game.opponentFaceView.Player;
            var snapshot = await Cast(game, spell);
            await Watch(game, snapshot);
            await MatchReadiness.EndTurnReady(game);
            Check(one.Health == 30 && two.Health == 29, "Friendly playback applied damage twice");

            // Give the AI no other cards and no enemy minions. It must hold the turn for all three hits.
            var bot = Field<PlayerHand>(game, "playerTwoHand");
            bot.Hand.Clear();
            bot.Deck.Insert(0, new CardInstance(spell));
            game.endTurnButton.onClick.Invoke();
            Check(game.IsOpponentTurn && game.battleEffects.IsBusy && one.Health == 27, "Missing AI cast or handoff lock");
            await Watch(game);
            await MatchReadiness.EndTurnReady(game);
            Check(!game.IsOpponentTurn && game.TimedTurnNumber == 3 && one.Health == 27 && two.Health == 29,
                "AI handoff or damage repeated");

            snapshot = await Cast(game, spell);
            var stage = snapshot.stage;
            await MatchReadiness.ReturnToMenu(game);
            await Awaitable.NextFrameAsync();
            Check(snapshot == null && stage == null && !game.battleEffects.IsBusy &&
                game.battleEffects.originalDamageSplats.ActiveCount == 0, "Menu retained an interrupted missile cast");
            return "Three ordered impacts, one lethal snapshot, AI handoff, input and interrupted cast cleanup passed";
        }
        finally
        {
            if (game.frontEnd.tableSurface.activeInHierarchy) game.frontEnd.ShowMenu();
            game.startingPlayer = starter;
            game.manualControlMode = manual;
            Object.Destroy(spell);
            Object.Destroy(effect);
        }
    }
}
