# Phase 2 batch 1 — card database foundation

22 December 2026. Baseline `5397907`. The playable scene still supplies 26 cards, including 16 minions and 10 spells. The Coin is a separate grant. This batch changes how the game looks up cards and shows verified print information. It leaves the pool, effects, copy limits, saved deck format and presentation intact.

## What identifies a card

[CardDatabase](../../Assets/_Project/Scripts/Cards/CardDatabase.cs) takes one ordered snapshot of the scene's card references, lookup keys and print metadata per EffectTester. The collection, archive, selected deck checks and random deck builder use that same database. The collection sorts its own view by cost and name. [CardData](../../Assets/_Project/Scripts/Cards/CardData.cs) remains the source of type, cost, stats, text, rules, targeting, keywords, spell school, art and effect bindings. A new play session rebuilds the index. Neither a global registry nor an external data file is needed to play.

| Key | Meaning | How it is used |
| --- | --- | --- |
| `DeckId` | Permanent local identity, including prototypes | Read and write v2 decks. Preserve the value across renames, moves and metadata corrections. |
| `LegacyDeckName` | Frozen v1 asset name | Resolve original saves and retained unresolved legacy slots. Leave empty for new cards with no v1 history. |
| `sourceCardId` | Original ID of an exact collectible variant | Look up the verified print independently of local deck identity. |
| `sourcePrint.dbfId` | Original numeric ID of that same variant | Look up the same card by the DBF key. |

String keys use ordinal comparison. Display names, current filenames and pictures never resolve identities. A duplicate key has no winner. A missing or conflicting print disables both print lookups for that card and hides its metadata. A unique deck ID still works. Missing references, repeated references and the separate Coin are excluded and reported. The archive still handles ambiguous deck references as unavailable slots and retains its original backup and recovery rules.

[CardPrint](../../Assets/_Project/Scripts/Cards/CardPrint.cs) uses explicit project enum values. Zero means unknown. A verified absence of a tribe is `None`. An empty print and empty source ID mean `Prototype`. A partial or contradictory record is `InvalidPrint`. Only a complete, unique pair exposes metadata. Runtime checks validate structure and uniqueness. Verifying the actual ID pairing against original data is an authoring step.

## Evidence for the 11 identified prints

The existing source IDs were matched one-to-one to collectible records in Craig's local 14 October 2026 DBF export, `~/Desktop/Hearthstone Card Database/Cards.json`. The file is external to Git. The table uses in-game display names. See [current card evidence](Current-card-parity-source.md) for the 29 November balance decisions and the [26-card audit](Current-live-parity-audit.md) for the remaining identities. These tags describe the selected variants. They do not establish current format legality or a new balance baseline.

| Card | Source ID | DBF | Class | Set | Rarity | Tribe |
| --- | --- | ---: | --- | --- | --- | --- |
| Arcane Bolt | RLK_843 | 86274 | Mage | RETURN_OF_THE_LICH_KING | Common | None |
| Arcane Explosion | CS2_025 | 447 | Mage | BASIC | Free | None |
| Blizzard | CS2_028 | 457 | Mage | EXPERT1 | Rare | None |
| Cone of Cold | EX1_275 | 430 | Mage | EXPERT1 | Common | None |
| Fireball | CS2_029 | 315 | Mage | BASIC | Free | None |
| Flamestrike | CS2_032 | 1004 | Mage | BASIC | Free | None |
| Frostbolt | CS2_024 | 662 | Mage | BASIC | Free | None |
| Ironfur Grizzly | CS2_125 | 1182 | Neutral | BASIC | Free | Beast |
| Shieldbearer | EX1_405 | 866 | Neutral | EXPERT1 | Common | Draenei |
| Wisp | CS2_231 | 179 | Neutral | EXPERT1 | Common | Undead |
| Wolf Rider | CS2_124 | 289 | Neutral | BASIC | Free | None |

Class tabs compare the recovered tab's class with the verified print. The five marked cards use the existing common or rare fittings and set materials. The six Free cards and 15 prototypes keep plain panels. Prototypes appear under All and remain playable in existing and new decks. At two copies each, the 11 identified cards can supply only 22 cards. Deck eligibility and expansion belong to later phases.

## Maintaining the index

1. Check the exact collectible variant against the original data and review its rules and art separately. Leave unresolved cards unassigned. Preserve permanent IDs and frozen aliases when confirming existing cards.
2. For new cards, assign a unique permanent ID and add the asset to the authored pool once. Extend the serialized enums with fresh explicit numbers when needed. Keep collection tab positions separate from those numbers.
3. Run [VerifyCardDatabase](../../Tools/VerifyCardDatabase.cs) and [VerifyDeckMigration](../../Tools/VerifyDeckMigration.cs) in Play mode in an isolated copy. The former freezes the pre-batch roster, checks both save versions and exercises malformed and conflicting data on clones. Keep historical deck fixtures intact when extending coverage. The latter also covers slot recovery, read-only handling and failed writes. Both use in-memory deck data.
4. Check class filters, visible details and the live rules of any affected cards. Preserve separate test preferences for both the primary save and recovery backup.
