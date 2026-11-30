using System;
using System.Collections;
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

// UI-driven automated smoke, not a physical manual playtest. No model/deck/mana/HP
// injection, scene save, preference write, injected deadline or production timing change.
public static class ObserveMatchParity
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    const int MaxHalfTurns = 160, MaxHumanActions = 64;
    static T Field<T>(EffectTester e, string name) => (T)typeof(EffectTester).GetField(name, Private).GetValue(e);
    static PlayerHand Hand(EffectTester e, bool opponent = false) => Field<PlayerHand>(e, opponent ? "playerTwoHand" : "playerOneHand");
    static bool Over(EffectTester e) => Field<GameManager>(e, "gameManager")?.GameOver == true;
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }

    static PointerEventData Pointer(Vector2 position) => new PointerEventData(EventSystem.current)
    { pointerId = -1, button = PointerEventData.InputButton.Left, position = position, pressPosition = position, clickCount = 1 };

    static bool Click(Button button)
    {
        if (button == null || !button.gameObject.activeInHierarchy || !button.IsInteractable()) return false;
        return ExecuteEvents.Execute(button.gameObject, Pointer(ScreenCenter(button)), ExecuteEvents.pointerClickHandler);
    }

    static Camera UiCamera(Component c)
    {
        var canvas = c.GetComponentInParent<Canvas>()?.rootCanvas;
        return canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }
    static Vector2 ScreenCenter(Component c)
    {
        var rect = c.transform as RectTransform;
        return RectTransformUtility.WorldToScreenPoint(UiCamera(c), rect != null ? rect.TransformPoint(rect.rect.center) : c.transform.position);
    }
    static IEnumerable<Vector2> Points(RectTransform rect)
    {
        float[] samples = { .5f, .2f, .8f, .05f, .95f };
        var camera = UiCamera(rect);
        foreach (float y in samples) foreach (float x in samples)
        {
            var local = new Vector3(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, x), Mathf.Lerp(rect.rect.yMin, rect.rect.yMax, y), 0);
            var point = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(local));
            if (point.x >= 0 && point.x < Screen.width && point.y >= 0 && point.y < Screen.height) yield return point;
        }
    }
    static List<RaycastResult> Hits(Vector2 point)
    {
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(Pointer(point), hits); return hits;
    }
    static bool FindPoint(RectTransform rect, Func<List<RaycastResult>, bool> accepts, out Vector2 point)
    {
        foreach (var candidate in Points(rect)) if (accepts(Hits(candidate))) { point = candidate; return true; }
        point = default; return false;
    }

    static int Areas(EffectTester e)
    {
        if (e.areaSpellAnimator == null) return 0;
        return ((ICollection)typeof(AreaSpellAnimator).GetField("stages", Private).GetValue(e.areaSpellAnimator)).Count;
    }
    static bool DeathBusy(EffectTester e) => UnityEngine.Object.FindObjectsByType<NativeHeroDeathPresentation>(FindObjectsInactive.Include)
        .Any(p => p.match == e && p.isActiveAndEnabled && p.IsBusy);
    static bool Idle(EffectTester e) => !e.ActionEffectsBusy && !Field<GameManager>(e, "gameManager").OpponentTurnPendingCompletion && Areas(e) == 0 &&
        (e.handDisplay.drawPresentation == null || !e.handDisplay.drawPresentation.IsBusy) &&
        (e.opponentHandDisplay.drawPresentation == null || !e.opponentHandDisplay.drawPresentation.IsBusy) && !DeathBusy(e);

    static async Task Until(Func<bool> condition, string message, int seconds = 180)
    {
        var wall = System.Diagnostics.Stopwatch.StartNew();
        while (!condition())
        {
            if (wall.Elapsed.TotalSeconds > seconds) throw new Exception(message);
            await Task.Delay(20);
        }
    }
    static async Task Frame()
    {
        int frame = Time.frameCount;
        await Until(() => Time.frameCount != frame, "Editor did not advance a frame", 20);
    }
    static async Task Settle(EffectTester e)
    {
        await Frame();
        await Until(() => Idle(e), "Action/draw/area/death presentation did not settle");
        Validate(e);
    }

    static string State(EffectTester e)
    {
        var turns = Field<TurnManager>(e, "turnManager");
        if (turns == null) return "no match";
        string PlayerState(PlayerHand hand) => hand == null ? "absent" :
            $"hp={hand.CorePlayer.Health}/{hand.CorePlayer.MaxHealth},armor={hand.CorePlayer.Armor},mana={hand.CorePlayer.CurrentMana}/{hand.CorePlayer.MaxMana},deck={hand.Deck.Count},hand={hand.Hand.Count},board={hand.CorePlayer.BoardMinions.Count},fatigue={hand.CorePlayer.FatigueDamage}";
        return $"turn={turns.TurnNumber},owner={(turns.CurrentPlayer == e.faceView.Player ? "human" : "AI")},P1[{PlayerState(Hand(e))}],P2[{PlayerState(Hand(e,true))}],battleBusy={e.ActionEffectsBusy},area={Areas(e)},clock={e.TurnTimeRemaining:F2},expired={e.TurnTimeExpired},over={Over(e)}";
    }
    static void Validate(EffectTester e)
    {
        var one = Hand(e); var two = Hand(e, true);
        foreach (var hand in new[] { one, two })
        {
            Check(hand != null, "Missing live hand");
            var p = hand.CorePlayer;
            Check(hand.Hand.Count <= 10 && hand.Deck.Count >= 0, "Hand/deck count invariant failed");
            Check(p.BoardMinions.Count <= 7 && p.BoardMinions.All(m => m != null && !m.IsDead), "Board cap/death sweep invariant failed");
            Check(p.CurrentMana >= 0 && p.CurrentMana <= 10 && p.MaxMana >= 0 && p.MaxMana <= 10 && p.Armor >= 0, "Mana/Armor invariant failed");
            Check(hand.Hand.Concat(hand.Deck).All(c => c != null && c.Data != null), "Missing live card instance/data");
        }
        var cards = one.Hand.Concat(one.Deck).Concat(two.Hand).Concat(two.Deck).ToArray();
        Check(cards.Distinct().Count() == cards.Length, "A live card instance occupies multiple slots");
        Check(!one.CorePlayer.BoardMinions.Intersect(two.CorePlayer.BoardMinions).Any(), "A minion is present on both boards");
        if (Over(e)) Check(one.CorePlayer.Health <= 0 || two.CorePlayer.Health <= 0, "GameOver without a defeated hero");
    }

    // Simple legal player policy: deliberately not an implementation of Blizzard's AI.
    static Target ChooseTarget(CardData card, EffectTester e)
    {
        var one = e.faceView.Player; var two = e.opponentFaceView.Player;
        var friends = one.BoardMinions.Where(m => !m.IsDead).ToArray();
        var enemies = two.BoardMinions.Where(m => !m.IsDead).ToArray();
        var context = Field<GameContext>(e, "context");
        if (card.cardType == CardType.Minion)
            return friends.Length < 7 ? CardTargeting.DefaultTarget(card, one) : null;
        if (card.onPlayEffect is GainManaEffect)
        {
            bool useful = one.CurrentMana < 10 && (Hand(e).Hand.Any(c => c.Data != card && c.Data.manaCost == one.CurrentMana + 1) ||
                (one.CurrentMana == 1 && !one.HasUsedHeroPowerThisTurn));
            if (!useful) return null;
        }
        if (card.onPlayEffect is FreezeAllEffect && !enemies.Any(m => !m.IsFrozen)) return null;
        if (card.targetRequirement == TargetRequirement.Friendly)
        {
            var wounded = friends.OrderByDescending(m => m.MaxHealth - m.CurrentHealth).FirstOrDefault(m => m.CurrentHealth < m.MaxHealth);
            if (one.Health < one.MaxHealth && (wounded == null || one.MaxHealth - one.Health >= wounded.MaxHealth - wounded.CurrentHealth)) return new Target(one);
            return wounded != null ? new Target(wounded) : null;
        }
        if (card.targetRequirement == TargetRequirement.AnyMinion)
        {
            if (card.onPlayEffect is IAreaDamageEffect area)
            {
                var best = enemies.OrderByDescending(m => area.GetAffectedMinions(context, new Target(m), one)
                    .Sum(hit => Math.Min(hit.CurrentHealth, area.DamageAmount) + (hit.CurrentHealth <= area.DamageAmount ? 3 : 0))).FirstOrDefault();
                return best != null ? new Target(best) : null;
            }
            if (card.onPlayEffect is IDamageEffect)
            {
                var enemy = enemies.OrderByDescending(m => m.CurrentAttack).FirstOrDefault();
                return enemy != null ? new Target(enemy) : null;
            }
            var ally = friends.OrderByDescending(m => m.CanAttack).ThenByDescending(m => m.CurrentAttack).FirstOrDefault();
            return ally != null ? new Target(ally) : null;
        }
        if (card.targetRequirement == TargetRequirement.Any)
        {
            if (card.onPlayEffect is IDamageEffect damage)
            {
                int amount = CardDamage.GetAmount(card.onPlayEffect, one);
                if (two.Health + two.Armor <= amount) return new Target(two);
                var kill = enemies.Where(m => m.CurrentHealth <= amount).OrderByDescending(m => m.CurrentAttack).FirstOrDefault();
                if (kill != null) return new Target(kill);
            }
            return new Target(two);
        }
        if (card.onPlayEffect is IAreaDamageEffect boardArea && boardArea.GetAffectedMinions(context, new Target(one), one).Count == 0) return null;
        return CardTargeting.DefaultTarget(card, one);
    }

    static bool DropPoint(EffectTester e, CardData card, Target target, out Vector2 point)
    {
        RectTransform rect;
        if (card.cardType == CardType.Minion || !CardTargeting.RequiresChosenTarget(card))
        {
            rect = (RectTransform)e.boardDisplay.boardPanel;
            return FindPoint(rect, hits => hits.Any(h => h.gameObject.transform == rect || h.gameObject.transform.IsChildOf(rect)), out point);
        }
        if (target.TargetMinion != null)
        {
            var view = e.boardDisplay.GetViewTransform(target.TargetMinion) ?? e.opponentBoardDisplay.GetViewTransform(target.TargetMinion);
            if (view == null) { point = default; return false; }
            return FindPoint((RectTransform)view, hits => hits.Select(h => h.gameObject.GetComponentInParent<MinionView>())
                .FirstOrDefault(v => v != null)?.Minion == target.TargetMinion, out point);
        }
        var face = target.TargetPlayer == e.faceView.Player ? e.faceView : e.opponentFaceView;
        return FindPoint((RectTransform)face.transform, hits => !hits.Any(h => h.gameObject.GetComponentInParent<MinionView>() != null) &&
            hits.Select(h => h.gameObject.GetComponentInParent<FaceView>()).FirstOrDefault(v => v != null)?.Player == target.TargetPlayer, out point);
    }

    static bool PlayCard(EffectTester e, Action<string> log)
    {
        foreach (var card in Hand(e).Hand.OrderByDescending(c => c.Data.cardType == CardType.Minion).ThenByDescending(c => c.Data.manaCost).ToArray())
        {
            if (card.Data.manaCost > e.faceView.Player.CurrentMana) continue;
            var target = ChooseTarget(card.Data, e);
            if (target == null) continue;
            var view = e.handDisplay.handPanel.GetComponentsInChildren<CardView>().FirstOrDefault(v => v.Card == card);
            if (view == null || !view.CanDragForPresentation) continue;
            if (!FindPoint((RectTransform)view.transform, hits => hits.Select(h => h.gameObject.GetComponentInParent<CardView>())
                .FirstOrDefault(v => v != null) == view, out var start)) continue;
            if (!DropPoint(e, card.Data, target, out var end)) continue;
            var pointer = Pointer(start); pointer.pointerDrag = view.gameObject;
            var sourceHits = Hits(start);
            if (sourceHits.Count > 0) pointer.pointerPressRaycast = sourceHits[0];
            view.OnBeginDrag(pointer);
            pointer.delta = end - start; pointer.position = end;
            view.OnDrag(pointer); view.OnEndDrag(pointer);
            if (!Hand(e).Hand.Contains(card))
            {
                log("human drag played " + card.Data.cardName); return true;
            }
            e.CancelPendingInput();
            log("human drag rejected " + card.Data.cardName + " at " + end);
        }
        return false;
    }
    static bool Attack(EffectTester e, Action<string> log)
    {
        var enemies = e.opponentFaceView.Player.BoardMinions;
        foreach (var attacker in e.faceView.Player.BoardMinions.Where(m => m.CanAttack).ToArray())
        {
            var view = e.boardDisplay.GetViewTransform(attacker)?.GetComponent<MinionView>();
            if (view == null || !Click(view.button)) continue;
            var taunt = enemies.Where(m => m.HasTaunt && !m.IsDead).OrderBy(m => m.CurrentHealth).FirstOrDefault();
            bool clicked = taunt != null ? Click(e.opponentBoardDisplay.GetViewTransform(taunt)?.GetComponent<MinionView>()?.button) : Click(e.opponentFaceView.button);
            if (clicked && attacker.HasAttackedThisTurn) { log("human attack " + attacker.MinionName + " -> " + (taunt?.MinionName ?? "hero")); return true; }
            e.CancelPendingInput();
        }
        return false;
    }
    static bool Power(EffectTester e, Action<string> log)
    {
        var owner = e.faceView.Player;
        if (owner.CurrentMana < 2 || owner.HasUsedHeroPowerThisTurn || !Click(e.heroPowerButton)) return false;
        var target = e.opponentFaceView.Player.BoardMinions.Where(m => m.CurrentHealth == 1 && !m.IsDead).OrderByDescending(m => m.CurrentAttack).FirstOrDefault();
        bool clicked = target != null ? Click(e.opponentBoardDisplay.GetViewTransform(target)?.GetComponent<MinionView>()?.button) : Click(e.opponentFaceView.button);
        if (clicked && owner.HasUsedHeroPowerThisTurn) { log("human aimed power -> " + (target?.MinionName ?? "hero")); return true; }
        e.CancelPendingInput(); return false;
    }

    public static async Task<string> Main(int games = 1)
    {
        Check(EditorApplication.isPlaying, "Play mode required");
        Check(EventSystem.current != null, "Live EventSystem required");
        Check(games >= 1 && games <= 5, "Request 1..5 consecutive normal games");
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(e != null && e.frontEnd != null, "Expected live HearthClone match/frontend");
        Check(Mathf.Abs(Time.timeScale - 1) < .0001f && Mathf.Abs(e.turnDurationSeconds - 75) < .001f,
            "Normal timeScale1 and unchanged 75-second production turn duration required");
        bool oldManual = e.manualControlMode;
        var oldRandom = UnityEngine.Random.state;
        var trace = new List<string>(); int game = 0, completed = 0, humanActions = 0;
        var loggedTurns = new HashSet<string>();
        Action<string> log = message => { string line = $"game{game}: {message}"; trace.Add(line); Debug.Log("ObserveMatchParity " + line); };
        Application.LogCallback turnLog = (message, stack, type) =>
        {
            if (!message.StartsWith("Turn ", StringComparison.Ordinal)) return;
            var turns = Field<TurnManager>(e, "turnManager");
            if (turns != null && loggedTurns.Add(game + ":" + turns.TurnNumber)) log("half-turn " + State(e));
        };
        string outcome = "PASS";
        Application.logMessageReceived += turnLog;
        try
        {
            e.manualControlMode = false;
            e.frontEnd.ShowMenu();
            await Until(() => e.frontEnd.playButton.gameObject.activeInHierarchy && e.frontEnd.playButton.IsInteractable(), "Original menu intro did not enable Play", 45);
            Player previousOne = null;
            for (game = 1; game <= games; game++)
            {
                int seed = 0x48534D + game;
                UnityEngine.Random.InitState(seed);
                log("normal start seed=" + seed + ",savedDeck=" + e.frontEnd.HasCustomDeck);
                Check(Click(game == 1 ? e.frontEnd.playButton : e.playAgainButton), "Normal Play/Play Again button was unavailable");
                Check(e.mulliganPanel.gameObject.activeInHierarchy, "Normal match did not enter mulligan");
                Check(previousOne == null || previousOne != e.faceView.Player, "Restart reused the previous player graph");
                previousOne = e.faceView.Player;
                log("opening " + State(e));
                // Keep the normally dealt hand; no card/deck replacement or extra draws.
                Check(Click(e.confirmMulliganButton), "Mulligan confirm was unavailable");
                await Settle(e);
                var wall = System.Diagnostics.Stopwatch.StartNew();
                while (!Over(e))
                {
                    Check(wall.Elapsed.TotalMinutes < 30, "Normal match exceeded the 30-minute observation cap");
                    var turns = Field<TurnManager>(e, "turnManager");
                    Check(turns.TurnNumber <= MaxHalfTurns, "Normal match exceeded the half-turn cap");
                    int beforeTurn = turns.TurnNumber;
                    int actions = 0;
                    await Settle(e);
                    if (Over(e)) break;
                    if (e.IsOpponentTurn) { await Until(() => !e.IsOpponentTurn || Over(e), "AI turn did not return control"); continue; }
                    log("human input ready " + State(e));
                    while (!Over(e) && turns.TurnNumber == beforeTurn && !e.TurnTimeExpired)
                    {
                        Check(actions < MaxHumanActions, "Human policy exceeded per-turn action cap");
                        if (!(PlayCard(e, log) || Attack(e, log) || Power(e, log))) break;
                        actions++; humanActions++;
                        await Settle(e);
                    }
                    if (Over(e)) break;
                    if (turns.TurnNumber != beforeTurn) { log("turn advanced during presentation " + State(e)); continue; }
                    await Until(() => e.endTurnButton.IsInteractable() && !e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning,
                        "End Turn never became available", 90);
                    log("before real End Turn " + State(e));
                    Check(Click(e.endTurnButton), "End Turn pointer click was rejected");
                    log("after synchronous AI / before queue drain " + State(e));
                    await Until(() => turns.TurnNumber != beforeTurn || Over(e), "End Turn did not advance", 30);
                    await Settle(e);
                    log("after AI queue drain " + State(e));
                }
                await Frame(); await Frame();
                await Until(() => Idle(e) && e.playAgainButton.gameObject.activeInHierarchy && e.playAgainButton.IsInteractable(), "Result/death presentation did not release Play Again");
                Validate(e);
                Check(!Field<GameManager>(e, "gameManager").CanUseHeroPower(e.faceView.Player), "Finished match still permits a hero power");
                log("normal result " + e.gameOverText.text + " " + State(e));
                completed++;
            }
        }
        catch (Exception error)
        {
            outcome = "FAILED: " + error.Message;
            log(outcome + " " + State(e));
        }
        finally
        {
            Application.logMessageReceived -= turnLog;
            e.CancelPendingInput(); e.frontEnd.ShowMenu();
            e.manualControlMode = oldManual;
            UnityEngine.Random.state = oldRandom;
        }
        await Frame();
        bool clean = !e.ActionEffectsBusy && Areas(e) == 0 &&
            (e.battleEffects.originalAttackImpacts == null || e.battleEffects.originalAttackImpacts.ActiveCount == 0) &&
            (e.battleEffects.originalDamageSplats == null || e.battleEffects.originalDamageSplats.ActiveCount == 0) &&
            !e.battleEffects.overlay.GetComponentsInChildren<Transform>(true).Any(t => t.name == "CombatSnapshot" || t.name.EndsWith("(DragGhost)"));
        if (!clean) outcome = "FAILED: menu cleanup retained transient presentation";
        return $"UI-driven automated smoke (not a physical manual match): {outcome}; completed={completed}/{games}; humanActions={humanActions}; menuCleanup={clean}; manual mode/random state restored; no preferences or game data changed.\n" + string.Join("\n", trace);
    }
}
