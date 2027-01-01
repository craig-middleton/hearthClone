using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

// Run in the disposable play-mode project. No match changes or saved settings.
public static class VerifyHandMotion
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    static GameObject Held(CardView view) => (GameObject)typeof(CardView)
        .GetField("dragGhost", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(view);

    static async Task Wait(float seconds)
    {
        float until = Time.time + seconds;
        double limit = Time.realtimeSinceStartupAsDouble + 8;
        do
        {
            await Awaitable.NextFrameAsync();
            Check(Time.realtimeSinceStartupAsDouble < limit, "Hand animation did not advance");
        } while (Time.time < until);
    }

    public static async Task<string> Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        var data = game.cardPool.First(c => c != null && c.artwork != null);
        var root = new GameObject("Disposable hand motion", typeof(RectTransform), typeof(Canvas));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        try
        {
            var panel = new GameObject("Fan", typeof(RectTransform), typeof(HandFanLayout));
            panel.transform.SetParent(root.transform, false);
            panel.transform.localScale = new Vector3(.8f, .8f, 1f);
            var fan = panel.GetComponent<HandFanLayout>();
            var views = new List<CardView>();
            var pointer = new PointerEventData(EventSystem.current) { pointerId = -1 };
            var foreign = new PointerEventData(EventSystem.current) { pointerId = 42 };
            var grip = new Vector3(-37f, 71f);
            int drops = 0;
            Vector3 resolvedFrom = default;
            for (int count = 1; count <= 10; count++)
            {
                var view = Object.Instantiate(game.cardViewPrefab, panel.transform).GetComponent<CardView>();
                view.SetCard(new CardInstance(data), (_, v, __) => { drops++; resolvedFrom = v.transform.position; }, null, () => true);
                views.Add(view);
                fan.invertVertical = count % 2 == 0;
                fan.ApplyLayout(views);
                var copy = view.Card;
                var previous = view.transform.rotation;
                pointer.position = pointer.pressPosition = view.transform.TransformPoint(grip);
                view.OnBeginDrag(pointer);
                var held = Held(view);
                Check(held != null && Quaternion.Angle(previous, held.transform.rotation) < .05f &&
                    Vector2.Distance(pointer.position, held.transform.TransformPoint(grip)) < .1f, "Tilted pickup jumped at count " + count);
                Check(views.All(v => v == view || v.Card != copy && v.GetComponent<CanvasGroup>()?.alpha != 0f),
                    "Pickup hid another copy of the same definition");
                if (count > 1)
                {
                    views[0].OnBeginDrag(foreign);
                    Check(Held(views[0]) == null, "Another card stole the active pointer");
                }
                view.CancelDrag();
                Check(!held.activeSelf && view.Card == copy, "Cancel lost its copy");
            }

            fan.ApplyLayout(views);
            await Wait(.05f);
            fan.liftHeight = 340f;
            fan.hoverScale = 1.5f;
            var first = views[0];
            var rect = (RectTransform)first.transform;
            var home = rect.position;
            var rotation = rect.rotation;
            pointer.position = home;
            ExecuteEvents.Execute(first.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            await Wait(.2f);
            ExecuteEvents.Execute(first.gameObject, pointer, ExecuteEvents.pointerExitHandler);
            await Wait(.35f);
            Check(rect.localScale.x > 1.49f, "Top hand collapsed under a stationary pointer");
            fan.ClearHovered(first);
            fan.ApplyLayout(views);
            foreach (var view in views)
                ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            ExecuteEvents.Execute(first.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            ExecuteEvents.Execute(views[9].gameObject, pointer, ExecuteEvents.pointerExitHandler);
            await Wait(.4f);
            Check(rect.localScale.x > 1.12f && rect.GetSiblingIndex() == 9, "Stale exit cleared a newer hover");
            pointer.position = rect.TransformPoint(new Vector3(rect.rect.xMax + 3, 0));
            ExecuteEvents.Execute(first.gameObject, pointer, ExecuteEvents.pointerExitHandler);
            await Wait(.05f);
            Check(rect.localScale.x > 1.12f, "Exit margin lost its padding");
            pointer.position += new Vector2(0, 700); // No second exit event.
            await Wait(.7f);
            Check(Vector3.Distance(rect.position, home) < .2f && rect.GetSiblingIndex() == 0,
                "Padded exit stuck or changed hand order");

            var group = first.GetComponent<CanvasGroup>();
            group.alpha = .76f;
            group.interactable = false;
            pointer.pressPosition = rect.TransformPoint(grip);
            pointer.position = pointer.pressPosition + new Vector2(9, 6);
            first.OnBeginDrag(pointer);
            var ghost = Held(first);
            Check(ghost != null && group.alpha == 0 && !group.blocksRaycasts && !ghost.GetComponent<CanvasGroup>().blocksRaycasts,
                "Source or held card still intercepts a drop");
            pointer.position += new Vector2(375, 80);
            first.OnDrag(pointer);
            Check(Vector2.Distance(ghost.transform.TransformPoint(grip), pointer.position) < .1f, "Drag lagged or recentred");
            await Wait(.25f);
            Check(Vector2.Distance(ghost.transform.TransformPoint(grip), pointer.position) < .1f &&
                Mathf.Abs(ghost.transform.lossyScale.x / rect.lossyScale.x - .7f / .62f) < .001f,
                "Stationary grip drifted or held ratio changed");
            var released = ghost.transform.position;
            first.OnEndDrag(pointer);
            Check(drops == 1 && Vector3.Distance(resolvedFrom, home) < .2f &&
                Vector3.Distance(released, rect.position) < .1f && !first.IsRaycastLocationValid(pointer.position, null),
                "Release moved the resolver origin, jumped, or intercepted a board click");
            Check(Mathf.Approximately(group.alpha, .76f) && !group.interactable && group.blocksRaycasts,
                "Return overwrote pre-existing CanvasGroup settings");
            await Wait(.57f);
            Check(Vector3.Distance(rect.position, home) < .1f && Quaternion.Angle(rect.rotation, rotation) < .05f &&
                Vector3.Distance(rect.localScale, Vector3.one) < .001f && first.IsRaycastLocationValid(home, null) &&
                views.Select((v, i) => v.transform.GetSiblingIndex() == i).All(b => b), "Return did not settle into the original hand");
            return "One to ten cards, mirrored tilt, duplicate prints, cross-card pointer, padded exits, off-centre hold, drop origin, restored pose, input and ordering passed.";
        }
        finally
        {
            root.SetActive(false);
            Object.Destroy(root);
        }
    }
}
