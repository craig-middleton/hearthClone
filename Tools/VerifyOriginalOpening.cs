using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Disposable live integration check. Normal shuffled dealt instances, no injected
// hand/deck/mana state and no saved scene. Settings and Random state are restored.
public static class VerifyOriginalOpening
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static void Check(bool value, string message)
    { if (!value) throw new Exception("Original opening: " + message); }
    static T Field<T>(EffectTester match, string name)
        => (T)typeof(EffectTester).GetField(name, Private).GetValue(match);
    static MulliganController Controller(EffectTester match) => Field<MulliganController>(match, "mulliganController");
    static PlayerHand Hand(EffectTester match, bool opponent = false)
        => Field<PlayerHand>(match, opponent ? "playerTwoHand" : "playerOneHand");
    static MonoBehaviour Sequence(EffectTester match)
        => match.GetComponents<MonoBehaviour>().Single(c => c.GetType().Name == "NativeOpeningSequence");
    static T Property<T>(object owner, string name)
    {
        var property = owner.GetType().GetProperty(name, Any);
        if (property != null) return (T)property.GetValue(owner);
        var field = owner.GetType().GetField(name, Any);
        Check(field != null, "Missing coordinator inspection API " + name);
        return (T)field.GetValue(owner);
    }
    static NativeMulliganOpeningDeal Deal(MonoBehaviour sequence) => Property<NativeMulliganOpeningDeal>(sequence, "Deal");
    static bool Dealing(MonoBehaviour sequence) => Property<bool>(sequence, "IsDealing");
    static bool Finishing(MonoBehaviour sequence) => Property<bool>(sequence, "IsFinishing");
    static NativeOpeningActor[] Actors(MonoBehaviour sequence)
        => sequence.GetType().GetFields(Any).Where(f => f.FieldType == typeof(NativeOpeningActor))
            .Select(f => f.GetValue(sequence) as NativeOpeningActor).Where(a => a != null && a.Root != null).ToArray();
    static NativeMulliganConfirmSurface[] Surfaces(MonoBehaviour sequence)
        => sequence.GetType().GetFields(Any).Where(f => f.FieldType == typeof(NativeMulliganConfirmSurface))
            .Select(f => f.GetValue(sequence) as NativeMulliganConfirmSurface).Where(s => s != null).ToArray();
    static HashSet<CardInstance> Selections(MulliganController controller)
        => (HashSet<CardInstance>)typeof(MulliganController).GetField("mulliganSelections", Private).GetValue(controller);
    static int Coins(PlayerHand hand, EffectTester match)
        => hand.Hand.Concat(hand.Deck).Count(c => c.Data == match.coinCard);
    static bool SameCards(IEnumerable<CardInstance> actual, CardInstance[] expected)
    {
        var cards = actual.ToArray();
        return cards.Length == expected.Length && expected.All(card => cards.Count(c => ReferenceEquals(c, card)) ==
            expected.Count(c => ReferenceEquals(c, card)));
    }
    static void OldCompletion(MulliganController old)
        => typeof(MulliganController).GetMethod("CompleteConfirmedMulligan", Private).Invoke(old, null);

    static async Task Until(Func<bool> condition, string description, int seconds = 40)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!condition())
        {
            Check(timer.Elapsed.TotalSeconds < seconds, "Timed out: " + description);
            await Task.Delay(20);
        }
    }
    static async Task Frame()
    {
        int frame = Time.frameCount;
        await Until(() => frame != Time.frameCount, "Editor frame", 20);
        Canvas.ForceUpdateCanvases();
    }
    static async Task Open(EffectTester match, StartingPlayerSelection starter, bool manual)
    {
        match.frontEnd.ShowMenu(); match.startingPlayer = starter;
        match.manualControlMode = manual; await Until(()=>match.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub ready");match.frontEnd.Play();
        await Until(()=>!match.frontEnd.gameObject.activeSelf,"Source hub leave");
    }

    static void PoseEvidence(NativeMulliganOpeningDeal deal, bool first)
    {
        int count = first ? 3 : 4;
        Check(Mathf.Abs(NativeMulliganOpeningDeal.CoinFlipAge - 2.47f) < .00001f &&
            Mathf.Abs(deal.SelectionAge - (first ? 6.82f : 6.86f)) < .00001f,
            "Source initial wait/Coin/selection timeline changed");
        bool visible = deal.Evaluate(.5f, 0, count, out var p, out var q, out var s);
        Check(!visible && Vector3.Distance(p, new Vector3(-.666496f, -.11390358f, -5.9850144175f)) < .00001f &&
            Quaternion.Angle(q, Quaternion.Euler(275, 270, 0)) < .001f && Vector3.Distance(s, Vector3.one * .88f) < .00001f,
            "Original initial deck bone/275 degree pose/.88 scale changed");
        Check(Mathf.Abs(deal.LaunchAge(0) - 1) < .00001f && Mathf.Abs(deal.LaunchAge(1) - 1.19f) < .00001f &&
            Mathf.Abs(deal.LaunchAge(2) - 1.28f) < .00001f, "Base deal dispatch cadence changed");
        // Independent evaluated source frame: t=.5, path ease31/32, original
        // reflected-endpoint cubic; fixed numeric oracle is not production math.
        deal.Evaluate(1.75f, 0, count, out p, out q, out s);
        Check(Vector3.Distance(p, new Vector3(-10.79452848f, 2.91773519f, -4.83102077f)) < .00002f &&
            Vector3.Distance(s, new Vector3(1.093125f, .29875f, 1.093125f)) < .00002f &&
            Quaternion.Angle(q, Quaternion.Euler(355.9035025f, 355.6625321f, 0)) < .001f,
            "Original three-node path, default easing or delayed rotation differs from source frame");
        if (first)
        {
            deal.Evaluate(8, 0, count, out p, out q, out s);
            Check(Vector3.Distance(p, new Vector3(-11.07420533f, 2.87161303f, -4.751679f)) < .00002f &&
                Quaternion.Angle(q, Quaternion.identity) < .001f &&
                Vector3.Distance(s, new Vector3(1.1f, .28f, 1.1f)) < .00001f,
                "Settled first row/pose changed");
            Check(deal.VisualCompletionAge > deal.SelectionAge + .3f, "Selection incorrectly waits for entire first spread");
        }
        else
        {
            Check(!deal.Evaluate(4.46f, 3, count, out p, out q, out s) &&
                deal.Evaluate(NativeMulliganOpeningDeal.BonusDealAge, 3, count, out p, out q, out s), "Bonus fourth card exposed before physical Coin flip");
            deal.Evaluate(4.6f, 3, count, out p, out q, out s);
            Check(Quaternion.Angle(q, Quaternion.Euler(275, 270, 0)) < .001f,
                "Bonus card used base-card rotation delay");
        }
    }

    static void AssertNoEarlyRules(EffectTester match, MulliganController controller,
        CardInstance[] accepted, CardInstance[] oneDeck, CardInstance[] twoDeck, int turn)
    {
        var one = Hand(match); var two = Hand(match, true);
        Check(!controller.MulliganComplete && !controller.IsConfirming && !match.TurnTimerActive &&
            one.Hand.SequenceEqual(accepted) && one.Deck.SequenceEqual(oneDeck) && two.Deck.SequenceEqual(twoDeck) &&
            Coins(one, match) == 0 && Coins(two, match) == 0 && Field<TurnManager>(match, "turnManager").TurnNumber == turn &&
            one.CorePlayer.BoardMinions.Count == 0 && two.CorePlayer.BoardMinions.Count == 0,
            "Deal changed rules, identities, Coin, AI or first-turn clock");
    }

    static void RejectEarlyInput(EffectTester match, MulliganController controller)
    {
        match.confirmMulliganButton.onClick.Invoke(); controller.OnConfirmMulliganClicked();
        match.endTurnButton.onClick.Invoke();
        foreach (var view in match.mulliganPanel.GetComponentsInChildren<CardView>(true))
        {
            view.button.onClick.Invoke();
            Check(!(bool)typeof(CardView).GetField("isSelectedForMulligan", Private).GetValue(view),
                "Disabled deal card listener changed selection visual");
        }
        Check(Selections(controller).Count == 0, "Deal accepted a selection callback");
    }

    static void SafeActor(NativeOpeningActor actor)
    {
        var root = actor.Root;
        Check(root.GetComponentsInChildren<Component>(true).All(c => c is Transform || c is MeshFilter ||
            c is MeshRenderer || c is ParticleSystem || c is ParticleSystemRenderer), "Unsafe original behaviour imported");
        Check(root.GetComponentsInChildren<MeshRenderer>(true).Length == 9 &&
            root.GetComponentsInChildren<ParticleSystem>(true).Length == 5,
            "Physical Coin's original nine meshes/five particle systems missing");
        Check(root.GetComponentsInChildren<Renderer>(true).All(r => !r.enabled),
            "Native opening renderer duplicated cropped composition");
    }

    static async Task Complete(EffectTester match, StartingPlayerSelection starter, List<string> reports)
    {
        await Open(match, starter, true); await Frame();
        var sequence = Sequence(match); var deal = Deal(sequence); var controller = Controller(match);
        var library = match.openingSequence.library;
        Check(library.coinFlip != null && library.coinFlip.name == "FX_MulliganCoin03_CoinFlip" &&
            library.coinBirth != null && library.coinBirth.name == "the_coin_card" &&
            library.coinCastStart != null && library.coinCastStart.name == "Holy_Targeted_Start_01" &&
            library.coinCastLoop != null && library.coinCastLoop.name == "Holy_Targeted_Loop_01",
            "Missing or swapped Coin clip");
        Check(Property<AudioSource>(sequence, "audio") == null, "Coin sound before the flip");
        var one = Hand(match); var two = Hand(match, true);
        var accepted = one.Hand.ToArray(); var oneDeck = one.Deck.ToArray(); var twoDeck = two.Deck.ToArray();
        int turn = Field<TurnManager>(match, "turnManager").TurnNumber;
        Check(Dealing(sequence) && !Finishing(sequence), "Normal match skipped original opening deal");
        Check(accepted.Length == (starter == StartingPlayerSelection.PlayerOne ? 3 : 4), "Normal three/four-card model changed");
        PoseEvidence(deal, starter == StartingPlayerSelection.PlayerOne);
        Time.timeScale = 0; await Frame(); float age = deal.Age; await Frame(); await Frame();
        Check(deal.Age == age, "Opening deal advanced while scaled time paused");
        RejectEarlyInput(match, controller); AssertNoEarlyRules(match, controller, accepted, oneDeck, twoDeck, turn);
        Time.timeScale = 1;
        await Until(() => deal.Age >= NativeMulliganOpeningDeal.CoinFlipAge + .35f, "Physical Coin launch"); await Frame();
        var physical = Actors(sequence).Single(); SafeActor(physical);
        var openingAudio = Property<AudioSource>(sequence, "audio");
        Check(openingAudio != null && !openingAudio.playOnAwake && openingAudio.spatialBlend == 0,
            "Missing flip source or incorrect routing");
        Check(Vector3.Distance(physical.Root.transform.position, new Vector3(-3.4434102f, .18274975f, -4.9946103f)) < .0001f,
            "Physical Coin ignored original board bone");
        // Second-player Go2Card has no initial emission; its motes start at Birth.
        if (starter == StartingPlayerSelection.PlayerOne)
            await Until(() => physical.ParticleCount > 0, "Original first-player Coin particle emission", 20);
        Time.timeScale = 0; await Frame();
        var systems = physical.Root.GetComponentsInChildren<ParticleSystem>(true);
        var times = systems.Select(ps => ps.time).ToArray(); age = deal.Age;
        var pose = physical.Root.GetComponentsInChildren<Transform>(true).Select(t => t.localToWorldMatrix).ToArray();
        await Frame(); await Frame();
        Check(age == deal.Age && systems.Select((ps, i) => Mathf.Abs(ps.time - times[i]) < .00001f).All(x => x) &&
            physical.Root.GetComponentsInChildren<Transform>(true).Select((t, i) => t.localToWorldMatrix == pose[i]).All(x => x),
            "Paused source Coin moved or simulated particles");
        Time.timeScale = 1;
        await Until(() => !Dealing(sequence), "Selection-ready original opening"); await Frame();
        Check(deal.Ready && !controller.MulliganComplete && match.confirmMulliganButton.interactable,
            "Source selection stage did not enable Confirm");
        AssertNoEarlyRules(match, controller, accepted, oneDeck, twoDeck, turn);
        match.confirmMulliganButton.onClick.Invoke();
        Check(controller.IsConfirming && !controller.MulliganComplete && match.ActionEffectsBusy && !match.TurnTimerActive,
            "Confirmed opening did not defer turn start");
        // Keep-all still shuffles the deck; preserve its instances/count, not order.
        Check(SameCards(one.Deck, oneDeck) && SameCards(two.Deck, twoDeck) && Coins(one, match) == 0 &&
            Coins(two, match) == (starter == StartingPlayerSelection.PlayerOne ? 1 : 0),
            "Confirm immediately granted Coin or first draw: coins="+Coins(one,match)+"/"+Coins(two,match)+" deck="+one.Deck.Count+"/"+two.Deck.Count+" finishing="+Finishing(sequence)+" keptBusy="+match.handDisplay.drawPresentation.IsOpeningBusy+" ready="+Property<bool>(sequence,"SelectionReady"));
        Time.timeScale = 0; await Frame(); await Frame();
        Check(!controller.MulliganComplete && !match.TurnTimerActive, "Post-Confirm source sequence ignored pause");
        Time.timeScale = 1;
        if (starter == StartingPlayerSelection.PlayerTwo)
        {
            await Until(() => Finishing(sequence), "Post-keep Coin handling");
            Check(Coins(one, match) == 0 && SameCards(one.Deck, oneDeck) && SameCards(two.Deck, twoDeck),
                "Friendly Coin granted before the physical Birth continuation");
            await Until(() => Coins(one, match) == 1, "Coin-card Summon model grant");
            Check(Property<AudioSource>(sequence, "audio") == openingAudio, "Birth orphaned the flip source");
            Check(!controller.MulliganComplete && !match.TurnTimerActive && SameCards(one.Deck, oneDeck) &&
                SameCards(two.Deck, twoDeck) && Coins(two, match) == 0,
                "Coin materialisation started first draw/clock or granted the wrong side");
            var active = Actors(sequence);
            Check(active.Length == 2 && active.All(a => a.Root.GetComponentsInChildren<Component>(true).All(c =>
                c is Transform || c is MeshFilter || c is MeshRenderer || c is ParticleSystem || c is ParticleSystemRenderer)),
                "Coin-card Summon is missing its distinct sanitized source actor");
        }
        await Until(() => controller.MulliganComplete, "Coin/card/board completion");
        var first = starter == StartingPlayerSelection.PlayerOne ? one : two;
        var second = first == one ? two : one;
        Check(!Finishing(sequence) && !Dealing(sequence) && first.Hand.Count == 4 && second.Hand.Count == 5 &&
            first.Deck.Count == 26 && second.Deck.Count == 26 && Coins(first, match) == 0 && Coins(second, match) == 1 &&
            accepted.All(c => one.Hand.Contains(c)), "Final first draw/Coin/identity counts changed");
        int countOne = one.Hand.Count, countTwo = two.Hand.Count;
        OldCompletion(controller); match.confirmMulliganButton.onClick.Invoke();
        Check(one.Hand.Count == countOne && two.Hand.Count == countTwo, "Completed callback duplicated Coin/draw");
        await Until(() => !match.handDisplay.drawPresentation.IsBusy && !match.opponentHandDisplay.drawPresentation.IsBusy,
            "First draw settling");
        Check(Actors(sequence).Length == 0, "Completed sequence retained owned Coin/card actor");
        reports.Add(starter + ": source poses/cadence, early-input guards, scaled pause, original Coin geometry/particles, deferred first turn and final counts passed");
    }

    static async Task Cancel(EffectTester match, StartingPlayerSelection starter, bool afterConfirm, List<string> reports)
    {
        await Open(match, starter, false); await Frame();
        var sequence = Sequence(match); var old = Controller(match); var one = Hand(match); var two = Hand(match, true);
        if (afterConfirm)
        {
            await Until(() => !Dealing(sequence), "Cancellation selection stage");
            match.confirmMulliganButton.onClick.Invoke();
            Check(old.IsConfirming && !old.MulliganComplete, "No pending completion to cancel");
        }
        else await Until(() => Deal(sequence).Age >= NativeMulliganOpeningDeal.CoinFlipAge + .3f, "Cancellation Coin stage");
        var roots = Actors(sequence).Select(a => a.Root).ToArray();
        var materials = roots.SelectMany(r => r.GetComponentsInChildren<Renderer>(true)).SelectMany(r => r.sharedMaterials).Where(m => m != null).Distinct().ToArray();
        var surfaces = Surfaces(sequence); var targets = surfaces.Select(s => s.Target).Where(t => t != null).ToArray();
        // Opposing Coin may already be granted at first-player EndMulligan entry.
        // Cancellation preserves accepted changes and rejects further old callbacks.
        var cancelledOne = one.Hand.ToArray(); var cancelledTwo = two.Hand.ToArray();
        var cancelledDeckOne = one.Deck.ToArray(); var cancelledDeckTwo = two.Deck.ToArray();
        int cancelledCoinsOne = Coins(one, match), cancelledCoinsTwo = Coins(two, match);
        var openingAudio = Property<AudioSource>(sequence, "audio");
        Check(openingAudio != null, "No Coin source to cancel");
        match.frontEnd.ShowMenu(); await Frame(); await Frame();
        Check(openingAudio == null && Property<AudioSource>(sequence, "audio") == null, "Leaked Coin audio on menu return");
        Check(!Dealing(sequence) && !Finishing(sequence) && !old.IsConfirming && !old.MulliganComplete &&
            Actors(sequence).Length == 0 && roots.All(r => r == null) && materials.All(m => m == null) &&
            surfaces.All(s => s.Target == null) && targets.All(t => t == null || !t.IsCreated()),
            "Menu leaked source actor/material/GPU allocation or pending flow");
        OldCompletion(old); await Frame();
        Check(one.Hand.SequenceEqual(cancelledOne) && two.Hand.SequenceEqual(cancelledTwo) &&
            one.Deck.SequenceEqual(cancelledDeckOne) && two.Deck.SequenceEqual(cancelledDeckTwo) &&
            Coins(one, match) == cancelledCoinsOne && Coins(two, match) == cancelledCoinsTwo &&
            one.CorePlayer.BoardMinions.Count == 0 && two.CorePlayer.BoardMinions.Count == 0,
            "Late cancelled completion advanced rules/AI/Coin");
        await Until(()=>match.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub return");match.frontEnd.Play();await Until(()=>!match.frontEnd.gameObject.activeSelf,"Source hub leave"); await Frame(); var fresh = Controller(match);
        Check(!ReferenceEquals(old, fresh) && !fresh.MulliganComplete && !fresh.IsConfirming && Dealing(sequence),
            "Restart retained old controller/sequence state");
        OldCompletion(old); await Frame();
        Check(!fresh.MulliganComplete && Dealing(sequence), "Old callback dismissed new match opening");
        reports.Add(starter + (afterConfirm ? " post-Confirm" : " mid-deal") + ": menu cancellation, actor/material/GPU cleanup, AI withheld and late-callback/restart guards passed");
    }

    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying && Mathf.Abs(Time.timeScale - 1) < .00001f, "Normal Play/timeScale1 required");
        var match = Object.FindAnyObjectByType<EffectTester>(); Check(match != null, "No active composition root");
        var starter = match.startingPlayer; bool manual = match.manualControlMode;
        var random = UnityEngine.Random.state; var reports = new List<string>();
        try
        {
            foreach (var side in new[] { StartingPlayerSelection.PlayerOne, StartingPlayerSelection.PlayerTwo })
            {
                await Complete(match, side, reports);
                await Cancel(match, side, false, reports);
                await Cancel(match, side, true, reports);
            }
            return "PASS original opening: " + string.Join("; ", reports) + ". Normal model instances; no fixture saved. Full intro/audio/compositor parity is separate.";
        }
        finally
        {
            Time.timeScale = 1; match.frontEnd.ShowMenu(); match.startingPlayer = starter;
            match.manualControlMode = manual; UnityEngine.Random.state = random;
        }
    }
}
