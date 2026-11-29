using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

// Run in Play with auto-tick enabled. All board staging is disposable; never save it.
public static class VerifyNativeAttacks
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static T Field<T>(EffectTester e, string name) => (T)typeof(EffectTester).GetField(name, Private).GetValue(e);
    static void Refresh(EffectTester e) => typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(e, null);
    static void Tick(EffectTester e) => typeof(EffectTester).GetMethod("Update", Private).Invoke(e, null);
    static async Task Until(Func<bool> condition, string message, int timeout = 45000)
    {
        var wall = System.Diagnostics.Stopwatch.StartNew();
        while (!condition())
        {
            if (wall.ElapsedMilliseconds > timeout) throw new Exception(message);
            await Task.Delay(10);
        }
    }
    static NativeMinionPresentation[] Copies(EffectTester e) => e.battleEffects.overlay
        .GetComponentsInChildren<NativeMinionPresentation>(true).Where(n => n.name == "CombatSnapshot").ToArray();
    static NativeMinionPresentation View(EffectTester e, Minion minion)
    {
        var t = e.boardDisplay.GetViewTransform(minion);
        if (t == null) t = e.opponentBoardDisplay.GetViewTransform(minion);
        return t != null ? t.GetComponent<NativeMinionPresentation>() : null;
    }
    static Vector3 PaintCenter(NativeMinionPresentation n) => n.actor
        .Find("RootObject/Card_InPlay_Ally/Mesh").GetComponent<Renderer>().bounds.center;
    static bool Visible(NativeMinionPresentation n) => n != null && n.stage != null &&
        n.stage.gameObject.activeInHierarchy && (n.GetComponent<CanvasGroup>() == null || n.GetComponent<CanvasGroup>().alpha > .99f);
    static void Projected(NativeMinionPresentation n)
    {
        Check(n != null && n.stage != null && n.actor != null, "Source attack model disappeared");
        Check(Vector2.Distance(n.boardCamera.WorldToScreenPoint(PaintCenter(n)), n.transform.position) < 3,
            "Native attacking model detached from its UI snapshot/labels");
    }
    static async Task Begin(EffectTester e, bool opponent = false)
    {
        Time.timeScale = 1;
        e.frontEnd.ShowMenu(); e.manualControlMode = true; e.turnDurationSeconds = 75;
        e.frontEnd.Play(); e.confirmMulliganButton.onClick.Invoke();
        await Until(() => !e.ActionEffectsBusy && !e.handDisplay.drawPresentation.IsBusy,
            "Opening presentation did not settle");
        if (opponent)
        {
            await Until(() => !e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning,
                "Opening button remained in transition");
            e.endTurnButton.onClick.Invoke();
            await Until(() => e.TimedTurnNumber == 2 && !e.ActionEffectsBusy &&
                !e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning,
                "Actual manual End Turn did not enable Player Two");
        }
        e.faceView.Player.BoardMinions.Clear(); e.opponentFaceView.Player.BoardMinions.Clear();
    }
    static Minion Add(EffectTester e, Player owner, string name, int attack = 3, int health = 30)
    {
        var art = e.cardPool.First(c => c.artwork != null).artwork;
        var minion = new Minion(name, attack, health, false, art, true);
        owner.BoardMinions.Add(minion); return minion;
    }
    static async Task Ready(EffectTester e, params Minion[] minions)
    {
        Refresh(e);
        await Until(() => minions.All(m => View(e, m) != null && View(e, m).stage != null),
            "Fixture source models were not initialized");
    }
    static void ClickAttack(EffectTester e, Minion attacker, Minion defender, bool opponent)
    {
        View(e, attacker).GetComponent<MinionView>().button.onClick.Invoke();
        if (defender != null) View(e, defender).GetComponent<MinionView>().button.onClick.Invoke();
        else (opponent ? e.faceView : e.opponentFaceView).button.onClick.Invoke();
    }
    static void SourceConstants(NativeAttackLibrary l)
    {
        Check(l != null && l.ready != null && l.finish != null && l.launch != null,
            "Original attack library/poses/audio are absent");
        Check(Mathf.Abs(l.birthDuration - .53333336f) < .0001f && Mathf.Abs(l.travelDuration - .12f) < .0001f &&
            Mathf.Abs(l.returnDuration - 1) < .0001f && Mathf.Abs(l.sourceImpactOffset + .25f) < .0001f,
            "Recovered birth/travel/return/contact constants changed");
        var probe = new GameObject("Disposable original attack key check");
        try
        {
            l.ready.Apply(probe.transform, .25f);
            Check(Vector3.Distance(probe.transform.localPosition, new Vector3(0, .3007102f, 0)) < .0001f &&
                Vector3.Distance(probe.transform.localScale, Vector3.one * 1.14f) < .0001f,
                "Original ready Actor key pose was replaced or applied to the wrong transform");
            l.finish.Apply(probe.transform, 0);
            Check(Mathf.Abs(probe.transform.localPosition.y - 1.263741f) < .0001f &&
                Vector3.Distance(probe.transform.localScale, Vector3.one * 1.24f) < .0001f,
                "Original finish recoil pose was lost");
            l.finish.Apply(probe.transform, .3f);
            Check(probe.transform.localPosition.sqrMagnitude < .0001f &&
                Quaternion.Angle(probe.transform.localRotation, Quaternion.identity) < .01f &&
                Vector3.Distance(probe.transform.localScale, Vector3.one) < .0001f,
                "Original finish neutral key was lost");
        }
        finally { UnityEngine.Object.Destroy(probe); }
        // Known axis-aligned diameters independently exercise recentering and both directions.
        var bounds = new Bounds(Vector3.one * 99, new Vector3(4, 2, 6));
        Check(Vector3.Distance(NativeAttackLibrary.ContactOffset(bounds, Vector3.zero, Vector3.forward * 10, -.25f),
            Vector3.back * 4.5f) < .0001f, "Contact offset did not use the full source bounds diameter");
        Check(Vector3.Distance(NativeAttackLibrary.ContactOffset(bounds, Vector3.zero, Vector3.left * 10, -.25f),
            Vector3.right * 3) < .0001f, "Reverse contact offset used stale mesh-center coordinates");
    }
    static async Task Motion(EffectTester e, bool opponent, bool hitMinion)
    {
        await Begin(e, opponent);
        var owner = opponent ? e.opponentFaceView.Player : e.faceView.Player;
        var enemy = opponent ? e.faceView.Player : e.opponentFaceView.Player;
        var attacker = Add(e, owner, "Source attack motion");
        var defender = hitMinion ? Add(e, enemy, "Source attack target", 1) : null;
        await Ready(e, defender != null ? new[] { attacker, defender } : new[] { attacker });
        var source = View(e, attacker); var oldStage = source.stage;
        int hp = hitMinion ? defender.CurrentHealth : enemy.Health;
        var p = e.battleEffects.originalAttacks;
        // The background Editor may render one frame/sec. Slow only this fixture
        // enough to observe multiple samples of the original .12-second travel.
        Time.timeScale = .1f;
        ClickAttack(e, attacker, defender, opponent);
        Check(attacker.HasAttackedThisTurn && (hitMinion ? defender.CurrentHealth : enemy.Health) == hp - 3,
            "Actual attack buttons did not resolve exactly one rules action");
        // A snapshot renders captured source data; its disabled MinionView need not
        // retain the live view's private, nonserialized model reference.
        var copy = Copies(e).Single(); var stage = copy.stage;
        Check(stage != oldStage, "Attack retained the live stage instead of an independent snapshot");
        await Until(() => p.Phase == "Birth" && p.PhaseAge > .3f, "Original birth phase did not run");
        Check(p.PlayedCount == 1 && p.ImpactCount == 0 && Vector3.Distance(stage.position, p.SourcePivot) < .001f,
            "Attack container travelled before the original .533s birth finished");
        Check(Mathf.Abs(copy.actor.localPosition.y - .3007102f) < .001f &&
            Mathf.Abs(copy.actor.localScale.x - 1.14f) < .001f,
            "Birth did not retain the original ready Actor pose");
        Projected(copy);
        var live = View(e, attacker);
        Check(live != null && live.stage != null && !Visible(live), "Live attacker remained visible beside its moving copy");
        await Until(() => p.Phase == "Travel" && p.PhaseAge > .025f && p.PhaseAge < .10f,
            "Original .12s travel phase was absent or too brief to observe");
        var path = p.ContactPivot - p.SourcePivot;
        float progress = Vector3.Dot(stage.position - p.SourcePivot, path) / path.sqrMagnitude;
        Check(Mathf.Abs(progress - p.PhaseAge / .12f) < .08f &&
            Vector3.Cross(stage.position - p.SourcePivot, path).magnitude < .01f,
            "Attack Card pivot did not travel linearly to its staged contact point");
        Check(p.ImpactCount == 0, "Impact fired before the original travel reached contact");
        Projected(copy);
        await Until(() => p.Phase == "Return" && p.PhaseAge > .08f && p.PhaseAge < .2f,
            "Original attack did not enter layout return after contact");
        Check(p.ImpactCount == 1, "Attack contact fired zero or repeated impact events");
        float expected = 1 - Mathf.Pow(2, -10 * p.PhaseAge);
        Check(Vector3.Distance(stage.position, Vector3.LerpUnclamped(p.ContactPivot, p.SourcePivot, expected)) < .015f,
            "Return no longer follows the source one-second outExpo layout path");
        Projected(copy);
        await Until(() => p.Phase == "Return" && p.PhaseAge > .65f, "Return ended at spell finish instead of layout completion");
        Check(e.ActionEffectsBusy && Vector3.Distance(copy.actor.localPosition, Vector3.zero) < .001f &&
            Quaternion.Angle(copy.actor.localRotation, Quaternion.identity) < .01f,
            "Finish Actor pose or one-second queue ownership was lost");
        await Until(() => !e.ActionEffectsBusy, "Attack failed to finish its return");
        await Until(() => stage == null && Copies(e).Length == 0 && Visible(View(e, attacker)),
            "Attack left a snapshot or hidden surviving attacker");
        Check(p.ImpactCount == 1 && (hitMinion ? defender.CurrentHealth : enemy.Health) == hp - 3,
            "Presentation applied extra damage or repeated impact");
        Time.timeScale = 1;
    }
    static async Task QueuedLethal(EffectTester e)
    {
        await Begin(e);
        var a = Add(e, e.faceView.Player, "Mutual lethal attacker", 3, 3);
        var b = Add(e, e.faceView.Player, "Queued surviving attacker", 3, 30);
        var x = Add(e, e.opponentFaceView.Player, "Mutual lethal defender", 3, 3);
        var y = Add(e, e.opponentFaceView.Player, "Queued lethal defender", 1, 3);
        await Ready(e, a, b, x, y);
        Time.timeScale = .5f;
        ClickAttack(e, a, x, false);
        Check(a.IsDead && x.IsDead && !e.faceView.Player.BoardMinions.Contains(a) &&
            !e.opponentFaceView.Player.BoardMinions.Contains(x), "Mutual lethal rules fixture did not resolve");
        // Capture the objects synchronously at acceptance, before the queue's first
        // yielded frame: the attacking copy is hidden until playback; victim is visible.
        var firstPair = Copies(e);
        Check(firstPair.Length == 2, "Mutual lethal did not capture attacker and victim at acceptance");
        var first = firstPair.Single(n => !n.gameObject.activeSelf);
        var firstStage = first.stage; var firstVictim = firstPair.Single(n => n.gameObject.activeSelf).stage;
        // AI resolves multiple accepted attacks synchronously. Reproduce that shared event
        // boundary with the real rule, then capture before the normal sweep/refresh.
        Check(Combat.TryAttack(b, new Target(y), Field<Board>(e, "board"), out string failure),
            "Queued legal rules attack rejected: " + failure);
        e.battleEffects.PlayAttack(b, new Target(y));
        var secondPair = Copies(e).Except(firstPair).ToArray();
        Check(secondPair.Length == 2, "Second accepted attack did not capture its own source and victim");
        var second = secondPair.Single(n => !n.gameObject.activeSelf);
        var secondStage = second.stage; var secondVictim = secondPair.Single(n => n.gameObject.activeSelf).stage;
        Field<GameManager>(e, "gameManager").AfterGameAction();
        await Until(() => firstStage != null && firstStage.gameObject.activeInHierarchy && e.battleEffects.originalAttacks.Phase == "Birth",
            "Mutual lethal attacker snapshot was lost before its animation");
        Check(secondStage != null && !secondStage.gameObject.activeInHierarchy && firstVictim != null && secondVictim != null,
            "Queued attack lost its acceptance-time source/victim or started prematurely");
        await Until(() => e.battleEffects.originalAttacks.PlayedCount == 2 && firstStage == null && firstVictim == null,
            "Second accepted attack never began or first snapshots were not disposed");
        Check(secondStage != null && secondStage.gameObject.activeInHierarchy,
            "Queue did not release first snapshots and retain the second source");
        await Until(() => !e.ActionEffectsBusy, "Queued attacks did not release presentation lock");
        await Until(() => Copies(e).Length == 0 && secondStage == null && secondVictim == null,
            "Queued lethal snapshots leaked after completion");
        Check(e.battleEffects.originalAttacks.ImpactCount == 2 && b.CurrentHealth == 29 && y.IsDead,
            "Queued presentation repeated or changed resolved combat");
        Time.timeScale = 1;
    }
    static async Task ResetPhases(EffectTester e)
    {
        foreach (string phase in new[] { "Birth", "Travel", "Return" })
        {
            await Begin(e);
            var attacker = Add(e, e.faceView.Player, "Reset " + phase);
            await Ready(e, attacker); Time.timeScale = .5f;
            ClickAttack(e, attacker, null, false);
            await Until(() => e.battleEffects.originalAttacks.Phase == phase, "Reset fixture missed phase " + phase);
            var stages = Copies(e).Select(n => n.stage).ToArray();
            e.frontEnd.ShowMenu();
            Check(!e.ActionEffectsBusy && e.battleEffects.originalAttacks.Phase == null,
                "Menu failed to cancel attack during " + phase);
            await Until(() => stages.All(s => s == null) && Copies(e).Length == 0,
                "Menu leaked attack models during " + phase);
            var launch = (AudioSource)typeof(NativeAttackPresentation).GetField("launch", Private)
                .GetValue(e.battleEffects.originalAttacks);
            // The presenter shares EffectTester's object with intentional menu music.
            Check(launch == null || !launch.isPlaying, "Menu retained attack launch audio during " + phase);
            Check(!e.TurnTimerActive, "Menu retained attack deadline during " + phase);
        }
        Time.timeScale = 1;
    }
    static async Task Deadline(EffectTester e)
    {
        await Begin(e);
        var a = Add(e, e.faceView.Player, "Expiry accepted attack");
        var unused = Add(e, e.faceView.Player, "Expiry rejected input");
        await Ready(e, a, unused); Time.timeScale = .5f;
        int health = e.opponentFaceView.Player.Health; int events = 0;
        Action elapsed = () => events++;
        e.TurnTimerElapsed += elapsed;
        try
        {
            ClickAttack(e, a, null, false);
            await Until(() => e.battleEffects.originalAttacks.Phase == "Birth", "Expiry attack never started");
            Field<TurnClock>(e, "turnClock").Advance(e.TurnTimeRemaining + 1); Tick(e);
            Check(events == 1 && e.TurnTimeExpired && e.TimedTurnNumber == 1 && !e.endTurnButton.interactable,
                "Busy attack deadline advanced early or failed to lock input");
            Check(!Field<CardDragResolver>(e, "cardDragResolver").CanPlayerOneDrag() &&
                !Field<GameManager>(e, "gameManager").CanUseHeroPower(e.faceView.Player),
                "Expired busy attack still accepts card or power input");
            ClickAttack(e, unused, null, false); e.endTurnButton.onClick.Invoke(); Tick(e);
            Check(!unused.HasAttackedThisTurn && e.opponentFaceView.Player.Health == health - 3 &&
                e.TimedTurnNumber == 1 && events == 1,
                "Expired input resolved another attack or double-consumed deadline");
            await Until(() => e.TimedTurnNumber == 2, "Accepted attack never completed its timeout handoff");
            Tick(e); Tick(e);
            Check(e.battleEffects.originalAttacks.ImpactCount == 1 && events == 1 && e.TimedTurnNumber == 2 &&
                !e.TurnTimeExpired && e.TurnTimeRemaining > 70,
                "Accepted attack expiry repeated impact/turn or reused the old deadline");
        }
        finally { e.TurnTimerElapsed -= elapsed; Time.timeScale = 1; }
    }
    public static async Task<string> Main(int scenario = -1)
    {
        Check(EditorApplication.isPlaying, "Play mode required");
        Check(scenario >= -1 && scenario <= 6, "Scenario must be -1 (all) or 0 through 6");
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        bool oldManual = e.manualControlMode; float oldDuration = e.turnDurationSeconds; float oldScale = Time.timeScale;
        try
        {
            Check(e.battleEffects.originalAttacks != null, "Native attack presentation is not installed");
            SourceConstants(e.battleEffects.originalAttacks.library);
            for (int i = 0; i < 4; i++)
                if (scenario == -1 || scenario == i) await Motion(e, i >= 2, i % 2 == 1);
            if (scenario == -1 || scenario == 4) await QueuedLethal(e);
            if (scenario == -1 || scenario == 5) await ResetPhases(e);
            if (scenario == -1 || scenario == 6) await Deadline(e);
            string[] scopes = {
                "Friendly minion to enemy hero: actual click/rules action, .533s birth, .12s linear world-pivot travel, Actor pose/projection, one-second outExpo return, live hide/restore and snapshot disposal",
                "Friendly minion to enemy minion: actual click/rules action, .533s birth, .12s linear world-pivot travel, Actor pose/projection, one-second outExpo return, live hide/restore and snapshot disposal",
                "Opponent minion to friendly hero: actual click/rules action, .533s birth, .12s linear world-pivot travel, Actor pose/projection, one-second outExpo return, live hide/restore and snapshot disposal",
                "Opponent minion to friendly minion: actual click/rules action, .533s birth, .12s linear world-pivot travel, Actor pose/projection, one-second outExpo return, live hide/restore and snapshot disposal",
                "Mutual lethal combat and synchronous queued accepted attack: acceptance-time source/victim snapshots, sequential playback, original model survival and disposal, exactly-once impact without additional rules mutation",
                "Menu interruption separately during Birth, Travel and Return: presentation lock, source-model snapshots, launch audio and deadline cleanup",
                "Deadline during an accepted attack: card/power/combat/end-turn input lock, accepted action completion, exactly-once impact/event/turn advancement and fresh next-turn clock"
            };
            string scope = scenario == -1 ? string.Join("; ", scopes) : scopes[scenario];
            return "Source key poses and known bounds-contact cases; scenario " + scenario + " — " + scope +
                " passed. Disposable fixtures only, original 75-second deadline retained, settings restored, no scene saved.";
        }
        finally
        {
            Time.timeScale = oldScale; e.manualControlMode = oldManual; e.turnDurationSeconds = oldDuration;
            if (e.frontEnd != null) e.frontEnd.ShowMenu();
        }
    }
}
