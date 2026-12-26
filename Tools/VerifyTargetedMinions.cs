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
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Disposable Play mode or instrumented player only. No catalogue, asset or save edits.
public static class VerifyTargetedMinions
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static T Field<T>(EffectTester e, string name) => (T)typeof(EffectTester).GetField(name, Private).GetValue(e);
    static void Check(bool ok, string reason)
    {
        if (!ok) throw new InvalidOperationException(reason);
    }
    static async Task Until(Func<bool> ready, string reason)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!ready())
        {
            Check(timer.Elapsed.TotalSeconds < 45, reason);
            await Task.Delay(15);
        }
    }
    static Task Settle()
    {
        // A continuation can run on either side of LateUpdate. Allow one complete frame.
        int frame = Time.frameCount;
        return Until(() => Time.frameCount >= frame + 2, "Targeting frame did not complete");
    }
    static void Refresh(EffectTester e)
    {
        typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(e, null);
        Canvas.ForceUpdateCanvases();
    }
    static void Drop(CardView view, Vector2 point)
    {
        var pointer = new PointerEventData(EventSystem.current)
        {
            pointerId = -1, button = PointerEventData.InputButton.Left,
            position = view.transform.position, pointerDrag = view.gameObject
        };
        ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.beginDragHandler);
        pointer.position = point;
        ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.endDragHandler);
    }
    static PointerEventData Press(Button button, int id = -1)
    {
        var pointer = new PointerEventData(EventSystem.current)
        {
            pointerId = id, button = PointerEventData.InputButton.Left, eligibleForClick = true,
            position = button.transform.position, pointerPress = button.gameObject,
            pointerCurrentRaycast = new RaycastResult { gameObject = button.gameObject }
        };
        Check(ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerDownHandler), "No target press handler");
        return pointer;
    }
    static void Release(PointerEventData pointer)
    {
        var target = pointer.pointerPress;
        ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerUpHandler);
        Check(ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerClickHandler), "No target click handler");
    }

    // Start on the requested player's settled manual turn. The same cases run in Linux builds.
    public static async Task<string> CheckSeat(EffectTester e, bool opponent)
    {
        Check(e.manualControlMode && e.IsOpponentTurn == opponent && e.TurnTimerActive && !e.ActionEffectsBusy,
            "Expected the requested manual turn after opening and draw");
        var hand = Field<PlayerHand>(e, opponent ? "playerTwoHand" : "playerOneHand");
        var panel = (opponent ? e.opponentHandDisplay : e.handDisplay).handPanel;
        var row = opponent ? e.opponentBoardDisplay : e.boardDisplay;
        var other = opponent ? e.boardDisplay : e.opponentBoardDisplay;
        var face = opponent ? e.opponentFaceView : e.faceView;
        var foe = opponent ? e.faceView : e.opponentFaceView;
        var actor = hand.CorePlayer;
        var enemy = foe.Player;
        var combat = Field<CombatInputController>(e, "combatInputController");
        var ribbon = e.targetingRibbon;
        var originalHand = hand.Hand.ToArray();
        var allies = actor.BoardMinions.ToArray();
        var enemies = enemy.BoardMinions.ToArray();
        var mana = actor.CurrentMana;
        var usedPower = actor.HasUsedHeroPowerThisTurn;
        var ownHealth = actor.Health;
        var enemyHealth = enemy.Health;
        var ownArmor = actor.Armor;
        var enemyArmor = enemy.Armor;
        var data = ScriptableObject.CreateInstance<CardData>();
        var hit = ScriptableObject.CreateInstance<DealDamageEffect>();
        int resolved = 0, played = 0;
        CardInstance spent = null;
        Minion incoming = null;
        MinionView centre = null;
        bool captured = false;
        IReadOnlyList<Minion> hits = null;
        void Resolved(CardInstance card, Target target)
        {
            resolved++;
            spent = card;
            if (card.Data.onPlayEffect is IAreaDamageEffect) incoming = actor.BoardMinions[1];
        }
        void Played(CardInstance card, IReadOnlyList<Minion> affected)
        {
            played++;
            hits = affected;
            if (incoming != null)
                captured = incoming.IsDead && row.GetViewTransform(incoming) == null &&
                    centre != null && centre.IsHeld && e.areaSpellAnimator.IsBusy;
        }
        hand.CardResolved += Resolved;
        hand.CardPlayed += Played;
        try
        {
            hit.damageAmount = 1;
            data.cardName = "Disposable targeted minion";
            data.artwork = e.cardPool.First(c => c.cardType == CardType.Minion && c.artwork != null).artwork;
            data.cardType = CardType.Minion;
            data.manaCost = 2;
            data.health = 3;
            data.onPlayEffect = hit;
            data.targetRequirement = TargetRequirement.AnyMinion;
            actor.CurrentMana = 10;
            actor.HasUsedHeroPowerThisTurn = false;
            actor.Armor = enemy.Armor = 0;
            actor.BoardMinions.Clear();
            enemy.BoardMinions.Clear();
            hand.Hand.Clear();
            hand.AddCardToHand(data);
            hand.AddCardToHand(data);
            var twin = hand.Hand[0];
            var chosen = hand.Hand[1];
            CardView View(CardInstance card) => panel.GetComponentsInChildren<CardView>().Single(v => v.Card == card);
            Button TargetButton(BoardDisplay board, Minion m) => board.GetViewTransform(m).GetComponent<MinionView>().button;
            void Unspent(string reason)
            {
                Check(resolved == 0 && played == 0 && hand.Hand.SequenceEqual(new[] { twin, chosen }) &&
                    actor.CurrentMana == 10 && !actor.HasUsedHeroPowerThisTurn && combat.SelectedAttacker == null, reason);
            }
            Refresh(e);
            await Settle();
            Drop(View(chosen), row.GetPanelScreenBounds().center);
            Check(!e.MinionTargetPending && !ribbon.Visible && actor.BoardMinions.Count == 0,
                "A minion offered itself as its only legal target");

            var left = new Minion("Ready ally", 2, 4, false, data.artwork, true);
            var right = new Minion("Other ally", 0, 4, false, data.artwork);
            var victim = new Minion("Lethal target", 0, 1, false, data.artwork);
            enemy.BoardMinions.Add(victim);
            Refresh(e);
            await Settle();
            Drop(View(chosen), row.GetPanelScreenBounds().center);
            Check(e.MinionTargetPending, "A sole legal choice skipped targeting");
            Release(Press(TargetButton(other, victim)));
            victim.CurrentHealth = 0;
            await Settle();
            Check(!e.MinionTargetPending && !ribbon.Visible && enemy.BoardMinions.Single() == victim,
                "Death of the only target failed to cancel or ran the post-action sweep");
            Unspent("A queued target died before commit");
            victim.CurrentHealth = 1;
            actor.BoardMinions.AddRange(new[] { left, right });
            Refresh(e);
            await Settle();
            Drop(View(chosen), other.GetPanelScreenBounds().center);
            Check(!e.MinionTargetPending, "Enemy row accepted a placement");
            void Stage()
            {
                var middle = (row.GetViewTransform(left).position + row.GetViewTransform(right).position) / 2;
                Drop(View(chosen), middle);
                Check(e.MinionTargetPending && ribbon.Visible && !e.HasVisibleActions && e.endTurnButton.interactable &&
                    !Field<CardDragResolver>(e, "cardDragResolver").DragInProgress && !View(twin).CanDragForPresentation,
                    "Drop failed to hand input from drag to targeting");
                Unspent("Placement changed the hand or spent resources");
            }

            Stage();
            var stale = Press(TargetButton(row, left));
            e.CancelPendingInput();
            Release(stale);
            await Settle();
            Check(!e.MinionTargetPending && !ribbon.Visible && e.HasVisibleActions && View(twin).CanDragForPresentation,
                "Cancellation lost normal input or let a stale release select an attacker");
            Unspent("Cancelled press triggered combat");

            Stage();
            stale = Press(opponent ? e.opponentHeroPowerButton : e.heroPowerButton);
            ribbon.CancelRequested.Invoke();
            Release(stale);
            Check(!e.MinionTargetPending && !ribbon.Visible && !Field<bool>(e, "powerPending"),
                "Cancelled power press started targeting");
            Unspent("A stale power press spent mana");

            Stage();
            typeof(EffectTester).GetMethod("OnApplicationFocus", Private).Invoke(e, new object[] { false });
            Check(!e.MinionTargetPending && !ribbon.Visible, "Focus loss left a pending play");
            Unspent("Focus loss committed a play");

            Stage();
            View(chosen).gameObject.SetActive(false);
            await Settle();
            Check(!e.MinionTargetPending && !ribbon.Visible, "Missing hand view left targeting active");
            Refresh(e);
            await Settle();
            Unspent("Losing the source spent the card");

            Stage();
            stale = Press(TargetButton(other, victim));
            e.CancelPendingInput();
            Stage();
            Release(stale);
            Release(Press(TargetButton(other, victim), 77));
            Release(Press(foe.button));
            (opponent ? e.opponentHeroPowerButton : e.heroPowerButton).onClick.Invoke();
            await Settle();
            Check(e.MinionTargetPending && !Field<bool>(e, "powerPending") && victim.CurrentHealth == 1,
                "Stale press, foreign pointer, invalid hero or competing power hijacked targeting");
            Unspent("Invalid choice consumed resources");
            actor.BoardMinions.Reverse();
            await Settle();
            Check(!e.MinionTargetPending && !ribbon.Visible, "An in-range slot survived a reordered row");
            actor.BoardMinions.Reverse();
            Stage();
            actor.CurrentMana = 0;
            await Settle();
            Check(!e.MinionTargetPending, "A now-unaffordable play stayed armed");
            actor.CurrentMana = 10;
            Stage();
            hand.Hand[1] = new CardInstance(data);
            await Settle();
            Check(!e.MinionTargetPending, "An identical replacement took over the selected copy");
            hand.Hand[1] = chosen;
            Stage();
            var newer = new object();
            ribbon.ShowOwned(newer, () => face.transform, null, null);
            await Settle();
            Check(!e.MinionTargetPending && ribbon.Visible && ribbon.source == face.transform,
                "Losing the ribbon left input blocked or hid a newer owner");
            ribbon.HideOwned(newer);

            Stage();
            Release(Press(TargetButton(other, victim)));
            e.CancelPendingInput();
            await Settle();
            Unspent("Cancellation lost to a queued target in the same frame");
            Stage();
            Release(Press(TargetButton(other, victim)));
            enemy.BoardMinions.Clear();
            await Settle();
            Check(e.MinionTargetPending && victim.CurrentHealth == 1, "Detached target consumed or redirected a click");
            e.CancelPendingInput();
            enemy.BoardMinions.Add(victim);
            Unspent("A detached target committed a play");
            Stage();
            // A hand refresh must find the exact copy again despite a changed index.
            hand.Hand.Reverse();
            Refresh(e);
            ribbon.PreviewPointer = other.GetViewTransform(victim).position;
            await Settle();
            Check(e.MinionTargetPending && ribbon.source == View(chosen).transform &&
                ribbon.HoverValid && ribbon.HoverTarget?.TargetMinion == victim,
                "Refreshing views invalidated the choice or lost valid target feedback");
            var button = TargetButton(other, victim);
            Release(Press(button));
            Release(Press(button));
            await Settle();
            Check(!e.MinionTargetPending && !ribbon.Visible && spent == chosen && resolved == 1 && played == 1 &&
                hand.Hand.Single() == twin && actor.CurrentMana == 8 && actor.BoardMinions.Count == 3 &&
                actor.BoardMinions[0] == left && actor.BoardMinions[2] == right && victim.IsDead &&
                enemy.BoardMinions.Count == 0, "Middle placement, exact copy, single commit or lethal cleanup failed");

            // Test an empty gap and a seventh slot with both types of hero target.
            actor.BoardMinions.Clear();
            data.targetRequirement = TargetRequirement.Friendly;
            Refresh(e);
            await Settle();
            Drop(View(twin), row.GetPanelScreenBounds().center);
            Release(Press(foe.button));
            await Settle();
            Check(e.MinionTargetPending && resolved == 1, "Friendly accepted an enemy hero");
            Release(Press(face.button));
            await Settle();
            Check(actor.BoardMinions.Count == 1 && resolved == 2 && played == 2 && actor.Health == ownHealth - 1,
                "Friendly hero click missed the empty row");
            data.targetRequirement = TargetRequirement.Any;
            hand.AddCardToHand(data);
            var last = hand.Hand.Single();
            for (int i = 1; i < 7; i++) actor.BoardMinions.Add(new Minion("Occupied", 0, 3, false, data.artwork));
            Refresh(e);
            await Settle();
            Drop(View(last), row.GetPanelScreenBounds().center);
            Check(!e.MinionTargetPending && resolved == 2, "A full row accepted a targeted play");
            actor.BoardMinions.RemoveAt(6);
            Refresh(e);
            await Settle();
            var bounds = row.GetPanelScreenBounds();
            Drop(View(last), new Vector2(bounds.xMax - 5, bounds.center.y));
            Release(Press(foe.button));
            await Settle();
            Check(!e.MinionTargetPending && actor.BoardMinions.Count == 7 && actor.BoardMinions[6].MinionName == data.cardName &&
                hand.Hand.Count == 0 && actor.CurrentMana == 4 && enemy.Health == enemyHealth - 1 && resolved == 3 && played == 3,
                "Seventh slot or Any hero target failed");

            // The summon dies before it has a view. The existing lethal centre still needs its hold.
            actor.BoardMinions.Clear();
            var a = new Minion("Displaced neighbour", 0, 3, false, data.artwork);
            var b = new Minion("Centre", 0, 1, false, data.artwork);
            var c = new Minion("Right neighbour", 0, 3, false, data.artwork);
            actor.BoardMinions.AddRange(new[] { a, b, c });
            data.targetRequirement = TargetRequirement.AnyMinion;
            data.onPlayEffect = e.cardPool.Single(card => card.cardName == "Cone of Cold").onPlayEffect;
            data.spellSchool = SpellSchool.Frost;
            data.health = 1;
            hand.AddCardToHand(data);
            Refresh(e);
            await Settle();
            centre = row.GetViewTransform(b).GetComponent<MinionView>();
            var gap = (row.GetViewTransform(a).position + centre.transform.position) * .5f;
            Drop(View(hand.Hand.Single()), gap);
            Check(e.MinionTargetPending, "Area minion did not enter targeting");
            Release(Press(centre.button));
            await Settle();
            Check(captured && b.IsDead, "Missing summon view disrupted area capture");
            await Until(() => !e.ActionEffectsBusy && centre == null, "Area hold or animation did not finish");
            Check(hits != null && hits.SequenceEqual(new[] { incoming, b, c }) &&
                actor.BoardMinions.SequenceEqual(new[] { a, c }) && a.CurrentHealth == 3 && !a.IsFrozen &&
                c.CurrentHealth == 2 && c.IsFrozen && resolved == 4 && played == 4 &&
                actor.CurrentMana == 2 && hand.Hand.Count == 0, "Area placement hit the wrong neighbours or spent twice");
            return actor.PlayerName + " placement, cancellation, stale input, refresh, lethal, hero and area targets passed";
        }
        finally
        {
            hand.CardResolved -= Resolved;
            hand.CardPlayed -= Played;
            e.CancelPendingInput();
            hand.Hand.Clear(); hand.Hand.AddRange(originalHand);
            actor.BoardMinions.Clear(); actor.BoardMinions.AddRange(allies);
            enemy.BoardMinions.Clear(); enemy.BoardMinions.AddRange(enemies);
            actor.CurrentMana = mana;
            actor.HasUsedHeroPowerThisTurn = usedPower;
            actor.Health = ownHealth;
            enemy.Health = enemyHealth;
            actor.Armor = ownArmor;
            enemy.Armor = enemyArmor;
            Refresh(e);
            UnityEngine.Object.Destroy(data);
            UnityEngine.Object.Destroy(hit);
        }
    }

    // Run after the two seat fixtures, starting on a settled manual second turn.
    // Keep actual clock and End Turn dispatch, with only the deadline injected.
    public static async Task CheckTurnChanges(EffectTester e)
    {
        var card = ScriptableObject.CreateInstance<CardData>();
        var hit = ScriptableObject.CreateInstance<DealDamageEffect>();
        var one = Field<PlayerHand>(e, "playerOneHand");
        var two = Field<PlayerHand>(e, "playerTwoHand");
        int played = 0;
        void Observe(CardInstance copy, Target _) { if (copy.Data == card) played++; }
        one.CardResolved += Observe;
        two.CardResolved += Observe;
        try
        {
            card.cardName = "Disposable deadline minion";
            card.cardType = CardType.Minion;
            card.artwork = e.cardPool.First(c => c.cardType == CardType.Minion && c.artwork != null).artwork;
            card.targetRequirement = TargetRequirement.Any;
            card.manaCost = 1;
            card.health = 2;
            card.onPlayEffect = hit;
            async Task Queue(bool second)
            {
                var hand = second ? two : one;
                var panel = (second ? e.opponentHandDisplay : e.handDisplay).handPanel;
                hand.Hand.Clear();
                hand.AddCardToHand(card);
                Refresh(e);
                await Settle();
                Drop(panel.GetComponentsInChildren<CardView>().Single(),
                    (second ? e.opponentBoardDisplay : e.boardDisplay).GetPanelScreenBounds().center);
                Check(e.MinionTargetPending, "Could not stage play before turn change");
                Release(Press((second ? e.faceView : e.opponentFaceView).button));
            }
            async Task Ready(int turn)
            {
                await Until(() => e.TimedTurnNumber == turn && e.TurnTimerActive && !e.ActionEffectsBusy &&
                    !e.handDisplay.drawPresentation.IsBusy && !e.opponentHandDisplay.drawPresentation.IsBusy &&
                    !e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning,
                    "Turn change or presentation stuck");
            }
            int before = e.TimedTurnNumber;
            await Queue(true);
            int mana = two.CorePlayer.CurrentMana;
            Field<TurnClock>(e, "turnClock").Advance(e.TurnTimeRemaining + 1);
            await Ready(before + 1);
            Check(!e.MinionTargetPending && !e.targetingRibbon.Visible && played == 0 &&
                two.Hand.Single().Data == card && two.CorePlayer.CurrentMana == mana, "Expiry lost to the queued click");

            // A synchronous AI pass can give the same actor another turn.
            e.manualControlMode = false;
            two.Hand.Clear();
            two.CorePlayer.MaxMana = 0;
            two.Deck[0] = new CardInstance(e.cardPool.First(c => c.manaCost > 2));
            await Queue(false);
            var exact = one.Hand.Single();
            e.endTurnButton.onClick.Invoke();
            await Ready(before + 3);
            Check(!e.MinionTargetPending && !e.targetingRibbon.Visible && !e.IsOpponentTurn &&
                played == 0 && one.Hand.Contains(exact), "Pending choice survived an AI return");

            await Queue(false);
            e.frontEnd.ShowMenu();
            await Settle();
            Check(!e.MinionTargetPending && !e.targetingRibbon.Visible && !e.TurnTimerActive &&
                played == 0 && one.Hand.Single().Data == card, "Menu exit committed a pending play");
        }
        finally
        {
            e.CancelPendingInput();
            one.CardResolved -= Observe;
            two.CardResolved -= Observe;
            one.Hand.RemoveAll(c => c.Data == card);
            two.Hand.RemoveAll(c => c.Data == card);
            UnityEngine.Object.Destroy(card);
            UnityEngine.Object.Destroy(hit);
        }
    }

#if UNITY_EDITOR
    public static async Task<string[]> Main()
    {
        Check(EditorApplication.isPlaying, "Requires a disposable Play mode session");
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        var manual = e.manualControlMode;
        var first = e.startingPlayer;
        var duration = e.turnDurationSeconds;
        try
        {
            e.manualControlMode = true;
            e.startingPlayer = StartingPlayerSelection.PlayerOne;
            e.turnDurationSeconds = 180;
            await MatchReadiness.Begin(e);
            var one = await CheckSeat(e, false);
            await MatchReadiness.EndTurnReady(e);
            e.endTurnButton.onClick.Invoke();
            await Until(() => e.IsOpponentTurn && MatchReadiness.Idle(e), "Manual second turn did not settle");
            await MatchReadiness.EndTurnReady(e);
            var two = await CheckSeat(e, true);
            await CheckTurnChanges(e);
            return new[] { one, two, "Expiry, End Turn through an AI return and menu exit cancelled queued clicks" };
        }
        finally
        {
            e.manualControlMode = manual;
            e.startingPlayer = first;
            e.turnDurationSeconds = duration;
            e.frontEnd.ShowMenu();
        }
    }
#endif
}
