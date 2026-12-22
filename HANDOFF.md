# HearthClone — rolling handoff

22 December 2026. Use `git log -1` to identify this main checkpoint. Previous main was `7e81489`. Overwrite this single file in each main commit.

## Phase 2 batch 2 — review of all 15 prototypes

Read the [card-by-card findings](Docs/Recovery/Phase-2-prototype-review.md), [database guide](Docs/Recovery/Phase-2-card-database.md) and [nine-phase roadmap](Docs/ROADMAP.md). This is a documentation-only checkpoint. No collectible name matched any prototype. Ancient Colossus plays like War Golem and Shielded Guardian like Sen'jin Shieldmasta in the compared stats and abilities. Each has multiple candidate prints, different names and different portraits. Neither link establishes an identity. No substitutions or new IDs were made.

Keep all 15 playable alongside the 11 identified cards. The Coin remains separate. At two copies each the 11 identified cards supply 22 of the required 30 cards. Even adding two eligible cards would yield only 26. Strict class enforcement and playable expansion stay in their roadmap phases. Preserve original assets and approved presentation. Visual polish stays in Phase 8.

## Verification and limits

Read-only checks resolved the active scene pool, spell effects and portrait references. All 26 permanent IDs and frozen v1 aliases matched Tools/VerifyCardDatabase.cs. The original October JSON agreed with both CSV views on the fields checked across 36,390 records and 8,328 collectible entries. All 13 backing textures matched original PNG bytes. The 286 installed CardDef bundles yielded 25 matching records across 12 texture stems. The shared horse texture had no exact stem match. No personal preferences or recovery backups were accessed. No Editor, player, gameplay, visual or live patch checks were needed. The original exports, installed game bundles, recovery readers and scratch checks remain external to Git.

The previous runtime checkpoint passed isolated Editor and Linux player checks. Direct shutdown with the book open logged parenting errors. Returning to the menu first avoided them. The Unity Search startup exception, ComputeBuffer shutdown warning, [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) and intermittent manual Player Two End Turn observation remain open.

## Next boundary

Craig requested High for this review. Stop here. Recommend **Ultra for Phase 2 batch 3 if Craig wants a replacement and saved-deck compatibility design**. Changing what a permanent ID means can silently change a saved deck. Start with the findings, Assets/_Project/Scripts/Cards/CardDatabase.cs, CardData.cs, DeckArchive.cs, Tools/VerifyCardDatabase.cs and Tools/VerifyDeckMigration.cs. Decide how old decks retain their cards and when new cards need separate identities before authoring replacements. Wait for Craig to authorise the next batch and switch settings. The agent cannot inspect or change the level.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
