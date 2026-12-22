# HearthClone — rolling handoff

22 December 2026. Use `git log -1` for the containing main checkpoint. Previous main was `dd259bd`. Overwrite this file in each main commit.

## Phase 1 batch 7 — measured optimisations

Read the [comparison and verification report](Docs/Recovery/Phase-1-optimisation.md), [baseline](Docs/Recovery/Phase-1-performance.md) and [nine-phase roadmap](Docs/ROADMAP.md). The report, four summary and object CSVs, updated fixtures and six runtime scripts are part of this checkpoint. Scratch projects, full logs, raw timing samples, builds and local recovery evidence remain outside Git.

FrontEndController and NativeCollectionWorldContent keep unaffected input and visual rows during edits. NativeCollectionPresentation combines updates and still rebuilds for mode and viewport changes. Up to one extra page of cards is cached until the book closes. HandDisplay checks ordered copies, face data, bindings and fan state before retaining views and still binds active draws. No asset, scene, deck storage, gameplay rule or camera change.

Both isolated Linux development-player runs passed the batch 6 workload. Median add time for card 21 fell from 52.35 / 50.77 ms to 5.99 / 6.04 ms. All 160 repeated add/remove frames stayed under 16.67 ms. Forced full refresh fell from 15.64 / 14.20 ms to 6.06 / 6.11 ms. Caching raises the settled open editor count from 2,768 to 3,487 objects after edits. After closing it fell from 2,000 to 1,600. Page and search spikes remain. Mulligan confirmation and replay still exceeded 16.67 ms in the small samples. No GPU timings, long-term leak test or visual review.

## Verification and limits

Disposable Unity products and preference directories only. VerifyFrontEnd used in-memory storage. No real primary or recovery save was used. VerifyNativeCollection passed at 1240 × 700 and 1200 × 900. Menu handoffs, frontend save/reload, hand reuse and duplicate order, manual concealment changes, both starters, mulligan, draw continuity, moving-card projection, shared targeting, area input gates, AI-first, combat snapshots and opponent hero death with replay/reset passed. Only scratch copies of VerifySharedTargeting and VerifyOriginalDrawAndDecks used updated MatchReadiness waits.

One initial hand-only Editor run missed a simulated cancellation. VerifyCardDragInput then passed twice unchanged with the combined code. The known Unity Search startup indexing exception and player ComputeBuffer shutdown warning recurred. Neither player logged a runtime exception. The previous intermittent manual Player Two End Turn observation remains open.

## Next boundary

Craig requested Ultra for batch 7. The agent cannot inspect or change the setting. Stop here and wait for Craig. Recommend **High for Phase 1 batch 8**. Use the [code review](Docs/Recovery/Phase-1-code-review.md) and [audit](Docs/Recovery/Code-audit.md) to identify superseded scripts in Tools, validate inputs before writes and limit scene saves. Preserve original assets, deck compatibility and the nine phases. Visual polish stays in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
