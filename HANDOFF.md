# HearthClone — rolling handoff

28 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `e244ea7`. Overwrite this file in every main commit.

## Phase 5 batch 2 — stop here

[River Crocolisk and Boulderfist Ogre](Docs/Recovery/Phase-5-neutral-minions.md#batch-2) use fresh permanent IDs, verified Free Basic Neutral prints, supplied portrait bytes and two new Belwe titles. Both frontend scenes keep all 28 prior catalogue entries in order, append this pair and change only active positions 4 and 1 respectively. The base name library now has 51 bindings. Crocolisk also uses the existing Ironfur Grizzly Beast plate and the same new title in the study library.

**Never translate a save by position, name or stats.** River Crocodile remains a three-mana 2/3 and Boulderfist a five-mana 4/4. The new Crocolisk is a two-mana 2/3 Beast and Ogre a six-mana 6/7. Ancient Colossus and Shielded Guardian are still retained. All four prototypes are excluded from new construction and random decks. Keep every published definition on rollback and preserve the [slot protections](Docs/Recovery/Phase-2-deck-compatibility.md). The Coin remains separate. No runtime scripts, save format, menu, prefab or presentation logic changed.

## Verification and limits

- Rechecked the source JSON hash, collectible CSV, installed CardDef bundle, owning objects, exact portrait keys and PNG hashes against [the evidence](Docs/Recovery/Phase-2-candidate-evidence.json). Public stats agree. The project uses the local BASIC set tag for the Legacy prints. No live patch or Standard legality claim. Original exports, installed game and readers remain external.
- Unity 6000.7.1f1 used isolated company, product and config directories. Both scenes passed 30 catalogue and 26 active entries with matching lists, art and titles. The working-copy Editor tests included the local edits. [Database](Tools/VerifyCardDatabase.cs), original and batch 1 saves, migration, archive compatibility, [four retirements](Tools/VerifyRetiredDecks.cs), cancellation, recovery, mixed play, rematch, AI, spell and [minion combat](Tools/VerifyBoardsAndCharge.cs) passed. Collection tests checked the Beast plate and exact identities for two-mana Neutral and Boulderfist searches.
- Menu handoffs, frontend, hero selection, both starters, mulligan, Coin, random decks and Play Again passed. All nine moving-card cases across three viewports passed, covering 15,945 vertices, layering, input and cleanup.
- A separate Linux build excluded all 14 unrelated changes. A temporary probe used synthetic preferences from the `e244ea7` active roster across two launches. It checked a cancelled edit, confirmed loss, exact recovery bytes, saved selection, both mixed and new slots on reopening and active-only opponents. Controlled hands and mana verified the title, Beast plate state, portrait, drag and board stats for both old and new identities on Player One and both additions on Player Two. Personal saves were untouched. Probes, builds and logs stay outside Git.
- The separate 15-active-card retirement stress scene passed. [One automated match](Tools/ObserveMatchParity.cs) used the normal deal. Player One played Crocolisk and the AI drew Ogre. Controlled tests covered Ogre play on both seats. Player Two won on turn 15 after 16 automated human-side actions. Menu cleanup passed.
- Known Editor Search, TMP HDRP shader and Linux ComputeBuffer diagnostics recurred. No manual play, listening, performance or visual approval. Missing 6–7 impact art and card-specific audio remain deferred. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation.

## Next boundary

Craig selected **High** for Phase 5 batch 2 only. Stay on **High** for review and planning. Only Craig changes effort. Recommend Ultra before complex source reconstruction. Wait for the next approved scope. Follow the [nine-phase roadmap](Docs/ROADMAP.md) and [proposed roster](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Extend fixtures from the 30 published identities and 26 original aliases.

Keep mixed decks. Seven Mage and eight Neutral prints allow only one 30-card Mage combination using every pair, and Warrior has just 16 identified copies. Eleven prototypes remain active. The [browser labels and selection indicator](Docs/Recovery/Phase-4-readiness.md) remain open. Define death ordering before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
