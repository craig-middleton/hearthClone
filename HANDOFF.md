# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `3a37d26`. Overwrite this file in every main commit.

## Phase 3 batch 10 — nested card plays

[PlayerHand.PlayCard](Assets/_Project/Scripts/Cards/PlayerHand.cs#L154-L205) still validates before spending. [Board.TryResolveCard](Assets/_Project/Scripts/Core/Board.cs#L28-L46) closes `CanAct` on that board from payment through the effect and both play notifications. Nested requests and previews return false, including through another hand or context. Nothing queues. Other matches remain independent. A listener also cannot start another AI turn, attack, use a power or end the turn during resolution.

The guard releases in `finally`. Listener failures remain isolated. Rule exceptions still propagate without rolling back earlier mutations. On success [human callers](Assets/_Project/Scripts/UI/GameManager.cs#L78-L88) and the [AI](Assets/_Project/Scripts/AI/AIController.cs#L77-L93) still sweep deaths after lethal views have been captured. Direct callers must also finish cleanup. No changes to the 26 cards, [deck storage](Docs/Recovery/Phase-2-deck-compatibility.md), assets or match presentation.

## Verification and limits

Disposable [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) Editor and Linux projects used a scratch product name and isolated preferences. The 165 checked runtime, card, effect and scene inputs matched the tested files in both copies. No personal primary or recovery preferences were used. The original exports, probes, instrumented player and logs are external to Git.

- The copied Editor cache initially failed to resolve the card pool. A fresh import restored it without any repository asset changes. On `3a37d26`, a listener played a minion during Arcane Explosion from either seat, spending four mana before the first play finished. With the fix only the spell spent mana, the dead Taunt remained available for capture, and the minion played on explicit request after cleanup.
- All 13 Play mode checks passed. [Core rules](Tools/VerifyCoreRules.cs) covered both seats, alternate contexts and hands, an independent match, effect failure and all 448 area placements. [AI parity](Tools/VerifyAIParity.cs) checked reentry, sweep, follow-up play and attack order. Also checked Mage spells, current cards, lifecycle, placement, area and AI timing, turn expiry and targeting. The batch 9 test logged seven intentional exceptions.
- Linux passed nine casts including the missing-material fallback and both handoffs. The scratch [area harness](Tools/VerifyAreaSpellPlayer.cs) ran in the background and tried a duplicate Arcane Explosion from both events on each side. The duplicate stayed playable after cleanup. Damage, payment and particle checks passed.
- Known Editor Search startup exception, TextMeshPro shader deprecation warnings and two Linux ComputeBuffer disposal warnings remain. No complete match, visual review or performance profiling in this batch.

## Next boundary and open issues

Craig requested Ultra for batch 10 only. Stop here. Recommend **High for a Phase 3 readiness review** to identify any remaining mechanics work before Phase 4. Use [the effect ordering report](Docs/Recovery/Phase-3-effect-ordering.md#batch-10-fix) and the [nine-phase roadmap](Docs/ROADMAP.md). Death triggers remain unimplemented. If needed, recommend Ultra to design death grouping, tie breaking and result timing before adding them. Pause for Craig to choose the task and setting. Only Craig can change it.

Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Use original assets only. [Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Keep class rules and [prototype decisions](Docs/Recovery/Phase-2-prototype-review.md) for Phases 4 and 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
