# HearthClone — rolling handoff

27 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `8bbaaf6`. Overwrite this file in every main commit.

## Phase 4 batch 1 — Hero and power ownership

[Implementation and verification](Docs/Recovery/Phase-4-hero-ownership.md). [Player](Assets/_Project/Scripts/Core/Player.cs) owns a fixed hero and power for the match. [EffectTester](Assets/_Project/Scripts/UI/EffectTester.cs) exposes `playerOneHero` and `playerTwoHero` as Inspector and code settings. Defaults remain Jaina then Garrosh. Either seat can use either hero, including mirrors. Play Again keeps both heroes and the selected deck. Reuse the original portraits and power materials with the existing seat rigs.

- [HeroPower](Assets/_Project/Scripts/Core/HeroPower.cs) checks ownership, target and payment. Fireblast can aim from either manual seat. The AI targets the opposing hero. Armor Up immediately targets its owner. Pending aim belongs to a player and turn.
- [Board.TryResolveAction](Assets/_Project/Scripts/Core/Board.cs) guards both cards and powers through synchronous notifications. [GameManager](Assets/_Project/Scripts/UI/GameManager.cs) logs individual power listener errors, lets later observers capture lethal targets and performs cleanup after the guard releases. Both [Phase 3 listener failures](Docs/Recovery/Phase-3-readiness.md#protect-power-cleanup-before-adding-listeners) have regression coverage.
- Menus, save format, deck rules, scenes and assets are unchanged. No player-facing selection or persistence yet. Keep all 26 active cards and mixed decks. Verified Mage plus Neutral supplies 22 cards and Warrior plus Neutral supplies 8 of 30. The [15 prototypes](Docs/Recovery/Phase-2-prototype-review.md) have no verified class.

## Verification and limits

Disposable [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) Editor and Linux projects each matched 165 checked project inputs. A scratch product name, isolated configuration and in-memory deck stores kept personal primary and recovery preferences untouched. Scratch projects, probes, logs and original recovery exports are external to Git.

All 15 Editor checks passed across runs. These covered rules, lifecycle, AI, database, migration and deck compatibility, both starters, default and swapped powers, targeting, timer, placement and drag. [InterruptedPower and InterruptedCleanup](Tools/VerifyGameManagerLifecycle.cs) deliberately logged two power and seven card listener errors. After placement, the drag check missed a simulated cancellation. It passed unchanged in a fresh Editor. The intermittent miss remains unexplained.

The Linux build and standalone probe passed swapped artwork bindings, Player One armor, AI Fireblast into armor, queued handoff, both mirrors and invalid assignment rejection. Known Editor Search startup exception, TextMeshPro shader warnings and two Linux ComputeBuffer disposal warnings recurred. No full match, visual review or profiling.

## Next boundary

Craig requested Ultra for this batch only. Stop here. Recommend **High for Phase 4 batch 2** to review the hero selection flow and saved-deck compatibility before implementation. Pause for Craig to choose scope and setting. Only Craig can change it.

Trace [FrontEndController](Assets/_Project/Scripts/UI/FrontEndController.cs) through EffectTester. Review [DeckArchive](Assets/_Project/Scripts/Cards/DeckArchive.cs) and the [compatibility constraints](Docs/Recovery/Phase-2-deck-compatibility.md). Rewriting one v2 slot can drop unknown hero fields elsewhere. Decide where a choice belongs and how old decks, backup recovery, Save Deck and Clear Deck should behave before adding fields.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Use original assets only. [Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Define [death ordering](Docs/Recovery/Phase-3-effect-ordering.md) before triggers. Keep card releases for Phase 5, combined lethal decisions for Phase 6 and polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
