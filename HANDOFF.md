# HearthClone — rolling handoff

30 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `cd682b1`. Overwrite this file in every main commit.

## Phase 5 batch 12 — stop here

[Frost Nova, Arcane Intellect and Arcane Missiles](Docs/Recovery/Phase-5-custom-spells.md#batch-12--joint-mage-release) are active in both scenes. The three new permanent IDs have no v1 aliases. The only scene edits append the same three references to each catalogue and active list. Six PNGs use Git LFS. Local database exports, CardDef ownership, portrait keys and hashes matched the [candidate manifest](Docs/Recovery/Phase-2-candidate-evidence.json). The existing title baker ran in spell mode with no edge clipping detected.

Preserve 42 definitions, 29 active choices (16 verified Neutral minions, ten verified Mage spells and three custom cards), 13 saved-only identities, all 26 legacy aliases and the separate Coin. Keep Verdant Growth, Rebirth’s Touch and the two-mana Mage Pupil active permanently. The historical four-mana Mage Pupil spell keeps its own identity and effect. Mixed decks still hold 30 cards with at most two copies per identity. [Saved-deck protections](Docs/Recovery/Phase-2-deck-compatibility.md) are unchanged.

## Verification and limits

- Unity 6000.7.1f1 used two scratch projects with a separate company and product, isolated configuration directories and disposable preferences. Both scenes agreed on ordered IDs, all portraits, 63 native title bindings and the Coin. No runtime code changed.
- All 21 Editor checks passed. The published assets exercised both seats, Freeze and thaw, draw order, burns and lethal fatigue, random missile reselection, hit order, armour, lethal cutoffs, AI and cleanup. Separate listener interruption checks logged the four expected exceptions and completed both seats. All 100 seeded random decks were legal and each new spell appeared.
- [Collection](Tools/VerifyNativeCollection.cs) passed at 1240 × 700 and 1200 × 900, including both Mage pages, names, mana filters, visible rules and copy counts. Menu handoffs, hero selection, both starters, opening, mulligan, Coin, restart, Play Again and nine moving-card cases across three viewports passed.
- [Deck checks](Tools/VerifyDeckCompatibility.cs) covered live and reordered catalogues, v1/v2 migration, 27 slots, interrupted writes and recovery. The isolated Linux player loaded a deck with two of each saved-only card and each custom Nature spell. Cancellation preserved the primary. Confirmation stored the exact prior bytes while protecting existing backups. A fresh selection persisted across relaunch and the edited historical slot reopened in order.
- Both Linux starters dragged the three permanent spells in a single turn after mulligan. The test supplied a controlled hand, seven mana and minions. Native titles, portraits, rules, costs, enemy-only Freeze, exact top draws and three damage passed. Deck composition and the random opponent were checked before setup.
- One [automated match](Tools/ObserveMatchParity.cs) used the ordinary live roster. Player One played Arcane Missiles and Arcane Intellect, won on turn 18 after 26 automated human-side actions and returned to the menu cleanly.
- The existing Unity Search startup exception, TextMeshPro shader deprecations and Linux ComputeBuffer cleanup warnings recurred. No manual playthrough, listening review, performance assessment or visual sign-off. Spell-specific motion and audio remain deferred to Phase 8.

## Next boundary

Craig selected **High** for batch 12. Stay on **High** to review this release and propose batch 13 when requested. Wait for approval before further changes. Recommend **Ultra** for complex sequencing or source reconstruction. Only Craig changes the setting.

Follow the [nine phases](Docs/ROADMAP.md). The proposed batch 13 is a roster and Phase 6 readiness review. Consider the mana curve, pressure, survival and spell utility in generated and saved decks. Warrior has only Neutral choices. Discuss any Warrior expansion or class rules with Craig before changing eligibility. Preserve independent heroes, approved menus and collection, opening, mulligan, native mana recess, deck pockets and moving-card layering. [Deck browser labels and selection](Docs/Recovery/Phase-4-readiness.md) remain open. Combined lethal planning belongs to Phase 6.

## Local files

The private sibling archive `../HearthClone-private-8317ff0/` remains outside Git. Keep its manifests and five page-turn files together for Phase 8. The early screenshot and recovery copies remain private. Both recovery scenes stay ignored in place. GitHub alone does not provide these files, Craig’s external source exports, scratch probes, logs, builds or Unity Editor.
