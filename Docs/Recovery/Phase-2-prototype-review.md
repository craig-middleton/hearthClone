# Phase 2 batch 2 — evidence for the 15 unidentified cards

22 December 2026. Reviewed the playable scene at `7e81489` against Craig's original files. **Keep all 15 as playable prototypes.** No collectible name matched, even after ignoring case, spacing and punctuation. Two minions reproduce another card's cost, stats and visible rules, but the project supplies no evidence tying either to a specific print. No source ID, class, tribe or rarity can safely be assigned from these results.

The [database](Phase-2-card-database.md) still contains 11 identified cards and 15 prototypes. The Coin remains separate. Excluding the prototypes would leave 22 identified copies for a 30-card deck. The two closest comparisons below would still leave a shortfall even if both were introduced as new eligible cards.

## What the rules establish

The table follows the scene's order within each type. Cost comes first, then attack/health. A plain minion has no Taunt, Charge or on-play effect. **Stat hits** counts all collectible minion prints with the same cost, attack and health, before comparing abilities. Multiple prints of one card count separately. The right column gives comparisons from the local export. None is an approved substitution.

| Prototype | Current rules | Stat hits | Evidence and decision |
| --- | --- | ---: | --- |
| Boulderfist | 5, 4/4 | 67 | Boulderfist Ogre `CS2_200` costs 6 and is 6/7. The shortened name is the only link. |
| Goblin | 2, 2/2 | 146 | Both Goblin Blastmage prints pictured below cost 4, are 5/4 and have a Mech-dependent damage Battlecry. |
| River Crocodile | 3, 2/3 | 65 | River Crocolisk `CS2_120` has the same stats at 2 mana and is a Beast. The local name, cost and portrait differ. |
| Watchman | 2, 3/1 | 14 | Argent Watchman `AT_109` and Disguised Watchman `JAIL_455` both cost 2 but are 2/4 with additional rules. |
| Ancient Colossus | 7, 7/7 | 49 | **Rules match** for War Golem `CS2_186` and `VAN_CS2_186`. Both have a different name and portrait. No evidence selects a print. |
| Bear | 4, 3/6 | 45 | Ironfur Grizzly `CS2_125` already occupies a different deck ID and is a 3-mana 3/3 with Taunt. Its former shared image was corrected in December. |
| Charging Rhino | 6, 5/5 Charge | 59 | Trampling Rhino `DMF_087` costs 5, has Rush and an excess damage effect. Tundra Rhino `DS1_178` is a 5-mana 2/5 with a Beast aura. |
| Murloc | 1, 1/1 | 101 | The only two name hits in the full export are noncollectible. `PRO_001at` is a 1/1 token without a listed cost. `LETL_952_01m` is a 2/1 with Rush. Collectible Murloc Raider `CS2_168` is 2/1. |
| Stone Guardian | 6, 4/8 | 7 | All seven have additional text. Walking Fountain `DAL_047` has the same stats at 8 mana with Lifesteal, Rush and Windfury. Its picture is on Boulderfist. |
| Warhorse | 3, 3/3 | 187 | Warhorse Trainer `AT_075` is 3/4 with a Recruit aura. Armored Warhorse `AT_108` is a 4-mana 5/3 with conditional Charge. |
| Shielded Guardian | 4, 3/5 Taunt | 84 | **Rules match** for Sen'jin Shieldmasta `CS2_179`, `CORE_CS2_179` and `VAN_CS2_179`. The archived authoring tool specifies the local card directly. No name, portrait or print link confirms the comparison. |
| Stormwind Rider | 5, 5/2 Charge | 2 | Stormwind Knight `CS2_131` is 4 mana, 2/5. Reckless Rocketeer `CS2_213` is 6 mana, 5/2. The actual stat hits are `TLC_903` with Rush and Kindred, and `JAIL_462` with draw and conditional Charge. |

For the three spells, the serialized target, school and referenced effect determine the comparison. The DBF export supplies original text and tags. It contains no server implementation.

| Prototype | Current rules | Evidence and decision |
| --- | --- | --- |
| Mage Pupil | 4, no school, caster gains 1 current Mana | Uses the same effect asset as the Coin. Innervate `EX1_169` and Counterfeit Coin `CFM_630` have similar temporary gain but no 4-mana cost in the export. Overgrowth `BT_130` costs 4 and gives two empty crystals. The title supplies no class evidence. |
| Verdant Growth | 3, Nature, +3/+3 to any minion | Light of the New Moon `FIR_918` has a return condition and is Arcane. Infernal Stratagem `GDB_122` also discounts a Demon under a condition and is Fel. Mark of Nature `EX1_155` offers a choice of different buffs. |
| Rebirth's Touch | 3, Nature, heal a friendly character for 6 | Healing Touch `CS2_007` heals 8. Photosynthesis `EDR_848` heals 6 and generates three spells. Neither reproduces the local effect. |

## What the artwork establishes

The [original table installer](../../Tools/Historical/BuildHearthstoneTable.cs.txt#L129-L148) assigned pictures by local name. The [keyword installer](../../Tools/Historical/InstallKeywordMinions.cs.txt#L33-L40) reused two of them and added Charge to Charging Rhino. The [portrait crop tool](../../Tools/Historical/RefineTableInterface.cs.txt#L175-L193) also changed Bear's source. These are historical records only. The [earlier portrait corrections](Card-portrait-bindings.md) explain why the November audit's shared Bear and Grizzly image is no longer current.

All 13 distinct PNGs backing the 15 live sprites matched the same-named original exports byte for byte. The table shows which installed CardDefs reference each texture stem. A shared stem establishes an artwork lead only. In particular, the two Guardian cards share one image and the two horse cards share another.

| Local cards | PNG stem | Installed CardDef references |
| --- | --- | --- |
| Boulderfist | `HS16-003` | Walking Fountain `DAL_047` |
| Goblin | `goblin_blastmage_D` | Goblin Blastmage `GVG_004`, `WON_035` |
| River Crocodile | `HS16-018` | Muckmorpher `DAL_052` |
| Watchman | `HS14-306` | F.U.S.E. `DRGA_BOSS_05t4` |
| Ancient Colossus | `HS16-006` | Sludge Slurper `DAL_433` |
| Bear | `HS12-223_S` | To My Side! `LOOT_217`, a spell |
| Charging Rhino | `HS13-024` | Blessing of the Dog `TB_Lunar_Dog`, `TB_Lunar_DogE`, `TB_Lunar_DogEe` |
| Mage Pupil | `HS6-002` | Tyrande `HERO_09a`, `Story_01_Tyrande`, `Story_08_TyrandeDormant2` |
| Murloc | `HS10-090` | Adaptive Ancestor `BG31_144`, `BG31_144_G` |
| Stone Guardian, Shielded Guardian | `HS14-233` | Big Boomba `DALA_724`, `DALA_724e` |
| Warhorse, Stormwind Rider | `HS23-054_M_Horse` | No exact stem found. The shorter `HS23-054_M` refers to SI:7 Operative in `SW_413` and `LETLT_129_01`. The suffix matters. |
| Verdant Growth | `HS8-075` | Dream Portal `TB_BaconShop_HP_062`, `DRG_320t` and Emerald Dream `LT24_002P2_01` through `LT24_002P2_05` |
| Rebirth's Touch | `HS14-238` | Wormhole `DRGA_BOSS_06t2` |

A reverse check of the two rules matches found `WOW_LEAD_043_D.psd` for both War Golem prints and `W3_018_D.psd` for all three Sen'jin prints. Their corresponding PNGs exist in Craig's export. No art was copied or changed.

## Verification and scope

1. Resolve the 26 `EffectTester.cardPool` GUIDs in [HearthstoneTable](../../Assets/Scenes/HearthstoneTable.unity) through asset metadata. Check the separate Coin and compare every permanent ID and frozen v1 alias with [VerifyCardDatabase](../../Tools/VerifyCardDatabase.cs). The 15 entries without source IDs also lack print data. Follow their effect and sprite references, including cropped Sprite assets.
2. Use the 14 October 2026 export under `~/Desktop/Hearthstone Card Database`. The SHA-256 of `Cards.json` was `f465a4c8cfee22e6fa18bf5881c10be27124470ee8cb6fa7ccb73b390ef036aa`. Cross-check IDs, names, type, class, set, cost, stats, tribe, school, collectibility, keywords and text against both CSV views. All 36,390 records and the 8,328 collectible records agreed. These are two views of the same extraction.
3. Compare case-folded names retaining only letters and digits. For collectible minions match cost, attack and health, then require both text and keywords to be empty or exactly the one local ability. This leaves five prints across two names. For spells inspect cost, school, target and additional effects. Missing cost fields stay unspecified.
4. Compare the backing PNGs with `~/Desktop/Hearthstone Export/Texture2D`. Scan the 286 installed `Data/Win/carddef*unity3d` bundles with the [existing read-only decoding approach](Card-portrait-bindings.md#evidence-and-reproducibility). Match the full case-folded filename stem of `m_PortraitTexturePath` and resolve the owning GameObject name. All 25 matching IDs across 12 stems joined to the export. The local bundles, readers and exports are external to Git.

This review addresses identity in the supplied evidence. It makes no claim about later patches or format legality. A future replacement needs an explicit content decision and a plan for old decks. Keep the permanent deck ID and frozen alias attached to their original meaning. Never redirect a saved prototype to a different card on the strength of these comparisons.
