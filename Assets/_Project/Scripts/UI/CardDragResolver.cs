using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;

namespace HearthstoneClone.UI
{
    // Owns drag-to-play card resolution: eligibility gating, the drop raycast/classification,
    // PlayCard invocation, and triggering the spell-cast animation on success. Constructed
    // once in EffectTester.Start() and lives for the whole match.
    //
    // Not a "finished" component even once extracted (session 33) - Next Steps 17's card
    // lift/zoom and discard-off work will touch ResolveCardDrag/TriggerSpellAnimation again
    // once the Constraint 15 decision (how RenderHand's synchronous CardView rebuild is
    // handled) is made. This extraction only moved the code, it didn't change that open design
    // question.
    public class CardDragResolver
    {
        private readonly Player playerOne;
        private readonly Player playerTwo;
        private readonly Board board;
        private readonly GameContext context;
        private readonly PlayerHand playerOneHand;
        private readonly PlayerHand playerTwoHand;
        private readonly TurnManager turnManager;
        private readonly BoardDisplay boardDisplay;
        private readonly BoardDisplay opponentBoardDisplay;
        private readonly FaceView faceView;
        private readonly FaceView opponentFaceView;
        private readonly SpellAnimationSequencer spellAnimationSequencer;
        private readonly Func<bool> isGameOver;
        private readonly Func<bool> isMulliganComplete;
        private readonly Func<bool> isManualControlMode;
        private readonly Action onAfterAction;

        // Set while a hand card is mid-drag (between CardView's OnBeginDrag and OnEndDrag).
        // RefreshHandDisplay destroys/rebuilds every CardView, which would pull the rug out
        // from under Unity's EventSystem mid-gesture - see slice-1 investigation notes.
        // Nothing currently calls RefreshAll/RefreshHandDisplay during that window, but this
        // guards against a future change accidentally introducing one.
        private bool dragInProgress = false;
        private CardView activeDragView;
        private TargetingRibbon targeting;
        private MinionTargeting minionTargeting;
        internal void BindMinionTargeting(MinionTargeting controller) => minionTargeting = controller;
        public void BindTargeting(TargetingRibbon ribbon){targeting=ribbon;}
        void StopTargeting()
        {
            if (activeDragView != null)
            {
                activeDragView.DragMoved -= UpdateTargetingPointer;
                activeDragView.DragInterrupted -= CancelDrag;
            }
            targeting?.HideOwned(this);
        }
        void UpdateTargetingPointer(PointerEventData pointer)=>targeting?.SetPointer(this,pointer.position);

        public bool DragInProgress => dragInProgress;

        public CardDragResolver(
            Player playerOne, Player playerTwo,
            Board board, GameContext context,
            PlayerHand playerOneHand, PlayerHand playerTwoHand,
            TurnManager turnManager,
            BoardDisplay boardDisplay, BoardDisplay opponentBoardDisplay,
            FaceView faceView, FaceView opponentFaceView,
            SpellAnimationSequencer spellAnimationSequencer,
            Func<bool> isGameOver, Func<bool> isMulliganComplete, Func<bool> isManualControlMode,
            Action onAfterAction)
        {
            this.playerOne = playerOne;
            this.playerTwo = playerTwo;
            this.board = board;
            this.context = context;
            this.playerOneHand = playerOneHand;
            this.playerTwoHand = playerTwoHand;
            this.turnManager = turnManager;
            this.boardDisplay = boardDisplay;
            this.opponentBoardDisplay = opponentBoardDisplay;
            this.faceView = faceView;
            this.opponentFaceView = opponentFaceView;
            this.spellAnimationSequencer = spellAnimationSequencer;
            this.isGameOver = isGameOver;
            this.isMulliganComplete = isMulliganComplete;
            this.isManualControlMode = isManualControlMode;
            this.onAfterAction = onAfterAction;
        }

        public void OnCardDragBegan(CardInstance card, CardView cardView)
        {
            activeDragView = cardView;
            if (cardView != null) cardView.DragInterrupted += CancelDrag;
            dragInProgress = true;
            if(targeting!=null&&card?.Data!=null&&card.Data.cardType==CardType.Spell&&CardTargeting.RequiresChosenTarget(card.Data))
            {
                cardView.DragMoved+=UpdateTargetingPointer;
                var actor=turnManager.CurrentPlayer;
                targeting.ShowOwned(this,()=>activeDragView!=null?
                    (activeDragView.GetComponentInParent<HandFanLayout>()?.transform??activeDragView.transform):null,
                    target=>actor.CurrentMana>=card.Data.manaCost&&actor.Health>0&&board.GetOpponent(actor).Health>0&&
                        (actor==playerOne?playerOneHand:playerTwoHand).Hand.Contains(card)&&
                        CardTargeting.TryResolveTarget(card.Data,actor,board,target,out _),
                    ()=>dragInProgress&&activeDragView!=null&&!isGameOver()&&isMulliganComplete()&&turnManager.CurrentPlayer==actor);
            }
        }

        public void CancelDrag()
        {
            StopTargeting();
            activeDragView?.CancelDrag();
            activeDragView = null;
            dragInProgress = false;
        }

        // Shared eligibility checks - used both to gate drop resolution (below) and to gate
        // drag initiation itself (passed as CardView's canDrag predicate via RenderHand, so
        // an ineligible card doesn't even spawn a ghost - see HandDisplay/CardView wiring).
        public bool CanPlayerOneDrag()
        {
            return minionTargeting?.BlocksInput != true && !isGameOver() && isMulliganComplete() && turnManager.CurrentPlayer == playerOne;
        }

        public bool CanPlayerTwoDrag()
        {
            return minionTargeting?.BlocksInput != true && !isGameOver() && isMulliganComplete() && isManualControlMode() && turnManager.CurrentPlayer == playerTwo;
        }

        public void OnCardDragEnd(CardInstance card, CardView cardView, PointerEventData eventData)
        {
            StopTargeting();
            dragInProgress = false;
            activeDragView = null;

            if (!CanPlayerOneDrag()) return;

            ResolveCardDrag(card, cardView, eventData, playerOne);
        }

        public void OnOpponentCardDragEnd(CardInstance card, CardView cardView, PointerEventData eventData)
        {
            StopTargeting();
            dragInProgress = false;
            activeDragView = null;

            if (!CanPlayerTwoDrag()) return;

            ResolveCardDrag(card, cardView, eventData, playerTwo);
        }

        // A minion drop chooses only a friendly board slot. Targeted spells
        // still use the character under the pointer on the original release.
        private void ResolveCardDrag(CardInstance card, CardView cardView, PointerEventData eventData, Player actingPlayer)
        {
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            BoardDisplay friendlyBoard = actingPlayer == playerOne ? boardDisplay : opponentBoardDisplay;
            BoardDisplay enemyBoard = actingPlayer == playerOne ? opponentBoardDisplay : boardDisplay;

            MinionView hitMinionView = null;
            FaceView hitFaceView = null;
            bool hitFriendlyBoard = false;
            bool hitEnemyBoard = false;

            foreach (var result in results)
            {
                if (hitMinionView == null) hitMinionView = result.gameObject.GetComponentInParent<MinionView>();
                if (hitFaceView == null) hitFaceView = result.gameObject.GetComponentInParent<FaceView>();
                if (!hitFriendlyBoard) hitFriendlyBoard = IsUnderPanel(result.gameObject.transform, friendlyBoard);
                if (!hitEnemyBoard) hitEnemyBoard = IsUnderPanel(result.gameObject.transform, enemyBoard);
            }

            Target target = null;
            bool validDrop;
            PlayerHand hand = actingPlayer == playerOne ? playerOneHand : playerTwoHand;

            if (card.Data.cardType == CardType.Minion)
            {
                if (CardTargeting.RequiresChosenTarget(card.Data))
                {
                    if (hitFriendlyBoard && !hitEnemyBoard && friendlyBoard != null &&
                        friendlyBoard.TryGetInsertionPosition(actingPlayer.BoardMinions, eventData.position.x, out int slot))
                        minionTargeting?.Begin(hand, card, slot, eventData.pointerId);
                    return;
                }
                validDrop = hitFriendlyBoard;
                if (validDrop) target = CardTargeting.DefaultTarget(card.Data, actingPlayer);
            }
            else if (card.Data.targetRequirement == TargetRequirement.Any)
            {
                if (hitMinionView != null)
                {
                    target = new Target(hitMinionView.Minion);
                    validDrop = true;
                }
                else if (hitFaceView != null)
                {
                    target = new Target(hitFaceView.Player);
                    validDrop = true;
                }
                else
                {
                    validDrop = false;
                }
            }
            else if (card.Data.targetRequirement == TargetRequirement.AnyMinion)
            {
                if (hitMinionView != null)
                {
                    target = new Target(hitMinionView.Minion);
                    validDrop = true;
                }
                else
                {
                    validDrop = false;
                }
            }
            else if (card.Data.targetRequirement == TargetRequirement.Friendly)
            {
                if (hitMinionView != null && hitFriendlyBoard)
                {
                    target = new Target(hitMinionView.Minion);
                    validDrop = true;
                }
                else if (hitFaceView != null && hitFaceView.Player == actingPlayer)
                {
                    target = new Target(hitFaceView.Player);
                    validDrop = true;
                }
                else
                {
                    validDrop = false;
                }
            }
            else
            {
                // None/Self: no chosen target, so the shared default (the caster) - the same
                // value AIController.SelectEffectTarget uses for these requirements.
                validDrop = hitFriendlyBoard || hitEnemyBoard || hitMinionView != null || hitFaceView != null;
                if (validDrop)
                {
                    target = CardTargeting.DefaultTarget(card.Data, actingPlayer);
                }
            }

            if (!validDrop)
            {
                Debug.Log($"{actingPlayer.PlayerName} dropped '{card.Data.cardName}' on an invalid zone — no action taken.");
                return;
            }

            // Captured before PlayCard/AfterGameAction run: PlayCard removes the card from
            // Hand, and the RefreshHandDisplay() inside AfterGameAction() destroys this exact
            // CardView synchronously, in the same frame. The Vector3 survives that; a live
            // Transform reference would not.
            Vector3 sourcePosition = cardView.transform.position;
            Transform targetViewTransform = target != null ? ResolveViewTransform(target) : null;

            int? boardPosition = card.Data.cardType == CardType.Minion && friendlyBoard != null
                ? friendlyBoard.GetInsertionPosition(actingPlayer.BoardMinions, eventData.position.x)
                : (int?)null;
            bool success = hand.PlayCard(card, context, target, boardPosition);
            if (success)
            {
                TriggerSpellAnimation(card, sourcePosition, targetViewTransform, enemyBoard);
                onAfterAction?.Invoke();
            }
        }

        private bool IsUnderPanel(Transform hit, BoardDisplay board)
        {
            if (board == null || board.boardPanel == null) return false;
            return hit == board.boardPanel || hit.IsChildOf(board.boardPanel);
        }

        // Resolves a Target to the Transform of the view that represents it on screen.
        private Transform ResolveViewTransform(Target target)
        {
            if (target.TargetPlayer != null)
            {
                if (target.TargetPlayer == playerOne) return faceView != null ? faceView.transform : null;
                if (target.TargetPlayer == playerTwo) return opponentFaceView != null ? opponentFaceView.transform : null;
                return null;
            }

            if (target.TargetMinion != null)
            {
                Player owner = board.GetOwnerOf(target.TargetMinion);
                if (owner == playerOne) return boardDisplay != null ? boardDisplay.GetViewTransform(target.TargetMinion) : null;
                if (owner == playerTwo) return opponentBoardDisplay != null ? opponentBoardDisplay.GetViewTransform(target.TargetMinion) : null;
                return null;
            }

            return null;
        }

        // enemyBoard is the acting player's opponent's BoardDisplay (see ResolveCardDrag) -
        // only used by the BoardSweep branch below; SingleTarget cards ignore it entirely.
        private void TriggerSpellAnimation(CardInstance card, Vector3 sourcePosition, Transform targetViewTransform, BoardDisplay enemyBoard)
        {
            if (spellAnimationSequencer == null) return;
            if (spellAnimationSequencer.nativeEffects != null) return; // Both players are observed through CardResolved.
            if (card.Data.onPlayEffect == null) return;
            // Area damage, draws and missiles have dedicated hand notifications.
            if (card.Data.onPlayEffect is IAreaDamageEffect or DrawCardsEffect or RandomMissileEffect) return;

            // BoardSweep has no single target Transform to travel to - ResolveViewTransform
            // was never the right tool for it (for a Self-target card like Blizzard it
            // resolves to the CASTER's own face, which has no relationship to the opponent's
            // board this effect actually acts on). Dispatches on the opponent's board region
            // instead, derived the same actingPlayer-relative way friendlyBoard/enemyBoard
            // already are above in ResolveCardDrag - not hardcoded to either side.
            if (card.Data.visualShape == SpellVisualShape.BoardSweep)
            {
                Rect enemyBounds = enemyBoard != null ? enemyBoard.GetPanelScreenBounds() : default;
                spellAnimationSequencer.PlayBoardSweep(enemyBounds, card.Data.spellSchool);
                return;
            }

            if (targetViewTransform == null) return;

            // IDamageEffect, not a concrete type - drives both the damage flash and the
            // lethal-hit view hold in SpellAnimationSequencer, and matches what
            // AIController.FindLethalDamageTarget treats as damage.
            bool isDamage = card.Data.onPlayEffect is IDamageEffect;
            spellAnimationSequencer.PlayTravelAndReaction(sourcePosition, targetViewTransform, isDamage, card.Data.spellSchool);
        }
    }
}
