using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

// Play mode. Exercise the real display with a separate hand of identical prints.
public static class VerifyHandReflow
{
    static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    static async Task Wait(float seconds)
    {
        float until = Time.unscaledTime + seconds;
        do { await Awaitable.NextFrameAsync(); } while (Time.unscaledTime < until);
    }

    public static async Task<string> Main()
    {
        var match = Object.FindAnyObjectByType<EffectTester>();
        var data = match.cardPool.First(c => c != null && c.artwork != null);
        var root = new GameObject("Disposable reflow", typeof(RectTransform), typeof(Canvas));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        try
        {
            var panel = new GameObject("Hand", typeof(RectTransform), typeof(HandFanLayout), typeof(HandDisplay));
            panel.transform.SetParent(root.transform, false);
            var display = panel.GetComponent<HandDisplay>();
            display.handPanel = panel.transform;
            display.cardViewPrefab = match.handDisplay.cardViewPrefab;
            var fan = panel.GetComponent<HandFanLayout>();
            var hand = new List<CardInstance>();
            void Refresh() => display.RenderHand(hand, canDrag: () => true);
            CardView View(CardInstance copy) => panel.GetComponentsInChildren<CardView>().Single(v => v.Card == copy);
            float X(CardView v) => ((RectTransform)v.transform).anchoredPosition.x;

            foreach (bool upper in new[] { false, true })
            {
                fan.invertVertical = upper;
                hand.Clear();
                for (int i = 0; i < 5; i++) hand.Add(new CardInstance(data));
                Refresh();
                await Wait(.05f);
                var held = hand[1];
                var view = View(held);
                var departing = View(hand[0]);
                float start = X(view);
                hand.RemoveAt(0);
                Refresh();
                Check(View(held) == view && !departing.gameObject.activeSelf && Mathf.Abs(X(view)-start)<.01f,
                    "Removing a duplicate replaced or teleported its neighbour");
                await Wait(.1f);
                float middle = X(view);
                Check(middle < start && middle > -2 * fan.perCardStep, "Missing intermediate position");
                hand.RemoveAt(2);
                Refresh();
                Refresh();
                Check(View(held) == view && Mathf.Abs(X(view)-middle)<.01f, "Interrupted movement jumped");
                await Wait(upper ? 1.55f : .55f);
                Check(Mathf.Abs(X(view)+1.5f*fan.perCardStep)<.01f, "Retarget missed its final slot");

                fan.SetHovered(view);
                await Wait(.42f);
                var hovered = view.transform.position;
                hand.Add(new CardInstance(data));
                Refresh();
                Check(Vector3.Distance(hovered,view.transform.position)<.1f && view.transform.localScale.x>1.1f,
                    "Hover was lost when the hand grew");
                var pointer = new PointerEventData(EventSystem.current) { position = view.transform.position };
                view.OnBeginDrag(pointer);
                pointer.position += new Vector2(200,80);
                view.OnDrag(pointer);
                view.CancelDrag();
                var returning = view.transform.position;
                hand.RemoveAt(hand.Count - 1);
                Refresh();
                Check(View(held)==view && Vector3.Distance(returning,view.transform.position)<.1f,
                    "Refresh interrupted the returning copy");
                await Wait(.6f);
                Check(Mathf.Abs(X(view)+1.5f*fan.perCardStep)<.01f && view.IsRaycastLocationValid(hovered,null),
                    "Return and reflow competed for the same card");
                display.RenderHand(null);
                await Wait(.05f);
                Check(panel.transform.childCount==0, "Clearing the hand left a live card");
            }
            return "Both fans retained duplicate instances through removal, retarget, hover, cancelled pickup, return and reset.";
        }
        finally
        {
            root.SetActive(false);
            Object.Destroy(root);
        }
    }
}
