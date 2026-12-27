# HearthClone — rolling handoff

27 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `b112e1a`. Overwrite this file in every main commit.

## Phase 4 batch 2 — Hero selection and saved-deck review

[Review, compatibility table and checks](Docs/Recovery/Phase-4-hero-selection.md). This checkpoint changes documentation only. [Hero ownership](Docs/Recovery/Phase-4-hero-ownership.md) still uses Inspector or code defaults, Jaina then Garrosh. There is no player-facing selector yet. No runtime, scene, save, card or asset changes.

**Recommend choosing heroes for one match and its rematches.** Keep the usual Play path and both defaults. Allow each hero in either seat, including mirrors. Return to configured defaults when leaving the match for the hub. These are recommendations for the next batch.

- [FrontEndController.Play](Assets/_Project/Scripts/UI/FrontEndController.cs#L130-L175) reads the selected deck in the transition callback. [EffectTester.StartNewGame](Assets/_Project/Scripts/UI/EffectTester.cs#L277-L290) then reads both mutable heroes. Switching them programmatically after the click changed the opening pair. Capture the accepted heroes and deck or explicit random choice together before leaving. Keep transition cancellation and the second Play warning for unavailable selections.
- Every saved tile uses the Mage name and original Jaina template. The title, art, class tabs and card list cannot identify the chosen hero. Keep all 26 cards playable. Verified Mage plus Neutral supplies 22 cards and Warrior plus Neutral supplies 8 of 30. The [15 prototypes](Docs/Recovery/Phase-2-prototype-review.md) have no verified class.
- [DeckArchive](Assets/_Project/Scripts/Cards/DeckArchive.cs) rewrites resolved slots and the root. A healthy save dropped test hero fields across three slots without a backup. Identical decks can coexist and recovery can change slot contents. Avoid per-slot preferences and extra v2 fields. Keep [Save Deck, Clear Deck and recovery rules](Docs/Recovery/Phase-2-deck-compatibility.md). Decide on durable identity, migration and rollback separately if persistence is requested.

## Verification and limits

Four Play mode checks passed in a disposable [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) project with 165 matching inputs, a scratch product name, separate configuration and memory stores. Personal primary and recovery preferences were untouched. [Migration](Tools/VerifyDeckMigration.cs), [compatibility](Tools/VerifyDeckCompatibility.cs) and [frontend](Tools/VerifyFrontEnd.cs) covered 27 slots, retired copies, interruption, retry, stale writes, editing, opening and restart.

The extra probe checked duplicate decks, metadata loss, unresolved slots, read-only cases, v1 fallback and multiple v2 backups. Clear and Back retained the selected deck. A damaged primary required a warning then a second Play for random. Neither launch wrote to the store. The probe, logs and original recovery exports are external to Git.

Editor Search raised the known startup exception. No build, full match, visual review or profiling this batch. Prior intermittent virtual drag cancellation, TextMeshPro shader warnings, Linux ComputeBuffer warnings and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open.

## Next boundary

Craig requested High for this review only. Stop here. Recommend **Ultra for Phase 4 batch 3** to implement match-only hero selection and guard the menu transition. Pause for Craig to choose scope and setting. Only Craig can change it.

Start with FrontEndController, [NativeMenuPresentation](Assets/_Project/Scripts/UI/NativeMenuPresentation.cs) and EffectTester. Preserve the existing input locks and menu sequence. Check cancelled and competing clicks, captured choices, random confirmation, both seats and starters, mirrors, AI, rematch and fresh launch. Compare synthetic primary and backup strings before and after selection. Follow the [review checks](Docs/Recovery/Phase-4-hero-selection.md#verification-and-repeatable-checks).

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Use original assets only. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Define [death ordering](Docs/Recovery/Phase-3-effect-ordering.md) before triggers. Reserve card releases for Phase 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
