# HearthClone — rolling handoff

25 December 2026. Use `git log -1` for the containing main checkpoint. Previous main was `c3966bc`. Overwrite this file in every main commit.

## Phase 3 batch 1 — turn ownership and game over

The four direct calls reproduced in the [readiness review](Docs/Recovery/Phase-2-readiness.md) now fail safely. [Board.CanAct](Assets/_Project/Scripts/Core/Board.cs) consults the single [TurnManager](Assets/_Project/Scripts/Core/TurnManager.cs) bound at StartGame. A board without a started turn rejects actions. Reusing a started board for another start is an error. Play Again creates a fresh board and players.

PlayerHand.PlayCard, Combat.TryAttack, HeroPower and AIController check the actor before mutating state. Either hero reaching zero health blocks further actions immediately. GameManager commits the result once and clears pending opponent completion, including on a draw. Existing mulligan, presentation, timer and manual input gates stay in the UI. Test models now start real turns and live spell checks and previews use the actual match context.

All 26 cards remain active. No changes to deck storage, recovery, scenes, card assets, rule effects, AI strategy or approved presentation. Keep [saved-deck compatibility](Docs/Recovery/Phase-2-deck-compatibility.md) and the 26 frozen aliases and permanent IDs intact.

## Verification and limits

Unity 6000.6.9f1 used disposable projects, a separate product name, isolated configuration and synthetic deck data. Personal primary and recovery saves were untouched. [Core rules](Tools/VerifyCoreRules.cs) passed 12 groups covering both seats, rejected actions without spending or events, legal actions after turn changes, targeting, Freeze and AI lethal. VerifyBoardsAndCharge also checked Taunt. [Lifecycle](Tools/VerifyGameManagerLifecycle.cs) passed manual and AI powers, single ownership, final results and no extra turn. The original external probe rejected all four calls. All 16 repository checks passed in the Editor. They covered placement drags on both sides, powers and battle, card parity, Charge, spell and combat snapshots, a synthetic saved deck, moving-card projection and Play Again with the other starter.

VerifyMatchFlowParity and VerifyTurnTimer covered both forced starters, 12 random openings, mulligan replacement, the Coin, timeouts, AI-first and queued attacks before the human clock resumes. ObserveMatchParity ran a full match through the UI with normal hands and timer. The AI won on turn 15 after 15 automated human actions. Result and menu cleanup passed.

An instrumented Linux build passed the core rules, lifecycle and seven AI groups, four area spells from each seat, turn changes and a deliberately missing particle material. The Linux project started from the committed menu and font assets. After the Editor run those three scratch files matched the local versions. Both projects used the same runtime code. No manual visual sign-off, balance review or release package. Preview helpers compiled without a manual preview session.

The existing Editor Search exception and Linux ComputeBuffer shutdown warning recurred. Quitting directly from the collection, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Original exports, builds, runners, probe and logs remain external to Git.

## Next boundary

Craig requested Ultra for this batch. Stop here and wait for Craig. Recommend **High** for a focused Phase 3 batch 2 on [P2.6](Docs/Recovery/Phase-1-code-review.md#p26--the-ui-can-suggest-an-unavailable-action). Use existing target and board-space rules to check whether an affordable card can be played without spending it. Start with Cards/CardData.cs, Cards/PlayerHand.cs, UI/EffectTester.cs and UI/NativeHandCardPresentation.cs under Assets/_Project/Scripts. Test Cone of Cold on empty boards and a minion on a full board, plus valid controls and an already used power. Preserve legal empty-board spells and separate AI strategy from legality.

Pause before broader targeting or effect-order work and recommend Ultra. Only Craig can inspect or change the setting. Follow the [nine-phase roadmap](Docs/ROADMAP.md). Keep class rules in Phase 4, approved card releases in Phase 5 and visual polish in Phase 8. Use only original assets. Always isolate frontend verification from personal preferences.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
