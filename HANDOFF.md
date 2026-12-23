# HearthClone — rolling handoff

23 December 2026. Use `git log -1` for the containing main checkpoint. The reviewed main baseline was `edd5a10`. Overwrite this file in every main commit.

## Phase 2 batch 5 — ready for Phase 3

Read the [readiness review](Docs/Recovery/Phase-2-readiness.md) and [nine-phase roadmap](Docs/ROADMAP.md). This is a documentation checkpoint. Phase 3 implementation has not started. Both scenes retain all 26 active cards, 11 identified prints and 15 prototypes. The Coin stays separate. No replacements are approved. The [database](Docs/Recovery/Phase-2-card-database.md) and [deck protections](Docs/Recovery/Phase-2-deck-compatibility.md) support continuing rules work. Preserve every saved identity and both preference versions.

## Verification and limits

The two scene lists matched the original order at `5397907`. All permanent IDs and frozen aliases matched. Only the 11 print records changed in those card assets. Unity 6000.6.9f1 ran in a disposable project with a separate product name, isolated configuration and synthetic decks. VerifyCardDatabase, VerifyDeckMigration, VerifyDeckCompatibility, VerifyCoreRules (11 groups) and VerifyGameManagerLifecycle passed. Personal primary and recovery saves were untouched.

An isolated probe reproduced direct off-turn card, attack and power acceptance and direct Armor Up after the opponent died. Normal input callers check turns. The AI lethal guard passed. An affordable Cone of Cold on empty boards and a Wisp on a full board were correctly rejected. The action hints still use incomplete checks. See the review for reproduction steps and acceptance cases.

The existing Editor Search exception recurred. No full match, Linux rebuild, visual review or balance assessment this batch. Batch 4 covered the retirement UI, frontend, collection, opening, mulligan, moving cards, restart and an instrumented Linux build. The ComputeBuffer shutdown warning, quitting from the book, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Exports, scratch projects, probe and logs are external to Git.

## Next boundary

Craig requested High for this review. Stop here. Recommend **Ultra for Phase 3 batch 1** because shared turn ownership and game-over checks span cards, combat, powers, human controls and AI. Pause for Craig to select the setting and approve scope. The agent cannot inspect or change it.

Start in Assets/_Project/Scripts with Core/TurnManager.cs, GameContext.cs, Combat.cs, HeroPower.cs and Cards/PlayerHand.cs. Trace UI/GameManager.cs and AI/AIController.cs. Add rejection and valid-action tests to Tools/VerifyCoreRules.cs and Tools/VerifyGameManagerLifecycle.cs. Preserve normal targeting, manual Player Two, end-of-turn AI completion and Play Again. Always isolate frontend checks from personal preferences.

Keep class rules in Phase 4 and approved card releases in Phase 5. The identified pool supplies only 22 copies at two each. Keep original assets and approved presentation. Visual polish waits for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
