# HearthClone — rolling handoff

21 December 2026. Use `git log -1` for this main checkpoint. The game baseline remains `c020445`. Overwrite this single file in every main commit.

## Completed and current direction

Craig approved the [nine-phase roadmap](Docs/ROADMAP.md). Read the **[full Phase 1 code review](Docs/Recovery/Phase-1-code-review.md)** for priorities, evidence, test scenarios and limitations. Keep the earlier [code audit](Docs/Recovery/Code-audit.md) as historical evidence. Read [project status](PROJECT_STATUS.md) and relevant [history](PROJECT_HISTORY.md) before implementation.

Phase 1 review is complete. All eight proposed remediation batches remain open. This checkpoint publishes the plan, full report and rolling handoff only. No code, scene, asset, settings, saved deck or gameplay changes. Visual polish is deferred until Phase 8. Stop after publishing and wait for Craig's next instruction.

## Next recommended task for a fresh conversation

Craig requested Ultra for the review. Recommend **High for remediation batch 1 only**, then **Ultra for batch 2** when Craig asks to proceed. The agent cannot change effort settings. Check with Craig at useful boundaries and respect his credit budget.

1. Read P1.1 in the review, [VerifyFrontEnd.cs](Tools/VerifyFrontEnd.cs) and [FrontEndController.cs](Assets/_Project/Scripts/UI/FrontEndController.cs). The current fixture writes real preferences. Avoid running it against Craig's saves.
2. When authorised, isolate all fixture save, load, reload and recovery operations using disposable storage. Protect both `HearthClone.SelectedDeck.v1` and `HearthClone.SelectedDeck.v1.recovery`, including interruption or failure. Keep the production storage format, existing deck selection and normal behaviour unchanged.
3. Verify using isolated empty, existing, full and partially unreadable data. Check that test operations cannot write either real key or leave a test deck active. Report actual coverage and limitations. Update this handoff, commit only intended files to main, push, verify and stop after that batch.

Leave migration, broader test repairs, database changes and visual polish for separate work. Preserve Save Deck, Clear Deck, approved menus, opening, mulligan, moving-card layers, match presentation and gameplay. Follow the original-assets-only rules in [AGENTS.md](AGENTS.md).

## Verification and limits

- Static review traced 1,281 project files from HearthstoneTable with no unresolved external GUIDs in the scan. No Unity launch, live verification, profiling, player build or personal preference access during review or publication. Standalone shader inclusion, runtime scenarios and performance remain open.
- Previous checkpoint `c020445` refined My Decks frame shadows, empty slot trim and idle scrollbar cover. [Before and after](Docs/Previews/Collection-Deck-Trim.png). Focused browser checks passed at 1240 × 700 and 1200 × 900. Temporary 0, 7, 8 and 27 deck probes and menu handoffs passed. The actual one-deck preference stayed byte-identical. Full VerifyNativeCollection exceeded 100 seconds at roughly one frame per second. No complete suite pass was established.
- Unity was last reported stopped on a clean HearthstoneTable, 15 roots, auto tick off, Full HD restored and Console clear. This was not rechecked for the documentation commit. Full captures, temporary probes and source recovery exports remain external to Git.

## Local exclusions

Preserve all 14 pre-existing changes outside this commit. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs.
