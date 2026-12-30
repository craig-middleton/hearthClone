using System.Collections.Generic;
using UnityEngine;
using HearthstoneClone.Core;
using HearthstoneClone.Cards;
using HearthstoneClone.Effects;

namespace HearthstoneClone.AI
{
    public class AIController
    {
        public event System.Action<Minion,Target> AttackResolved;
        private readonly PlayerHand aiHand;
        private readonly GameContext context;
        private readonly Board board;

        public AIController(PlayerHand aiHand, GameContext context, Board board)
        {
            this.aiHand = aiHand;
            this.context = context;
            this.board = board;
        }

        public void PerformMulligan(int mulliganThreshold = 4)
        {
            var handSnapshot = new List<CardInstance>(aiHand.Hand);
            var toMulligan = new List<CardInstance>();

            foreach (var card in handSnapshot)
            {
                if (card == null) continue;

                if (card.Data.manaCost >= mulliganThreshold)
                {
                    toMulligan.Add(card);
                }
            }

            aiHand.MulliganCards(toMulligan);

            Debug.Log($"{aiHand.CorePlayer.PlayerName} (AI) completed mulligan.");
        }

        public void TakeTurn()
        {
            Player aiPlayer = aiHand.CorePlayer;
            // Reject before choosing targets or sweeping either player's board.
            if (board == null || context?.Board != board || !board.CanAct(aiPlayer)) return;
            Player opponent = board.GetOpponent(aiPlayer);

            Debug.Log($"--- {aiPlayer.PlayerName} (AI) is taking its turn ---");

            bool playedSomething = true;
            while (playedSomething && board.CanAct(aiPlayer))
            {
                playedSomething = false;

                // A winning spell must be considered before an earlier hand entry can
                // consume its mana. This is a local policy, not original client AI logic.
                var candidates = aiHand.Hand.FindAll(card => IsHeroLethal(card, aiPlayer, opponent));
                candidates.AddRange(aiHand.Hand.FindAll(card => !IsHeroLethal(card, aiPlayer, opponent)));
                foreach (var card in candidates)
                {
                    if (!aiHand.HasLegalPlay(card, context)) continue;

                    Target target = null;
                    if (card.Data.onPlayEffect != null)
                    {
                        target = SelectEffectTarget(card.Data, aiPlayer, opponent);
                        if (target == null && CardTargeting.RequiresChosenTarget(card.Data))
                            continue;
                        if (!UsefulEffect(card.Data, target, aiPlayer, opponent)) continue;
                        if (card.Data.onPlayEffect is IAreaDamageEffect area &&
                            area.GetAffectedMinions(context, target, aiPlayer).Count == 0)
                            continue;
                    }

                    if (aiHand.PlayCard(card, context, target))
                    {
                        // Resolve each action's deaths before choosing the next card.
                        // Corpses must not occupy board slots or remain target candidates.
                        board.RemoveDeadMinions();
                        playedSomething = true;
                        break;
                    }
                }
            }

            board.RemoveDeadMinions();

            if (board.CanAct(aiPlayer))
                AttackPhase(aiPlayer, opponent);

            Debug.Log($"--- {aiPlayer.PlayerName} (AI) ends its turn ---");
        }

        // Picks a Target for a card's onPlayEffect by TargetRequirement. Mirrors
        // CardDragResolver.ResolveCardDrag's per-TargetRequirement switch (Constraint 26) -
        // that one decides whether a human's drop is a *valid* target, this one decides which
        // *valid* target the AI prefers. Any new TargetRequirement case needs to be added to
        // both places.
        private Target SelectEffectTarget(CardData cardData, Player aiPlayer, Player opponent)
        {
            // None/Self: no chosen target - the shared default (the caster), identical to what
            // CardDragResolver gives a human for the same card.
            if (!CardTargeting.RequiresChosenTarget(cardData))
            {
                return CardTargeting.DefaultTarget(cardData, aiPlayer);
            }
            else if (cardData.targetRequirement == TargetRequirement.AnyMinion)
            {
                if (cardData.onPlayEffect is IAreaDamageEffect area)
                {
                    Minion best = null; float bestValue = float.NegativeInfinity;
                    foreach (var enemy in opponent.BoardMinions)
                    {
                        if (enemy == null || enemy.IsDead) continue;
                        float value = 0;
                        foreach (var hit in area.GetAffectedMinions(context, new Target(enemy), aiPlayer))
                        {
                            value += System.Math.Min(hit.CurrentHealth, area.DamageAmount);
                            if (hit.CurrentHealth <= area.DamageAmount) value += hit.CurrentAttack + 3;
                            if (cardData.onPlayEffect is ConeOfColdEffect && !hit.IsFrozen) value += 1;
                        }
                        if (value > bestValue) { best = enemy; bestValue = value; }
                    }
                    return best != null ? new Target(best) : null;
                }
                if (cardData.onPlayEffect is IDamageEffect)
                {
                    Minion enemy = FindLethalDamageTarget(cardData, aiPlayer, opponent) ?? FirstLivingMinion(opponent);
                    return enemy != null ? new Target(enemy) : null;
                }
                // No friendly minion to buff - return null so the caller skips this card rather
                // than burning mana on a play whose target ends up null (GrowthEffect no-ops
                // without a Minion target, same guard as a human dropping it on a face - see
                // GrowthEffect.Execute).
                Minion buffTarget = FirstLivingMinion(aiPlayer);
                return buffTarget != null ? new Target(buffTarget) : null;
            }
            else if (cardData.targetRequirement == TargetRequirement.Friendly)
            {
                if (cardData.onPlayEffect is HealEffect heal)
                {
                    Target best = null;
                    int benefit = System.Math.Min(heal.healAmount, aiPlayer.MaxHealth - aiPlayer.Health);
                    if (benefit > 0) best = new Target(aiPlayer);
                    foreach (var friendly in aiPlayer.BoardMinions)
                    {
                        if (friendly == null || friendly.IsDead) continue;
                        int restored = System.Math.Min(heal.healAmount, friendly.MaxHealth - friendly.CurrentHealth);
                        if (restored > benefit) { benefit = restored; best = new Target(friendly); }
                    }
                    return best;
                }
                Minion healTarget = FirstLivingMinion(aiPlayer);
                return healTarget != null
                    ? new Target(healTarget)
                    : new Target(aiPlayer);
            }
            else if (cardData.targetRequirement == TargetRequirement.Any)
            {
                // Prefer a kill over chip damage to the face: if this spell's damage would
                // finish off an enemy minion, take the minion instead of defaulting to face.
                // Simple "can I get a kill" check, no wider value scoring - mirrors the
                // lethal-check pattern already used in AttackPhase below.
                int damage = CardDamage.GetAmount(cardData.onPlayEffect, aiPlayer);
                if (damage > 0 && damage >= opponent.Health + opponent.Armor) return new Target(opponent);
                Minion killTarget = FindLethalDamageTarget(cardData, aiPlayer, opponent);
                if (killTarget != null) return new Target(killTarget);

                return new Target(opponent);
            }
            else
            {
                return new Target(opponent);
            }
        }

        // Returns an enemy minion that a damage-dealing onPlayEffect would kill outright, or
        // null if none exists or the effect isn't a damage effect. Classified via IDamageEffect
        // - the same check CardDragResolver uses for the flash/hold - and reads its
        // DamageAmount rather than simulating Execute.
        private Minion FindLethalDamageTarget(CardData cardData, Player caster, Player opponent)
        {
            if (!(cardData.onPlayEffect is IDamageEffect)) return null;
            int damageAmount = CardDamage.GetAmount(cardData.onPlayEffect, caster);

            foreach (var enemyMinion in opponent.BoardMinions)
            {
                // A corpse (CurrentHealth <= 0) trivially satisfies the damage check below.
                // Retain this guard even though normal actions now sweep immediately.
                if (enemyMinion == null || enemyMinion.IsDead) continue;
                if (damageAmount >= enemyMinion.CurrentHealth) return enemyMinion;
            }

            return null;
        }

        private static bool IsHeroLethal(CardInstance card, Player caster, Player opponent)
        {
            var data = card?.Data;
            if (data == null || data.cardType != CardType.Spell || data.manaCost > caster.CurrentMana) return false;
            long required = (long)opponent.Health + opponent.Armor;
            // Never sample a future hit. Only count the whole volley when every missile must hit the hero.
            if (data.onPlayEffect is RandomMissileEffect missiles)
                return data.targetRequirement == TargetRequirement.Self && FirstLivingMinion(opponent) == null &&
                    (long)missiles.missileCount * missiles.damagePerMissile >= required;
            return data.targetRequirement == TargetRequirement.Any && CardDamage.GetAmount(data.onPlayEffect, caster) >= required;
        }

        // The draw card leaves the hand before its effect. A preceding Coin frees another slot.
        private bool CanDrawAll(DrawCardsEffect draw, int cardsSpent) =>
            draw.count > 0 && draw.count <= aiHand.Deck.Count &&
            draw.count <= PlayerHand.MaxHandSize - aiHand.Hand.Count + cardsSpent;

        private bool UsefulEffect(CardData card, Target target, Player aiPlayer, Player opponent)
        {
            if (card.onPlayEffect is DrawCardsEffect draw)
                return CanDrawAll(draw, cardsSpent: 1);
            if (card.onPlayEffect is FreezeAllEffect)
                return opponent.BoardMinions.Exists(FreezeAllEffect.CanFreeze);
            if (!(card.onPlayEffect is GainManaEffect gain) || card.cardType != CardType.Spell) return true;
            int after = System.Math.Min(TurnManager.MaxManaCap, aiPlayer.CurrentMana - card.manaCost + gain.manaAmount);
            if (after <= aiPlayer.CurrentMana) return false;
            // Preserve temporary mana unless it enables a legal card or this turn's power.
            if (aiPlayer.CurrentMana < HeroPower.Cost && after >= HeroPower.Cost && !aiPlayer.HasUsedHeroPowerThisTurn) return true;
            foreach (var candidate in aiHand.Hand)
            {
                var data = candidate?.Data;
                if (data == null || data == card) continue;
                // Mana spells alone are not a payoff. A minion can refund mana after entering play.
                if (data.cardType == CardType.Spell && data.onPlayEffect is GainManaEffect) continue;
                if (data.manaCost <= aiPlayer.CurrentMana || data.manaCost > after) continue;
                if (data.cardType == CardType.Minion && aiPlayer.BoardMinions.Count >= 7) continue;
                var chosen = SelectEffectTarget(data, aiPlayer, opponent);
                if (!CardTargeting.TryResolveTarget(data, aiPlayer, board, chosen, out _)) continue;
                if (data.onPlayEffect is HealEffect && chosen == null) continue;
                if (data.onPlayEffect is DrawCardsEffect followUp && !CanDrawAll(followUp, cardsSpent: 2)) continue;
                if (data.onPlayEffect is FreezeAllEffect && !opponent.BoardMinions.Exists(FreezeAllEffect.CanFreeze)) continue;
                if (data.onPlayEffect is IAreaDamageEffect area && area.GetAffectedMinions(context, chosen, aiPlayer).Count == 0) continue;
                return true;
            }
            return false;
        }

        // First living minion on the player's board, or null. Used by the AnyMinion/Friendly
        // spell-targeting branches, for the same reason FindLethalDamageTarget skips corpses.
        private static Minion FirstLivingMinion(Player player)
        {
            return player.BoardMinions.Find(m => m != null && !m.IsDead);
        }

        private void AttackPhase(Player aiPlayer, Player opponent)
        {
            foreach (var minion in new List<Minion>(aiPlayer.BoardMinions))
            {
                if (!board.CanAct(aiPlayer)) break;
                if (minion == null || !minion.CanAttack) continue;

                // Clearing the last Taunt can expose lethal for the remaining attackers.
                int unblockedDamage = 0;
                foreach (var remaining in aiPlayer.BoardMinions)
                    if (remaining != null && remaining.CanAttack) unblockedDamage += remaining.CurrentAttack;
                bool lethalAvailable = board.GetTauntMinions(opponent).Count == 0 && unblockedDamage >= opponent.Health + opponent.Armor;
                Target attackTarget = SelectAttackTarget(minion, opponent, lethalAvailable);

                if (!Combat.TryAttack(minion, attackTarget, board, out string failReason))
                {
                    Debug.Log($"{aiPlayer.PlayerName} (AI) attack failed: {failReason}");
                }
                else AttackResolved?.Invoke(minion,attackTarget);
                board.RemoveDeadMinions();
            }
        }

        private Target SelectAttackTarget(Minion minion, Player opponent, bool lethalAvailable)
        {
            var opponentTaunts = board.GetTauntMinions(opponent);
            if (opponentTaunts.Count > 0)
            {
                return new Target(opponentTaunts[0]);
            }
            else if (lethalAvailable)
            {
                return new Target(opponent);
            }
            else
            {
                Minion favorableTarget = null;
                foreach (var enemyMinion in opponent.BoardMinions)
                {
                    if (enemyMinion == null) continue;
                    if (AICombatEvaluator.IsFavorableTrade(minion, enemyMinion))
                    {
                        favorableTarget = enemyMinion;
                        break;
                    }
                }

                // Safety net for future candidate-selection logic (lethal override, board-state
                // reasoning): never let a genuinely bad trade through, even if some later step
                // picks favorableTarget by means other than IsFavorableTrade above.
                if (favorableTarget != null && AICombatEvaluator.IsUnfavorableTrade(minion, favorableTarget))
                {
                    favorableTarget = null;
                }

                return favorableTarget != null
                    ? new Target(favorableTarget)
                    : new Target(opponent);
            }
        }
    }
}
