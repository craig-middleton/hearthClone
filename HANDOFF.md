# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `7cebb83`. Overwrite this file in every main commit.

## Unity 6.7 upgrade

This is a separate migration checkpoint after Phase 3 batch 8. Use [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) with Linux build support. The [manifest](Packages/manifest.json) and [lockfile](Packages/packages-lock.json) resolve 58 direct and 73 total packages, including URP 17.7.0, Input System 6.7.0 and uGUI 2.7.0. The migration includes the project package policy, UI Toolkit settings, graphics and audit settings, three render assets and 24 materials. Project Auditor now serializes an empty parameter list. The [Ubuntu setup](SETUP_UBUNTU.md), verification instructions and mulligan inspection helper use the new Editor.

Only URP asset version 10 → 11 was staged for the 25, 50 and 75 deck mesh materials. Their local texture assignments remain outside Git. No scene, prefab, gameplay script or [deck storage](Docs/Recovery/Phase-2-deck-compatibility.md) changes. Keep the original 14 exclusions below.

## Verification and limits

The disposable Editor and Linux player projects used exports from the index, separate product names and isolated preferences. No personal primary or recovery saves were used. All 542 LFS assets in the export matched their recorded hashes. Original source exports, scratch projects, players and logs are external to Git.

- Fourteen Play mode checks passed including deck migration and compatibility, database, rules, lifecycle, current cards, Mage spells, AI, menu, collection, frontend, both manual starters, nine moving-card cases and the Player Two rematch. Seven Python tests passed. The updated Mono path resolved. No historical asset regeneration was run.
- Linux built and passed direct quits from the filtered collection and unsaved draft, plus return to the menu. No parenting errors. The area test passed all four spells from each seat, the missing-material fallback and both handoffs. Background execution was enabled in the test harness only.
- The initial verification export used trimmed empty YAML fields in five files. Unity rewrote some spaces on import. All five original generated files were preserved for the commit. Git flags seven spaces after empty keys. The final export matched all 4,314 project inputs before the AI-first check, allowing for the scratch product name. AI-first passed. On exit the first Editor run recreated the existing BelweStats, FranklinRules and MenuSequence differences in scratch only.
- The known Editor Search startup exception, TextMeshPro shader deprecation warnings and two ComputeBuffer disposal warnings per Linux exit remain. Batch 8 ran a complete match on the upgraded working copy. This checkpoint did not repeat it or assess visual, audio or performance equivalence.

## Next boundary and open issues

Craig requested High for the migration only. Stop here. Recommend **Ultra for Phase 3 batch 9** for [cleanup interrupted by a failing listener](Docs/Recovery/Phase-3-effect-ordering.md#3-gaps-before-adding-triggered-effects). Pause for Craig to choose the task and setting. Only Craig can change it.

A throwing CardResolved observer can leave a dead Taunt after payment. Start with [PlayerHand.PlayCard](Assets/_Project/Scripts/Cards/PlayerHand.cs), [GameManager.AfterGameAction](Assets/_Project/Scripts/UI/GameManager.cs) and [AIController.TakeTurn](Assets/_Project/Scripts/AI/AIController.cs). Preserve one payment, lethal view capture, death cleanup and one result. Treat nested plays separately before death triggers. Both findings required injected listeners.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Use original assets only. [Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Keep class rules and [prototype decisions](Docs/Recovery/Phase-2-prototype-review.md) for Phases 4 and 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
