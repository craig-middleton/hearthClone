# HearthClone — rolling handoff

22 December 2026. Use `git log -1` to identify this main checkpoint. Previous main was `5397907`. Overwrite this single file in every main commit.

## Phase 2 batch 1 — card database foundation

Read the [database guide](Docs/Recovery/Phase-2-card-database.md) and [nine-phase roadmap](Docs/ROADMAP.md). EffectTester creates one CardDatabase from the existing scene pool. The collection, archive and match setup share the same 26 playable references. The Coin stays separate. Eleven existing source IDs have verified CardPrint values from the local October DBF export. Class tabs and the five rarity and set markings now use these values. Fifteen unresolved prototypes remain playable under All. There are only 22 identified copies available for a 30-card deck.

All permanent deck IDs, v1 aliases, deck formats, recovery rules, selection behaviour and copy limits are unchanged. No new cards, balance changes, scene writes, art changes or class restrictions. Use the installed scene without regeneration. Craig's original card export, Unity installation, test projects, logs and builds are local and outside Git.

## Verification and limits

Unity 6000.6.9f1 ran on a disposable export with a distinct product name and isolated configuration directories. Tests used fixture decks and separate empty player profiles. Neither personal deck preferences nor their recovery backup were used. All 26 card assets and the Coin match the previous checkpoint byte for byte after excluding the 11 added print blocks.

- VerifyCardDatabase passed the frozen 26-card roster, exact prints, prototypes, separate Coin, v1/v2 order under reversed input, collisions, incomplete data and snapshot consistency. VerifyDeckMigration passed all 27 slots, ambiguous IDs, damaged saves, backup preservation, failed writes, retries and future versions.
- Editor checks passed current card parity, Mage spells, collection at 1240×700 and 1200×900, frontend save/reload/play, both starters, Play Again, hand order and concealment, and nine moving-card projection cases. After the final metadata snapshot change, the database, migration, collection, frontend and both opening scenarios passed, including a human mulligan replacement.
- The standalone Linux player passed database and migration checks, an empty archive, 26/7/4 All/Mage/Neutral counts and live filters. Quitting directly with the book open logged eight DeckCollectionEntry parenting errors during DeckScreen deactivation. A second run returned to the menu first, released the entries and exited without those errors. Track this separately in NativeCollectionPresentation.ReleaseContent and FrontEndController.ReleaseLibrary. Both runs logged the known ComputeBuffer shutdown warning. The Editor Search startup exception also recurred.

No full-match replay, live balance research or visual review in this batch. The [previous performance limits](Docs/Recovery/Phase-1-optimisation.md) and intermittent manual Player Two End Turn observation remain open.

## Next boundary

Craig requested Ultra for Phase 2 batch 1. Stop here. Recommend **High for a Phase 2 batch 2 evidence review** of the 15 prototypes. Start with [the 26-card audit](Docs/Recovery/Current-live-parity-audit.md), [original evidence](Docs/Recovery/Current-card-parity-source.md), the database guide, Assets/_Project/Scripts/Cards/CardData.cs and Tools/VerifyCardDatabase.cs. Record which, if any, identities the evidence can establish. Keep unresolved cases explicit. Pause before replacements or a migration design that may need Ultra. Wait for Craig to authorise more work and change the setting himself. The agent cannot inspect or change it. Use original assets only. Visual polish remains in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
