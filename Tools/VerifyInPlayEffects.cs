using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

// Copy to the disposable Editor project, then call Main in Play Mode.
public static class VerifyInPlayEffects
{
    static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
    static async Task Frames(int count = 3)
    {
        while (count-- > 0) await Awaitable.NextFrameAsync();
    }
    static MaterialPropertyBlock Paint(NativeMinionPresentation native)
    {
        var paint = new MaterialPropertyBlock();
        native.highlight.GetPropertyBlock(paint);
        return paint;
    }
    static NativeIceShatter[] Bursts() => Object.FindObjectsByType<NativeIceShatter>(FindObjectsSortMode.None);

    public static async Task<string> Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        var manual = game.manualControlMode;
        var starter = game.startingPlayer;
        var scale = Time.timeScale;
        try
        {
            game.manualControlMode = true;
            game.startingPlayer = StartingPlayerSelection.PlayerOne;
            await MatchReadiness.Begin(game);
            var one = game.faceView.Player;
            var two = game.opponentFaceView.Player;
            Minion Add(Player owner, string name, bool rested = false, bool frozen = false)
            {
                var card = game.Database.ActiveCards.Single(c => c.cardName == name);
                var m = new Minion(name, card.attack, card.health, card.hasTaunt, card.artwork, card.hasCharge);
                if (rested) m.HasSummoningSickness = false;
                if (frozen) m.Freeze();
                owner.BoardMinions.Add(m);
                return m;
            }
            NativeMinionPresentation Native(Minion m)
            {
                var board = one.BoardMinions.Contains(m) ? game.boardDisplay : game.opponentBoardDisplay;
                return board.GetViewTransform(m).GetComponent<NativeMinionPresentation>();
            }
            async Task Refresh()
            {
                typeof(EffectTester).GetMethod("RefreshBoardDisplay", BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(game, null);
                await Frames();
            }
            var wisp = Add(one, "Wisp", true);
            var wolf = Add(one, "Wolf Rider");
            var zero = Add(one, "Shieldbearer", true);
            var taunt = Add(one, "Sen'jin Shieldmasta", true, true);
            var asleep = Add(one, "War Golem");
            var plain = Add(two, "Chillwind Yeti", true, true);
            var grunt = Add(two, "Frostwolf Grunt", true);
            await Refresh();
            Check(Native(wisp).highlight.enabled && Native(wolf).highlight.enabled, "Ready or Charge missing");
            foreach (var m in new[] { zero, taunt, asleep, plain, grunt })
                Check(!Native(m).highlight.enabled, "Unexpected readiness on " + m.MinionName);
            var director = Native(zero).stage.GetComponentInParent<GrizzlyTauntPrototypeDirector>();
            var wait = System.Diagnostics.Stopwatch.StartNew();
            while (Native(taunt).GetComponent<GrizzlyTauntPrototype>().SourceAge < 1.05f)
            {
                Check(wait.Elapsed.TotalSeconds < 6, "Shield never settled");
                await Frames();
            }
            Check(director.PlayedTauntSounds == 3, "Expected three different Taunt instances");
            foreach (var m in new[] { taunt, plain })
            {
                var n = Native(m);
                var frost = n.actor.Find("Card_Play_Ally_Frozen(Clone)");
                Check(frost != null && frost.gameObject.activeInHierarchy, "Missing frozen actor");
                var parts = frost.GetComponentsInChildren<MeshRenderer>();
                Check(parts.Length == 3 && parts.All(r => r.enabled && r.sharedMaterial.shader.isSupported &&
                    r.sharedMaterial.mainTexture != null), "Missing frozen surface");
                Check(frost.GetComponentInChildren<ParticleSystem>().isPlaying, "Mist missing");
                Check(!n.GetComponent<MinionView>().frozenVisual.activeSelf && n.taunt.gameObject.activeSelf == m.HasTaunt,
                    "Frozen oval or Taunt conflict");
            }

            var initial = Native(wisp);
            float seed = Paint(initial).GetFloat("_Seed");
            var pointer = new PointerEventData(EventSystem.current) { position = initial.transform.position };
            ExecuteEvents.Execute(initial.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            await Frames();
            var hover = Paint(initial);
            Check(hover.GetFloat("_VflareSpeed") == 4 && hover.GetFloat("_Intensity") == 1.4f &&
                hover.GetFloat("_ColorIntensity") == 1.6f && hover.GetVector("_Colorize").x > .52f &&
                hover.GetTexture("_MainTex") == initial.normalHighlight, "In-play hover profile missing");
            ExecuteEvents.Execute(initial.gameObject, pointer, ExecuteEvents.pointerExitHandler);
            await Frames();
            Check(Paint(initial).GetFloat("_VflareSpeed") == 0, "Pointer exit retained overrides");
            initial.GetComponent<MinionView>().button.onClick.Invoke();
            await Frames();
            var selected = Native(wisp);
            Check(selected != initial && selected.GetComponent<MinionView>().PresentationSelected &&
                selected.highlight.enabled && Paint(selected).GetFloat("_Seed") == seed, "Selection reset the flare");
            selected.GetComponent<MinionView>().button.onClick.Invoke();
            await Frames();
            wolf.HasAttackedThisTurn = true;
            Native(wolf).GetComponent<MinionView>().SetMinion(wolf, null, true, true);
            await Frames();
            Check(!Native(wolf).highlight.enabled, "Stale selection advertised a spent attacker");
            await Refresh();
            Check(Bursts().Length == 0 && director.PlayedTauntSounds == 3, "Rebuild replayed effects");

            await MatchReadiness.PassOpeningTurn(game);
            await Frames();
            Check(!taunt.IsFrozen && plain.IsFrozen && Native(grunt).highlight.enabled &&
                !Native(wisp).highlight.enabled, "Owner thaw or second-side readiness failed");
            Check(Paint(Native(grunt)).GetTexture("_MainTex") == Native(grunt).tauntHighlight,
                "Ready Taunt has the wrong silhouette");
            Check(Native(taunt).taunt.gameObject.activeSelf &&
                Native(taunt).actor.GetComponentsInChildren<ParticleSystem>().Length == 0, "Thaw lost shield or left ice");
            Time.timeScale = .1f;
            plain.EndTurn();
            await Refresh();
            var centre = Native(plain).actor.position;
            var burst = Bursts().SingleOrDefault(b => Vector3.Distance(b.transform.position, centre) < .01f);
            Check(burst != null, "Thaw missing from " + centre + ". Shatter positions " +
                string.Join(", ", Bursts().Select(b => b.transform.position.ToString())));
            var audio = burst.GetComponentInChildren<AudioSource>();
            Check(audio.clip.name.StartsWith("Shared_Frost_Impact_Small_") && audio.pitch >= 1 && audio.pitch <= 1.2f,
                "Unexpected thaw cue");
            Check(burst.GetComponentsInChildren<ParticleSystem>().Count(p => p.isPlaying) == 2, "Missing shatter systems");
            Check(burst.GetComponentsInChildren<ParticleSystemRenderer>().Any(r => r.sharedMaterial.GetFloat("_DstBlend") == 1),
                "Shatter light must be additive");
            await Refresh();
            Check(Bursts().Count(b => Vector3.Distance(b.transform.position, Native(plain).actor.position) < .01f) == 1 &&
                burst != null && director.PlayedTauntSounds == 3, "Refresh duplicated or removed thaw");
            Time.timeScale = 1;
            await MatchReadiness.ReturnToMenu(game);
            Check(Bursts().Length == 0 && burst == null && director.ActiveBirths == 0, "Menu retained status effects");
            return "Both owners, ready, Charge, sleep, spent, hover, selection continuity, zero attack, Taunt with Freeze, owner thaw, shards, sound selection, refresh and menu cleanup passed";
        }
        finally
        {
            Time.timeScale = scale;
            game.manualControlMode = manual;
            game.startingPlayer = starter;
            if (!game.frontEnd.mainMenu.activeInHierarchy) game.frontEnd.ShowMenu();
        }
    }
}
