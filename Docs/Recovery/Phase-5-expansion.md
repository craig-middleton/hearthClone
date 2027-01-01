# Phase 5 batch 13 · Roster and Phase 6 readiness

30 December 2026 · Reviewed `878583c` · [Roadmap](../ROADMAP.md) · [Presentation plan](Phase-5-presentation.md) · [100-card list](Phase-5-roster.csv)

**Stay in Phase 5.** Craig wants six playable heroes, 100 choices for new decks and better presentation throughout the expansion. First address the silent Coin, card appearance, movement and targeting arrow. Then bring existing spells and powers up to the same standard as new content. The lineup and batches below are recommendations. This review changes no game data, preferences or rules.

## What players can choose

| Measure | Batch 12 live | Proposed milestone |
| --- | --- | --- |
| Heroes | Jaina and Garrosh | Add Rexxar, Anduin, Uther and Gul'dan |
| Active identities | 29 | 100 |
| Neutral | 16 | 25 |
| Class cards | 10 Mage, 0 Warrior | 12 per class across six classes |
| Permanent customs | 3 | Same 3 |
| Minions / spells / weapons | 17 / 12 / 0 | 44 / 53 / 3 |
| Catalogue including 13 saved-only identities | 42 | 113 if all additions ship |
| Counts by mana cost, 0 through 10 | 1, 4, 6, 7, 5, 1, 3, 2, 0, 0, 0 | 1, 24, 20, 18, 16, 9, 7, 4, 0, 0, 1 |

Count each selectable deck identity once. Exclude powers, heroes, the Coin, generated tokens and second copies. Preserve Verdant Growth, Rebirth's Touch and the two-mana 2/2 Mage Pupil permanently. The four-mana spell with the same name stays saved-only. All three customs currently lack a verified print class. Keep them playable in mixed decks.

### Balance risks

Five Taunts and three Charge minions give the current pool defence and immediate pressure. Mage damage, freezes, area clears and draw add reach and recovery. The two Nature spells reward keeping a minion alive. Warrior depends on Neutral cards under a hypothetical class restriction. The [joint release](Phase-5-custom-spells.md#batch-12--joint-mage-release) checked legality in 100 seeded decks and completed one ordinary automated match. Neither test establishes balance.

The proposed pool adds weapons, buffs, healing and tribal synergies. It also makes mixed decks more spell-heavy. For a uniform 30-card sample from two copies of each active identity, expected minions drop from **17.59 to 13.20**. Seven current and 17 proposed-pool minions cost at most two mana. The chance of seeing **none** in the opening cards before mulligan or Coin rises from **42.92% to 57.00%** for three cards and **32.00% to 47.16%** for four. For N identities, L cheap minions and hand size h, use `C(2(N−L), h) / C(2N, h)`. This estimate assumes uniform shuffling. It says nothing about which plays are best.

Compare the same seeds and both starters at each release. Measure legal early plays, early passes, minion counts, dead conditional cards, pressure, healing, removal, hand overflow, fatigue, game length and outcomes by hero. Keep mixed, historical saved and any future class decks separate. Review card substitutions with Craig if hands become less playable. Do not silently bias the shuffle, rewrite decks or change stats.

## Source evidence and limits

Read the [roster CSV](Phase-5-roster.csv) with identifiers as text to preserve long path IDs. Live rows follow both scenes' active order and hash the actual referenced artwork file, including Unity containers for custom art. Proposed rows leave the deck ID empty. Source IDs and DBF numbers identify records, never save slots.

The 71 proposals matched Craig's local 14 October 2026 `Cards.json` and `Cards (collectible).csv` records. The JSON digest matches the [earlier evidence](Phase-2-candidate-evidence.json). The local CardDef bundle scan checked ownership and the normal portrait key against the supplied Texture2D PNG files. The CSV records bundle, path ID and portrait digest for each proposal. The additions span 45 Free, 14 Common, eight Rare and four Epic cards. Recheck the precise print, rules text, values, portrait, title and dependencies at release. This establishes candidate art availability only. No external files were imported. Animation, materials, audio and visible fidelity require separate verification.

### Hero candidates

All six `DT_` portrait PNGs in the supplied export are 512 × 512. The project already has Mage and Warrior table art. The table gives source ID / DBF ID for each hero and two-mana power, plus candidate power artwork. Jaina's table portrait exists, though this base bundle scan did not independently resolve her hero CardDef.

| Hero and table portrait stem | Hero record | Power record and art | Test the effect on both sides |
| --- | --- | --- | --- |
| Jaina Proudmoore · DT_Mage_Jaina | HERO_08 / 637 | HERO_08bp / 807 · R6_a075_D.png | Fireblast deals one to a chosen living character. |
| Garrosh Hellscream · DT_Warrior_Garrosh | HERO_01 / 7 | HERO_01bp / 725 · w14_a208_D.png | Armor Up grants the owner two armour without a target. |
| Rexxar · DT_Hunter_Rexxar | HERO_05 / 31 | HERO_05bp / 229 · W4_080_D.png | Steady Shot deals two to the enemy hero. Check conditional targeting text before implementation. |
| Anduin Wrynn · DT_Priest_Anduin | HERO_09 / 813 | HERO_09bp / 479 · WOW_TRINK_007_D.png | Lesser Heal restores two to a chosen living character. Check full health, caps and AI choices. |
| Uther Lightbringer · DT_Paladin_Uther | HERO_04 / 671 | HERO_04bp / 472 · WOW_PAR_039_hp_D.png | Reinforce summons a 1/1 Silver Hand Recruit (CS2_101t / 1652). Check a full board. |
| Gul'dan · DT_Warlock_Guldan | HERO_07 / 893 | HERO_07bp / 300 · WOW_LEAD_053_D.png | Life Tap draws and deals two to the owner. Verify order, burn, armour, fatigue and lethal cutoffs. |

Hunter adds direct damage, Priest adds targeted healing, Paladin needs token summoning and Warlock tests draw with a health cost. These introduce different decisions while sharing existing rules. Keep further heroes outside this milestone. Verify the selection portrait, table portrait, power icon, state changes, effects, voice and sounds individually for each hero.

## Decisions before new releases

1. **Keep hero identity independent of seat.** Extend the [ownership](Phase-4-hero-ownership.md) and [selection](Phase-4-hero-selection.md) work. Replace two-way assumptions in `Player`, `HeroPower`, `FrontEndController.Other`, `HeroSelectionMenu.Caption`, `EffectTester`, `HeroPowerPresentation` and `BattleEffects.PlayPower`. Use a stable key, explicit power rules in Core and separately validated UI references. Preserve current defaults, both seats, mirrors, selected pair on rematch and failure before reset for unknown or incomplete entries.
2. **Make every power explicit.** Check `GameManager.DefaultPowerTarget` and `AIController` for opponent and armour assumptions. Share legality, mana, once-per-turn use and targeting across UI, AI and resolution. Resolve through `Board.TryResolveAction` and the [ordered action model](Phase-3-effect-ordering.md). Keep draw and token creation behind existing boundaries without dependencies from Core to Cards or UI. Test interruption and cleanup.
3. **Keep mixed decks the default.** Follow the [readiness review](Phase-4-readiness.md) and [save contract](Phase-2-deck-compatibility.md). Offer class decks only after an explicit decision. Neutral plus one class would give 37 choices (74 copies) at the goal, or 40 if Craig elects to share all three customs. Currently Warrior has just 32 eligible copies and no Warrior cards. Wait for sufficient variety before offering a restricted mode. Never infer a saved deck's class from a filter, portrait, name or previous hero. Use the same eligibility checks for collection, editing, saving, random decks, AI, Play and rematch.
4. **Protect exact identities.** Keep all 27 slots, 30 cards, two copies per identity, 26 v1 aliases, ordered v2 IDs, cancellation, backups and recovery. Preserve all 13 retired identities for existing decks. Give new prints fresh stable IDs without aliases. Any new save format needs its own approved compatibility plan. Append Unity enum values without renumbering old ones. Verify both scenes agree on catalogue and active order.

## Proposed sequence within Phase 5

Each row is a review boundary. Batches 13 through 15B are complete. Split mechanics from publication when a dependency needs a separate test. Keep the [presentation checks](Phase-5-presentation.md) with every subsequent release. Totals count playable heroes and active deck choices after each batch.

| Batch | Effort | Scope and acceptance focus | Heroes / cards |
| --- | --- | --- | --- |
| 14 | High | [Coin audio](Phase-5-coin-audio.md) complete for the native table. | 2 / 29 |
| 15A | Ultra | [Card faces](Phase-5-card-faces.md) complete. Corrected Coin artwork, frame sampling, print details and typography. | 2 / 29 |
| 15B | Ultra | [In-play effects](Phase-5-in-play-effects.md) complete. Readiness, hover, Taunt, Freeze and thaw. | 2 / 29 |
| 16 | Ultra | Draw, fan, hover, drag, return and placement continuity. | 2 / 29 |
| 17 | Ultra | Arrow origins, tip, movement, legal ring and cancellation. | 2 / 29 |
| 18 | High | Compare frame pacing and input with the recorded baselines. Investigate remaining spikes. | 2 / 29 |
| 19 | Ultra | Assign event and audio ownership by stable identity. Track missing source dependencies. | 2 / 29 |
| 20 | Ultra | Match the three recently released Mage spells to their visuals and sounds. | 2 / 29 |
| 21 | Ultra | Review the other seven Mage spells, including lethal and area effects. | 2 / 29 |
| 22 | Ultra | Finish current custom, minion, hero power and saved-only presentation coverage. | 2 / 29 |
| 23 | Ultra | Introduce explicit hero and power rules. Prove parity for both existing heroes. | 2 / 29 |
| 24 | High | Scale selection and opponent choice. Verify both seats, mirrors and rematches. | 2 / 29 |
| 25 | High | Decide optional deck class rules and compatibility before enforcement. | 2 / 29 |
| 26 | High | Extend print validation, UI and filtering for Epic, Elemental, Demon, Naga and Holy, Shadow and Fel as needed. | 2 / 29 |
| 27 | Ultra | Novice Engineer, Gnomish Inventor, Nightblade, Darkscale Healer, Lord of the Arena, Core Hound. Test Battlecry timing. | 2 / 35 |
| 28 | Ultra | Share target conditions, damage, destroy and survival checks. Test draw order and stale targets. | 2 / 35 |
| 29 | Ultra | Kor'kron Elite, Shield Block, Slam. Check armour, survival and draw. | 2 / 38 |
| 30 | Ultra | Shield Slam, Execute, Rampage, Cruel Taskmaster. Check damage prerequisites and lethal hits. | 2 / 42 |
| 31 | Ultra | Whirlwind, Mortal Strike. Test affected sides and health thresholds. | 2 / 44 |
| 32 | Ultra | Extend minion-only combat for heroes and weapons. Check durability, replacement, retaliation, immunity where applicable, Freeze, Taunt, attacks per turn, UI and AI. | 2 / 44 |
| 33 | Ultra | Fiery War Axe, Arcanite Reaper, Heroic Strike. Test temporary attack and weapon breakage. | 2 / 47 |
| 34 | Ultra | Rexxar and Steady Shot. Verify direct damage, lethal and seat ownership. | 3 / 47 |
| 35 | Ultra | Arcane Shot, Hunter's Mark, Deadly Shot, Multi-Shot, Explosive Shot. Verify targets, randomness and adjacency. | 3 / 52 |
| 36 | Ultra | Kill Command, Houndmaster, Unleash the Hounds. Check Beast conditions, space and generated Hound EX1_538t / 1715. | 3 / 55 |
| 37 | Ultra | Specify death order, triggers and aura removal before publishing dependent cards. Test simultaneous deaths. | 3 / 55 |
| 38 | Ultra | Timber Wolf, Tundra Rhino, Starving Buzzard, Scavenging Hyena. Check aura stacking and event order. | 3 / 59 |
| 39 | Ultra | Anduin and Lesser Heal. Test both friendly and enemy targets. | 4 / 59 |
| 40 | Ultra | Radiance, Holy Smite, Holy Nova, Holy Fire. Check caps and damage plus healing. | 4 / 63 |
| 41 | Ultra | Power Word: Shield, Inner Fire, Kul Tiran Chaplain, Temple Enforcer, Power Infusion. Check stat changes and draw against each print. | 4 / 68 |
| 42 | Ultra | Shadow Word: Death, Shadow Word: Pain, Shadow Word: Ruin. Verify attack thresholds and removal order. | 4 / 71 |
| 43 | Ultra | Uther and Reinforce. Verify token ownership, capacity and summon timing. | 5 / 71 |
| 44 | Ultra | Blessing of Might, Blessing of Kings, Holy Light, Consecration, Hammer of Wrath. Verify buffs and draw timing. | 5 / 76 |
| 45 | Ultra | Divine Shield with Argent Squire and Scarlet Crusader. Test absorbed damage and repeated hits. | 5 / 78 |
| 46 | Ultra | Hand of Protection, Argent Protector, Righteousness. Check existing shields and board-wide grants. | 5 / 81 |
| 47 | Ultra | Guardian of Kings, Humility, Aldor Peacekeeper, Light's Justice. Test attack changes and durability. | 5 / 85 |
| 48 | Ultra | Gul'dan and Life Tap. Test full hands, empty decks and lethal costs. | 6 / 85 |
| 49 | Ultra | Voidwalker, Flame Imp, Shadow Bolt, Pit Lord. Check damage to the owner and terminal events. | 6 / 89 |
| 50 | Ultra | Mortal Coil, Drain Life, Siphon Soul, Demonfire. Check conditional draw, healing and target branches. | 6 / 93 |
| 51 | Ultra | Hellfire, Dread Infernal, Soulfire, Doomguard. Check simultaneous lethal and random discard. | 6 / 97 |
| 52 | Ultra | Frost Elemental, Water Elemental, Pyroblast. Check Freeze after real damage and expensive finishers. | 6 / 100 |
| 53 | High | Exercise 36 ordered hero pairs with both starters, including mirrors. Audit all 100 entries and powers for gameplay and presentation gaps. | 6 / 100 |
| 54 | High | Reassess balance, saved decks, remaining presentation issues and Phase 6 readiness with Craig. | 6 / 100 |

## Release checks and the Phase 6 decision

For each change use a separate project, disposable company and product, isolated configuration and preferences, and an isolated Linux player. Keep real saves untouched. Reuse the existing collection, deck compatibility, opening, mulligan, Coin, moving-card and restart checks. Cover both seats, controlled fixtures, ordinary matches, AI termination, invalid actions, cancellation, lethal outcomes and rematches. Record the actual checks and unresolved gaps at each stop. Baseline the old path before changing it. A focused live preview in a scratch project can shorten iteration on motion and sound. Keep automated checks for reproducibility.

Phase 5 needs legal, terminating AI use of each addition. Leave strategic improvements for Phase 6. At batch 54 review the 72 pairing and starter cases, seed comparisons, full-match results, saved-deck round trips, presentation coverage and unresolved bugs. Count a hero only when selectable and playable with its own power and a working opponent.

Start Phase 6 on High by reproducing [P2.2 in the original review](Phase-1-code-review.md). With four mana, Fireball and a ready two-attack minion, the AI should beat an unarmoured eight-health opponent despite a non-Taunt 1/1. Cover armour, Taunt, insufficient mana and missing attacks. Recommend Ultra before planning combined action sequences. Then address trades, target selection and mana use. Craig decides when to move phases.
