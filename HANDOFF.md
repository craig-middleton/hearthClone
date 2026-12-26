# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `0b2e236`. Overwrite this file in every main commit.

## Phase 3 batch 5 — Effect ordering and death resolution

[Review and reproduction steps](Docs/Recovery/Phase-3-effect-ordering.md) complete. Documentation only. The 26 active cards, [targeted placement](Docs/Recovery/Phase-3-targeted-minions.md), AI, presentation and [deck protections](Docs/Recovery/Phase-2-deck-compatibility.md) are unchanged.

All four active area spells reported the correct targets. A temporary minion carrying Cone of Cold exposed a gap. PlayerHand captures affected minions before insertion and the effect calculates them again afterwards. Inserting beside a friendly target changed the hit list in 84 of 224 friendly cases. All 224 enemy cases agreed. No active minion uses this combination.

Two injected listeners exposed separate risks. An exception after payment skipped the played event and left a dead Taunt until cleanup. A nested play finished before the first played event. Preserve capture of lethal views before cleanup, one-way result commitment and AI cleanup between actions. Decide how to handle failing callbacks and nested actions before adding death triggers.

## Verification and limits

Unity 6000.6.9f1 Play mode used a disposable project with a separate product name and isolated preferences. No personal primary or recovery save was used. All 164 compared scripts, assets and scene files matched. VerifyCoreRules (14 groups), VerifyAIParity (eight), VerifyMageSpells (six) and VerifyGameManagerLifecycle passed. A separate model probe checked ten active casts, 448 synthetic plays, mutual deaths from both seats, power cleanup, an AI sweep followed by a summon and attack, lethal fatigue and delayed AI handoff. The mismatches and interruption cases were reproduced and remain unfixed.

No new Linux build, full match or visual review this batch. The Editor Search startup exception recurred. Earlier Linux ComputeBuffer shutdown warning, collection quit, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Original exports and the Unity test environment remain external to Git.

## Next boundary

Craig requested High for review. Stop here. Recommend **Ultra for Phase 3 batch 6** if Craig approves a focused fix for area selection across insertion. Pause for Craig to choose the setting. Only Craig can change it.

Start with [PlayerHand.PlayCard](Assets/_Project/Scripts/Cards/PlayerHand.cs), [IAreaDamageEffect](Assets/_Project/Scripts/Effects/IAreaDamageEffect.cs), its three implementations and [AreaSpellAnimator](Assets/_Project/Scripts/UI/AreaSpellAnimator.cs). Preserve pre-summon target validation, insertion before execution and read-only AI previews. Share the actual ordered hits between execution and the event. Add permanent coverage in [VerifyCoreRules](Tools/VerifyCoreRules.cs) and [VerifyMageSpells](Tools/VerifyMageSpells.cs). Keep trigger policy separate.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Leave class rules to Phase 4, card releases to Phase 5 and visual polish to Phase 8. Use original assets only.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
