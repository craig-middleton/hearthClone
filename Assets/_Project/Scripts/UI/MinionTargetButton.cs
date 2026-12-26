using System.Collections.Generic;
using HearthstoneClone.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // Button.onClick has no pointer or press identity. Only install this relay
    // when a choice needs it. Ordinary clicks stay on the existing button path.
    internal sealed class MinionTargetButton : MonoBehaviour, IPointerDownHandler,
        IPointerUpHandler, IPointerClickHandler
    {
        private Button button;
        private MinionTargeting owner;
        private Player hero;
        private Minion minion;
        private bool armed;
        private readonly HashSet<int> captured = new();
        private int consumedFrame = -1, releasedFrame = -1;

        internal static bool Consumes(Button button) =>
            button != null && button.TryGetComponent(out MinionTargetButton relay) &&
            (relay.owner != null || relay.consumedFrame == Time.frameCount);

        internal void Bind(Button source, MinionTargeting choice, Player player, Minion character)
        {
            if (owner != choice || hero != player || minion != character) Disarm();
            button = source;
            owner = choice;
            hero = player;
            minion = character;
        }

        internal void Release()
        {
            owner = null;
            hero = null;
            minion = null;
            Disarm();
            // Keep only pointer IDs until release. An old press must never
            // become a fresh attack or power click after Escape or a reset.
        }

        private void Disarm()
        {
            armed = false;
            releasedFrame = -1;
        }

        private void OnDisable() => Disarm();

        public void OnPointerDown(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            captured.Remove(e.pointerId);
            if (owner == null) { consumedFrame = -1; return; }
            captured.Add(e.pointerId);
            if (owner.PointerId == e.pointerId)
            {
                releasedFrame = -1;
                armed = button.IsInteractable() && (hero != null || minion != null);
            }
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left || !captured.Remove(e.pointerId)) return;
            // EventSystem dispatches up before click, including when Button's
            // own click handler runs first. A release elsewhere has no click.
            consumedFrame = Time.frameCount;
            if (armed && owner != null && e.pointerId == owner.PointerId)
            {
                armed = false;
                releasedFrame = Time.frameCount;
            }
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (owner == null || e.button != PointerEventData.InputButton.Left ||
                e.pointerId != owner.PointerId || releasedFrame != Time.frameCount) return;
            releasedFrame = -1;
            if (button.isActiveAndEnabled && button.IsInteractable()) owner.QueueTarget(hero, minion);
        }
    }
}
