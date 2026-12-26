# Phase 3 batch 3 — Choosing a target after placing a minion

26 December 2026 · Batch 3 design · Runtime baseline `435b5f3`

**Batch 4 implemented this flow.** [MinionTargeting](../../Assets/_Project/Scripts/UI/MinionTargeting.cs) owns the pending choice. [MinionTargetButton](../../Assets/_Project/Scripts/UI/MinionTargetButton.cs) distinguishes a fresh click from a release after cancellation. [VerifyTargetedMinions](../../Tools/VerifyTargetedMinions.cs) exercises both manual seats and turn changes using disposable cards. The active roster is unchanged.

**Drop to choose the gap. Click a character to commit. Escape or right-click cancels.** Until the second choice succeeds, the card stays in hand, mana stays available and the board stays unchanged. A drop directly over another minion still chooses only the gap. Even a single legal target needs a deliberate click.

This addresses the [expansion gap in the code review](Phase-1-code-review.md#5-database-and-expansion-readiness). All 16 active minions use the existing immediate path. No new card, save field, asset, scene or runtime change belongs to this design batch.

## Which plays need a second choice?

Use [CardTargeting.RequiresChosenTarget](../../Assets/_Project/Scripts/Cards/CardData.cs) only after identifying a minion. Keep spell drops, attacks, hero powers and existing minion drops unchanged outside this interaction.

| Requirement | Behaviour on a valid friendly drop |
| --- | --- |
| None or Self | Play immediately with the existing caster default. |
| Any | Wait for either living hero or any living minion. |
| AnyMinion | Wait for a living minion on either side. |
| Friendly | Wait for the acting hero or one of that player's living minions. |

These choices use the board **before** the summon. The incoming minion cannot target itself. Follow the current mandatory-target rule shared with hand outlines and End Turn. With no legal choice, reject the drop without entering target selection. A future card that may enter play without a target needs separate evidence and an explicit rule for human and AI play before release. This is a project decision, with no claim of client parity.

## From drop to resolution

1. **Finish the drag.** [CardView](../../Assets/_Project/Scripts/UI/CardView.cs) releases its ghost and fan on the owning left release. [CardDragResolver](../../Assets/_Project/Scripts/UI/CardDragResolver.cs) ends its drag session as today. For a chosen-target minion, branch before the default target and immediate play. Require a playable human turn, the correct friendly panel, and `hand.HasLegalPlay(card, context)`. Player Two needs manual control. An enemy panel, hand or off-board drop ends here.
2. **Record the gap once.** Use [BoardDisplay.GetInsertionPosition](../../Assets/_Project/Scripts/UI/BoardDisplay.cs) with the acting row and drop X. Empty means slot zero. Use the live model order, ignoring held death visuals. For this path, reject an incomplete or ambiguous layout before computing the slot. The current helper can skip missing views and return the end of the row. Never infer a slot from the later target click.
3. **Wait in the UI.** Give [EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) one match-owned plain C# controller. Pass it explicitly to the resolver and target handlers. Each pending choice has a unique identity, the initiating pointer ID, actor, hand, exact `CardInstance`, context and board, turn manager and turn number, slot and ordered friendly minion references. Copy the row once at drop. Store no hand index, view, mutable `Target` or save data. Keep `DragInProgress` false so hand refresh remains safe.
4. **Validate again.** On each update and before commitment, require the same live match, turn, human control, active table, completed mulligan, available input and unexpired clock. Require the same held copy, legal play and unchanged living friendly row by reference and order. A refresh with the same models is fine. A replacement, death or reorder cancels even if the old index still fits. Recheck the chosen character against the current board. Never clamp the slot, substitute another copy or redirect a missing target.
5. **Commit once.** Detach the pending choice and its callbacks before invoking [PlayerHand.PlayCard](../../Assets/_Project/Scripts/Cards/PlayerHand.cs) with the exact copy, context, fresh target and stored position. Keep a short resolving guard through synchronous observers. A rejected call clears the choice without effects. On success call [GameManager.AfterGameAction](../../Assets/_Project/Scripts/UI/GameManager.cs) once. Release the guard even on failure. Never retry from a callback.

Keep the rules in Cards. Factor the existing position check into a shared read-only helper for preview and play. Use `HasLegalPlay` for availability and `CardTargeting.TryResolveTarget` for a concrete character. `PlayCard` retains final validation before any mutation. Preserve its order of area snapshot where applicable, mana deduction, exact copy removal, insertion, effect, `CardResolved` and `CardPlayed`. Then sweep deaths, clear dead selection, settle victory or draw and refresh. An accepted action cannot be cancelled during its effect.

## Input ownership and cancellation

Use the [existing targeting ribbon](Shared-targeting-source-audit.md) with the pending choice as the `ShowOwned` token. Resolve the origin from the current face-up [hand view](../../Assets/_Project/Scripts/UI/HandDisplay.cs) by copy identity on refresh. Keep feedback non-interactive. Use the same legality test for the ring and the click. The hover result is advisory. No provisional board object, extra ghost, new art, motion or spell animation fallback is needed.

[FaceView](../../Assets/_Project/Scripts/UI/FaceView.cs) and [MinionView](../../Assets/_Project/Scripts/UI/MinionView.cs) currently forward `Button.onClick` without pointer identity. Add a pointer-aware handler on their existing buttons. Require a fresh left press after the drop and a matching click on the same live character from the initiating pointer. Bind the press to the choice token. Queue at most one candidate and resolve it after the frame's input and clock update, for example in `LateUpdate`. Expiry, cancellation and turn changes in that frame win. A stale press must stay consumed through its release, even if the choice was cleared or another began.

| Event while waiting | Required outcome |
| --- | --- |
| Invalid character, empty space, foreign pointer or mismatched release | Spend nothing. Keep waiting while the original choice remains valid. Consume the attempt before power or combat routing. A vanished target can be replaced only by a fresh player choice. |
| Another card, attacker or power | Block drag initiation before a ghost is created. Guard both power paths, including immediate Player Two armour. A ready friendly minion can still be a legal target. Its click must never select an attacker while waiting. Suppress action hints through `CanShowActionHints` so End Turn never falsely suggests a pass. |
| Escape or right-click | Cancel immediately. The next independent input can start a fresh action. |
| End Turn or timeout | Cancel through `CancelPendingInput` before the usual turn advance. Keep the clock running and End Turn usable. Waiting must stay outside `PresentationBusy` and the global `InputBlocked` flag. |
| Invalid state, loss of all targets, lost ribbon or source, focus loss, disable or game over | Cancel even if `Update` would return early. A ribbon can hide itself without raising `CancelRequested`. Check ownership explicitly. |
| Menu, new game, opening, mulligan or Play Again | Clear the old choice before replacing match bindings. Old callbacks cannot act in the new match. |

Use one idempotent cleanup path. Invalidate the token and queued click first, detach listeners, call `HideOwned` for that token and restore ordinary input and hints. A delayed cleanup cannot hide a newer ribbon. Cancellation has no game state to undo and emits no card events, effects or post-action refresh. End Turn and reset still perform their own work.

## AI and scope

[AIController.TakeTurn](../../Assets/_Project/Scripts/AI/AIController.cs) can already choose an effect target and call the same rules directly. Preserve its default append position, strategic skips and death sweep. No AI wait, auto-target for the human, new target enum, change to Core or new effect ordering system. Preserve the [deck protections](Phase-2-deck-compatibility.md), hidden opponent hand, opening, Coin, mulligan, moving-card layering and approved presentation.

## Evidence before implementation

Unity 6000.6.9f1 Play mode used a disposable project with a distinct product name and isolated preferences. The active database contained 26 cards and zero chosen-target minions. A temporary one-mana 0/3 with an `AnyMinion` effect recorded its position and dealt one damage. The fixture and logs are external to Git.

| Probe repeated from both seats | Observed at the baseline |
| --- | --- |
| Give the human that card, an empty friendly row and one enemy 0/3. Use the real left-drag handlers on the friendly panel. | Both drops reached `PlayCard` and logged an invalid target. No spend, summon, hit or resolution event. The resolver supplied the null default. |
| Hold two copies. Supply a target and slot 1 between two minions for the second copy. | The effect observed the minion in slot 1. One mana and the chosen copy were spent. Resolution preceded the played event. Replaying the same copy failed. |
| Try null, a hero, detached or dead minions, an out-of-range slot and a full row. | All rejected without spending or running the effect. Empty boards offered no legal target. |
| Reverse the friendly row, then submit the previous numeric slot. Separately, pass twice with the card in hand. | The in-range slot still worked. The off-turn play failed, then succeeded on turn three. A valid new play can look identical to a stale one. This is why the UI must remember the row and turn. |
| Let AI act on empty boards, then with an existing ally and a living enemy. | AI skipped the first play. It then appended the minion and hit the enemy once. |

The existing placement check passed on both seats. The drag check missed a simulated cancellation input immediately afterwards. It passed unchanged in a fresh Editor session, including Escape, right-click and late release. The reason for the first miss is unresolved. Neither check exercises the proposed wait for a target.

## Acceptance for implementation

Use disposable cards and isolated preferences. Keep the current roster intact. See [project history](../../PROJECT_HISTORY.md) for the checks run in batch 4.

- Extend [placement](../../Tools/VerifyMinionPlacement.cs) and [rules](../../Tools/VerifyCoreRules.cs) coverage across both seats, all five requirements, empty, first, middle, last and seventh slots, a full row, held dead views and duplicate copies. Check that the original drop never selects a character. Check a lethal hit and exactly one post-action pass.
- Exercise [targeting](../../Tools/VerifySharedTargeting.cs) and [drag](../../Tools/VerifyCardDragInput.cs) with real pointer events. Include an invalid choice then a valid click, a view rebuild, double click, competing action, lost focus, late release after cancel and stale cleanup during a newer session. Assert no ghost, stale ribbon, stuck fan or unintended attack or power.
- Test [timeout](../../Tools/VerifyTurnTimer.cs) on the click frame and just after acceptance. Cover [reset](../../Tools/VerifyGameManagerLifecycle.cs), End Turn through an AI return, loss of mana or copy, row replacement, target death, menu and rematch. Compare state and event counters before any independent turn or reset work. Confirm ordinary input and [hints](../../Tools/VerifyNativeHandOutlines.cs) recover.
- Repeat [AI](../../Tools/VerifyAIParity.cs) legal and skipped plays. Retain ordinary placement, spell targeting, taunt in combat, hero powers and concealed hands. Check the same cancellation and success paths in a disposable Linux player.
