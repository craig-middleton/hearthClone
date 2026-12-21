# HearthClone — rolling handoff

21 December 2026. Use `git log -1` for this main checkpoint. The previous checkpoint was `ec5387d`. Overwrite this single file in every main commit.

## Completed

Phase 1 remediation batch 1 addresses P1.1 in the [full code review](Docs/Recovery/Phase-1-code-review.md). [VerifyFrontEnd](Tools/VerifyFrontEnd.cs) starts with disposable preferences. Its saves, reloads and recovery use one in-memory store scoped to the [frontend controller](Assets/_Project/Scripts/UI/FrontEndController.cs) for the full asynchronous run. On exit it restores the original deck slots, selected deck, draft, pending recovery payload and menu. Production continues to use the existing v1 JSON and both original PlayerPrefs keys.

## Verification and limits

- Unity 6000.6.9f1 compiled and ran HearthstoneTable in a scratch project with a separate product name and preference directory. The real preference files were untouched.
- Focused checks passed for empty, single, multiple, full (27) and partially unreadable saves. The partial case verified exact recovery bytes and simulated cancellation after saving. Both synthetic production keys stayed identical and the original in-memory deck and draft were restored.
- The full VerifyFrontEnd passed from disposable empty data, covering menu transition guards, collection editing and reload, exact custom-deck composition in a match, opening and mulligan completion, and fresh Play after returning to the menu. The scratch Editor logged a Unity Search indexing exception during startup. No standalone build or visual review was run.

## Next authorised boundary

The [nine-phase roadmap](Docs/ROADMAP.md) remains the development guide. Visual polish is Phase 8. Batch 1 used High as requested. Recommend **Ultra for Phase 1 remediation batch 2** and wait for Craig to authorise the work and change the setting. The agent cannot switch it. Start from P1.3, reuse the readiness patterns in `VerifyFrontEnd` and `VerifyOriginalOpening`, and repair stale assumptions in the flow and spell verifiers before re-establishing the regression baseline. Keep saved-deck identifier migration in batch 3 and Linux player shader verification in batch 4.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
