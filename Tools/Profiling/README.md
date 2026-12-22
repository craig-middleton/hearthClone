# Phase 1 Linux profiling workload

Use a quiet Ubuntu desktop with graphics enabled, Unity 6000.6.9f1, Linux build support, Python 3, Git LFS and tar. Run from the repository root. Use a new output path outside the checkout. The command exports **committed HEAD** with Git LFS assets, so uncommitted game changes are excluded. For a comparison before committing, apply the candidate patch to a separate disposable export and record the patch and revision.

```bash
OUT=$(mktemp -d)/profile
python3 Tools/Profiling/profile.py "$HOME/Unity/Hub/Editor/6000.6.9f1/Editor/Unity" "$OUT"
python3 Tools/Profiling/summarize.py "$OUT"/run*
```

The runner exports Assets, Packages and ProjectSettings into a new directory, changes the product name, adds timing scopes to the exported UI scripts and builds a development player for HearthstoneTable. It sets XDG_CONFIG_HOME separately for the Editor and each player. Never install the harness into the working game. The profiling workload edits disposable drafts and exits through Back. It never saves a deck.

The default is two consecutive launches at 1280 × 720. Keep the player visible and avoid other workloads. Check the revision file, build result, actual resolution, graphics backend, quality settings, exceptions and PROFILE PASS in each player log. A failed process may leave partial CSVs. Retain successful runs separately. Preserve the same workload, machine, display settings and build options for comparison.

## Reading the data

- samples.csv records cycle, Unity frame index, phase, metric, milliseconds, a numeric counter and GC.CollectionCount(0) delta. Only frame rows use the bytes column for allocation, from Unity’s GC Allocated In Frame recorder. This measures managed allocation across the frame including engine and probe overhead. Method and camera scopes do not report bytes. The auxiliary gcEvents rows contain a raw current-thread GC.Alloc marker value of unspecified units and are excluded from summaries. The two counters must never be added together.
- A frame spans one NextFrameAsync interval measured by a monotonic clock. An action covers the synchronous call only. Method scopes are inclusive. For example, Render contains RenderLibrary and UpdateContent contains Rebuild. Do not sum nested measurements. Actions exercise controller or button callbacks without pointer travel. The original collection verifier separately exercises raycasts.
- Camera rows time the CPU interval between SRP beginCameraRendering and endCameraRendering. These include pipeline work and possible waits. GPU execution is asynchronous. Use invocation counts and compare like camera names. These timings alone cannot establish savings from disabling cameras.
- objects.csv counts loaded scene GameObjects, including inactive objects, and created RenderTextures across the process. Added and gone compare identities at consecutive snapshots. The first snapshot starts from an empty set. Short-lived intermediates between snapshots are missed. RT bytes are Unity runtime memory estimates. Mono used bytes include profiling buffers and garbage awaiting collection. No forced GC. Census calls and the following four frames are excluded from timings, so measured action sequences are not continuous end-to-end durations.
- summary.csv groups each phase and metric across cycles within one process. Each row counts calls, using the ordinary median and nearest-rank p95. A small sample's p95 can equal its maximum. Compare whole frames, synchronous scope costs, object turnover and GC together. Keep cold starts and short bursts separate from stationary samples.
