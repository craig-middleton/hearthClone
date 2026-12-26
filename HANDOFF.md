# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `f8d5560`. Overwrite this file in every main commit.

## Phase 3 batch 4 — Targeted minion placement and safe cancellation

Implemented the [batch 3 design](Docs/Recovery/Phase-3-targeted-minions.md). A friendly drop chooses the gap. A fresh click from the originating pointer chooses the character. [MinionTargeting](Assets/_Project/Scripts/UI/MinionTargeting.cs) keeps the exact copy, turn and ordered row. [MinionTargetButton](Assets/_Project/Scripts/UI/MinionTargetButton.cs) consumes stale releases. Only [PlayerHand](Assets/_Project/Scripts/Cards/PlayerHand.cs) spends mana, removes the copy, inserts the minion and runs the effect. Invalid clicks leave a valid choice open. Escape, right-click, loss of eligibility, focus loss, timeout, accepted End Turn and match reset cancel without payment. A queued click waits until after input and the turn clock.

All 26 active cards remain unchanged. None of the 16 active minions requires a chosen target. Spells, instant minion drops and direct AI play retain their existing paths. The new interaction uses the existing ribbon and face-up hand view. No scene, asset content, deck format, [save protections](Docs/Recovery/Phase-2-deck-compatibility.md) or approved presentation changed.

## Verification and limits

Unity 6000.6.9f1 ran in disposable projects with a different product name and isolated preferences. Neither personal deck save was used. Ten Editor checks passed across runs. [VerifyTargetedMinions](Tools/VerifyTargetedMinions.cs) covered both seats, all chosen target types, invalid and duplicate clicks, stale releases, duplicate copies, loss of source, row reorder, lethal cleanup, timing and menu exit. Other passes were VerifyCoreRules, VerifyAIParity, VerifyGameManagerLifecycle, VerifyCardDragInput, VerifySharedTargeting, VerifyMinionPlacement, VerifyTurnTimer, VerifyNativeHandOutlines and VerifyMatchFlowParity (hands). Shared targeting now uses MatchReadiness for the opening.

A separate Editor probe initially missed Escape. With explicit Input System updates in the gameplay buffer, the probe observed both virtual Escape and right-click presses. Each cleared the pending choice with the original card, mana, board and event count intact. Disabling the controller, a later turn with the same actor, first-slot placement over an ally, game over and restart also passed. No physical mouse or keyboard playtest.

An instrumented Linux player passed 14 core and eight AI groups, lifecycle and both seat fixtures, including expiry on the click frame, End Turn through an AI return and menu exit. The Linux runner, original exports, disposable projects and logs are external to Git. No full match, manual visual review or release certification this batch.

One Editor run exited Play mode during VerifyTurnTimer. Cleanup hit a destroyed BattleEffects object. The same check passed in a fresh run. The known Editor Search startup exception and Linux ComputeBuffer shutdown warning recurred. Collection quit, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open.

## Next boundary

Craig requested Ultra for this implementation. Stop here. Recommend **High for a focused Phase 3 effect ordering review** if Craig approves. Only Craig can change the setting. Start with PlayerHand.PlayCard, [GameManager.AfterGameAction](Assets/_Project/Scripts/UI/GameManager.cs), [AIController.TakeTurn](Assets/_Project/Scripts/AI/AIController.cs) and [VerifyCoreRules](Tools/VerifyCoreRules.cs). Review area snapshots, adjacency across insertion and death cleanup before adding effects. Current coverage uses single-target minions. Optional targeting and any changes to effect order need their own decision.

Follow the [nine phases](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Leave class rules to Phase 4, card releases to Phase 5 and visual polish to Phase 8. Use original assets only.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
