# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous main was `e6266f5`. Overwrite this file in every main commit.

## Phase 3 batch 2 — legal action hints

[Finding P2.6](Docs/Recovery/Phase-1-code-review.md#p26--the-ui-can-suggest-an-unavailable-action) is addressed for the current roster. [PlayerHand.HasLegalPlay](Assets/_Project/Scripts/Cards/PlayerHand.cs) checks the current turn, exact hand copy, cost, space and availability of a valid target. It shares preconditions with PlayCard and target rules with [CardTargeting](Assets/_Project/Scripts/Cards/CardData.cs). Only an actual play validates a specific drop and resolves effects. AIController filters legal candidates before its existing strategy checks.

HandDisplay binds a live eligibility callback for the original hand outlines. EffectTester checks cards, attacks and powers for the controlled seat. Temporary input locks suppress the no-plays hint. Manual Player Two returns to the playable face with the existing End Turn clip. Hover and timeout feedback are separate. No change to drag permissions, cards, deck format, scenes or presentation assets. All 26 remain active. Keep the [saved-deck protections](Docs/Recovery/Phase-2-deck-compatibility.md).

## Verification and limits

Unity 6000.6.9f1 ran in disposable copies with a separate product name and isolated preferences. Personal primary and recovery saves were untouched. Eight Editor checks passed. [VerifyCoreRules](Tools/VerifyCoreRules.cs) covered all current target requirements, rejected and stale copies, dead targets, turn changes and side effects. [VerifyNativeHandOutlines](Tools/VerifyNativeHandOutlines.cs) checked original geometry and material, actual outlines and End Turn colour for both seats, an empty Cone of Cold, target changes on a retained view, full and reopened boards, frozen and ready attacks, used and unused powers and legal empty-board Arcane Explosion. The other checks were VerifyAIParity, VerifyGameManagerLifecycle, VerifyMageSpells, VerifyCardDragInput, VerifyMatchFlowParity (hands) and VerifyTurnTimer.

An instrumented Linux player passed 13 core and seven AI groups and the Player One hint scenarios. A warmed-up loop of 10,000 empty-board Cone queries allocated zero managed bytes on the calling thread. This excludes rendering and other UI work. No full match or manual visual review this batch. Original exports, scratch projects, Linux runner and logs remain external to Git.

The existing Editor Search exception and Linux ComputeBuffer shutdown warning recurred. Quitting from the collection, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open.

## Next boundary

Craig requested High for this batch. Stop here. Recommend **Ultra for Phase 3 batch 3** to design chosen-target minion placement and cancellation. Pause for Craig to approve scope and select the setting. The agent cannot inspect or change it.

Start with UI/CardDragResolver.cs, Cards/CardData.cs, Cards/PlayerHand.cs and AI/AIController.cs under Assets/_Project/Scripts. No current minion needs a chosen target. A future one will need a target-selection step after choosing a slot, with safe cancellation before spending mana or removing the card. Test both seats and AI with disposable fixtures. Preserve opening, mulligan, moving-card layering, hand reuse and the original presentation. Isolate all frontend checks from personal preferences.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Keep class rules in Phase 4, approved card releases in Phase 5 and visual polish in Phase 8. Use only original assets.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
