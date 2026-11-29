using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Disposable model checks and actual left-pointer drags. No scene/asset save.
// scenario -1 = all, 0 = rules/adjacency, 1 = Player One drags, 2 = Player Two drags.
public static class VerifyMinionPlacement
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static T Field<T>(EffectTester e, string name) => (T)typeof(EffectTester).GetField(name, Private).GetValue(e);
    static void Refresh(EffectTester e) => typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(e, null);
    static async Task Until(Func<bool> condition, string message)
    {
        var wall = System.Diagnostics.Stopwatch.StartNew();
        while (!condition())
        {
            if (wall.Elapsed.TotalSeconds > 45) throw new Exception(message);
            await Task.Delay(20);
        }
    }
    static async Task Frame()
    {
        int before = Time.frameCount;
        await Until(() => Time.frameCount != before, "Editor did not render the placement fixture");
    }
    static void AtomicReject(PlayerHand hand, CardInstance card, GameContext context, int position, string reason)
    {
        int mana = hand.CorePlayer.CurrentMana;
        var oldHand = hand.Hand.ToArray(); var oldBoard = hand.CorePlayer.BoardMinions.ToArray();
        int events = 0;
        Action<CardInstance, Target> resolved = (_, __) => events++;
        Action<CardInstance, IReadOnlyList<Minion>> played = (_, __) => events++;
        hand.CardResolved += resolved; hand.CardPlayed += played;
        try
        {
            Check(!hand.PlayCard(card, context, boardPosition: position), "Rules accepted " + reason);
            Check(hand.CorePlayer.CurrentMana == mana && hand.Hand.SequenceEqual(oldHand) &&
                hand.CorePlayer.BoardMinions.SequenceEqual(oldBoard) && events == 0,
                "Rejected position changed mana/hand/board or emitted events: " + reason);
        }
        finally { hand.CardResolved -= resolved; hand.CardPlayed -= played; }
    }
    static void Rules()
    {
        var created = new List<UnityEngine.Object>();
        try
        {
            var one = new Player("Placement One"); var two = new Player("Placement Two");
            var board = new Board(one, two); var context = new GameContext(board);
            var hand = new PlayerHand(one, new List<CardData>());
            var minion = ScriptableObject.CreateInstance<CardData>(); created.Add(minion);
            minion.cardName = "Disposable placement minion"; minion.cardType = CardType.Minion;
            minion.manaCost = 1; minion.attack = 1; minion.health = 5;
            var spell = ScriptableObject.CreateInstance<CardData>(); created.Add(spell);
            spell.cardName = "Disposable placement spell"; spell.cardType = CardType.Spell;
            spell.targetRequirement = TargetRequirement.Self; spell.manaCost = 1;
            one.CurrentMana = 10; one.MaxMana = 10;
            hand.AddCardToHand(minion); var card = hand.Hand.Single();
            AtomicReject(hand, card, context, -1, "negative board index");
            AtomicReject(hand, card, context, 1, "index beyond an empty board");
            AtomicReject(hand, card, context, int.MaxValue, "overflow-sized board index");
            Check(hand.PlayCard(card, context, boardPosition: 0) && one.BoardMinions.Count == 1,
                "Explicit zero insertion on an empty board failed");
            var first = one.BoardMinions[0];
            hand.AddCardToHand(minion);
            Check(hand.PlayCard(hand.Hand.Single(), context), "Existing append caller failed");
            var last = one.BoardMinions[1];
            Check(one.BoardMinions[0] == first, "Omitted position changed existing append order");
            hand.AddCardToHand(minion); card = hand.Hand.Single();
            AtomicReject(hand, card, context, 3, "index beyond a populated board");
            Check(hand.PlayCard(card, context, boardPosition: 1), "Valid middle insertion rejected");
            var middle = one.BoardMinions[1];
            Check(one.BoardMinions[0] == first && one.BoardMinions[2] == last && middle != first && middle != last,
                "Middle insertion replaced, duplicated or reordered existing minions");
            hand.AddCardToHand(spell); var spellCard = hand.Hand.Single();
            AtomicReject(hand, spellCard, context, 0, "spell with an explicit board index");
            hand.Hand.Clear();
            while (one.BoardMinions.Count < 7) one.BoardMinions.Add(new Minion("Cap fixture", 0, 5));
            hand.AddCardToHand(minion); card = hand.Hand.Single(); one.CurrentMana = 10;
            AtomicReject(hand, card, context, 3, "chosen position bypassing seven-minion cap");

            // Exercise a real adjacency effect against the chosen order, rather than
            // asserting only list contents or reimplementing neighbor selection.
            one.BoardMinions.Clear(); hand.Hand.Clear(); one.CurrentMana = 10;
            var outerLeft = new Minion("Unchanged outer left", 0, 5);
            var nearLeft = new Minion("Chosen left neighbor", 0, 5);
            var nearRight = new Minion("Chosen right neighbor", 0, 5);
            var outerRight = new Minion("Unchanged outer right", 0, 5);
            one.BoardMinions.AddRange(new[] { outerLeft, nearLeft, nearRight, outerRight });
            hand.AddCardToHand(minion);
            Check(hand.PlayCard(hand.Hand.Single(), context, boardPosition: 2), "Adjacency placement rejected");
            var inserted = one.BoardMinions[2];
            var cone = ScriptableObject.CreateInstance<ConeOfColdEffect>(); created.Add(cone); cone.damageAmount = 1;
            Check(cone.GetAffectedMinions(context, new Target(inserted), two).SequenceEqual(new[] { nearLeft, inserted, nearRight }),
                "Actual Cone of Cold did not use the chosen neighbors");
            cone.Execute(context, new Target(inserted), two);
            Check(new[] { nearLeft, inserted, nearRight }.All(m => m.CurrentHealth == 4 && m.IsFrozen) &&
                new[] { outerLeft, outerRight }.All(m => m.CurrentHealth == 5 && !m.IsFrozen),
                "Chosen placement changed the wrong characters in a real adjacency effect");
        }
        finally { foreach (var item in created) if (item != null) UnityEngine.Object.Destroy(item); }
    }
    static async Task Begin(EffectTester e, bool opponent)
    {
        e.frontEnd.ShowMenu(); e.manualControlMode = true; e.turnDurationSeconds = 75;
        e.startingPlayer = StartingPlayerSelection.PlayerOne;
        e.frontEnd.Play(); e.confirmMulliganButton.onClick.Invoke();
        await Until(() => !e.ActionEffectsBusy && !e.handDisplay.drawPresentation.IsBusy,
            "Opening draw did not finish before placement");
        var owner = opponent ? e.opponentFaceView.Player : e.faceView.Player;
        if (Field<TurnManager>(e, "turnManager").CurrentPlayer != owner)
        {
            await Until(() => !e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning,
                "End Turn remained in transition");
            e.endTurnButton.onClick.Invoke();
            await Until(() => Field<TurnManager>(e, "turnManager").CurrentPlayer == owner && !e.ActionEffectsBusy,
                "Manual turn change did not enable the chosen player's real hand");
        }
    }
    static void Drag(CardView view, Vector2 destination)
    {
        var pointer = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left, pointerId = -1, position = view.transform.position,
            pointerDrag = view.gameObject
        };
        ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.beginDragHandler);
        pointer.position = destination;
        ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.endDragHandler);
    }
    static async Task Drags(EffectTester e, bool opponent)
    {
        await Begin(e, opponent);
        var owner = opponent ? e.opponentFaceView.Player : e.faceView.Player;
        var hand = Field<PlayerHand>(e, opponent ? "playerTwoHand" : "playerOneHand");
        var display = opponent ? e.opponentBoardDisplay : e.boardDisplay;
        var handDisplay = opponent ? e.opponentHandDisplay : e.handDisplay;
        var data = e.cardPool.First(c => c.cardType == CardType.Minion && c.onPlayEffect == null);
        var heldFixtures = new List<MinionView>();
        try
        {
            for (int slot = 0; slot < 3; slot++)
            {
                owner.BoardMinions.Clear(); (opponent ? e.faceView : e.opponentFaceView).Player.BoardMinions.Clear();
                var left = new Minion("Placement existing left", 0, 5, false, data.artwork);
                var right = new Minion("Placement existing right", 0, 5, false, data.artwork);
                owner.BoardMinions.Add(left); owner.BoardMinions.Add(right);
                MinionView held = null;
                if (slot == 1)
                {
                    var dead = new Minion("Held dead placement exclusion", 0, 1, false, data.artwork);
                    owner.BoardMinions.Insert(1, dead); Refresh(e); Canvas.ForceUpdateCanvases(); await Frame();
                    held = display.GetViewTransform(dead).GetComponent<MinionView>();
                    held.BeginHold(30); heldFixtures.Add(held); dead.CurrentHealth = 0; owner.BoardMinions.Remove(dead);
                }
                owner.CurrentMana = owner.MaxMana = 10;
                hand.Hand.Clear(); hand.AddCardToHand(data); var card = hand.Hand.Single();
                Refresh(e); Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)display.boardPanel); await Frame();
                var bounds = display.GetPanelScreenBounds();
                float xLeft = display.GetViewTransform(left).position.x, xRight = display.GetViewTransform(right).position.x;
                Check(xRight > xLeft + 1, "Actual board list did not lay out left-to-right for " + (opponent ? "Player Two" : "Player One"));
                float gap = xRight - xLeft;
                float dropX = slot == 0 ? Mathf.Max(bounds.xMin + 5, xLeft - gap * .6f) :
                    slot == 2 ? Mathf.Min(bounds.xMax - 5, xRight + gap * .6f) : (xLeft + xRight) * .5f;
                Check(display.GetInsertionPosition(owner.BoardMinions, dropX) == slot,
                    "Placement query included held dead/stale views or ignored screen-space order");
                var view = handDisplay.handPanel.GetComponentsInChildren<CardView>().Single(v => v.Card == card);
                int mana = owner.CurrentMana; int events = 0;
                Action<CardInstance, Target> resolved = (_, __) => events++;
                hand.CardResolved += resolved;
                try { Drag(view, new Vector2(dropX, bounds.center.y)); }
                finally { hand.CardResolved -= resolved; }
                Check(!hand.Hand.Contains(card) && owner.CurrentMana == mana - data.manaCost && events == 1,
                    "Real left-pointer placement did not resolve exactly once: side=" + opponent + ", slot=" + slot);
                var summoned = owner.BoardMinions.Single(m => m != left && m != right);
                var expected = new List<Minion> { left, right }; expected.Insert(slot, summoned);
                Check(owner.BoardMinions.SequenceEqual(expected), "Real drag ignored chosen left/middle/right slot");
                await Frame(); Canvas.ForceUpdateCanvases();
                Check(owner.BoardMinions.Select(display.GetViewTransform).All(t => t != null),
                    "Placement did not refresh all actual source minion views");
                if (held != null) { held.EndHold(); UnityEngine.Object.Destroy(held.gameObject); }
            }
        }
        finally
        {
            foreach (var held in heldFixtures)
                if (held != null) { held.EndHold(); UnityEngine.Object.Destroy(held.gameObject); }
        }
    }
    public static async Task<string> Main(int scenario = -1)
    {
        Check(scenario >= -1 && scenario <= 2, "Scenario must be -1, 0, 1 or 2");
        if (scenario == 0) { Rules(); return "Placement rules passed: invalid-index atomicity/events, empty/middle/default append, seven-minion cap, actual Cone adjacency. No live match changed."; }
        Check(EditorApplication.isPlaying, "Play mode required for actual placement drags");
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        bool oldManual = e.manualControlMode; float oldDuration = e.turnDurationSeconds; float oldScale = Time.timeScale;
        var oldStartingPlayer = e.startingPlayer;
        try
        {
            Time.timeScale = 1;
            if (scenario == -1) Rules();
            if (scenario == -1 || scenario == 1) await Drags(e, false);
            if (scenario == -1 || scenario == 2) await Drags(e, true);
            return "Placement scenario " + scenario + " passed: actual left-pointer drops before/between/after living minions for " +
                (scenario == 1 ? "Player One" : scenario == 2 ? "Player Two" : "both players, plus isolated rules/adjacency") +
                "; held dead views excluded; one card/mana/event resolution per drop. Disposable fixtures only, no assets or scene saved.";
        }
        finally
        {
            Time.timeScale = oldScale; e.manualControlMode = oldManual; e.turnDurationSeconds = oldDuration;
            e.startingPlayer = oldStartingPlayer;
            e.frontEnd.ShowMenu();
        }
    }
}
