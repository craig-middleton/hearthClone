# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `6fcde34`. Overwrite this file in every main commit.

## Phase 3 batch 7 — Manual Player Two End Turn

Reproduced the intermittent opening failure from `2296e44` on the batch 6 baseline at both 20 and 30 simulated frames per second. The board wait could expire before the Coin's final LateUpdate. [EffectTester](Assets/_Project/Scripts/UI/EffectTester.cs) started the clock and refreshed controls while input was blocked. Manual Player Two's draw is immediate, so no draw completion came along to enable the button.

[NativeOpeningSequence](Assets/_Project/Scripts/UI/NativeOpeningSequence.cs) now completes after both the existing board wait and the final Coin motion. The first draw, clock and initial control refresh can occur a few frames later. A missing hand view cannot stall the animation clock. No changes to clips, layering, card identities, Coin grant, turn duration, AI decisions or [deck storage](Docs/Recovery/Phase-2-deck-compatibility.md).

## Verification and limits

Unity 6000.6.9f1 ran two disposable projects with a separate product name and isolated preferences. No personal primary or recovery save was used. All 165 compared runtime scripts, assets and scene files matched each project. Original exports, test projects, probe, build and logs remain outside Git.

- Both frame rates now start the clock with the Coin settled and End Turn enabled. [VerifyMatchFlowParity](Tools/VerifyMatchFlowParity.cs) passed both manual starters including one mulligan replacement at 30 simulated frames per second. [VerifyStartingDecks](Tools/VerifyStartingDecks.cs) passed a Player Two rematch keeping all four. Both use [MatchReadiness](Assets/_Project/Editor/MatchReadiness.cs) to click End Turn after checking card counts and verify one handoff.
- Play mode also passed AI-first handoff and lifecycle. VerifyTurnTimer and VerifyOriginalOpening passed, covering timeout, early clicks, scaled pause, original Coin geometry, cancellation and restart.
- The instrumented Linux player passed at normal speed and a fixed 30 simulated frames per second. The button received the raycast and a double-click passed control only once. Hiding the Coin destination view during its return still allowed play. Cancelling during the return prevented the old turn from starting.

The Editor Search startup exception and Linux ComputeBuffer disposal warning at shutdown recurred. No complete match, manual visual review or release certification this batch.

## Next boundary and open issues

Craig requested High for batch 7 only. Stop here. Recommend **High for a separate collection shutdown fix** if Craig chooses that next. At `7e81489`, quitting the Linux player directly with the book open logged eight DeckCollectionEntry parenting errors. Returning to the menu before quitting avoided them. Compare both paths with isolated preferences. Inspect [NativeCollectionPresentation.ReleaseContent](Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs) and [FrontEndController.ReleaseLibrary](Assets/_Project/Scripts/UI/FrontEndController.cs). Preserve collection behaviour and distinguish the ComputeBuffer warning.

Before adding death triggers in Phase 3, recommend **Ultra** for [interrupted cleanup and nested actions](Docs/Recovery/Phase-3-effect-ordering.md#3-gaps-before-adding-triggered-effects). Injected listeners can strand a dead Taunt after payment or start another play before CardPlayed. Pause for Craig to choose the task and setting. Only Craig can change it.

[Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Keep class rules and the [15 unresolved prototypes](Docs/Recovery/Phase-2-prototype-review.md), including Mage Pupil, for Phases 4 and 5. Keep combined spell and attack wins for Phase 6.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Use original assets only. Visual polish stays in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
