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

// Focused disposable fixtures, including explicit hand/board/mana/deadline staging.
// This is not the ordinary-match smoke in ObserveMatchParity. Never save fixtures.
public static class VerifyMatchFlowParity
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static T Field<T>(EffectTester e, string name) => (T)typeof(EffectTester).GetField(name, Private).GetValue(e);
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static PlayerHand Hand(EffectTester e, bool two = false) => Field<PlayerHand>(e, two ? "playerTwoHand" : "playerOneHand");
    static void Refresh(EffectTester e) => typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(e, null);
    static void Tick(EffectTester e) => typeof(EffectTester).GetMethod("Update", Private).Invoke(e, null);
    static bool Pending(EffectTester e) => Field<GameManager>(e, "gameManager").OpponentTurnPendingCompletion;
    static async Task Until(Func<bool> done, string failure, int timeout = 90000)
    {
        var wall = System.Diagnostics.Stopwatch.StartNew();
        while (!done()) { if (wall.ElapsedMilliseconds > timeout) throw new Exception(failure); await Task.Delay(20); }
    }
    static Task Settle(EffectTester e) =>
        Until(() => MatchReadiness.Idle(e), "Presentation/handoff did not settle");

    static Task Open(EffectTester e, StartingPlayerSelection first, bool manual)
    {
        e.startingPlayer = first;
        e.manualControlMode = manual;
        return MatchReadiness.Open(e);
    }

    static Task BeginHumanTurn(EffectTester e, bool manual)
    {
        e.startingPlayer = StartingPlayerSelection.PlayerOne;
        e.manualControlMode = manual;
        return MatchReadiness.Begin(e);
    }
    static int CoinCount(PlayerHand hand, EffectTester e) => hand.Hand.Concat(hand.Deck).Count(c => c.Data == e.coinCard);
    static int RegularCount(PlayerHand hand, EffectTester e) => hand.Hand.Concat(hand.Deck).Count(c => c.Data != e.coinCard);

    static async Task Openings(EffectTester e, List<string> results)
    {
        foreach (var first in new[] { StartingPlayerSelection.PlayerOne, StartingPlayerSelection.PlayerTwo })
        {
            await Open(e, first, true);
            int openingFrame=Time.frameCount;
            await Until(()=>Time.frameCount!=openingFrame,"Mulligan graphics did not register for raycasts");
            var one = Hand(e); var two = Hand(e, true); bool humanFirst = first == StartingPlayerSelection.PlayerOne;
            var starter = humanFirst ? one : two; var second = humanFirst ? two : one;
            var turns = Field<TurnManager>(e, "turnManager");
            Check(turns.CurrentPlayer == starter.CorePlayer && turns.TurnNumber == 1, "Forced starter was ignored");
            Check(starter.Hand.Count == 3 && second.Hand.Count == 4 && RegularCount(one, e) == 30 && RegularCount(two, e) == 30,
                "Opening is not 3/4 cards drawn from separate thirty-card decks");
            Check(CoinCount(one, e) == 0 && CoinCount(two, e) == 0, "Coin was available during mulligan");
            Check(starter.CorePlayer.CurrentMana == 1 && second.CorePlayer.CurrentMana == 0, "Opening mana belongs to the wrong starter");
            Check(!e.TurnTimerActive, "Mulligan is consuming a playable-turn clock");
            Canvas.ForceUpdateCanvases();
            var views = e.mulliganPanel.GetComponentsInChildren<CardView>();
            Check(views.Length == (humanFirst ? 3 : 4), "Human mulligan row has the wrong number of actual cards");
            var dealt = one.Hand.ToArray();
            CardInstance returned = null;
            if (!humanFirst)
            {
                var row = views.OrderBy(v => v.transform.position.x).ToArray();
                Check(row.Zip(row.Skip(1), (a, b) => b.transform.position.x - a.transform.position.x).All(gap => gap > 1),
                    "Four-card human mulligan positions overlap at the same center");
                foreach (var view in row)
                {
                    var pointer = new PointerEventData(EventSystem.current) { position = view.transform.position };
                    var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
                    Check(hits.Select(h => h.gameObject.GetComponentInParent<CardView>()).FirstOrDefault(v => v != null) == view,
                        "A four-card mulligan center is not reachable through the real UI raycast");
                }
                returned = row[0].Card;
                var click = new PointerEventData(EventSystem.current)
                {
                    button = PointerEventData.InputButton.Left,
                    position = row[0].transform.position
                };
                Check(ExecuteEvents.Execute(row[0].button.gameObject, click, ExecuteEvents.pointerClickHandler),
                    "Mulligan card has no pointer handler");
            }
            // Reproduce the frame boundary where the board wait elapsed just
            // before the Coin's final LateUpdate. Restore normal timing for input.
            float previousDelta = Time.captureDeltaTime;
            try
            {
                if (!humanFirst) Time.captureFramerate = 30;
                await MatchReadiness.ConfirmAndSettle(e);
            }
            finally { Time.captureDeltaTime = previousDelta; }
            Check(starter.Hand.Count == 4 && second.Hand.Count == 5 && starter.Deck.Count == 26 && second.Deck.Count == 26,
                "First actual starter draw or separate second-player Coin changed opening counts");
            Check(CoinCount(starter, e) == 0 && CoinCount(second, e) == 1 && RegularCount(one, e) == 30 && RegularCount(two, e) == 30,
                "Coin replaced a regular card or went to the starting player");
            Check(starter.Hand.Concat(starter.Deck).Count() == 30 && second.Hand.Concat(second.Deck).Count() == 31,
                "Second player's extra Coin is not a thirty-first total instance");
            Check(dealt.Where(card => card != returned).All(one.Hand.Contains), "A kept card was lost during mulligan");
            if (returned != null)
                Check(!one.Hand.Contains(returned) && one.Deck.Contains(returned),
                    "The selected copy must return to the deck after drawing a replacement");
            Check(turns.CurrentPlayer == starter.CorePlayer && starter.CorePlayer.MaxMana == 1 && second.CorePlayer.MaxMana == 0,
                "Confirm changed the forced first turn or gave the nonstarter mana");
            await MatchReadiness.PassOpeningTurn(e);
            results.Add(first + " passed opening counts, Coin, starter draw, mana and End Turn after " +
                (humanFirst ? "keep-all" : "one human replacement"));
        }
    }

    static async Task RandomOpenings(EffectTester e, List<string> results)
    {
        int oneStarts = 0, twoStarts = 0;
        for (int i = 0; i < 12; i++)
        {
            await Open(e, StartingPlayerSelection.Random, true);
            var turns = Field<TurnManager>(e, "turnManager");
            bool one = turns.CurrentPlayer == e.faceView.Player;
            Check(one || turns.CurrentPlayer == e.opponentFaceView.Player, "Random start chose a nonmatch player");
            if (one) oneStarts++; else twoStarts++;
            Check(Hand(e).Hand.Count == (one ? 3 : 4) && Hand(e, true).Hand.Count == (one ? 4 : 3) &&
                CoinCount(Hand(e), e) == 0 && CoinCount(Hand(e, true), e) == 0, "Random opening did not follow its selected starter");
        }
        // A fair selector can legitimately produce twelve equal outcomes. Report the
        // sample without a flaky statistical assertion or an artificially forced seed.
        results.Add($"Twelve random normal openings valid: PlayerOne={oneStarts}, PlayerTwo={twoStarts}; distribution reported without a chance-based pass criterion");
    }

    static async Task AreaDeadline(EffectTester e, List<string> results)
    {
        await BeginHumanTurn(e, true);
        var owner = e.faceView.Player; var enemy = e.opponentFaceView.Player;
        owner.BoardMinions.Clear(); enemy.BoardMinions.Clear();
        var art = e.cardPool.First(c => c.artwork != null).artwork;
        var target = new Minion("Focused area target", 1, 20, false, art); enemy.BoardMinions.Add(target);
        var hand = Hand(e); hand.Hand.Clear();
        var area = e.cardPool.First(c => c.cardName == "Flamestrike" && c.onPlayEffect is IAreaDamageEffect);
        hand.AddCardToHand(area); owner.CurrentMana = owner.MaxMana = 10; Refresh(e); Canvas.ForceUpdateCanvases();
        var view = e.handDisplay.handPanel.GetComponentsInChildren<CardView>().Single(v => v.Card.Data == area);
        var pointer = new PointerEventData(EventSystem.current) { pointerId = -1, button = PointerEventData.InputButton.Left, position = view.transform.position };
        view.OnBeginDrag(pointer); pointer.position = e.boardDisplay.GetPanelScreenBounds().center;
        view.OnDrag(pointer); view.OnEndDrag(pointer);
        Check(hand.Hand.Count == 0 && target.CurrentHealth == 20 - ((IAreaDamageEffect)area.onPlayEffect).DamageAmount,
            "Actual area spell drag did not resolve exactly once");
        Check(e.areaSpellAnimator.IsBusy && e.ActionEffectsBusy && !e.endTurnButton.interactable,
            "Accepted area stage did not lock action/End Turn input");
        int turn = e.TimedTurnNumber; e.endTurnButton.onClick.Invoke();
        Check(e.TimedTurnNumber == turn && !Field<CardDragResolver>(e, "cardDragResolver").CanPlayerOneDrag() &&
            !Field<GameManager>(e, "gameManager").CanUseHeroPower(owner), "Area presentation accepted a new action or End Turn");
        int expiries = 0; Action elapsed = () => expiries++; e.TurnTimerElapsed += elapsed;
        try
        {
            Field<TurnClock>(e, "turnClock").Advance(e.TurnTimeRemaining + 1); Tick(e); Tick(e);
            Check(expiries == 1 && e.TurnTimeExpired && e.TimedTurnNumber == turn && e.areaSpellAnimator.IsBusy,
                "Busy area deadline advanced early or repeated its expiry event");
            await Until(() => e.TimedTurnNumber == turn + 1, "Area cleanup never released expired manual turn");
            Check(!e.areaSpellAnimator.IsBusy && !e.ActionEffectsBusy && expiries == 1 && !e.TurnTimeExpired,
                "Deadline advanced before area cleanup, duplicated advancement, or poisoned the next timer");
            Tick(e); Check(e.TimedTurnNumber == turn + 1 && expiries == 1, "Area deadline advanced more than once");
        }
        finally { e.TurnTimerElapsed -= elapsed; }
        await Settle(e);
        results.Add("Real Flamestrike drag locks new actions/End Turn; injected busy expiry fires once and advances only after area-stage cleanup");
    }

    static async Task OpponentQueue(EffectTester e, List<string> results)
    {
        await BeginHumanTurn(e, false);
        var one = e.faceView.Player; var two = e.opponentFaceView.Player;
        one.BoardMinions.Clear(); two.BoardMinions.Clear();
        var art = e.cardPool.First(c => c.artwork != null).artwork;
        var a = new Minion("Focused AI attacker A", 2, 20, false, art);
        var b = new Minion("Focused AI attacker B", 1, 20, false, art);
        a.ResetForNewTurn(); b.ResetForNewTurn(); two.BoardMinions.Add(a); two.BoardMinions.Add(b);
        var hand = Hand(e, true); hand.Hand.Clear();
        var fire = e.cardPool.First(c => c.cardName == "Fireball"); hand.AddCardToHand(fire);
        two.MaxMana = 3; two.CurrentMana = 3; Refresh(e); Canvas.ForceUpdateCanvases();
        int damage = CardDamage.GetAmount(fire.onPlayEffect, two); int health = one.Health;
        int attacks = 0; Action<Minion, Target> accepted = (_, target) => attacks++;
        Field<HearthstoneClone.AI.AIController>(e, "aiController").AttackResolved += accepted;
        try
        {
            e.endTurnButton.onClick.Invoke();
            Check(e.TimedTurnNumber == 2 && e.IsOpponentTurn && Pending(e) && !e.TurnTimerActive && e.ActionEffectsBusy,
                "AI returned human control or started the human clock before accepted VFX completed");
            Check(attacks == 2 && one.Health == health - damage - 3, "AI Fireball/two actual attacks did not resolve in the staged turn");
            Check(!Field<CardDragResolver>(e, "cardDragResolver").CanPlayerOneDrag(), "Human input unlocked during AI presentation");
            var wall = System.Diagnostics.Stopwatch.StartNew();
            while (Pending(e))
            {
                Check(e.IsOpponentTurn && !e.TurnTimerActive && e.TurnTimeRemaining == 0, "AI queue consumed human decision time");
                Check(wall.Elapsed.TotalSeconds < 90, "AI queue never drained");
                await Task.Delay(20);
            }
            Check(e.TimedTurnNumber == 3 && !e.IsOpponentTurn && !e.ActionEffectsBusy && e.TurnTimerActive && e.TurnTimeRemaining > 70,
                "AI completion failed to hand off exactly once to a fresh human timer");
            Tick(e); Check(e.TimedTurnNumber == 3, "Completed AI turn advanced twice");
        }
        finally { Field<HearthstoneClone.AI.AIController>(e, "aiController").AttackResolved -= accepted; }
        await Settle(e);
        results.Add("Accepted AI Fireball plus two attacks retains opponent turn with no human clock until queue completion, then starts one fresh human turn");
    }

    static async Task OpponentFirst(EffectTester e, List<string> results)
    {
        await Open(e, StartingPlayerSelection.PlayerTwo, false);
        var human = Hand(e); var ai = Hand(e, true);
        Check(human.Hand.Count == 4 && ai.Hand.Count == 3, "AI-first mulligan opening is wrong");
        await MatchReadiness.Confirm(e);
        if (Pending(e)) Check(e.IsOpponentTurn && !e.TurnTimerActive, "AI-first presentation started a human clock");
        await Until(() => !Pending(e) && !e.IsOpponentTurn, "AI-first match never handed control to the human");
        Check(e.TimedTurnNumber == 2 && e.faceView.Player.CurrentMana == 1 && e.opponentFaceView.Player.MaxMana == 1 &&
            human.Hand.Count == 6 && CoinCount(human, e) == 1 && e.TurnTimerActive && e.TurnTimeRemaining > 70,
            "AI-first completion failed the human's four cards + Coin + own-turn draw / mana / timer");
        await Settle(e);
        await MatchReadiness.EndTurnReady(e);
        results.Add("Normal AI-first turn completes into human turn two with opening four + Coin + first draw, one mana and a fresh timer");
    }

    static async Task HandRefresh(EffectTester e, List<string> results)
    {
        await BeginHumanTurn(e, false);
        var hand = Hand(e).Hand;
        var friendly = e.handDisplay.handPanel;
        var enemy = e.opponentHandDisplay.handPanel;
        var fan = enemy.GetComponent<HandFanLayout>();
        CardView[] Views(Transform panel) => panel.GetComponentsInChildren<CardView>();
        bool Revealed(CardView view)
        {
            var face = view.GetComponent<NativeCardFace>();
            return face.minionFace.activeSelf || face.spellFace.activeSelf;
        }

        // Two distinct copies with identical faces must still follow model order.
        var first = hand[0];
        var second = new CardInstance(first.Data);
        hand.Clear();
        hand.Add(first);
        hand.Add(second);
        Refresh(e);
        await Until(() => friendly.childCount == 2 && enemy.childCount == Hand(e, true).Hand.Count,
            "Old hand views did not retire");
        var kept = Views(friendly);
        var hidden = Views(enemy);
        Check(kept.Length == 2 && hidden.Length > 0 && !fan.interactionEnabled && !hidden.Any(Revealed),
            "Opponent hand was exposed before refresh");
        Refresh(e);
        Check(kept.SequenceEqual(Views(friendly)) && hidden.SequenceEqual(Views(enemy)),
            "Unchanged hand refresh replaced card views");
        hand.Reverse();
        e.manualControlMode = true;
        Refresh(e);
        var ordered = Views(friendly).OrderBy(v => v.transform.position.x).Select(v => v.Card);
        Check(ordered.SequenceEqual(hand), "Swapped copies lost their model order");
        Check(fan.interactionEnabled && Views(enemy).Length == hidden.Length && Views(enemy).All(Revealed),
            "Manual control did not reveal and enable the opponent hand");
        e.manualControlMode = false;
        Refresh(e);
        Check(!fan.interactionEnabled && Views(enemy).Length == hidden.Length && !Views(enemy).Any(Revealed),
            "Opponent cards stayed visible after returning to AI control");
        results.Add("Hand reuse, identical-copy order and opponent concealment changes passed");
    }

    public static async Task<string[]> Main(string scenario = "all")
    {
        Check(EditorApplication.isPlaying, "Play mode required");
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        var oldFirst = e.startingPlayer; bool oldManual = e.manualControlMode; float oldDuration = e.turnDurationSeconds;
        var oldRandom = UnityEngine.Random.state;
        var results = new List<string>();
        try
        {
            e.turnDurationSeconds = 75;
            Check(Mathf.Abs(Time.timeScale - 1) < .0001f, "Run focused flow tests at normal timeScale1");
            Check(new[] { "all", "openings", "random", "area", "ai", "ai-first", "hands" }.Contains(scenario), "Unknown flow scenario");
            if (scenario == "all" || scenario == "openings") await Openings(e, results);
            if (scenario == "all" || scenario == "random") await RandomOpenings(e, results);
            if (scenario == "all" || scenario == "area") await AreaDeadline(e, results);
            if (scenario == "all" || scenario == "ai") await OpponentQueue(e, results);
            if (scenario == "all" || scenario == "ai-first") await OpponentFirst(e, results);
            if (scenario == "all" || scenario == "hands") await HandRefresh(e, results);
            return results.ToArray();
        }
        finally
        {
            e.startingPlayer = oldFirst;
            e.manualControlMode = oldManual;
            e.turnDurationSeconds = oldDuration;
            UnityEngine.Random.state = oldRandom;
            await MatchReadiness.ReturnToMenu(e);
        }
    }
}
