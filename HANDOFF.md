# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `435b5f3`. Overwrite this file in every main commit.

## Phase 3 batch 3 — Targeted minion placement and cancellation

[Design and acceptance checks](Docs/Recovery/Phase-3-targeted-minions.md) complete. Implementation remains pending. This commit changes documentation only. The 26 active cards include 16 minions, none requiring a chosen target. Preserve batch 1 turn and game-over authority and batch 2 legal hints. Keep [saved-deck protections](Docs/Recovery/Phase-2-deck-compatibility.md) in place.

For a future mandatory target, a friendly drop records a gap. A fresh click chooses a living character before the summon. Keep the exact card in hand and mana unspent until the two choices are valid together. Recheck match, turn number and friendly row order even when the actor and numeric slot still look valid. Cancel safely on Escape, right-click, timeout, lost eligibility or reset. Keep AI on its direct play path. Optional targeting needs a separate card-specific decision.

## Verification and limits

Unity 6000.6.9f1 Play mode ran in a disposable project with a different product name and isolated preferences. Neither personal deck save was used. The temporary probe reproduced the current invalid-target rejection via real drag handlers on both seats. With a target supplied, the rules spent the right copy once, inserted it before its effect and emitted ordered events. AI skipped empty boards and appended with a valid enemy. See the design for stale slot and later-turn results.

[VerifyMinionPlacement](Tools/VerifyMinionPlacement.cs) passed existing placement, adjacency and both seats' left, middle and right drops. [VerifyCardDragInput](Tools/VerifyCardDragInput.cs) missed a simulated cancellation input after those checks. It passed unchanged on its own in a fresh Editor session, including Escape, right-click, pointer ownership and late release. Cause unresolved. These tests cover existing behaviour only. No new target-selection UI, Linux build, full match or visual review this batch.

The known Editor Search exception recurred. Earlier Linux ComputeBuffer shutdown warning, quitting from the collection, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Original exports and the local test environment are external to Git.

## Next boundary

Craig requested Ultra for this design. Stop here. Recommend **Ultra for Phase 3 batch 4** if Craig approves implementation. Only Craig can select the setting. Start with [CardDragResolver](Assets/_Project/Scripts/UI/CardDragResolver.cs), [EffectTester](Assets/_Project/Scripts/UI/EffectTester.cs), [TargetingRibbon](Assets/_Project/Scripts/UI/TargetingRibbon.cs) and [PlayerHand](Assets/_Project/Scripts/Cards/PlayerHand.cs). Coordinate pointer ownership, the deadline and one-time resolution. Test both seats, AI and stale callbacks using disposable cards and isolated preferences.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Keep hero and class work in Phase 4, card releases in Phase 5 and visual polish in Phase 8. Use original assets only.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
