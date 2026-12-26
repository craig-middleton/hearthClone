# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `8da59b1` (Unity 6.7). Overwrite this file in every main commit.

## Phase 3 batch 9 — interrupted card cleanup

[PlayerHand.PlayCard](Assets/_Project/Scripts/Cards/PlayerHand.cs#L195-L221) now invokes each subscriber to `CardResolved` and then `CardPlayed` in order. A throwing listener is logged with the card asset. Later listeners still receive the original target or hit list before cleanup and the accepted play returns success. No card, mana or effect is retried. [Human cleanup](Assets/_Project/Scripts/UI/GameManager.cs#L78-L88) and the [AI sweep](Assets/_Project/Scripts/AI/AIController.cs#L77-L93) stay in their existing callers.

Only the two card events changed. Rule exceptions still propagate. The fix cannot reverse side effects inside a failed listener. No changes to the 26 cards, [deck storage](Docs/Recovery/Phase-2-deck-compatibility.md), presentation or assets.

## Verification and limits

Separate [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) Editor and Linux projects used a scratch product name and isolated preferences. The 165 checked runtime scripts, card and effect assets and scene files matched the tested revision in each copy. No personal primary or recovery preferences were used. The original exports, disposable projects, instrumented player and logs are external to Git.

- Reproduced the paid Arcane Explosion leaving a dead Taunt that blocked attacks on `8da59b1`. A manual sweep restored the attack.
- All ten Play mode checks passed. Run [VerifyGameManagerLifecycle.InterruptedCleanup()](Tools/VerifyGameManagerLifecycle.cs) separately for the seven deliberate listener exceptions. Both manual seats and AI kept the correct duplicate, captured the dead Taunt before removal and attacked the hero afterward. The AI handed back once on a live board and stopped with a committed result after lethal. Also checked normal lifecycle, core rules, AI, current cards, Mage spells, area timeout, queued AI actions, turn timer and targeted minions.
- The Linux build passed all four area spells from each seat, missing-material fallback and both handoffs. The disposable [area harness](Tools/VerifyAreaSpellPlayer.cs) enabled background execution and injected two exceptions per Arcane Explosion. Both seats retained ordered hits, correct payment and damage, particle rendering and cleanup.
- Known Editor Search startup exception, TextMeshPro shader deprecation warnings and two Linux ComputeBuffer disposal warnings remain. No complete match, visual review or performance profiling this batch.

## Next boundary and open issues

Craig requested Ultra for batch 9 only. Stop here. Recommend **Ultra for Phase 3 batch 10** to define when a [nested play](Docs/Recovery/Phase-3-effect-ordering.md#3-gaps-before-adding-triggered-effects) may start before adding death triggers. Pause for Craig to choose scope and setting. Only Craig can change it.

An injected `CardResolved` listener can still begin a second play while the first play's dead minions have owners. Start with the ordering report, PlayerHand, GameManager and AIController. Preserve ordered lethal capture, one payment per accepted play, one cleanup boundary per action and final result commitment.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Use original assets only. [Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Keep class rules and [prototype decisions](Docs/Recovery/Phase-2-prototype-review.md) for Phases 4 and 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
