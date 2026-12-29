# Phase 5 — Neutral minions

## Batch 1

28 December 2026. Baseline `765ecbe`. Both frontend scenes at batch 1 contained 28 permanent definitions and 26 active choices. New decks and random draws use the active list. Existing slots keep every original reference through loading, play and rematch.

| Active position (one-based) | Available now | Print and DBF ID | Cost · stats | Permanent deck ID | Retained for existing decks |
| ---: | --- | --- | --- | --- | --- |
| 7 | [War Golem](../../Assets/_Project/ScriptableObjects/KeywordMinions/WarGolem.asset) | CS2_186 · 712 | 7 · 7/7 | `d54afda68d5442b6b3ab2cd7108d1a05` | Ancient Colossus · `71271437ff2b4c8ec9d2f0bc5e5b97e6` |
| 21 | [Sen'jin Shieldmasta](../../Assets/_Project/ScriptableObjects/KeywordMinions/SenjinShieldmasta.asset) | CS2_179 · 635 | 4 · 3/5 Taunt | `001b8ca30a2e4087b653cb2f6be2b6d3` | Shielded Guardian · `908ccdb689e8b651293079ea61486a43` |

### Evidence

I checked the first two records in the [candidate evidence](Phase-2-candidate-evidence.json) against the local 14 October DBF export, including the full JSON hash, collectible CSV, exact IDs, class, cost, stats, rarity, type, tribe, keywords and English rules. Neither card requires a chosen target, Charge or an on-play effect. Only Sen'jin has Taunt. Both are Free Neutral minions with no gameplay tribe. The [War Golem](https://hearthstone.wiki.gg/wiki/War_Golem) and [Sen'jin](https://hearthstone.wiki.gg/wiki/Sen%27jin_Shieldmasta) public records for these DBF IDs agree on stats and rules. [Blizzard's Sen'jin listing](https://hearthstone.blizzard.com/en-us/cards/635/) also confirms Taunt. The public set label is Legacy. The project records the export's BASIC set tag, consistent with its other Free Basic cards. This establishes neither Standard legality nor a specific live server build.

The installed bundle hash matched. Each recorded CardDef resolved through its owning GameObject to the exact card ID and portrait key. The imported [War Golem](../../Assets/_Project/Art/VerifiedCardPortraits/WOW_LEAD_043_D.png) and [Sen'jin](../../Assets/_Project/Art/VerifiedCardPortraits/W3_018_D.png) PNGs match the supplied Texture2D exports byte for byte. Their single full-rectangle sprites retain the original RGB and alpha. No web imagery was imported.

Only the two new names were baked with [PrototypeCardTypographyBaker](../../Assets/_Project/Editor/PrototypeCardTypographyBaker.cs) and the recovered Belwe font. Both captures contained lettering with no ink touching the border. The [library](../../Assets/_Project/Art/NativeCards/NativeCards.asset) keeps all 47 earlier title bindings. The existing compatibility renderer supplies the plain Free Basic panel and the board's Taunt presentation. No new card audio, effects or visual changes to existing cards.

### Compatibility and repeatable checks

The 26 original catalogue references remain first, including the Ancient Colossus under Art/HearthstoneTable. Each addition has a fresh GUID-seeded ID and an empty v1 alias. The Coin stays separate. Only the two active references changed. Neither stats nor positions translate saved cards. Keep every published definition on rollback. The [slot protections](Phase-2-deck-compatibility.md) apply to both retired IDs independently. No format, migration, class restriction or runtime rule changed.

Use a disposable Unity project with its own company, product and preferences. Run the tools below in Play mode at the HearthstoneTable hub.

- [VerifyCardDatabase](../../Tools/VerifyCardDatabase.cs) checks the original 26 keys and ordered release, exact print lookups, titles, portraits, copy limit and excluded alternate prints. Run [migration](../../Tools/VerifyDeckMigration.cs) and [archive compatibility](../../Tools/VerifyDeckCompatibility.cs) alongside it.
- [VerifyRetiredDecks](../../Tools/VerifyRetiredDecks.cs) runs against this release with in-memory data. It covers book searches, saved tray rows, declined and confirmed removals, original recovery bytes, mixed play and rematch. For the older stress case in a separate copy, use the first 26 catalogue entries and only original entries 12–26 as active.
- [VerifyBoardsAndCharge](../../Tools/VerifyBoardsAndCharge.cs) exercises both new cards on either side, including mana, targeting, summoning sickness, the AI and the forced Taunt trade. [VerifyStartingDecks](../../Tools/VerifyStartingDecks.cs) checks active-only random decks and the separate Coin. Keep the existing collection, frontend, hero and moving-card checks.

## Batch 2

28 December 2026. Baseline `e244ea7`. Both scenes retain all 28 previously published references in order and append River Crocolisk and Boulderfist Ogre. The 26 active choices still include War Golem and Sen'jin. Each new card has its own GUID-seeded deck ID and no legacy alias.

| Active position | New choice | Print · DBF | Mana · stats | Permanent deck ID | Retained in existing decks |
| ---: | --- | --- | --- | --- | --- |
| 4 | [River Crocolisk](../../Assets/_Project/ScriptableObjects/KeywordMinions/RiverCrocolisk.asset) | CS2_120 · 1369 | 2 · 2/3 Beast | `6ed55c23d3394ab19f3ae2532a1d0ec6` | River Crocodile · 3 mana 2/3 · `08a61c6f602a6aad195117d738ec06ac` |
| 1 | [Boulderfist Ogre](../../Assets/_Project/ScriptableObjects/KeywordMinions/BoulderfistOgre.asset) | CS2_200 · 1686 | 6 · 6/7 | `7fa47a88c17b4ecb820fde66eccfaeed` | Boulderfist · 5 mana 4/4 · `074cc6e1a87b97819a3281154b8c5296` |

The [local records](Phase-2-candidate-evidence.json) matched the full JSON hash, collectible CSV, installed CardDef bundle hash, owning objects and exact portrait keys. The [Crocolisk](../../Assets/_Project/Art/VerifiedCardPortraits/W9_A160_D.png) and [Ogre](../../Assets/_Project/Art/VerifiedCardPortraits/W17_a123_D.png) match the supplied PNGs byte for byte. Blizzard lists [1369](https://hearthstone.blizzard.com/en-us/cards/1369/) and [1686](https://hearthstone.blizzard.com/en-us/cards/1686/). The public [Crocolisk](https://hearthstone.wiki.gg/wiki/River_Crocolisk) and [Ogre](https://hearthstone.wiki.gg/wiki/Boulderfist_Ogre) records agree on cost, stats and tribe. We retain the export's Free BASIC tags for these Legacy prints. Neither requires a target or an on-play effect. Exclude the alternate Core and VANILLA IDs from copy allowances.

Both titles use the recovered Belwe baker. Crocolisk's [study entry](../../Assets/_Project/Art/CardStudy/Study.asset) reuses Ironfur Grizzly's original Beast plate, label bounds and [material library](../../Assets/_Project/Art/CardStudy/GrizzlyFireball.asset). That library needs its own reference to the same baked title because the face looks up the name there. Ogre uses the existing plain panel. No runtime code, geometry, save format, menu, AI policy or class restrictions changed.

### Regression coverage

Run the checks above on the current release. The database fixtures now pin different original and replacement rules and load original v1, original v2 and batch 1 v2 saves. The four-retirement case starts with a 30-card deck containing two of each retired identity. Check cancellation, confirmation, byte-exact recovery, retained single copies and rematch. A search for “Boulderfist” should return only the active Ogre. The [collection check](../../Tools/VerifyNativeCollection.cs) verifies both titles, portraits, the Beast plate and the two-mana Neutral result. The [menu transition check](../../Tools/VerifyMenuContentHandoffs.cs) uses an active card so a blocked retired addition cannot mask a broken input lock. Combat tests cover both assignments of the new cards to human and AI, including a trade that leaves Ogre at five health.

## Batch 3

28–29 December 2026. Baseline `925efa0`. Both scenes preserve the first 30 catalogue entries and append the two new definitions. Only active positions 3 and 6 change. Both new cards cost two mana. Each has a fresh GUID-seeded deck ID and no v1 alias.

| Active position | New choice | Print · DBF | Stats | Permanent deck ID | Retained in existing decks |
| ---: | --- | --- | --- | --- | --- |
| 3 | [Frostwolf Grunt](../../Assets/_Project/ScriptableObjects/KeywordMinions/FrostwolfGrunt.asset) | CS2_121 · 41 | 2/2 Taunt | `1e1b84293513425584429317511701b4` | Goblin · 2/2 without Taunt · `71d4bd64d513a9bd9acdb32061088605` |
| 6 | [Bloodfen Raptor](../../Assets/_Project/ScriptableObjects/KeywordMinions/BloodfenRaptor.asset) | CS2_172 · 216 | 3/2 Beast | `605d853c86ab4953b0a276c0d53895e4` | Watchman · 3/1 · `0e31a5bd274baf95999c5260d703a119` |

### Evidence and presentation

The [candidate records](Phase-2-candidate-evidence.json) matched the local JSON and collectible CSV rows, the full JSON and installed bundle hashes, and both CardDef owning objects and portrait keys. The [Grunt](../../Assets/_Project/Art/VerifiedCardPortraits/W15_A233_D.png) and [Raptor](../../Assets/_Project/Art/VerifiedCardPortraits/WOW_SPE_004_D.png) PNGs match the supplied exports byte for byte. The public [Frostwolf Grunt](https://hearthstone.wiki.gg/wiki/Frostwolf_Grunt) and [Bloodfen Raptor](https://hearthstone.wiki.gg/wiki/Bloodfen_Raptor) records agree on the exact IDs, cost, stats, Taunt and Beast. The local snapshot records Free BASIC for these Legacy cards. The separate VANILLA prints 68382 and 68397 stay outside the catalogue.

Both cards summon without a target or on-play effect. Grunt uses the existing Taunt rules and board shield. Raptor inherits the same Beast presentation as River Crocolisk through a separate [study entry](../../Assets/_Project/Art/CardStudy/Study.asset). Both Belwe titles are in the base library and the study library also references Raptor's title. No runtime or save-format changes.

### Regression coverage

- [Database fixtures](../../Tools/VerifyCardDatabase.cs) load the original v1 and v2 decks and v2 decks for each Phase 5 release, including duplicated entries at the two changing positions. Each saved card must resolve by its own identity in the original order without a write.
- [Retirement checks](../../Tools/VerifyRetiredDecks.cs) start with two copies of each of the six retired cards. Cancelling a complete removal keeps the save. Confirming one removal per identity leaves a mixed deck with all six originals, all six additions and a byte-exact recovery copy.
- [Collection checks](../../Tools/VerifyNativeCollection.cs) require exactly Crocolisk, Grunt and Raptor in the two-mana Neutral filter. [Combat checks](../../Tools/VerifyBoardsAndCharge.cs) cover both human and AI assignments, Grunt blocking hero damage and both minions dying in a trade. The earlier Golem and Ogre scenarios still check their surviving health.

## Batch 4

29 December 2026. Baseline `f3c0c9f`. Both frontend scenes retain the first 32 definitions in order and append the two new cards with fresh GUID-seeded deck IDs and empty v1 aliases. Only active positions 9 and 15 change.

| Active position | New choice | Print · DBF | Mana · stats | Permanent deck ID | Retained in existing decks |
| ---: | --- | --- | --- | --- | --- |
| 9 | [Oasis Snapjaw](../../Assets/_Project/ScriptableObjects/KeywordMinions/OasisSnapjaw.asset) | CS2_119 · 1370 | 4 · 2/7 Beast | `374de764fc0b4937b7655496a0866f96` | Bear · 4 mana 3/6 · `894287c84a5563b40b0fd3cdddd92712` |
| 15 | [Chillwind Yeti](../../Assets/_Project/ScriptableObjects/KeywordMinions/ChillwindYeti.asset) | CS2_182 · 90 | 4 · 4/5 | `bb923f23d2584a0798b933cdb8fe924c` | Warhorse · 3 mana 3/3 · `ac0a614482f56d2669933d3ef8a841f7` |

### Evidence and presentation

The [candidate evidence](Phase-2-candidate-evidence.json) matched the original JSON and collectible CSV rows, the JSON and bundle hashes, and the CardDef owners and exact portrait keys. Both [Snapjaw](../../Assets/_Project/Art/VerifiedCardPortraits/W14_a012_D.png) and [Yeti](../../Assets/_Project/Art/VerifiedCardPortraits/WOW_ACT_105_D.png) portraits match the supplied PNG exports byte for byte. The public [Oasis Snapjaw](https://hearthstone.wiki.gg/wiki/Oasis_Snapjaw) and [Chillwind Yeti](https://hearthstone.wiki.gg/wiki/Chillwind_Yeti) records agree on the stats and tribe. The project retains Free BASIC from the local export for these Legacy cards. Neither card needs a target or an on-play effect. The alternate VANILLA prints 68380 and 68400 and Core Yeti 69543 remain outside the catalogue.

Both titles use the recovered Belwe baker. Snapjaw reuses the existing [Beast plate](../../Assets/_Project/Art/CardStudy/Study.asset) and references its title in both libraries. Yeti uses the normal plain panel. The active mana curve shifts one choice from three to four mana. AI policy, runtime scripts, deck format and existing presentation stay unchanged.

### Regression coverage

- [Database fixtures](../../Tools/VerifyCardDatabase.cs) retain the earlier saves and include paired Bear and Warhorse copies in a batch 3 deck and paired Snapjaw and Yeti copies in a batch 4 deck. [Retirement checks](../../Tools/VerifyRetiredDecks.cs) include two copies of each of the eight retired identities in 30 cards and keep one of each in the mixed deck after confirmation.
- [Collection checks](../../Tools/VerifyNativeCollection.cs) cover the three four-mana Neutral choices, Snapjaw, Yeti and Sen'jin. Searching the full book for “Bear” should find only Shieldbearer, while a saved Bear remains in its original tray row.
- [Combat and AI checks](../../Tools/VerifyBoardsAndCharge.cs) verify both assignments of the new pair. After trading, both minions remain on the board with three health. A controlled hand checks the existing four-mana mulligan threshold. The AI keeps the same Warhorse instance and returns Yeti and Snapjaw to the deck after drawing replacements.

## Batch 5

29 December 2026. Baseline `186c571`. Both frontend scenes retain the first 34 catalogue entries in order and append the two new definitions with fresh GUID-seeded IDs and empty v1 aliases. Only active positions 12 and 14 change.

| Active position | New choice | Print · DBF | Mana · stats | Permanent deck ID | Retained in existing decks |
| ---: | --- | --- | --- | --- | --- |
| 12 | [Murloc Raider](../../Assets/_Project/ScriptableObjects/KeywordMinions/MurlocRaider.asset) | CS2_168 · 191 | 1 · 2/1 Murloc | `df6ab831489e44a8aeacfccc1db99ecd` | Murloc · 1 mana 1/1 · `1ea897791c11a2b5a948fcdd40eb56aa` |
| 14 | [Fen Creeper](../../Assets/_Project/ScriptableObjects/KeywordMinions/FenCreeper.asset) | CS1_069 · 602 | 5 · 3/6 Taunt | `b9090ebc4a6e472fa7d2aef80a9cfd6b` | Stone Guardian · 6 mana 4/8 without Taunt · `8b58af1dc1876d75a817af5164034c92` |

### Evidence and presentation

The [candidate evidence](Phase-2-candidate-evidence.json) matched the local JSON hash and both collectible CSV records. Raider and Creeper reside in different CardDef bundles. Each bundle hash, owning GameObject ID and portrait key matched independently. The supplied [Raider](../../Assets/_Project/Art/VerifiedCardPortraits/Bestiary-final_D.png) and [Creeper](../../Assets/_Project/Art/VerifiedCardPortraits/W3_269_D.png) exports match the imported PNGs byte for byte. Public [Murloc Raider](https://hearthstone.wiki.gg/wiki/Murloc_Raider) and [Fen Creeper](https://hearthstone.wiki.gg/wiki/Fen_Creeper) records agree on costs, stats and rules. Keep the original Free BASIC and Common EXPERT1 classifications respectively. The VANILLA IDs 68395 and 69745 remain excluded.

[CardTribe](../../Assets/_Project/Scripts/Cards/CardPrint.cs) appends Murloc at project value 5, preserving every existing serialized value including Unknown at zero. Raider uses the recovered [tribe plate](../../Assets/_Project/Art/CardStudy/Study.asset) with its own Murloc label and Belwe title in both name libraries. Fen Creeper has no tribe. It uses the existing Common gem, Expert1 mark and Taunt shield. Neither minion requires a target or on-play effect. The save format, AI and combat rules stay unchanged.

### Regression coverage

- [Database fixtures](../../Tools/VerifyCardDatabase.cs) pin tribe values and each print's set and rarity. They retain all prior saves and check two copies of the changing positions on both sides of this release.
- [Retirement checks](../../Tools/VerifyRetiredDecks.cs) start with two copies of all ten retired definitions within a 30-card deck. Confirming partial removal keeps one copy of each alongside its new counterpart. Searching the active book for “Murloc” should find only Raider while the old Murloc retains its own tray row.
- [Collection checks](../../Tools/VerifyNativeCollection.cs) cover the Murloc label, both native titles and portraits, six marked cards including Creeper, and the one- and five-mana Neutral filters. [Combat checks](../../Tools/VerifyBoardsAndCharge.cs) cover both seat assignments. Creeper blocks a hero attack, Raider dies in the trade and Creeper survives with four health.

## Batch 6

29 December 2026. Baseline `f404967`. Both frontend scenes keep the first 36 catalogue entries in order. Each addition has a new GUID-seeded deck ID and an empty legacy alias. Only active positions 10 and 23 change. Positions are one-based and apply only to new construction.

| Active position | New choice | Print · DBF | Mana · stats | Permanent deck ID | Retained in existing decks |
| ---: | --- | --- | --- | --- | --- |
| 10 | [Reckless Rocketeer](../../Assets/_Project/ScriptableObjects/KeywordMinions/RecklessRocketeer.asset) | CS2_213 · 445 | 6 · 5/2 Charge | `bc03645ce5744b3fbbf5e0f15036225d` | Charging Rhino · 6 mana 5/5 Charge · `9b0d6fd720829fbf5b18c46f49f74d6d` |
| 23 | [Stormwind Knight](../../Assets/_Project/ScriptableObjects/KeywordMinions/StormwindKnight.asset) | CS2_131 · 622 | 4 · 2/5 Charge | `a235fda690864979ac6900d0dbbd0f0a` | Stormwind Rider · 5 mana 5/2 Charge · `b9c2b1fe77034685d9563239ec8d878b` |

### Evidence and presentation

The [candidate evidence](Phase-2-candidate-evidence.json) matched the local JSON hash, both collectible CSV records, installed bundle hashes, CardDef owners and portrait keys. The supplied [Rocketeer](../../Assets/_Project/Art/VerifiedCardPortraits/Goblinrocket2_D.png) and [Knight](../../Assets/_Project/Art/VerifiedCardPortraits/WOW_CHE_027_D.png) portraits match the original PNG hashes. Public records for [Reckless Rocketeer](https://hearthstone.wiki.gg/wiki/Reckless_Rocketeer) and [Stormwind Knight](https://hearthstone.wiki.gg/wiki/Stormwind_Knight) agree on cost, stats and Charge. Both prints use the local Free BASIC Neutral classification with no tribe. Exclude VANILLA IDs 68408 and 68388.

Both cards use the existing Charge flag, untargeted placement, bold rules text and their own Belwe titles. Neither needs an on-play effect. Only the published Charging Rhino in the original scene catalogue resolves for old decks. Keep the other copy outside both lists.

### Regression coverage

- [Database fixtures](../../Tools/VerifyCardDatabase.cs) distinguish Charge, Taunt and plain minions. They check every active minion is identified and preserve duplicate copies of the changing positions in both batch 5 and batch 6 saves.
- [Retirement checks](../../Tools/VerifyRetiredDecks.cs) exercise two copies of all twelve retired cards, then one of each alongside the twelve additions. [Collection checks](../../Tools/VerifyNativeCollection.cs) cover Neutral four- and six-mana results and the three active Charge cards by source ID.
- [Combat checks](../../Tools/VerifyBoardsAndCharge.cs) exercise immediate hero attacks and reject a second attack with each of the three active and two retired Charge minions for both human and AI play. Rocketeer and Knight kill each other in a same-turn trade in either order.

See [HANDOFF](../../HANDOFF.md) for the latest verification and limits.
