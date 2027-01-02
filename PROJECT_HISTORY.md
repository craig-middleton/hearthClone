# HearthstoneClone — Project History

> **Why things are the way they are.** For what the code currently does, see `PROJECT_STATUS.md` — that is the file to paste into a new chat. This one is for when you need the reasoning behind a guard, a refactor, or a setup step.

## Session log

Sessions are recorded here as they were documented at the time. Sessions 15–22 and 24–25 were not individually written up.

- **Session 9** — Board visuals working: `MinionView`, `BoardDisplay`, `BoardPanel`; Goblin renders on the board after being played.
- **Session 10** — AI turn logic.
- **Session 11** — Opponent board visualisation.
- **Session 12** — Shuffled decks, draw, opponent hand display.
- **Session 13** — Asymmetric opening hands + The Coin + multi-card AI turn.
- **Session 14** — Full mulligan system, both sides.
- **Session 23 — first Claude Code session, two real bugs found and fixed.** A late win-check that could let a turn transition happen after the AI had already won mid-turn; and a silent no-op when a card effect had no target passed in (`PlayerHand`'s effect-execution line skipped the effect with no log — now logs a warning). Both fixes reviewed and confirmed sound in chat.
- **Session 26 — four real bugs found via Claude Code review, all fixed.**
  1. `OnCardClicked()`/`OnOpponentCardClicked()` never called `CheckWinCondition()` on a successful play — a lethal spell let the game continue instead of ending.
  2. `SetRandomBoardBackground()`/`SetRandomMusic()` were called *after* the `cardPool` empty-check `return`, producing a silent black screen with no audio instead of a visible board with a warning. Both moved to the top of `Start()`.
  3. `endTurnButton`'s click listener was registered *inside* `OnConfirmMulliganClicked()`, and `ConfirmMulliganButton` stayed active and clickable for the entire match — clicking it twice registered the listener twice, silently doubling every subsequent turn. Fixed by registering once in `Start()`, adding a `mulliganComplete` guard, and deactivating the button after use.
  4. `AIController.RemoveDeadMinions()` ran only once, after the entire attack loop — so if the AI's first attacker killed a Taunt minion it stayed in `BoardMinions` for the rest of the loop and subsequent attackers "attacked" the corpse. Fixed by moving the sweep inside the loop, plus an early `break` when the opponent's health hits 0.
  Also corrected in session 26: the assembly dependency graph had been documented as `AI`/`UI` being parallel leaves. In reality `UI` references `AI` directly (`EffectTester` constructs and calls `AIController`), confirmed via both the asmdef reference list and the `using HearthstoneClone.AI;` in `EffectTester.cs`.
- **Session 27** — playtest of session 26's fixes, the Taunt refactor, the guard backfill, and three rounds of review. Full account below.
- **Session 28** — full audit of `PROJECT_STATUS.md` against the source, four code fixes arising from it, and the split into STATUS + HISTORY. Full account below.
- **Session 30** — `MinionView`/`CardView` size parity fix (Live Constraint 14), and the spell-cast animation's travel-effect + target-reaction vertical slice, confirmed via playtest. Full account below.
- **Session 31** — the targeting system: spells can hit any minion or either face via click-a-card-then-click-a-target, superseded the next session by drag-and-drop. Two bugs found and fixed (Constraint 16's lethal-`Transform` crash; a duplicate-card pending-selection quirk, since removed with the click flow). Full account below.
- **Session 32** — drag-and-drop replaces click-to-play entirely. One real bug found and fixed: board panels had no raycastable `Graphic` over empty space (Constraint 18). Full account below.
- **Mulligan batching fix (Next Steps 6)** — `PlayerHand.MulliganCards` batches remove/draw/shuffle-back instead of doing it per-card, closing a real "mulligan hands back the card you just returned" bug. Full account below.
- **Held-minion hold/layout investigation (2026-08-31)** — the held-view sibling-index conflict: three sequential bugs (leftmost-slot position snap, draw-order-behind-siblings, then a survivor layout-reflow regression) across two fix attempts before the final two-channel fix (pinned sibling index for position, a per-view `overrideSorting` `Canvas` for draw order) landed and was playtest-confirmed. Full account below; final state recorded in STATUS as Live Constraint 23.
- **Session 33 through the Nature spell plan (2026-08-27 – 2026-09-05)** — `EffectTester` decomposition; AI plan steps 1–2 (favorable-trade evaluation, unfavorable-trade safety net) and 3–4 (Taunt regression check, lethal-detection override); the spell VFX pipeline steps 1–3 (particle-in-Canvas rendering, Fire, Arcane — Constraints 20, 21); the Frost status-effect mechanic (`IsFrozen`/`Freeze()`, Constraint 24); `FreezeAllEffect`/Blizzard plus a mulligan `CardView`-instance reference-identity fix; `CreateFrostBurst` and Blizzard's board-sweep VFX (Constraint 25); and the full Nature spell plan (`MaxHealth` foundation, `CardEffect`'s caster parameter, `GrowthEffect`, `HealEffect` and its AI-bypass guard — Constraint 26 — `CreateNatureBurst`, and the closing regression pass), ending with all four spell schools (Fire, Arcane, Frost, Nature) fully complete. Relocated in full from `PROJECT_STATUS.md`'s changelog line during a 2026-09-05 doc audit — full account below.
- **`CardInstance` root fix and the restart/new-game feature (2026-09-06)** — `CardInstance` gives duplicate-card copies real per-instance identity, fixing the `CardData` reference-identity bug at its root instead of patching another symptom; `EffectTester.BeginNewGame()` + `playAgainButton` rebuild the full game across four build-plan steps (five stale-display bugs found and fixed — Constraint 27 — plus draw-game handling, listener-stacking safety, and in-flight-animation safety). Full account below.
- **Post-overhaul audit — two latent bugs fixed (2026-09-23)** — the AI could spend a spell on an already-dead minion; a `TargetRequirement.None` card lost its effect for a human. `PlayerHand.PlayCard` dead-target guard + shared `CardTargeting.DefaultTarget`. Full account below.
- **Opening rule change — Player One draws on turn 1 (2026-09-23)** — `GameManager.BeginFirstTurn()`, after both mulligans. Full account below.
- **Post-overhaul doc pass (2026-09-23)** — STATUS corrected against the source per the audit's accuracy findings; networking inventory saved as `NETWORKING_PREP.md`. Docs only. Full account below.

---

## Session 27 — the Taunt refactor and guard backfill

### 1. Playtest of session 26's fixes — all four passed
1. **Lethal via spell correctly ends the game.** Console showed `Player One played Arcane Bolt` → `Dealt 3 damage to target. Remaining health: -2` → `*** Player One wins! ***`, all in the same timestamp. Player Two's face displayed `-2 HP`. Additionally confirmed **all input is genuinely locked out post-win** — no buttons respond, so the `gameOver` guards work, not just the log line.
2. **AI correctly re-evaluates targets after killing a Taunt minion** rather than continuing to attack the corpse. This closed the long-standing gap where AI-side Taunt enforcement had never been confirmed in play.
3. **`ConfirmMulliganButton` disappears after one press** and does not linger as an invisible-but-clickable element.
4. **Background/music continued working normally** throughout, with no console errors.

### 2. The Taunt refactor
The rule was previously duplicated across three call sites (`EffectTester.OnMinionClicked`, `EffectTester.OnFaceClicked`, `AIController.TakeTurn`), while `Combat.TryAttack` — the one chokepoint every attack passes through — had no idea Taunt existed. It was moved to live solely inside `Combat.TryAttack`.

An **intermediate version passed a `List<Minion> defenderTaunts` parameter instead**, chosen to keep `Core.Combat` decoupled from `Board`. That was abandoned during review: a `null` list would have silently disabled the Taunt rule entirely — the exact silent-failure mode the refactor existed to eliminate, just relocated. Passing `Board` + the defending `Player` and letting `TryAttack` call `GetTauntMinions` itself closed the hole, and as a bonus restored the owner-named failure message. `Board` lives in `Core` alongside `Combat`, so there was never an assembly obstacle — the original objection was a misreading of the no-singletons preference as "avoid parameters".

*(Session 28 went further and removed the `defender` parameter too — see below.)*

### 3. Null/`IsDead` guard backfill
Argument null guards added to `MinionView.SetMinion`, `CardView.SetCard`, `CardView.SetCardForMulligan`, `FaceView.SetPlayer`, `BoardDisplay.RenderBoard`, `HandDisplay.RenderHand`; plus serialized-field and `GetComponent`-result guards in the two display scripts. `Combat.TryAttack` gained null, malformed-`Target`, and `IsDead` checks. `Minion.CanAttack` gained `!IsDead`.

### Claude Code review of items 2 and 3 — 12 findings
Twelve labelled findings (A1–A5, B1–B3, C1, C2, D, E). Nine needed code changes; **three (B2, C2, E) needed no fix** — two were "correct as-is, worth recording" and one had dissolved on its own.

- **A1 (regression introduced by the refactor itself):** moving the Taunt check into `ResolveAttack` meant a *rejected* attack now cleared `selectedAttacker`, which the old code preserved — so misclicking into a Taunt cost you your selection. Fixed by moving `selectedAttacker = null` inside the success branch only. A real behaviour change the chat workflow made silently and didn't catch; the review did.
- **A2 (the load-bearing one):** only the two *attack* paths called `RemoveDeadMinions()` before refreshing — card plays, hero power, and the AI's card-play loop did not. Unreachable at the time (spells were face-only), but it breaks the moment minion-targeting spells land, which is the very next planned feature. Fixed at the root with `EffectTester.AfterGameAction()` (sweep + refresh + win check) called by every state-changing path, plus `RemoveDeadMinions()` after `AIController`'s card-play loop, plus an `IsDead` skip in `BoardDisplay.RenderBoard` as defence-in-depth. Without this, a spell-killed minion would have rendered as a live `2 / -1` card and stayed clickable.
- **A3:** `FaceView.SetPlayer` was missed by the backfill entirely — it wasn't on the Next Steps list, which named only four view scripts. Fixed.
- **A4:** Taunt was being checked *after* `CanAttack`, reversing the old precedence (an exhausted attacker clicking past a Taunt got "already attacked this turn" instead of the Taunt message), and the message had lost the owner's name. Both restored.
- **A5:** a `Target` with both fields null passed every guard, no-opped on damage, and still set `HasAttackedThisTurn = true` — burning the attack and returning `true`. Now explicitly rejected.
- **B1:** the `List<Minion>` parameter design — resolved by switching to `Board`/`Player`, see above.
- **B2 (no fix needed):** the centralised Taunt check can never fire on the AI path, since the AI's heuristic passes by construction in both branches. Means AI games give the check zero test coverage. Fine — insurance for a future smarter AI.
- **B3 / C1:** guards that early-returned *after* `Instantiate` left blank ghost cards parented in the layout with live prefab-serialized listeners (worse than the NRE they replaced). `ShowMulliganUI` now skips nulls and validates the component *before* wiring. Also resolved the asymmetry where `SetCardForMulligan`'s guard was reachable but `SetCard`'s and `SetMinion`'s were not.
- **C2 (dissolved on its own):** `OnFaceClicked` no longer builds a Taunt list at all.
- **D:** `Minion.CanAttack` now includes `!IsDead`, so the eligibility tint and selection check can't treat a corpse as attackable.
- **E (no fix needed, worth recording):** `List<Minion>.Contains()` reference equality confirmed safe — see the identity lesson below.

### Follow-up pass (same session) — the finding-D remainder
`BoardDisplay` had got the full serialized-field treatment while `HandDisplay` had not, and neither `MinionView` nor `CardView` guarded the text fields they write into. Closed in a second pass:
- **`HandDisplay.RenderHand` brought to parity with `BoardDisplay.RenderBoard`** — guards `handPanel` *before* the child-clearing loop, guards `cardViewPrefab`, destroys an instantiated object whose `GetComponent<CardView>()` comes back null.
- **`MinionView`** — `nameText`/`statsText` were the last unguarded dereferences in the file.
- **`CardView`** — `nameText`/`costText`/`statsText` in `WriteCardText()`, plus `button` in both setters.
- **`AfterGameAction()` now drops a dead `selectedAttacker`.** Direct consequence of the A1 fix: keeping the selection on a *rejected* attack is correct, but combined with `BoardDisplay` skipping `IsDead` minions it meant a selected minion that died would stay selected while being invisible — unclickable, therefore undeselectable, and silently routed into every subsequent attack attempt as a permanent rejection loop.
- **`Combat`** — dropped the `defenderTaunts != null` half of the Taunt condition, dead the moment B1 moved the lookup inside `Combat`.

### Cleanup pass (same session)
- **The serialized-field guards were made to log instead of skipping silently.** The previous pass's guards silently skipped, reproducing exactly the "guard *before* you instantiate" failure mode: a mis-wired prefab rendered a blank card with no console signal at all, strictly worse than the NRE it replaced. Each guard now logs once per bad call, naming the component and the field, with `this` as the log context. Scoped to the *functional* fields; decorative ones (`artworkImage`, `cardBackground`, `minionBackground`) stay silent because being unassigned is valid for them.
- **`Board.GetTauntMinions()` gained an XML doc comment pinning the never-null contract**, since `Combat.TryAttack` calls `.Count` on the result directly.

### Taunt — confirmed working via direct playtesting
- `TestCard_Shieldbearer` (1/5) had its `Has Taunt` checkbox enabled — no new asset needed.
- Both boards correctly render `"Shieldbearer (Taunt)"`.
- **Rejection confirmed**: attacking a non-Taunt enemy minion while a Taunt was in play was correctly blocked, console showed `"Player Two has a Taunt minion — you must attack it first."`, and the attacker stayed selected.
- **Success confirmed**: attacking the Taunt minion directly resolved — `"Shieldbearer attacked."`, health dropped 1/3 → 1/2 from a 1-attack hit.
- **AI-side enforcement confirmed** in a session 27 playtest.

---

## Session 28 — audit, four fixes, and the doc split

A full line-by-line audit of `PROJECT_STATUS.md` against the source, run in both directions (documented→code *and* code→documented, the latter never having been done before).

**Four rows were wrong:**
1. "`GetTauntMinions` is now called from exactly one place" — false. Two call sites: `Combat.TryAttack` and `AIController`'s targeting heuristic. The file contradicted itself, since another row described the AI call.
2. `FaceView` was silently exempt from the logging convention — its `healthText` and `button` guards were bare `if != null` with no `else`, so a mis-wired face gave no console signal at all. It had now been missed **twice**: once by the A3 backfill (which named only four view scripts) and once by the logging cleanup pass.
3. **A `TesCard_Watchman` asset-name typo that never existed.** The file is `TestCard_Watchman.asset`, internal `m_Name: TestCard_Watchman`, and `git log --all --diff-filter=A` shows the string `TesCard` has never appeared anywhere in the repository. The fabricated finding had survived several passes and generated a standing Next Steps item.
4. "10 findings, all fixed in-session" — wrong twice. There were 12 labels, and three (B2, C2, E) needed no code change.

**Four code fixes followed:**
- **`Combat.TryAttack`'s `defender` parameter removed entirely.** The audit found that the "centralised" Taunt rule still took the defending player on trust and never cross-checked that the target actually belonged to them — so a caller could still defeat it by passing the wrong side, exactly the failure the "a rule is only centralised if its inputs are" lesson had been written about. New `Board.GetOwnerOf(Minion)` returns the owning player by reference match (or null), and `TryAttack` derives the defender itself. Two new rejections were added — defender-null and own-side — both currently unreachable through the UI and AI paths, same status as the centralised Taunt check on the AI path. They exist for the targeting and drag-and-drop work.
- **Hero Power fixed for manual control mode.** It was gated to Player One only while card plays, minion attacks and face attacks all honoured the mode. The fix prompt named four things to change; the code actually had **six** hardcoded `playerOne` references — the two extra were the early-return guards on `HasUsedHeroPowerThisTurn` and `CurrentMana`, which would have let Player Two fire the power off Player One's mana pool and cooldown. All six now resolve through the acting player.
- **`FaceView` brought into the logging convention** — `healthText` and `button` now log named warnings with `this` as context; `avatarImage` stays silent as decorative.
- **Log context (`this`) made universal** across all five view scripts and `EffectTester`, so clicking any console warning selects the offending object in the Hierarchy. (`EffectTester`'s fourth `LogWarning`, the combat rejection message, deliberately has no context — it's gameplay feedback, not a wiring diagnostic.)

**A later pass in the same session** audited all 16 `CardData` assets field-by-field and found two more things the docs had never recorded. First, **the asset YAML is not uniform**: `hasTaunt` is physically absent from 14 of 16 files and `targetsSelf` from 4, because Unity only wrote a field once it was explicitly set or the asset re-serialized. That is now Live Constraint 12 — it means grepping the assets for a field name misses most cards, and changing a field's initializer in `CardData.cs` would silently flip every asset that omits it. Second, **`TestCard_Wisp`'s mana cost was documented as 1 and has been 2 in the asset since `d1cd398`** — a fifth wrong row, inherited from the original `PROJECT_STATUS.md`, and the second fabricated card-asset detail after the `TesCard_Watchman` typo. Both were found by reading the assets rather than the docs, which is the point.

**Deliberately not fixed:** the mulligan redraw (needs the mulligan restructured from per-card to batch — a behaviour change needing its own decision), and the off-board-attacker gap in `Combat` (documented as an accepted gap instead).

---

## Session 30 — card size parity, and the spell-cast animation vertical slice

### 1. `MinionView`/`CardView` size parity (Live Constraint 14)
Craig had manually resized `MinionView`'s root and `ArtworkImage` to 160x220 to match `CardView`, so board minions and hand cards render at the same size. After that change, minions *with* artwork (Goblin) still appeared to render larger on the board than minions without (Wisp, Warhorse, Murloc) — same prefab, same `LayoutElement`.

Investigated in the order the task specified: (a) `BoardPanel`'s `HorizontalLayoutGroup` sizes every child from the same fixed `LayoutElement` (160x220 for every instance), so it can't explain a per-card difference on its own; (b) `ArtworkImage` was point-anchored (`AnchorMin == AnchorMax == 0.5,0.5`) with a `SizeDelta` hand-matched to 160x220 — an *absolute* size, not one that tracks the parent; (c) confirmed algebraically that every `MinionView` root resolves to the identical size regardless of artwork, since `LayoutElement.minWidth`/`minHeight` are unset (0) uniformly, so a width shortfall shrinks every card by the same ratio.

The real mechanism: when the board has enough minions to exceed the panel's width, the layout group shrinks every root below 160x220 — but `ArtworkImage`, a grandchild rather than a direct child, is invisible to the layout group and stays fixed at 160x220, overflowing past the shrunk card. Invisible on cards with no artwork (`Image.enabled = false`), visible on Goblin. **The apparent size difference was an illusion** — root sizes were identical the whole time. Fixed by switching `ArtworkImage` to stretch anchors (`0,0`→`1,1`, `SizeDelta 0,0`) so it always exactly fills whatever size the root actually resolves to, compressed or not.

Couldn't verify live in Play mode — Craig's Unity Editor had the project locked, so a second batch-mode instance couldn't open it to instantiate and inspect at runtime. The fix is deterministic anchor math, not something that needed runtime confirmation, but this is worth flagging: a future session hitting the same lock should either ask Craig to close/unfocus the Editor for a batch-mode check, or accept the same static-analysis approach and say so explicitly rather than claim an unverified runtime check.

Also confirmed **`MinionView` has never had a `costText` field** — board minions have never shown mana cost, not a regression from the resize. Asked Craig explicitly rather than adding the field speculatively; answer was leave it as-is (matches real Hearthstone, which doesn't show cost on played minions either).

### 2. Spell-cast animation — planning, then the vertical slice

**Planning pass.** Read `CardEffect.Execute()`, `DealDamageEffect`, `GainManaEffect`, and how `EffectTester.OnCardClicked`/`PlayerHand.PlayCard` resolve a spell play, before proposing anything. Key finding: `PlayerHand.PlayCard` mutates mana/hand/effect all synchronously in one call, and `HandDisplay.RenderHand` (called from `AfterGameAction()` right after) destroys and rebuilds every `CardView` from the post-mutation `Hand` list — same frame. There is currently no persisting visual object to animate mid-sequence; that's the central architectural obstacle for a four-beat animation, not a missing tween library.

Recommended (Option A, accepted): keep `CardEffect.Execute()` synchronous and keep `Effects.asmdef` completely animation-ignorant — state mutates instantly as it does today, and the animation sequence is a purely visual overlay built entirely in `UI.asmdef`. The alternative (Option B — split `PlayCard` into validate/commit phases so damage lands on visual impact, matching real Hearthstone's timing exactly) was flagged as a possible phase-2, not needed to make the sequence look right for a first pass, and it would touch `Cards.asmdef`, which Option A leaves untouched entirely.

Tooling survey: no coroutines, no `ParticleSystem`, no Animator usage anywhere in the project — `FaceView`'s idle sway (`Update()` + sine math) is the only existing "animation," and is the precedent this feature follows. No DOTween/LeanTween in `Packages/manifest.json`. Recommended plain coroutines + `AnimationCurve`, consistent with that precedent, and explicitly recommended against Animator (state-machine overhead for four short procedural beats) and against Timeline (installed but wrong tool — it's for hand-authored sequences, not a system needing to resolve an arbitrary runtime source/target pair).

Build order recommended: travel + impact reaction first (needs zero architecture change — `FaceView` persists across refresh, so both source and target can be handled without touching the destroy/rebuild pattern), then lift/zoom (first piece that actually needs the destroy-timing problem solved), then discard-off last (same fix, plus a new discard-pile anchor that doesn't exist yet). Craig confirmed this plan and asked for the vertical slice built and reported back before anything past it.

**The order-of-operations question, and why it mattered.** Before building, Craig asked to confirm explicitly whether the sequencer captures the `CardView`'s position *before* `PlayCard` runs. Checking `CardView.SetCard`/`HandDisplay.RenderHand` showed the click callback only ever carried `CardData` — `Action<CardData>` — with no way to reach the clicked `CardView` at all. That had to change: `CardView.SetCard`, `HandDisplay.RenderHand`, and both `EffectTester` click handlers now thread `Action<CardData, CardView>` instead, invoked as `onClicked?.Invoke(card, this)` at the moment of the actual click, while the `CardView` is still guaranteed alive.

Inside `OnCardClicked`, the position is captured as a plain `Vector3` — `cardView.transform.position` — *before* `PlayCard()`/`AfterGameAction()` run, specifically because `RefreshHandDisplay()` (called synchronously from `AfterGameAction()` right after) destroys that exact `CardView` in the same frame, before any coroutine would get a second frame to read a live `Transform` off it. A live `Transform` reference carried into the coroutine would not have survived; the `Vector3` snapshot does, because the projectile the sequencer spawns is its own GameObject, entirely decoupled from the `CardView`'s fate. This is now Live Constraint 15.

**What got built.** `SpellAnimationSequencer.cs` — new file, spawns a plain runtime `Image` (no new prefab or particle asset needed) and lerps it from the captured source position to the (live, persistent) target `Transform` over an `AnimationCurve`, re-sampling the target's position every frame since `FaceView`'s idle sway is running concurrently. On arrival it destroys the projectile and, for damage effects, calls a new `FaceView.PlayDamageReaction()`.

`FaceView.PlayDamageReaction()` is deliberately color-flash only, not shake. `FaceView.Update()` already drives `avatarRect.localPosition`/`localScale` every frame for the idle breathe/sway; a reaction that touched position or scale from outside `Update()` would just get overwritten the next frame instead of composing with it. Color is untouched by the existing `Update()`, so it's the safe surface to animate from outside. Shake is a legitimate later addition, but needs `Update()` itself taught to combine a shake offset with the sway base — not something to bolt on from the sequencer without touching `FaceView`'s existing animation loop.

Heal/buff glow (the fourth reaction type in the original ask) isn't wired at all — there's no `CardEffect` subtype to key off yet (`GainManaEffect` is self-targeted mana gain, not a heal). Left as a comment at the call site rather than stubbed.

`EffectTester.ResolveViewTransform(Target)` was written generically against `Target.TargetPlayer`/`TargetMinion` even though the `Minion` branch is unreachable today (spells can only target a face) — per the plan, so the animation's targeting doesn't need rework once minion-targeting for spells lands; it just needs `BoardDisplay` to start tracking a `Minion → MinionView` mapping, which doesn't exist yet.

**Compile verification hit Live Constraint 13 directly.** After creating `SpellAnimationSequencer.cs`, `dotnet build UI.csproj` failed with `CS0246: SpellAnimationSequencer could not be found` — not a code error, but the Unity-generated `.csproj` not yet regenerated to include the new file, because Craig's Editor window wasn't focused and hadn't reimported it. Waited ~100s with no pickup; asked Craig to focus the Editor. Once focused, the `.meta` file appeared within moments and all five assemblies built clean, confirmed both via `dotnet build` and Unity's own `Editor.log` showing no `error CS` lines.

**Confirmed via playtest**: Craig wired the `SpellAnimationSequencer` component (the one manual step — same pattern as every other view reference on `EffectTester`, dragged into the Inspector, no code-side wiring) and played Fireball/Arcane Bolt against the opponent's face. Travel effect and impact flash both fired correctly.

---

## Session 31 — the targeting system

Spells had only ever been able to hit the enemy face. This session let a spell target a minion (either side) or either face, via click-a-card-then-click-a-target: `CardData.targetsSelf: bool` was replaced with `TargetRequirement { None, Self, Any }`, and `EffectTester.ResolveSpell` resolved the click-then-click flow (a card clicked once entered a "pending" state, a second click on a valid target resolved it).

**Two real bugs found and fixed.** First, a lethal spell hit on a minion could destroy the target's `Transform` mid-animation — `SpellAnimationSequencer` was reading `targetView.position` unconditionally every frame of the travel coroutine, and `EffectTester.AfterGameAction()` (`RemoveDeadMinions()` → `RefreshAll()`, both synchronous) destroyed the dead minion's view before the coroutine's next `yield` resumed, throwing `MissingReferenceException` on an exactly-lethal cast. Fixed by having `TravelAndReactRoutine` re-check `targetView != null` every frame (Unity's overloaded `Object` equality correctly flags a destroyed-but-not-nulled reference) and fall back to the last sampled position, skipping the end-of-travel reaction call the same way if the target is gone — this became Live Constraint 16, and the same fix carried forward unchanged through drag-and-drop (session 32) and the `MinionView`-hold work later. Second, a duplicate-card pending-selection identity quirk: pending selection was tracked by hand index (`pendingSpellHandIndex`), which worked but was fragile — documented at the time as the old Constraint 17, since removed entirely once drag-and-drop deleted the click flow it described.

**Playtest-confirmed, fully:** exactly-lethal minion hit (no crash, confirming the Constraint 16 fix); non-lethal minion hit (target's idle sway visibly continued through the travel animation — confirmed the null-check-and-fallback approach over an unconditional position snapshot, which would have silently killed that sway for every cast); exactly-lethal face hit (clean win, no crash — confirmed `FaceView` was never reachable by the Constraint-16 bug class, since `RefreshFaceDisplay` only calls `SetPlayer()` on the existing instance rather than destroying it); own-minion targeting (Player Two self-killed their own Shieldbearer with Arcane Bolt — no side restriction on spell targets, and dead-minion cleanup handled a spell-killed friendly correctly); duplicate-card cancel/reselect (clicking the second copy of a pending card moved the highlight rather than cancelling); self/none-target spells (Mage Pupil played instantly, no pending-state UI); manual control mode (Player Two cast a targeted spell through the same flow); console clean, no leftover debug logging.

## Session 32 — drag-and-drop replaces click-to-play

Click-to-play (and the click-then-click targeting flow from session 31) was replaced entirely by dragging a card onto a target — the only way to play a card from here forward; click-to-attack was untouched. `CardView` implements `IBeginDragHandler`/`IDragHandler`/`IEndDragHandler` directly, cloning itself into a semi-transparent, non-raycastable ghost parented under the root `Canvas` on drag start (so it survives independently of `handPanel`) and tracking the pointer via `RectTransformUtility.ScreenPointToWorldPointInRectangle`. `EffectTester.ResolveCardDrag` (later extracted to `CardDragResolver`, session 33) centralises drop resolution via `EventSystem.RaycastAll`: minion → friendly board only, `Any`-target spell → any `MinionView`/`FaceView` hit, `None`/`Self` → any recognized zone. `CanPlayerOneDrag`/`CanPlayerTwoDrag` became the single gating source for both drag initiation and drop resolution, replacing the scattered checks the click flow had.

**One real bug found and fixed**: `boardPanel`/`opponentBoardPanel` had no raycastable `Graphic` covering their bounds, so `EventSystem.RaycastAll` returned zero hits over empty board space — a drop meant for open board (a minion summon, or a `None`/`Self` spell) silently failed. It first surfaced as an apparent Player-Two-only gating bug (a `[DragDiag]` trace showed the callback firing and correctly rejecting on zone-recognition, which sent the investigation down a wiring path before the wider case — Player One's drop on empty space — was tested and found to fail identically). The real bug was universal to both players and specific to empty board space. Fixed via `BoardDisplay.Awake()` → `EnsureRaycastCatcher()`, adding a fully transparent, `raycastTarget = true` `Image` directly on `boardPanel`'s own GameObject (not a child, since `RenderBoard()` destroys all children every refresh) — this became Live Constraint 18.

**Playtest-confirmed, fully:** wrong-turn drag (no ghost spawns, gating confirmed at initiation, not just resolution); Player Two with manual control off on their own turn (no ghost); Player Two with manual control on (ghost appears, resolves normally); minion onto friendly board (summons); minion onto enemy board (rejected via the invalid-zone log, no crash); targeted spell onto a minion including an exactly-lethal hit (Fireball, Player One — re-confirmed Constraint 16's fix through the drag path); targeted spell onto a face, both a miss and a non-lethal hit; self-target spell (Mage Pupil) resolving instantly on drop; console scan for leftover debug logging, zero results; click-to-attack confirmed untouched.

## Mulligan batching fix (Next Steps 6)

The old per-card `MulliganCard()` did remove → add-to-deck → shuffle → draw *per card*, so a card mulliganed early in a multi-card mulligan could be shuffled back into the deck before later draws in the same batch resolved — a card you'd just returned could come right back. Replaced with `PlayerHand.MulliganCards(List<CardData>)`: removes **all** selected cards from `Hand` first, draws replacements from the deck as it stood with every set-aside card excluded, and only *then* adds the set-aside cards back and shuffles once — matching real Hearthstone's batching. Both `MulliganController.OnConfirmMulliganClicked` and `AIController.PerformMulligan` updated to collect their full selection and call `MulliganCards` once instead of looping.

**Playtest-confirmed**: mulliganing the entire opening hand (3 cards) produced a replacement hand with zero overlap against the set-aside cards. A second test mulliganing a single Watchman drew another Watchman — investigated and confirmed a false alarm (the deck's untouched second copy, not the returned card being handed straight back). Closed out on code reasoning rather than further probabilistic testing: `MulliganCards` removes every set-aside card from `Hand` before any `DrawCard()` call runs and only re-adds them to `Deck` afterward, so a draw inside that method returning a still-removed card is structurally impossible, independent of card-name duplicates. **Approved deliberate behaviour change**: since set-aside cards are no longer temporarily back in the deck before each draw, mulliganing more cards than remain in the deck can now trigger fatigue where the old code wouldn't — only reachable with a near-empty deck, not a realistic 30-card game start, and correct "draw before shuffle-back" behaviour rather than a regression.

---

## Held-minion hold/layout investigation (2026-08-31) — three bugs, two fix attempts, then the final two-channel fix

Found via the Arcane-lethal spell-burst playtest (Next Steps 18, step 3, spell VFX plan) — the same session that wired `SpellBurstFactory.CreateArcaneBurst` into `SpellAnimationSequencer`. This is the full investigative record behind Live Constraint 23 in STATUS, which now states only the final architecture.

### Bug 1 — held view snapped to the board's leftmost slot

A burst rendered far to the left of its target minion's actual on-screen position. Traced to `BoardDisplay.RenderBoard`: its destroy loop skips a held child (Constraint 22), so the held child keeps its *old* sibling index, but the rebuild loop `Instantiate`s fresh views for every surviving minion as *new* children appended after it — so a minion that died mid-row ends up at sibling index 0 once its still-held view is the only survivor of the old set. `BoardPanel`/`OpponentBoardPanel` both carry a `HorizontalLayoutGroup` (and `MinionView`'s prefab a `LayoutElement`), so sibling index drives horizontal position directly — the layout group snaps the held view to the leftmost slot regardless of where it actually died. `SpellAnimationSequencer`'s position tracking (`lastKnownTargetPosition`, Constraint 16) was never the bug — it re-samples `targetView.position` live and faithfully reports wherever the view *actually* is; the view itself was silently misplaced upstream.

**Not Arcane-specific** — same shared `BoardDisplay`/`MinionView` code path Fire's lethal case also goes through. Re-verified specifically for this fix: Fire's lethal case against a non-leftmost minion showed the identical leftward-snap bug, confirming it went unnoticed in the original Fire playtest (Next Steps 18 step 2) only because that test's target happened to already be in the leftmost slot (sibling index 0 is a no-op for this bug) and/or because Fire's large, chaotic burst visually masked a modest offset that Arcane's tight, deliberate swirl made obvious.

**Fix attempt 1**: `MinionView.BeginHold`/`EndHold` toggled `LayoutElement.ignoreLayout` (`true` on the first hold, `false` back once the hold count returns to zero, including via the TTL-expiry path) — pulling the held view out of the `HorizontalLayoutGroup`'s control entirely, freezing it exactly where it visually sat at the moment it was held, fully decoupled from whatever reflow happened to its rebuilt siblings.

**Rejected alternative, considered at the time**: restoring the held view's original sibling index (`SetSiblingIndex`) instead of excluding it via `ignoreLayout`. Rejected because a `HorizontalLayoutGroup` recalculates *every* child's position on any change to the group's children, not just the moved one, so the held view's pixel position still wasn't guaranteed stable if the surviving siblings' count/spacing changed elsewhere in the row during the hold window; layout exclusion was also considered the semantically correct behavior at the time — a dying minion should die where it stood, not snap to a recalculated layout slot mid-animation. (This reasoning was later superseded — see Bug 3 below, where staying a *counted* participant turned out to be necessary after all, just combined with a pinned rather than free-floating sibling index.)

**Applies wherever else the hold mechanism reaches a layout-group-controlled panel**: `CardView`/`HandDisplay` are the next intended callers of the identical `BeginHold`/`EndHold` pattern (Constraint 15, Next Steps 17, for lift/zoom and discard-off) — confirmed (this session, `TestScene.unity`) that `HandPanel`/`OpponentHandPanel` **both also carry a `HorizontalLayoutGroup`**, so this was not a hypothetical for future work.

### Bug 2 — held view drew behind its rebuilt siblings

Same session, after the `ignoreLayout` fix landed: position was then confirmed correct (Fire and Arcane both re-tested against a mid-row minion), but the held view started rendering *behind* its surviving siblings instead of in front of/alongside them.

**Root cause**: `ignoreLayout` only excludes the held view from the `HorizontalLayoutGroup`'s **position** math — it does nothing to sibling index, and sibling index is what independently controls **draw order** in this project's setup (`MinionView`'s prefab carried no `Canvas`/`overrideSorting` of its own at this point, so it drew purely by sibling position within `GameCanvas`, a single `Screen Space - Overlay` canvas). `RenderBoard`'s destroy loop left the held view at its *old, low* sibling index (skipped, not re-added), while the rebuild loop's `Instantiate`d survivors all landed at *new, higher* indices (`Instantiate` appends as last child) — so the held view silently drew underneath them.

**Fix attempt 2**: `RenderBoard` collected held children during the destroy pass and called `SetAsLastSibling()` on each *after* the rebuild loop finished, every call — not just once at `BeginHold` — since the rebuild loop re-appended survivors with fresh sibling indices on every refresh a hold spanned, so a one-time reorder wouldn't have survived the next refresh. Position (`ignoreLayout`) and draw order (`SetAsLastSibling`) were treated as independent fixes for independent mechanisms that happened to share the same root symptom (a stale sibling index) — fixing one did not fix the other, and both were needed at the time.

Both fixes were playtest-confirmed correct **in isolation** — re-tested against a mid-row exactly-lethal hit for both Fire and Arcane: burst rendered at the correct position, and rendered on top of the surviving siblings, not behind them.

### Bug 3 — surviving minions reflowed during the held sequence

Combining the two fixes above exposed a third bug: `ignoreLayout = true` removed the held view from the `HorizontalLayoutGroup`'s participant count entirely, not just from having its own position overridden — so with one fewer child counted, the *surviving* minions visibly reflowed/shifted into the space that would otherwise still include the held view's slot, instead of staying put during the held sequence.

Investigation showed this wasn't fixable by adjusting `ignoreLayout` further — the group had to keep counting the held view for the survivors' positions to stay put at all. But that created a direct conflict with the standing draw-order fix: `SetAsLastSibling` and "stay a counted participant at the correct *relative* slot" both wanted to control the same single sibling-index value for two unrelated jobs (layout order vs. draw order), and only one could win it at a time.

**Root cause, in hindsight, across all three bugs**: sibling index was being used as the sole channel for two independent concerns (board position and render order) that only coincided by accident in this project's flat `HorizontalLayoutGroup` + single `Screen Space - Overlay` canvas setup — every fix attempt that left this shared-channel assumption in place just moved the collision to a different symptom.

### Final fix — two independent channels, one per concern

- **Position**: `MinionView.BeginHold`/`EndHold` no longer touch `LayoutElement.ignoreLayout` at all — the held view stays a normal, counted `HorizontalLayoutGroup` participant, same as any live minion. `BoardDisplay.RenderBoard` captures each held child's sibling index *before* its destroy/instantiate pass touches the hierarchy, then — after instantiating fresh survivor views (which `Instantiate` always appends as new last children) — rebuilds the full sibling order as a merge: survivors that belonged before the held view's pinned index keep their relative order first, the held view is reinserted at exactly that pinned index, then the remaining survivors follow. This works because `MinionView`'s `LayoutElement` already carries a fixed, content-independent `PreferredWidth`/`PreferredHeight` (160×220) rather than deriving size from live text/artwork, and `BoardPanel`/`OpponentBoardPanel`'s `HorizontalLayoutGroup` has `ChildForceExpand` off with `ChildControlWidth/Height` on — so with a stable participant count, stable per-child size, and the held view restored to its original relative position, the row's total preferred width and every slot's computed position are byte-identical to the pre-death arrangement; survivors don't move at all.
- **Draw order**: sibling index no longer has any draw-order responsibility. `MinionView` now lazily adds (or reuses) a `Canvas` component on itself and toggles `overrideSorting`/`sortingOrder` in `BeginHold`/`EndHold` (mirroring the existing lazy-`GetComponent` pattern the old `LayoutElement` reference used to follow) — this renders the held view on top of its siblings via Unity's canvas-sorting system, completely independent of where it sits in the sibling list. `RenderBoard` no longer calls `SetAsLastSibling()` anywhere.

**Playtest-confirmed**: 3-minion board, exactly-lethal spell on the middle minion — both survivors' `RectTransform.anchoredPosition` logged identical across every `RenderBoard` call spanning the hold (temporary debug logging, added for verification and stripped once confirmed), held minion stayed frozen in its correct middle slot, burst rendered on top, then it disappeared cleanly with no post-death reflow glitch.

**Applies to the future `CardView`/`HandDisplay` hold** (Constraint 15, Next Steps 17): `HandPanel`/`OpponentHandPanel` also carry a `HorizontalLayoutGroup`, so that implementation should use this same two-channel pattern (counted participant + pinned sibling index for position, a local `overrideSorting` `Canvas` for draw order) from the start, not `ignoreLayout`/`SetAsLastSibling`.

Next Steps 18 step 3 (Arcane) is now fully complete — position, draw order, and layout stability are all playtest-confirmed with no open caveats.

---

## Card Artwork pipeline — DONE
Full pipeline built and verified end-to-end:
- **Art source**: Leonardo AI (free tier); JPG downloads are fine, no transparency needed since art fills the card's background area. Aspect guidance: portrait, close to 3:4, e.g. 768×1024.
- **Import**: drag JPG into `Art` → select → Inspector → **Texture Type** → `Sprite (2D and UI)` → Apply.
- **Assignment**: drag the sprite onto the `CardData` asset's pre-existing `Artwork` field (present since the first `CardData.cs` but unused until then).
- **Code**: `CardView` and `MinionView` each gained an `Image artworkImage` field; the shared text-writing helper sets `artworkImage.sprite` when art is present, or `artworkImage.enabled = false` to cleanly hide the slot — so cards without art render as text-only with no broken sprite.
- **`Minion.cs`** gained an `Artwork` field and an optional constructor parameter, since board minions are runtime objects separate from `CardData`. `PlayerHand.PlayCard()` threads `card.artwork` through, mirroring `card.hasTaunt`.
- **Editor setup** (both prefabs): added an `Image` child (`ArtworkImage`) as the *first* child so it renders behind the name/stats text.
- **Bug hit and fixed**: on `MinionView` the `Artwork Image` field was left unassigned (`None`) after adding the child — the same "empty field fails silently" pattern hit several times before. Board minions showed a blank white box (Unity's default unconfigured `Image` colour) until the field was wired.
- **Confirmed via screenshot**: Goblin displays correctly on both hand card and board minion, both sides; cards without art show as plain text with no glitch.

## Board Background & Music pipeline — DONE
Same "list + random pick" shape as `cardPool`:
- **Background art**: same tools as card art but **landscape** (e.g. 1536×1024, 1216×832), prompted for a framed "game board" feel — bordered edges, empty foreground for game pieces, no text. 3 generated. Style: cartoon/painted fantasy, warm saturated colours, whimsical — deliberately genre-level rather than referencing any specific existing game's visual identity.
- **Music**: AI generators — Mubert (ambient specialist), AIVA (structured orchestral/game soundtrack), Sonauto (unrestricted free tier) all viable free options. Prompt: whimsical fantasy tavern instrumental, no vocals, seamless loop, upbeat but not distracting.
- **Scene setup**: `BoardBackground` — a full-screen `Image` child under `GameCanvas`, positioned **first** so it renders behind everything, Rect Transform stretched to fill (`Alt+Shift` + stretch-both preset), **Raycast Target unchecked** proactively. An `Audio Source` added directly onto the `EffectTester` GameObject. **`Loop` is set by the script** (`musicSource.loop = true`), so only `Play On Awake` needs manually unchecking — playback is script-controlled.
- **Bug hit and fixed**: the background wasn't varying between Play-mode restarts. Root cause was Unity's default `Random` seeding, which can produce the same first result on rapid consecutive restarts in the Editor — a known quirk, not a logic bug. Fixed with an explicit `Random.InitState(System.DateTime.Now.Millisecond + System.Environment.TickCount)` at the top of `Start()`, shared by both picks. A debug log showing the picked index/sprite name was added so this is directly verifiable in the console rather than by eyeballing.

## Test Assets
- Original 5: `TestCard_Wisp` (2, 1/1 — **documented as cost 1 until session 28; the asset has said 2 since it was created in `d1cd398`**), `TestCard_Goblin` (2, 2/2), `TestCard_RiverCroc` "River Crocodile" (3, 2/3), `TestCard_Fireball` (4, Spell → `Effect_Deal3Damage`), `TestCard_Boulderfist` (5, 4/4).
- `TestCard_Coin` "The Coin" (0, Spell, `targetsSelf = true` → `Effect_GainMana1`) — kept OUT of `Card Pool`, granted only via `EffectTester`'s dedicated `Coin Card` field.
- `Effect_Deal3Damage` (damage = 3), `Effect_GainMana1` (manaAmount = 1).
- **10 more added in an earlier session**, bringing `Card Pool` to 15 entries × `Copies Per Card = 2` = a real 30-card deck — matching Hearthstone's max-2-copies rule rather than just raising the copy count on the original 5:
  `TestCard_Murloc` (1, 1/1) · `TestCard_Watchman` (2, 3/1) · `TestCard_Shieldbearer` (3, 1/5, **the only Taunt card**) · `TestCard_Warhorse` (3, 3/3) · `TestCard_ArcaneBolt` (3, Spell, `targetsSelf = false` → `Effect_Deal3Damage`) · `TestCard_Bear` (4, 3/6) · `TestCard_MagePupil` (4, Spell, `targetsSelf = true` → `Effect_GainMana1`) · `TestCard_ChargingRhino` (6, 5/5) · `TestCard_StoneGuardian` (6, 4/8) · `TestCard_AncientColossus` (7, 7/7).
- No code changes were needed — `BuildDeck()`/`Copies Per Card` already handled any pool size. Playtested extensively across sessions 26–27 with no pool-related errors.
- Only Goblin has generated art so far.
- ✅ **This list was diffed against the actual `.asset` files in session 28** — every name, mana cost, attack, health, card type, effect asset and `targetsSelf` value above now matches the assets. Two entries were wrong and are fixed: the `TesCard_Watchman` typo (which never existed) and Wisp's mana cost. The other 14 were correct. Re-check after any bulk card edit rather than trusting this line indefinitely.

## Tooling Setup
- Unity Hub + Unity LTS installed via AppImage.
- VS Code with C# Dev Kit + Unity extension.
- .NET SDK installed (for VS Code C# IntelliSense/debugging, separate from Unity's own runtime; install via Microsoft's apt feed, not Ubuntu's default repo).
- Git + GitHub connected via Unity Hub's built-in integration, authenticated via `gh auth login`.
- Git LFS enabled for binary assets (art, audio).

## Tooling workflow — Claude Desktop's Code tab
Craig uses Claude Desktop's **Code** tab (Local environment, pointed at the `hearthClone` project folder) alongside the chat-based workflow. Claude Code reads/edits files directly on disk — no copy-pasting. Both workflows continue to be used; the STATUS file stays the single source of truth regardless of which one makes a change.

**Discipline that keeps this safe**: whoever is driving should read the *actual current* file before editing, never assume memory of its contents is accurate. This has caught real problems (a missing `avatarImage` field, background/music code not actually saved) and is the main safeguard against the two tools drifting out of sync.

**Division of labour (session 27)**: the chat workflow wrote the refactor, then Claude Code reviewed it with a prompt describing exactly what changed and what to check. That caught a behaviour regression the chat workflow had introduced and missed (A1). Worth repeating — write in one tool, review in the other, with the review prompt scoped to the actual diff rather than another full-codebase sweep.

**Compile verification (session 27)**: Claude Code can compile-verify without opening Unity — `dotnet build Core.csproj`, and the same for `Effects`, `Cards`, `AI`, `UI`, works against the Unity-generated `.csproj` files and resolves the engine/TMPro references correctly. This does *not* replace playtesting.

**Truncation (session 27)**: pasting a long status file into a fresh chat can silently truncate its middle section, and the chat may not realise content is missing. One session answered "that card isn't in your pool" about `TestCard_MagePupil`, which *is* documented — it just fell inside the truncated range. This is part of why the docs are now split.

---

## Lessons Learned / Gotchas

### Assembly definitions (.asmdef)
- Circular references are rejected — keep dependency direction one-way.
- An asmdef's real identity is its **Name** field (Inspector), not its filename.
- `CS0246` can mean either a missing asmdef reference OR a missing `using`.
- Cross-assembly type usage needs BOTH the `using` directive AND an explicit **Assembly Definition Reference**.

### Unity Editor / UI basics
- Script filename must exactly match its class name. Scene changes aren't saved until `Ctrl+S`.
- For stretch-anchored panels, reposition via Rect Transform `Pos Y`/`Left`/`Right`/`Height`, not free dragging.
- A circular gizmo appearing unexpectedly in Scene view is likely just the `Global Light 2D` gizmo — editor-only.
- Editing a runtime `(Clone)` GameObject in Play mode is temporary — use Prefab Edit Mode for permanent changes.
- **An empty/unassigned Inspector field for a listener-style hookup fails silently.** This is the single most repeated bug class in this project.
- Editing a TMP label's `Text Input` box requires clicking in, changing text, then clicking away to commit.
- `CS0102` after a manual paste-in usually means a duplicated field/header block — this is why full-file pastes are standard in chat sessions.
- A script field needing a component on the *same* GameObject: drag that GameObject onto its own field, Unity finds the matching component.
- A scene GameObject can accidentally become a prefab instance (showing `Prefab`/`Overrides`/`Select`/`Open` at the top of its Inspector) if it's ever dragged into the Project window. For a one-off bootstrapper never meant to be reused (like `EffectTester`), fix via right-click → **Prefab → Unpack Completely**, then delete the orphaned prefab asset.
- `UnityEngine.Random` can produce the same first result across rapid consecutive Play-mode restarts — a seeding quirk, not a logic bug. Add an explicit `Random.InitState(...)` before the pick.
- A full-screen background `Image` should have `Raycast Target` unchecked **proactively** when created, not fixed reactively after discovering it blocks clicks. Treat as the default habit for any purely-decorative `Image`.

### Code structure / design
- **Why `Minion` reference identity is safe — the full chain.** `List<Minion>.Contains()` resolves to reference equality (`Minion` is a plain class with no `Equals`/`GetHashCode`/`operator==` override), and that is safe here because minions are never copied: `new Minion(...)` appears exactly once in the codebase (`PlayerHand`), `Board.GetTauntMinions` returns a `FindAll` (new list, same element references), `BoardMinions` is only ever `Add`ed to and `RemoveAll`ed from, and the reference survives intact all the way through `RenderBoard` → `SetMinion` → the click closure → `new Target(minion)`. `Board.GetOwnerOf` (session 28) relies on the same property. **`CardData` is the opposite** — `BuildDeck` adds the same asset reference multiple times, so `Hand.Contains(card)`, `Hand.Remove(card)` and the `HashSet<CardData> mulliganSelections` cannot tell duplicates apart.
- `ScriptableObject`-based cards support "multiple copies in a deck" via repeated list references — no asset duplication. **But** see the identity caveat above.
- Use in-place Fisher-Yates for shuffling a `List<T>`.
- A boolean flag on the data itself (`CardData.targetsSelf`) is the right way to encode "who does this affect."
- A temporary/this-turn-only stat bonus needs no explicit expiry if it modifies a field some other system already resets unconditionally each cycle.
- When a UI component needs two distinct interaction modes sharing most setup, pull the shared parts into a private helper and give each mode its own public entry point, rather than a mode-flag parameter on one method.
- A "confirm/complete" boolean guard flag checked at the top of interactive handlers is a simple way to gate a whole phase without a full state machine — appropriate at small scale, worth revisiting as a real state machine if more phases get added.
- When adding a toggleable alternate mode (like `manualControlMode`) to code with implicit assumptions baked in (like "only Player One's hand is ever clickable, so no one checks whose turn it is"), audit those assumptions explicitly — new modes are a good forcing function for surfacing hidden coupling. *(Session 28 found Hero Power was still carrying exactly this bug, a session after the mode was added.)*
- **Deck design**: Hearthstone's real rule is many unique cards each capped at ~2 copies, not few unique cards with many copies. Preserve that shape (add `CardData` assets, don't raise `copiesPerCard`). Because `BuildDeck()` scales to any pool size without code changes, growing the pool is content work, not engineering.
- **Moving a check changes more than the check.** Relocating the Taunt guard from `OnMinionClicked`/`OnFaceClicked` (which `return`ed early) into `ResolveAttack` (which unconditionally cleared `selectedAttacker`) silently changed rejection behaviour. The logic was identical; the surrounding control flow was not. When lifting a guard into another method, check what the *new* location does after the guard.
- **Write in one tool, review in the other.** The chat workflow wrote the session 27 refactor and introduced a regression it didn't notice; Claude Code caught it, along with a missed file and four smaller issues. Scoping the review prompt to *what actually changed* made the findings much more targeted. Keep the "report findings before fixing anything" instruction — it makes the fix order a deliberate decision rather than an automatic one.
- **Documentation written about code the writer cannot read decays silently — audit it against the source periodically, in both directions.** The session 28 audit found four wrong rows, three of them written by a chat session with no filesystem access, plus a fabricated asset-name typo that survived several passes and generated a standing to-do item. It also found six hardcoded references in Hero Power where the fix prompt — written from the documentation — had named four. **A fix list derived from documentation is incomplete by default.** Every earlier pass had only checked documented→code; nobody had ever checked code→documented, which is where the unrecorded behaviour was hiding.

### Git / GitHub / environment
- GitHub requires `gh auth login` or a PAT (repo scope only) for HTTPS git auth.
- `.gitignore` should exclude `Library/`, `Temp/`, `.sln`/`.slnx`, `.csproj`.
- Unity's crash-recovery prompt (`Assets/_Recovery/`) is safe to accept; delete the folder after.
- `grep -rn "TryAttack" --include=*.cs .` from the project root is the fastest way to find every call site of a method before/after changing its signature — used repeatedly in sessions 27 and 28. VS Code's `Ctrl+Shift+F` does the same with clickable results.

---

## Session 33 through the Nature spell plan — relocated from `PROJECT_STATUS.md`'s "Last updated" line

`PROJECT_STATUS.md`'s single changelog line had been accreting a "Previously, ..." chain of every session's headline change since session 33, growing to 10.8KB on its own and pushing Live Constraints nearly 14KB into the file — a real risk for any paste-truncation with a lower limit. Relocated here in full, in chronological order, per an audit finding (2026-09-05); going forward, that line summarizes only the latest session and points here for the rest.

### Session 33 — `EffectTester` decomposition (Next Steps 16) DONE
All 4 components extracted, compile-verified, and playtest-confirmed (`MulliganController`, `CombatInputController`, `CardDragResolver`, `GameManager`). `EffectTester` itself is down to 249 lines from 643 pre-decomposition — bootstrapper, composition root, and view refresher only. Constraint 11 (the old "delete/rename to `GameBootstrapper`" note) marked resolved: the decomposition superseded a straight rename, since a new name alone wouldn't have addressed the seven-responsibility bloat the constraint was really about. Pattern held across all four extractions: explicit constructor references for shared model state, `Func<bool>` predicates for cross-cutting gates (`gameOver`/`mulliganComplete`/`manualControlMode`), `Action` callbacks (some as lambdas, to break a real construction-order cycle between `GameManager` and `CombatInputController` — see the `EffectTester.cs` row in Code Written So Far) in place of sibling method calls. One recurring cost noted once rather than per-extraction: plain C# controllers can't pass `this` as `Debug.Log` context (Constraint 19). `CombatInputController` deliberately left the already-open own-side-rejection gap unfixed, as decided before the split began; `CardDragResolver`'s highest-risk playtest item (an exactly-lethal spell hit, the destroyed-`Transform` bug class from Constraint 16) and `GameManager`'s highest-risk item (the session-31 six-hardcoded-reference bug class, re-checked for Player Two's Hero Power) both re-confirmed clean through their extracted paths. See Next Steps 16.

### AI plan steps 1–2 of 5 — favorable-trade evaluation and the unfavorable-trade safety net

**Step 1**: `AICombatEvaluator.IsFavorableTrade(Minion attacker, Minion target)` — static, stateless, mirrors `Combat.cs`'s pattern — returns true only if the attacker both kills (`attacker.CurrentAttack >= target.CurrentHealth`) and survives (`target.CurrentAttack < attacker.CurrentHealth`). Wired into `AIController`'s attack loop, consulted only when no enemy Taunt exists. **Playtest-confirmed**, staged via the manual-control-toggle trick (enable Manual Control Mode to hand-place minions on both boards past summoning sickness, then uncheck it right before End Turn so `TakeTurn()` runs against the manually-staged board): AI's Warhorse vs. Player One's Murloc, no Taunt either side — AI attacked the Murloc (favorable trade) instead of defaulting to face, confirming both the Taunt pre-filter and `IsFavorableTrade` drove the pick as designed.

**Step 2**: `IsUnfavorableTrade(Minion attacker, Minion target)` — the mirror case, true if the attacker dies without killing the target — plus a safety-net guard: if the attack loop's `IsFavorableTrade` candidate also satisfies `IsUnfavorableTrade`, it's discarded before the face fallback. The two predicates are mutually exclusive for any given pair, and the loop only ever proposes a candidate via `IsFavorableTrade`, so the guard's null-out branch cannot currently execute — compile-verified and regression-verified only (replayed step 1's exact Charging-Rhino-vs-Murloc test, confirmed no regression), not playtested as new behavior, since there is no board state today where it fires. Deliberate insurance for steps 4 (lethal override) and 5 (board-state reasoning), which may select candidates through logic other than the `IsFavorableTrade` scan.

### AI plan step 3 of 5 and step 4 of 5 (2026-08-27)
**Step 3** — Taunt pre-filter regression check under the new trade logic — confirmed via playtest this session with no new code: AI correctly attacked a Taunt minion (Shieldbearer 1/5, killed) over a tempting favorable trade against an untouched Murloc, with Charging Rhino surviving at 5/4. See Code Written So Far, Verification Status, and Next Steps 12.

**Step 4** — lethal-detection override — built and wired into `AIController.TakeTurn()`, ahead of and separate from the favorable/unfavorable-trade evaluation: if `board.GetTauntMinions(opponent)` is empty and the sum of `CurrentAttack` across all `CanAttack` AI minions is >= `opponent.Health`, every attacker swings face instead of being routed through the trade-evaluation branch, so a lethal attacker can no longer be diverted into a "good" trade. Compile-verified (`dotnet build AI.csproj`); a Scenario 4 playtest attempt this session (lethal unblocked damage, no Taunt) did not complete cleanly — repeated manual-control staging errors ran out session time — so step 4 was **not** playtest-confirmed at the time (see Verification Status for its later confirmation).

### Spell VFX plan steps 1–3 of 6 — particle pipeline, Fire, and Arcane

**Step 1** proved a `ParticleSystem` burst could render at all above `GameCanvas`. `GameCanvas` is `Screen Space - Overlay`, which only composites `CanvasRenderer` graphics — a `ParticleSystem`'s `MeshRenderer` can't draw into it directly, and camera stacking doesn't help since an Overlay canvas always draws last regardless. The mechanism proven here and reused for every school since: `UIParticleBurstRenderer` renders the burst offscreen through a dedicated camera (culled to a new `UIParticles` layer) into a `RenderTexture`, displayed on a `RawImage` inside `GameCanvas` — ordinary sibling order then puts it above the board/cards like any other UI graphic. An isolated test script (`ParticleRenderIsolationTest`, since deleted and superseded by `SpellBurstFactory`) proved a white test burst rendered correctly. **Two real bugs found and fixed, not just the expected unknown**: a render-graph depth-buffer warning, fixed by building the `RenderTexture` from a `RenderTextureDescriptor` with `depthStencilFormat`/`graphicsFormat` set via `SystemInfo.GetGraphicsFormat` rather than a hardcoded format (centralized once so it can't recur per school); and a `ParticleSystem` main-module ordering error — `playOnAwake` defaults true, so a freshly added `ParticleSystem` starts simulating before configuration code runs, and setting `main.duration` on an already-playing system throws. Fixed by having every builder `Stop(true, StopEmittingAndClear)` and set `playOnAwake = false` before touching any other main-module field, centralized in `SpellBurstFactory.CreateBase` (**Constraint 21**) so every school's builder inherits it automatically. Also hit, same session: hand-editing `TagManager.asset` to add the `UIParticles` layer failed silently — Unity's own YAML formatting (`- ` with a trailing space for an empty slot, not a bare `-`) is required byte-for-byte, or the whole settings file parses to defaults with no Console error, only a `Parser Failure` line in `Logs/Editor.log` (**Constraint 20**). A separate false alarm was traced during this step: both hero portraits showed TMP's "New Text" placeholder pre-mulligan, which turned out to be expected — `FaceView.SetPlayer()` (the only thing that writes `healthText`) isn't called until mulligan completes.

**Step 2** wired `SpellBurstFactory.CreateFireBurst` (orange/red gradient, upward cone) into `SpellAnimationSequencer` at Fireball's existing impact, adding `CardData.spellSchool` (`SpellSchool { None, Fire, Frost, Arcane, Nature }`). This playtest is also what surfaced the need for `MinionView`'s hold mechanism: an exactly-lethal Fireball hit showed the minion's view vanishing **before** its own spell burst played, since `AfterGameAction`'s synchronous `RemoveDeadMinions()` → `RefreshBoardDisplay()` destroyed it mid-animation. Fixed and confirmed the same session — minion now stays visible through travel + flash reaction + burst, then disappears (see Constraint 22, and the Held-minion hold/layout investigation section for the position/draw-order/reflow bugs that followed for Arcane). **[Correction, 2026-10-01: what that playtest confirmed was the *hold*. The flash was started but destroyed unrendered in the same frame, so it never showed on a lethal minion hit — fixed in the 2026-10-01 "Lethal-minion flash" entry at the end of this file.]**

**Step 3** wired `SpellBurstFactory.CreateArcaneBurst` (confirming the school→prefab lookup generalizes past Fire) to Arcane Bolt. Its lethal-hit playtest is what surfaced the three sequential hold/layout bugs (position, draw order, layout reflow) — full investigation and the final two-channel fix are in the dedicated "Held-minion hold/layout investigation" section earlier in this file (Constraint 23). Once fixed, both Fire and Arcane were confirmed fully complete (game logic + visuals) via a mid-row exactly-lethal hit for each, with survivors' positions confirmed unchanged throughout.

### Frost mechanic built end-to-end
The project's first status-effect game logic, not just VFX: `Minion.IsFrozen`/`Freeze()`, `CanAttack` gated on `!IsFrozen`, `Combat.TryAttack`'s frozen fail-reason (checked before summoning-sickness/already-attacked — Constraint 4's guard order), `MinionView`'s always-visible frost tint, `FrostDamageEffect` (damage + freeze in one `CardEffect`), and `TestCard_Frostbolt` (2 mana, `Any` target) added to `EffectTester.cardPool`.

A real turn-timing logic bug was found and fixed during this work: the first implementation cleared `IsFrozen` unconditionally on the very first `Minion.ResetForNewTurn()` call after freezing, which is the call that starts the turn the freeze was supposed to still be blocking — net effect, zero effective freeze duration, confirmed via a single-`EndTurn` playtest showing the minion attackable immediately. **Fixed** with a second flag, `IsNewlyFrozen`, consumed (not clearing `IsFrozen`) on the first `ResetForNewTurn()` call after `Freeze()`, only actually clearing `IsFrozen` on the second — documented as **Constraint 24** since the same trap will recur for any future turn-duration effect (e.g. a hypothetical Silence-for-one-turn). Playtest-confirmed via an explicit four-turn trace, not just an end-state check — the earlier bug's *end state* looked correct and only the *timing* was wrong, which is exactly why this needed the fuller trace.

`SpellBurstFactory.CreateFrostBurst` did **not** exist yet at this point — `SpellAnimationSequencer.PlaySchoolBurst`'s switch still no-opped for `SpellSchool.Frost`, so Frostbolt played the ordinary travel/flash impact with no Frost-specific particle burst; only the freeze *game logic* was done this session, not the VFX plan's step 4 (Next Steps 18).

### `FreezeAllEffect`/Blizzard, and a mulligan `CardView`-instance bug fix (one session, two pieces of work, in order)

**(1) `FreezeAllEffect`** — the project's first `CardEffect` with no manual target at all, freezing every minion on the caster's opponent's board via `context.Board.GetOpponent(target.TargetPlayer)`, using `TargetRequirement.Self` (not `None`) specifically so the existing `Target` plumbing has a caster to derive the opponent from — wired to `TestCard_Blizzard` (4 mana). **Playtest-confirmed** (after the mulligan detour below): instant resolution with no target prompt, all 3+ staged opponent minions tinted and blocked from attacking together, caster's own board/face untouched, all thawed together one turn cycle later per Constraint 24 — matches spec exactly.

**(2) A real mulligan bug** found during that pause and fixed: `MulliganController`'s `HashSet<CardData> mulliganSelections` couldn't represent "both copies of a duplicate card selected," because both copies are the same `CardData` reference (the known reference-identity issue — third occurrence of this bug class, see Known Issues in `PROJECT_STATUS.md`) — selecting both silently toggled the shared entry back off, so the card never entered the mulligan set even though both slots showed selected in the UI, and neither copy ever left the hand. **Fixed** by switching to `HashSet<CardView>` (tracking the actually-distinct per-slot instance, same pattern as the old Constraint 17 fix) — `CardView` now exposes `public CardData Card => card;` and its toggle callback passes `this` instead of `card`; `MulliganController` builds the final `List<CardData>` from `view.Card` per selected view at confirm time. `PlayerHand.MulliganCards` needed zero changes — it only needed the caller to hand it a correctly-built list. Playtest-confirmed with **two independent repro cases**: two Watchmen + a third card, and separately two Murlocs + a third card, both selected and mulliganed — neither duplicate reappeared either time.

### `SpellBurstFactory.CreateFrostBurst` playtest-confirmed
Cool white→pale-blue gradient, angular/diamond shards (via `startRotation` locked near 45°, no new mesh/texture asset), radial burst, low gravity, longer hang time, shrink-to-fade finish; wired into `SpellAnimationSequencer.PlaySchoolBurst` for `SpellSchool.Frost`. Confirmed visually distinct from Fire's chaotic cone and Arcane's swirl, not just a recolor. Closes out the Frost VFX plan entry (Next Steps 18, Step 4 at the time) — Fire, Arcane, and Frost now all had both game logic and visuals done; Nature remained the only school with nothing built.

### Blizzard's board-sweep VFX playtest-confirmed (2026-09-02)
`SpellBurstFactory.CreateFrostSweep`, `UIParticleBurstRenderer.ShowAtRegion` — the project's first region-based (not single-point) spell animation: continuous white/pale-blue diamond shards stream left-to-right across the opponent's board over ~1.2s, sharing Frost's color identity but built for travel (`rateOverTime`, a thin vertical `Box` shape translated by a new coroutine) rather than a stationary burst. Confirmed together with freeze/tint still working correctly, and an explicit regression check that Fireball/Arcane Bolt/Frostbolt still render normal point-bursts afterward. A real bug was found and fixed getting here: `UIParticleBurstRenderer` is one instance shared by point bursts and region sweeps, so a sweep cast would leave it framed for board scale until the next point-burst call — fixed by having `ShowAt` unconditionally self-heal every call (**Constraint 25**). This closed out both Blizzard (game logic + card + tint + VFX, all confirmed) and the Frost school as a whole (both Frostbolt and Blizzard fully done) — Fire, Arcane, and Frost were now all fully complete; Nature remained the only school with nothing built.

### Nature spells underway (2026-09-04)
`MaxHealth` foundation, the `CardEffect.Execute` caster-parameter change, `GrowthEffect`/`TargetRequirement.AnyMinion`, and `HealEffect`/`TargetRequirement.Friendly` all built this session, incrementally, one component at a time.

`Minion.MaxHealth`/`Player.MaxHealth` added first as pure foundation (no reader yet, compile-verify only) — needed because "heal" is meaningless without a ceiling. `CardEffect.Execute` gained a `Player caster` parameter, threaded through from `PlayerHand.PlayCard`'s existing `CorePlayer`, updating all four pre-existing effect subclasses; regression-confirmed via Fireball/Frostbolt/Blizzard.

`GrowthEffect` (+3/+3, `TestCard_VerdantGrowth`, 3 mana) and the new `TargetRequirement.AnyMinion` (minion only, either side, no face) were fully playtest-confirmed: friendly minion, enemy minion, face-drop rejection, and stat persistence across turns all correct.

`HealEffect` (heal 6 clamped at `MaxHealth`, `TestCard_RebirthsTouch`, 3 mana) and `TargetRequirement.Friendly` (friendly minion or caster's own face) were built, with the correctness-critical piece specifically verified: `AIController` bypasses `CardDragResolver` entirely (constructs `Target`s directly, calls `PlayerHand.PlayCard`), so a UI-only "never heal the opponent" check would be silently bypassable — the actual enforcement lives in `HealEffect.Execute` itself (`target.TargetPlayer != null && target.TargetPlayer != caster` → no-op), the one chokepoint both the human-drag and AI paths share. Verified this session via a temporary test harness: `AIController`'s `Friendly` branch was forced to `new Target(opponent)` (simulating an AI targeting bug), a normal AI turn was run with manual control off, and the guard fired correctly (`HealEffect: target is the opponent's face — effect skipped.`) with the opponent's health confirmed unchanged before/after — then the harness was reverted, diff-confirmed clean, and recompiled (independently reconfirmed clean by the 2026-09-05 audit — no trace of the harness remains). See **Constraint 26** for why this enforcement placement is a durable rule, not a one-off choice.

At the end of this session: `HealEffect`'s remaining real-implementation playtest cases (heal a damaged friendly minion clamped at `MaxHealth`, heal own face, human-attempted enemy-face-drop rejection via the UI `Friendly` gate) were still pending — closed out the following session (see `PROJECT_STATUS.md` Verification Status). `CreateNatureBurst` (step 5) and the final regression pass (step 6) had not been started yet either; those closed out over the sessions immediately following, ending with all four schools (Fire, Arcane, Frost, Nature) fully complete across game logic, cards, and VFX, and a 2026-09-05 code-vs-doc audit (see Next Steps 18 and Verification Status in `PROJECT_STATUS.md` for the final state).

### Code refactor audit close-out (2026-09-06) — relocated from the `Last updated` line

Superseded on the `Last updated` line by the board visual overhaul the following day, and moved here per this section's own convention. Preserved verbatim:

> Last updated: 2026-09-06 (**Code refactor audit — CLOSED OUT. All five (b)-rated findings fixed, compiled clean, and playtested where playtesting was needed.** (1) `HealEffect.Execute`'s Constraint 26 guard now covers minion ownership, not just the opponent's face — closes the one gap the audit found in that pattern. Compile-verified (not separately re-playtested; the guard's mechanism was already playtest-proven for the face half, see Constraint 26). (2) `AIController.TakeTurn()` split into `SelectEffectTarget`/`AttackPhase`/`SelectAttackTarget`, pure extraction, behavior-identical (compile-verified before the next change landed). (3) `SelectEffectTarget`'s `Any` branch now prefers an enemy minion it can kill outright over defaulting to face — new AI behavior, **playtest-confirmed this session**: staged a 1-health Murloc plus Frostbolt as Player Two's only hand card (temporary `DEBUG_GiveFrostboltToPlayerTwo` harness, now reverted), and the AI correctly cast Frostbolt on the Murloc instead of face. (4) `Player`'s constructor now ties `Health`/`MaxHealth` together (`startingHealth = 30` default), mirroring `Minion`. (5) `Target.GainMana` now clamps at `TurnManager.MaxManaCap` (made `public` for this), closing the old "Coin can exceed 10 mana" Known Issue. All six assemblies build clean. This line summarizes only the latest change going forward; accumulated history belongs in HISTORY, not here.)

### `CardInstance` — the root fix for `CardData` reference identity (2026-09-06)

Two "copies" of a card were always the same `CardData` `ScriptableObject` reference (`BuildDeck` adds it `copiesPerCard` times), which kept producing scoped bugs anywhere code needed to tell two copies apart — `Hand.Contains`/`Remove` were blind to it. This had already surfaced twice before as separately-patched symptoms, never the root cause: session 31's spell-targeting pending-selection state (fixed by tracking hand-index instead, the old Constraint 17, removed with the click flow it served) and the `MulliganController` selection bug (fixed by switching to `HashSet<CardView>`, see the mulligan `CardView`-instance fix entry above).

**The root fix**: `CardInstance` (`Scripts/Cards/CardInstance.cs`), a plain C# wrapper (`public CardData Data`) with no `Equals`/`GetHashCode` override, so two instances wrapping the same duplicate `CardData` are distinct under default reference equality. `PlayerHand.Hand`/`.Deck` became `List<CardInstance>`, with the wrap happening exactly once, at `PlayerHand`'s constructor and `AddCardToHand` — every downstream consumer (`HandDisplay`, `CardView`, `CardDragResolver`, `MulliganController`, `AIController`) now reads card data through `.Data`. `EffectTester` needed zero changes, since `cardPool`/`coinCard`/`BuildDeck` stay `CardData` outside that boundary. Chosen over two alternatives: index-based tracking (the exact mechanism just removed, fragile under `Remove`/`Shuffle`/refresh) and cloning the `CardData` asset per copy (turns shared, authored data into throwaway `Object`s needing explicit `Destroy` lifecycle — fights the precedent `Minion` already set of wrapping shared stats in a plain class rather than cloning the asset). The `MulliganController` `HashSet<CardView>` workaround was removed as part of this fix, since `CardInstance` gives duplicates real identity directly — no further need for the `CardView`-as-identity-proxy indirection.

**Playtest-confirmed, all four planned cases**: two copies of the same card (Arcane Bolt) mulliganed together, both replaced, neither reappeared; drag-and-play with duplicates, one played, the other stayed in hand and remained playable; a full AI turn with duplicates in hand, completing cleanly via the AI-bypass path; a full human-vs-AI match smoke test, rendering/mana/effects all correct throughout. Preceded by a compile-time mechanism proof (a temporary `[MECH-PROOF]` log in `PlayerHand.MulliganCards` showing distinct instance hashes for duplicate copies, since removed) and a staged compile-verify propagation through `HandDisplay` → `CardView` → `CardDragResolver` → `MulliganController` → `AIController`. Full mechanism detail is kept in `PROJECT_STATUS.md`'s Known Issues section, since it documents an architecture decision still worth reading in full rather than pure session narrative.

### Restart / new-game feature (2026-09-06)

`EffectTester.BeginNewGame()` plus a new `playAgainButton` fully rebuild the model — `Player`, `Board`, `PlayerHand`, all four controllers, a fresh `GameManager` — on every restart. Built and playtest-confirmed across four build-plan steps.

**Step 4 (first restart cycle) found and fixed five distinct stale-persistent-display bugs, all sharing one root cause** (now Constraint 27: persistent `MonoBehaviour` display components never self-clear on construction, because a restart never reconstructs them): (1) leftover board minions from the finished game visible on the restart's mulligan screen — fixed via `RefreshBoardDisplay()` in `BeginNewGame()` before `ShowMulliganUI()`; (2) stale HP/mana text on both faces — fixed via `RefreshFaceDisplay()` at the same spot; (3) `Hero Power`/`End Turn` buttons visible and clickable-looking during mulligan — confirmed via code+scene audit to be a **pre-existing** gap present since game 1, not a restart regression, but fixed anyway per explicit request (hidden in `BeginNewGame()`, shown again in `OnMulliganComplete()`); (4) mulligan cards rendering squashed/overlapping within their own row — fixed via `LayoutRebuilder.ForceRebuildLayoutImmediate` on `mulliganPanel` right after populating it in `ShowMulliganUI()`, since reactivating the panel and populating it in the same call doesn't get the automatic layout timing a fresh scene load did; (5) a stray leftover card floating near the top of the screen plus extra overlapping card shapes behind the mulligan row — traced via exact scene `RectTransform` coordinates to leftover `CardView`s under `OpponentHandPanel`/`HandPanel` (never cleared since the previous game's final `AfterGameAction()` render), fixed via `handDisplay.RenderHand(null)`/`opponentHandDisplay.RenderHand(null)` in `BeginNewGame()`. Final confirmed state: after mulligan confirms, turn number and mana are correct for turn 1, both action buttons visible and functional — the full win → Play Again → mulligan → fresh game cycle works cleanly end to end.

**Step 5 (draw-game handling)**: `GameManager.CheckWinCondition` evaluates `p1Dead`/`p2Dead` independently before any branching, so a simultaneous double-KO takes a dedicated draw path (`GameOver = true`, `winner` stays `null`, "Draw!" shown) instead of the old first-checked-always-wins bias that would have awarded Player Two. Staged via a temporary `EffectTester.DEBUG_ForceSimultaneousKO()` `[ContextMenu]` harness (forced both players' `Health` to 0, invoked `gameManager.AfterGameAction()` — the same chokepoint every real lethal action routes through, Constraint 6) — the same throwaway-harness pattern used for `HealEffect`'s caster guard and the AI's Frostbolt-lethal test. Confirmed: draw correctly reported, not a Player Two win; End Turn and Hero Power both correctly non-functional under `GameOver`, matching a normal win's full input lockout; `playAgainButton` restarted cleanly from the draw state. Harness fully reverted and confirmed removed via a clean build and a repo-wide grep for the method name.

**Step 6 (three-games-in-a-row listener-stacking check)**: ran four full restart cycles watching the console for duplicate per-action log lines (the tell for a stacked listener) — clean through all four. `playAgainButton`/`endTurnButton`/`heroPowerButton`/`confirmMulliganButton` are wired exactly once, in `Start()`, as trampoline lambdas/method-groups that close over the current controller fields **by reference**, not by captured value — `BeginNewGame()` reconstructs `gameManager`/`mulliganController` fresh each restart, but a restart only changes what the trampoline delegates to, so stacking a second listener is structurally impossible here, not just avoided in practice.

**Step 7 (restart during an in-flight spell-kill animation)**: staged via slowed `SpellAnimationSequencer` durations plus manual control mode, casting a lethal spell and clicking `playAgainButton` mid-travel. Confirmed reachable on every exactly-lethal kill (`CheckWinCondition` runs synchronously well before the travel coroutine finishes) and already safely handled with no code change needed: `TravelAndReactRoutine` closes over no reference to any per-game controller, only a `Vector3`/`Transform`/its own held view, so there's no dangling delegate into torn-down state, and `BoardDisplay.RenderBoard`'s held-child skip logic (Constraint 22) generalizes for free since it only checks `IsHeld`, not which game triggered the render. One accepted cosmetic consequence: a killed minion's view (or a stray face flash) can visibly linger over the new game's mulligan screen for up to ~1s before self-cleaning via the coroutine's own `EndHold()`/`Destroy()` — not worth a `StopAllCoroutines()` fix for a ~1s visual-only artifact.

---

## Board visual overhaul — phase 1, the fanning hand, opponent hand face-down step 1, and opponent hand fanning step A (2026-09-07)

Three commits, three playtest checkpoints, one feature: making the board *look* like Hearthstone. No game logic changed in any of it. The whole thing was planned up front as a single investigation before any code was written, specifically because the fanning hand touches drag-to-play and mulligan — the two things most at risk — and the plan deliberately ordered the work so the riskiest thing could be proven before anything was layered on top of it. See `PROJECT_STATUS.md` Next Steps 19 for current state, Constraints 28 and 29 for the durable rules, and Verification Status for the three playtest gates.

### Phase 1 — layout (commit `f5c8701`)

Scene-only, no script edits. `HandPanel`/`OpponentHandPanel` repositioned to hang off the bottom/top screen edges with `Raycast Target` disabled on both, and both `FaceView` portraits recentred top/bottom with their avatars centred. Two things fell out of this beyond the visual change.

First, disabling `Raycast Target` on the hand panels is what lets a drop pass *through* the hand to the board beneath — the panels had full-width transparent `Image`s acting as invisible blockers. Worth noting the asymmetry with the boards: `BoardDisplay.EnsureRaycastCatcher` deliberately *adds* exactly such an `Image` to `boardPanel`/`opponentBoardPanel` (Constraint 18), because empty board space needs to be hittable. Same component, opposite requirement, for two panels that sit on top of each other — the hand needs to be transparent to drops, the board needs to catch them.

Second, recentring the portraits gave `OpponentAvatarImage` point anchors, which fixed the long-standing stretch-anchor exposure (old Next Steps 10 and its Known Issue) as a side effect rather than as a targeted fix. Both avatars are now point-anchored, so the `FaceView` idle-animation base-scale capture no longer depends on a resolved parent rect for either of them — the exposure is gone at the root, not merely unreachable as it was before.

The commit also carried an unrelated one-line correction: `SpellAnimationSequencer.travelDuration` had a leftover debug value of `3` (a deliberate slow-down from an earlier spell-animation playtest) sitting uncommitted in the scene; the correct value is `0.35`. Caught during the pre-commit diff review rather than committed blind, and called out explicitly in the commit body instead of being folded into the layout message — the diff contained something the commit message didn't describe, which is exactly the case where saying so is cheaper than someone finding it later.

### The investigation that preceded the fanning work

The fanning hand was investigated in full before a line was written, because it replaces `HandPanel`'s `HorizontalLayoutGroup` and therefore touches how every hand card is positioned — with drag-to-play and mulligan both downstream of that. Several of the findings are now Constraints 28 and 29; three more are worth recording because they turned out to be **non**-problems, and knowing that is what allowed the work to proceed quickly:

- **Drop resolution never reads a card's transform.** `CardDragResolver.ResolveCardDrag` works entirely off `EventSystem.current.RaycastAll` at the *pointer* position and classifies hits by component type and transform ancestry. Rotating and overlapping the cards cannot affect it. The only transform read in the whole path is a `Vector3` world-position snapshot for the spell travel animation's start point, which stays correct for a rotated card.
- **Rotated cards hit-test correctly.** `RectTransformUtility.RectangleContainsScreenPoint` works off world corners, so a Z-rotated card's hit region is the rotated rectangle. The related hazard is `ignoreReversedGraphics` (on, by default, on the `GraphicRaycaster`): pure Z rotation keeps the graphic's normal facing the camera, but an X/Y rotation or a negative scale would flip it and silently drop the card from raycast results — which is why `HandFanLayout` is Z-only and never writes a negative scale.
- **A drag is latched at press.** `pointerDrag` is set at pointer-down and every subsequent `OnDrag`/`OnEndDrag` goes to that object regardless of what moves underneath. Cards reflowing, neighbours spreading, sibling order changing — none of it can hand a drag to a different card mid-gesture. Drag is structurally safe against relayout.

Also checked and confirmed: **mulligan is fully isolated**. `MulliganPanel` is a separate GameObject with its own `HorizontalLayoutGroup`, and `MulliganController` never instantiates into `handPanel` — the two only share screen *position*, which is why `BeginNewGame` blanks the hand with `RenderHand(null)` during mulligan. So fanning `HandPanel` could not affect the mulligan layout. The one real coupling is the **shared `CardView` prefab**, which is what made `CardHoverFan`'s self-disable guard a requirement rather than a nicety.

### Fanning step 1 — static arc (commit `f17a79f`)

`HandFanLayout` (new) on `HandPanel`, `HorizontalLayoutGroup` disabled, `RenderHand` collecting views into an explicit list, and the drag-ghost rotation/scale reset in `CardView.OnBeginDrag`.

The ghost reset is the piece worth remembering, because it was a *predicted* break rather than a discovered one: `Instantiate(original, parent)` keeps the source's local rotation and scale relative to the new parent, so the moment the cards acquired an arc angle the ghost would have been dragged around tilted. It was invisible before the fan existed only because rotation had always been identity. Finding it during planning rather than during the playtest is the concrete payoff of having investigated the drag path in full first.

The explicit `List<CardView>` (rather than letting the layout walk `handPanel`'s children) exists because `Destroy()` is deferred to end-of-frame: partway through `RenderHand` the panel holds both the outgoing pending-destroy cards and the new ones, so a child-walking layout would fan the wrong count for a frame. It also gave the layout an index channel independent of sibling index, which is what step 2's draw-order handling then depended on (Constraint 28).

**The full drag-to-play gate was run at this step, deliberately before any hover behaviour existed** — that split was the entire point of the step ordering. If drag had broken, the cause could only have been the arc itself.

### Fanning step 2 — hover-lift (commit `5cef62d`)

`CardHoverFan` (new) on the `CardView` prefab: a pure reporter that forwards pointer enter/exit and drag begin/end to the parent `HandFanLayout` and holds no layout maths of its own. The hovered card lifts, straightens to upright, scales up, and rises to last sibling for draw order.

**The self-disable guard is the load-bearing part of this component.** `OnEnable` looks for a `HandFanLayout` on a parent and sets `enabled = false` if there isn't one, which makes it a complete no-op rather than a guarded one (`ExecuteEvents` skips components failing `isActiveAndEnabled`). It covers two callers of the same shared prefab that must not gain hover behaviour: mulligan cards, instantiated into `MulliganPanel`, and the drag ghost, which `CardView` clones into the root `Canvas`. Without it, mulligan cards would have started lifting on hover.

One pre-existing latent conflict was resolved rather than worked around: the prefab `Button`'s `ColorTint` transition wrote the same `cardBackground.color` that `UpdateMulliganVisual()` sets directly for mulligan selection. It had always been there and had always been invisible; hover work would have made it visible. `Transition` set to `None`, and the mulligan toggle's greying was explicitly re-confirmed in the same playtest.

Two implementation choices worth carrying forward. Targets are **recomputed every frame in `Update` rather than cached**, so a hover change simply redirects the running lerp instead of needing an explicit recompute call — that is what makes rapid pointer sweeps interruption-safe, and it was confirmed under a deliberate fast-sweep test. And `ApplyLayout` **snaps** rather than eases, because a rebuild's cards are new objects still sitting at the prefab origin; easing there would have animated the entire hand in from the centre on every draw and every card played.

An anticipated failure mode that did **not** materialise, recorded because step 3 will meet it again: lifting the hovered card can move it out from under the pointer, producing an exit → return → enter oscillation. At `liftHeight` 60 against `hoverScale` 1.15 the card's bottom edge nets ~43px upward, so the risk was real enough to test for explicitly — and it did not appear. Step 3's neighbour-spread reintroduces the same failure mode on the horizontal axis, which is where the exit hysteresis deferred from step 2 is expected to earn its place.

A separate false alarm worth recording: an apparent vertical-stacking of the hand was investigated and turned out to be a Play-mode-editing artifact — a fresh untouched session renders a single clean fan. Worth knowing that this project's live-Editor workflow can produce layout artifacts that look like real bugs.

### Fanning step 3 — neighbour-spread, and the fanning hand's completion

`HandFanLayout` gained the last piece: hovering a card now pushes the cards near it sideways to open a gap, using a distance-based falloff (`spreadAmount`/`spreadRange`) that zeroes out beyond the configured range so distant cards keep their plain arc slot. This closes the fanning hand entirely — steps 1 (static arc), 2 (hover-lift), and 3 (neighbour-spread) are all playtest-confirmed.

**The edge-safety question turned out to already be answered by an existing constraint.** The worry going in was that spread might push outer cards off-screen at large hand sizes (7–10 cards). But `spread` (the arc's total width) is `Mathf.Min(maxTotalWidth, n*perCardStep)` — already capped independent of `n` — so the maximum possible offset with spread added, `spread/2 + spreadAmount`, is a *fixed* bound regardless of hand size, not something that grows and needs scaling down as hand count rises. A clamp to that bound was added as an explicit safety net, but the real answer is that the existing `maxTotalWidth` cap already made the failure mode structurally impossible. Playtest at 7–10 cards confirmed no off-screen pushes.

**The oscillation risk flagged at the end of step 2 materialised in exactly the predicted shape, on the predicted axis.** Step 2's lift never produced the exit → return → enter loop on the vertical axis; spread reintroduces the same shape on the horizontal one, because a neighbour sliding sideways can move out from under a pointer that never moved, firing a genuine `OnPointerExit` for the *hovered* card. Left alone, that exit would clear hover, which moves the neighbour back, which re-enters the pointer, which re-triggers the spread — a loop driven entirely by the layout's own motion. The fix (now **Constraint 30**) is exit hysteresis against the hovered card's *live* rect: `ClearHovered` takes the `PointerEventData`, converts the pointer position into the hovered card's current `RectTransform` local space (already reflecting whatever lift/scale/spread `Update` applied this frame), and only actually clears hover once the pointer is outside that rect padded by a margin (`exitHysteresisPadding`, 24 units). An exit that lands inside the padded rect is treated as noise from the layout's own motion, not a real departure. Playtest at a slow hover directly on the boundary between two adjacent cards confirmed no oscillation.

**`RestoreSiblingOrder()` was made lazy, pre-emptively rather than reactively.** Step 2 called it on every hover exit; step 3's neighbour movement was expected to make exits fire more often during a sweep, which could have turned an occasional draw-order pop into a constant one. Rather than wait to see if it was actually a problem, the exit path now just sets a pending flag and a short timer (`restoreSiblingOrderDelay`, 0.12s) that `Update` checks — the restore fires once nothing has been hovered for that long, and a new hover before then cancels it. `SetDragActive(true)` still restores immediately, since a drag starting is a discrete event rather than something a sweep produces repeatedly.

Full gate playtest-confirmed: smooth spread-open/settle-closed on a sweep; no off-screen cards at 7–10 cards; no oscillation at the adjacent-card boundary; dragging from a hovered/spread card still resolves the play; playing a card while neighbours are spread settles the hand cleanly to the new count; mulligan and the opponent hand both unaffected, as with steps 1 and 2.

### Opponent hand face-down, step 1 — logic and wiring (2026-09-07)

A planning pass preceded this one, deliberately, because of a real design trap: `OpponentHandPanel`/`opponentHandDisplay` looks like "the opponent's hand" but is actually dual-purpose — the AI's genuinely-hidden hand when `manualControlMode` is off, and a fully human-playable hand (draggable, via `CardDragResolver.CanPlayerTwoDrag`) when Craig is manually driving Player Two. Concealing it unconditionally would have silently broken manual-control testing of Player Two, a capability already relied on throughout this project's playtest history.

Two design options were weighed before building: a face-down *mode* on the shared `CardView` prefab, or a separate lightweight back prefab. The separate-prefab route was rejected on a concrete, codebase-specific precedent: this project already had a real bug (Constraint 14) from two structurally-parallel view prefabs (`MinionView`/`CardView`) drifting out of size sync. A second back prefab would reintroduce exactly that failure mode, needing its `RectTransform`/`LayoutElement` manually kept identical to `CardView`'s forever. A face-down mode on the same `CardView` instance can't drift, since there's no second source of truth.

**Built**: `CardView.SetCard` gained a `faceDown` bool (default `false`), which — when true — skips `WriteCardText()` and calls a new `ShowFaceDown()` instead: hides `nameText`/`costText`/`statsText`/`artworkImage` and swaps `cardBackground` to a flat placeholder color (`faceDownColor`). Drag wiring was deliberately left untouched — `canDrag` already governs whether a drag can start at all, independent of what's drawn. `HandDisplay.RenderHand` gained a matching `Func<bool> faceDown` parameter, following the exact same predicate-injection pattern already used for `canDrag`, evaluated once per render (a hand is all-concealed or all-revealed together, never a per-card mix) and passed straight through to every `SetCard` call. Wired **only** at `EffectTester`'s opponent call site as `() => !manualControlMode`, mirroring `CanPlayerTwoDrag`'s own check — the player's own `handDisplay.RenderHand` call never passes it, so that hand is structurally unaffected regardless of what the opponent panel does. This dual-purpose-panel trap is now **Constraint 31**.

One accepted, deliberately-not-fixed gap: `manualControlMode` is a bare Inspector bool with no `Update()` poll behind it (matching `BoardDisplay`'s pre-existing `showAttackEligibility: ... && manualControlMode`, which has the identical lag), so toggling it doesn't instantly re-render the hand — the face state only updates on the next natural `RefreshHandDisplay()` call. Judged a fine one-refresh delay for a debug affordance rather than worth new per-frame polling code.

**Playtest-confirmed, full gate**: opponent hand shows the correct count of backs when AI-controlled; toggling `manualControlMode` on reveals the real cards on the next refresh and Player Two's hand is playable exactly as before (Goblin dragged and played successfully under manual control); the player's own hand — faces, fan, hover, drag — completely unaffected; mulligan cards stay face-up and toggleable (confirmed explicitly despite sharing the same prefab, since `SetCardForMulligan` is a fully separate method that never passes `faceDown`); backs sit correctly in `OpponentHandPanel`'s flat `HorizontalLayoutGroup` row, same size as face cards since it's the same prefab. **Step 2 (a real back design — border/motif, not just a flat color) is deliberately deferred** — this step was logic and wiring only.

### Opponent hand fanning, step A — mirrored static fan (2026-09-07)

A second planning pass preceded this one, since it touches the fanning system directly and adds a runtime-mode twist: the opponent hand should switch between a static fan of backs (AI-controlled) and a fully interactive fan (Craig piloting Player Two under `manualControlMode`) — the same dual-purpose-panel shape as Constraint 31, now applied to the fan itself rather than just face visibility.

**The mirroring math turned out to be a single sign flip, not a parallel formula.** `ApplyToCard`'s y-parabola (`-arcDrop * (offset*2)²`) and tilt (`-offset*2*maxTiltDegrees`) both already encode "hangs down, centre highest, edges dip low, tilted outward" purely through the sign of `offset` — there was no existing dependency on which panel it's running against. A true vertical mirror needed both flipped together, not just y: a reflection across a horizontal axis inverts rotation sense as well as position, so flipping only y would have produced a fan curving the wrong way relative to its own tilt. The fix multiplies the already-fully-computed `y` and `angle` (lift included, since it's folded into `y` before the flip) by a single `sign` derived from a new `invertVertical` bool — `x` is untouched, since horizontal card ordering never differs between the two panels.

**The static-vs-interactive switch needed no new "static mode" code at all**, because it already existed by omission: `Update()`'s `hoveredIndex` is `-1` whenever `hoveredView` is `null`, and that code path *is* the plain, unlifted, unspread arc. Gating `SetHovered`/`ClearHovered`/`SetDragActive` behind a new `interactionEnabled` bool (early-return when `false`) is sufficient to guarantee `hoveredView` can never be set, which is sufficient to guarantee the static path runs forever. `CardHoverFan` needed zero changes — it still just forwards events to `HandFanLayout`, which now sometimes chooses not to act on them.

**Built**: `HandFanLayout.ApplyLayout(List<CardView>, bool interactive = true)` stores the flag into `interactionEnabled`; `HandDisplay.RenderHand` gained a matching `Func<bool> fanInteractive = null` parameter (same predicate-injection pattern as `faceDown`, evaluated once per render, `null` meaning "always interactive" so the player's call site is unaffected). `OpponentHandPanel` got its own `HandFanLayout` component instance (`HorizontalLayoutGroup` disabled, not deleted — Constraint 29) with `invertVertical = true` and the same arc/tilt magnitude as `HandPanel`'s instance, since the sign flip handles direction and there was no reason yet to expect the opponent needs different depth. `EffectTester`'s opponent call site wires `fanInteractive` to a hardcoded `() => false` for this step — deliberately not yet `manualControlMode`, which is step B.

One design note carried forward rather than resolved: `faceDown` (`() => !manualControlMode`) and `fanInteractive` (eventually `() => manualControlMode`) are two independent wirings of the same underlying flag, not one shared source. Low risk today since both are live reads of the same field at the same call site, but flagged in `HandDisplay.cs`'s own doc comment as a "keep both in sync" note, the same shape of risk `Board.GetTauntMinions`'s two call sites already document under Constraint 2.

**Playtest-confirmed**: opponent hand renders as a static mirrored fan — arcs upward toward the board, centre card lowest, outer cards rising and tilted outward the opposite way from the player's downward fan, correct card count, confirmed visually side-by-side with the player's hand as a clean vertical mirror. Sweeping the pointer across it produces zero response (no lift, no spread, no draw-order change). Player's own hand — faces, fan, hover, spread, drag — and mulligan both fully unaffected.

### Opponent hand fanning, step B — interactive under `manualControlMode`, and completion (2026-09-09)

The step deferred at the end of step A: flipping `fanInteractive` from its hardcoded `() => false` to `() => manualControlMode`, the logical complement of the existing `faceDown: () => !manualControlMode` at the same call site. No other code changed — `HandFanLayout`'s `interactionEnabled` gate (built in step A) and `CardHoverFan`'s event forwarding already did all the work; this was a one-line wiring change in `EffectTester.RefreshHandDisplay` plus a comment.

The comment records the risk flagged and deliberately left unresolved at the end of step A: `faceDown` and `fanInteractive` are two independent predicates, both reading the same `manualControlMode` field but wired as separate lambdas rather than one shared source. Nothing was done to unify them — same shape of duplication as `Board.GetTauntMinions`'s two call sites (Constraint 2) — but the call site now says so explicitly, so a future edit to one predicate is prompted to check the other rather than relying on someone noticing the parallel structure.

**Playtest-confirmed, full gate**: manual control off renders the opponent hand as the static mirrored fan of face-down backs from step A, with no hover response. Toggling `manualControlMode` on and triggering the next refresh (the same accepted one-refresh lag as step 1's face reveal, Board visual overhaul phase 1) reveals the real card faces and simultaneously makes the fan fully interactive — hovering a card lifts it, straightens it to upright, scales it up, and spreads its neighbours, mirrored correctly for the top edge exactly as designed in step A's sign-flip. Dragging and playing a card from the revealed, interactive opponent hand resolves end-to-end: the drag ghost renders upright regardless of the source card's arc tilt (the same ghost-reset mechanism from fanning step 1, confirmed to hold for the mirrored panel too), the play resolves, and the hand re-fans cleanly at the new count. Toggling `manualControlMode` back off and refreshing reverts the hand to static face-down backs with hover response gone again. The player's own hand and mulligan were unaffected throughout, as in every prior step.

This closes the opponent-hand fanning feature (steps A and B) and, together with fanning steps 1–3, the fanning-hand line of work in `PROJECT_STATUS.md` Next Steps 19 in full — only step 2 of opponent-hand face-down (a real card-back design) and board-overhaul phases 2–4 remain open in that item.

### Opponent hand face-down, step 2 — real `CardBack.png` sprite, and two regressions found and fixed along the way (2026-09-09)

The last deferred piece of opponent-hand face-down: replacing `ShowFaceDown()`'s flat placeholder color with a real card-back sprite (`Assets/_Project/Art/cardbacks/CardBack.png`, imported as `Sprite (2D and UI)`). The intended change was small — a new `[SerializeField] private Sprite cardBackSprite` field, `ShowFaceDown()` setting `cardBackground.sprite = cardBackSprite` and `.color = Color.white` — but it exposed two separate, unrelated latent issues in `cardBackground`'s face-up state that had never mattered before because the pre-existing face-up code always overwrote `.color` unconditionally and never touched `.sprite` at all.

**Regression 1 — blank white face-up cards.** The first pass also made the face-up branch of `SetCard` explicitly reset `cardBackground.sprite = null`, reasoning that a shared `Image` needed an explicit guarantee against keeping a stale back sprite. This was wrong: `cardBackground`'s sprite was never null pre-feature — the prefab has always had Unity's default UI `Background` sprite assigned there, tinted by color rather than left spriteless, and code had simply never touched it. Nulling it blanked every face-up card (player's hand, confirmed immediately after Keep Hand on a fresh game). **Fix**: a new `Awake()` caches `cardBackground.sprite` into `originalCardBackgroundSprite` before any `ShowFaceDown()` call can run (every `CardView` is a fresh `Instantiate` per `HandDisplay.RenderHand` refresh — see that method's destroy/recreate pattern — so this is a clean per-instance capture, not stale pooled state), and the face-up path restores that cached sprite instead of nulling it.

**Regression 2 — washed-out, faded face-up cards.** The natural next step was to cache and restore `cardBackground`'s original *color* the same way, on the reasoning that "restore everything to its cached original" is the general-purpose-correct fix. This was also wrong, for a subtler reason: the prefab's `cardBackground` `Image.m_Color` is baked at `{r:1, g:1, b:1, a: 0.392}` — a translucent value that had been sitting in the asset, invisible, for as long as the pre-existing face-up code unconditionally set `.color = normalColor` (opaque) on every render. Restoring the literal cached value reintroduced that long-dormant transparency, producing player's-hand cards that looked faded with the board faintly visible through them. **Fix**: stopped caching color entirely — `Awake()` only caches the sprite — and the face-up path always sets `.color = normalColor` (opaque white), exactly matching the card's appearance before this feature existed. `ShowFaceDown()` is unaffected by either fix; it still sets sprite and color explicitly every time it runs, so it was never at risk from either regression.

The general lesson, worth carrying into any future "restore the original state" fix on a shared, long-lived `Image`/`Graphic`: a value baked into a prefab asset is not necessarily the value that was ever actually *rendered*, if some code path has unconditionally overwritten it on every use. Caching and restoring such a value can resurrect visual state nobody has seen in years. The correct fix here ended up being asymmetric — cache-and-restore for the sprite (genuinely needed, since face-down legitimately changes it and nothing else ever did), but recompute-to-a-known-good-constant for the color (never actually variable in practice, despite what the serialized asset said).

**Playtest-confirmed, full gate**: player's own hand renders fully opaque with the correct frame — no fade, no blank white — on a fresh game with manual control off. Opponent hand shows the real `CardBack` sprite, fully opaque, when AI-controlled. Toggling `manualControlMode` on and refreshing flips the opponent hand to fully opaque real faces, with neither of the two regressions and no stale back sprite. Toggling back off and refreshing reverts to fully opaque backs. Mulligan cards render normally throughout, unaffected.

This completes opponent-hand face-down (steps 1–2) and, together with opponent-hand fanning (steps A–B), the entire opponent-hand feature in `PROJECT_STATUS.md` Next Steps 19. Only board-overhaul phases 2–4 remain open in that item.

### Working note — the live Editor and who edits the scene

Every scene and prefab change in this block was made by Craig in the Inspector, not written to the `.unity`/`.prefab` files from the coding session, because the Unity Editor was open on the project throughout (`Temp/UnityLockfile` present). The Editor holds the open scene in memory and rewrites it on its next save, so disk-side edits from outside would be silently clobbered — and worse, a playtest could run against the unmodified in-memory scene while the disk looked correct. Splitting it as "Claude writes the scripts, Craig does the Inspector wiring" avoided that entirely, and the scripts were compile-verified with `dotnet build UI.csproj` in the meantime. Note the related `.csproj` gotcha from Constraint 13 recurred as expected: a brand-new script needs a temporary manual `<Compile Include>` entry before `dotnet build` sees it, until Unity regenerates the (gitignored) project file.

---

## Board visual overhaul — phase 3, mana crystals, steps 1–2, then full completion (2026-09-10)

Phase 3 of the board overhaul: replacing the plain-text mana readout with a Hearthstone-style crystal row. Same "Claude writes the scripts, Craig does the Inspector wiring" split as the rest of this overhaul (see the working note above) — `FaceView.cs` was authored here and compile-verified with `dotnet build UI.csproj`; the `ManaCrystal` prefab, its art import, and the scene wiring (row placement under `PlayerFaceDisplay`, the four field assignments on the player's `FaceView`) were done by Craig in the Editor.

**Step 1 — strip the mana substring.** `FaceView.SetPlayer`'s `healthText.text` assignment dropped its `\nMana: {CurrentMana}/{MaxMana}` half, leaving just `{PlayerName}: {Health} HP`. Mana display moves entirely to the new crystal row built in step 2; nothing else read `healthText`'s mana substring.

**Step 2 — the crystal row itself.** New `BuildManaCrystalRow()`, called at the end of `SetPlayer()`, destroys and rebuilds `manaCrystalRow`'s children every call (same destroy-and-recreate pattern as `HandDisplay`/`BoardDisplay` — necessary here because the crystal *count* changes as `MaxMana` grows each turn, not just which crystals are lit), instantiating a new `manaCrystalPrefab` per point of `MaxMana` and sprting each one full (`manaCrystalFullSprite`) or empty (`manaCrystalEmptySprite`) by index against `CurrentMana`. Four new `[SerializeField]` fields carry the row transform, prefab, and two sprites.

**Player-only gating, deliberately by omission.** All four new fields are left unassigned on the opponent's `FaceView` Inspector instance; `BuildManaCrystalRow()` no-ops if `manaCrystalRow` or `manaCrystalPrefab` is null. This is the same presence-of-an-Inspector-wire pattern `HandDisplay` already uses for `OpponentHandPanel` (Next Steps 19, opponent-hand work) — no code-level "is this the player" flag needed, the wiring itself is the gate.

**Playtest-confirmed**: fresh game shows the player's portrait with a crystal row in the bottom-right corner (Hearthstone placement, `ManaCrystalRow` parented under `PlayerFaceDisplay` so it rides `SetPlayer()`'s existing refresh) showing 1 full crystal on turn 1, matching `MaxMana`/`CurrentMana`; opponent's portrait shows no row at all; HP text, portrait idle animation, hand, drag-to-play, and mulligan all unaffected.

Step 3 (full mana behaviour) was left open at this point — see below for its completion in the same session.

---

### Step 3 — full mana behaviour, playtest-confirmed, and completion

What remained after steps 1–2 was verification, not new code: `BuildManaCrystalRow()` reflects `MaxMana`/`CurrentMana` correctly at whatever moment `SetPlayer()` last runs, but every behaviour that *changes* those values — spending mana to play a card, turn-end growth+refill (`TurnManager.StartTurnFor`), The Coin's `GainManaEffect`, and the existing 10-cap clamp (`Target.GainMana`, from the code-refactor audit) — needed confirming against the new visual rather than the old text readout. The underlying `Player`/`TurnManager` mana model was already correct and untouched by this phase; the only open question was whether every code path that changes `Player.CurrentMana`/`MaxMana` also triggers a `FaceView` refresh so the row picks it up.

Also fixed in passing: `FaceView.SetPlayer`'s guard-log warning for a missing `healthText` still said "player name, health and mana will not render" from before step 1 stripped mana out of that text — corrected to "player name and health" now that mana rendering lives entirely in the crystal row.

Separately, the scene received width/placement tuning since the step 1–2 commit: `ManaCrystalRow`'s `RectTransform` widened from `100` to `500` and repositioned (anchored bottom-right, `x: 1, y: 0`, anchored position `{603, -250}`) so a full 10-crystal row lays out cleanly at full width instead of overflowing or overlapping.

**Playtest-confirmed, full gate, live game at turn 45**: console showed "Player One played Boulderfist. Mana remaining: 5" with the player at Mana 10/10 (`MaxMana` fully grown) — the crystal row showed all 10 crystals, 5 full (blue) on the left and 5 empty (white/spent) on the right, exactly matching the log, confirming spending empties crystals left-to-right in real time. Across the turns leading up to that point the row was observed growing and refilling turn over turn, and never exceeded 10 crystals even as `MaxMana` growth continued past that point — the 10-cap holds visually as well as numerically. Opponent portrait showed no crystal row throughout (the four mana-crystal fields are left unassigned on its `FaceView` instance — Constraint: same presence-of-an-Inspector-wire gate `HandDisplay` uses for `OpponentHandPanel`). 0 console errors or warnings across the session.

This completes the mana-crystal work in full — text-strip, prefab, row, and behaviour — and with it, `PROJECT_STATUS.md` Next Steps 19 phase 3. Only phases 2 (health gem) and 4 (deck styling) remain open in the board visual overhaul.

---

## Board visual overhaul — phase 2, health gem, both portraits (2026-09-10)

Phase 2 of the board overhaul: replacing `FaceView`'s plain `"{PlayerName}: {Health} HP"` text with a Hearthstone-style health gem, red gem sprite with the HP number overlaid in white, on both portraits. Planned as code-first, scene-second — same "Claude writes the scripts, Craig does the Inspector wiring" split as the rest of this overhaul, deliberately ordered so the scene never briefly referenced a field the code had already removed.

**Symmetric vs. the mana crystals' player-only gate.** The mana crystal row (phase 3, just above) is gated by *omission* — its four fields are left unassigned on the opponent's `FaceView` instance, so `BuildManaCrystalRow()` no-ops there. The health gem is deliberately the opposite: both `PlayerFaceDisplay` and `OpponentFaceDisplay` get the same two new fields (`healthGemImage`, `healthNumberText`) wired identically, no gating, no code-level player/opponent branch. Worth stating explicitly since it's the same "presence of an Inspector wire" mechanism as the crystal row, just pointed the other way — assigned everywhere instead of assigned nowhere on one instance.

**`healthText` retired outright, not repurposed.** Rather than reuse the existing `240x60` `healthText` TMP block (sized and positioned for a name-plus-HP line, not a small centered number on a gem), the old field and its `SetPlayer()` branch were removed entirely and replaced with a fresh `healthNumberText` field, plus a new `healthGemImage` field for the static gem sprite (`Assets/_Project/Art/health/HealthGem.png`, imported as `Sprite (2D and UI)`). `player.PlayerName` is dropped from the display altogether — Hearthstone doesn't show it either, and the gem's number is now the entire HP readout. The old `healthText` GameObjects were deleted from both portraits in the scene, so there is no code path and no leftover object that could ever show the old string again.

**Placement, isolated from the idle sway.** `healthGemImage` and its child `healthNumberText` are siblings of `avatarImage` at the `FaceView` root — not nested inside `avatarImage` — because `Update()`'s idle breathe/sway only ever touches `avatarRect` directly (Constraint: same reasoning as the mana crystal row's placement). Anchored to each portrait's bottom-right corner (`anchorMin/Max = {1, 0}`), sized and offset so the gem sits half-on/half-off the 120×120 portrait's corner, matching Hearthstone's look.

**The raycast-target risk, flagged in planning and confirmed closed.** The gem visually overlaps the portrait's face-attack `Button` and its spell-targeting hit area. Both `healthGemImage` and `healthNumberText` have `Raycast Target` off, so clicks in that corner pass through to the portrait underneath instead of being swallowed by the gem. This was called out as the main risk before building, specifically because it would have been the kind of bug that's invisible until someone tries to attack or target exactly that corner of the screen.

**Playtest-confirmed, full gate, both portraits**: gem + number visible on both at the correct starting HP (30); number updates correctly on both damage and heal, both sides; the old `"PlayerName: X HP"` text is gone everywhere — no leftover GameObject, no leftover code path; a face-attack click and a spell-target click landed directly on the gem's corner both passed through to the portrait rather than being eaten by the gem, confirming `Raycast Target` off actually works as intended rather than just being set; portrait idle sway unaffected on both sides; player-only mana crystal row still renders correctly, untouched by this change; 0 console errors or warnings.

This completes phase 2 of the board overhaul. Combined with phase 1 (layout), the full fanning hand, opponent-hand fanning and face-down, and phase 3 (mana crystals), only phase 4's remainder — End Turn button styling and the deck/draw-pile visual — remains open in `PROJECT_STATUS.md` Next Steps 19.

---

## Board visual overhaul — phase 4 completion: the deck pile, and the overhaul closes out (2026-09-12)

The last open item in the board overhaul: a visible player deck, a Hearthstone-style pile of card-backs in the bottom-right that visibly shrinks as the deck depletes, with an exact remaining-count number. End Turn button styling (gold `EndTurnButton.png` sprite, dark readable text) had already closed phase 4's other half in the prior session; this closes phase 4 in full and, with it, the entire multi-session board overhaul that began as debug text and ends here as a genuinely Hearthstone-styled board.

**Planning pass first, code second.** Before writing anything, the two open questions that actually mattered were investigated directly: where the remaining-card count lives, and whether drawing a card already triggers the same refresh chain the mana crystals and health gem ride on. Both turned out to be simpler than expected — there is no dedicated `Deck` class, `PlayerHand.Deck` is just a `List<CardInstance>` and remaining count is `Deck.Count`; and every draw path (end-of-turn draws via `GameManager.OnEndTurnClicked` → `AfterGameAction` → `onRefreshAll`, the opening draw in `EffectTester.BeginNewGame()`, and mulligan redraws via `OnMulliganComplete`) already calls `RefreshFaceDisplay()`/`RefreshAll()` before this feature touched anything. So the deck pile needed **zero new refresh wiring** — it only needed to be added to the thing `SetPlayer()` already does on every one of those calls.

**Shrinking without one GameObject per card.** True 1:1 card-back stacking (one image per remaining card) was rejected outright at the planning stage — a 30+ card deck as individual GameObjects would be unwieldy for no visual benefit. The chosen approach: 5 fixed, static card-back `Image`s (`deckPileLayers`), each reusing the same `CardBack.png` sprite the opponent hand's face-down cards already use, stacked with a small Y-offset to fake pile thickness. `FaceView.UpdateDeckPile(int remaining)` toggles each layer's `SetActive` by a **ratio** threshold of a new `startingDeckSize` field — layer `i` (0-indexed) is visible while `remaining > startingDeckSize * i / layerCount` — rather than hardcoded card-count breakpoints, specifically so the same code works unmodified for any deck size, not just today's pool size, with no retrofit if the card pool ever changes. The count itself is exact and separate from the layer stepping: `deckCountText.text = remaining.ToString()`, reading `Deck.Count` directly with no rounding or ratio math applied to the number itself, only to which layers show.

**Threaded through the existing `SetPlayer()` hook, not a new component.** Consistent with how the mana crystal row and health gem were built, the deck pile lives as new fields directly on `FaceView` (`deckPileLayers`, `deckCountText`, `startingDeckSize`) rather than a separate `MonoBehaviour` — `UpdateDeckPile()` is called from inside `SetPlayer()`, which already runs on every relevant refresh. `SetPlayer` gained one new parameter, `int deckRemaining = 0`, and `EffectTester.RefreshFaceDisplay()` passes `playerOneHand.Deck.Count` into the player's `FaceView` call; the opponent's call site omits it (defaults to 0), which is harmless since the opponent's `FaceView` instance leaves `deckPileLayers`/`deckCountText` unassigned anyway. **Player-only via the same presence-of-an-Inspector-wire gate the mana crystal row already established** — `UpdateDeckPile` no-ops if either field is null, so leaving the opponent's fields unwired in the Inspector is the entire mechanism; no code-level player/opponent branch was needed, the third time this exact pattern has been reused in the overhaul (mana crystals, then this).

**No `RemainingCards` property added.** `PlayerHand.Deck.Count` was read directly at the one call site that needed it rather than adding an indirection property — nothing else in the codebase needs a named accessor for this value, and `Deck` is already public, so a wrapping property would have added a layer without removing a read.

**Playtest-confirmed, full gate**: the pile renders in the bottom-right on the player's side only, with no equivalent on the opponent's face; the count matches the console's "Deck remaining: N" log exactly at game start and after every draw; ending turns and drawing over many turns visibly stepped the pile down a card-back layer at each ratio threshold, confirmed by drawing a deck down toward empty rather than just checking the two endpoints; mulligan produced the correct post-mulligan count; at 0 cards remaining the pile showed no layers, the count read `0`, and fatigue triggered correctly with no console errors; `Raycast Target` off on all 5 layers and the count text was confirmed not to block the mana crystal row or the End Turn button underneath — the same click-passthrough risk flagged and closed for the health gem in phase 2, now closed here too. `FaceView.cs` and `EffectTester.cs` compile-verified via `dotnet build UI.csproj` before the Inspector wiring pass; no new art asset was needed, since the deck pile reuses `CardBack.png` (already committed for the opponent hand's face-down cards).

**This closes the board visual overhaul in full.** Phase 1 (layout), the fanning hand (steps 1–3), opponent-hand fanning (steps A–B) and face-down (steps 1–2), phase 2 (health gem), phase 3 (mana crystals), and phase 4 (End Turn button styling + this deck pile) are all playtest-confirmed with nothing left open in `PROJECT_STATUS.md` Next Steps 19 — a board that started as plain debug text is now presented in a genuinely Hearthstone-style layout end to end, with no game-logic change made anywhere across the entire overhaul.

## Post-overhaul audit — two latent bugs fixed (2026-09-23)

A read-only audit after the board overhaul (UI tidy, code audit, networking-prep mapping, STATUS accuracy) rated two findings "latent bug — fix now". Both fixed in one pass, compile-verified across all six assemblies, and playtest-confirmed. The audit's other findings (Frostbolt's damage classification, `GainManaEffect` trusting its `Target`, particle-renderer overlap, turn ownership at the chokepoint, the STATUS corrections) are deliberately separate, later steps.

### Bug 1 — the AI could spend a spell on a minion that was already dead

`AIController.TakeTurn` only calls `board.RemoveDeadMinions()` after its whole card loop, so a minion killed by an earlier spell that turn is still in `BoardMinions` with `CurrentHealth <= 0`. `FindLethalDamageTarget`'s check (`damageAmount >= enemyMinion.CurrentHealth`) is trivially true for a corpse — so e.g. Frostbolt on a 1-health Murloc, then Fireball on the same corpse, wasting 4 mana and the card. Reachable in normal play with any two damage spells and enough mana. `PlayerHand.PlayCard` also accepted a dead target without complaint, unlike `Combat.TryAttack`, which rejects one.

**Fixed in two layers.** (1) AI targeting: `FindLethalDamageTarget` skips `IsDead` minions, and the `AnyMinion`/`Friendly` branches of `SelectEffectTarget` use a new `FirstLivingMinion(Player)` helper instead of `BoardMinions[0]` (unreachable today — the AI's own spells can't kill its own minions — but the same bug shape). (2) The chokepoint: `PlayerHand.PlayCard` rejects an `effectTarget` whose `TargetMinion.IsDead`, logging `"... cannot play X - target Y is already dead."`, **before** any mana is spent or the card leaves the hand. **Why `PlayCard`**: it is the one place both the human-drag and AI paths pass through (a `CardDragResolver` check would miss the AI — the Constraint 26 lesson); `CardEffect.Execute` runs after the mana and card are already gone, and would need every effect to repeat the check; and `PlayCard` already holds the other validate-before-mutating checks (in hand, mana, board full), the same shape as `Combat.TryAttack`'s dead-attacker/dead-target guards.

**Playtest-confirmed** via a temporary `[ContextMenu]` harness on `EffectTester` (same throwaway pattern as `DEBUG_GiveFrostboltToPlayerTwo`; reverted before commit): staged a single 1/1 Murloc on Player One's board and exactly Frostbolt + Fireball in Player Two's hand with 6 mana — the AI Frostbolted the Murloc, then Fireballed Player One's face (30 → 27), with no "already dead" line (i.e. the AI fix alone handled it, the guard didn't have to). A second harness method called `PlayCard` directly with Fireball aimed at an unswept corpse: it returned `False`, with mana, hand count and the Fireball all unchanged — the guard confirmed independently of the AI fix.

### Bug 2 — a `TargetRequirement.None` card lost its effect for a human

`CardDragResolver.ResolveCardDrag` only built a `Target` for `Self`, so a `None` card passed null into `PlayCard`, which spent the card and mana and skipped the effect with only a warning. The AI built `Target(opponent)` for the same card — the two paths disagreed. Minion `onPlayEffect`s never got a target from a drag at all. Unreachable with today's pool (no `None` card has an effect, no minion has an `onPlayEffect`), but the pending Draw spell and Tier 2 battlecries would both hit it.

**Fixed with one shared default**: a static `CardTargeting` class in `CardData.cs` (next to the `TargetRequirement` enum; not its own file, since the `.csproj` files list scripts explicitly — Constraint 13). `RequiresChosenTarget(CardData)` is true for `Any`/`AnyMinion`/`Friendly`; `DefaultTarget(CardData, Player caster)` returns `new Target(caster)` otherwise, null for those three. `CardDragResolver` uses it for the `None`/`Self` branch and for minion drops; `AIController.SelectEffectTarget` returns it for anything that doesn't require a chosen target. **The default is the caster**: an effect that acts on someone else derives that from `caster` itself (`FreezeAllEffect` via `context.Board.GetOpponent(caster)`), and an effect that ignores its `Target` is unaffected either way. **Behaviour change**: the AI's `None` default moved from the opponent to the caster, matching the human path (no current card exercises it). `Self` behaviour is identical to before (it was already the caster on both paths).

**Open, noted for later**: (1) a battlecry needing a *chosen* target still gets null from a minion drop — the drop only picks the board, so targeted battlecries need their own design. (2) `SelectEffectTarget`'s final `else` (`return new Target(opponent)`) is now unreachable — tidy item.

**Playtest — what could and couldn't be tested**: the `None` path itself can't be exercised until a `None` card with an effect exists. A full regression pass confirmed nothing else moved: The Coin (piloted as Player Two) gave +1 mana; Blizzard froze the enemy board; damage spells hit minions and faces; Rebirth's Touch was rejected on an enemy; Verdant Growth worked on either side and was rejected on a face; minions played to the friendly board and were rejected on the enemy's; AI turns showed no "skipped effect" warnings.

## Opening rule change — Player One draws at the start of turn 1 (2026-09-23)

A game-rule change, committed separately from the audit bug fixes so it can be reverted on its own. Previously Player One was dealt 3 cards and never drew on turn 1; Hearthstone's first player draws at the start of turn 1 like every other turn.

**The flow before the change**: `EffectTester.BeginNewGame` deals 3 cards to Player One and 4 to Player Two, gives Player Two The Coin, runs the AI's mulligan (`aiController.PerformMulligan()`), then shows Player One's mulligan UI; confirming it calls `OnMulliganComplete`. Every per-turn draw happens in `GameManager.OnEndTurnClicked`, right after `turnManager.EndTurn()` (once for Player Two's turn, and again for Player One's after the AI's turn). Player Two's side already matched Hearthstone's counts (4 + The Coin + a first-turn draw = 6); only Player One's turn 1 had no draw, because there's no preceding `EndTurn` to hang it off.

**Where the draw went, and why there**: the cleanest-sounding home — a start-of-turn draw inside `TurnManager.StartTurnFor` — doesn't work: `TurnManager` is Core and can't reference `PlayerHand` (Cards), and `StartGame()` runs before the decks are built and before either mulligan. So `GameManager` gained `BeginFirstTurn()`: `DrawForCurrentPlayer()` → the same turn log line → `CheckWinCondition()` — the identical draw/log/win-check sequence `OnEndTurnClicked` uses, through the same `PlayerHand.DrawCard` path (hand-size burn, fatigue). `EffectTester.OnMulliganComplete` calls it in place of the turn log line it used to print, before `RefreshAll()` — so it runs after both mulligans (the drawn card can't be mulliganed), on every new game including Play Again, and on the unwired-mulligan-UI fallback path too. Draws for turns 2+ are untouched. **To revert**: swap the `gameManager.BeginFirstTurn()` call back for the log line quoted in the comment above it, and delete the method. `FaceView`'s deck-pile `startingDeckSize` is unaffected — `playerOneStartingDeckSize` is captured from `BuildDeck` before any draw and stays 38.

**Open, noted for networking**: Player Two gets The Coin *before* mulliganing, whereas Hearthstone gives it after. Harmless against the AI (its `manaCost >= 4` threshold never returns the 0-cost Coin, so the final counts match), but a human Player Two in networked play would see The Coin on their mulligan screen — needs moving after the mulligan then.

**Playtest-confirmed** (38-card decks): Player One had 4 cards and 34 in the deck at the start of turn 1, with the deck pile reading 34 and all 5 layers showing; Player Two had 6 cards (including The Coin) and 33 in the deck on its first turn; Player One had 5 and 33 on turn 2 (having played nothing on turn 1). The same numbers held after Play Again.

## Post-overhaul doc pass (2026-09-23)

Docs only, no code change. This closes the audit's "PROJECT_STATUS.md accuracy" area. Every item was re-checked against the source (and, for the hand panels and card assets, against the scene and asset YAML) before editing, since the code had moved on since the audit (two bug fixes and the turn-1 draw rule landed in between). Corrected: the `FaceView`/`EffectTester` rows (`SetPlayer`'s fourth parameter, `startingDeckSize` fed from `playerOneStartingDeckSize` — commit `06be71a` had never been documented); the `MulliganController` row, which described the confirm-button wiring backwards (the listener-stacking trap the restart feature fixed); the `HandDisplay` row (`fanInteractive` is `() => manualControlMode`); Constraints 8, 9, 12, 18, 22, 23 and 29, plus Next Steps 14 and 17 — notably Constraints 22/23 and Next Steps 17, whose advice to copy `MinionView`'s nested-`Canvas` draw-order channel for a future hand-card hold would have broken input on interactive cards (Constraint 28); the Card Pool's Nature VFX status and its "nothing relies on a default fallback" claim (the minion assets omit `targetRequirement`); `MulliganCards`' parameter type; the avatar-anchor Known Issue; the scene path; the Verification Status closed list; and the `EffectTester` line count (dropped rather than updated, since it goes stale).

The audit's networking-prep inventory (Area 3) was re-checked against the current `CardDragResolver`/`AIController`/`GameManager`/`EffectTester` and saved as `NETWORKING_PREP.md` at the repo root, with a pointer from STATUS's "How to use these files" section. It lives in its own file so STATUS doesn't grow.

## Single damage classification (`IDamageEffect`) and `GainManaEffect` uses the caster (2026-10-01)

Two small effect-layer fixes, compile-verified across the assemblies and playtest-confirmed. Neither adds a feature.

**`IDamageEffect`.** The human path never treated Frostbolt as a damage spell. `CardDragResolver.TriggerSpellAnimation` set `isDamage` from `onPlayEffect is DealDamageEffect`, and `FrostDamageEffect` is not a `DealDamageEffect`, so a human-cast Frostbolt got neither the impact flash nor — more visibly — the lethal-hit view hold: a killed minion vanished instantly instead of waiting for the projectile. Meanwhile `AIController.FindLethalDamageTarget` had its own list (`is DealDamageEffect … else if is FrostDamageEffect`), so the AI recognised Frostbolt as damage and the human path did not. Two hand-maintained type lists, one already out of step.

The fix is one classification: `IDamageEffect { int DamageAmount { get; } }`, declared in `CardEffect.cs` at namespace level (not nested in the class), implemented by `DealDamageEffect` and `FrostDamageEffect` (`DamageAmount => damageAmount`). `CardDragResolver` now computes `isDamage = onPlayEffect is IDamageEffect`; `FindLethalDamageTarget` returns null unless the effect is an `IDamageEffect` and reads `DamageAmount`. **Why an interface, not a `DamageEffectBase` class**: damage effects are "damage plus something" (Frostbolt freezes), so a base class would use up each effect's single inheritance slot on what is really a capability, and an interface adds no serialized fields and re-parents nothing — no `.asset` file changed. **To revert**: restore the `is DealDamageEffect` test in `CardDragResolver` and the two-branch chain in `AIController`, and delete the interface (and its two `: IDamageEffect` clauses). See Constraint 32 for the rule going forward.

**`GainManaEffect` enforces the caster.** It used to call `target.GainMana(manaAmount)`, crediting whoever the `Target` named — correct only because both callers pass `Target(caster)` (via the shared `CardTargeting.DefaultTarget`, see the 2026-09-23 audit entry). It now always credits the `caster` via `new Target(caster).GainMana(...)` (so the `MaxManaCap` clamp stays in one place), skips with a warning on a null caster, and logs the mana actually gained — including a "gained no mana — already at the cap" line. Same shape as `FreezeAllEffect` deriving its opponent from the caster; Constraint 26 now records it as a second effect enforcing its restriction in `Execute`.

**Verified.** The Editor ran the new code (the playtest stack traces carried the new line numbers; the Editor log had no compile errors). Playtest: Frostbolt at Player Two's face flashes the portrait; Frostbolt on a surviving minion freezes it with no crash or duplicate view; The Coin as Player Two (manual control) gives exactly +1 mana; Blizzard still freezes the enemy board; AI turns run with a clean console.

**Surfaced, not part of this change.** A lethal minion hit still showed no flash — a separate, older bug in `SpellAnimationSequencer`, fixed in the next entry. And a *non*-lethal hit on a minion never flashes at all (the cast frame's board refresh destroys the targeted view before the projectile lands); that is now the first Known Issue and Next Steps 20.

## Lethal-minion flash: wait for the reaction before destroying the held view (2026-10-01)

Found by the playtest of the `IDamageEffect` change (previous entry): a human-cast lethal Frostbolt on a 1-health minion held the view until the projectile landed, but never flashed. Investigated before any code changed, in four steps.

**1. Did the Editor run the new code?** Yes: `Library/ScriptAssemblies` DLLs were newer than the source edits and `UI.dll` referenced `IDamageEffect`; the playtest's stack trace carried `FrostDamageEffect.cs:17` (the new file's `Debug.Log` line); `Logs/Editor.log` had no compile errors, no exceptions and no hold-TTL warnings. **2. The resolver path** was right: `isDamage` true, `Minion.IsDead` true at the sequencer's check, so `BeginHold` engaged. **3. Nothing school- or shape-specific** in `SpellAnimationSequencer` touches the flash or the hold — `PlaySchoolBurst` runs after the flash and only adds to it. **4. The freeze tint is not involved**: `Freeze()` only sets model flags on the dead minion, `MinionView` colours are written only in `SetMinion` (never re-run for a held view), and `FlashRoutine` overwrites the colour every frame anyway.

**Root cause — not Frost-specific, and older than the `IDamageEffect` change.** `TravelAndReactRoutine` called `minionView.PlayDamageReaction()` (which starts `FlashRoutine`, a coroutine hosted on that very `MinionView`, needing `reactionDuration` = 0.25s of frames) and then, in the same frame, `PlaySchoolBurst`, `EndHold()` and `Destroy(heldMinionView.gameObject)`. `Destroy` lands at the end of the frame, so the flash coroutine died after its first step, before a frame was drawn. The code has been this way since the hold was added (`cb81735`, 2026-08-29); `BeginHold`'s TTL (`travelDuration + reactionDuration + 1f`) budgeted for the flash, but nothing waited for it. Faces flash because `FaceView` is never destroyed. The `IDamageEffect` change merely made Frostbolt the first lethal-minion cast that took the hold path *and* was watched for a flash. It also means Constraints 16 and 22 (and the 2026-08 hold entries) were wrong to call flash-on-lethal confirmed — the *hold* was what had been verified; corrected in STATUS and by a note at the original HISTORY line.

**Fix (one line).** In the held-view branch, after `PlaySchoolBurst` and before `EndHold()`/`Destroy`: `yield return new WaitForSeconds(heldMinionView.reactionDuration);`. Only runs when a view is held, so faces and non-lethal hits are untouched. Adds ~0.25s before a killed minion's view is cleaned up. **To revert**: delete that line (restores the same-frame destroy).

**Playtest-confirmed.** Lethal Arcane Bolt on a Murloc and lethal Frostbolt on a Wisp: each minion held until the projectile landed, flashed red once, then died; Frostbolt's freeze did not override the red flash. Frostbolt at Player Two's face still flashes the portrait; a Frostbolt on a tougher minion froze it with no crash or duplicate view; Blizzard, The Coin and the AI turns were unaffected. **Restart-mid-kill was not tested**, deliberately: Play Again only appears at game over and a minion kill cannot end the game, so the new wait can never be running during a restart.

**Still open.** A *non*-lethal hit on a minion still never flashes — a different cause (the cast frame's board refresh destroys the targeted view before the projectile lands). First Known Issue and Next Steps 20.


## Visual-overhaul setup checkpoint (2026-11-12)

**Scope agreed with Craig:** continue from the existing game and card pool, using the supplied Desktop assets to make the presentation resemble Hearthstone. Preserve the existing Claude session logs. Significant work is to be committed and pushed to GitHub in focused checkpoints. Current priorities are the board, card frames and artwork, minion presentation, portraits, mana, buttons, targeting feedback and spell visuals. No new gameplay systems have been implemented during this setup phase.

**Environment:** Craig installed Unity Hub and Unity Editor `6000.6.9f1` himself. The Editor executable was located at `/home/craig-middleton/Unity/Hub/Editor/6000.6.9f1/Editor/Unity`. Craig confirmed a Personal license in Hub. The source project still records `6000.5.2f1`: no Editor migration, compilation or playtest of the revised game has been performed.

**Repository and assets:** a working copy was prepared on branch `codex/hearthstone-build`. The `.gitattributes` font rules gained uppercase `*.TTF` matching after Linux skipped the TextMesh Pro sample font. Existing repository LFS assets were retrieved and `git lfs fsck` passed while temporary tools were available. At Craig's request, the temporary Unity installer, portable GitHub CLI/Git LFS tools, their archives and extracted copies were deleted; the game and its retrieved assets were retained. The setup guide records user-managed installations.

**GitHub:** Craig installed GitHub CLI and completed browser sign-in. `gh auth status` verified the active `craig-middleton` account, and the repository API confirmed write access. Git LFS is not currently installed on PATH. This checkpoint contains text changes only and can be published with GitHub's Git data API; there are no new LFS objects to upload.

**Verification:** documentation checked against the installed paths, user-confirmed license and authenticated GitHub response; `git diff --check` passes. This is an environment/documentation checkpoint, not a claim that the visuals or gameplay have been upgraded. Next: prepare the visual changes and perform the Editor migration and scene verification with the installed version.


### Setup completion and main-branch workflow (2026-11-12)

Craig requested that the setup commits be on `main`. The five published commits through `f39831c` were fast-forwarded onto `main`, and the now-identical `codex/hearthstone-build` branch was deleted locally and on GitHub after both tips were checked. Future significant updates go directly to `main`, as requested.

Craig installed Git LFS system-wide. `git lfs version` reports 3.8.1; `git lfs install --local` initialized the working repository's hooks, and `git lfs fsck` passed. GitHub CLI remains authenticated and the working copy was clean before this documentation checkpoint. The setup guide now names `main` consistently. No gameplay, scene migration or visual changes are claimed by this checkpoint. Next: register the existing working folder in Hub and handle the Unity 6.6 upgrade with the installed Editor.


### Unity 6.6 migration checkpoint (2026-11-12)

Craig opened the working copy in Unity `6000.6.9f1`, accepted the Editor's upgrade prompt, opened `TestScene`, and reported that the existing game works in the Editor. Unity updated ProjectVersion, the manifest and package lock, URP global settings, and created ProjectAuditorSettings. The migration files are committed together without gameplay edits. JSON parsing and `git diff --check` pass.

Verification: the live Editor log contains zero `error CS` messages and no `Compilation failed` message; Core, Effects, Cards, AI and UI DLLs exist in Library/ScriptAssemblies. This is source/import verification plus Craig's gameplay smoke-test report, not an independent full regression. The import log records 26 legacy serialization warnings for bundled TextMesh Pro examples/font assets; these have not been fixed by this checkpoint. No new visual-overhaul scene has been built yet.


### First Editor-authored Hearthstone visual scene (2026-11-13)

Craig requested direct work in the running Editor. Unity Pipeline 1.0.0 was installed as a project package and imported. The installed CLI could not discover the Editor because its PID was not visible inside the sandbox; the package's documented authenticated loopback API successfully connected to that same Editor. No replacement headless Editor was launched. The descriptor and its token remain in ignored Library/.

`Tools/BuildHearthstoneTable.cs` was compiled and executed in memory through the Editor to import a small selection of the supplied textures, create sprites/materials/prefabs, and save `HearthstoneTable.unity`. The original TestScene and its card assets remain intact. The new scene uses the supplied table, card frames, classic card back, hero arches, portraits, stat gems, and turn button, with stencil portrait masks, parchment text, Noto Serif typography, a fitted 16:9 surface, fanned hands, and live mana labels. Noto's supplied license is included. Styled card copies reference the original effect assets; Editor verification confirmed every original rule/stat field matches across all 20 cards. Several creature/spell illustrations are thematic provisional selections rather than verified exact artwork mappings.

Play verification: real Input System clicks selected a replacement and confirmed mulligan; opponent names, costs, artwork, and face details remained concealed; uGUI begin/drag/end events played a 1-mana Murloc onto the board, removed one hand card, and spent exactly one mana. The standalone package pointer command did not retain held state between Editor updates, so the drag check used the actual uGUI event handlers and scene raycaster rather than claiming full OS pointer automation. The final loop advanced from frame 1443 to 1626 with playerLoopTicking=true, and the console reported no errors or warnings. Earlier AI-turn checks progressed mana and produced enemy minions. Craig subsequently reported that his manual test works. This is a smoke test, not a full gameplay regression.

Initial mask-renderer and prefab-override persistence issues found in the first rendering checks were fixed before this checkpoint. Unity also serialized additional Player/Quality settings for 6.6; Run In Background remains off outside Play-mode automation. Next: tighten frame crops/art mapping and spell presentation, and add the requested spell cards with separate rules and VFX checks.


### Reference boards, Mage spells, keywords and 30-card starts (2026-11-13)

Craig asked to continue the previous visual work, add spells with effects, match his Orgrimmar screenshot more closely, add Taunt/Charge minions, randomize boards, and make each starting deck plus hand exactly 30 cards. He also requested brief ongoing explanations of what is changing and why; that preference is recorded in STATUS.

The initial direct atlas assembly looked poor: these source files were UV sheets, and flat whole-texture rendering produced seams and fragmented props. Craig explicitly requested a correction against his screenshot. The final approach uses three coherent background plates reconstructed with the built-in image_gen tool from his screenshot and supplied Orgrimmar artwork, with classic, winter and harvest dressing. Baked-in cards were removed from the plates. The earlier raw-atlas scene objects and derived mask assets were removed; source exports on Desktop were not modified. Live Unity UI supplies the portraits, health, cards, mana, deck count and controls. Prompts and asset provenance are in Docs.

Added Flamestrike, Arcane Explosion and Cone of Cold with shared area-damage targeting snapshots, damage/freeze rules, offensive AI targeting and per-cast particle stages with supplied sound effects. The snapshot is raised through PlayerHand.CardPlayed only after a successful cast, before refresh. Lethal views are held for reaction; survivors are re-resolved after refresh. Non-interactive VFX canvases sort above held minions. Offscreen light is composited additively, and temporary cameras are disabled before their textures are released.

Added Ironfur Grizzly and Shielded Guardian with Taunt, Wolf Rider and Stormwind Rider with Charge, and enabled Charge on the existing styled Charging Rhino. Core Minion accepts an optional Charge flag; PlayerHand passes the card's flag when summoning. Existing costs and stats are retained. Charge clears initial summoning sickness without bypassing Taunt, Freeze or the one-attack limit; AI Charge attacks occur on the summon turn.

Deck construction selects 30 from the available pool without exceeding the configured two-copy limit. To honor Craig's explicitly inclusive total, Player Two selects 29 plus Coin. Verified live turn-one counts: P1=26 deck+4 hand; P2=25 deck+5 hand. Restart verifies P1=27+3 during mulligan, then 26+4 on turn one; P2 remains 25+5. All 60 CardInstances are distinct and copy limits pass. Board choices cover all three variants over 100 samples, with one active root and no immediate repeat; the actual restart path also changes boards.

The new rules have reusable Editor-run verification scripts. Source compilation completed without errors. A CLI helper race was corrected: Editor play/stop requests are asynchronous, so the helper now waits for the requested state. During unfocused-Editor VFX checks, wall time can differ from simulated game time; cleanup checks must allow enough game frames rather than assume a fixed wall-clock delay. PreviewMageSpell is explicitly a disposable Play-mode fixture, not a saved match.

Final VFX verification exercised a player Flamestrike, an opponent Arcane Explosion, and a player Cone of Cold against visible board fixtures. Correct mana spending and friendly control health were confirmed; Cone affected/froze exactly the selected minion and two neighbours. Every spell released its temporary stage, overlay and held views after simulation advanced. Native-resolution captures show fire impacts, the violet shockwave, frost/shard reactions, and the three final boards. The final console had zero errors/warnings. Newly created UI needs one rendered game frame before raycasting, so the preview fixture now waits for that frame and asserts that the cast actually spent mana. Craig requested a review checkpoint; feature additions stop here, with Unity left open outside Play mode on the saved scene.


### Visual-only portrait checkpoint (2026-11-13)

Craig requested graphical iteration over the existing game only, specifically calling out misaligned hero portraits, poor hero-power presentation, mana crystals and cards. He asked to review each finished visual part before work continues. The supplied screenshot remains the layout target; he also requested internet references and continued use of Desktop assets.

The first part fits the existing DT_Mage_Jaina and DT_Warrior_Garrosh paintings to measured openings in the 1672×941 board plates. All three themes align within roughly two pixels. The previous identical 158×190 semicircular masks were too narrow and did not match the pointed sockets. PortraitSilhouette now optionally accepts a normalized convex outline; empty outlines preserve existing card/minion masks. The upper and lower hero masks use separate measured contours. Idle movement was removed from these portraits so their seating stays stable.

The existing health gem texture is reused under a teardrop stencil to exclude adjacent UV strips while retaining the painted rim. Health digits remain outside the stencil, above hand cards. The existing FaceView references, health binding, and button/targeting paths remain intact; original 212-unit target height is retained. A read-only parallel asset/geometry review found no blocker. No artwork was downloaded into the game or generated in this pass; an official Blizzard screenshot was consulted only as reference.

Editor verification: compilation clean; all three board themes captured; both portraits, badge centers and lower health digits hit the expected FaceView through the scene raycaster; a temporary health-value update displayed correctly and was restored. Console errors/warnings zero. Tools/RefineHeroPortraits.cs reproduces the pass; InstallBoardPlates preserves reviewed outline fits and health stencils on incremental reruns. Await Craig's visual feedback before starting hero powers, mana or cards.


### Autonomous visual interface refinement (2026-11-13)

Craig explicitly removed the previous per-part approval gate and asked to keep iterating toward the reference without adding content. Brief progress explanations and significant commits/pushes to main remain required. Work continued through the real running Unity Editor and the approved local Pipeline connection, using Desktop textures and the already-consulted official Blizzard reference.

The major card defect was global colour removal on opaque UV atlases: it punched holes through valid paint. Added AtlasContour, a UI mesh effect with measured source outlines, and applied it to existing card faces, backs, scrolls and stat/cost gems. The neutral creatures use a quieter grey native stone frame; white outlined names and a cleaner parchment improve readability. Spells use a separate wider artwork mask. Cropped art sprites exclude white export borders; animation alpha is ignored where the RGB contains the full painting. The bear cutout was replaced by its matching full illustration. Card and minion views now respect the source crop aspect ratio. CardData diffs change artwork references and serialize existing false Charge defaults; no new cards, stats or effects were introduced.

The small Coin_Mana power placeholder became a native bronze disk with a larger fireball crop, blue cost gem above, available halo and spiral used back. HeroPowerPresentation observes the acting player provided by the existing refresh, including manual Player Two; no rule was moved into presentation. Native mana tray UVs were isolated and rotated; a single hex shape is used for lit and spent gems, with lighting/desaturation materials. Minions were reduced slightly and spaced using their scale. Frozen/taunt UV scraps were excluded. An initial full-board preview exposed harsh opaque green glows and a missing power-glow sprite; these were corrected to native monochrome halos composited additively, with the actual circular power silhouette. Damaged hero digits now turn red.

Live checks passed: both hero portraits and their health digits remain targetable, concealed opponent cards reveal no faces/names, the actual power pointer click spends 2 mana and deals 1 once only, the used back and mana counts follow the model, and Cone of Cold still casts through actual drag/raycast handlers. Both new shaders compile without messages. Existing rule/Charge/Taunt/Freeze/AI/board randomization checks and fresh 30-card start/restart checks pass. All three themed compositions and a raised card were captured. Console errors/warnings were zero. Preview fixtures are Play-mode-only and were discarded; the saved scene retains normal match initialization. Current guide and STATUS updated; the old history above is preserved.


### Main menu, 30-card deck picker and hand clearance (2026-11-13)

Craig requested Play Game and Choose Deck screens, reiterated using his folder assets, and reported both resting hands covering their hero portraits. The menu uses the native wooden chest and collection parchment/frames from Desktop exports. No generated menu artwork is used. The deck editor shows eight existing cards per page, copy counts and a scrollable removable deck list. DeckSelection owns the 30-card/pool/copy-limit validation shared by editing, persistence and match start. Saved selections use asset names in PlayerPrefs; invalid saves fall back to random decks. Play starts a new object graph with the exact chosen composition, while the opponent retains 29 plus Coin. A board Menu button returns to the front end. Hands moved to y=-505 and y=575 and were visually checked clear of portraits.

VerifyFrontEnd exercised real pointer clicks to add/remove, rejects a third copy and 31st card, prevents incomplete saves and incomplete match starts, verifies the selected 30 appear across live hand/deck after normal opening draws, and confirms another Menu -> Play creates a fresh match. It restores any previous saved selection. Native screenshots were captured. Craig also requested native hit/spell graphics, aiming arrows and the missing opponent hero power; those are the next work, followed by a stop for his playtest.


### Native action effects, aimed Fireblast and opponent Armor Up (2026-11-13)

Craig requested actual folder graphics for attacks/spells, a hero-power targeting arrow and the missing top-player power. He then explicitly requested stopping after the menu/deck/hand/action/power batch for his playtest. Added a visible native bronze opponent disk with Warrior art and a generic Armor stat, with Armor Up costing 2 for 2 armor. AI uses spare mana for it; manual Player Two has its own button. Fireblast now chooses any living hero or board minion for 1 damage at 2 mana, once per turn. Target validation is centralized in Core/HeroPower; turn/mulligan/game-over checks remain in GameManager. Armor absorbs all damage before health. Original card costs/stats/effects remain unchanged.

TargetingRibbon uses a curved mesh sampled from the supplied red targeting texture and its native reticle. Input System is an explicit UI assembly dependency. Cancellation was first polled, then moved to an InputAction after injected between-frame input exposed a timing gap. An earlier legacy-input call was corrected to the project's actual Input System. The first visual arrow capture exposed a missing CanvasRenderer, now enforced with RequireComponent and verified in the live fixture. No permission/review stops were introduced.

BattleEffects observes successful human/AI attacks and a new PlayerHand.CardResolved event carrying the resolved target. It supplies native textured projectiles, school bursts, hit stars, floating damage and lunge snapshots. The old plain Image projectile path is bypassed in the styled scene; original TestScene fallback remains. Independent snapshots survive lethal refreshes, surviving views are re-resolved, and temporary objects are cleaned up. A live lethal test exposed Unity fake-null behavior with CanvasGroup and null-coalescing; explicit Unity null checks fixed it. The queue blocks other match actions while animations play. Menu/new-game reset cancels graphics, holds, targeting and effect audio. Existing area stages use supplied glow/shard textures, and stale UI children are deactivated before deferred destruction to keep immediate AI layout snapshots stable.

The new native textures/audio were copied from Desktop sources; no image generation/downloads were used. Captures show the actual red targeting strip, a Fireball from the real drag path and a native attack impact. Live checks pass for the power rules, cancellation, hero/minion targets, lethal spell/retaliation cleanup, opponent button/AI armor, exact deck selection including reload, 30-card starting/restart totals and existing spell/keyword/AI rules. The preview helpers now reset previous presentation before replacing a disposable fixture, preventing a still-running earlier animation from blocking the next fixture's drag. Final C# compilation and current Unity console have no errors/warnings. Fixtures are discarded, scene initialization remains normal, and the Editor is left at the main menu for Craig's playtest.

Final physical-input check: injected right-click and Escape both cancel the armed power through Input System callbacks, with mana unchanged. This verifies the cancellation path beyond directly calling the controller.


### Full three-folder audit, random match music and recessed decks (2026-11-14)

Craig resumed visual iteration, requested approval of a plan before edits, then approved it including two recessed right-edge undrawn decks. He additionally asked for every file in Hearthstone Card Database, Hearthstone Export and Hearthstone Extraction to be scanned, and ten random source songs changing each new game. The read-only audit fully hashed every file and structurally inspected media/data: 144,235 files, 43.44 GB, 71,795 PNG, 72,172 WAV, 1,792 exact duplicates, zero read/format errors. Searchable compressed inventory and category/audio/data/duplicate indexes are committed. No source files were changed, extraction scripts were not executed, and no exported geometry/materials/shaders/fonts were found. File-level inspection is distinguished from semantic recognition/listening of every image/sound.

Ten in-game playlist tracks were selected randomly and converted from original WAVs to streaming Vorbis copies using installed libsndfile. Source hashes, lengths and selection paths are recorded. BeginNewGame now selects music, including Menu Play and Play Again, without immediate repetition; startup menu music still selects from the same list. Live checks verified all ten choices over 128 selections, actual start/restart changes and looping playback.

Both deck pockets use native ORG texture crops and classic back stacks with no input interception. Opponent deck count and true starting size are now passed into its FaceView. Both stacks shrink/hide with actual deck contents; the old floating pile is disabled. Live draw/empty checks and fresh 30-card start/restart counts passed, and native captures were inspected. This establishes a checkpoint; the remaining broader visual match still needs iteration within the confirmed source-asset limits.


## 14 November 2026 — reference review and rejected native board study

Selected gameplay frames were inspected, especially 11:48–17:40; this was not a complete or frame-accurate video review. Craig authorized starting the reconstruction and closing the video tab. Native Board_HeroTray supplies the exact red/purple trays. A first independent-mesh board study exposed coarse silhouettes, stretched UVs and destructive backdrop keying. Craig rejected its appearance. The playable scene was restored to the prior commit and checked in the Editor; the study is isolated, excluded from builds and guarded against authoring the playable scene. See Docs/BOARD_RECONSTRUCTION.md and native source hashes. The 30-card start/restart checks pass after restoration. No mechanics were changed; visual reconstruction is not complete.


## 14 November 2026 — fully assembled board requirement and Windows source recovery

Craig explicitly rejected adding overlays to the complete-board image: the entire board must be built from individual assets/geometry. A narrower pocket preview was tried in disposable Play mode, rejected, and discarded with no saved scene/code changes. An independent signature-based scan confirmed 144,235 files: 71,795 PNG, 72,172 WAV, 262 text/data/script/playlist files, six CUR; no hidden/symlink/read errors or identifiable model/bundle/archive data. This establishes current export contents, not the original download history. Craig confirmed the original Hearthstone game files remain on another Windows PC and clarified that Unity will NOT be used there. The next step is source-model inspection/export on Windows, transfer to Ubuntu, and validation in a separate Unity scene. Docs/WINDOWS_BOARD_RECOVERY.md contains the handoff and documented tool limits. No further overlay fixes are accepted as progress toward the assembled board.


## 15 November 2026 — original Orgrimmar recovered on Ubuntu

Craig installed Hearthstone locally via Steam/Proton. Its Data/Win contains 5,063 real UnityFS bundles; the manifest identifies Unity 6000.3.11f1. A read-only scan found the exact ORG prefab GUID and original meshes. Actual-reference traversal identified 13 visual bundles totaling 62,863,405 bytes. AssetRipper 2.0.0 Linux was downloaded from its official GitHub release and verified against the published SHA256, then exported that subset to an external recovery project. A sanitized dependency closure imports 69 visual assets: the 121-object board prefab, 35 meshes, 10 materials, nine textures and 14 clips. Original game scripts, audio, particles, colliders and light components were excluded. The native camera came from BoardCameras.prefab. Preserving original child transforms and UVs fixed the prior guessed silhouettes.

Craig called this the best result so far, while explicitly noting that it still falls short of the real game. The approved next direction is lighting, material and framing refinement. The first shadow experiment exposed an existing project constraint: QualitySettings selects UniversalRP with Renderer2D, despite GraphicsSettings' default pipeline being null. Built-in ForwardBase passes therefore do not render. The corrected shader uses URP UniversalForwardOnly and a dedicated UniversalRenderer at index 1; the default Renderer2D remains index 0. Painted RGB is preserved, with depth shadows using the native light placement and source shadow tint/strength as starting values. These shaders are reconstructed, not recovered original source.

Verified 35 nonempty meshes with valid UV/index data, 121 transforms, two skins with valid bone references, 14 clips, all active material/texture bindings, the native camera, no imported game scripts/Canvas, and unchanged build scenes. Existing real-input menu/deck-selection and fresh 30-card/restart checks pass. The playable scene is unchanged. The Editor is left on RecoveredOrgrimmarProof; full match integration and visual matching remain unfinished. See Docs/Recovery for paths, hashes, limits and tools.


## 15 November 2026 — first playable original Orgrimmar board

Craig asked to put the recovered board into the game immediately for a first playtest. The Editor authoring tool now copies the original geometry, controlled native light and dedicated 3D camera from the isolated proof into HearthstoneTable. The source proof, source assets and build list are unchanged. All three image-plate children are removed from the playable BoardThemes and background fallback sprites are cleared. A single Orgrimmar proxy gates a separate world root through NativeBoardPresentation, so Menu hides it and each new game shows it without parenting geometry into the scaled Canvas. Camera/audio remain active; one AudioListener is retained. The existing default 2D renderer and area-effect cameras remain untouched.

Hero masks are derived from projected source mesh convex hulls, replacing outlines measured from the old image. Health/armor, both powers, mana and End Turn are aligned with the native board. Both live deck stacks sit in the real mesh wells; their prior image rims/recess/lips are disabled. The first wide-window capture exposed small tabletop gaps and a hand/mana overlap. Only the surrounding wood mesh was widened about its center; the hand fan moved left and narrowed. Native field, frame and scenery retain original transforms.

Real-input front-end/deck selection and 30-card inclusive start/restart checks pass. Native integration checks pass for 121 transforms, 35 static bindings plus two skins, no board plate, isolated camera renderer, one listener, Menu/Play/mulligan/restart visibility, actual-aspect hero alignment and first-hit targeting. The first integration test attempted CPU vertex reads in Play mode; source meshes are non-readable there, so it was corrected to project retained mesh bounds instead. No source mesh import flags changed. Independent deck draw/zero checks, Charge/Taunt/Freeze/AI, interface mana/concealment/power, lethal attack/spell cleanup, AI Armor Up and random music checks pass. A real Flamestrike drag cast was captured with visible particles over the native board. Saved fixtures were discarded; the Editor is left at a fresh ordinary mulligan. This is the first playable board, not final visual acceptance or a completed full-match/standalone-build claim.


## 15 November 2026 — original interface source investigation and first proof

Craig paused implementation to discuss poor card/targeting presentation, requested Ultra for source investigation, and added the original animated End Turn button. He explicitly requires stopping when an effort change is appropriate, then waiting for him to switch and say continue. After he switched to Ultra and authorized work, read-only source inspection found the full native card actors, verified neutral frame via CardColorSwitcher index0 (Card_Inhand_Generic), Mage spell frame index5, embedded Belwe/Franklin fonts, original targeting geometry and the full18-transform EndTurnButton with19 animation clips.

The earlier shared mesh-only prefabs omitted meaningful actor layout/animations. Added essential prefab0/prefab1/content0/texture1 to the staged source export and imported only184 sanitized visual dependencies. Original client scripts, cameras, particles, colliders, audio and animation callbacks are removed. Original shaders remain compiled/unavailable; painted unlit material binding and a native-mask additive highlight are reconstructed. The arrow atlases are opaque: native topology/UVs supply correct shapes, so no colour-key mask is used. Native targeting dynamic behavior still needs reconstruction.

Created an isolated non-build RecoveredInterfaceProof with existing Wolf Rider/Fireball data/art, source meshes/anchors, fonts and names rendered to original curved-text meshes. Initial render exposed oversized typography and missing outline, corrected in the proof. Unity NewScene unloaded previously loaded unreferenced CardData: move scene creation before asset loads. Temporary name-capture camera targets must be cleared before releasing RTs. Both issues were corrected and current console is clean. End Turn uses original animated geometry/press/flip clips, native front/reverse labels, palette and source-highlight textures; the proof reconciles an old Highlight_Plane binding name.

Live proof validation passed geometry/material/font/curve references, exclusion of client code/events, button rotation beyond140 degrees, press depression, green atlas/highlight and both turn states. Live game/cards/rules/build list remain unchanged. The source and initial proof are ready; pause for Craig to switch to High before the next refinement/connection pass. See Docs/Recovery/INTERFACE_RECOVERY.md for exact paths and remaining limits.


## 15 November 2026 — native targeting and End Turn connected

Craig continued the High pass and praised the visual improvement. Native targeting uses source front-facing mesh topology and UVs in non-raycastable UI Graphics, allowing the original arrowhead/dashes/hollow ring to draw above live portraits. Existing aiming, pointer, cancellation and power rules are retained. End Turn uses the original 3D button/labels and source animations beneath the existing transparent UI hit target. A separate world root preserves the board’s121-transform hierarchy. Accepted End Turn clicks trigger the native flip; existing AI action effects finish before the front returns. Hover/press and conservative no-actions green states use native clips/masks. No mechanics or deck composition changes.

Checks passed for live aim/cancel and mesh paint/input, actual pointer-down depression, click-driven flip/return, menu/new-game/mulligan visibility, powers/lethal combat, native board/input alignment and exact30-card starting/restart totals. Test initially expected the turn button during mulligan; corrected expectation to match existing behavior (hidden until confirmation). Editor API briefly disappeared during reload, then recovered. Cards remain the separate native proof; pause for Ultra before redesigning their rendering integration with fan/hover/drag.


## 16 November 2026 — source card geometry integrated with live UI

Craig switched to Ultra and resumed native card integration. The session network permission had to be restored for the existing loopback Editor API/GitHub. Source inspection and interaction review supported converting the original per-part/submesh vertices and UVs into shared maskable UI geometry. This retains the current CardView root/Button, HandFanLayout and drag callbacks, with explicit NativeCardFace binding after old UI writes. Source actor transforms are baked using one shared rectangle, not independently stretched per renderer. Each source shape remains separate; whole-card imagery is not baked.

Geometric triangle winding (cross-product Y>0 after full source transforms) and per-part depth order correct the attack gem's previously fragmented appearance. Its texture alpha belongs to the original reflection shader, so a new UI paint shader uses solid source RGB while preserving vertex tint/alpha, UI stencil and RectMask clipping. Original curved-name meshes receive source Belwe typography baked by an editor-only shared helper; native Franklin text and Belwe digits use source anchors. Both source templates are preauthored in TableCard and toggle by type. Source artwork, descriptions, cost and stats continue to follow CardData. AI backs stay concealed; manual mode reveals/reconceals normally. No per-view render target/camera or runtime asset ownership is introduced.

The first UI preview exposed a missing CanvasRenderer on custom Graphics; RequireComponent and explicit authoring now persist all17 renderers. The native first-hit test initially put its probe below the separately sorted menu Canvas; moving the disposable probe into that menu fixed its test setup. Recompile/domain reload briefly interrupted the API, then it recovered. These issues are corrected; current console and C#/shader compilation are clear.

Native-card checks pass for actual visible fields/curved names, minion/spell rebinding, tint and real mulligan clicks/CardInstance identity, first-hit raycasts, hover scale, upright nonblocking cloned ghost and cleanup, collection clicks, maskable layers, AI concealment/manual reveal/reconceal. Existing real-input deck builder/save/composition and30-card start/restart tests pass. Actual Flamestrike drag spends7 mana and resolves its enemy targets; powers/lethal combat cleanup and native controls pass. Proof fixtures are discarded. Ultra integration checkpoint is complete; pause for High before further typography/hover/material visual tuning.


## 16 November 2026 — card layout polish and original-animation constraint

High pass enlarged native-font title lettering, raised hovered cards (player230/opponent340 local units) so first/middle/last cards in ten-card hands clear the viewport, and moved/shrank the spell-description box to separate it from the school label. An early layout check caught the original arcDrop48 edge margin; adjusted hover distances and verified both players. A subtle reconstructed gem shimmer was tried, then removed when Craig clarified that added animations must come only from the original game. No custom card draw/pickup/play tweens were implemented.

A preview also exposed End Turn retaining a halfway-flipped pose after menu/mulligan hide. OnEnable now restores its source ready pose; original hover/press/turn clips remain responsible for motion. Live native controls check passes. Native card interaction and table interface checks pass; current C#/shader/console errors are clear.

Original imported card clips include AllyInHandBirth, BirthFast, ScaleDown, FlipOver, Bloom, Death/DeathFast/Burn and construction, plus ability disappear/reappear event clips. Need Ultra inspection of which transform/material channels are useful and how to retarget source curves to projected UI geometry without inventing timings or running client code. High layout checkpoint is complete; pause for the requested effort switch before that work.


## 16 November 2026 — original draws and deck models

Read-only managed metadata inspection confirmed ordinary Hearthstone draws are code-driven Catmull–Rom motion, not the static hand Birth/Death poses. Added source easing/Euler math and detached world-space native layered card snapshots, projected by the recovered board camera. Successful real deck draws only trigger the animation; source desktop bones/deck thickness points and regular timing are preserved. Final hand poses adapt to the existing UI. No original executable assemblies or callbacks are imported. Original client global draw serialization and asynchronous AI sequencing are not implemented. Craig saw the draw and approved its appearance.

After switching to High, Craig requested better side decks, End Turn behavior and hero-health/hover overlap before committing. Recovered all five original deck thickness meshes and their original transform chains from BoardStandardGame. Original source paint is reused through URP Unlit. Exactly one state is visible per deck; empty decks hide all. Removed old flat UI stack/lip/count overlays, and raised both hand panels above hero labels. Removed the newly introduced global draw action lock: only the flying card remains noninteractive until handoff, preserving End Turn and other controls.

VerifyOriginalDrawAndDecks covers draw identity across refresh, nonblocking snapshots, hidden-card input, all four projected handoff corners, decks/empty states, menu/restart cleanup and End Turn during draw. Native controls check now waits for opening presentation before its independent targeting/press/flip checks and asserts the End Turn center is the first input hit.

Craig clarified End Turn froze side-on. The return flip released its transition guard immediately after starting ENDTURN_YOUR_TURN; hover clips with no root rotation could stop it mid-flip. Keep the guard until the source clip duration completes and ignore repeated turn clicks during a transition. Regression checks sweep pointer enter/exit throughout the return.

Mana row now uses the original 19-vertex ManaGem top-surface mesh and GenFX_Gem_Mana_D source paint, fitted to 31×35 slots with two-unit gaps. The old phone gem contour is removed. Spent mana retains existing darkening semantics. Original shader reflections/scrolling are not claimed or invented. Copied mesh enables CPU readability for UI projection; first preview caught its exported unreadable flag, corrected before final checks. Ten gems render without errors and fit the tray.

Craig rejected the mana preview and clarified that original sounds, animations, assets, transforms and special effects are all required. This is a source-presentation recovery requirement, not merely original texture provenance. The current mana material is a flat replacement and does not meet his visual target. No further visual implementation has been made after that feedback. Pause for Ultra before auditing original material/shader dependencies and replacing reconstructed presentation.


## 17 November 2026 — reuse the native mana recess; remove overlays

Craig supplied the reference again and rejected the separate mana tray overlay. The original mana recess is already painted and modelled in STW_Frame/FRAME.png. The earlier ManaTray UI image covered that correct recess with a second, oversized tray; the render-texture crystal view then compounded the mismatch. Hiding both and rendering resource meshes directly at their original world coordinates produced the version Craig described as amazing and authorized for GitHub.

NativeManaRack now parents ten shared-mesh resource objects to the actual board, rendered by its existing camera. It has no RawImage, separate camera, RenderTexture, viewport crop or isolated stage offset. Both legacy UI tray and flat crystal row are disabled. Original Resource scale, Gem_Mana mesh/UVs/normals, manager position, source width spacing, material state curves and transform curves remain. Shader compatibility reconstruction remains explicitly authorized because the original shader reports unsupported on this editor; static reflection sampling is an approximation, not original shader code.

Craig asked about the lower tray edge. Read-only prefab comparison confirms the frame mesh and local position/rotation/scale exactly match the recovered source. No independent tray adjustment is applied. This approved geometry is preserved. VerifyNativeManaRack exercises 7/10 source states, direct board ownership/no overlays, shared models, spend/refill, zero mana, menu cleanup and restart.


## 17 November 2026 — source chimney interaction and hand centring

Extracted the ORG Hut state machine's original Smoke_Collision sphere and all three particle systems with transform ancestry: FX_SmokePuff, child FX_Embers, and idle FX_SmokeStack. All source emitter modules are preserved. Runtime reimplements the alternating puff/stop-stack and puff/play-stack sequence with its .2-second gate and state pitch ranges. Three original Orgrimmar_Clickable_Blacksmith WAVs are unchanged. Smoke materials use source textures/tints through a particle compatibility shader. Ember material is null even in the original installed prefab, so GenFX_Embers01 artwork is a documented fallback; exact original fire material is not claimed.

Craig reported no sound. Clips were loaded/playing, editor master mute off, but source near radius1 attenuated them before reaching the camera listener16.88 units away. Runtime fits the full-volume radius to that distance while keeping3D positioning and original pitch variation. Checks verify this radius, active source audio, native screen/collider hit with clear UI raycast, source smoke/ember emission, source timing, alternating states/cooldown, and menu/restart cleanup.

Player hand shifted from x=-85 to the hero painting centre x≈2.40356; its height/fan shape remain. Ten-card hover layout checks pass for both players. Craig requested a faithful mulligan screen and remaining four-corner animations, and then confirmed Ultra for that larger source-investigation pass.


## 17 November 2026 — native mulligan presentation

Imported selected original BannerMulligan, Keep/Replace/X and blue confirm-button meshes/UVs/paint, excluding client scripts and unrelated expansion/Battleground variants. Baked shared UI geometry using original topology and material UV transforms. Native Belwe typography uses source text Starting Hand / Keep or Replace Cards. Three opening cards enlarged to300×450, with source keep/replace badges and red X toggles. The existing CardInstance-based selection and replacement rules remain. Mulligan cards no longer spawn irrelevant drag ghosts. Restart deactivates old card views before deferred destruction so layout counts only the current hand.

First preview exposed a hard shade edge in wide aspect windows; MatchPresentation now sizes the shade to the actual root Canvas. Confirm uses original blue button geometry, with dimensions scaled to the larger row. VerifyNativeMulligan passes real replacement clicks/identity, source marks, art/input separation, full-viewport shade, confirmation dismissal and menu/restart cleanup. Existing thirty-card and real deck-builder/save/play checks pass. No new arbitrary card motion added. Remaining work: recover all source corner state machines, original animations, click colliders, effects and sound groups. A byte-array audit caught YAML1.1 octal conversion corrupting PlayMaker parameter offsets; AuditNativeCornerFsms.py uses BaseLoader to preserve original hexadecimal arrays and verified enum metadata.

## 20 November 2026 — rolling handoff workflow

Craig requested a handoff whenever work is committed to main, with the previous handoff overwritten rather than archived. Added root HANDOFF.md and AGENTS.md requiring the update in the same commit. STATUS remains architectural/current-state reference; HISTORY retains decisions. A handoff cannot guarantee another model's repository/tool access and must identify uncommitted work and external assets explicitly.

This documentation checkpoint does not commit or validate the unfinished corner adapter. It records recovered source FSM semantics, effects/audio evidence, the unfinished installer/audio contract and concrete Unity verification steps. Last verified gameplay checkpoint remains9e12621. No Unity checks rerun for this documentation-only change.


## 21 November 2026 — remaining original corner interactions

Merged eight native particle systems and eleven source colliders into the existing board hierarchy, preserving original transforms, modules, curves and layers. No duplicate board geometry or chimney. Wider-export Splinter1 dependencies resolve all selected particle paint; original materials use the approved compatibility shader with source5/10 blending. Compiled original shaders remain unrecovered.

Six source FSMs now drive original flag, gate, spire, zeppelin, thorn and catapult clips. Disabled source actions are excluded; PlayAnimation waits for state completion while AnimationPlaythrough finishes immediately. Integer click-gate maxima are exclusive. Full catapult drag/cancel/basket/load/fire/wind/lock sequence uses original depth18, clips, waits and6.25-degree .25-second Self easeOutBounce rotation steps. Mono.Cecil inspection verified behavior without executing client assemblies.

Exact SoundDef references were recovered directly from original UnityFS data, bypassing dead export GUIDs:18 actions,48 WAVs, original weights and pitch/volume. Zepp/thorn poke versus major-reaction mapping is verified from pointers. Moving prop audio now updates its near radius to the elevated listener each frame; fixed radius made the pickup sound attenuate after the rock moved.

Integration checks passed all source collider/UI hits, animated transforms, particles/audio, repeat branches, full catapult and menu/reset. Gate dust has a source .2-second delay; tests were corrected to wait for emission. Catapult fixture needs Dynamic input-state observation rather than reading the separate Editor buffer. InputSettings swapping destroyed the old transient default, so fixture now temporarily restores only the routing property. Installer uses original GetTexture(_MainTex), since mainTexture on the null-shader source material returned null despite preserved paint. Dynamic temporary-script nested DTOs did not deserialize reliably with JsonUtility; committed logic now uses runtime-assembly data types.

Regression checks passed native chimney, mulligan, mana, card layout, starting decks, native controls/End Turn and front-end/deck builder. Final console had zero errors/warnings. Captures inspected; no standalone build/full-match or speaker listening test claimed. Test fixtures discarded; Unity left on saved HearthstoneTable in clean Edit mode with auto-tick off. Rolling handoff updated in this checkpoint. Craig’s visual playtest is next.


## 22 November 2026 — native hero powers checkpoint

Craig approved corners and requested original hero powers, exploding hero deaths, authentic spells/sounds and missing hand/minion effects. Recovered89 selected source dependencies. Both powers now use original 3D frame/portrait/class-back geometry, mana gem, shadow/highlight, current original artwork and original used/restore transform curves. Existing UI input/power rules remain.

Direct AnimationClip.SampleAnimation on the exported mixed bindings caused a native Unity assertion/exit during first preview. Replaced with AnimationUtility-baked source channels evaluated directly, composing full quaternion before normalization. The attempted tool-launched Editor restart was restricted from writing preferences/GI cache; Craig reopened through Hub. Do not repeat the restricted launch or unsafe sampling call.

Original shadow paint is white-neutral grayscale with opaque alpha, so alpha blending made a rectangle. A disclosed multiplicative shader preserves neutral white and source opacity without multiplying vertexRGB at the edge. Original compiled specular/highlight shader behavior is not claimed fully recovered. VerifyNativeHeroPowers, VerifyNativeMatchControls and VerifyPowersAndBattle passed21Nov; final preview inspected and console clean.22Nov fresh Editor status/compile/console remains clean; no fresh game checks claimed.

Unfinished death/minion drafts and exact carddef spell evidence are preserved locally and explicitly listed in the rolling handoff, not committed as completed features. Remaining source reconstruction is Ultra work.


## 22 November 2026 — original hero death and readiness silhouettes

Installed the recovered crack phase,17 original fragment tracks, particles/light curves, two exact sound clips and original local effect-clock curves. Result text waits for the sequence, and explicit detached health/armor CanvasGroups and power buttons hide at explosion. Play Again, menu and simultaneous-draw lifecycle checks pass. The source crack quad is projected into nonblocking UI geometry because the hero painting uses an overlay Canvas. Source vertexcolors are retained through NativeHeroCrackPart. Original crack distortion/erosion and global scene shake remain rendering/integration gaps.

The source mesh readable copy and source animation target prefixes are baked without unsafe clip sampling. A visibility bug caused the UI crack to inherit the disabled world renderer; it now evaluates original visibility directly. Creation starts at source time0, with later deltaTime-driven frames retaining Unity's frame cap. The three death verifier entries passed in the prior run and the explosion capture is visually inspected. Fresh Editor is clean.

The original selection material contained a runtime silhouette placeholder. NativeHighlightBaker reconstructs its source256px projection and blur-pass layout from source mesh geometry; exact compiled blur kernels are unavailable and disclosed as compatibility code. Power readiness mask now contains source-shaped edge coverage. VerifyNativeHeroPowers passes after waiting for opening draw completion before changing the used flag, avoiding a fixture race with first-turn initialization. Source minion/hand work will reuse the mask helper. Intro/menu and mulligan improvements were added to current scope by Craig.


## 22 November 2026 — WIP checkpoint and menu asset recovery

Preserved pending minion/hand/spell integration in a labelled WIP checkpoint. Minion and hand-outline installers succeeded; live verification and spell installation were still pending. Recovered actual TheBox model from30 source bundles externally, with242 transforms/68renderers and original camera/open-close clips. Updated code compiled and Console was clean; Unity left in clean Edit with auto-tick off. Subsequent entries record completed integration and verification. The temporary alternate-model handover setup from this checkpoint was retired on23November.


## 22 November 2026 — native menu, source mulligan and playable effects

Resumed Codex after handover preparation. Installed and Play-verified the pending minion/hand/spell work, then integrated the original TheBox menu hierarchy and source camera intro. The menu imports120dependencies with242transforms/68renderers and retains original local geometry/poses. Play and Choose Deck project onto source slots. Its original4.983s camera clip is evaluated through safe transform channels; loading Logo is hidden as original Startup_Hub does. Other original lid motions/sounds are not wired. Compatibility unlit/multiply rendering omits unsupported runtime glow/scrolling layers.

Final Console review caught runtime errors despite alignment tests passing: source GPU button meshes were not readable in Play. Installer now serializes their exact vertices into sourcePoints, runtime projects cached points without mesh reads/allocations, and verifier also checks mesh-error logs. Fresh original intro movement, menu lifecycle and real deck builder passed afterward with zero Console errors/warnings. Removed ExecuteAlways and retained ordinary startup fallback; the confirmed failure was mesh access, not a proven lifecycle issue.

Missing original shaders made Material.GetColor/GetFloat return zeros. SourceMaterialProperties reads preserved serialized values; hand/minion/power/spell installers now use it. Hand owner/panel is explicitly bound rather than searching for EffectTester beneath a Canvas (it is a separate root). Original minion actor states4/5/6 select green; template yellow belongs to combo-hover10. Hand/minion eligibility, input, concealment, held views and cleanup passed.

Mulligan now projects original StartingHandZone10-unit spacing,1.1desktopscale and source badge offsets. A first capture found a tiny heading because standalone BannerMulligan omitted its original Mulligan_Banner_Choose wrapper. Recovered wrapper combined2.85255scale, rotation, text anchors and colors fix it. Original hero socket intro precedes dealing; no fabricated hero move-aside motion added. Confirm/deal motion remains existing adaptation.

Actual Fireball/Frostbolt casts use source prefab/particles/curves/audio/camera/path timing with independent tails and lethal snapshot cleanup. Full58-record dependency manifest repaired; four CardDef-proven portraits wired. Generic source-surface compatibility still omits electrical/noise/scrolling-flame shaders and exact bloom/distortion/shake. Captures inspected; source playback is not a pixel-identical shader claim.

Verifiers passed: native menu, frontend, mulligan, minions, hand outlines, spells, powers, starting decks, native controls and mana. Deck test confirms30total including opening hands/Coin. No full-match manual playtest, standalone build or physical listening claim. Hero-death/corners retain prior verified checkpoints. Unity left stopped in clean Edit, auto-tick off; High recommended for Craig's visual playtest. Rolling handoff updated in this commit; unrelated Deck_75 material/recovery metadata/early hero preview preserved.


## 22 November 2026 — rejected visuals and targeted corrections

Craig supplied Game-view screenshots and rejected the previous menu/mulligan result. Functional checks had not established visual correctness. The menu centre disk had both opaque wood and unsupported glow materials; installer disabled the whole renderer when either was unsupported. It now blanks only unsupported submeshes, retaining original wood. Added regression check for visible opaque disk. Existing button labels use the original outlined Belwe font with readable gold tint and rotate along projected source baselines during original camera movement. An explicit1.08compatibility framing margin reduces edge crowding. Original source camera curves remain unchanged.

Centred original mulligan spacing for the actual three-card/no-Coin local hand, removing the previous phantom fourth-slot reservation. Separate copies of original silhouette geometry/materials now mark keepable cards, hiding on replacement; existing hand-only outlines remain suppressed. Source marks and nonblocking input preserved. Hero/banner/confirm crowding, card typography and dark/flat material response still need review; this is not visual sign-off.

Inspected actual screen-source captures Native-menu-corrected.png and Native-mulligan-corrected.png. Menu, mulligan and real frontend/deck tests pass; final Console zero errors/warnings. Unity stopped clean Edit/auto-tickoff; unrelated pre-existing files preserved. Rolling handoff updated in same main commit.


## 22 November 2026 — card typography and mulligan clearance

Craig had credits remaining and requested continued work. Recovered Belwe title bakes now use consistent.82-unit ink height after width fitting, with thinner.14 compatibility outline; original curved mesh and UVs preserved. These are raster-fit choices, not recovered UberText metrics. Spell description rectangles gain6width/8height/up4 native units using unused upper parchment; lower edge/school strip unchanged. The long Rebirth's Touch example grows from11.1 to13.1 font. Targeted RefreshNativeCardNames avoids full card installer replacing installed outline children.

Actual Game-view typography fixture caught an existing rebind bug: NativeCardLayer's mainTexture property changed, but CanvasRenderer retained previous artwork/name. NativeCardFace.Bind now marks material dirty alongside vertices. Before/after screenshot confirmed restored correct Fireball/Rebirth'sTouch art/names. Earlier property-based verifier had not caught this.

Lifted mulligan row75 UI units and moved/resized existing original Confirm to(0,-155),170×85, leaving player painting clear in reviewed720-high screen capture. Shade.4. Layout offsets are disclosed compatibility choices; source spacing, marks, card geometry, selection and original motion retained. Card, ten-card hover/layout and mulligan checks pass; binding fix retested and Console clean. Latest actual-screen preview Native-mulligan-type-spacing.png inspected. Stopped clean Edit/auto-tickoff, updated rolling handoff. Overall visuals still unapproved; lighting/material richness and upper hero/banner composition remain.


## 23 November 2026 — recovery to the last Codex checkpoint

Craig reported a failed Gemini session and requested code recovery plus removal of its project files. HEAD and origin/main were still bd24473. Audited20 uncommitted changed code/shader/tool files and experimental additions; no changed scenes/prefabs/package settings/saved card assets. Restored all20 together to bd24473 rather than retaining interdependent unverified rewrites (summon/static state/audio, drag targeting, shader/material/UV payloads, text baking and spell/camera-shake paths).

Removed the new NativeMinionSummonLibrary, NativeInPlayMinion shader, audio manifest, copied native-card/minion audio directories and associated metadata. Audio copies originated from Desktop source assets, which remain intact. Removed GEMINI.md and obsolete setup references; retained the rolling HANDOFF for Codex continuity. Original source assets, approved board/mana and mechanics were preserved. Existing Deck_75 material edit, Assets/_Recovery.meta and early hero preview were checked byte-for-byte unchanged.

Fresh compile passes. VerifyNativeMenu, VerifyFrontEnd, VerifyNativeMulligan, VerifyNativeCards, VerifyNativeCardLayout, VerifyNativeMinions, VerifyNativeHandOutlines, VerifyNativeSpells, VerifyStartingDecks, VerifyNativeMatchControls and VerifyNativeManaRack all pass after recovery. Game-view capture Recovery-verified-2026-11-23.png inspected; Console zero errors/warnings. Disposable fixtures discarded; Unity stopped in clean Edit, auto-tickoff. No standalone build, complete manual match or new visual approval claimed. This restores the previous implementation; its known shader/lighting/visual gaps remain.


## 26 November 2026 — first two-card source review checkpoint

Craig chose Ironfur Grizzly and Fireball as a reference pair, then switched to Ultra. Built opt-in study library/profiles instead of changing all card presentation. Complete source export identifies mostly unlit card surfaces, secondary UV atlas layers and gem mask scrollers; legacy saved specular/electricity fields absent from active shader declarations were not treated as rendering evidence. Restored Grizzly Beast plate and original Fireball school mesh. Source-proportion Belwe titles are isolated to the pair. Source GPU kernels/TMP mapping remain disclosed compatibility.

GPU white-neutral test found ShaderLab linear conversion changed the source .5 mod2x factor to.214: white output.428. Correcting that numeric factor restores white1 without boosting artwork. Original layer topology/UVs/paint retained; geometry still projects into UI.

Grizzly uses safely baked source AllyInPlaySpawn(.48333338s), original.6s Taunt wait/.4s Spring and exact shield-up sound/settings. Board-owned instance state prevents refresh replay; exact name+sprite avoids shared-art Bear. Review found a direct mid-birth rebind corner case; adapter now restores original resting pose/visibility when leaving its gate. Tests slow only disposable fixture timeScale.25 to sample brief overshoot under background Editor throttling, always restoring it. No source timing changes.

Fireball-only phase prefabs reconstruct recovered material families. Cross-export material GUID mismatch initially failed; exact-name fallback now validates active values, texture hashes and UVs against complete source. Frostbolt entry unchanged. Source particles/audio/clocks/path/camera remain. Original compiled noise/glow kernels and compositor are still approximated; remaining Taunt gleam/fade/particles/death/VO are unported. No camera shake or substitute motion invented.

Fresh11 checks passed: card study, Grizzly sequence, native spells/cards/layout/mulligan/menu, frontend, starting decks, controls and mana. Original source assets/copy limits preserved; Fireball remains this project's3damage. Actual-screen face/impact captures inspected; no full match/build/physical listening/user visual approval claim. Saved clean Edit and auto-tickoff. Next is Craig's review of the pair before broad rollout; rolling HANDOFF updated in same commit.


## 26 November 2026 — Fireball school-label source anchor

Craig found “Fire” above the gold plate and reiterated original assets wired
properly. The study used the recovered Description_School mesh but inherited an
older +.13 world-Z text offset intended for the neutral description layout.
InstallNativeCardStudy now derives the school anchor directly from the original
Card_Hand_Ability prefab's Description_mesh/RaceUberText. The study profile stores
(3.4838707,-105.92626); NativeCardFace applies it only to Fireball study entries and
restores baseline(3.483871,-95.14285) for other spells when rebinding. No artwork,
font, mesh, motion or card rule was replaced. Installer-only regenerated prefab
local IDs were discarded; the saved prefab remains unchanged.

The first new glyph containment assertion incorrectly treated TMP's transparent
SDF quad padding as visible ink. Corrected the verifier to use recovered glyph
metrics with final TMP baseline/scale; each Fire glyph fits the lower plate band.
Source anchor and Fireball→Frostbolt→Fireball reset are explicitly checked. Fresh
VerifyNativeCardStudy, VerifyNativeCards and VerifyNativeCardLayout pass. Updated
actual Game-view Card-study-review.png inspected; final saved scene clean in Edit,
auto-tickoff, compile clean and Console0errors/0warnings. No full match/build or
whole-card visual parity claim. Unrelated material/recovery/early preview preserved.


## 26 November 2026 — consistent tribe typography and stat-gem layering

Craig spotted oversized Beast text and tribe-plate overlap on the health droplet
and attack sword. Complete original Card_Hand_Ally prefab confirms RaceUberText
width.85/height.17, font40/min10 and original outlined white source style, matching
the spell school configuration. Used original transform projection for study text
box(74.79374,14.958747) instead of arbitrary96x18; reused Fire school TMP font/material
and fitting parameters instead of fixed15. This is shared UberText-to-TMP
compatibility sizing, not a recovered bit-identical glyph rasteriser. Original
font, plate mesh, anchor and texture retained.

The tribe plate had been appended after all stat layers. Placing it before the
original Gem_Attack/Gem_Health UI siblings restores the sword/droplet foreground.
Targeted RefreshTribePresentation preserves prefab child IDs; full installer now
uses the same source dimensions/style/order. Fresh study/card checks pass, including
rendered Beast/Fire size equality, stat-layer order, rebinding and input. Actual
Card-study-review.png inspected; clean saved Edit, auto-tickoff, Console0errors/
0warnings. No full match/build/user visual approval claim.

Craig asked for a quick visual boost and approved the Fireball “Deal 3 damage” body
style across all cards. All47 CardData assets were audited through a live CardView:
the same recovered FranklinGothic/FranklinGothicInk, base17.25346, ink/line spacing
already apply to every description.21 nonempty bodies auto-fit12.05..17.25346 with
no overflow; longest Cone of Cold. No extra font change was necessary; preserve
keyword markup. Suggested broader shared-card/whole-match visual pass as next
milestone. High remains appropriate for typography/layout; source shader/sequence
work is Ultra. Unrelated pre-existing files preserved; rolling handoff updated.


## 26 November 2026 — original rope and production-code audit checkpoint

Craig requested the real burning turn rope, then a broad code audit, and finally
asked to stop safely with2% weekly credits. Source recovery supplied TurnTimer's
10-joint skin, gradient/diffuse textures, original modern controller-selected curves,
spiral,5 particle systems and8WAV dependencies. Standard client settings use fuse.4,
rollout/explosion1 and no per-second tick. Safe baked transform/material curves retain
source speeds2/1/2 and.87s birth. Deadline is unscaled; local75seconds is explicit
policy, unlike original server-driven opening/AFK/card variants. Source button timeout
ends in waiting; ordinary waiting must not replay. Actual imported clip.85s (serialized
stop marker1s) governs this adapter. No original client gameplay code executes.

Visual inspection corrected a mismatched mask kernel and vector tint conversion;
original masks/UVs retained, horizontal doubling is a disclosed inference from the
source offset range/gradient. Smoke/audio/button motion installed; original shader,
lighting/shadow/shake/compositor/mixer parity remains incomplete. Importer temp actor
was initially saved before destruction; corrected to dispose before scene save and
removed the stray saved hierarchy. Scene diff reduced to the intended17lines.

Code audit found/fixed real issues: zero-attack attacks; own-turn Freeze/re-freeze
expiry; AI continuing after lethal and stale corpses; invalid/malformed/off-board
spell/combat targets mutating state; win/draw committed after HUD refresh; foreign
mouse/pointer drags; absent Escape/right cancellation; and combat ghosts sharing and
destroying external native minion stages/materials. Snapshots now own displayed model
copies; live attackers hide/restored through refresh, lethal snapshots survive impact.
No substitute animation was added; existing synthetic attack/fallback VFX remain gaps.

Inspection covered89 runtime C# files,20 custom shaders,6 Editor helpers. Original
source kernels/complete game rules/content are not certified by reading code. Deferred
resource leaks and other parity gaps are in Code-audit.md. Focused verification and
limits are recorded there. A first snapshot assertion incorrectly assumed every
restored view had a CanvasGroup; a fresh normal view can be fully visible without one.
Corrected that fixture rather than modifying legitimate renderer behavior. Rolling
handoff/standing effort-switch preference updated with this stopping checkpoint.


## 28 November 2026 — fresh-chat continuity prepared

Craig requested handover to a fresh chat. Verified GitHub main at7b6abfb and recent
LFS object integrity; checked the continuity documents, playable scene, API helper,
Desktop source folders and recovered Box/Interface source roots. Unity API reports
6000.6.9f1 ready/not compiling/Play stopped. No runtime tests rerun or game changes.

Overwrote the rolling HANDOFF with a concrete incoming-chat workflow, resume order,
standing High/Ultra stop-and-remind preference, full local/source paths, safe Editor
commands, prior verification limits and the two deferred lifetime issues. Retained
original-asset constraints and broader incomplete parity work. The three unrelated
local files were preserved and excluded. Documentation only; first new-chat action
is reading/status review before Craig resumes feature work. Chat starter provided
in the final response; no alternate-model files or duplicate handoffs created.


## 28 November 2026 — resumed review and burst resource cleanup

Craig authorised continuation after the read-only checkpoint summary. Recommended
High for the review and small fixes. Verified the correct live Unity 6000.6.9f1
project; requested session network permission after the sandbox blocked localhost.
Baseline VerifyTurnTimer, VerifyCardDragInput, VerifyNativeTurnTimer and
VerifyNativeCombatSnapshots passed. Existing unrelated material/meta/preview files
were preserved; no broad installer or original asset changes.

Added VerifySpellBurstResources and reproduced both deferred ownership defects:
all five builders retained per-burst Materials after interruption, natural stop
retained its Material, resized textures held GPU allocation until deferred deletion,
and renderer teardown retained its texture/bindings. Fixtures dispose even on failure.
SpellBurstMaterialOwner now destroys the Material allocated for its own particle
object; sharedMaterial avoids implicit copies. UIParticleBurstRenderer detaches only
its own references, releases and destroys its texture on resize or component death,
leaving external replacement bindings intact. No presentation timing or motion changed.

Fresh Unity production compile completed cleanly. Post-fix resource verifier passed
all builders, natural/interrupted destruction, point reuse, region/point resize and
GPU release, surviving camera/image teardown and external binding preservation.
VerifyNativeSpells and VerifyTurnTimer passed after edits. A fresh actual screen
capture of the mid-burn original rope was inspected in this chat's temporary work
folder. Final HearthstoneTable loaded/not dirty, Edit stopped, auto-tick off,
Console 0 errors/warnings. No full manual match, standalone build, performance profile
or physical audio listening claimed; broad historical audit tests not all repeated.

Updated the single rolling HANDOFF in this code commit. Next recommendation is
Ultra for tracing/recovering original attack sequences and their rendering/sound
dependencies; pause for Craig's effort switch and continue before dependent work.
The agent cannot inspect/change the actual effort UI setting.


## 29 November 2026 — original minion attack motion and source recovery

Craig continued after the Ultra recommendation, then resumed after credits refilled.
The source investigation traced normal attack state/curve/controller settings and
ZonePlay layout return in original serialized assets and managed metadata only.
No original client method was executed or imported into gameplay. Precise source
hashes, bindings, methods/IL offsets and limits are in Attack-motion-source-audit.md
and Attack-impact-source-audit.md under Docs/Recovery.

The playable normal-minion branch now separates original Card-container travel from
Actor-local animation. ReadyAttack's exact curves run during the .53333336-second
birth state; ACTION plays the exact launch WAV and .12-second linear travel; contact
uses the original recentered main-mesh AABB diameter and -.25 offset. FinishAttack
runs with the normal one-second outExpo zone return. Opponent uses the same source
local clips. Native minion target pivots are captured at acceptance, before sweep or
refresh; hero positions use the existing UI-to-board adapter. Only disposable combat
snapshots receive the pose override; live source stage/material ownership is preserved.
The queue owns the full return for input safety, longer than source spell finish .5167.
Birth occurs after acceptance rather than restoring original proposed/held targeting.

PrepareNativeAttacks preserves safe source data, GUID reuse and hashes:51source
records plus exact WAVs. Small/medium/mega impacts were recovered but remain uninstalled.
Large6–7 visual is absent from the searched exports. The retained launch event's
unavailable AudioClip reference is nulled; its exact WAV is independently bound from
the embedded SoundDef. No invented effects or movement were added. Existing generic
impact markers, damage numbers and hit audio remain explicit unfinished work.

All seven VerifyNativeAttacks scenarios passed on29November: source keys/contact,
actual attacks both directions against hero/minion, world travel/Actor pose projection,
live hide/restore, queued and mutual lethal snapshots, menu reset in every phase,
and busy expiry input lock/exactly-once handoff. During development, fixtures were
corrected to identify snapshots without private model references and to check only
owned launch audio rather than intentional menu music. A prior one-frame/sec Editor
required separate slowed scenarios and longer wall-clock waits; production timing
was retained. An ineffective temporary frame-pump experiment was removed, and the
Editor preference probe restored the prior values. Safe transform-only legacy playback
confirmed endpoint retention in modern Unity, not original engine certification.

VerifyNativeCombatSnapshots, VerifyPowersAndBattle and VerifyNativeSpells passed
afterward. Actual Game-view Native-attack-return.png was inspected; its fixture
was discarded. Final HearthstoneTable loaded/not dirty with14roots, Play stopped,
auto-tick off, Console0errors/0warnings. No full manual match/build/listening or
exact-parity approval claimed. The rolling HANDOFF records these limits and the next
effort boundary. Preserve the three unrelated material,
meta and rejected preview changes. Next recommended step is High for review/playtest;
original impact/shader/state reconstruction remains Ultra work after that review.


## 29 November 2026 — current-live comparison and supported-match corrections

Craig stopped the previous roadmap and requested a fresh detailed comparison with
current live Hearthstone, then fixes using only original assets already on his laptop.
He selected current live explicitly, later stressed that mechanics/graphics still look
unlike the real game, and asked to resume where saved when credits refresh. A detailed
report was delivered before production edits. Current-live-parity-audit.md records
all26playable cards and the wider interaction/rules/client/presentation gaps; the
card source note distinguishes the14October local database from29November primary
Blizzard text/renders. Announced37.2 on1December was not treated as already live.

The chosen target superseded old custom-balance/inclusive-Coin preferences. Targeted
migration changes only intended card data/effects: Fireball6; Frostbolt3+character
Freeze; Blizzard6mana2+Freeze; Flamestrike5; ArcaneBolt1mana2/Manathirst8=3; Wisp0mana;
Shieldbearer1mana0/4Taunt; Cone3mana. Shared historical damage assets stay unchanged.
Stable sourceCardId is recorded for11confirmed identities;15uncertain/prototype
identities remain explicit. Official images were reference-only outside the Unity
project; original artwork/fonts/models/sounds/curves were not replaced or invented.

Both regular decks now contain30cards; actual starter is random with deterministic
fixture options, opening3/4and separate second-player Coin after mulligan. Minion
drops insert at the chosen live board position, with validation before spending or
mutating state. Area stages now participate in the shared action lock. GameManager
retains the AI turn until accepted battle/area presentation drains, then starts the
human turn/clock once; Update does not charge the preceding AI frame. AI selection
improves immediate spell lethal, conditional damage, useful heal/Freeze/Coin, Cone
adjacency and lethal after removing Taunt. AI model selection is still synchronous;
this is not the original server pipeline or a complete modern rules engine.

Actual Unity6000.6.9f1 checks passed: CurrentCardParity; CoreRules11groups; lifecycle;
AIParity7groups; placement0/1/2; MatchFlowParityall6reportedresults; updated FrontEnd,
StartingDecks, TurnTimer and NativeSpells. ObserveMatchParity(2) completed two normal
UI-driven games with44humanactions, AIwinTurn19, PlayAgain, humanwinTurn16 and clean
menu reset. No injected health/mana/deck/deadline; unchanged75seconds/timeScale1.
Both random seeded games were AI-first; focused forced openings cover both sides.
This is automated UI evidence, not physical manual play. A mulligan raycast fixture
needed a one-frame registration wait; no production layout change was warranted.
An attempted concurrent capture timed out without running; the later screen capture
was inspected after commands completed. Final active14root HearthstoneTable clean,
Play stopped, auto-tickoff, compilationcompleted/falseerrors, Console0errors/warnings.

Current custom impacts/damage splats/power/area effects and incomplete original
summon/death/targeting/inspect/lighting/shaders remain substantial graphics gaps.
No exact-parity approval, standalone build or speaker test claimed. RootHANDOFF
is overwritten in this same checkpoint commit; three unrelated local files preserved
and excluded. High suits this routine correction pass; next recommendUltra and pause
before major original graphics/sequence/shader reconstruction. No per-part approval
is needed for already authorised implementation after Craig confirms that switch.


## 30 November 2026 — original targeting and combat feedback checkpoint

Craig continued after the Ultra switch recommendation, then requested commit/stop
when credits reached3percent. Shared source aiming, original small/medium/mega world
impacts and source damage splats were integrated using only original laptop assets.
Source offsets require Actor-owned SourceNULL, not unconditional Card compensation.
Original shader/mixer/shake/font-raster limits remain explicit; missing6–7 impact
was omitted. First visual showed blank numbers; modern TMP UV0.w truncation was fixed
and corrected -3/-2 capture inspected. Runtime MPB lifecycle/transaction cleanup fixed.
58asset checks, shared targeting3groups, CardDragInput, Core11, Lifecycle and final
all11 feedback scenarios passed. Fresh normal2match attempt did not complete before
stop; do not claim it passed. Editor stopped/autotickoff. See rolling handoff/source
audits for exact evidence and resume steps. Three unrelated files remain excluded.


## 1 December 2026 — supplied screenshot, static layout and exact portraits

Craig restored credits, confirmed High, and emphasized visual fidelity rather than
functional resemblance. He narrowed work to the first two player turns, requested
step-by-step work/plan, supplied Pictures/Screenshots/Screenshot From2026-11-13
13-25-59.png as exact card/placement/green-glow reference, and retained High/Ultra
boundary reminders. Later he requested wrapping up at a sensible point for tonight.

The interrupted normal-match result only said Play mode required after the prior
stop. Fresh ObserveMatchParity(2) passed this resume:2/2,44humanactions, restart/menu
cleanup. Existing related BelweOutline shader-ratio diffs were exactly TMP's derived
A12/13 andC.75; retained/committed as generated compatibility values, not user art.

Reference comparison used real Game view1136x768 (twice568x384), not stretching the
1280x720capture. Width-based Expand had shrunk the board/cards and raised the hand.
Height-matched Canvas+native-camera policy now preserves vertical framing; row
anchors−50/+140bring card scale/positions closer to screenshot. Original board/card
geometry, mana socket, fonts and custom existing fan/motion were preserved. Exact
layout/glow/sequence parity is not claimed. Temporary comparison size restored.

Installed CardDef/type-tree evidence independently demonstrated7wrong prototype
portrait bindings. Targeted tools copy exact original Desktop PNG bytes, save only
those7live CardData artwork refs, and preserve all19other cards/names/fonts/materials.
All7paintings now match exact source identities; provenance/hash/pid/bundle evidence
in Card-portrait-bindings.md/.json. No downloaded/generated replacement game art.

Final clean production compile before tests; targeted authoring succeeded; both forced
3/4openings/four-card raycasts/Coin, both-side placement and NativeCards passed at
reference aspect. Actual full-row before/after captures inspected; final frame uses
ready canonical minions, not normal opening stats. Scene clean14roots, Play stopped,
auto-tickoff, Console0errors/warnings after tests. No fullmatch rerun after this static
layout; focused UI checks cover affected behavior. Next Ultra source halo/shader/
compositor work, followed by original opening sequences. No invented green brightening:
source eligibility/color constants were already correct, missing source rendering is
what differs. No new gameplay/code beyond framing. Rolling HANDOFF in same commit.


## 3 December 2026 — recovered original green ready shader checkpoint

Installed bundle shader blobs contained original DXBC despite dummy exported shader
bodies. Source evidence exposed the wrong maskUV channel, invalid affine UV1 fit,
incorrect assumed blur/composite kernels, omitted original mesh vertex weights and
wrong additive blend. The focused source port and correct body/settled-taunt capture
produce complete halos; source static power mask and original hand mesh are bound.
No original client code was executed.18 actual-shader GPU oracle cases and the
updated hand-state/geometry/input suite pass; same-aspect full-row preview inspected.
Normal first-two-turn visuals/sequences remain next work. Craig requested a commit;
HANDOFF is overwritten in the same main commit. Full details/limits are in
Docs/Recovery/Original-green-highlight-integration.md.


## 3 December2026 — High first-two-player-turn visual review

Normal project opening captured at actual1136x768 using realUI, unchanged75s clock,
normal decks/deal/mana andAI, no modelinjection. AI started; Shieldbearer played on
first human turn; Coin then Warhorse prototype on second. Eligible card/power glows
and unlit zeroATK/sick minions observed. Compressed names, unresolved duplicate rider
portraits and mixed mulligan/native-sequence presentation remain visible. Three
snapshots and detailed review saved; no production changes. Next pause forUltra
source sequence reconstruction; no overall exact-parity claim.


## 3 December2026 — Ultra kept-card exit and GameView repair

Recovered normal ZoneHand .5/.25 outExpo/scaled-time kept-card exit and sourceCoin/
board wait distinction. Installed keep-all phase with existing model boundary and
ownedworld snapshots, futureCoin slotreservation and cancellation/reentry guards.
Enhanced3/4 geometry/lifecycle checks, openingcontracts and ordinarydraw regression
passed. FullCoin/replacement/board choreography remains incomplete; no newmovement
capture before userrequestedstop. Source/integration docs preserve evidence/limits.

Separately requested GameView flood fix: local4K exceeded Unity budget for reported
128MBgraphicsmemory, causing clampedwarning everyOnGUI. SelectedFullHD and checked
clampedfalse plus30freshlive repaints/0warnings, then stoppedPlay/autotick. Reusable
Editor repairtool committed; no game rendering policy or logfilter changed.


## 4 December2026 — ordinary Confirm and proportion-preserving titles

User's Confirm complaint exposed wrongsourceactor: the oldadapter used alternate
MulliganManager/ConfirmButton, not dynamicallyloaded normalMulliganButton. Restored
normal128vertexmesh/runtimepose/scale/textfont/hoverbone. Directworldrender was hidden
byUIhero; nowprojectssourcebody/glyphs intoexistingUI, with originalcolliderinput.
DedicatedConfirm atlas fixes numeric-onlyfontfallback;28usedglyphverticesexclude
TMPsparecapacity. SourceBirth/particleFXremain separate. Freshbothstartercontrol
checks and nativecardinteraction checks passed; sourcebutton screenshotinspected.

47baseline titles switchedfromYstretch tosharedsource typography/uniforminkfit;
preview caughtdescender/longtitleclipping, correctedbeforeinstall. Hashes/border
checks recorded;47originalPNGpaths/GUIDsretained. Coin researchprovedpreConfirm
rigordering; noincorrectpostConfirmpatchinstalled. SeeConfirm-and-title-integration.


## 4 December2026 — persistent Confirm authoring-canvas regression

User found a largeConfirm on every screen after0e6278b. Exactcause was orphaned
DontSave temporaryglyphcanvas from failedauthoring, notrealcontrolvisibility.
Removed1liveEditororphan withoutresetting currentmatch; scan/captureclear, second
repair0. Installer now usesfinally cleanup; dry-runcompiles. Priorcontroltests
missedindependentEditortransient. SeeConfirm-preview-regression.md.

## 10 December 2026 — High mulligan/Confirm visual review

Fresh live layer isolation found blue belongs to the original Button_Floaty2 body,
with transparent legacy input Image and no enabled glow/disabled/world duplicate.
Hiding only body removes all blue, leaving the caption. This does not certify
brightness/composition; appearance remains unapproved. No runtime/scene/art change.
Expanded VerifyNativeMulliganConfirm passed both starters with keep-all/replacement,
card/Confirm raycasts, source hover, menu/deck/restart and global baking-canvas guards.
Actual 1136×768 screenshot inspected; cleanup restored previous GameView, stopped
Play/auto-tick, clean 14-root scene and Console 0 errors/0 warnings. See
Mulligan-confirm-visual-review.md. High confirmed; recommended Ultra and paused for
original material/effect reconstruction. Unrelated four files preserved.

## 10 December 2026 — supplied mulligan reference and source corrections

Craig supplied hs-paladin-mulligan-2.jpg, showing the missing dark board/blue effects,
wider row and absent KEEP labels. Source IL proved settledW/count versus initial
dealW/(count+1), no ordinaryKEEPlabels, desktopoffset0 and persistent mainConfirmGlow.
Corrected these; tiny depth/perspective source mesh render replaces affinebodyUI.
Source ambient values drive explicit multiplicative underlay because current board
shader ignores lighting. Normal framing/sourcepaint/mana preserved. OriginalFOV25
was Mercenaries-only evidence, so no guessedzoom. Source docs corrected erroneous
State4show/mainGlowoff claims and YAMLhex coercion warning. Fresh UI/kept-transition,
6GPUblend cases,3viewport fullcamera/cropped comparisons andambient blend/clip pass.
Actual1240×700 normal3card before/after recorded. Final cleanEdit14roots/Playoff/
auto-tickoff/safeFullHD/Console0errors0warnings. Reference proportions/fullparticles/
source lighting/deal/Coin remain unfinished; no identical appearance claim.
See Mulligan-reference-comparison.md. Recommend High visualreview and pause.

## High visual review after the mulligan source corrections

Craig confirmedHigh, then said the result looks muchbetter. Fresh actual1240×700
seeded3card capture reviewed against supplied620×350reference. Live measurements
show rowcentreY~166 matches but spacing111vs~149, ConfirmcentreY277vs~313 and header
lower/narrower. Detailedapproximatecomparison and source-effects priority recorded
in Mulligan-high-visual-review.md. No runtime/asset/scene change. Play stopped,
viewport restored, auto-tickoff, clean14roots/Console0errors0warnings. Craig doesnot
need individualUnitylaunchannouncements. RecommendUltra/pause for banner/Confirm
sourceeffects. Prior implementation tests were not unnecessarily rerun.

## 11 December2026 — original mulligan banner/Confirm effects

Ultra authorized. Original scrolling banner glow+3nativePS, ConfirmEcho1.5speed/
State4.2wait/captionlinear.4fade+3nativePS integrated without layout/rules changes.
Recovered original DXBC and AnimationPlaythrough IL proves immediate Finish rather
than clipblocking. Corrected billboard double-transform found in firstpreview;
explicit world bake now guarded. CroppedHDR/coverage/depth adapter retains original
paint/curves/modules; ownedresources cleared.12GPUmath,depth,2starters/2viewports
lifecycle and existingmulligan/keptflow checks pass with limits in integrationdoc.
Final cleanEdit14roots,Playoff,autotickoff,safeFullHD,currentConsole0/0. Original
SoundDef hookup/fullopening/proportions remain. RecommendHigh/pause forreview.

## 11 December2026 — High effects reference review

Fresh1240×700normal3card captures show newbluebanner/Confirm effects, no obvious
quadbackground or earlierbillboardstreaking. Composition remains main gap; earlier
row/header/controlmetrics retained unchanged. Reference localJPEG missing; attached
image/earlierbounds used, no newreferencepixelmeasurement. No productionchange.
Recorded Mulligan-effects-visual-review.md; cleanEdit14roots,Playoff,autotickoff,
FullHDrestored,currentConsole0/0. RecommendUltra/pause for sourceviewport/projection.

## 11 December2026 — mulligan projection/layout correction

Source48DLLaudit found no ordinary4:3runtimeoverride; PopupRootpass notboardfit.
Explicitreference-derived4:3widthframing+2%headeranchoring now fixesgroup size/
placement usingdisabledprojectioncamera, preservingnormalboard/drawcamera and
originalassets/effects. Cachedmeshdata fixesnonreadablePlaypreview error; invalid
cacheinjectionguarded.6layouts/bothstarters,confirm/mulligan/kept/effect regressions
pass. Actualreferenceaspect capture tracked; cleanEdit14roots/Playoff/autotickoff/
safeFullHD/currentConsole0/0. HistoricalPipelineerrorsretained. Seeprojection
integration/sourceaudit. RecommendHighreview/pause; not exactclientcamera recovery.

## 11 December2026 — High corrected-layout review

Fresh1240×700normal3card capture confirms substantially closercomposition with
header at top, wider/larger row and lower/largerConfirm. Sourceeffects retained.
Earlier spacing/Confirm/header measurements document improvement; residual~8pxX,
finish/haze/goldenvariant differences not guessedaway. Reference attachment/prior
bounds used (localJPEGmissing). Menucapture discarded andrecapturedcorrectly.
No productionchange; reviewdoc saved, cleanEdit14roots/Playoff/autotickoff/FullHD/
currentConsole0/0. RecommendUltra/pause fororiginalopening/deal/Coin sequence.


## 12 December 2026 — original opening deal and Coin checkpoint

Craig selected Ultra. Recovered ordinary initial-deal poses/cadence, canonical
physical Coin hierarchy, source shader programs and GAME_005's exact ordinary
Card_Hand_Ability_SummonIn binding. Safe owned adapters evaluate explicit original
curves; no client scripts or mixed AnimationClip sampling execute. Kept movement
and Coin/board timing run concurrently, with rules/clock behind completion.

Production compile,21 independent Coin shader GPU cases and normal both-starter
opening/identity/count/pause/cancellation/resource checks passed. Updated older
focused tests compile but were NOT rerun live. Actual1240x700 second-player flip
capture exposed moving-card world Canvases BELOW the ambient overlay, making
cards too dark. This remains an unfinished visual checkpoint, not exact parity.
Craig requested save/commit/stop for credits before this repair. Original settled
mulligan framing remains. Read Opening-sequence-integration.md and HANDOFF.md.


## 12 December2026 — moving-card ambient layering repaired

World-space card Canvases previously rendered before the overlay ambient graphic.
NativeMovingCardStage isolates moving cards into an HDR/stencil capture and paints
only that pass above dimming, preserving native TMP/masks, perspective UVs, source
poses/curves and settled framing. Friendly/opponent draws, kept exit and Coin card
use owned stages; no board image/geometry captured. Ambient sibling moved below
both persistent hands to prevent a darkening jump at snapshot handoff.

9 numeric cases across3viewports compare15,945 original layer/TMP/back vertices
against independent source projection. Bothstarter opening/kept/draw/Confirm and
6layout/effects suites pass; after final siblingchange the numeric and bothstarter
kept suites reran/pass. Threecard interiorRGB regions remain exactly unchanged
when ambient toggled; board changes. Fresh normal1240x700flip/kept/Coinreflow
captures inspected. Console0errors0warnings, clean14roots, Playoff/autotickoff,
safeFullHD restored. No build/fullmatch/audio/performance/clientparity claim.
Offscreen straight-alpha edge coverage remains explicit compatibility limitation.
Recommend High review/pause. See Moving-card-layering.md and rollingHANDOFF.


## 12 December2026 — High moving-card visual review

Seven fresh normal1240x700 phase captures inspected: initial deal, both starters
before/after kept-card release, Coin near/following its handoff. Bright card fronts
and persistent hands remain consistent; no obvious sampled brightness/size/position
snap. Paused phase samples are not real-time video or client parity certification.
No production changes; implementation73363c7 retained. Next Ultra comparison of
translucent edge coverage recommended. Clean stopped Editor/14roots/Console0/0,
auto-tick off, TimeScale1 and safeFullHD restored. See Moving-card-High-review.md.


## 12 December 2026 — source startup, hub and collection rebuild

Craig replaced the translucent card-edge investigation with a complete intro/menu
presentation rebuild. Read-only audit found the old camera-only hub and Mercenaries
collection background. Original Box states/FSMs/IL establish closed startup,
HUB_WITH_DRAWER and OPEN as distinct sequences; login/download readiness is replaced
by a disclosed local ready callback after the source startup spell. No source
client code or AnimationClip event execution was enabled.

Recovered the missing *_cm_* bundle family plus its complete260-bundle CAB closure.
A217-file visual-only closure now supplies the actual collection manager/book/page,
tray, row, arrow and button geometry. Source desktop4x2 layout, card-slot math,
current-page offset and scroll/text/arrow anchors are projected into existing UI.
Source unlit/multiply compatibility retains original art but does not certify
original shader/lighting/compositor equivalence. Dynamic cover and captured page-turn
dependencies remain unbound; no substitute art or motion was added. See Menu-rebuild.

FrontEndController gates direct as well as UI requests and generation-invalidates
canceled leave callbacks. Source OPEN finishes before entering a match/collection.
Save key/JSON/card identity/validation remain unchanged. Only collection entry/row
prefabs changed; shared TableCard, core/gameplay, native board/mulligan/moving-card
production code stayed untouched. Original source button hover/press/audio is wired;
source material swaps/highlight rendering remains incomplete.

An initial fixture adaptation waited for a scaled menu return while frozen; its
cleanup now resumes time before that wait. A new MaterialPropertyBlock field
initializer was caught by Console review and moved into runtime playback. Fresh
startup/frontend/collection reruns after that fix had no new warnings/errors and
actual Console0errors0warnings. Nine moving-card projection cases/three viewports
(15,945 source vertices) and complete both-role opening/cleanup/cancellation checks
passed in this session. These are preservation checks, not exact client visual
approval. Full final verification/stopping state is in the containing HANDOFF.

Craig continued after the Ultra recommendation; actual UI effort is uninspectable.
High is recommended for the new visual checkpoint. Keep the rolling handoff in the
same main commit. Four pre-existing unrelated files remain preserved and excluded.


## 12 December 2026 — physical Coin occlusion over the fourth mulligan card

Craig's High visual feedback identified an obscured fourth card. Reproduced at
FullHD in a normal second-player opening. Original shader depth state and640 body
vertices prove the settled physical Coin is farther than that card; the isolated
UI surface incorrectly painted it in front. NativeOpeningSequence now puts it
behind cards after source BonusDealAge4.47, retaining initialflip and restoring
later Summon order. Confirm does not briefly expose Coin above the kept cards.
Source motion/poses/scale/camera/model remain unchanged. First branch/reset preserved.

VerifyCoinSurfaceOrder passed all phase/depth/order/reset checks. Actual44,460px
fourth-card name/details region is identical with correct Coin versus hiddenCoin;
forcedforeground control changes30,876px, then restored order matches exactly.
No fixture saved. Source evidence, code boundary and validation limits are in
Coin-overlap-source.md and Coin-occlusion-fix.md; final regressions in HANDOFF.
Menu checkpointad7d0df is pushed; this repair is a separate main checkpoint.
High remains appropriate for review; Ultra next for complex source reconstruction.


## 12 December 2026 — High frontend review and collection-label input

Nine fresh actual1240x700/1200x900 phase captures reviewed startup, hub, hover,
leave, collection, return and narrow framing. Found visible My Collection text
outside its mesh hitbox with raycasts disabled; enabling source-anchored label
raycasts routes events to its existing parent Button without changing geometry/
layout/motion. Updated verifier clicks through that label and checks both centres.
NativeMenu passed FullHD fresh startup and narrow returned hub; FrontEnd exact
persistence/composition/reset passed. Console0errors0warnings, stopped clean15roots,
FullHD restored. No match/core/art/scene changes.

Review exposed empty black interior during doors opening/closing, narrow collection
black gaps, missing original Play selector, blank hub slots and source text/material
limitations. Source reconstruction is next, with Ultra recommendation/pause. Full
evidence/limits and representative images: Docs/Recovery/Frontend-High-review.md.


## 13 December 2026 — source collection scene order and desktop camera

Read-only original IL establishes LOADING ignores camera/drawer, waits changed box
parts, then collection readiness plus source .15s loaded delay precede OPEN. Return
retains collection until every box effect finishes; hub/collection has no loading
fade. Reconstructed that ordering with existing original book/page/tray geometry,
separate preview/background camera ownership and generation cancellation. Hidden
collection direct actions now reject mutations. A review caught doubled return
audio from OnEnable plus explicit return; the callback now attaches once.

Source desktop camera stays at20.7FOV and normal bones; alternate aspect bones are
phone-only. Removed unsupported16:9 Expand FOV from menu/collection. Actual1200x900
capture now fills vertically while controls remain on screen. No art/curve/pose,
shared match prefab or core/gameplay change. Final scene edit is one reference;
installer-generated ID churn was removed before verification.

Handoff tests passed1240x700/1200x900; menu passed narrow then FullHD fresh startup;
collection bounds/raycasts passed both sizes; exact saved deck/composition/actual
opening and reset passed. Six frozen phase captures inspected, sampling clock and
viewport restored. Final clean15roots/stopped/auto-tickoff/Console0errors0warnings.
Transitional overlay cards/text remain absent pending original page compositor;
cover, Play selector, footer/text/material/effects still incomplete. See
Menu-content-handoffs.md and Menu-transition-source for evidence and limits.
High is next for visual review; Ultra again before dependent source reconstruction.


## 13 December 2026 — High content-handoff visual review

Twelve actual1240x700/1200x900 captures reviewed early/late OPEN, five-card unsaved
collection, page2, return and hub. Geometry/FOV improvements hold; late OPEN remains
bare then overlay content appears together, and return removes content immediately.
Broad rectangular black bands during return were understated by the previous small-
border wording. Preview arrows also retain stale page2 state until settled Render.
Footer/row contrast/hub labels and immediate page changes remain gaps.

Live complete-open versus active collection camera projections match at three world
anchors with0px max error at both sizes; inactive cached-aspect diagnostic discarded.
Collection bounds/raycasts/navigation/removal/lifecycle/preferences rerun both sizes.
No production/scene/prefab/asset/motion changes. Next Ultra/pause for original page
compositor/backdrop/current preview state, then cover/page turns and Play selector.
Full review/limits: Menu-handoffs-High-review.md.

## 14 December 2026 — visible collection through both door transitions

The review at 3bae4b6 caught an empty page until the camera switched. The frontend
now prepares the correct page, arrows and draft before opening. A depth-tested copy
of the current cards, text and deck rows stays with the book through the switch and
return. Original button text anchors keep labels clear of the opaque controls.
A bounds check exposed a roughly three-pixel tray offset at 1240×700. Measuring
the whole projected rectangle fixed the error, including for scrolled rows.

See the paired Game views in Docs/Previews/Collection-open-{before,after}.png
and Collection-return-{before,after}.png. Startup graphics and the black bands
remain unresolved. Craig limited this pass to finishing and verifying the prototype.

## 14 December 2026 — closed-box startup

The original startup camera was playing over dark unlit paint with a disabled
second disk material, invisible particles and unsampled _TintColor channels.
TheBox drawer CLOSED branch in BoxDrawer.UpdateState (IL 0015–003c) also
deactivates the drawer. Back-face culling for Hero/Unlit/Unlit_Texture removed
the two long inward-facing panels without editing their geometry.

Read-only inspection of the local box shader bundles established the BoxRing
rotated base UV and luminance-dependent overlay, plus Self-Illumin_Diffuse
point attenuation and ambient term. StartupPaint uses the two active point
lights from TheBox LightTable DEFAULT. Existing shader adapters handle the
authored cloud scroll and particles. Startup_Hub keeps the logo and separate
ring quad hidden. No new art or replacement motion.

Matched 0.70 and 3.50 second Unity captures are in Docs/Previews/Opening-*.
Fresh startup verification passed, including restoration at the hub. No
same-version original client screenshot was available for pixel comparison.

### 14 December 2026 — Tavern splash before the closed box

The 4d0bb3a startup began at the wooden box. The supplied LoadingScreen atlas
contains the earlier doors in its top 1024 × 576. The local SplashScreen
sequence provided a two-second wait and half-second linear fade. These phases
now run once before the box camera advances. Logo animation and glow bindings
remain unresolved. Fresh Unity startup passed through the hub. Compare
Docs/Previews/Opening-0700-after.png and Docs/Previews/Tavern-opening.png.

### 15 December 2026 — English title and tavern lighting

The supplied LogoAnimation and LogoImage prefabs select UI_Logo_enUS_mesh
and the English region of Logo.png. The title uses the PegUI projection
centred at z=256 with orthographic size 128. The four emissive quads come
from SplashScreenV2. Their coordinates are relative to the wide door mesh
so the existing door crop and the light planes move together. Two materials
reuse the project's additive shader with per-image alpha.

LogoAnimation.Job_FadeLogoIn supplies a 0.5-second easeInCubic before the
previous hold. SplashScreen.FadeGlowsIn and FadeGlowInOut supply the two
one-second linear rises to 0.4 and one-second falls, staggered by one second.
The local sequence does not wait for client login. Fresh startup and a
separate 4:3 interruption check passed. See Docs/Previews/Tavern-title-*.png.

### 15 December 2026 — Mid-gold HearthClone lettering and local Game view

Craig approved mid gold for the custom C and L after comparing shades. Their
artwork and backing were transferred from the approved proof to a transparent
atlas using the source projection and bilinear sampling. The registration mark
was omitted. Keeping the original TavernTitle.png separate preserves recovery
and lets the installer restore the approved version without the external proof.
The runtime still uses one title layer. See Docs/Previews/HearthClone-mid-gold.png.

The local Game view was back on 4K UHD. Unity reported 128 MB and repeatedly
clamped the target to 1121.736 × 630.9764. Selected Full HD before temporary
captures and saved the fitted Game view locally. Fresh startup passed at
1240 × 700 and 1920 × 1080. Full HD was unclamped with zero warnings after
restoration. No changes to game resolution, graphics quality or log filtering.

### 16 December 2026 — Disk aperture and desktop tray

At 0.20 s the turning disk exposed the camera clear colour through both
the frame and tabletop. The recovered black quad cannot supply painted
detail. BoxGlowInside1 has zero intensity and the recovered flash belongs
to the tutorial. For the offline closed lid, InstallNativeStartup connects
TheBox_TableTop_mesh rim vertices 1, 94, 202 and 210 across the opening.
The runtime uses the tabletop's own UVs, normals, material and light block.
This is a compatibility choice. The collection still needs the opening.
The fixed-step 1920 × 1080 comparison at 0.20 s went from 57,706 pure-black
pixels to zero within a 207 px radius around (960, 450).

Box.ApplyBoxDressingMaterials assigns the lid paint to the desktop drawer.
BoxDrawer moves to the desktop bones by position. The tray now uses that
paint and its own orientation, and stays hidden at the zero-time handoff.
The empty PackCount_mesh is hidden following PackOpeningButton.SetPackCount.
The recovered open bone places the front lip near the bottom of the screen
at both 16:9 and 4:3. No extra camera or drawer offsets were applied.
See [matched Unity frames](Docs/Previews/Disk-drawer-comparison.png).

### 16 December 2026 — Main menu lettering

The supplied desktop TheBox already draws all four TheBox_Top button faces.
Box.SetupButtonText maps SecondButton, ThirdButton and FourthButton to
GLUE_BACON, GLOBAL_ARENA and GLUE_GAME_MODES. The supplied enUS tables
resolve those to Battlegrounds, Arena and Modes. The original m_TextMesh
widths are 9.81, 9.77 and 6.8 with a shared height of 1.15. Each anchor
is under its own button visual, separate from download covers.

Belwe_Outline.ttf in the supplied box export and the project's Belwe.ttf
have matching glyph and metric tables. Only the font header table differs.
Using the first row's existing TMP atlas and gold outline kept the four
rows consistent and left the interactive buttons alone. The new captions
do not receive pointer events. The verifier checks their original faces,
alignment, visibility, single-line fit and absence of button bindings.
See [matched Full HD crops](Docs/Previews/Menu-rows-comparison.png).

## 16 December 2026 — Classic box and lower drawer

Craig chose the older four English names and the complete drawer in
600px-Main_menu.jpg. The modern English string table described above targets
another version. The reference supplied the names and layout measurements.
It is never displayed in the game.

TheBox_TrayPacksCardsV2 and its three additional meshes came from the supplied
Box-complete-source export, essential_base_global_shared-mesh-0.unity3d.
The earlier PackCount mesh is already in the project. The normal top atlas
samples blue fabric across V2's button UVs. TheBox_Catchup_PC from the
desktop Texture2D export contains the matching two button faces there.
The source manifest includes the five original files. A separate extraction
reproduced them and their metadata exactly, with the same 144 prior records.

TheBox_Top paint on all four disk faces and the source enabled colour
restore the cream and brown contrast. The original Belwe atlas serves both
the disk and the outlined lower captions. The drawer material settings,
text offsets and medallion placements are visual fits to the reference.
The position of the source drawer bone still follows the installed motion.
Disk lettering can appear before the drawer bounce ends, while clicks stay
locked. No offline Shop, packs, quest or alternate mode behaviour was added.
See [the 16:10 Unity comparison](Docs/Previews/Classic-box-comparison.png).

## 17 December 2026 — My Collection presentation

The first page had a grey cast. The compatibility shader multiplied the
PageA paint by 0.5529412 from Custom/BasePage and discarded its cutoff.
Use an untinted multiplier and the source alpha threshold of 0.5 for this
page in Tools/InstallNativeCollection.cs and the corresponding compatibility
material. This is a visual fit using the same asset. The original shader
has not been reproduced.

The count recess previously carried the Clear control as a second line.
It extended into the bottom bevel. A separate instance of the original
bracket beside Save Deck now follows the projected Clear hit area. Hide
the crafting bottle, which has no role in deck selection. The deck nameplate
and list use the existing Belwe lettering. The empty hint disappears on
the first selection. The page indicator uses the source horizontal anchor
in the footer, below the per-card copy counters.

Resizing an open collection exposed stale CanvasScaler measurements.
Refreshing the canvas before projection on a size change fixed the offset
labels, controls and rows. A 30-card draft at 1920 × 1080 produced the same
PNG before and after a round trip through 1200 × 900. See the
[empty and populated comparison](Docs/Previews/My-Collection-comparison.png).

## 17 December 2026 — Collection card frames and stat rims

The metallic sword and health rim were present in the original RGB data.
Unity's alpha-as-transparency import extended the colour under the effect
mask, visibly smearing gold across the sword. A live original-RGB test
confirmed the cause. Dedicated imports keep the mask and filter the atlas
at book scale. The spell frame now uses the existing school submeshes and
anchor where applicable. See [the Unity comparison](Docs/Previews/Collection-card-frames.png).

## 17 December 2026 — Collection book and filters

Craig supplied a desktop collection screenshot and requested the book detailing,
class tabs and filters only. Keep Clear Deck and Save Deck in the footer. See
the [before and after Unity captures](Docs/Previews/Collection-book.png).
The screenshot guided alignment and exposure. It is not part of the renderer.

The existing stage contained the class tab template, cosmetic tabs, both footer
rails, the search clear mark and the empty-result art. Its header had zero
alpha in the generic particle adapter. NativeCollectionBook uses per-renderer
properties to select the original header cell and icon UVs, restore the header
opacity and match the parchment lighting. The 12 tabs use the original
ClassTab scales. The 1080-high reference projection fits the two deck actions
by moving both rails into the unused set-selector space. Search uses TMP on
the settled input canvas. The book owns the other labels in world space.

Four ManaSort meshes and metadata came from the existing local Collection-source
export under initial_base_global-1982ed8a-mesh-0.unity3d. The meshes match the
export byte for byte. ManaSortSingle and ManaSortDynamic supplied the socket
and gem poses. The collection reuses the project's ManaGem, DeckTray_CardBars,
GenFX_Gem_Mana_D, ArrowsCardCounts and two hand shadow masks. After a fresh
stage install, run Tools/InstallCollectionBook.cs in clean Edit mode to bind
the loose references. No export or client assembly is needed at runtime.

Class assignment follows the identified source IDs in Current-card-parity-source.md.
The red badges count distinct known cards. Selecting a class or mana twice removes
that filter. Search matches names and descriptions. Remaining draft copies use
x2, x1 or x0. All filters reset when reopening. No class restrictions have been
added to deck composition.

## 17 December 2026 — My Collection copy badges

The inherited bold style crowded the lower edge of each count frame.
NativeCollectionBook now uses regular Belwe on the visible collection copies.
The original narrow frame is taller and its top shares the card shadow.
This only changes presentation. [Before and after](Docs/Previews/Collection-copy-badges.png).

## 18 December 2026 — My Collection navigation

The original arrow anchors put the left arrow against Ancient Colossus's
attack icon. PlaceArrow derives the vertical midpoint from both rows of
slots even when the lower row is empty. Project uses the scaled geometry
for input. The class strip previously started six reference units outside
a 4:3 viewport. The inset now comes from the spare space between tabs and
also applies to their click targets. [Unity comparison](Docs/Previews/Collection-navigation.png).

## 18 December 2026 — My Collection card details

[Before and after](Docs/Previews/Collection-card-details.png). The small
attack and health text came from TMP fitting the original UberText boxes.
Roomier boxes preserve the gem pivots. The rules keep the original text
and emphasis with tighter Franklin Gothic spacing. The recovered Ally
prefab uses the silver fitting from Card_Inhand_Minion_Warlock under the
ribbon. The corresponding space on Card_Inhand_Generic is empty.
The original common and rare materials share GenFX_clouds03 and the
attack gem's scroll settings, with their own tint and atlas offsets.

The local database maps EXPERT1 to HallOfFameIcon (CS2_231, EX1_405,
EX1_275 common and CS2_028 rare) and RETURN_OF_THE_LICH_KING to RLKIcon
(RLK_843 common). The original set icons come from essential_base_global
texture 3 and initial_base_global-4bbced1c texture 4 respectively.
The six free BASIC variants have neither marking. The study's generic
spiral was showing through two of these cards. Unmapped prototypes keep
plain text panels until their identities can be verified.

## 18 December 2026 — My Collection lettering

[Unity comparison](Docs/Previews/Collection-lettering.png). Stat height was
already close to the reference, so only the Belwe fill and outline weights
changed. Wider description boxes alone left a single word on Frostbolt's
last line. The book now keeps short final phrases together and reduces
Franklin Gothic's added bold spacing locally. The collection verifier
compares rendered words with the card descriptions and checks the line
breaks on Mage Pupil, Frostbolt and Blizzard.

## 19 December 2026 — My Collection reflections and stamps

[Matched Unity crops](Docs/Previews/Collection-gem-lighting.png). The local
Collection-source/bundles-closure/essential_base_global-shader-0.unity3d
contained the compiled passes. The exported placeholder shader text alone
did not establish the blend. The DXBC instructions and parameter bindings
were inspected with the helpers in Tools/PrepareOriginalHighlightEvidence.py.

- Hero/Diffuse/DiffuseAlphaMaskScroller (9099378368919310605) samples the
  cloud red channel with the original mesh UV, scale and time. Gem alpha
  masks that sample, with a 1.5 factor and the recovered tint and intensity.
  Only the atlas sample gets the rare material's 0.5 offset.
- Custom/Card/Unlit_2Texture2uv (-1982294586754922726) multiplies the
  secondary paint by its tint and blend intensity, then uses that result's
  alpha to interpolate between the original and multiplied parchment.
  The previous full-panel multiply tinted the areas outside the stamp.
- The collection materials have white global tints and zero lighting blend.
  The compatibility pass evaluates paint in display space and treats the
  cloud channel as a scalar in the linear renderer. Applying the display
  conversion to the cloud too produced an overly broad silver highlight.
  The original atlas and Hall of Fame icon use a single level. The RLK
  icon retains nine levels. No source image was edited or added.

## 20 December 2026 — My Decks in My Collection

[Unity before and after](Docs/Previews/Collection-My-Decks.png). The old entry
path put the saved 30 straight into the draft, so the book showed depleted
copies. Browsing now leaves the draft empty. A tile loads a copy, New Deck
or a book card starts a fresh draft, and Save Deck commits and selects one
slot. The existing single-deck file loads as slot zero without a rewrite.
The other slots are stored in order around the selected index. When a
payload cannot be loaded completely, the next explicit save also preserves
the original string under HearthClone.SelectedDeck.v1.recovery.

Tools/InstallCollectionDecks.cs takes the AssetBundles directory from the
local Collection-source/complete/ExportedProject/Assets export. It bakes
the Desktop DeckTraySection frame, hero UV transform, name gradient and
door trim into NativeCollectionBar layers. It also uses the existing
Button_NewDeck meshes and texture. The three added PNGs match the local
export byte for byte. The browser reuses the editor's projected scroll
area, mask and world canvas so the original doors cover both states.
Tile proportions follow Craig's screenshot. The game has one player hero,
so deck names are numbered and all portraits use the existing Mage.

## 20 December 2026 — My Decks lighting, trim and scrollbar

[Before and after in Unity](Docs/Previews/Collection-Deck-Trim.png).
DeckTrayInnerShadow already held the source multiply pass, but its original
queue of 2450 applied it before the world-space tiles. A browser-only
material instance moves it after those tiles. The card editor retains the
previous material. The existing DeckTrayV3_ScrollBar mesh has two painted
faces. Hiding the mesh exposed a second groove in the underlying tray.
Use the local Z rotations at 0.25 seconds in DeckTrayScrollBar_FlipBlank
and FlipScroll (180 and 0 degrees) to show the right face. The recovery
evidence is in the local Collection-source complete export under
initial_base_global-1fbc9c0f-prefab-2.unity3d. This change only selects
the end poses. It does not add an animation.

DeckSlotTrim.shader narrows the partially transparent edges of the original
decktraydoor_trim texture in the linear UI renderer. The alpha curve was
tuned to the supplied screenshot. The texture, tint, UVs, gold frame mesh,
portrait, and input bounds stay unchanged. Tools/InstallCollectionDecks.cs
binds the material only to the empty slot when regenerating DeckTiles.

## 21 December 2026 — Phase 1 batch 3, deck migration

CardData.deckId was seeded once from each of the 26 playable asset GUIDs.
Keep it through renames, moves and later source ID corrections. Preserve the
original asset name in legacyDeckName for v1 resolution, including prototypes.
Give new collectibles a unique deckId before adding them to the pool. A copied
asset needs a fresh ID and must not claim the original's legacy name.

DeckArchive reads the active v1 cards and inserts them among the other slots
at the saved index. The first explicit Save Deck writes version 2 to a new key.
The old primary and recovery strings remain available. Unresolved legacy slots
retain their data for later resolution. The loader uses the project's existing
Newtonsoft JSON package to validate each slot independently. A missing selection
requires a second Play press for a random deck. An ordinary first run still
starts a random match on the first press.

Before replacing a damaged v2 save, the writer preserves the original payload
under the v2 recovery key or the next free numbered suffix. If the primary
cannot be parsed, readable backups are offered for explicit selection. See
Tools/VerifyDeckMigration.cs for disposable migration and retry scenarios.

## 21 December 2026 — Phase 1 batch 4, Linux area spell dependency

The clean Linux x86-64 build of the 489387c game with a lookup probe included
URP Particles/Unlit and returned a supported shader on OpenGL Core. P1.4 was
a packaging risk here. HearthstoneTable and NativeBoardStudy now reference
URP's transparent ParticlesUnlit material directly. InstallMageSpells uses
the same reference. Creating runtime materials from the referenced shader
retains the previous alpha blend defaults and leaves the package asset alone.

AreaSpellAnimator advances setup and delayed animation inside a guarded
iterator. It releases the cast's held views, overlay, camera and render
texture after failure or normal completion. A missing particle material
skips presentation before taking any holds. PlayerHand and the ordering
of the two sides' callbacks are unchanged. P2.3 remains separate.

## 21 December 2026 — Phase 1 batch 5, match presentation lifetime

PlayerHand still dispatches CardResolved then CardPlayed. Player Two now refreshes
the board at the end of its CardPlayed handlers. AreaSpellAnimator can hold a
lethal view and capture both hit positions before the refresh removes dead entries.
The refreshed board remains available to the next action in the same AI turn.

EffectTester raises MatchReset before applying fresh mulligan visibility.
NativeHeroDeathPresentation restores the previous hero and labels while keeping
its face bindings available for replay. NativeBoardPresentation restarts the
active corner and chimney components through their existing cleanup and startup
hooks when RandomBoardTheme reuses an enabled board. This avoids toggling
the whole board, camera or other presenters.

NativeTurnTimerPresentation keeps the timeout actor while its one-shots or
AfterSmoke are active, even during an AI queue with no running decision clock.
The fuse loop still fades. Menu disable and match reset dispose of the actor.
No turn rules, source durations or saved-deck preferences changed.

## 22 December 2026 — Phase 1 batch 6, performance baseline

The [Linux workload](Tools/Profiling/README.md) isolates its probes and deck preferences in disposable exports. The [report](Docs/Recovery/Phase-1-performance.md) records two development-player runs, a release timing cross-check, Editor collection timing and measurement limits. Repeated deck edits rebuilt both UI hierarchies. Scrolling did not. Use that distinction for batch 7 comparisons. This checkpoint leaves production behaviour unchanged.

## 22 December 2026 — Phase 1 batch 7, collection and hand refresh

[Matched Linux runs](Docs/Recovery/Phase-1-optimisation.md) measured median 21st-card edits near 6 ms, previously about 51–52 ms. Draft changes keep unaffected cards and rows. Paging retains at most one extra page until the book closes. This increases the open editor's object count and reduces the count after returning to the menu. Matching hand views survive repeated refreshes while new copies, reordered hands and changes in concealment still rebuild. Forced refresh medians fell from 14–16 ms to about 6 ms. Camera costs did not justify changing the presentation. No asset, deck format or gameplay rule changed.

## 22 December 2026 — Phase 1 batch 8, historical authoring safeguards

The [tool guide](Tools/README.md) supersedes the prototype installation chain. Ten retired scripts remain as text with a compile-time refusal. All 33 remaining scene writers use the Editor-only HearthSceneAuthoring checks and a targeted save. Five broad rebuilds require explicit opt-in. The menu and collection preparation scripts now validate in memory by default and can publish candidates only to new external directories. No automatic import or project-wide rebuild is needed.

The seven Python tests passed. Both complete original exports reproduced all 149 menu and 217 collection records. The 732 candidate asset and metadata files matched the installed copies byte for byte. Both manifests and configurations matched after sorting the file and material lists by GUID. A disposable Unity 6000.6.9f1 Editor compiled the scene writers and passed the clean preflight, manifest, wrong scene, dirty scene, additive scene, save target and regeneration refusal checks. All 1,050 monitored scene and native menu/collection files retained their hashes. No successful installation, visual review, Play mode or deck access was needed.

## 22 December 2026 — Phase 2 batch 1, card database foundation

The [database](Docs/Recovery/Phase-2-card-database.md) indexes the existing playable scene references once. This keeps the archive, collection and match setup on the same roster and avoids a second copy of each card's rules. The 11 established source IDs matched exact collectible records in the local DBF export. Typed print data now drives class filters and the five set and rarity markings. Invalid or ambiguous prints cannot override saved deck identity.

The new VerifyCardDatabase fixture pins all 26 permanent IDs and frozen aliases at `5397907`. Both save versions loaded in order even with a reversed pool and conflicting print data. The 15 unresolved prototypes keep their old identities and remain playable. Excluding them would leave only 22 identified copies for a 30-card deck. No scene, original artwork, gameplay rule or deck format changed.

## 22 December 2026 — Phase 2 batch 2, prototype evidence

The [15-card review](Docs/Recovery/Phase-2-prototype-review.md) found no matching collectible names. Murloc matched two noncollectible records only. Ancient Colossus and Shielded Guardian matched the cost, stats and simple abilities of War Golem and Sen'jin Shieldmasta respectively. The names, multiple print choices and unrelated portrait bindings leave the identities unresolved. The review traced all 13 original backing textures and compared the local DBF export with both CSV views. All 15 remain playable with their existing deck identities. This checkpoint changed documentation only.

## 22 December 2026 — Phase 2 batch 3, replacement and saved-deck design

The [proposal](Docs/Recovery/Phase-2-replacement-design.md) keeps published definitions available for saved decks and limits additions and random decks to a separate active list. Each authentic addition gets its own permanent identity. The [15 candidate prints](Docs/Recovery/Phase-2-candidate-evidence.json) preserve the current minion and spell counts. War Golem and Sen'jin Shieldmasta are the suggested first pair. No substitutions are approved by this design.

A disposable Unity Edit mode probe demonstrated both failure modes. An active-only archive lost access to the selected prototype deck. An unrestricted archive allowed retired cards in a new slot. The proposed per-slot limit needs enforcement when saving as well as in the UI. The probe checked the existing archive with synthetic additions and in-memory data. This documentation checkpoint changes no runtime behaviour.

## 23 December 2026 — Phase 2 batch 4, active cards and saved decks

The [compatibility implementation](Docs/Recovery/Phase-2-deck-compatibility.md) separates published card identities from the cards available for additions and random draws. Both frontend scenes retain all 26 active references in their previous order. No card was replaced. DeckArchive limits each retired card to the copies already in the destination slot. An edit that would remove copies requires a review tied to that draft and preserves the original save before writing. The v1 keys, v2 format and permanent IDs are unchanged.

Disposable tests exercised 41 definitions, 27 slots, migration, interrupted writes, retry and stale sources. A reduced 15-card list exposed clipping in the removal total. The tray now shows a numeric total under Cards to remove. The rerun passed review, cancellation, confirmed backup, mixed deck play, opponent composition, short-pool rejection and Play Again. The normal roster passed frontend, collection, opening, mulligan and moving-card checks. An isolated Linux build passed archive and collection checks.

## 23 December 2026 — Phase 2 batch 5, readiness for Phase 3

The [readiness review](Docs/Recovery/Phase-2-readiness.md) found the existing database ready for shared rule validation. All 26 identities, aliases and authored rules matched the Phase 1 baseline. Five isolated Unity checks passed, including the migration and simulated retirement cases. An independent probe found that direct card, attack and power calls accepted actions for the other player during Player One’s turn. Armor Up also succeeded directly with the opponent dead. Normal input checks and the AI lethal guard are separate. This makes turn ownership and game-over checks the recommended first Phase 3 work. No runtime, roster, save or presentation change was made.

## 25 December 2026 — Phase 3 batch 1, shared turn and game-over checks

The [Phase 2 probe](Docs/Recovery/Phase-2-readiness.md) reproduced four actions that bypassed the input checks. Each board now consults its one started TurnManager. PlayerHand, Combat and HeroPower require the live turn owner before mutating the match. AIController checks before choosing targets or removing dead minions. Defeating either hero closes actions immediately. GameManager commits the win or draw once, cancels a pending AI handoff and keeps the result final even if health later changes. Play Again creates a new board.

All four direct calls were rejected on the original probe. The permanent [rules](Tools/VerifyCoreRules.cs) and [lifecycle](Tools/VerifyGameManagerLifecycle.cs) tests cover both seats, pre-start and off-turn rejection, legal actions, one-time events, wins, draws and AI lethal. Older isolated tools now start the intended turn. Live spell checks and previews reuse the actual match context. An automated UI match reached the AI win on turn 15 and returned to the menu cleanly. The isolated Linux build passed both seats and area spell handoffs. No deck, roster or presentation assets changed.

## 25 December 2026 — Phase 3 batch 2, legal card and End Turn hints

[Finding P2.6](Docs/Recovery/Phase-1-code-review.md#p26--the-ui-can-suggest-an-unavailable-action) came from two different affordability checks. PlayerHand.HasLegalPlay now shares the initial checks and target rules with PlayCard. Both hints and AI candidate filtering use it. A legal area spell can still be strategically unhelpful. Dragging, exact drop validation and AI preferences stay separate. Manual Player Two uses the existing playable button face so the same indication can be seen after the handoff.

The Editor and isolated Linux player confirmed the empty Cone of Cold and full-board minion cases. The original hand view updated as targets changed. A usable power, ready attacker or legal empty-board spell kept End Turn from recommending a pass. The Linux player reported zero managed bytes over 10,000 warmed-up empty-board Cone queries. This measurement covers the query alone.

## 26 December 2026 — Phase 3 batch 3, targeted minion design

The [design](Docs/Recovery/Phase-3-targeted-minions.md) separates choosing a gap from committing a play. An isolated Unity probe reproduced the missing target on a friendly drop from both seats. The same temporary card worked through the rules with a specific target and slot. The AI appended it and hit the chosen enemy. None of the 16 active minions requires this interaction.

An old slot can still be in range after the row changes. The original player can also regain the turn before a stale click arrives. The proposed UI therefore remembers the ordered row, exact card copy, match and turn, then checks them again before a single play. Cancellation discards the choice without undoing gameplay. Implementation and its new input tests remain pending.

## 26 December 2026 — Phase 3 batch 4, targeted minion placement and cancellation

The [two-step play](Docs/Recovery/Phase-3-targeted-minions.md) now waits for a separate character click after a friendly drop. The UI retains the gap, ordered row, turn and exact hand copy. [MinionTargetButton](Assets/_Project/Scripts/UI/MinionTargetButton.cs) retains pointer ownership through release so cancelling between press and release cannot start combat or spend a power. [MinionTargeting](Assets/_Project/Scripts/UI/MinionTargeting.cs) resolves after the clock update. The existing card rules validate the position and target again before spending. All 26 cards and the AI's direct play path remain unchanged.

[VerifyTargetedMinions](Tools/VerifyTargetedMinions.cs) exercised both manual seats in Unity Play mode and an instrumented Linux player. Fixtures covered all three mandatory target types, duplicate copies, invalid and stale clicks, view changes, loss of eligibility, lethal cleanup, timeout, an AI return and menu exit. Direct tests covered effect and event order and AI targeting. The shared targeting verifier now waits for opening and mulligan readiness. An interrupted timer run encountered a destroyed presentation object during teardown. Its fresh rerun passed. Tests used separate preferences and disposable cards.

## 26 December 2026 — Phase 3 batch 5, effect ordering and death resolution review

The [review](Docs/Recovery/Phase-3-effect-ordering.md) confirmed that all four active area spells reported the damaged characters across ten casts. A disposable minion carrying the existing Cone effect changed its own neighbours on insertion. In 84 of 224 friendly placements the event omitted the incoming minion's lethal hit. All 224 enemy cases agreed. Use one authoritative set of affected characters at effect execution before releasing such a minion.

A deliberately throwing observer interrupted death cleanup. A separate listener started a second play before the first had finished publishing events. The report separates these injected cases from current play and records tests for mutual deaths, power cleanup, AI follow-up actions, fatigue and terminal results. Review only. Gameplay and saved data are unchanged.

## 26 December 2026 — Phase 3 batch 6, area hit reporting after insertion

[Area execution](Docs/Recovery/Phase-3-effect-ordering.md#batch-6-fix) now returns the ordered list used for damage and Freeze. PlayerHand validates before spending and inserting, then reports that list after resolution. The AI still previews the current board without changing it. No active cards, saved deck formats or presentation code changed.

The batch 5 probe went from 84 mismatches to zero across the same 448 placements. All ten active spell casts agreed. Permanent tests cover both seats, AI, lethal hits, empty rows, rejected casts and cleanup. The first input assertion ran before LateUpdate processed the click. Observing the played event and checking cleanup afterwards resolved the test timing issue. Exceptions and nested plays in injected listeners remain separate findings.

## 26 December 2026 — Phase 3 batch 7, Player Two opening End Turn

The intermittent timeout recorded at `2296e44` reproduced on `6fcde34` with Player Two starting in manual mode at simulated 20 and 30 frames per second. The board wait could end after 2.5 seconds while the Coin still needed a final LateUpdate. The first draw and clock started with input blocked. Manual Player Two reveals the draw immediately, so no later draw completion refreshed the disabled button.

[NativeOpeningSequence](Assets/_Project/Scripts/UI/NativeOpeningSequence.cs) now waits for the Coin to finish moving into the hand as well as the existing board wait. A missing destination view no longer stops the animation clock. The original clips, motion, layers, Coin grant and ordinary draw behaviour are unchanged. Both frame rates now start the clock with End Turn enabled.

[VerifyMatchFlowParity](Tools/VerifyMatchFlowParity.cs) covers both starters and forces 30 simulated frames per second during the Player Two confirmation with one replacement. [VerifyStartingDecks](Tools/VerifyStartingDecks.cs) covers a Player Two rematch keeping all four. Both use [MatchReadiness](Assets/_Project/Editor/MatchReadiness.cs) to click the enabled button after counting the opening cards and check a single handoff to turn two.

## 26 December 2026 — Phase 3 batch 8, quitting with the collection open

The Linux issue recorded at `7e81489` reproduced on `44a37c4`. Opening the book and filtering from All to Mage to Neutral left four visible cards and eight spare entries directly under DeckScreen. Quitting with the book open or disabling DeckScreen directly logged eight parenting errors. Returning to the menu first logged none. A successful process exit alone did not catch these errors.

[ReleaseLibrary](Assets/_Project/Scripts/UI/FrontEndController.cs) now destroys visible and spare entries in place when the collection closes. Unity can finish deactivating DeckScreen without a child changing parents. Live paging and draft edits still detach obsolete items immediately so a second edit in the same frame sees the correct rows.

[VerifyFrontEnd](Tools/VerifyFrontEnd.cs) fills the spare page, captures Unity errors during direct deactivation, checks deferred destruction and reopens the collection with the same saved deck bytes.

The Unity 6000.7.1f1 upgrade was checked separately using copies of the local migrated files. All 18 Play mode checks passed, including a complete 15-turn match. The same five Linux exit scenarios passed on both 6.6 and 6.7 without parenting errors. The independent ComputeBuffer warning appeared twice per exit on 6.7 and once on 6.6. The upgrade files remain local.

## 26 December 2026 — Unity 6.7 upgrade

Recorded Craig's upgrade from 6000.6.9f1 to [6000.7.1f1](ProjectSettings/ProjectVersion.txt) separately after Phase 3 batch 8. The package lock resolved all 58 direct dependencies and 73 packages in total. The [Unity 6.7 upgrade guide](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67) recommends tracking the new project package policy. The migration includes 24 URP material updates. On the three partially edited deck materials, only the asset version changed in Git. The local texture changes and all other unrelated edits stayed outside the commit.

Isolated exports passed 14 Play mode checks and a separate AI-first handoff, seven Python tests, a Linux build, three collection exit paths and area spell checks from both seats. The first Editor exit recreated the existing menu and two font material diffs. The generated empty YAML field spacing was retained after Unity restored it on import. The Search startup exception, TextMeshPro shader deprecations and Linux ComputeBuffer warnings remain open.

## 26 December 2026 — Phase 3 batch 9, interrupted card cleanup

Reproduced the [batch 5 listener failure](Docs/Recovery/Phase-3-effect-ordering.md#batch-9-fix) on Unity 6.7 at `8da59b1`. A throwing CardResolved observer skipped CardPlayed after Arcane Explosion had spent mana and killed the last Taunt. An attack on the hero remained blocked until a manual sweep.

[PlayerHand](Assets/_Project/Scripts/Cards/PlayerHand.cs) now logs each failing play observer independently and continues in subscription order. Keeping both notifications before the caller's sweep preserves lethal views. The rules still execute once and exceptions inside the effect itself still propagate. Nested plays remain open.

Ten isolated Play mode checks passed, including [interrupted cleanup](Tools/VerifyGameManagerLifecycle.cs) for both manual seats, AI follow-up and lethal. Seven injected exceptions were logged. The Linux player passed nine casts and both handoffs with four intentional exceptions across the two Arcane Explosion casts. The scratch projects used separate preferences. No saved decks or local exclusions changed.

## 26 December 2026 — Phase 3 batch 10, nested card plays

On `3a37d26`, a listener played a second card before Arcane Explosion published its hits. Both seats spent four mana while the dead Taunt still belonged to its owner. [Board.TryResolveCard](Assets/_Project/Scripts/Core/Board.cs#L28-L46) now rejects new actions during payment, the effect and both play notifications. Sharing the check through `CanAct` also prevents an inner AI turn from sweeping deaths before capture. The [outer play](Assets/_Project/Scripts/Cards/PlayerHand.cs#L154-L205) releases the guard on return or exception. Human and AI cleanup stays in place.

A copied Editor cache had unresolved card references. A fresh import restored the baseline. With the fix each seat spent two mana, retained the minion and could play it explicitly after cleanup. All 13 isolated Unity 6.7 Play mode checks passed, including [nested plays and 448 area placements](Tools/VerifyCoreRules.cs), [AI continuation](Tools/VerifyAIParity.cs) and the seven expected batch 9 exceptions. Linux passed nine casts and both handoffs with duplicate attempts during both Arcane Explosion notifications. Personal saves and the 14 local exclusions stayed untouched. [Death grouping and tie breaking](Docs/Recovery/Phase-3-effect-ordering.md#batch-10-fix) remain future work.

## 27 December 2026 — Phase 3 batch 11, readiness for Phase 4

The [review](Docs/Recovery/Phase-3-readiness.md) supports starting hero and power ownership on the existing mixed pool. Both scenes matched. Verified Mage plus Neutral can supply 22 cards, Warrior plus Neutral only 8. A two-slot memory test showed that a v2 save drops extra fields even on another resolved slot. Keep current saves playable and plan persistence before storing hero choices.

Both powers worked at the rule level from either seat. The current Player Two self-target would damage the caster with Fireblast. Deliberately injected HeroPowerUsed callbacks also demonstrated interrupted cleanup and a nested card play before cleanup. Address both in the first Phase 4 power changes. Ten isolated Play mode checks passed, including ordinary power inputs and AI armour. The listener probes ran separately in batch mode. No runtime or asset changes.

## 27 December 2026 — Phase 4 batch 1, hero and power ownership

[Player now owns a fixed hero and power](Docs/Recovery/Phase-4-hero-ownership.md) so the AI can use Fireblast without hitting itself and either manual seat can aim it. The original Jaina and Garrosh defaults remain. New matches accept swapped and mirror settings, reuse the authored portraits and power materials and reject invalid heroes before reset. Play Again retains the match choices. Menus and deck storage are unchanged.

The [Phase 3 probes](Docs/Recovery/Phase-3-readiness.md#protect-power-cleanup-before-adding-listeners) exposed a dead Taunt left behind by a throwing listener and a nested play before cleanup. Cards and powers now share Board.TryResolveAction. GameManager logs each failing power observer and continues through lethal capture and cleanup.

All 15 isolated Editor checks passed across runs, including deliberately interrupted notifications. A virtual drag cancellation missed after placement and passed unchanged in a fresh session. The Linux build and standalone probe passed swapped AI play, both mirror bindings and invalid assignment rejection. Editor Search, shader and ComputeBuffer diagnostics recurred. Personal deck preferences were untouched. Player-facing selection and archive compatibility remain separate work.

## 27 December 2026 — Phase 4 batch 2, hero selection and saved decks

The [review](Docs/Recovery/Phase-4-hero-selection.md) recommends optional match-only choices that last through Play Again. A disposable probe changed both hero defaults during the menu transition. The opening used the later pair with the original saved composition. Capture both heroes and the deck decision when Play is accepted.

Two slots can contain identical lists. Saving a healthy v2 archive stripped experimental hero fields from all resolved slots without a backup. An unresolved sibling retained its raw object. Keep hero selection separate from the archive while mixed decks remain necessary.

Four isolated Unity Editor checks passed, covering migration, compatibility, frontend and a focused selection and recovery probe. The known Editor Search exception recurred. Personal primary and recovery data were untouched. This review changed documentation only.

## 28 December 2026 — Phase 4 batch 3, player-facing hero selection

[Choose Heroes](Docs/Recovery/Phase-4-hero-selection.md#batch-3-implementation) uses the existing drawer area and lower menu faces to choose either seat independently. Ordinary Play keeps its defaults. A temporary pair lasts through Play Again and is discarded on return to the hub. Keeping it outside the archive avoids the metadata loss and duplicate-slot ambiguity found in batch 2.

The frontend now captures the accepted pair and selected cards before opening the doors. An isolated test changed the archive during the transition and the original 30 still reached both the opening and rematch. A duplicate dispatch on the warning frame cannot approve a random deck. Changing a choice resets that warning. Existing primary and recovery formats are unchanged.

The isolated Linux player exercised the chooser at 1200 × 900, both mirror openings, AI Fireblast into armor and fresh defaults. Unity Search and ComputeBuffer diagnostics recurred. The button and lettering reuse original assets in a compatibility layout.

## 28 December 2026 — Unity 6.7 startup warnings

The Editor logs on both sides of Phase 4 batch 3 contained the same eight warnings. Unity reported UAL0010 once for each of three types and UAL0013 once for each of five static fields. With domain reload disabled, the collection atlas table, two MatchReadiness reflection descriptors and two reusable yield caches in the imported TextMesh Pro example can stay available across Play sessions. Each field now declares `NoAutoStaticsCleanup`. Both example references are readonly. The analyzer remains active for new fields.

A fresh isolated copy reproduced all eight messages. After recompiling the three assemblies, the Editor Console had zero warnings and zero errors at idle startup and again with HearthstoneTable open. Two consecutive Play sessions with domain reload disabled retained the five caches and passed collection and match startup checks. A Linux player build also passed. Reimporting TextMesh Pro Examples & Extras can overwrite the local sample change. This maintenance commit leaves Phase 4 batch 4 pending.

## 28 December 2026 — Phase 4 batch 4, deck management and Phase 5 readiness

The [review](Docs/Recovery/Phase-4-readiness.md) found no deck-management blocker to testing the first Neutral additions. All 27 available tiles showed Mage and Jaina, including a prototype-only deck. Opening a tile edits a draft. Saving it unchanged selects it. The final slot reached a Garrosh mirror mulligan with all 30 original cards. An unavailable slot stays protected and counts towards capacity. Defer class enforcement while Mage plus Neutral supplies 22 copies and Warrior plus Neutral supplies 8.

Five isolated Unity 6.7 checks passed with synthetic preferences. A separate comparison verified the two scene lists, legacy keys and proposed print IDs. The two Ancient Colossus assets have different GUIDs. Both scenes use the one under Art/HearthstoneTable. No catalogue, assets, menus, gameplay or storage changed. The first two proposed prints still need original-source and in-game checks.

## 28 December 2026 — Phase 5 batch 1, first two Neutral additions

[War Golem and Sen'jin Shieldmasta](Docs/Recovery/Phase-5-neutral-minions.md) match the cost, stats and rules of Ancient Colossus and Shielded Guardian. They have distinct verified prints and portraits. Assigning new IDs and changing only the active positions let the existing archive preserve exact cards, even when all four share a deck. Both scenes append the new assets after the original 26. The native library appends two Belwe titles. No change to gameplay or save code was needed.

The real release and the 15-active-card stress fixture passed removal review, cancellation, original-byte recovery and rematch. An isolated Linux player opened a synthetic old slot, saved a mixed version and a new slot, then reopened both after restart. Controlled drags verified hand and board bindings. A normal automated Editor match used both cards without hand injection. The AI summoned Sen'jin, Player One later played War Golem, and Player Two won on turn 15. Menu cleanup passed. The first scratch Editor with a copied cache reported missing scripts. Clean imports resolved the bindings. Test helpers and synthetic preferences remain outside Git.

## 28 December 2026 — Phase 5 batch 2, first replacements with changed stats

[River Crocolisk and Boulderfist Ogre](Docs/Recovery/Phase-5-neutral-minions.md#batch-2) enter new construction with distinct permanent IDs. River Crocodile still costs three and Boulderfist is still a five-mana 4/4 in existing slots. Matching by position, partial name or comparable stats would lose that distinction. Release tests now check each side independently and include decks from before Phase 5 and from batch 1.

Crocolisk reuses Ironfur Grizzly's Beast entry settings. Its title is registered in both libraries because the face switches libraries when it finds a study entry. The active pool remains mixed. With eight identified Neutral cards, Warrior has only 16 identified copies and Mage would have to take all 15 pairs.

## 28–29 December 2026 — Phase 5 batch 3, early Taunt and Beast

[Frostwolf Grunt and Bloodfen Raptor](Docs/Recovery/Phase-5-neutral-minions.md#batch-3) keep the two-mana curve while adding a blocker and a second point of health respectively. Saved Goblins have no Taunt and saved Watchmen still have one health. Raptor reuses the same Beast plate and title lookup as Crocolisk.

The Grunt and Raptor trade kills both minions. The combat test now specifies each participant's expected remaining health and checks removal for either side. The retirement fixture includes two copies of each of the six retired identities within a legal 30-card deck. Collection filtering checks all three verified two-mana Neutral cards by source ID.

## 29 December 2026 — Phase 5 batch 4, four-mana Neutral minions

[Oasis Snapjaw and Chillwind Yeti](Docs/Recovery/Phase-5-neutral-minions.md#batch-4) replace Bear and Warhorse in the active pool. The saved three-mana Warhorse stays below the AI mulligan threshold. The new four-mana Yeti crosses it. A controlled hand now tests the distinction without changing AI policy. Both new minions survive their first trade at three health.

The retirement fixture puts both copies of each retired identity into the 30-card deck before filling the remaining slots. This keeps partial-removal coverage independent of the original catalogue positions. Searching for Bear still finds the active Shieldbearer, and the retired Bear keeps its own artwork and stats in existing slots.

## 29 December 2026 — Phase 5 batch 5, Murloc and Common print support

[Murloc Raider and Fen Creeper](Docs/Recovery/Phase-5-neutral-minions.md#batch-5) keep separate identities from the original Murloc and Stone Guardian. The new tribe is explicitly serialized as project value 5, leaving Unknown and all earlier values unchanged. Raider uses the recovered race plate with the Murloc label. Fen Creeper uses the existing collection fittings for Common Expert1 cards. Its CardDef comes from a different bundle, so both bundle hashes and owners were checked independently.

Release checks now pin the set and rarity per addition. A search for Murloc should return the active Raider while an existing deck can retain its original 1/1 Murloc. Ten saved-only identities fit twice within the 30-card retirement fixture.

## 29 December 2026 — Phase 5 batch 6, final Neutral pair

[Reckless Rocketeer and Stormwind Knight](Docs/Recovery/Phase-5-neutral-minions.md#batch-6) complete the twelve proposed Neutral additions. Charging Rhino and Stormwind Rider retain their own IDs, stats and costs for existing decks. Rocketeer has less health than Rhino. Knight costs one less than Rider and trades attack for health. All four use the existing Charge rules. Tests cover both seats, the older Wolf Rider and immediate trades in both orders.

All 16 active minions now have verified Neutral prints. Warrior could fill 30 slots but has only 32 eligible copies, all Neutral. Mixed decks remain enabled. The three proposed Mage spells depend on verified freeze, draw and random hit behaviour before a joint release. Preserve the old effects, including the one shared with the Coin.

## 29 December 2026 — Phase 5 batch 7, two permanent custom spells

Craig chose to retain [Verdant Growth and Rebirth’s Touch](Docs/Recovery/Phase-5-custom-spells.md) for new decks and existing saves. The two published assets now opt into a custom identity. The original names, portraits, Nature school, effects, costs, targeting, deck IDs and aliases stay intact. The separate duplicates outside the catalogue remain untouched. A custom spell has no official class or source print.

The revised plan keeps all 26 choices today. Once the three Mage spells are ready, only Mage Pupil moves to saved-only use. The compatibility test now exercises 41 definitions, 28 active choices and 13 retirements with synthetic additions. The current game still has 38 definitions and 12 retirements. The mechanics review covers enemy-only Freeze, draw and fatigue, and sequential damage. No future spell entered this release.

## 29 December 2026 — Phase 5 batch 8, Mage Pupil

Craig chose [Mage Pupil as a two-mana 2/2](Docs/Recovery/Phase-5-custom-spells.md#batch-8--mage-pupil) with a Battlecry granting one mana this turn. Give the minion its own ID and effect asset while preserving the name and artwork. Existing saves still resolve the four-mana spell and its effect shared with the Coin. Both versions can coexist in one slot. The AI can now consider using temporary mana to fund a minion that returns mana on play.

The two scenes have 39 definitions, 26 active choices and 13 saved-only prototypes. All three custom designs stay available. The proposed joint Mage spell release would bring the totals to 42 and 29 respectively for catalogue and active choices. Frost Nova mechanics remain a separate future batch.

## 29 December 2026 — Phase 5 batch 9, Frost Nova mechanics

[FreezeAllEffect](Assets/_Project/Scripts/Effects/FreezeAllEffect.cs) used to freeze every entry in the opposing row. It now shares the AI’s living, unfrozen check and reports how many minions changed. This keeps a paid empty cast legal and avoids wasting the Coin on a redundant cast. Blizzard still deals two damage and freezes its own captured set.

A [temporary three-mana card](Tools/VerifyFrostNova.cs) exercises the existing rules for both seats. Frost Nova stays outside the catalogue until the joint Mage spell release. All 39 definitions, 26 active choices, three permanent custom designs and 13 saved-only identities remain unchanged.

## 30 December 2026 — Phase 5 batch 10, Arcane Intellect mechanics

[Arcane Intellect](Docs/Recovery/Phase-5-custom-spells.md#arcane-intellect--cs2_023--dbf-555) reuses the acting hand’s normal draw operation twice after payment. A context created for the effect keeps the hand out of Core and prevents a shared effect asset retaining a previous match. Stop immediately if fatigue kills a hero. Draw listeners now have the same exception isolation as play listeners. The AI preserves the spell and Coin if it cannot keep both draws safely.

Both draws used to start moving on the same frame when a single refresh received two cards. The [draw presenter](Assets/_Project/Scripts/UI/NativeCardDrawPresentation.cs) now shows each side’s surviving copies in order while the game rules resolve synchronously. A waiting copy stays hidden during hand rebuilds. The caster receives no generic projectile. Manual opponent control retains immediate reveal. The temporary definition stays outside the catalogue until the joint spell release.

## 30 December 2026 — Phase 5 batch 11, Arcane Missiles mechanics

[Arcane Missiles](Docs/Recovery/Phase-5-custom-spells.md#arcane-missiles--ex1_277--dbf-564) reselects a living enemy for each hit within one cast. A dedicated list preserves heroes, repeated hits and the state after each impact. Existing area spells still report their own minion lists. Kill a minion and the next roll excludes it immediately. Kill the hero and resolution stops. AI planning cannot consume missile rolls or assume all hits will reach a hero behind minions.

The existing battle queue plays the recorded results. Capture a defeated minion once and remove its snapshot at the killing hit. This completes the proposed mechanics work with temporary definitions. Frost Nova, Arcane Intellect and Arcane Missiles still await joint admission. The catalogue, active choices and saved identities remain unchanged.

## 30 December 2026 — Unity housekeeping after Phase 5 batch 11

The 14 local changes carried through batch 11 were reviewed against `8317ff0`. Unity 6000.7.1f1 reproduced the collection font and Classic drawer text ratios on the previous commit, including its empty-field spacing. URP validation mirrored the existing default card-back texture into the legacy slot on the three intermediate deck piles. The shader already reads the same texture through `_BaseMap`. Saving the migrated time settings reproduced the local file exactly. These seven files were kept as found.

The five unfinished page-turn files, including both Unity identifiers, are together in Craig’s private sibling archive `../HearthClone-private-8317ff0/phase8/`. Review that group with the [collection handoffs](Docs/Recovery/Menu-content-handoffs.md) in Phase 8. No page-turn installation was performed. The archive also preserves the early hero-power preview, seven pre-commit files and the recovery folder with checksums. The two recovery scenes remain in place. The new ignore entry covers only their folder metadata. The archive is local to Craig’s machine.

## 30 December 2026 — Phase 5 batch 12, joint Mage spell release

[Frost Nova, Arcane Intellect and Arcane Missiles](Docs/Recovery/Phase-5-custom-spells.md#batch-12--joint-mage-release) now have permanent definitions. The previous three batches exercised the mechanics with disposable cards. Batch 12 switched rules, presentation and AI checks to the published cards. Both scenes append the same three IDs to the catalogue and active list. No saved alias, earlier position or effect changed.

The ten Mage prints now span two collection pages. The collection test visits both and searches for each new spell under its mana filter. Deck compatibility checks now exercise the live catalogue as well as the reordered same-name scenario. The Linux test edited a deck holding two copies of each retired identity and each original custom spell, verified cancellation and recovery, then selected a fresh deck and reloaded both slots.

## 30 December 2026 — Phase 5 batch 13, roster and presentation review

Craig set a six-hero, 100-card goal and brought visual and audio work forward. The [expansion plan](Docs/Recovery/Phase-5-expansion.md) records 29 live choices, 71 candidates with source and portrait evidence, four proposed heroes and why mixed opening hands need monitoring. Existing decks retain their exact identities. Class restrictions remain undecided.

The [presentation plan](Docs/Recovery/Phase-5-presentation.md) starts with Craig's reports of a silent Coin, odd card appearance, clunky movement and awkward aiming. The opening flip clip exists but the binding and playback call are missing. Receipt and spending use separate paths. Address these issues and existing effects before new heroes, then check presentation at each release. Phase 8 keeps the final review and archived page turns. This batch changed documentation only.

## 30 December 2026 — Phase 5 batch 14, Coin audio

[Coin audio](Docs/Recovery/Phase-5-coin-audio.md) now plays the supplied flip on both routes. The baseline Linux listener recording confirmed that local receipt was already playing, so its timing and gain were retained. The supplied GAME_005 effect references identified the cast start and sustain. Those replace the generic impact sound only for the granted Coin on the native table. Existing visuals, rules, saves and both Mage Pupil identities are unchanged.

Six Editor checks and two updated isolated Linux runs passed. Recorded output verified the three events. The mix uses 2D playback and still needs subjective listening. Craig also reported incorrect effects around cards in play. The roadmap separates face work in 15A and in-play indicators in 15B. Neither has started.

## 30 December 2026 — Phase 5 batch 15A, card appearance

[Card faces](Docs/Recovery/Phase-5-card-faces.md) now share the collection's frame sampling, lettering and print fittings on the native table. The Coin used a mana icon. Its supplied definition identified the full illustration. Existing portrait crops and curved title identities were preserved. Wisp and Shieldbearer now display their recorded tribes.

Ten Editor checks passed. Isolated Linux players captured 19 comparable views per build with no reported overflow in 474 label samples each. Review in-play status effects separately in 15B and the visible source copy at drag start in 16. No gameplay or save changes.

## 1 January 2027 — Phase 5 batch 15B, effects around played minions

[In-play effects](Docs/Recovery/Phase-5-in-play-effects.md) keep readiness stable when a view is rebuilt and apply the supplied mouse-over profile only to eligible minions. The isolated baseline showed no Grizzly shield sound because an earlier portrait correction left the study pointing to the old sprite. The reference is fixed. All Taunts share the shield spring and cue while Grizzly keeps its separate body motion.

The native Freeze shell, frost, disk and mist replace a solid oval that hid artwork. A simultaneous thaw capture exposed two rendering issues. The row needed layout before world-space particles emitted, and light textures against black needed additive blending. Updated Linux captures show each burst around its own minion. Fifteen Editor checks passed across the original and resumed runs. See the evidence note for the Editor interruption, shader limits and remaining work. Stop before 16.

## 1 January 2027 — Phase 5 batch 16A, hover through return

Split movement into hand interaction, reflow and draw arrival, then accepted placement. The [paired capture](Docs/Previews/Phase-5-16A-comparison.mp4) starts from `1053b3b`. Pickup had shown the same card twice and recentred the moving copy. A held card now starts in the visible pose, follows its grip and retains an invisible source at the resolver origin. Rejected and cancelled cards use the recovered desktop timing on the original view. Deferred minion targeting keeps its live anchor. [Motion notes](Docs/Recovery/Phase-5-hand-motion.md) identify the current source builds and compatibility choices.

The first recording exposed a late overlap change after settling. Reuse the existing hover-exit delay while the card moves. Rechecking a single padded exit also needs the initial footprint because the upper manual fan can lift away from a stationary pointer. Eleven isolated Editor checks passed before the refinements and five focused checks passed on the final scripts. The same scripted Linux sequence exercised one cancelled spell, an invalid drop and a valid zero-cost minion. Draw timing, card identities, board effects, targeting artwork and accepted placement remain unchanged.

## 2 January 2027 — Phase 5 batch 16B, hand reflow and draw arrivals

[Comparison with 6fea398](Docs/Previews/Phase-5-16B-comparison.mp4). The hand used to rebuild every view on a count change. Retain compatible copies and animate the normal fan from the displayed poses. Each hidden draw joins the fan separately. Keep the friendly slow approach and the concealed path, with one projection stage across a pair. On the first landing, a full refresh in LateUpdate exposed unframed minions for one frame. Refreshing the hand and face controls at that boundary preserves board actors.

[Verification and evidence](Docs/Recovery/Phase-5-hand-reflow.md) include both seats, duplicate instances, interrupted reflow, a pair of Frostbolts, a full hand and a burn. Nine checks passed across the final two graphical runs after earlier Editor interruptions. The final Linux player used a clean import. The source curve still has a fast final interval. Accepted placement and summoning remain for 16C.
