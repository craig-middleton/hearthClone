# HearthClone — rolling handoff

29 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `f404967`. Overwrite this file in every main commit.

## Phase 5 batch 6 — stop here

[Reckless Rocketeer and Stormwind Knight](Docs/Recovery/Phase-5-neutral-minions.md#batch-6) complete the twelve planned Neutral minion additions. Both have new permanent IDs, verified prints, original portraits and Belwe titles. Each scene retains the first 36 catalogue entries in order, appends the pair and changes only active positions 10 and 23. Both use the existing Charge flag. The Coin stays separate. No changes to runtime scripts, AI policy, gameplay rules, menus, prefabs or save format.

**Preserve saves by exact ID.** New decks can choose the six-mana 5/2 Rocketeer and four-mana 2/5 Knight. Existing decks keep the six-mana 5/5 Charging Rhino and five-mana 5/2 Stormwind Rider, both with Charge. Keep all twelve retired definitions playable, all 38 published IDs and the 26 original aliases, including on rollback. Preserve [per-slot review and recovery](Docs/Recovery/Phase-2-deck-compatibility.md).

## Verification and limits

- Checked [candidate evidence](Docs/Recovery/Phase-2-candidate-evidence.json) against the JSON and collectible CSV, JSON and installed bundle hashes, CardDef owners, texture keys and supplied PNG bytes. Public records agree on stats and rules. The Free BASIC classification follows the local export. No live patch or Standard legality claim. Exports, installed game files and readers remain external.
- Unity 6000.7.1f1 used disposable projects with a separate company, product and configuration directories. The Editor copy included the local changes. Both scenes passed identical catalogue and active list checks, 59 native title bindings, catalogue portraits and a separate Coin. [Database tests](Tools/VerifyCardDatabase.cs) checked original v1 and v2 decks, every release and duplicate copies around both changed positions.
- All 13 Editor checks passed. These covered migration, compatibility, AI, current spells, [Charge](Tools/VerifyBoardsAndCharge.cs), [twelve retirements](Tools/VerifyRetiredDecks.cs), [collection](Tools/VerifyNativeCollection.cs), frontend, both starters, hero selection, opening, mulligan, Play Again and menu transitions. Nine moving-card cases checked 15,945 vertices across three viewports, layering, input and cleanup.
- Both human and AI attacked immediately with the three active and two retired Charge minions. A second attack failed. Rocketeer and Knight killed each other in both trade orders. Generic Taunt and Freeze restrictions passed. Neutral mana filters included the additions and a Charge search returned only Wolf Rider, Knight and Rocketeer.
- A Linux test build excluded all 14 unrelated files. Two launches with isolated on-disk preferences used a synthetic batch 5 deck containing two Rhinos and two Riders. Verified cancellation, confirmed removal, exact recovery bytes, fresh and mixed slots on restart, selection, active-only opponents and the Coin for both starters. Controlled hands and mana tested titles, Charge text, portraits, drag, board stats and immediate readiness for all four identities on Player One and both additions on Player Two. Personal saves were untouched. Probes, builds, scratch copies and logs remain outside Git.
- The separate 15-active-card retirement stress test passed. In a [normal automated match](Tools/ObserveMatchParity.cs) with no custom deck, Player One played Knight and immediately attacked Sen'jin Shieldmasta. The AI played both additions. Player Two won on turn 19 after 25 automated human-side actions. Menu cleanup passed.
- The Unity Editor Search startup exception, shader warnings and Linux ComputeBuffer cleanup diagnostics recurred. No manual play, listening, performance or visual approval. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Card-specific sound and missing 6–7 impact art remain deferred.

## Next boundary

Craig selected **High** for Phase 5 batch 6 only. Stay on **High** for review and planning. Recommend **Ultra** before complex draw, fatigue or random-hit sequencing, or original shader and sequence reconstruction. Only Craig changes effort. Wait for the next approved scope. Follow the [nine-phase roadmap](Docs/ROADMAP.md).

All 16 active minions are identified Neutral cards. The ten spells include seven Mage prints and three prototypes. Mage plus Neutral supplies 46 copies and Warrior plus Neutral 32, all Neutral for Warrior. Keep mixed decks and independent hero selection. [Class supply, browser labels and selected-slot visibility](Docs/Recovery/Phase-4-readiness.md) remain open.

Review the [three proposed Mage spells](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster) against [PlayerHand](Assets/_Project/Scripts/Cards/PlayerHand.cs) and [effect ordering](Docs/Recovery/Phase-3-effect-ordering.md). Verify enemy-only Freeze, ordered draw and sequential random hits before releasing Frost Nova, Arcane Intellect and Arcane Missiles together. Keep Mage Pupil, Verdant Growth and Rebirth's Touch active until then. Preserve their old effects permanently, including the one shared with the Coin. Define death ordering before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
