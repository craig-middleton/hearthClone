# HearthClone — rolling handoff

22 December 2026. Use `git log -1` for the containing main checkpoint. Previous main was `2b27378`. Overwrite this file in each main commit.

## Phase 1 batch 8 — historical tool safeguards

The eight Phase 1 follow-up batches are complete. Read the [tool guide](Tools/README.md), [review](Docs/Recovery/Phase-1-code-review.md#historical-authoring-hazards) and [nine-phase roadmap](Docs/ROADMAP.md). No changes to gameplay, saved-deck storage, scenes, project settings or original artwork. Use the installed game as the baseline. No regeneration needed.

Ten superseded scripts, including BuildHearthstoneTable and InstallFrontEnd, are preserved under Tools/Historical as text. Tools/editor_api.py refuses their old and archived paths. The 33 remaining scene writers use Assets/_Project/Editor/HearthSceneAuthoring.cs for clean single-scene preflight and checked saves. Proof creation and replacement of the board, menu and collection require explicit opt-in. PrepareNativeMenu.py and PrepareNativeCollection.py now validate by default. Optional candidates are published only to new external directories.

## Verification and limits

Seven Python tests passed, including missing dependencies, late configuration failure, output and interrupted publication checks. The complete local source exports produced 149 menu and 217 collection entries. All 732 asset and metadata files matched. Configuration and manifest content matched after normalizing file and material order. The 12 enabled menu sound events resolved. The built-in lambert2 shader label remains unresolved as before.

Unity 6000.6.9f1 compiled all 33 scene writers in a disposable Editor project with isolated preferences. VerifySceneAuthoring passed both manifests, 99 wrong/dirty/additive refusals, save target checks and all five regeneration defaults. The 1,050 monitored files stayed byte-identical. The first fixture run stopped on a mismatched exception type for a rejected target. The refusal is now consistent and the full rerun passed. No successful regeneration, Play mode, visual comparison or personal deck access. Importer and asset writes are not transactional. Other asset-only utilities require individual review. External recovery exports, scratch builds and logs are outside Git.

Prior limits remain in the [batch 7 report](Docs/Recovery/Phase-1-optimisation.md), including page/search spikes, the Unity Search startup exception and ComputeBuffer shutdown warning. The intermittent manual Player Two End Turn observation remains open.

## Next boundary

Craig requested High for batch 8. Stop here. Recommend **Ultra for Phase 2 card database design** because permanent IDs, the 15 prototype identities and legacy deck compatibility interact. Wait for Craig before starting or switching. The agent cannot inspect or change the setting. Start with the roadmap, Assets/_Project/Scripts/Cards/CardData.cs, DeckArchive.cs, Tools/VerifyDeckMigration.cs and Docs/Recovery/Current-card-parity-source.md. Preserve recovered original assets and approved presentation. Visual polish stays in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
