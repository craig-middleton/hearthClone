# HearthClone — rolling handoff

28 December 2026. Use `git log -1` for this main checkpoint. Previous verified main was `765ecbe`. Overwrite this file in every main commit.

## Phase 5 batch 1 — stop here

[War Golem and Sen'jin Shieldmasta](Docs/Recovery/Phase-5-neutral-minions.md) have fresh IDs, verified Free Basic Neutral prints, byte-identical supplied portraits and two new Belwe title bindings. HearthstoneTable and NativeBoardStudy keep the original 26 catalogue references in order and append the pair. Only active positions 7 and 21 changed. The Coin stays separate.

**Never translate a saved card by slot or stats.** Ancient Colossus and Shielded Guardian keep their original IDs, aliases, art and rules. Both still load, play and restart. Only the Ancient Colossus under Art/HearthstoneTable is in the catalogue. Existing [per-slot protections](Docs/Recovery/Phase-2-deck-compatibility.md) govern additions, removal review and recovery. No runtime code, deck format, hero, menu, prefab or presentation logic changed. Rollback must retain every published definition.

## Verification and limits

- Rechecked the two local DBF and CSV rows, installed CardDefs, portrait keys and source hashes against [candidate evidence](Docs/Recovery/Phase-2-candidate-evidence.json). Public references and the Legacy/BASIC distinction are in the [batch notes](Docs/Recovery/Phase-5-neutral-minions.md). No Standard claim. The installed game, exports and readers remain external to Git.
- Unity 6000.7.1f1 used separate scratch company, product and config directories. The working-copy test included the 167 local scripts. A first attempt with a copied cache reported missing scripts and was stopped. Clean imports resolved all sprites and 49 titles. Both scenes matched the 28/26 lists. [Database](Tools/VerifyCardDatabase.cs), migration, simulated archive, [real and synthetic retirement](Tools/VerifyRetiredDecks.cs), [both AI and human Taunt trades](Tools/VerifyBoardsAndCharge.cs), existing AI and spell cases passed.
- Collection, frontend, hero selection, both starting players, random decks, mulligan, Coin and Play Again passed. Nine moving-card cases across three viewports checked 15,945 vertices, layering, input and cleanup. A normal automated Editor match used both additions without hand injection. The AI played Sen'jin and Player One played War Golem. Player Two won on turn 15 after 16 automated human-side actions. Menu cleanup passed.
- The isolated Linux build excluded all 14 unrelated edits. A temporary probe across two launches tested synthetic on-disk preferences, cancellation, confirmed loss, exact backup bytes, mixed and new slots, selection and reopening. With controlled hands and mana it checked hand titles and art, actual drag events, board portraits and Taunt for all four identities on Player One and both additions on Player Two. Personal saves were untouched. Test projects, probes, build and logs are outside Git.
- Known Editor Search, TMP shader and Linux ComputeBuffer diagnostics recurred. No manual play, listening, performance or visual approval. Card-specific audio and missing 6–7 impact art remain deferred. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation.

## Next boundary

Craig selected **Ultra** for Phase 5 batch 1 only. Recommend **High** for review and planning the next small batch. Only Craig can change effort. Wait for scope and setting before further work. Follow the [nine-phase roadmap](Docs/ROADMAP.md). Review [the next proposed prints](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster) and their actual balance differences before approval. Extend the release fixtures without disturbing the original 26 or these two new keys.

Keep mixed decks. Seven Mage and six Neutral choices supply 26 identified copies for Mage and 12 for Warrior. The [browser's Mage labels and missing selection indicator](Docs/Recovery/Phase-4-readiness.md) remain open. Define death ordering before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
