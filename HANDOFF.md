# HearthClone — rolling handoff

29 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `f3c0c9f`. Overwrite this file in every main commit.

## Phase 5 batch 4 — stop here

[Oasis Snapjaw and Chillwind Yeti](Docs/Recovery/Phase-5-neutral-minions.md#batch-4) each cost four mana. Snapjaw is a 2/7 Beast and Yeti a plain 4/5. Both have fresh permanent IDs, verified Free Basic Neutral prints, supplied portraits and new Belwe titles. Snapjaw uses the existing Beast plate with its title bound in both libraries. Both frontend scenes retain the first 32 definitions in order, append this pair and change only active positions 9 and 15. The Coin stays separate.

**Keep all saved identities exact.** Bear remains a four-mana 3/6 and Warhorse a three-mana 3/3. They join Ancient Colossus, Shielded Guardian, River Crocodile, Boulderfist, Goblin and Watchman as saved-only cards. Never translate by name, position or stats. Retain every published definition on rollback and preserve [per-slot review and recovery](Docs/Recovery/Phase-2-deck-compatibility.md). No runtime scripts, AI policy, save format, menus or prefabs changed.

## Verification and limits

- Rechecked the [candidate evidence](Docs/Recovery/Phase-2-candidate-evidence.json) against local JSON and collectible CSV rows, full JSON and installed bundle hashes, CardDef owners, portrait keys and PNG hashes. Public records agree on stats and tribe. BASIC follows the local export for the Legacy prints. No Standard or live patch claim. Original exports, readers and installed game files remain external.
- Unity 6000.7.1f1 used scratch projects with separate company, product and configuration directories. The Editor copy included the local edits. Both scenes passed identical catalogue and active lists, all portraits and 55 base title bindings. [Database tests](Tools/VerifyCardDatabase.cs) covered the original v1 and v2 saves and v2 decks from each batch. Migration, archive, AI, spell and [combat checks](Tools/VerifyBoardsAndCharge.cs) passed. Both minions survived their first trade at three health with either seat assignment. The AI kept Warhorse and exchanged both four-mana cards in a controlled mulligan.
- [Eight retirements](Tools/VerifyRetiredDecks.cs) passed cancellation, confirmed removal, exact backup, mixed play and rematch. [Collection checks](Tools/VerifyNativeCollection.cs) passed the four-mana Neutral filter with Snapjaw, Yeti and Sen'jin. The full-book search for “Bear” found only Shieldbearer and preserved the saved Bear tray row.
- All 13 Editor checks passed, including frontend and menu transitions, hero selection, both starters, random decks, mulligan, Coin and Play Again. Nine moving-card cases across three viewports checked 15,945 vertices, layering, input and cleanup.
- The Linux build excluded all 14 local edits. A temporary probe used isolated on-disk preferences seeded with a synthetic batch 3 deck containing two Bears and two Warhorses. Across two launches it checked cancellation, confirmed loss, exact recovery bytes, saved selection, mixed and new slots on reopening and active-only opponents. Controlled hands and mana verified titles, Beast plate state, drag and board portraits and stats for all four identities on Player One and the two new cards on Player Two. Personal saves were untouched. Test projects, probe, build and logs remain outside Git.
- The separate 15-active-card retirement stress scene passed. A full [automated match](Tools/ObserveMatchParity.cs) using the normal deal reached a Player Two win on turn 15 after 17 automated human-side actions. Player One played Yeti on turn 8. Snapjaw play was verified in the controlled tests. Menu cleanup passed.
- Known Editor Search, TMP HDRP shader and Linux ComputeBuffer diagnostics recurred. No manual play, listening, performance or visual approval. Card-specific audio and missing 6–7 impact art remain deferred. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation.

## Next boundary

Craig selected **High** for Phase 5 batch 4 only. Stay on **High** for review and planning. Only Craig changes effort. Recommend Ultra before complex source reconstruction. Wait for Craig's next approved scope. Follow the [nine-phase roadmap](Docs/ROADMAP.md) and [proposed roster](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Preserve all 34 permanent IDs and the 26 original aliases.

The 26 active choices include 19 identified prints and seven prototypes. Seven Mage and twelve Neutral prints supply 38 eligible copies for Mage and 24 for Warrior. Keep mixed decks enabled. The [browser labels and selection indicator](Docs/Recovery/Phase-4-readiness.md) remain open. Define death ordering before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
