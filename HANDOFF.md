# HearthClone — rolling handoff

29 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `925efa0`. Overwrite this file in every main commit.

## Phase 5 batch 3 — stop here

[Frostwolf Grunt and Bloodfen Raptor](Docs/Recovery/Phase-5-neutral-minions.md#batch-3) each cost two mana. Grunt is a 2/2 with Taunt. Raptor is a 3/2 Beast. Both have fresh permanent IDs, verified Free Basic Neutral prints, supplied portraits and new Belwe titles. Raptor uses the existing Beast plate and a second binding for its title in the study library. Both frontend scenes keep the 30 previous definitions in order, append the pair and change only active positions 3 and 6. The Coin stays separate.

**Keep saved identities exact.** Goblin remains a plain 2/2 and Watchman a 3/1. They join Ancient Colossus, Shielded Guardian, River Crocodile and Boulderfist as saved-only cards. Never translate by name, stats or position. Keep all published definitions on rollback and preserve [per-slot review and recovery](Docs/Recovery/Phase-2-deck-compatibility.md). No runtime scripts, save format, AI policy, menus or prefabs changed.

## Verification and limits

- Rechecked the [candidate evidence](Docs/Recovery/Phase-2-candidate-evidence.json) against the full JSON hash, collectible CSV, installed bundle hash, owning objects, CardDefs, portrait keys and PNG hashes. Public records agree on stats and abilities. BASIC follows the local export for the Legacy prints. No claim about Standard legality or a specific live patch. Original exports, readers and game files remain external.
- Unity 6000.7.1f1 used scratch projects with separate company, product and configuration directories. The Editor copy included the local edits. Both scenes passed identical catalogue and active list checks, 53 base title bindings and all portraits. [Database checks](Tools/VerifyCardDatabase.cs) covered original v1 and v2 saves and v2 decks from all three batches. Migration, archive compatibility, AI, spell and [combat tests](Tools/VerifyBoardsAndCharge.cs) passed. Grunt blocked hero damage and both minions died in the trade with either assignment to the AI.
- All 13 Editor checks passed. [Retirement checks](Tools/VerifyRetiredDecks.cs) covered all six original pairs, reviewed losses, cancellation, exact backup bytes, mixed play and rematch. The separate 15-active-card stress scene passed. The two-mana Neutral filter returned only Grunt, Raptor and Crocolisk. Menu handoffs, hero selection, random decks, both starters, opening, mulligan and Coin passed. Nine moving-card cases across three viewports checked 15,945 vertices, layering, input and cleanup.
- The Linux build excluded the 14 unrelated edits. A temporary probe ran twice with synthetic on-disk preferences from the batch 2 roster. It checked cancellation, confirmed removal, exact recovery, selection, new and mixed slots, reopening and active-only opposing decks. Controlled hands and mana verified titles, portraits, Beast and Taunt state, drag and board stats for Goblin, Watchman and both new cards on Player One and the new pair on Player Two. Personal saves were untouched. Scratch projects, probes, builds and logs are outside Git.
- The first [automated match](Tools/ObserveMatchParity.cs) ended without a result on turn 7. A fresh run completed on turn 15 with a Player Two win, 15 automated human-side actions and successful menu cleanup. Both sides played Bloodfen Raptor from the normal deal. Grunt play was verified in the controlled tests.
- Known Editor Search, TMP HDRP shader and Linux ComputeBuffer diagnostics recurred. No manual play, listening, performance or visual approval. Card-specific audio and missing 6–7 impact art remain deferred. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation.

## Next boundary

Craig selected **High** for Phase 5 batch 3 only. Stay on **High** for review and planning. Only Craig changes effort. Recommend Ultra before complex source reconstruction. Wait for Craig's next approved scope. Follow the [nine-phase roadmap](Docs/ROADMAP.md) and the [proposed roster](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Keep all 32 permanent IDs and the original 26 aliases.

The 26 active choices include 17 identified prints and nine prototypes. Seven Mage and ten Neutral prints supply 34 eligible copies for Mage and 20 for Warrior. Keep mixed decks enabled. The [browser labels and selection indicator](Docs/Recovery/Phase-4-readiness.md) remain open. Define death ordering before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
