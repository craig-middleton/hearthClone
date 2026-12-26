# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `b66df2a`. Overwrite this file in every main commit.

## Phase 3 batch 6 — Area hit reporting

[Fix and regression cases](Docs/Recovery/Phase-3-effect-ordering.md#batch-6-fix) complete. [PlayerHand](Assets/_Project/Scripts/Cards/PlayerHand.cs) still validates the chosen character before the summon exists. After payment and insertion, the three [area implementations](Assets/_Project/Scripts/Effects/IAreaDamageEffect.cs) each select once before the first hit. Damage, Freeze and CardPlayed use the same ordered list, even if the incoming minion dies. Direct Execute and read-only AI previews still work.

The 26 active cards, including 16 minions, are unchanged. Only a disposable minion needed the fix. A summon that dies before it has a view still has no individual animation. The event includes it and existing lethal views retain their holds. No changes to presentation, storage or [deck compatibility](Docs/Recovery/Phase-2-deck-compatibility.md).

## Verification and limits

Unity 6000.6.9f1 used two disposable projects with a separate product name and isolated preferences. Neither personal primary nor recovery saves were used. All 165 compared runtime scripts, assets and scene files matched each project.

- Play mode passed 15 core, nine AI and seven Mage groups, current card parity, lifecycle, both manual targeting seats and turn timer checks including AI timeout. [AreaPlacementMatrix](Tools/VerifyCoreRules.cs) passed all 448 plays. The original probe independently reported zero mismatches across 224 friendly and 224 enemy placements, down from 84 friendly. Ten active spell controls passed.
- The first new input check ran before LateUpdate. [VerifyTargetedMinions](Tools/VerifyTargetedMinions.cs) now records the hold during CardPlayed and waits for cleanup. The complete rerun passed.
- An instrumented Linux player passed the core, AI and 448 placement checks. Both seats passed targeted input, all four active area spells, particle output, cleanup and turn handoffs. One cast with deliberately missing material resolved safely. No full match, visual review or release certification. Scratch runners, builds, original exports and logs remain external to Git.

## Next boundary and open issues

Craig requested Ultra for batch 6 only. Stop here. Recommend **High for a focused Phase 3 batch 7 check of manual Player Two End Turn**. Pause for Craig to choose the next task and setting. Only Craig can change it.

1. Two earlier checks at `2296e44` timed out on a Player Two start. A separate probe passed. This batch started with Player One. Reproduce a Player Two start through the Coin and first draw, recording [opening](Assets/_Project/Scripts/UI/NativeOpeningSequence.cs), [face refresh](Assets/_Project/Scripts/UI/EffectTester.cs) and [button state](Assets/_Project/Scripts/UI/NativeTurnButtonPresentation.cs) before changing timing.
2. Schedule a separate High check for the eight parenting errors observed at `7e81489` on Linux quit with the collection open. Compare returning to menu first. Inspect [ReleaseContent](Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs) and [ReleaseLibrary](Assets/_Project/Scripts/UI/FrontEndController.cs).
3. Before death triggers, use **Ultra** for [interrupted cleanup and nested actions](Docs/Recovery/Phase-3-effect-ordering.md#3-gaps-before-adding-triggered-effects). Injected listeners can strand a dead Taunt after payment or start another play before CardPlayed. Preserve capture before cleanup and a single result.
4. Editor Search startup exception and Linux ComputeBuffer shutdown warning recurred. [Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Keep class rules and the [15 unresolved prototypes](Docs/Recovery/Phase-2-prototype-review.md), including Mage Pupil, for Phases 4 and 5. Keep combined spell and attack wins for Phase 6.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Use original assets only. Visual polish stays in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
