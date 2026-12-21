// Copy into Assets only in a disposable HearthstoneTable Linux player project.
// Set productName to HearthCloneAreaScratch and isolate XDG_CONFIG_HOME.
// Launch with -verifyAreaSpells and graphics enabled. Exit 0 means all checks passed.
#if UNITY_STANDALONE_LINUX && !UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEngine;
using Object = UnityEngine.Object;

public static class VerifyAreaSpellPlayer
{
    static T Field<T>(EffectTester match, string name) =>
        (T)typeof(EffectTester).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(match);

    static void Check(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }

    static async Task Until(Func<bool> ready, string stage)
    {
        double deadline = Time.realtimeSinceStartupAsDouble + 45;
        while (!ready())
        {
            if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException(stage);
            await Awaitable.NextFrameAsync();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static async void Run()
    {
        if (Application.productName != "HearthCloneAreaScratch" ||
            !Environment.GetCommandLineArgs().Contains("-verifyAreaSpells")) return;
        try
        {
            await Awaitable.NextFrameAsync();
            var match = Object.FindAnyObjectByType<EffectTester>();
            match.manualControlMode = true;
            match.startingPlayer = StartingPlayerSelection.PlayerOne;
            var menu = match.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>();
            await Until(() => menu.InputReady, "menu");
            match.frontEnd.Play();
            await Until(() => match.openingSequence.SelectionReady && match.confirmMulliganButton.isActiveAndEnabled
                && match.confirmMulliganButton.IsInteractable(), "mulligan");
            match.confirmMulliganButton.onClick.Invoke();
            await Until(() => match.TurnTimerActive && !match.ActionEffectsBusy, "opening");
            var animator = match.areaSpellAnimator;
            var template = animator.particleTemplate;
            Check(template != null && template.shader.name == "Universal Render Pipeline/Particles/Unlit"
                && template.shader.isSupported, "Particle dependency missing or unsupported");
            animator.particleTemplate = null;
            try { await Cast(match, "Flamestrike", false); }
            finally { animator.particleTemplate = template; }

            for (int side = 0; side < 2; side++)
            {
                Check(match.IsOpponentTurn == (side == 1), "Wrong active player");
                foreach (var name in new[] { "Flamestrike", "Arcane Explosion", "Cone of Cold", "Blizzard" })
                    await Cast(match, name, true);
                var button = match.endTurnButton;
                var turn = match.TimedTurnNumber;
                var presentation = button.GetComponent<NativeTurnButtonPresentation>();
                await Until(() => button.isActiveAndEnabled && button.IsInteractable() && !presentation.IsTransitioning,
                    "End Turn input");
                button.onClick.Invoke();
                await Until(() => match.TimedTurnNumber == turn + 1 && !match.ActionEffectsBusy, "turn handoff");
            }
            Debug.Log("AREA PASS both sides and turn handoffs");
            Application.Quit(0);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            Application.Quit(1);
        }
    }

    static async Task Cast(EffectTester match, string name, bool render)
    {
        bool second = match.IsOpponentTurn;
        var hand = Field<PlayerHand>(match, second ? "playerTwoHand" : "playerOneHand");
        var context = Field<GameContext>(match, "context");
        var manager = Field<GameManager>(match, "gameManager");
        var caster = hand.CorePlayer;
        var enemy = context.Board.GetOpponent(caster);
        var card = match.cardPool.Single(c => c.cardName == name);
        var art = match.cardPool.First(c => c.cardType == CardType.Minion && c.artwork != null).artwork;
        var lethal = new Minion("Lethal", 1, 1, false, art);
        var survivor = new Minion("Survivor", 1, 10, false, art);
        caster.BoardMinions.Clear();
        enemy.BoardMinions.Clear();
        enemy.BoardMinions.Add(lethal);
        enemy.BoardMinions.Add(survivor);
        hand.Hand.Clear();
        hand.AddCardToHand(card);
        caster.CurrentMana = 10;
        manager.AfterGameAction();
        await Awaitable.NextFrameAsync();
        var target = name == "Cone of Cold" ? new Target(lethal) : new Target(caster);
        Check(hand.PlayCard(hand.Hand.Single(), context, target), name + " rejected");
        manager.AfterGameAction();
        Check(hand.Hand.Count == 0 && caster.CurrentMana == 10 - card.manaCost, name + " payment");
        Check(lethal.IsDead && enemy.BoardMinions.Single() == survivor &&
            survivor.CurrentHealth == 10 - ((IAreaDamageEffect)card.onPlayEffect).DamageAmount, name + " damage");
        Check(match.areaSpellAnimator.IsBusy == render, name + " stage state");
        if (render)
        {
            var stage = GameObject.Find("AreaSpellStage");
            var camera = stage.GetComponentInChildren<Camera>();
            await Until(() => stage == null || stage.GetComponentInChildren<ParticleSystem>() != null, name + " emission");
            Check(stage != null, name + " missing particles");
            var particles = stage.GetComponentsInChildren<ParticleSystemRenderer>();
            Check(particles.All(p => p.sharedMaterial.shader == match.areaSpellAnimator.particleTemplate.shader &&
                p.sharedMaterial.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT")), name + " particle variant");
            bool painted = false;
            while (stage != null && match.areaSpellAnimator.IsBusy && !painted)
            {
                await Awaitable.EndOfFrameAsync();
                if (camera != null && camera.targetTexture != null) painted = HasPaint(camera.targetTexture);
            }
            Check(painted, name + " empty particle render");
        }
        await Until(() => !match.ActionEffectsBusy && GameObject.Find("AreaSpellStage") == null &&
            GameObject.Find("AreaSpellOverlay") == null, name + " cleanup");
        Debug.Log($"AREA PASS {caster.PlayerName} {name} render={render} mana={caster.CurrentMana} survivor={survivor.CurrentHealth}");
    }

    static bool HasPaint(RenderTexture source)
    {
        var previous = RenderTexture.active;
        var small = RenderTexture.GetTemporary(64, 32, 0);
        var pixels = new Texture2D(64, 32, TextureFormat.RGBA32, false);
        try
        {
            Graphics.Blit(source, small);
            RenderTexture.active = small;
            pixels.ReadPixels(new Rect(0, 0, 64, 32), 0, 0);
            // All three schools contain green. Clear black and error magenta do not.
            return pixels.GetPixels32().Any(p => p.g > 2);
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(small);
            Object.Destroy(pixels);
        }
    }
}
#endif
