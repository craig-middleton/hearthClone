using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Disposable focused fixtures, NOT an ordinary full-match smoke or a manual test.
// Accepted actions use real UI handlers; spell drops use EventSystem raycasts.
// Run in Play; never save these fixtures. Root owns all Editor/API execution.
public static class VerifyNativeCombatFeedback
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    sealed class RuntimeErrors : IDisposable
    {
        Exception first;
        public RuntimeErrors() { Application.logMessageReceived += Capture; }
        void Capture(string message, string stack, LogType type)
        {
            if (first == null && (type == LogType.Exception || type == LogType.Error || type == LogType.Assert))
                first = new Exception("Combat feedback first Unity " + type + ": " + message + "\n" + stack);
        }
        public void ThrowFirst() { if (first != null) throw first; }
        public void Dispose() { Application.logMessageReceived -= Capture; }
    }
    static RuntimeErrors runtimeErrors;
    static T Field<T>(object owner, string name) => (T)owner.GetType().GetField(name, Private).GetValue(owner);
    static void Check(bool value, string message) { runtimeErrors?.ThrowFirst(); if (!value) throw new Exception("Combat feedback: " + message); }
    static void Refresh(EffectTester e)
    { typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(e, null); Canvas.ForceUpdateCanvases(); }
    static NativeDamageSplatPresentation Splats(EffectTester e) => e.battleEffects.originalDamageSplats;
    static NativeAttackImpacts Impacts(EffectTester e) => e.battleEffects.originalAttackImpacts;
    static Transform View(EffectTester e, Minion m) => e.boardDisplay.GetViewTransform(m) ?? e.opponentBoardDisplay.GetViewTransform(m);
    static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);
    static bool Finite(Matrix4x4 m) { for (int i = 0; i < 16; i++) if (!Finite(m[i])) return false; return true; }
    static bool Near(float a, float b, float epsilon = .00001f) => Mathf.Abs(a - b) <= epsilon;
    static async Task Until(Func<bool> done, string message, Action inspect = null, int seconds = 120)
    {
        var wall = System.Diagnostics.Stopwatch.StartNew();
        while (true)
        {
            runtimeErrors?.ThrowFirst();
            if (!EditorApplication.isPlaying) throw new Exception("Play mode stopped while waiting: " + message);
            if (done()) break;
            inspect?.Invoke();
            runtimeErrors?.ThrowFirst();
            if (wall.Elapsed.TotalSeconds > seconds) throw new Exception("Combat feedback: " + message);
            await Task.Delay(20);
        }
        inspect?.Invoke();
        runtimeErrors?.ThrowFirst();
    }
    static async Task Frame()
    { int frame = Time.frameCount; await Until(() => Time.frameCount != frame, "Editor did not advance", seconds: 25); }
    static bool DrawBusy(EffectTester e) =>
        (e.handDisplay.drawPresentation != null && e.handDisplay.drawPresentation.IsBusy) ||
        (e.opponentHandDisplay.drawPresentation != null && e.opponentHandDisplay.drawPresentation.IsBusy);
    static PointerEventData Pointer(Vector2 position) => new PointerEventData(EventSystem.current)
    { pointerId = -1, button = PointerEventData.InputButton.Left, position = position, pressPosition = position, clickCount = 1 };
    static Camera UiCamera(Component c)
    {
        var canvas = c.GetComponentInParent<Canvas>()?.rootCanvas;
        return canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }
    static void Click(Button button)
    {
        Check(button != null && button.gameObject.activeInHierarchy && button.IsInteractable(), "UI button cannot be clicked");
        var rect = button.transform as RectTransform;
        Vector2 position = RectTransformUtility.WorldToScreenPoint(UiCamera(button), rect != null ? rect.TransformPoint(rect.rect.center) : button.transform.position);
        Check(ExecuteEvents.Execute(button.gameObject, Pointer(position), ExecuteEvents.pointerClickHandler), "UI pointer-click handler absent");
    }
    static bool FindPoint(RectTransform rect, Func<List<RaycastResult>, bool> accepts, out Vector2 position)
    {
        float[] samples = { .5f, .2f, .8f, .05f, .95f };
        foreach (float y in samples) foreach (float x in samples)
        {
            var local = new Vector3(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, x), Mathf.Lerp(rect.rect.yMin, rect.rect.yMax, y), 0);
            var point = RectTransformUtility.WorldToScreenPoint(UiCamera(rect), rect.TransformPoint(local));
            if (point.x < 0 || point.x >= Screen.width || point.y < 0 || point.y >= Screen.height) continue;
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(Pointer(point), hits);
            if (accepts(hits)) { position = point; return true; }
        }
        position = default; return false;
    }
    static void NoGenericAttack(EffectTester e)
    {
        Check(!e.battleEffects.overlay.GetComponentsInChildren<Transform>(true).Any(t => t.gameObject.activeInHierarchy &&
            (t.name == "NativeImpact" || t.name == "ImpactDamage")), "Attack retained the generic impact/caption alongside original feedback");
    }
    static void NoGenericCaption(EffectTester e) => Check(!e.battleEffects.overlay.GetComponentsInChildren<Transform>(true)
        .Any(t => t.gameObject.activeInHierarchy && t.name == "ImpactDamage"), "Generic damage caption duplicates source splat");
    static void Installed(EffectTester e)
    {
        Check(e.battleEffects != null && e.battleEffects.originalAttacks?.library != null, "Original attack motion missing");
        Check(Impacts(e)?.library != null && Impacts(e).boardRoot != null, "Original attack impact presenter/library/board root missing");
        var splats = Splats(e);
        Check(splats != null && splats.isActiveAndEnabled && splats.library != null && splats.overlay != null && splats.boardCamera != null,
            "Source damage splats are not installed and active");
        Check(splats.library.font != null && splats.library.textMaterial != null && splats.library.textMaterial.shader.isSupported,
            "Source Belwe glyph/font compatibility material missing or unsupported");
        Check(e.areaSpellAnimator.originalDamageSplats == splats, "Area and single-target feedback do not share their source presenter");
    }
    static async Task Begin(EffectTester e)
    {
        e.frontEnd.ShowMenu(); e.startingPlayer = StartingPlayerSelection.PlayerOne; e.manualControlMode = true;
        e.frontEnd.Play(); Click(e.confirmMulliganButton);
        await Frame(); await Until(() => !e.ActionEffectsBusy && !DrawBusy(e), "Fresh opening draw did not settle");
        Installed(e);
        e.faceView.Player.BoardMinions.Clear(); e.opponentFaceView.Player.BoardMinions.Clear();
        e.faceView.Player.CurrentMana = 10; Refresh(e);
        Check(!e.IsOpponentTurn && Splats(e).PlayedCount == 0 && Impacts(e).PlayedCount == 0, "New match retained presentation history");
    }
    static Minion Add(EffectTester e, Player owner, string name, int attack, int health = 20)
    {
        var art = e.cardPool.First(c => c.cardType == CardType.Minion && c.artwork != null).artwork;
        var m = new Minion(name, attack, health, false, art); m.ResetForNewTurn(); owner.BoardMinions.Add(m); return m;
    }
    static async Task ValidateGlyphs(EffectTester e)
    {
        // Initial source scale zero correctly has zero SDF scale. Inspect a
        // nonzero-age frame that has actually reached Canvas rendering instead.
        await Until(() => Splats(e).ActiveCount > 0 && Splats(e).RecentSplats.Where(p => p.Active).All(p => p.Age > .05f),
            "Source glyphs never reached their visible scale interval");
        await Frame(); Canvas.ForceUpdateCanvases();
        var graphics = Splats(e).overlay.GetComponentsInChildren<NativeDamageSplatGraphic>().ToArray();
        Check(graphics.Length >= 2 && graphics.All(g => !g.raycastTarget && g.sourcePoints?.Length > 0 && g.sourceTriangles?.Length > 0),
            "Source quad/glyph geometry missing or intercepting input");
        var text = graphics.Where(g => g.name == "Original Belwe damage text").ToArray();
        Check(text.Length > 0 && text.All(g => g.paint == Splats(e).library.font.atlasTexture && g.material != null &&
            g.material.shader.isSupported && g.material.IsKeywordEnabled("OUTLINE_ON") && g.material.GetFloat("_OutlineWidth") > 0 &&
            g.sourceGlyphUV0?.Length == g.sourcePoints.Length && g.sourceUV1?.Length == g.sourcePoints.Length),
            "Original outlined glyph atlas/material/full4D SDF data missing");
        foreach (var graphic in text)
        {
            var mesh = UnityEngine.Object.Instantiate(graphic.canvasRenderer.GetMesh());
            try
            {
                var uv0 = new List<Vector4>(); var uv1 = new List<Vector4>();
                mesh.GetUVs(0, uv0); mesh.GetUVs(1, uv1);
                Check(mesh.vertexCount == graphic.sourcePoints.Length && mesh.triangles.Length == graphic.sourceTriangles.Length &&
                    uv0.Count == mesh.vertexCount && uv1.Count == mesh.vertexCount,
                    "Rendered glyph mesh lost source vertices/triangles or complete UV channels");
                var positions = mesh.vertices;
                Check(positions.All(p => Finite(p.x) && Finite(p.y) && Finite(p.z)) &&
                    mesh.bounds.size.x > .001f && mesh.bounds.size.y > .001f,
                    "Rendered glyph geometry is collapsed or non-finite despite nonzero source age");
                // TMP reserves extra quad capacity; those zero-area triangles are not rendered glyphs.
                var visible = new HashSet<int>();
                var triangles = mesh.triangles;
                for(int n=0;n<triangles.Length;n+=3)
                {
                    int a=triangles[n], b=triangles[n+1], c=triangles[n+2];
                    if(Vector3.Cross(positions[b]-positions[a],positions[c]-positions[a]).sqrMagnitude>.0000000001f)
                    {visible.Add(a);visible.Add(b);visible.Add(c);}
                }
                Check(visible.Count>=4,"No nondegenerate rendered glyph quad");
                var used=visible.ToArray();
                float? scale = null;
                foreach (int i in used)
                {
                    var source = graphic.sourceGlyphUV0[i]; var actual = uv0[i]; var face = graphic.sourceUV1[i];
                    Check(Finite(source.x) && Finite(source.y) && Finite(source.z) && Finite(source.w) && Mathf.Abs(source.w) > .0000001f,
                        "Visible source glyph vertex lacks full4D signed SDF scale at vertex " + i + ": " + source);
                    Check(Finite(actual.x) && Finite(actual.y) && Finite(actual.z) && Finite(actual.w) && Mathf.Abs(actual.w) > .0000001f &&
                        Near(actual.x, source.x) && Near(actual.y, source.y) && Near(actual.z, source.z) && Mathf.Sign(actual.w) == Mathf.Sign(source.w),
                        "Rendered glyph UV0 discarded atlas coordinates/index/signed SDF scale at vertex " + i + ": source=" + source + ", actual=" + actual);
                    float ratio = actual.w / source.w;
                    Check(ratio > 0 && (!scale.HasValue || Near(ratio, scale.Value, Mathf.Max(.00001f, Mathf.Abs(scale.Value) * .0001f))),
                        "Rendered glyph vertices do not share a finite positive projection of source SDF scale");
                    scale = ratio;
                    Check(Finite(uv1[i].x) && Finite(uv1[i].y) && Near(uv1[i].x, face.x) && Near(uv1[i].y, face.y),
                        "Rendered glyph face/outline UV1 was incorrectly treated as SDF scale");
                }
            }
            finally { UnityEngine.Object.Destroy(mesh); }
        }
    }
    static async Task Attack(EffectTester e, int attack = 3, bool reverse = false, bool captureMutation = false, bool natural = false)
    {
        await Begin(e);
        if (reverse)
        {
            await Until(() => !e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning, "Turn-button transition did not settle");
            Click(e.endTurnButton); await Frame();
            await Until(() => e.IsOpponentTurn && !DrawBusy(e), "Manual second-side turn did not start");
        }
        var owner = reverse ? e.opponentFaceView.Player : e.faceView.Player;
        var defender = reverse ? e.faceView.Player : e.opponentFaceView.Player;
        var attacker = Add(e, owner, "Feedback attacking fixture", attack);
        var target = Add(e, defender, "Feedback defending fixture", 2); Refresh(e);
        Click(View(e, attacker).GetComponent<MinionView>().button);
        var source = View(e, attacker).GetComponent<NativeMinionPresentation>();
        var victim = View(e, target).GetComponent<NativeMinionPresentation>();
        Check(source != null && victim != null && source.TryGetCardPivot(out _) && victim.TryGetCardPivot(out _), "Native combat pivots missing");
        source.TryGetCardPivot(out var from); victim.TryGetCardPivot(out var to);
        var targetPose = victim.actor.localToWorldMatrix;
        int mana = owner.CurrentMana; int startSplats = Splats(e).PlayedCount, startImpacts = Impacts(e).PlayedCount;
        int missing = Impacts(e).MissingTierCount;
        Click(View(e, target).GetComponent<MinionView>().button);
        Check(attacker.HasAttackedThisTurn && target.CurrentHealth == 20 - attack && attacker.CurrentHealth == 18 && owner.CurrentMana == mana,
            "UI attack did not resolve the expected rule damage/retaliation exactly once");
        Check(e.ActionEffectsBusy && Splats(e).PlayedCount == startSplats, "Damage presentation arrived before accepted contact");
        if (captureMutation) { attacker.CurrentAttack = 9; target.CurrentAttack = 7; }
        await Until(() => Splats(e).PlayedCount >= startSplats + 2, "Attack contact never produced both source captions", () => NoGenericAttack(e));
        float contactObserved = Time.time;
        var plays = Splats(e).RecentSplats.Skip(startSplats).ToArray();
        Check(plays.Length == 2 && plays[0].SignedDamage == attack && plays[1].SignedDamage == 2 && plays.All(p => !p.Hero) &&
            plays[0].DisplayText == "-" + attack && plays[1].DisplayText == "-2", "Attack captions used mutated or wrong action values");
        Check(Finite(plays[0].ActorPose) && Finite(plays[1].ActorPose) &&
            Vector3.Distance(plays[0].ActorPose.GetColumn(3), targetPose.GetColumn(3)) < .01f, "Defender splat lost original world actor pose");
        bool absent = attack == 6 || attack == 7;
        string tier = attack <= 2 ? "small" : attack <= 5 ? "medium" : "mega";
        if (absent)
            Check(Impacts(e).PlayedCount == startImpacts && Impacts(e).MissingTierCount == missing + 1 && Impacts(e).ActiveCount == 0,
                "Missing large tier was substituted or not recorded");
        else
        {
            Check(Impacts(e).PlayedCount == startImpacts + 1 && Impacts(e).LastPlayedTier == tier, "Impact tier used mutated/wrong source ATK");
            var impact = Impacts(e).boardRoot.GetComponentsInChildren<Transform>().Single(t => t.parent == Impacts(e).boardRoot && t.name == "Original attack impact " + tier);
            Check(Vector3.Distance(impact.position, to) < .001f && Quaternion.Angle(impact.rotation, Quaternion.LookRotation(to - from)) < .01f,
                "Original impact is not at target world pivot with source-to-target LookRotation");
        }
        await ValidateGlyphs(e);
        await Until(() => !e.ActionEffectsBusy, "Original attack return never released its queue", () => NoGenericAttack(e));
        Check(Splats(e).ActiveCount == 2 && plays.All(p => p.Active), "Damage tails were tied to attack queue completion");
        Check(Impacts(e).ActiveCount == (absent ? 0 : 1), "Original impact tail was tied to attack queue completion");
        Check(attacker.CurrentHealth == 18 && target.CurrentHealth == 20 - attack && owner.CurrentMana == mana,
            "Presenters mutated rule health or mana after acceptance");
        // Remove(ghost) uses Unity's deferred Destroy in the frame that releases
        // IsBusy. Observe the following frame before asserting actual disposal.
        await Frame(); NoGenericAttack(e);
        Check(!e.battleEffects.overlay.GetComponentsInChildren<Transform>().Any(t => t.name == "CombatSnapshot"), "Completed attack retained its snapshot");
        if (natural)
        {
            await Until(() => Impacts(e).ActiveCount == 0 && Splats(e).ActiveCount == 0,
                "Independent source tails did not clean up naturally", () => NoGenericAttack(e));
            Check(Time.time - contactObserved >= 7.016667f - Time.maximumDeltaTime * 2, "Impact disappeared before its original7.016667s finish marker");
            Check(plays.All(p => !p.Active), "Ended splat history still reports active playback");
            Check(!Splats(e).overlay.GetComponentsInChildren<NativeDamageSplatGraphic>().Any(), "Natural damage cleanup retained glyph/quad objects");
        }
    }
    static async Task Drag(EffectTester e, CardData data, Transform target)
    {
        var minion = target.GetComponent<MinionView>()?.Minion; var hero = target.GetComponent<FaceView>()?.Player;
        var hand = Field<PlayerHand>(e, "playerOneHand"); hand.Hand.Clear(); hand.AddCardToHand(data);
        e.faceView.Player.CurrentMana = 10; Refresh(e);
        await Frame(); Canvas.ForceUpdateCanvases();
        target = minion != null ? View(e, minion) : (hero == e.faceView.Player ? e.faceView.transform : e.opponentFaceView.transform);
        var view = e.handDisplay.handPanel.GetComponentsInChildren<CardView>().Single(v => v.Card.Data == data);
        Check(FindPoint((RectTransform)view.transform, hits => hits.Any(h => h.gameObject.GetComponentInParent<CardView>() == view), out var start),
            "Fixture hand card has no real raycast point");
        Check(FindPoint((RectTransform)target, hits =>
        {
            var hitMinion = hits.Select(h => h.gameObject.GetComponentInParent<MinionView>()).FirstOrDefault(v => v != null);
            var face = hits.Select(h => h.gameObject.GetComponentInParent<FaceView>()).FirstOrDefault(v => v != null);
            return minion != null ? hitMinion?.Minion == minion : hitMinion == null && face?.Player == hero;
        }, out var end), "Fixture spell destination has no real classifier raycast");
        var pointer = Pointer(start); view.OnBeginDrag(pointer);
        Check(Field<CardDragResolver>(e, "cardDragResolver").DragInProgress, "Real CardView drag was rejected");
        pointer.position = end; view.OnDrag(pointer); view.OnEndDrag(pointer);
    }
    static async Task Spell(EffectTester e, string name)
    {
        await Begin(e); var card = e.cardPool.First(c => c.cardName == name);
        int damage = CardDamage.GetAmount(card.onPlayEffect, e.faceView.Player);
        Check(damage == (name == "Fireball" ? 6 : 3), "Current-live spell damage fixture is stale");
        var target = Add(e, e.opponentFaceView.Player, name + " lethal caption fixture", 2, 1); Refresh(e);
        int nativeCount = e.battleEffects.originalSpells.PlayedCount;
        await Drag(e, card, View(e, target));
        Check(target.IsDead && Field<PlayerHand>(e, "playerOneHand").Hand.Count == 0 && e.faceView.Player.CurrentMana == 10 - card.manaCost,
            "UI lethal spell did not spend/resolve exactly once");
        await Until(() => Splats(e).PlayedCount == 1, "Original " + name + " did not show its lethal source caption", () => NoGenericCaption(e));
        var play = Splats(e).RecentSplats.Single();
        Check(play.SignedDamage == damage && !play.Hero && play.DisplayText == "-" + damage && Finite(play.ActorPose),
            "Lethal " + name + " lost its accepted amount or actor pose");
        Check(e.battleEffects.originalSpells.PlayedCount == nativeCount + 1, "Spell bypassed the original missile/impact sequence");
        await ValidateGlyphs(e);
        await Until(() => !e.ActionEffectsBusy, "Lethal source spell queue did not finish", () => NoGenericCaption(e));
        Check(target.CurrentHealth == 1 - damage && !e.opponentFaceView.Player.BoardMinions.Contains(target), "Presentation repeated damage or failed lethal sweep");
        Check(Splats(e).ActiveCount > 0, "Lethal source caption was destroyed with its target/queue");
        await Until(() => Splats(e).ActiveCount == 0, "Lethal caption tail did not release");
    }
    static async Task Power(EffectTester e)
    {
        await Begin(e); int health = e.opponentFaceView.Player.Health;
        Click(e.heroPowerButton); Check(e.targetingRibbon.Visible, "Fireblast aiming absent"); Click(e.opponentFaceView.button);
        Check(e.opponentFaceView.Player.Health == health - 1 && e.faceView.Player.CurrentMana == 8 &&
            e.faceView.Player.HasUsedHeroPowerThisTurn, "UI Fireblast did not resolve exactly once");
        await Until(() => Splats(e).PlayedCount == 1, "Fireblast did not use original hero damage caption", () => NoGenericCaption(e));
        var play = Splats(e).RecentSplats.Single();
        Check(play.SignedDamage == 1 && play.Hero && play.DisplayText == "-1" && Finite(play.ActorPose), "Fireblast hero splat has wrong source data");
        await ValidateGlyphs(e); await Until(() => !e.ActionEffectsBusy, "Fireblast queue did not finish", () => NoGenericCaption(e));
        Check(e.opponentFaceView.Player.Health == health - 1 && e.faceView.Player.CurrentMana == 8, "Fireblast presentation mutated rules");
    }
    static async Task Area(EffectTester e)
    {
        await Begin(e); var card = e.cardPool.First(c => c.cardName == "Flamestrike");
        Check(card.onPlayEffect is IAreaDamageEffect area && area.DamageAmount == 5, "Current Flamestrike area fixture is stale");
        var lethal = Add(e, e.opponentFaceView.Player, "Area lethal source-caption fixture", 2, 1);
        var survivor = Add(e, e.opponentFaceView.Player, "Area surviving source-caption fixture", 2, 20); Refresh(e);
        await Drag(e, card, e.opponentFaceView.transform);
        Check(lethal.IsDead && survivor.CurrentHealth == 15 && e.faceView.Player.CurrentMana == 10 - card.manaCost && e.areaSpellAnimator.IsBusy,
            "UI Flamestrike did not resolve both rule targets and acquire area ownership");
        await Until(() => Splats(e).PlayedCount == 2, "Flamestrike did not replace both per-target numeric labels", () => NoGenericCaption(e));
        Check(Splats(e).RecentSplats.All(p => p.SignedDamage == 5 && !p.Hero && p.DisplayText == "-5" && Finite(p.ActorPose)),
            "Flamestrike source captions lost per-target values/poses");
        Check(!UnityEngine.Object.FindObjectsByType<TMP_Text>().Any(t => t.name == "SpellLabel" && t.text == "-5"),
            "Flamestrike still draws generic numeric SpellLabel beside source captions");
        await ValidateGlyphs(e); await Until(() => !e.ActionEffectsBusy, "Area stage did not release accepted action ownership");
        Check(Splats(e).ActiveCount == 2 && lethal.CurrentHealth == -4 && survivor.CurrentHealth == 15,
            "Area cleanup destroyed independent source tails or repeated rule damage");
        Check(!e.opponentFaceView.Player.BoardMinions.Contains(lethal) && e.opponentFaceView.Player.BoardMinions.Contains(survivor), "Area death sweep removed wrong target");
        await Until(() => Splats(e).ActiveCount == 0, "Area source captions failed natural cleanup");
    }
    static void SourceMath()
    {
        Check(Near(NativeDamageSplatLibrary.SourceElastic(0), 0) && Near(NativeDamageSplatLibrary.SourceElastic(.1f), 1.25f) &&
            Near(NativeDamageSplatLibrary.SourceElastic(.2f), 1.125f) && Near(NativeDamageSplatLibrary.SourceElastic(1), 1),
            "Original easeOutElastic endpoint/overshoot changed");
        Check(Near(NativeDamageSplatLibrary.SourceOpacity(2), 1) && Near(NativeDamageSplatLibrary.SourceOpacity(2.5f), .03125f) &&
            Near(NativeDamageSplatLibrary.SourceOpacity(3), .0009765625f), "Original2s hold/1s outExpo fade changed");
    }
    static async Task Direct(EffectTester e)
    {
        await Begin(e); var target = Add(e, e.opponentFaceView.Player, "Read-only direct presenter fixture", 2); Refresh(e);
        var native = View(e, target).GetComponent<NativeMinionPresentation>(); native.TryGetCardPivot(out var targetPivot);
        var actor = native.actor.localToWorldMatrix;
        int hp = e.faceView.Player.Health, enemyHp = e.opponentFaceView.Player.Health, mana = e.faceView.Player.CurrentMana;
        int health = target.CurrentHealth, attack = target.CurrentAttack, armor = e.faceView.Player.Armor;
        Check(Splats(e).TryShow(-2, false, View(e, target).position, actorPose: () => actor), "Signed source healing caption not available");
        Check(Splats(e).TryShow(1, true, e.faceView.transform.position), "Source hero caption not available");
        Check(Impacts(e).TryPlay(8, targetPivot + Vector3.back, targetPivot), "Direct mega impact not available");
        Check(e.faceView.Player.Health == hp && e.opponentFaceView.Player.Health == enemyHp && e.faceView.Player.CurrentMana == mana &&
            e.faceView.Player.Armor == armor && target.CurrentHealth == health && target.CurrentAttack == attack,
            "Direct presentation call changed a gameplay model");
        Check(Splats(e).RecentSplats[0].DisplayText == "+2" && Splats(e).RecentSplats[1].DisplayText == "-1", "Signed display text lost heal/damage distinction");
        await ValidateGlyphs(e); SourceMath();
    }
    static async Task Reset(EffectTester e)
    {
        await Attack(e); Check(Impacts(e).ActiveCount > 0 && Splats(e).ActiveCount > 0, "Reset fixture has no independent tail");
        var old = Splats(e).RecentSplats.ToArray(); e.frontEnd.ShowMenu();
        Check(Impacts(e).ActiveCount == 0 && Splats(e).ActiveCount == 0 && old.All(p => !p.Active) &&
            Impacts(e).PlayedCount == 0 && Splats(e).PlayedCount == 0 && !e.battleEffects.IsBusy, "Menu retained source tail ownership/history");
        Check(!Impacts(e).boardRoot.GetComponentsInChildren<Transform>(true).Any(t => t.gameObject.activeInHierarchy && t.name.StartsWith("Original attack impact ")),
            "Menu retained an active source attack tail");
        Check(!e.battleEffects.overlay.GetComponentsInChildren<Transform>(true).Any(t => t.gameObject.activeInHierarchy && t.name == "CombatSnapshot"),
            "Menu retained a combat snapshot");
        await Begin(e); Check(Splats(e).RecentSplats.Count == 0 && Impacts(e).MissingTierCount == 0, "Restart retained old feedback diagnostics");
    }
    public static async Task<string[]> Main(string scenario = "all")
    {
        Check(EditorApplication.isPlaying, "Play mode required"); var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(e != null && e.frontEnd != null, "Live match/front end absent");
        string[] names = { "attack", "missing6", "missing7", "mega", "reverse", "fireball", "frostbolt", "power", "area", "reset", "direct" };
        Check(scenario == "all" || names.Contains(scenario), "Unknown scenario");
        bool manual = e.manualControlMode; var first = e.startingPlayer; float scale = Time.timeScale;
        var random = UnityEngine.Random.state;
        var capture = new RuntimeErrors(); var priorCapture = runtimeErrors; runtimeErrors = capture; Exception failure = null;
        try
        {
            Time.timeScale = 1; var results = new List<string>(); SourceMath();
            foreach (string name in scenario == "all" ? names : new[] { scenario })
            {
                switch (name)
                {
                    case "attack": await Attack(e, captureMutation: true, natural: true); break;
                    case "missing6": await Attack(e, 6); break;
                    case "missing7": await Attack(e, 7); break;
                    case "mega": await Attack(e, 8); break;
                    case "reverse": await Attack(e, reverse: true); break;
                    case "fireball": await Spell(e, "Fireball"); break;
                    case "frostbolt": await Spell(e, "Frostbolt"); break;
                    case "power": await Power(e); break;
                    case "area": await Area(e); break;
                    case "reset": await Reset(e); break;
                    case "direct": await Direct(e); break;
                }
                results.Add("PASS " + name + ": focused UI-driven source feedback fixture; source math, glyph structure and input transparency checked.");
            }
            return results.ToArray();
        }
        catch (Exception error) { failure = error; capture.ThrowFirst(); throw; }
        finally
        {
            try
            {
                // Scene objects may already have been destroyed by a stopped Play
                // session. Preserve the original failure if cleanup itself fails.
                if (EditorApplication.isPlaying && e != null)
                {
                    try { if (e.frontEnd != null) e.frontEnd.ShowMenu(); }
                    finally
                    {
                        if (e != null) { e.manualControlMode = manual; e.startingPlayer = first; }
                        Time.timeScale = scale; UnityEngine.Random.state = random;
                    }
                }
                if (failure == null) capture.ThrowFirst();
            }
            catch { if (failure == null) { capture.ThrowFirst(); throw; } }
            finally { runtimeErrors = priorCapture; capture.Dispose(); }
        }
    }
}
