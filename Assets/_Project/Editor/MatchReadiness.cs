using System;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Editor-only so individual Tools scripts can use the same live UI gates.
public static class MatchReadiness
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    // Cache field metadata only. GetValue reads the current match each time.
    [NoAutoStaticsCleanup]
    static readonly FieldInfo Mulligan = typeof(EffectTester).GetField("mulliganController", Private);
    [NoAutoStaticsCleanup]
    static readonly FieldInfo Manager = typeof(EffectTester).GetField("gameManager", Private);

    static async Task Until(Func<bool> ready, string stage, int seconds = 60)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!ready())
        {
            if (!EditorApplication.isPlaying)
                throw new InvalidOperationException("Play mode ended while waiting for " + stage);
            if (timer.Elapsed.TotalSeconds >= seconds)
                throw new TimeoutException($"Timed out after {seconds}s waiting for {stage} (frame {Time.frameCount})");
            await Task.Delay(20);
        }
    }

    static bool Available(Button button) => button != null && button.isActiveAndEnabled && button.IsInteractable();

    static void Click(Button button)
    {
        if (!Available(button) || EventSystem.current == null)
            throw new InvalidOperationException("Expected an enabled match button and an active EventSystem");
        var pointer = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            position = button.transform.position
        };
        if (!ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler))
            throw new InvalidOperationException("No click handler for " + button.name);
    }

    public static Task MenuReady(FrontEndController ui)
    {
        var menu = ui.mainMenu.GetComponent<NativeMenuPresentation>();
        return Until(() => ui.mainMenu.activeInHierarchy && !ui.deckScreen.activeInHierarchy &&
            !ui.tableSurface.activeInHierarchy && (menu == null || menu.InputReady) &&
            Available(ui.playButton) && Available(ui.chooseDeckButton), "hub transition and Play/Collection input");
    }

    public static Task ReturnToMenu(EffectTester match)
    {
        match.frontEnd.ShowMenu();
        return MenuReady(match.frontEnd);
    }

    public static async Task Open(EffectTester match)
    {
        if (!match.frontEnd.mainMenu.activeInHierarchy)
            await ReturnToMenu(match);
        else
            await MenuReady(match.frontEnd);
        await Enter(match, match.frontEnd.playButton);
    }

    public static async Task PlayAgain(EffectTester match)
    {
        await ResultReady(match);
        await Enter(match, match.playAgainButton);
    }

    static async Task Enter(EffectTester match, Button button)
    {
        var one = match.faceView.Player;
        var two = match.opponentFaceView.Player;
        var previous = Mulligan.GetValue(match);
        Click(button);
        await Until(() => !match.frontEnd.gameObject.activeSelf && match.frontEnd.tableSurface.activeInHierarchy &&
            match.faceView.Player != null && match.faceView.Player != one &&
            match.opponentFaceView.Player != null && match.opponentFaceView.Player != two &&
            Mulligan.GetValue(match) is MulliganController current && current != previous &&
            match.mulliganPanel.gameObject.activeInHierarchy, button.name + " to create both players and a fresh mulligan");
        await Until(() => (match.openingSequence == null || match.openingSequence.SelectionReady) &&
            Available(match.confirmMulliganButton), "the deal to enable selection and Confirm");
    }

    public static async Task Confirm(EffectTester match)
    {
        var controller = (MulliganController)Mulligan.GetValue(match);
        Click(match.confirmMulliganButton);
        await Until(() => controller.MulliganComplete && !match.mulliganPanel.gameObject.activeInHierarchy,
            "confirmed mulligan to complete the kept cards and Coin sequence");
    }

    // The controller completes before the first draw flight or queued AI actions finish.
    public static async Task ConfirmAndSettle(EffectTester match)
    {
        await Confirm(match);
        await Until(() => match.TurnTimerActive && (match.manualControlMode || !match.IsOpponentTurn) &&
            Idle(match), "first playable turn, draws and opponent handoff");
    }

    public static async Task Begin(EffectTester match)
    {
        await Open(match);
        await ConfirmAndSettle(match);
        await EndTurnReady(match);
    }

    public static bool Idle(EffectTester match) => !match.ActionEffectsBusy &&
        Manager.GetValue(match) is GameManager manager && !manager.OpponentTurnPendingCompletion &&
        match.handDisplay.drawPresentation?.IsBusy != true &&
        match.opponentHandDisplay.drawPresentation?.IsBusy != true;

    public static Task EndTurnReady(EffectTester match)
    {
        var button = match.endTurnButton;
        var presentation = button.GetComponent<NativeTurnButtonPresentation>();
        return Until(() => Available(button) && (presentation == null || !presentation.IsTransitioning),
            "End Turn input after the button transition");
    }

    // Called only after the opening counts have been checked on a settled manual turn.
    public static async Task PassOpeningTurn(EffectTester match)
    {
        bool second = match.IsOpponentTurn;
        var button = match.endTurnButton;
        var presentation = button.GetComponent<NativeTurnButtonPresentation>();
        if (!match.manualControlMode || match.TimedTurnNumber != 1 || !match.TurnTimerActive ||
            !Idle(match) || !Available(button) || (presentation != null && presentation.IsTransitioning))
            throw new InvalidOperationException("End Turn unavailable on settled manual opening for " +
                (second ? "Player Two" : "Player One"));
        Click(button);
        await Until(() => Idle(match), "first manual turn handoff");
        await EndTurnReady(match);
        if (match.TimedTurnNumber != 2 || match.IsOpponentTurn == second || !match.TurnTimerActive)
            throw new InvalidOperationException("Opening End Turn did not pass control exactly once");
    }

    public static async Task ResultReady(EffectTester match)
    {
        // GameManager exposes the result before the death presenter hides it in LateUpdate.
        int frame = Time.frameCount;
        await Until(() => Time.frameCount != frame, "the result presentation frame");
        await Until(() => Manager.GetValue(match) is GameManager manager && manager.GameOver &&
            Idle(match) && match.gameOverText.gameObject.activeInHierarchy && Available(match.playAgainButton),
            "hero death to release the result and Play Again");
    }
}
