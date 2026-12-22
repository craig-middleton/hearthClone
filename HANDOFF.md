# HearthClone — rolling handoff

22 December 2026. Use `git log -1` for this main checkpoint. Previous main was `bfaef19`. Overwrite this file in each main commit.

## Phase 1 batch 6 — profiling only

Read the [baseline report](Docs/Recovery/Phase-1-performance.md), [profiling instructions](Tools/Profiling/README.md) and [roadmap](Docs/ROADMAP.md). No production scripts, assets, saved decks or scenes changed. Timing scopes are inserted only in a disposable export. Reproduction uses committed HEAD. Summaries and object snapshots are committed. Scratch exports, binaries and full logs remain external.

Both isolated Linux development-player runs passed. Each included two collection visits, three scripted matches and two direct replays. Median 21st-card adds were 52.35 / 50.77 ms and about 4.84 MiB managed per frame. Adding it created at least 1,204 objects and removed 1,188. Scrolling stayed near 6 ms without rebuilding. Forced refresh cost was concentrated in hand rebuilding. The gameplay and burst cameras render behind menus. Sampled texture counts returned to baseline. Some inactive objects remain and the known ComputeBuffer shutdown warning recurred.

The initial release timing probe rejected its zero allocation readings. Use the two development summaries for comparisons. No GPU timings or leak proof. The unchanged Editor VerifyNativeCollection passed both viewport sizes in 10.29 seconds. The historical timeout did not recur and its precise cause remains unknown. Unity Search again logged a separate startup indexing exception. All testing used scratch product names and preference directories. The prior intermittent manual Player Two End Turn observation remains open.

## Next boundary

Craig requested High for batch 6. The agent cannot inspect or change the setting. Stop here. Recommend **Ultra for Phase 1 batch 7** and wait for Craig. Compare incremental collection edits first in FrontEndController, NativeCollectionPresentation and NativeCollectionWorldContent. Recheck hand refresh if justified. Repeat the same workload and verify scrolling, input, targeting, opening, mulligan, moving-card and lethal presentation. Preserve original assets, batch 3 deck compatibility and the nine phases. Visual polish stays in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
