// Installed in the disposable UI assembly by profile.py. No production hooks.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Clock = System.Diagnostics.Stopwatch;

public static class PhaseOneProfile
{
    struct Sample
    {
        public int frame, cycle, collections;
        public string phase, metric;
        public long ticks, bytes;
    }

    // Allocate once. File I/O and formatting happen after the workload.
    static readonly List<Sample> samples = new(200000);
    static readonly List<string> census = new();
    static readonly Dictionary<Camera, Scope> cameras = new();
    static readonly Dictionary<Camera, string> names = new();
    static HashSet<GameObject> previous = new();
    static string phase, output;
    static int cycle, frame;
    static ProfilerRecorder allocated;
    static ProfilerRecorder allocationEvents;
    static EffectTester game;
    static FrontEndController front;

    public readonly struct Scope : IDisposable
    {
        readonly string metric;
        readonly long start;
        readonly int collections;

        public Scope(string name)
        {
            metric = name;
            collections = GC.CollectionCount(0);
            start = Clock.GetTimestamp();
        }

        public void Dispose()
        {
            if (phase == null) return;
            long elapsed = Clock.GetTimestamp() - start;
            samples.Add(new Sample {
                frame = frame, cycle = cycle, phase = phase, metric = metric,
                ticks = elapsed,
                // Unity completes the preceding frame's counters before NextFrameAsync.
                bytes = metric == "frame" ? allocated.LastValue : 0,
                collections = GC.CollectionCount(0) - collections
            });
        }
    }

    static void BeginCamera(ScriptableRenderContext context, Camera camera)
    {
        if (phase == null) return;
        if (!names.TryGetValue(camera, out string name))
            names[camera] = name = "camera/" + camera.name.Replace(',', '_');
        cameras[camera] = new Scope(name);
    }

    static void EndCamera(ScriptableRenderContext context, Camera camera)
    {
        if (!cameras.TryGetValue(camera, out var timer)) return;
        timer.Dispose();
        cameras.Remove(camera);
    }

    static T Field<T>(string name) => (T)typeof(EffectTester)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);

    static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    static async Task Step(string label, Action action = null)
    {
        frame = Time.frameCount;
        phase = label;
        using (new Scope("frame"))
        {
            if (action != null)
                using (new Scope("action")) action();
            await Awaitable.NextFrameAsync();
        }
        samples.Add(new Sample { cycle = cycle, frame = frame, phase = phase,
            metric = "gcEvents", bytes = allocationEvents.LastValue });
        phase = null;
        Check(Time.frameCount == frame + 1, "Nonconsecutive frames in " + label);
    }

    static async Task Until(string label, Func<bool> ready)
    {
        var limit = Time.realtimeSinceStartupAsDouble + 60;
        while (!ready())
        {
            if (Time.realtimeSinceStartupAsDouble > limit) throw new TimeoutException(label);
            await Step(label);
        }
    }

    static async Task Frames(string label, int count)
    {
        for (int i = 0; i < count; i++) await Step(label);
    }

    // Census and its recovery frames are excluded from wall time and allocation samples.
    static async Task Snapshot(string label)
    {
        Check(phase == null, "Overlapping census");
        long mono = Profiler.GetMonoUsedSizeLong();
        var live = Resources.FindObjectsOfTypeAll<GameObject>().Where(o => o.scene.isLoaded).ToHashSet();
        int added = live.Count(o => !previous.Contains(o));
        int gone = previous.Count - live.Count + added;
        previous = live;
        var rts = Resources.FindObjectsOfTypeAll<RenderTexture>().Where(r => r.IsCreated()).ToArray();
        long size = rts.Sum(r => Profiler.GetRuntimeMemorySizeLong(r));
        census.Add(string.Join(",", cycle, label, live.Count, added, gone, rts.Length, size,
            rts.Count(r => r.name == "AreaSpellRT"), Camera.allCamerasCount, mono));
        names.Clear();
        for (int i = 0; i < 4; i++) await Awaitable.NextFrameAsync();
    }

    static bool MenuReady() => front.mainMenu.activeInHierarchy &&
        front.mainMenu.GetComponent<NativeMenuPresentation>().InputReady;

    static async Task Collection()
    {
        await Step("enterCollection", front.ChooseDeck);
        await Until("enterCollection", () => front.deckScreen.activeInHierarchy && front.BrowsingDecks);
        await Frames("settle", 8);
        await Step("newDeck", front.NewDeck);
        await Frames("settle", 8);
        var book = front.deckScreen.GetComponent<NativeCollectionPresentation>();
        var input = front.deckScreen.GetComponentInChildren<TMPro.TMP_InputField>();
        Check(!front.BrowsingDecks && front.Draft.Count == 0 && front.ResultCount == 26, "Unexpected draft");
        await Frames("bookIdle", 120);
        for (int i = 0; i < 10; i++)
        {
            await Step("page", front.nextButton.onClick.Invoke);
            Check(front.previousButton.interactable, "Next page rejected");
            await Step("page", front.previousButton.onClick.Invoke);
        }
        for (int i = 0; i < 5; i++)
            foreach (string text in new[] { "f", "fr", "fro", "frost", "frostbolt", "" })
            {
                await Step("search", () => input.text = text);
                Check(front.SearchFilter == text && (text != "frostbolt" || front.ResultCount == 1), "Search rejected");
            }
        var cards = game.cardPool;
        await Snapshot("empty");
        for (int i = 0; i < 20; i++)
        {
            var card = cards[i];
            await Step("fill", () => front.AddCard(card));
        }
        Check(front.Draft.Count == 20, "Draft fill failed");
        await Frames("settle", 6);
        await Snapshot("twenty");
        for (int i = 0; i < 20; i++)
        {
            await Step("add", () => front.AddCard(cards[20]));
            Check(front.Draft.Count == 21, "Add rejected");
            if (i == 0) await Snapshot("added");
            await Step("remove", () => front.RemoveCard(cards[20]));
            Check(front.Draft.Count == 20, "Remove rejected");
            if (i == 0) await Snapshot("removed");
        }
        await Snapshot("editsDone");
        var page = book.LiveContent;
        for (int i = 0; i < 40; i++)
            await Step("scroll", () => front.selectedScroll.verticalNormalizedPosition = i % 2);
        Check(page == book.LiveContent, "Scroll replaced the page");
        await Step("back", front.backButton.onClick.Invoke);
        await Frames("settle", 6);
        Check(front.BrowsingDecks && front.DeckCount == 0, "Draft persisted");
        await Step("leaveCollection", front.backButton.onClick.Invoke);
        await Until("leaveCollection", MenuReady);
        Check(book.LiveContent == null && !book.sourceCamera.isActiveAndEnabled, "Collection retained");
        await Frames("settle", 10);
        await Snapshot("afterBook");
    }

    static async Task Match()
    {
        UnityEngine.Random.InitState(20261222);
        if (cycle == 1) await Step("play", front.Play);
        else await Step("replay", game.playAgainButton.onClick.Invoke);
        await Until("deal", () => game.mulliganPanel.gameObject.activeInHierarchy &&
            game.openingSequence.SelectionReady && game.confirmMulliganButton.IsInteractable());
        Check(!game.heroPowerButton.gameObject.activeSelf && !game.opponentHeroPowerButton.gameObject.activeSelf,
            "Power visible in mulligan");
        await Step("confirm", game.confirmMulliganButton.onClick.Invoke);
        await Until("opening", () => game.TurnTimerActive && !game.ActionEffectsBusy &&
            !game.handDisplay.drawPresentation.IsBusy && game.endTurnButton.IsInteractable());
        Check(game.TimedTurnNumber == 1 && !game.IsOpponentTurn, "Unexpected starter");
        await Snapshot("opened");
        var one = Field<PlayerHand>("playerOneHand");
        var two = Field<PlayerHand>("playerTwoHand");
        var manager = Field<GameManager>("gameManager");
        var refresh = (Action)typeof(EffectTester).GetMethod("RefreshAll",
            BindingFlags.Instance | BindingFlags.NonPublic).CreateDelegate(typeof(Action), game);
        var art = game.cardPool.First(c => c.cardType == CardType.Minion && c.artwork != null).artwork;
        var spell = game.cardPool.Single(c => c.cardName == "Arcane Explosion");
        var high = game.cardPool.Single(c => c.cardName == "Flamestrike");
        foreach (var hand in new[] { one, two })
        {
            hand.Hand.Clear();
            for (int i = 0; i < 5; i++) hand.AddCardToHand(game.cardPool[i]);
            for (int i = 0; i < 3; i++) hand.CorePlayer.BoardMinions.Add(new Minion("Profile", 1, 5, false, art));
        }
        refresh();
        await Frames("settle", 15);
        await Frames("matchIdle", 120);
        await Snapshot("populated");
        await Step("refresh", refresh);
        await Snapshot("refreshed");
        for (int i = 0; i < 19; i++) await Step("refresh", refresh);
        await Frames("settle", 6);
        await Snapshot("refreshDone");

        // Real AI decision and attack callbacks. Two sturdy attackers survive the human cast.
        foreach (var hand in new[] { one, two })
        {
            hand.Hand.Clear();
            hand.AddCardToHand(spell);
            hand.Deck[0] = new CardInstance(high);
            var minions = hand.CorePlayer.BoardMinions;
            minions.Clear();
            minions.Add(new Minion("Lethal", 1, 1, false, art));
            minions.Add(new Minion("A", 1, 8, false, art));
            minions.Add(new Minion("B", 1, 8, false, art));
        }
        one.CorePlayer.CurrentMana = spell.manaCost;
        two.CorePlayer.MaxMana = spell.manaCost - 1;
        int attacks = 0;
        Field<HearthstoneClone.AI.AIController>("aiController").AttackResolved += (_, _) => attacks++;
        refresh();
        await Frames("settle", 8);
        await Step("areaCast", () => {
            Check(one.PlayCard(one.Hand.Single(), Field<GameContext>("context")), "Spell rejected");
            manager.AfterGameAction();
        });
        Check(game.areaSpellAnimator.IsBusy && two.CorePlayer.BoardMinions.Count == 2, "Missing human area hits");
        await Snapshot("areaLive");
        await Until("areaEffect", () => !game.ActionEffectsBusy && game.endTurnButton.IsInteractable());
        await Step("endTurn", game.endTurnButton.onClick.Invoke);
        Check(manager.OpponentTurnPendingCompletion && game.areaSpellAnimator.IsBusy && attacks == 2 &&
            !game.TurnTimerActive && one.CorePlayer.BoardMinions.Count == 2, "AI scenario changed");
        await Snapshot("aiLive");
        await Until("aiEffects", () => game.TimedTurnNumber == 3 && game.TurnTimerActive && !game.ActionEffectsBusy);
        await Frames("settle", 20);
        Check(!game.IsOpponentTurn && !game.areaSpellAnimator.IsBusy, "AI did not hand off");
        await Snapshot("aiDone");
        await Step("lethal", () => { two.CorePlayer.TakeDamage(100); manager.AfterGameAction(); });
        await Until("death", () => game.playAgainButton.isActiveAndEnabled && game.playAgainButton.IsInteractable());
        await Snapshot("result");
    }

    static void Export()
    {
        using var writer = new StreamWriter(Path.Combine(output, "samples.csv"));
        writer.WriteLine("cycle,frame,phase,metric,ms,bytes,collections");
        foreach (var s in samples)
            writer.WriteLine(FormattableString.Invariant($"{s.cycle},{s.frame},{s.phase},{s.metric},{s.ticks * 1000.0 / Clock.Frequency:F6},{s.bytes},{s.collections}"));
        File.WriteAllLines(Path.Combine(output, "objects.csv"),
            new[] { "cycle,phase,live,added,gone,rt,rtBytes,areaRT,cameras,monoBytes" }.Concat(census));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static async void Start()
    {
        output = Environment.GetEnvironmentVariable("HC_PROFILE_DIR");
        if (Application.isEditor || Application.productName != "HearthCloneProfileScratch" || string.IsNullOrEmpty(output)) return;
        try
        {
            Application.runInBackground = true;
            await Awaitable.NextFrameAsync();
            game = Object.FindAnyObjectByType<EffectTester>();
            front = game.frontEnd;
            Check(front.DeckCount == 0, "Empty disposable preferences required");
            game.startingPlayer = StartingPlayerSelection.PlayerOne;
            game.manualControlMode = false;
            Debug.Log($"PROFILE {Application.unityVersion} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} {QualitySettings.names[QualitySettings.GetQualityLevel()]} vsync={QualitySettings.vSyncCount} cap={Application.targetFrameRate}");
            allocated = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            allocationEvents = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC.Alloc", 1,
                ProfilerRecorderOptions.Default | ProfilerRecorderOptions.CollectOnlyOnCurrentThread);
            Debug.Log($"PROFILE counters frame={allocated.Valid} event={allocationEvents.Valid}");
            RenderPipelineManager.beginCameraRendering += BeginCamera;
            RenderPipelineManager.endCameraRendering += EndCamera;
            await Until("intro", MenuReady);
            await Frames("settle", 20);
            await Snapshot("start");
            for (cycle = 1; cycle <= 2; cycle++)
            {
                await Frames("menuIdle", 120);
                await Collection();
            }
            for (cycle = 1; cycle <= 3; cycle++) await Match();
            await Step("return", front.ShowMenu);
            await Until("return", MenuReady);
            await Frames("returnedIdle", 120);
            await Snapshot("end");
            Check(front.DeckCount == 0 && samples.Any(s => s.phase == "add" && s.bytes > 0),
                "Missing allocations or changed archive");
            Export();
            Debug.Log("PROFILE PASS " + samples.Count);
            Application.Quit(0);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            Export();
            Application.Quit(1);
        }
        finally
        {
            allocated.Dispose();
            allocationEvents.Dispose();
        }
    }
}
