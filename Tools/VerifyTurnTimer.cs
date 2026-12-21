using System;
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

// Disposable deadline injection into the actual clock: production duration stays 75 seconds.
public static class VerifyTurnTimer
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static T Field<T>(EffectTester e, string name) => (T)typeof(EffectTester).GetField(name, Private).GetValue(e);
    static void Refresh(EffectTester e) => typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(e, null);
    static void Tick(EffectTester e) => typeof(EffectTester).GetMethod("Update", Private).Invoke(e, null);
    static void Expire(EffectTester e) { Field<TurnClock>(e, "turnClock").Advance(e.TurnTimeRemaining + 1); Tick(e); }
    static async Task Until(Func<bool> condition, string message)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!condition()) { if (timer.Elapsed.TotalSeconds > 45) throw new Exception(message); await Task.Delay(20); }
    }
    static void CoreClock()
    {
        var clock = new TurnClock();
        clock.Start(75); clock.Advance(54.5f);
        Check(clock.Active && !clock.Expired && Math.Abs(clock.RemainingSeconds - 20.5f) < .001f, "Clock countdown drift");
        clock.Advance(21); clock.Advance(10);
        Check(clock.Expired && clock.RemainingSeconds == 0, "Expired clock did not clamp at zero");
        clock.Stop(); clock.Advance(10); Check(!clock.Active && !clock.Expired, "Stopped clock expired");
        clock.Start(75); Check(!clock.Expired && clock.RemainingSeconds == 75, "Fresh turn retained old deadline");
    }
    // Both casters must retain the lethal view across refresh and emit one splat per hit.
    static async Task MixedAreaTimeout(EffectTester e)
    {
        var manager = Field<GameManager>(e, "gameManager");
        var timer = e.frontEnd.tableSurface.GetComponent<NativeTurnTimerPresentation>();
        var splats = e.areaSpellAnimator.originalDamageSplats;
        var art = e.cardPool.First(c => c.cardType == CardType.Minion && c.artwork != null).artwork;
        var spell = e.cardPool.Single(c => c.cardName == "Arcane Explosion");
        for (int side = 0; side < 2; side++)
        {
            bool ai = side == 1;
            var hand = Field<PlayerHand>(e, ai ? "playerTwoHand" : "playerOneHand");
            var board = ai ? e.boardDisplay : e.opponentBoardDisplay;
            var victim = ai ? e.faceView.Player : e.opponentFaceView.Player;
            var lethal = new Minion("Lethal", 1, 1, false, art);
            var survivor = new Minion("Survivor", 1, 2, false, art);
            hand.CorePlayer.BoardMinions.Clear();
            victim.BoardMinions.Add(lethal);
            victim.BoardMinions.Add(survivor);
            hand.Hand.Clear();
            hand.AddCardToHand(spell);
            hand.CorePlayer.MaxMana = ai ? spell.manaCost - 1 : spell.manaCost;
            hand.CorePlayer.CurrentMana = hand.CorePlayer.MaxMana;
            Refresh(e);
            Canvas.ForceUpdateCanvases();
            int before = splats.PlayedCount;
            int bursts = timer.TimeoutBursts;
            if (!ai)
            {
                Check(hand.PlayCard(hand.Hand.Single(), Field<GameContext>(e, "context")), "Human area cast rejected");
                manager.AfterGameAction();
            }
            else
            {
                // Fix the draw to avoid a random Coin, extra action or unrelated attack.
                hand.Deck[0] = new CardInstance(e.cardPool.Single(c => c.cardName == "Flamestrike"));
                Expire(e);
                Check(e.TimedTurnNumber == 2 && manager.OpponentTurnPendingCompletion &&
                    !e.TurnTimerActive && e.TurnTimeRemaining == 0, "AI did not retain the expired turn");
                var actor = timer.Actor;
                var smoke = actor.transform.Find("AfterSmoke").GetComponent<ParticleSystem>();
                var sound = actor.GetComponents<AudioSource>().Single(a => !a.loop && a.clip == null);
                // Cross LateUpdate, where the inactive decision clock used to destroy the actor.
                int frame = Time.frameCount;
                await Until(() => Time.frameCount > frame, "Timeout frame stalled");
                Check(timer.Actor == actor && actor != null && smoke.IsAlive(true) && sound.isPlaying &&
                    !timer.RopeVisible && timer.TimeoutBursts == bursts + 1, "Timeout audio/smoke cut off or repeated");
            }
            var held = board.boardPanel.GetComponentsInChildren<MinionView>().Single(v => v.Minion == lethal);
            Check(held.IsHeld && lethal.IsDead && victim.BoardMinions.Single() == survivor &&
                survivor.CurrentHealth == 1 && hand.CorePlayer.CurrentMana == 0 && !hand.Hand.Any(c => c.Data == spell),
                "Area payment, damage or lethal hold failed for " + hand.CorePlayer.PlayerName);
            await Until(() => !e.ActionEffectsBusy && !manager.OpponentTurnPendingCompletion && held == null,
                "Area effects, held victim or AI handoff stuck");
            Check(splats.PlayedCount == before + 2, "Missing or duplicate mixed area damage numbers");
            if (!ai) continue;
            Tick(e);
            Check(e.TimedTurnNumber == 3 && !e.IsOpponentTurn && e.TurnTimerActive &&
                e.TurnTimeRemaining > 73 && timer.TimeoutBursts == bursts + 1, "AI completion failed fresh clock handoff");
        }
    }

    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying, "Play mode required"); CoreClock();
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        bool oldManual = e.manualControlMode; float oldDuration = e.turnDurationSeconds; var oldFirst = e.startingPlayer;
        int elapsedEvents = 0; Action elapsed = () => elapsedEvents++;
        e.TurnTimerElapsed += elapsed;
        try
        {
            // This timer fixture deliberately starts the human; random/P2 opening is
            // exercised separately by VerifyMatchFlowParity.
            e.turnDurationSeconds = 75; e.manualControlMode = true; e.startingPlayer = StartingPlayerSelection.PlayerOne;
            e.frontEnd.ShowMenu(); Tick(e); Check(!e.TurnTimerActive, "Menu clock running");
            await MatchReadiness.Open(e); Tick(e); Check(!e.TurnTimerActive, "Mulligan clock running");
            await MatchReadiness.Confirm(e);
            Check(e.TurnTimerActive && e.TurnTimeRemaining > 74 && !e.TurnTimeExpired, "First turn clock absent");
            await Until(() => !e.handDisplay.drawPresentation.IsBusy, "Opening draw stuck");

            // Pending hero aim is discarded; a deadline bypasses an in-progress button flip.
            e.faceView.Player.CurrentMana = 10; Refresh(e); e.heroPowerButton.onClick.Invoke();
            Check(e.targetingRibbon.Visible, "Fixture did not arm hero targeting");
            Expire(e);
            Check(e.TimedTurnNumber == 2 && !e.targetingRibbon.Visible && !Field<bool>(e, "powerPending"), "Expiry failed to clear aim or advance manual turn");
            Check(e.TurnTimeRemaining == e.turnDurationSeconds, "Manual turn inherited the expired deadline");
            // Each injected Update advances by the full unscaled frame, even in a throttled Editor.
            float expectedRemaining = e.turnDurationSeconds - 2 * Time.unscaledDeltaTime;
            Tick(e); Tick(e);
            Check(e.TimedTurnNumber == 2 && elapsedEvents == 1 &&
                Mathf.Abs(e.TurnTimeRemaining - expectedRemaining) < .001f, "Expiry advanced twice or drifted");

            // A held Player Two card is cancelled without spending it; late pointer release is inert.
            Refresh(e); await Task.Delay(50);
            var card = e.opponentHandDisplay.handPanel.GetComponentsInChildren<CardView>().First();
            var hand = Field<PlayerHand>(e, "playerTwoHand"); var held = card.Card; int heldCount = hand.Hand.Count;
            var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = card.transform.position };
            card.OnBeginDrag(pointer);
            Check(Field<CardDragResolver>(e, "cardDragResolver").DragInProgress, "Fixture drag did not begin");
            Expire(e); card.OnEndDrag(pointer);
            Check(e.TimedTurnNumber == 3 && !Field<CardDragResolver>(e, "cardDragResolver").DragInProgress && hand.Hand.Contains(held) && hand.Hand.Count == heldCount,
                "Timeout resolved a held card, advanced twice, or retained drag guard");
            await Task.Delay(50);
            Check(!e.GetComponentsInChildren<CardView>(true).Any(v => v.name.EndsWith("(DragGhost)")) &&
                !e.frontEnd.GetComponentInParent<Canvas>().rootCanvas.GetComponentsInChildren<CardView>(true).Any(v => v.name.EndsWith("(DragGhost)")), "Timeout left a drag ghost");

            // Accept a real Fireball, then expire while its source animation queue is busy.
            var one = Field<PlayerHand>(e, "playerOneHand"); var fire = e.cardPool.First(c => c.cardName == "Fireball");
            one.Hand.Clear(); one.AddCardToHand(fire); e.faceView.Player.CurrentMana = 10;
            int health = e.opponentFaceView.Player.Health;
            int expectedDamage = CardDamage.GetAmount(fire.onPlayEffect, e.faceView.Player);
            Check(one.PlayCard(one.Hand[0], Field<GameContext>(e, "context"), new Target(e.opponentFaceView.Player)), "Fireball fixture rejected");
            Check(e.ActionEffectsBusy, "Real spell did not hold presentation");
            Expire(e);
            Check(e.TimedTurnNumber == 3 && e.TurnTimeExpired && !e.endTurnButton.interactable, "Busy expiry advanced early or left input enabled");
            Check(!Field<CardDragResolver>(e, "cardDragResolver").CanPlayerOneDrag() && !Field<GameManager>(e, "gameManager").CanUseHeroPower(e.faceView.Player), "Expired busy turn accepts card/power input");
            Tick(e); Check(elapsedEvents == 3 && e.TimedTurnNumber == 3, "Busy expiry event repeated");
            await Until(() => e.TimedTurnNumber == 4, "Expired busy turn never advanced after effect completion");
            Check(e.opponentFaceView.Player.Health == health - expectedDamage && !e.TurnTimeExpired && e.TurnTimeRemaining > 70, "Expiry changed current spell damage or poisoned next turn clock");
            Tick(e); Check(e.TimedTurnNumber == 4 && elapsedEvents == 3, "Effect completion caused double advance");

            // Rules resolve synchronously, but the opponent retains its turn until all
            // accepted presentation completes. No human timer may run in that interval.
            e.frontEnd.ShowMenu(); Tick(e); Check(!e.TurnTimerActive && e.TurnTimeRemaining == 0, "Menu retained timer");
            e.manualControlMode = false; await MatchReadiness.Begin(e);
            await MixedAreaTimeout(e);
            Check(elapsedEvents == 4, "AI queue repeated the timeout event");
            int turn = e.TimedTurnNumber; e.opponentFaceView.Player.Health = 0; Field<GameManager>(e, "gameManager").AfterGameAction(); Tick(e);
            Check(!e.TurnTimerActive && e.TimedTurnNumber == turn, "Game-over clock still runs");
            await MatchReadiness.PlayAgain(e); Tick(e); Check(!e.TurnTimerActive && e.mulliganPanel.gameObject.activeSelf, "Restart skipped fresh inactive mulligan");
            await MatchReadiness.Confirm(e); Check(e.TimedTurnNumber == 1 && e.TurnTimeRemaining > 74, "Restart retained previous match deadline");
            return "TurnClock clamp/reset; no menu/mulligan/game-over timer; manual both-player expiry exactly once; pending aim/held card/ghost cancellation; current-damage Fireball deadline lock; mixed lethal/surviving Arcane Explosion holds and splats for both sides, timeout audio/smoke through queued AI and fresh clock handoff; fresh match reset passed. Production75-second duration unchanged.";
        }
        finally { e.TurnTimerElapsed -= elapsed; e.frontEnd.ShowMenu(); e.manualControlMode = oldManual; e.turnDurationSeconds = oldDuration; e.startingPlayer = oldFirst; }
    }
}
