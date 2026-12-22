# HearthClone — rolling handoff

22 December 2026. Use `git log -1` for the containing main checkpoint. Previous main was `f0cdec0`. Overwrite this one file in every main commit.

## Phase 2 batch 3 — replacement design only

Read the [design and acceptance cases](Docs/Recovery/Phase-2-replacement-design.md), [candidate evidence](Docs/Recovery/Phase-2-candidate-evidence.json) and [nine-phase roadmap](Docs/ROADMAP.md). The [database](Docs/Recovery/Phase-2-card-database.md) still offers all 26 playable cards. Eleven are identified and [15 remain prototypes](Docs/Recovery/Phase-2-prototype-review.md). The Coin remains separate. No game code, artwork, scene, preferences, storage format or deck identity changed.

The proposal retains every published definition for exact replay. A separate active list controls additions and random decks. New cards get unique permanent IDs and no legacy alias. Retired counts can only stay level or decrease in their original slot. Preserve unchanged reselection at 27/27. Require explicit confirmation and backup before an in-place removal of retired copies. No automatic substitutions. War Golem and Sen'jin Shieldmasta are suggested first candidates in later card work. Craig has not approved any replacement.

## Verification and limits

The 15 suggested prints matched the local October JSON, collectible CSV, installed CardDef names and original PNG filenames. The evidence file records source and texture hashes for later checks. No imports, visual review, current patch verification or format certification. Exports, bundle readers, scratch project, temporary probe and logs are outside Git.

A disposable Unity 6000.6.9f1 Edit mode run with a separate product name, isolated configuration and in-memory deck data passed 16 catalogue sizes, 27 slots, all-prototype selection, v1/v2 order, synthetic additions, mixed decks, rollback and recovery checks. No personal primary or recovery data was accessed. The probe demonstrated that active-only lookup breaks selection and unrestricted saving admits retired cards. It modelled the per-slot cap separately. The proposed restrictions and backup extension are unimplemented. No Play mode or player build was needed for this design.

Prior open issues include DeckCollectionEntry parenting errors when quitting directly from the book, the Editor Search exception, ComputeBuffer shutdown warning, [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) and intermittent manual Player Two End Turn observation.

## Next boundary

Craig requested Ultra for this design. Stop here. Recommend **Ultra for Phase 2 batch 4** if Craig wants the compatibility infrastructure implemented. Start with Assets/_Project/Scripts/Cards/CardDatabase.cs, DeckSelection.cs and DeckArchive.cs, then UI/FrontEndController.cs and EffectTester.cs. Keep all 26 active. Test simulated retirements and both save versions first. Retain the original fixtures in Tools/VerifyCardDatabase.cs and Tools/VerifyDeckMigration.cs. Never run the frontend tests against personal preferences.

Wait for Craig to approve further work. The agent cannot inspect or change the setting. High suits a separate review of the candidate choices. Keep new mechanics in Phase 3, class rules in Phase 4, playable card releases in Phase 5 and visual polish in Phase 8. Use original assets only and preserve approved presentation.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
