using System;
using System.Collections.Generic;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // One controller per match. Only the choice of gap survives a drag.
    // Card ownership, target legality and all mutations stay with PlayerHand.
    internal sealed class MinionTargeting
    {
        private readonly EffectTester match;
        private readonly GameContext context;
        private readonly TurnManager turns;
        private readonly TargetingRibbon ribbon;
        private readonly Action afterAction;
        private readonly List<MinionTargetButton> buttons = new();

        private object token;
        private PlayerHand hand;
        private CardInstance card;
        private Minion[] row;
        private int turn, slot;
        private Player chosenHero;
        private Minion chosenMinion;
        internal bool Resolving { get; private set; }
        internal bool Pending => token != null;
        internal bool BlocksInput => Pending || Resolving;
        internal int PointerId { get; private set; }

        internal MinionTargeting(EffectTester match, GameContext context, TurnManager turns, Action afterAction)
        {
            this.match = match;
            this.context = context;
            this.turns = turns;
            this.afterAction = afterAction;
            ribbon = match.targetingRibbon;
        }

        internal void Begin(PlayerHand actingHand, CardInstance copy, int position, int pointerId)
        {
            if (BlocksInput || ribbon == null || !ribbon.gameObject.activeInHierarchy ||
                !match.CanChooseTarget(this, actingHand) || !actingHand.HasLegalPlay(copy, context, position)) return;

            hand = actingHand;
            card = copy;
            slot = position;
            PointerId = pointerId;
            turn = turns.TurnNumber;
            row = hand.CorePlayer.BoardMinions.ToArray();
            var session = token = new object();
            if (Origin() == null) { Cancel(); return; }
            BindButtons();
            ribbon.ShowOwned(session, Origin, Accepts, () => token == session && IsCurrent());
        }

        private Transform Origin()
        {
            var display = hand.CorePlayer == context.Board.PlayerOne ? match.handDisplay : match.opponentHandDisplay;
            return display != null ? display.FindFaceUpCard(card) : null;
        }

        private bool IsCurrent()
        {
            if (!Pending || turns.TurnNumber != turn || !match.CanChooseTarget(this, hand) ||
                ribbon == null || !ribbon.IsOwnedBy(token) || Origin() == null ||
                !hand.HasLegalPlay(card, context, slot) || !CardTargeting.RequiresChosenTarget(card.Data)) return false;

            var current = hand.CorePlayer.BoardMinions;
            if (current.Count != row.Length) return false;
            for (int i = 0; i < row.Length; i++)
                if (current[i] != row[i] || row[i].IsDead) return false;
            return true;
        }

        private bool Accepts(Target target) => Pending && target != null &&
            CardTargeting.TryResolveTarget(card.Data, hand.CorePlayer, context.Board, target, out _);

        // Bind the current views after a board rebuild. Power buttons also
        // capture presses so releasing them after cancellation cannot spend mana.
        internal void BindButtons()
        {
            if (!Pending) return;
            buttons.RemoveAll(b => b == null);
            Bind(match.heroPowerButton);
            Bind(match.opponentHeroPowerButton);
            Bind(match.faceView?.button, context.Board.PlayerOne);
            Bind(match.opponentFaceView?.button, context.Board.PlayerTwo);
            BindRow(context.Board.PlayerOne, match.boardDisplay);
            BindRow(context.Board.PlayerTwo, match.opponentBoardDisplay);
        }

        private void BindRow(Player player, BoardDisplay display)
        {
            if (display == null) return;
            foreach (var minion in player.BoardMinions)
            {
                var view = display.GetViewTransform(minion);
                if (view != null) Bind(view.GetComponent<MinionView>().button, null, minion);
            }
        }

        private void Bind(Button button, Player hero = null, Minion minion = null)
        {
            if (button == null) return;
            if (!button.TryGetComponent(out MinionTargetButton relay))
                relay = button.gameObject.AddComponent<MinionTargetButton>();
            relay.Bind(button, this, hero, minion);
            if (!buttons.Contains(relay)) buttons.Add(relay);
        }

        internal void QueueTarget(Player hero, Minion minion)
        {
            if (!Pending || chosenHero != null || chosenMinion != null) return;
            if (!IsCurrent()) { Cancel(); return; }
            if (!Accepts(hero != null ? new Target(hero) : new Target(minion))) return;
            chosenHero = hero;
            chosenMinion = minion;
        }

        // Resolve after input and the unscaled turn clock, regardless of
        // Update ordering. An expiry or cancellation that frame takes priority.
        internal void LateUpdate()
        {
            if (!Pending) return;
            if (!IsCurrent()) { Cancel(); return; }
            if (chosenHero == null && chosenMinion == null) return;
            var target = chosenHero != null ? new Target(chosenHero) : new Target(chosenMinion);
            chosenHero = null;
            chosenMinion = null;
            if (!Accepts(target)) return;

            var actingHand = hand;
            var copy = card;
            int position = slot;
            Resolving = true;
            try
            {
                Cancel();
                if (actingHand.PlayCard(copy, context, target, position)) afterAction();
            }
            finally { Resolving = false; }
        }

        internal void Cancel()
        {
            if (!Pending) return;
            var old = token;
            token = null;
            hand = null;
            card = null;
            row = null;
            chosenHero = null;
            chosenMinion = null;
            foreach (var button in buttons)
                if (button != null) button.Release();
            buttons.Clear();
            if (ribbon != null) ribbon.HideOwned(old);
        }
    }
}
