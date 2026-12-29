# HearthClone — rolling handoff

29 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `186c571`. Overwrite this file in every main commit.

## Phase 5 batch 5 — stop here

[Murloc Raider and Fen Creeper](Docs/Recovery/Phase-5-neutral-minions.md#batch-5) have fresh permanent IDs, verified prints, supplied portraits and new Belwe titles. Both scenes keep all 34 prior definitions in order, append this pair and change only active positions 12 and 14. The Coin stays separate. [CardTribe](Assets/_Project/Scripts/Cards/CardPrint.cs) appends Murloc at value 5 and preserves values 0–4. Raider is a one-mana 2/1 with its own Murloc label on the original tribe plate. Creeper is a five-mana 3/6 with Taunt, a Common gem and the Expert1 collection mark.

**Preserve saves by exact ID.** The old Murloc remains a one-mana 1/1 and Stone Guardian a six-mana 4/8 without Taunt. They join Ancient Colossus, Shielded Guardian, River Crocodile, Boulderfist, Goblin, Watchman, Bear and Warhorse as saved-only cards. Keep every published definition on rollback and preserve [per-slot review and recovery](Docs/Recovery/Phase-2-deck-compatibility.md). No save format, AI policy, combat logic, menu or prefab changes.

## Verification and limits

- Rechecked [candidate evidence](Docs/Recovery/Phase-2-candidate-evidence.json) against the original JSON and CSV, full JSON hash, both installed bundle hashes, CardDef owners, portrait keys and PNG hashes. Public records agree on stats and abilities. Set tags follow the local DBF export. No Standard or live patch claim. Original exports, game files and readers remain external.
- Unity 6000.7.1f1 used scratch projects with separate company, product and configuration directories. The Editor copy included the local edits. Both scenes passed identical catalogue and active lists, all portraits and 57 base title bindings. [Database fixtures](Tools/VerifyCardDatabase.cs) checked serialized values, original v1 and v2 saves and v2 decks from each batch. Migration, archive, AI, spell and [combat checks](Tools/VerifyBoardsAndCharge.cs) passed. Creeper blocked hero damage and survived Raider at four health on either side.
- [Ten retirements](Tools/VerifyRetiredDecks.cs) passed cancellation, confirmed removal, exact recovery, mixed play and rematch. [Collection checks](Tools/VerifyNativeCollection.cs) covered visible tribe lettering, six marked cards including Creeper, native titles, portraits and Neutral filters. Searching for Murloc found only Raider while keeping the saved Murloc row.
- All 13 Editor tests passed, including frontend, menu transitions, hero selection, both starters, random decks, opening, mulligan, Coin and Play Again. Nine moving-card cases across three viewports checked 15,945 vertices, layering, input and cleanup.
- The Linux build excluded the 14 unrelated files. Two launches used isolated on-disk preferences with a synthetic batch 4 deck containing two Murlocs and two Stone Guardians. A temporary probe checked cancellation, confirmed loss, exact recovery bytes, new and mixed slots on reopening, selection and active-only opponents. Controlled hands and mana tested titles, the Murloc label, portraits, drag, board stats and Taunt state for all four identities on Player One and both additions on Player Two. Personal saves were untouched. Probes, builds, scratch copies and logs remain outside Git.
- The separate 15-active-card retirement stress scene passed. A full [automated match](Tools/ObserveMatchParity.cs) with a normal deal ended on turn 15 after 17 automated human-side actions. Player Two won and menu cleanup passed. Neither new card was drawn during that match. Their play was verified separately on both sides in controlled tests.
- Known Editor Search, TMP HDRP shader and Linux ComputeBuffer diagnostics recurred. No manual play, listening, performance or visual approval. Card-specific audio and missing 6–7 impact art remain deferred. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation.

## Next boundary

Craig selected **High** for Phase 5 batch 5 only. Stay on **High** for review and planning. Only Craig changes effort. Recommend Ultra before complex source reconstruction. Wait for Craig's next approved scope. Follow the [nine-phase roadmap](Docs/ROADMAP.md) and the [proposed roster](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Preserve all 36 permanent IDs and the original 26 aliases.

The 26 active choices include 21 identified prints and five prototypes. Seven Mage and fourteen Neutral prints supply 42 eligible copies for Mage and 28 for Warrior. Keep mixed decks enabled. The [browser labels and selection indicator](Docs/Recovery/Phase-4-readiness.md) remain open. Define death ordering before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
