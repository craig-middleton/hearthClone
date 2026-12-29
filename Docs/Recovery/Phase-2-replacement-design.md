# Phase 2 batch 3 — replacing prototypes without changing saved decks

22 December 2026 · Original proposal based on `f0cdec0`. Revised 29 December for [Phase 5 batches 7 and 8](Phase-5-custom-spells.md) to retain three custom cards permanently. The verification notes below describe the original Phase 2 work.

**Change which cards a player can add. Preserve every card they already saved.** Keep all 15 original local definitions in the [database](Phase-2-card-database.md) permanently. Twelve minions are saved-only. Verdant Growth and Rebirth’s Touch remain active custom cards. The four-mana Mage Pupil spell is saved-only. New decks get a separate two-mana minion with the same name and portrait. Installing an update causes zero deck writes.

For example, a saved pair of Ancient Colossus cards stays a pair of Ancient Colossus cards. A new deck could instead choose War Golem. Both are plain 7-mana 7/7 minions. The [prototype review](Phase-2-prototype-review.md) found no evidence that they are the same card. Even this closest match requires a separate asset, name, portrait and permanent ID.

## Proposed roster

Start with War Golem and Sen'jin Shieldmasta. They exercise the identity change with no change to the compared stats or abilities. Each later group can wait for its dependencies. The rows describe changes to the available pool. **Never use this table to translate a saved card.**

| Prototype leaving new decks | Proposed Neutral minion | Source ID | DBF ID | Cost and stats in the original export | Reason or trade-off |
| --- | --- | --- | ---: | --- | --- |
| Ancient Colossus | War Golem | `CS2_186` | 712 | 7 · 7/7 | Same cost, stats and plain rules |
| Shielded Guardian | Sen'jin Shieldmasta | `CS2_179` | 635 | 4 · 3/5 Taunt | Same cost, stats and Taunt |
| River Crocodile | River Crocolisk | `CS2_120` | 1369 | 2 · 2/3 Beast | Same stats, one mana cheaper |
| Boulderfist | Boulderfist Ogre | `CS2_200` | 1686 | 6 · 6/7 | Larger late-game minion |
| Goblin | Frostwolf Grunt | `CS2_121` | 41 | 2 · 2/2 Taunt | Same body, gains Taunt |
| Watchman | Bloodfen Raptor | `CS2_172` | 216 | 2 · 3/2 Beast | Keeps early attack, gains one health |
| Bear | Oasis Snapjaw | `CS2_119` | 1370 | 4 · 2/7 Beast | Defensive body at the same cost |
| Warhorse | Chillwind Yeti | `CS2_182` | 90 | 4 · 4/5 | Plain mid-game body, one mana dearer |
| Murloc | Murloc Raider | `CS2_168` | 191 | 1 · 2/1 Murloc | A collectible one-drop. Extend the tribe enum first |
| Stone Guardian | Fen Creeper | `CS1_069` | 602 | 5 · 3/6 Taunt | Keeps a five-mana option and adds a blocker |
| Charging Rhino | Reckless Rocketeer | `CS2_213` | 445 | 6 · 5/2 Charge | Keeps immediate damage, loses three health |
| Stormwind Rider | Stormwind Knight | `CS2_131` | 622 | 4 · 2/5 Charge | Keeps Charge with a different attack and health split |

Keep **Verdant Growth and Rebirth’s Touch** available to new and existing mixed decks with their original rules, artwork, IDs and aliases. Their Nature school assigns no class. Release the three proposed Mage spells together after verifying their mechanics. Keep the [custom Mage Pupil minion](Phase-5-custom-spells.md#batch-8--mage-pupil) active throughout. The original spell retains its permanent ID, v1 alias and shared Coin effect.

| Proposed Mage spell | Source ID | DBF ID | Original cost and school | Required behaviour before admission |
| --- | --- | ---: | --- | --- |
| Frost Nova | `CS2_026` | 587 | 3 · Frost | Freeze enemy minions only. Verify the existing freeze logic, both sides, duration, empty board and AI use. No Blizzard damage |
| Arcane Intellect | `CS2_023` | 555 | 3 · Arcane | Draw twice in order through PlayerHand. Test hand overflow, burn, fatigue, lethal handling and draw presentation |
| Arcane Missiles | `EX1_277` | 564 | 1 · Arcane | Resolve three one-damage hits among eligible enemies. Confirm target updates, deaths and ordering. Test deterministic choices independently of visual randomness |

The revised proposal has 17 minions and 12 spells, including all three custom cards. At the export values and current custom costs the number of distinct cards at costs 0 through 7 changes from the original **1, 3, 4, 7, 4, 2, 3, 2** to **1, 4, 6, 7, 5, 1, 3, 2**. Taunt rises from three to five cards. Charge stays at three. Check early pressure, survivability and spell utility. No balance or current format claim follows from these counts.

### Evidence required for each addition

The [candidate evidence](Phase-2-candidate-evidence.json) records the exact collectible IDs, numeric DBF IDs, printed fields, installed CardDef paths, texture keys and file hashes. All candidates are Free BASIC except Common EXPERT1 Fen Creeper. A null minion tribe here means the source lists none. Store that as `CardTribe.None` on a verified print. Only one print per gameplay card enters the proposal. An alternate Core or VANILLA print must never grant two extra copies.

- Recheck the selected print and [current balance target](Current-card-parity-source.md) before authoring. Record discrepancies and defer ambiguous cases. The 14 October 2026 local export establishes the snapshot. A matching filename alone cannot certify a portrait or executable rule.
- Give each approved CardData its own asset and fresh `DeckId` seeded once from its new GUID. Leave `LegacyDeckName` empty. Set the verified source ID and complete CardPrint. Add Murloc at a new explicit value in [CardPrint](../../Assets/_Project/Scripts/Cards/CardPrint.cs), preserving zero and every existing number. Use distinct effect assets where parameters differ.
- Use original local art, fonts, names and supported presentation. Check the actual sprite and [name binding](../../Assets/_Project/Scripts/UI/NativeCardLibrary.cs), collection marks, hand, board, targeting, AI and restart. Hold a card if an essential dependency is missing. Keep its prototype available until its replacement is ready. No historical installer reruns or substitute art.

## One catalogue and two ways to use it

Keep `EffectTester.cardPool` as the ordered catalogue. Append approved assets once. Preserve the original 26 references, permanent IDs, aliases, definitions and dependencies. Keep the separate Coin outside both lists. Add a release-specific list of **active references** alongside the catalogue, with no duplicated rules. Freeze both lists for the session. The active list controls new construction. Identity status alone cannot decide eligibility while some prototypes are still active.

| State | Catalogue for lookup and play | Active for new decks and random play | Identified active copies at two each |
| --- | ---: | ---: | ---: |
| Phase 2 baseline | 26 | 26 | 22 |
| First two replacements | 28 | 26 | 26 |
| Four replacements | 30 | 26 | 30 |
| Phase 5 batch 7 | 38 | 26 | 46 |
| Phase 5 batch 8 | 39 | 26 | 46 |
| Proposed three-spell release | 42 | 29 | 52 |

Ship each group of additions and its agreed retirements together. Validate before activation that every active reference occurs once in the catalogue, keys and print pairs are unambiguous, required assets resolve and the intended roster matches the reviewed release. Reject duplicate or missing references. Keep the previous approved list on failed validation. Pin the original 26 keys and verify the whole catalogue against the release manifest before shipping. Never infer the active list from all available assets. Default to the existing list only with the unchanged baseline. If no valid active list exists, block new construction and random starts without writing preferences.

Check capacity **for each generated deck** before resetting a match. Sum allowed copies of distinct eligible cards. Require at least 30 without the Coin. At four replacements the 15 identified choices would force exactly two of each. Keep the remaining prototypes active. The final proposal has ten Mage, sixteen Neutral, three unclassified custom cards and zero Warrior cards. That gives Mage plus Neutral 52 copies and Warrior plus Neutral only 32, all Neutral. Class rules still belong to Phase 4 and broader card supply to Phase 5.

### Saved decks and editing

1. **Load and play.** [DeckArchive.Resolve](../../Assets/_Project/Scripts/Cards/DeckArchive.cs) uses the full catalogue. Resolve v1 names, retained legacy entries and v2 IDs exactly. Preserve order, repeated cards, slot positions and selection. Continue structural checks for 30 cards and the copy limit. Missing or ambiguous keys leave that slot unavailable. Keep the warning and explicit second Play for random fallback. Neither fallback nor recovery silently selects another slot.
2. **New deck.** Browse, search, class counts, the first click from the browser, New Deck and all later additions use the active list. A cached button or direct call cannot add a retired card. Class and search filters only affect visibility.
3. **Existing deck.** Load all 30 references into a temporary draft in saved order. Publish only on complete success. Today [EditDraft](../../Assets/_Project/Scripts/UI/FrontEndController.cs) ignores a failed Add and RefreshDraft draws rows by walking the collection. Filtering that shared list would lose or hide saved cards. Use the full sorted catalogue for tray rows and the active view for the book. Preserve retired copies in the tray, allow removal and let Back cancel the draft. Clear Deck clears the draft only. Reopening restores the saved cards.
4. **Save.** Revalidate at [DeckArchive.Save](../../Assets/_Project/Scripts/Cards/DeckArchive.cs) as well as in [DeckSelection](../../Assets/_Project/Scripts/Cards/DeckSelection.cs). For every retired ID, the proposed count must be at most its persisted count in the destination slot. A new slot has zero allowance. Derive this from the archive, never the draft, another slot or the caller. Keep the existing per-card limit. Mixed decks can gradually replace cards. Different permanent identities remain distinct even when their stats coincide. A compatibility deck could hold two Ancient Colossus and two War Golem cards. Only War Golem would be available to a new deck.
5. **Protect the original.** Save Deck must still reselect an unchanged slot at 27/27. To keep both versions, use New Deck and a free slot. Before an in-place save removes retired copies, show exactly what will be lost and require explicit confirmation tied to the slot and draft. Invalidate it on edits. Preserve the original v2 bytes through the numbered recovery mechanism before writing. This extends today's damaged-save protection. Keep both v1 keys untouched. If confirmation or safe backup is unavailable, refuse that change and leave the original playable. Never overwrite another deck to make room.

No new save version or migration on startup is needed. Keep the current v1-to-v2 conversion on explicit save, unresolved sibling payloads, future-version read-only handling and stale-write checks. Failed writes must leave the previous selection and draft available. Reuse the same recovery copy on retry. Recovery copies do not occupy playable slots.

### Match entry and rollback

[EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) must validate saved compositions against the full index. Both random BuildDeck paths use the active list, including the opponent when the human uses a saved deck. Check capacity before any state reset on initial play **and** Play Again, which calls BeginNewGame directly. Preserve the selected composition across restart, with fresh instances and normal shuffling, mulligan and second-player Coin.

Roll back availability by restoring the previous active list while retaining every published definition and ID. A binary predating an addition cannot resolve it. Preserve the affected slot and restore a compatible catalogue. Do not rewrite the deck from an older backup just because a new ID is unavailable.

## Historical Phase 2 verification and next work

**Checked for this design.** All 15 proposals matched the original JSON and collectible CSV. Each had a unique installed CardDef matching the card ID and an exported PNG at the expected stem. Recorded hashes allow rechecking the files. No portraits were imported. Local exports, bundle readers and a disposable Unity 6000.6.9f1 project remain outside Git.

A temporary Edit mode probe used the actual database and archive with in-memory preferences. Across 16 sizes from 26 through 41 entries it reversed catalogue order, used synthetic additions with duplicate display names and no legacy aliases, and checked 27 slots with a selected 30-card deck made from two of each prototype. It exercised v1 load, explicit v2 save, reload, selection at capacity, mixed decks, older-catalogue failure and restoration, unresolved siblings, recovery, stale writes and future versions. A separate count check modelled the proposed retired-card limit.

Two negative checks reproduced why the split matters. Using only active references in the archive lost the prototype selection. The current full archive alone accepted a new all-prototype deck. **The new policy, confirmation and backup extension are still proposals.** No gameplay, UI or player build was tested in this batch.

**Next implementation boundary.** First add the two catalogue views and slot protections with all 26 current cards still active. Test simulated retirements with disposable preferences. Leave the real roster alone until the policy passes. Extend the [database fixtures](../../Tools/VerifyCardDatabase.cs) and [migration fixtures](../../Tools/VerifyDeckMigration.cs) to keep the 26 frozen identities while allowing new unaliased IDs. Retain the v1 fixture roster separately. Exercise these cases before any real retirement.

- New, mixed and all-prototype slots, empty and full archives, missing or duplicate keys, cross-slot attempts, cancellation, confirmation changes, failed backup and primary writes, retry and rollback.
- [Frontend](../../Tools/VerifyFrontEnd.cs) and [collection](../../Tools/VerifyNativeCollection.cs) with hidden rows, filters, cached clicks, counts, scroll and the full 30-card tray. Replace test assumptions about the first 15 catalogue cards and fixed class totals with explicit expected active lists.
- Both starting players, selected and random games, short-pool rejection before reset, Play Again, opening, mulligan, Coin and moving-card layering. Recheck in an isolated Linux player before shipping content.

Keep the [nine phases](../ROADMAP.md). Missing mechanics belong to Phase 3. Defer actual content releases to approved card work in Phase 5 and visual refinement to Phase 8.
