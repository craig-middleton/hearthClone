using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using HearthstoneClone.Cards;

namespace HearthstoneClone.UI
{
    public class HandDisplay : MonoBehaviour
    {
        public GameObject cardViewPrefab;
        public Transform handPanel;
        public NativeCardDrawPresentation drawPresentation;

        // Keep the model order separately from sibling order, which changes on hover.
        private List<CardView> renderedViews = new();
        private List<CardView> nextViews = new();
        private readonly List<(CardData data, string name, string description, Sprite artwork,
            CardType type, SpellSchool school, int cost, int attack, int health)> renderedFaces = new();
        private (GameObject prefab, Func<CardInstance, bool> highlight, bool concealed, HandFanLayout fan,
            Action<CardInstance, CardView, PointerEventData> ended, Action<CardInstance, CardView> began,
            Func<bool> eligible) binding;

        private static (CardData, string, string, Sprite, CardType, SpellSchool, int, int, int) Face(CardData data)
            => (data, data.cardName, data.description, data.artwork, data.cardType, data.spellSchool,
                data.manaCost, data.attack, data.health);

        // A hand refresh may replace the view while a target is being chosen.
        internal Transform FindFaceUpCard(CardInstance card)
        {
            if (!isActiveAndEnabled || binding.concealed || handPanel == null) return null;
            foreach (var view in renderedViews)
                if (view != null && view.Card == card && view.isActiveAndEnabled && view.transform.parent == handPanel)
                    return view.transform;
            return null;
        }

        private bool MatchesHand(List<CardInstance> hand)
        {
            if (hand.Count != renderedViews.Count || handPanel.childCount != hand.Count) return false;
            for (int i = 0; i < hand.Count; i++)
            {
                var view = renderedViews[i];
                if (view == null || !view.isActiveAndEnabled || view.transform.parent != handPanel ||
                    hand[i] == null || view.Card != hand[i] || renderedFaces[i] != Face(hand[i].Data))
                    return false;
            }
            return true;
        }

        // Each copy can occur once. The hand is capped at ten cards, so the
        // existing model-order list also serves as the lookup during a change.
        private CardView Retained(CardInstance card)
        {
            for (int i = 0; i < renderedViews.Count; i++)
            {
                var view = renderedViews[i];
                if (view != null && view.Card == card && view.isActiveAndEnabled &&
                    view.transform.parent == handPanel && renderedFaces[i] == Face(card.Data))
                    return view;
            }
            return null;
        }

        private void RefreshDrawSlots()
        {
            if (binding.fan != null)
                binding.fan.SyncHand(renderedViews, drawPresentation, binding.fan.interactionEnabled, true);
        }

        // faceDown and fanInteractive both default null (treated as "never face-down" /
        // "always interactive") so the player's own HandDisplay call site is unaffected - only
        // EffectTester's opponentHandDisplay.RenderHand call passes predicates. Same
        // predicate-injection pattern as canDrag: evaluated once per render rather than cached,
        // so a manualControlMode toggle takes effect on the next natural refresh with no extra
        // plumbing. faceDown and fanInteractive are independent concerns (visibility vs.
        // interactivity) even though they may end up driven by the same underlying flag at a
        // call site - keep both wired if that flag's meaning ever changes.
        public void RenderHand(List<CardInstance> hand, Action<CardInstance, CardView, PointerEventData> onCardDragEnded = null, Action<CardInstance, CardView> onCardDragBegan = null, Func<bool> canDrag = null, Func<bool> faceDown = null, Func<bool> fanInteractive = null, Func<CardInstance, bool> canHighlight = null)
        {
            if (handPanel == null)
            {
                Debug.LogWarning("HandDisplay.RenderHand called with no handPanel assigned.", this);
                return;
            }

            bool isFaceDown = hand != null && faceDown != null && faceDown();
            var fanLayout = handPanel.GetComponent<HandFanLayout>();
            bool isInteractive = hand != null && fanLayout != null && (fanInteractive == null || fanInteractive());
            var requested = (cardViewPrefab, canHighlight, isFaceDown, fanLayout,
                onCardDragEnded, onCardDragBegan, canDrag);

            // Kept cards temporarily disable the friendly fan and reserve
            // the Coin slot. Never carry that layout or a changed seat across.
            bool compatible = hand != null && cardViewPrefab != null && binding == requested &&
                (fanLayout == null || fanLayout.interactionEnabled == isInteractive);
            if (compatible && MatchesHand(hand))
            {
                if (drawPresentation != null && drawPresentation.IsBusy)
                    drawPresentation.Bind(renderedViews, isFaceDown, RefreshDrawSlots);
                return;
            }

            if (hand == null || cardViewPrefab == null)
            {
                binding = default;
                renderedViews.Clear();
                renderedFaces.Clear();
                drawPresentation?.ResetDraws();
                if (fanLayout != null) fanLayout.ApplyLayout(renderedViews, isInteractive);
                foreach (Transform child in handPanel) Retire(child.gameObject);
                if (hand != null) Debug.LogWarning("HandDisplay has no card view prefab.", this);
                return;
            }

            foreach (CardInstance card in hand)
            {
                if (card == null) continue;
                var kept = compatible ? Retained(card) : null;
                if (kept != null)
                {
                    nextViews.Add(kept);
                    continue;
                }

                GameObject cardObj = Instantiate(cardViewPrefab, handPanel);
                CardView view = cardObj.GetComponent<CardView>();
                if (view == null)
                {
                    Debug.LogWarning("Instantiated card prefab has no CardView component.", this);
                    Destroy(cardObj);
                    continue;
                }

                view.SetCard(card, onCardDragEnded, onCardDragBegan, canDrag, isFaceDown);
                view.GetComponent<NativeHandCardPresentation>()?.Bind(canHighlight, handPanel);
                nextViews.Add(view);
            }

            // Retire spent copies synchronously, before CardView decides
            // whether the released card should return to its slot.
            foreach (Transform child in handPanel)
                if (!nextViews.Contains(child.GetComponent<CardView>())) Retire(child.gameObject);

            (renderedViews, nextViews) = (nextViews, renderedViews);
            nextViews.Clear();
            renderedFaces.Clear();
            foreach (var view in renderedViews) renderedFaces.Add(Face(view.Card.Data));
            binding = requested;

            // Hide waiting destinations before choosing which cards occupy
            // slots. Only the presenter advances the serial draw queue.
            if (drawPresentation != null && drawPresentation.IsBusy)
                drawPresentation.Bind(renderedViews, isFaceDown, RefreshDrawSlots);
            if (fanLayout != null)
                fanLayout.SyncHand(renderedViews, drawPresentation, isInteractive, compatible);
        }

        private static void Retire(GameObject view)
        {
            view.SetActive(false);
            Destroy(view);
        }
    }
}
