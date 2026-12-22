# Phase 1 batch 7 — collection and hand refresh

22 December 2026 · [Batch 6 baseline](Phase-1-performance.md) · [Reproduction](../../Tools/Profiling/README.md) · [Roadmap](../ROADMAP.md)

## What changed

A draft edit keeps the library cards in place. The controller updates remaining copies and button availability, including the 30-card limit. It inserts or retires rows in cost and name order and updates quantities on existing rows. The world tray mirrors those rows without adding input handlers. Layout and projection updates are combined once per frame. Switching between My Decks and an editor or resizing the viewport still rebuilds the projected surfaces.

Paging and filtering reuse the card's input and world view. Each input keeps a single listener. Up to eight extra cards remain inactive until reused or evicted. Closing the book releases these objects after the menu transition. The memory cost while the book is open is visible in the object counts below.

HandDisplay retains views when the ordered copies, face data, owner, callbacks, prefab, visibility and fan state still match. Hover can change sibling order. A draw in progress still binds to its destination. Replacements and concealment changes use the existing rebuild. The board, cameras, spell and lethal capture paths are unchanged. Batch 6 found small camera CPU costs and did not measure GPU time.

## Like-for-like comparison

Both development-player runs used the same Linux machine, Unity 6000.6.9f1, 1280 × 720 window, OpenGL Core, Ultra graphics and vSync 1 as batch 6. The disposable export used the unchanged game baseline from `bfaef19` (identical game files in `dd259bd`) plus this commit's six UI scripts and the same probes. Both launches used separate empty preference directories. Both completed two collection visits and three seeded matches including two replays, area spells, AI actions, lethal and return to menu.

[Run 1](Profiling/batch7-run1.csv) and [run 2](Profiling/batch7-run2.csv) give per-phase timings. Timing pairs show run 1 / run 2. Both runs agreed on allocation medians to 0.1 KiB for these rows. Arrows compare batch 6 to batch 7. Allocations are whole-frame managed KiB including instrumentation. The last column combines both launches.

| Frame | Samples per run | Before median ms | After median ms | After p95 ms | Median KiB before → after | Frames over 16.67 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Add to growing draft | 40 | 41.99 / 40.70 | 6.09 / 6.01 | 6.52 / 6.63 | 3952.0 → 106.5 | 80 → 0 |
| Add card 21 | 40 | 52.35 / 50.77 | 5.99 / 6.04 | 7.30 / 6.41 | 4953.5 → 114.8 | 80 → 0 |
| Remove card 21 | 40 | 51.53 / 51.34 | 6.08 / 6.12 | 7.02 / 6.44 | 4849.9 → 10.9 | 80 → 0 |
| Page change | 40 | 33.26 / 33.71 | 16.19 / 16.29 | 27.36 / 27.19 | 3026.4 → 144.3 | 80 → 25 |
| Search change | 60 | 16.37 / 17.64 | 7.15 / 7.45 | 25.07 / 25.19 | 1241.1 → 139.8 | 62 → 32 |
| Tray scroll | 80 | 6.05 / 6.05 | 6.04 / 6.02 | 6.49 / 6.41 | 0.7 → 0.7 | 0 → 0 |
| Collection idle | 240 | 6.01 / 6.03 | 6.03 / 6.05 | 6.60 / 6.52 | 0.6 → 0.6 | 0 → 0 |
| Forced match refresh | 60 | 15.64 / 14.20 | 6.06 / 6.11 | 7.00 / 7.35 | 1585.3 → 251.2 | 46 → 0 |
| Match idle | 360 | 6.03 / 6.04 | 6.04 / 6.05 | 6.54 / 6.42 | 2.8 → 2.8 | 0 → 0 |
| Confirm mulligan | 3 | 22.70 / 31.31 | 29.53 / 31.73 | 42.02 / 47.02 | 2956.7 → 2956.6 | 6 → 6 |
| Play Again | 2 | 23.85 / 18.15 | 21.37 / 20.36 | 23.65 / 22.96 | 1636.2 → 1636.2 | 4 → 4 |

## Where the savings came from

- Draft edits, page changes, search and scrolling triggered zero full world rebuilds. Each run had six rebuilds across entry, New Deck and Back. On card 21, UpdateContent fell from 26.30 / 21.94 ms to 1.42 / 1.34 ms median. Across 160 add/remove frames the GC count increased 86 times before and zero times after.
- The median RefreshHandDisplay call fell from 6.73 / 6.31 ms to 0.021 / 0.021 ms with unchanged hands. The first forced refresh created 168 objects in place of 638. This fixture refreshes a populated board repeatedly. Real draws and plays still change hands.
- Page and search spikes remain. This workload alternates two pages and does not measure all possible cache misses. All six mulligan confirmations and four replays still exceeded 16.67 ms. The first run's mulligan median increased. These short samples cannot establish a trend. No general match frame rate or GPU speedup is claimed.

## Object lifetime

The [first](Profiling/batch7-objects1.csv) and [second](Profiling/batch7-objects2.csv) snapshots count inactive objects too. Adding card 21 created 16 GameObjects and removed zero, compared with 1,204 created and 1,188 removed. Removing it reversed the counts. Objects created and retired between samples are invisible to this method.

Caching raises the settled count in the open editor from 2,768 to 3,487 after edits. Both visits returned to 1,600 on close, down from 2,000. Match results settled at 1,868 and the final menu at 1,806, down from 2,268 and 2,206 respectively. Render texture counts matched the baseline at each sample, ranging from 7 to 13 and ending at 7. These short runs cannot rule out leaks. Both players logged the existing ComputeBuffer disposal warning on shutdown.

## Regression checks

All checks ran in disposable Unity projects with separate product names and preference directories. The frontend save/reload test also substituted in-memory preferences. No personal primary or recovery deck key was used. No scene, imported asset, storage format or gameplay rule changed.

- [VerifyNativeCollection](../../Tools/VerifyNativeCollection.cs) passed at 1240 × 700 and 1200 × 900. The checks cover page and row reuse, both copies, button availability, paging, filters, all 26 card details, hit alignment, scroll, removal, clear, draft cancellation and camera cleanup. VerifyFrontEnd and VerifyMenuContentHandoffs passed, including deck selection, reload, exact match composition and transition cancellation.
- [VerifyMatchFlowParity](../../Tools/VerifyMatchFlowParity.cs) passed the openings, area, ai-first and hands scenarios. The new hands fixture checks unchanged views, swapping copies with the same face, manual reveal and return to AI control. VerifyMovingCardProjection passed nine cases across three viewports. VerifySharedTargeting and VerifyOriginalDrawAndDecks passed with the current MatchReadiness waits applied only to scratch copies. These exercised targeting, draw continuity, hover ordering and restart.
- VerifyCardDragInput missed a simulated cancellation in the initial hand-only session. The unchanged check passed twice with the combined changes, including Escape and right-click cancellation. VerifyNativeCombatSnapshots passed combat ownership, input suppression, lethal impact and cleanup. VerifyNativeHeroDeath passed the opponent death, delayed result, Play Again, corner reset, menu and new match checks. The known Unity Search indexing exception appeared at Editor startup. Neither Linux player logged a runtime exception.

These were functional and profiling checks. No new visual review or client comparison was performed.
