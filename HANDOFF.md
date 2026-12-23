# HearthClone — rolling handoff

23 December 2026. Use `git log -1` for the containing main checkpoint. Previous main was `6b4089b`. Overwrite this file in every main commit.

## Phase 2 batch 4 — active cards and saved decks

The [compatibility implementation and test recipe](Docs/Recovery/Phase-2-deck-compatibility.md) follow the [batch 3 design](Docs/Recovery/Phase-2-replacement-design.md). All 26 cards remain active, including the [15 unidentified prototypes](Docs/Recovery/Phase-2-prototype-review.md). No permanent ID, artwork, card rule, copy limit or save format changed. No replacement is approved.

CardDatabase indexes the full catalogue for saved decks and an explicit active list for new additions and random decks. HearthstoneTable and NativeBoardStudy have identical 26-card lists in the original order. EffectTester checks opponent capacity before resetting any match. DeckSelection restores the complete saved order. DeckArchive enforces the original slot’s allowance for each retired card. FrontEndController shows exact losses before removal. Cancel and Back preserve the draft. Remove & Save checks the reviewed draft and preserves the original v2 bytes before overwriting. Both v1 keys stay intact.

## Verification and limits

Unity 6000.6.9f1 ran in disposable projects with a separate product name, isolated configuration and synthetic deck data. No personal primary or recovery data was accessed. All nine Editor checks passed. The database, migration and compatibility tests covered 41 definitions, 26 active cards, 27 slots, v1/v2 ordering, stale data, interrupted writes, recovery and retry. Normal Play mode covered the collection, frontend, both starters, mulligan, Coin, Play Again and moving-card projection across three viewports.

In a disposable scene with only 15 active cards, VerifyRetiredDecks initially found a clipped removal count. A numeric count passed the rerun, along with the projected labels, quantities, cancellation, confirmed backup, mixed saved deck, exact opponent composition, short-pool rejection and Play Again. The test scene was restored. A separate instrumented Linux build passed the database, migration and archive checks, live Mage and Neutral filters and return to menu with all 26 active.

No full match, visual comparison, live balance check or release packaging this batch. The existing Editor Search exception and Linux ComputeBuffer shutdown warning recurred. Quitting directly from the book, intermittent manual Player Two End Turn and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Original exports, disposable builds, runners and logs are external to Git.

## Next boundary

Stop after batch 4. Ultra was recommended for this implementation. Only Craig can check or change the setting. Recommend **High** for a short Phase 2 readiness review if Craig approves it. Compare the [nine-phase roadmap](Docs/ROADMAP.md) and [database](Docs/Recovery/Phase-2-card-database.md) with Tools/VerifyCardDatabase.cs, Tools/VerifyDeckMigration.cs and Tools/VerifyDeckCompatibility.cs. Keep the 26 frozen identities and review any release gaps before moving on. Never run frontend checks against personal preferences.

Pause for Craig before further work. Recommend Ultra before complex Phase 3 mechanics. Keep class rules in Phase 4, approved card releases in Phase 5 and visual polish in Phase 8. Use only original assets and preserve approved presentation.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
