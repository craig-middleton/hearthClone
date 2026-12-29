# HearthClone — rolling handoff

29 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `1331755`. Overwrite this file in every main commit.

## Phase 5 batch 7 — stop here

**Craig wants Verdant Growth and Rebirth’s Touch permanently available.** Both [custom Nature spells](Docs/Recovery/Phase-5-custom-spells.md) stay in the collection, new and saved mixed decks, and random play for either seat. Each published asset gained only `isCustom: 1`. Keep their artwork, names, IDs, legacy aliases, effects, targeting and three-mana costs. Growth gives any living minion +3/+3. Touch restores up to 6 Health to a friendly character. Preserve the separate, unused copies outside the catalogue.

[CardDatabase](Assets/_Project/Scripts/Cards/CardDatabase.cs) distinguishes custom designs from prototypes. Both source fields must stay empty for a custom card. No invented class, rarity, set or official print. Eligibility still comes from the active references. Both scenes keep the exact 38 permanent entries and 26 active choices. There are 16 verified Neutral minions, seven verified Mage spells, two custom spells and one active prototype, Mage Pupil. Twelve retired minions remain playable by exact ID. Keep all 26 v1 aliases and the [slot protections](Docs/Recovery/Phase-2-deck-compatibility.md). No save format, scene, menu, collection UI, opening, mulligan, rendering, effect or AI policy changes.

## Verification and limits

- Unity 6000.7.1f1 used disposable projects, distinct product and company settings, and isolated configuration directories. Personal saves were untouched. The Editor included the local changes. Linux excluded Craig’s 14 unrelated edits. All three test copies matched 416 tracked inputs across scripts, both frontend scenes and card assets.
- Copying a previous Unity Library into a new scratch path initially left CardData unbound. Fresh imports succeeded. A separate in-place upgrade from batch 6 passed in both scenes before and after applying the four runtime files. Each reported 38 definitions, 26 active and zero issues. Custom count changed from zero to two. Scratch projects, probes, builds and logs are external to Git.
- [Database checks](Tools/VerifyCardDatabase.cs) exercised both real cards, their portrait and effect GUIDs, costs, targeting, human and AI use, two-copy limits, conflicting metadata and saved identities. [Compatibility checks](Tools/VerifyDeckCompatibility.cs) simulated 41 definitions, 28 active choices and 13 retirements with temporary clones, including 27 slots, interrupted writes and exact recovery. [Retirement checks](Tools/VerifyRetiredDecks.cs) found and added both custom spells in the book.
- The clean Linux player passed two launches with synthetic preferences. Both copies of each custom card survived the mixed deck and fresh slot checks. Verified cancellation, confirmed removal of retired minions, recovery bytes, selection, restart, active-only opponent and Coin. A controlled model probe cast both spells on each seat with prepared mana, hands and targets.
- Fourteen Editor checks passed across two runs. The first run passed ten checks before Play mode ended during hero selection, leaving destroyed UI references. A fresh run passed hero selection and the remaining three checks. Coverage includes migration, AI, current spells, combat, collection, menu transitions, both starters, mulligan, Play Again, core rules and nine moving-card cases across three viewports (15,945 vertices).
- The separate 15-active-card stress scene passed. A [normal automated match](Tools/ObserveMatchParity.cs) finished on turn 19 with a Player Two win after 25 automated human-side actions. Menu cleanup passed. The AI drew and cast Rebirth’s Touch. Verdant Growth was exercised separately in controlled tests.
- Shader warnings and Linux ComputeBuffer cleanup diagnostics recurred. No manual play, listening, visual approval or performance assessment. Preserve the approved presentation, moving-card layering and native mana recess. Card-specific audio and missing 6–7 impact art stay deferred.

## Next boundary

Craig selected **High** for batch 7 only. Stay on **High** for review and planning the proposed Frost Nova mechanics check. Wait for Craig’s approval before continuing. Recommend **Ultra** for complex draw, fatigue or random-hit sequencing and original shader or sequence reconstruction. Only Craig changes effort.

Follow the [nine-phase roadmap](Docs/ROADMAP.md) and [revised replacement plan](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Start with [FreezeAllEffect](Assets/_Project/Scripts/Effects/FreezeAllEffect.cs) and its existing AI usefulness check. The [spell review](Docs/Recovery/Phase-5-custom-spells.md#mechanics-reviewed-for-later-batches) covers thaw timing, access to PlayerHand for ordered draws and excluding dead minions between hits. Candidate PNG hashes matched the three local exports. No future spell was added.

Keep Mage Pupil active until the three Mage spells are ready together. Only Mage Pupil would retire then. Preserve its effect shared with the separate Coin. The goal is 28 active choices, including both customs, with 30 cards per deck. Keep mixed decks and hero selection independent. Warrior has only Neutral choices. [Deck labels and selected-slot visibility](Docs/Recovery/Phase-4-readiness.md) remain open. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
