# HearthClone — rolling handoff

29 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `94e1585`. Overwrite this file in every main commit.

## Phase 5 batch 8 — stop here

Craig chose [Mage Pupil](Docs/Recovery/Phase-5-custom-spells.md#batch-8--mage-pupil) as a permanent custom **two-mana 2/2 with Battlecry: Gain 1 Mana this turn.** The minion costs two up front, enters play without a chosen target, then grants one current mana. It has its own [definition](Assets/_Project/ScriptableObjects/KeywordMinions/MagePupil.asset), [effect asset](Assets/_Project/ScriptableObjects/Effects/MagePupilMana.asset) and native title. It reuses the published portrait and the existing summon and mana rules. [AIController](Assets/_Project/Scripts/AI/AIController.cs) now considers a mana-refunding minion a possible use for the Coin, while still skipping mana spells as follow-ups.

**Never resolve by name or portrait.** The new minion has ID `8ecf0c9dbe0d4c8f96a7be302e8245a3` and no v1 alias. The [original spell](Assets/_Project/Art/HearthstoneTable/Cards/TestCard_MagePupil.asset) keeps `c8b725af26503bdbcbf028a6af6481b1`, alias `TestCard_MagePupil`, the four-mana cost and the one-mana effect shared with the separate Coin. It remains playable from saved decks alongside the twelve retired minions. Old and new Pupils can coexist. Preserve all published definitions, the original 26 aliases and [per-slot review and recovery](Docs/Recovery/Phase-2-deck-compatibility.md).

Both scenes retain all 38 previous entries, append the minion and change only active position 11. The 26 active cards include 17 minions and nine spells. Keep all three custom cards available, including Verdant Growth and Rebirth’s Touch. None has an official print or class. No active prototypes remain. No save format, prefab, menu, collection UI, opening, mulligan or rendering changes.

## Verification and limits

- Unity 6000.7.1f1 used separate scratch projects, product and company settings and isolated configuration directories. The Editor copy included the pre-existing local changes. Linux excluded Craig’s unrelated edits. Both matched 421 checked script, scene, library and card inputs. Both scenes passed exact 39/26 lists, portrait bindings, 60 native titles and separate Coin checks. The new title used the original font with no ink on the image border.
- [Database checks](Tools/VerifyCardDatabase.cs) covered old, mixed and new slots, copy limits, insufficient mana, full board, rejected targeting, the 2/2 summon, immediate Murloc Raider follow-up, the saved spell and an AI Coin play with its power already spent. [Compatibility tests](Tools/VerifyDeckCompatibility.cs) simulated 42 definitions and 29 active choices with temporary clones. [Retirement tests](Tools/VerifyRetiredDecks.cs) found only the minion in the book and both costs in the mixed tray, with cancellation, confirmation and exact recovery.
- A Linux test build passed two launches with synthetic preferences. A batch 7 deck containing two old spells was edited to retain one alongside the minion. Checked recovery bytes, fresh and mixed slots on restart, selected composition, random opponent and Coin for both starters. Controlled hands and mana verified native titles, portrait, rules text and drag. Player One’s old spell spent four, returned one and summoned nothing. Both players’ new Pupils spent two, returned one and entered as 2/2 without Charge. Personal saves were untouched. Scratch projects, probes, builds and logs are outside Git.
- All 14 Editor checks passed. These included migration, current spells, AI, combat, collection, both starters, opening, mulligan, Play Again, hero selection, core rules, menu transitions and 15,945 moving-card vertices across three viewports. The separate 15-active-card stress scene passed.
- In a [normal automated match](Tools/ObserveMatchParity.cs) both players drew and played Mage Pupil. Each summon returned one mana. Player One later attacked the opposing hero with it. Player Two won on turn 15 after 19 automated human-side actions. Menu cleanup passed.
- Known Editor Search startup, shader and Linux ComputeBuffer diagnostics recurred. No manual play, listening, visual approval or performance assessment. Preserve approved match presentation, moving-card layering, deck pockets and the native mana recess. Card-specific sound and the missing 6–7 impact art remain deferred.

## Next boundary

Craig selected **High** for revised batch 8 only. Stay on **High** for review and planning batch 9, Frost Nova mechanics. Wait for approval. Recommend **Ultra** for complex ordered draws and fatigue, random-hit sequencing or original shader and sequence reconstruction. Only Craig changes effort.

Follow the [nine phases](Docs/ROADMAP.md) and [revised roster](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Start with [FreezeAllEffect](Assets/_Project/Scripts/Effects/FreezeAllEffect.cs) and the [spell review](Docs/Recovery/Phase-5-custom-spells.md#mechanics-reviewed-for-later-batches). Check living enemies, thaw timing, empty boards and AI use at three mana. Preserve Blizzard. No future spell entered this release. The three proposed Mage spells would eventually expand the pool to 29 active choices without retiring any custom card. Keep 30-card mixed decks and independent hero selection. Warrior has only Neutral choices. [Browser labels and selection](Docs/Recovery/Phase-4-readiness.md) remain open. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve all 14 unrelated changes. BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat and ProjectSettings/TimeManager.asset are modified. SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png and Tools/InstallNativeCollectionTurns.cs are untracked.
