using HearthstoneClone.Cards;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // Original preblurred silhouettes follow the hand's existing playability state.
    public class NativeHandCardPresentation : MonoBehaviour
    {
        public Graphic minionOutline;
        public Graphic spellOutline;

        CardView view;
        Func<CardInstance, bool> canHighlight;
        Transform handPanel;

        public void Bind(Func<CardInstance, bool> eligible, Transform panel)
        {
            canHighlight = eligible;
            handPanel = panel;
        }

        void Awake()
        {
            view = GetComponent<CardView>();
            Hide();
        }

        void OnDisable() => Hide();

        void Hide()
        {
            if (minionOutline != null) minionOutline.enabled = false;
            if (spellOutline != null) spellOutline.enabled = false;
        }

        void LateUpdate()
        {
            if (view == null || view.Card?.Data == null || view.InTransit || !view.CanDragForPresentation ||
                minionOutline == null || spellOutline == null)
            {
                Hide();
                return;
            }

            var data = view.Card.Data;
            bool minion = data.cardType == CardType.Minion;
            bool available = handPanel != null && transform.IsChildOf(handPanel) && canHighlight?.Invoke(view.Card) == true;
            var face = view.nativeFace;
            minionOutline.enabled = available && minion && face != null && face.minionFace.activeInHierarchy;
            spellOutline.enabled = available && !minion && face != null && face.spellFace.activeInHierarchy;
        }
    }
}
