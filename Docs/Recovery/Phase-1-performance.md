# Phase 1 batch 6 — collection and match performance

22 December 2026 · game revision `bfaef19` · [review §6](Phase-1-code-review.md#6-performance-and-memory) · [roadmap](../ROADMAP.md)

## Workload and controls

[Reproduction instructions](../../Tools/Profiling/README.md) cover the isolated Linux player, sampling and CSV output. The export included tracked game files only. No scene, production component or personal deck preference was edited. The player starts with an empty disposable store and never selects Save Deck.

- Ubuntu 26.10, Ryzen AI 7 450, integrated Radeon 860M, Mesa OpenGL Core, Unity 6000.6.9f1. Windowed 1280 × 720 on a 2560 × 1440 165 Hz desktop. Ultra graphics, vSync 1 and default frame-rate target. Graphics quality and Codex reasoning effort are separate settings.
- Each launch visits the collection twice. Each visit starts an empty editor, alternates next and previous pages 10 times, enters five cycles of f → fr → fro → frost → frostbolt → empty, adds 20 different cards, then adds and removes a 21st card 20 times. The tray scrolls between endpoints 40 times. Edits and searches run one per frame to expose rebuild work. This is a stress test, not measured human typing speed.
- Each launch plays three seeded Player One openings with two direct replays. Each match keeps the mulligan, measures a populated idle board, then forces 20 full refreshes with five cards in each hand and three minions on each side. A separate fixture uses real Arcane Explosion on each side, two AI attacks, a pending AI turn, handoff to turn 3, forced hero lethal and the result sequence. These are short controlled matches. The final result exits to the menu.
- Timing covers wall-clock frame intervals. Nested CPU scopes overlap. Scene object turnover is a lower bound from identity differences, including inactive objects. Snapshots interrupt sampling. Frame counts vary with the presentation rate. A 16.67 ms comparison corresponds to 60 Hz and is a reference point, not a new release requirement.

## Collection verification timeout

The [earlier report](https://github.com/craig-middleton/hearthClone/blob/c020445509e0f83433fc14da26549f94aceb1c16/HANDOFF.md) recorded over 100 seconds and about one frame per second. In the disposable Editor, the unchanged [VerifyNativeCollection](../../Tools/VerifyNativeCollection.cs) passed both sizes in **10.290 seconds**. A stopwatch around Main and an Editor update callback tracking changes in Time.frameCount recorded 1,144 frames. The 1200 × 900 pass began at 5.215 seconds after 1240 × 700. The largest observed gap was 658 ms, with none over 800 ms.

The verifier awaits multiple distinct frames for pages, filters, clicks, scroll and transitions. Batch 5 independently recorded 14 frames in 14 seconds while the Editor ran a hero death with the collection closed. At that cadence even short frame waits accumulate, and Unity caps scaled animation progress per frame. This makes Editor throttling a plausible contributor. The historical run lacks a trace that establishes the cause. Keep a wall-clock watchdog and record frame cadence, focus, viewport and last completed action when investigating another timeout.

## Measurement limits

The initial release-player probe completed all three match cycles and exported timing and object samples. Its allocation check then failed because the Mono per-thread counter returned zero throughout. Those zeros are invalid. The release timings give a cross-check only. Median add, remove and page frames were 44.29, 44.15 and 27.21 ms respectively while book idle and scroll were about 6 ms. Use the development-player runs below as the matched comparison baseline for batch 7.

The development build uses Unity's GC Allocated In Frame counter. Allocation rises on the first add after idle and alternates with subsequent add and remove frames. These are whole-frame managed bytes including profiling overhead. They cannot attribute allocations to a single function. GC.CollectionCount(0) changes count collection activity during each sample. Idle, actions and transitions include different amounts of engine work. The profiler is instrumented, graphics synchronization is enabled and these numbers describe one computer.

## Development player baseline

Both launches passed the workload checks. Full summaries are in [run 1](Profiling/run1.csv) and [run 2](Profiling/run2.csv). Pairs show run 1 / run 2. The last column counts frames over 16.67 ms across both runs. Allocation medians agreed within 0.1 KiB for the rows below.

| Frame workload | Samples per run | Median ms | p95 ms | Median KiB, run 1 | Over 16.67 ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Menu idle | 240 | 6.01 / 6.04 | 6.81 / 6.50 | 0.6 | 0 |
| Collection idle | 240 | 6.01 / 6.03 | 6.89 / 6.57 | 0.6 | 0 |
| Page change | 40 | 33.26 / 33.71 | 43.64 / 44.61 | 3026.4 | 80 |
| Search change | 60 | 16.37 / 17.64 | 40.04 / 36.08 | 1241.1 | 62 |
| Add to growing draft | 40 | 41.99 / 40.70 | 54.92 / 52.45 | 3952.0 | 80 |
| Add card 21 | 40 | 52.35 / 50.77 | 61.00 / 56.54 | 4953.5 | 80 |
| Remove card 21 | 40 | 51.53 / 51.34 | 61.67 / 55.99 | 4849.9 | 80 |
| Tray scroll | 80 | 6.05 / 6.05 | 6.59 / 6.43 | 0.7 | 0 |
| Match idle | 360 | 6.03 / 6.04 | 6.62 / 6.50 | 2.8 | 0 |
| Forced full refresh | 60 | 15.64 / 14.20 | 23.66 / 24.69 | 1585.3 | 46 |
| Confirm mulligan | 3 | 22.70 / 31.31 | 30.60 / 31.99 | 2956.7 | 6 |
| Human cast | 3 | 6.41 / 12.06 | 15.63 / 15.17 | 375.2 | 0 |
| End Turn with AI actions | 3 | 17.05 / 13.15 | 20.48 / 19.13 | 1207.9 | 3 |
| Play Again | 2 | 23.85 / 18.15 | 28.55 / 19.20 | 1636.2 | 4 |

## Where the time went

1. **Collection edits are the first priority.** All 160 add/remove frames exceeded 16.67 ms. Every edit, page and search change rebuilt the projected page once. Scrolling caused zero rebuilds. On add, the median synchronous Render took 11.65 / 10.62 ms, including 7.22 / 6.99 ms in RenderLibrary. Later UpdateContent took 26.30 / 21.94 ms, including 18.44 / 14.11 ms in Rebuild. The 80 add/remove frames per run saw 43 GC count increments in each launch. Test keeping unchanged card views and updating the affected quantities and tray row first. Compare search and paging separately.
2. **Hand refresh is the next candidate.** In the forced refresh, RefreshHandDisplay took 6.73 / 6.31 ms median versus 1.28 / 1.24 ms for RefreshBoardDisplay. End Turn called the board refresh four times per AI turn on the trigger frame. Six combat snapshot calls per run took 0.54 / 0.41 ms median each. AI area stage creation took 0.21 / 0.16 ms. The subsequent AI effect frames had p95 below 7 ms in both runs. Protect the lethal-view capture order, draw ownership, input gates and moving-card layers when comparing changes. Three casts or two replays per run give only directional evidence about spikes.
3. **Camera work persists behind menus.** Main Camera, SpellBurstCamera and TheBoxCamera each rendered on every sampled idle menu and book frame. Main and burst median CPU intervals in the menu were 0.135 / 0.131 ms and 0.117 / 0.121 ms respectively. In the book they were 0.150 / 0.141 and 0.125 / 0.121 ms. No GPU timings were collected. Confirm visibility and listener dependencies before considering changes. The measured CPU costs are small compared with collection edits.

## Object and texture lifetime

[First census](Profiling/objects1.csv) and [second census](Profiling/objects2.csv) show that adding card 21 introduced 1,204 GameObjects and removed 1,188 for a net increase of 16. Removing it reversed those counts. Each visit settled at 2,768 objects after the edits. The first forced full refresh introduced 638 objects in each match. Counts settled at 2,687 after the refresh series and 2,268 at each result.

The sampled render texture count rose from 7 in the menu to 8 on the populated board, 12 during the human area effect and 13 during AI combat (about 38.4 MiB). The area texture was gone after handoff. The result had 8 textures and the final menu returned to 7 (about 12.1 MiB). These are snapshots, not continuous peaks.

The first menu had 1,381 objects, both returns from collection had 2,000 and the final menu had 2,206. This includes inactive hierarchies. The collection book retains controls across visits. The counts do not explain every retained object or prove a leak. A longer retention test with ownership traces would be needed. Both players repeated the existing ComputeBuffer disposal warning on shutdown. No runtime exception occurred in the two development runs.
