# Phase 5 — permanent custom cards and Mage spells

## Batch 7 — Nature spells

29 December 2026 · Reviewed `1331755` · [Roadmap](../ROADMAP.md) · [Revised roster](Phase-2-replacement-design.md#proposed-roster)

Craig chose to keep both Nature spells permanently in the collection, new decks, random play and existing saves. The only change to each published asset is `isCustom: 1`. The similarly named assets outside the catalogue stay outside it.

| Published card | Rule at three mana | v1 alias | Permanent v2 ID |
| --- | --- | --- | --- |
| [Verdant Growth](../../Assets/_Project/Art/HearthstoneTable/Cards/TestCard_VerdantGrowth.asset) | Give any living minion +3 Attack, +3 current Health and +3 maximum Health | `TestCard_VerdantGrowth` | `342e832d65be02aad803a40a07f4dd84` |
| [Rebirth's Touch](../../Assets/_Project/Art/HearthstoneTable/Cards/TestCard_RebirthsTouch.asset) | Restore 6 Health to a friendly minion or the caster's hero, capped at maximum Health | `TestCard_RebirthsTouch` | `461273fa7667c075dae8b80f1348240e` |

[CardData](../../Assets/_Project/Scripts/Cards/CardData.cs) defaults the flag to false for older assets. [CardDatabase](../../Assets/_Project/Scripts/Cards/CardDatabase.cs) records `CardIdentity.Custom` separately from prototypes and verified prints. A custom card claiming a source ID or print is invalid. Keep its independent deck key available for recovery and reject the inconsistent release. Nature is a spell school. It assigns no class, rarity, set or official ID. Keep both spells in the unfiltered collection and mixed decks. Future class restrictions must explicitly preserve access.

## Batch 8 — Mage Pupil

29 December 2026 · Baseline `94e1585`. Craig selected a two-mana 2/2 with **Battlecry: Gain 1 Mana this turn.** Both scenes append the new minion at catalogue position 39 and change only active position 11. The two cards share the published portrait and displayed name. The minion has its own native title and no v1 alias, class or source print.

| Card | Permanent deck ID | Availability and rules |
| --- | --- | --- |
| [Mage Pupil minion](../../Assets/_Project/ScriptableObjects/KeywordMinions/MagePupil.asset) | `8ecf0c9dbe0d4c8f96a7be302e8245a3` | Active custom 2/2. Requires two mana and board space, summons without a chosen target, then grants one current mana. |
| [Mage Pupil spell](../../Assets/_Project/Art/HearthstoneTable/Cards/TestCard_MagePupil.asset) | `c8b725af26503bdbcbf028a6af6481b1` | Saved-only. Legacy alias `TestCard_MagePupil`. Costs four, returns one and summons nothing. |

The minion has a [dedicated effect asset](../../Assets/_Project/ScriptableObjects/Effects/MagePupilMana.asset). It uses the existing GainManaEffect and PlayerHand summon order. Maximum mana stays unchanged. At two mana a player can summon it, then spend the remaining mana on Murloc Raider. The historical spell still shares its original effect with the separate Coin. [AIController](../../Assets/_Project/Scripts/AI/AIController.cs) can now count a minion that refunds mana as a reason to use temporary mana. It still skips other mana spells as follow-ups.

Search in the unfiltered book finds the minion. An old slot can hold both versions, with distinct two- and four-mana rows. Removing a saved spell requires the usual confirmation and recovery copy. Never substitute one version for the other by name, portrait or position.

## Roster and verification boundaries

| State | Catalogue | Active | Verified | Custom | Active prototype | Saved only |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Batch 7 | 38 | 26 | 23 | 2 | 1 | 12 |
| Batches 8–11 | 39 | 26 | 23 | 3 | 0 | 13 |
| Batch 12 | 42 | 29 | 26 | 3 | 0 | 13 |

- All three custom designs remain active after the joint Mage spell release. All original aliases and every published ID remain resolvable.
- The database, deck builder and collection use active references. The original 26-entry v1 fixture stays frozen. [Database checks](../../Tools/VerifyCardDatabase.cs) pin the actual release, artwork and effect references, target legality, copy limits and AI use. [Retirement checks](../../Tools/VerifyRetiredDecks.cs) search and add all three custom cards and distinguish mixed Mage Pupil rows by cost.
- [Compatibility checks](../../Tools/VerifyDeckCompatibility.cs) exercise both the live database and a reordered same-name fixture in memory. A historical deck holds two of each retired card and both original Nature spells twice. A fresh deck takes all 29 choices plus a second copy of one custom spell. Check selection, recovery, confirmation and the 27-slot limit.

## Batch 12 — joint Mage release

30 December 2026 · Baseline `cd682b1`. Both scenes append these entries in the same order to the full catalogue and active pool. Their Unity asset GUIDs are permanent v2 deck IDs. None has a v1 alias. The 26 legacy aliases, every earlier ID and the separate Coin remain unchanged.

| Mage spell | Source | DBF | School | Mana | Permanent deck ID |
| --- | --- | ---: | --- | ---: | --- |
| [Frost Nova](../../Assets/_Project/ScriptableObjects/MageSpells/FrostNova.asset) | CS2_026 | 587 | Frost | 3 | `ff07f01c5a2f4b1fb832eb130f70b3e8` |
| [Arcane Intellect](../../Assets/_Project/ScriptableObjects/MageSpells/ArcaneIntellect.asset) | CS2_023 | 555 | Arcane | 3 | `4b2c5b3916e24b069156f017cb3e6961` |
| [Arcane Missiles](../../Assets/_Project/ScriptableObjects/MageSpells/ArcaneMissiles.asset) | EX1_277 | 564 | Arcane | 1 | `90cbfd0068c046cfb3c0f0278517f700` |

The three collectible Basic prints agree with the local database and [candidate manifest](Phase-2-candidate-evidence.json). CardDef owners, portrait keys and original PNG hashes were checked before import. The existing typography baker supplied titles in spell mode. All three use Self to resolve without a chosen target. Only Frost Nova uses the board sweep. Draws and missile hits use their own presentation paths.

[Collection checks](../../Tools/VerifyNativeCollection.cs) cover both Mage pages, search and mana filters. Deck size stays 30 with two copies per identity. [Roster assertions](../../Tools/VerifyCardDatabase.cs) keep the three appended spells separate from the twelve paired minion replacements.

## Mechanics and verification

### Frost Nova · CS2_026 · DBF 587

**Batch 9 mechanics.** The [three-mana Frost test](../../Tools/VerifyFrostNova.cs) loads the existing [freeze-only effect](../../Assets/_Project/ScriptableObjects/Effects/Effect_FreezeAll1.asset). Self resolution supplies the caster without asking for a target. [FreezeAllEffect](../../Assets/_Project/Scripts/Effects/FreezeAllEffect.cs) visits the opposing row once and counts only living minions newly frozen. It ignores missing entries, dead bodies and existing Freeze. Heroes and friendly minions are unaffected. Damage and its hit list remain exclusive to separate effects such as [Blizzard](../../Assets/_Project/Scripts/Effects/EnemyBoardFrostDamageEffect.cs).

A player may spend three mana on an empty or fully frozen board. [AIController](../../Assets/_Project/Scripts/AI/AIController.cs) checks the same eligibility rule for an immediate cast and when considering the Coin. A fresh enemy makes the spell useful. No threat scoring was added. Existing [turn rules](../../Assets/_Project/Scripts/Core/Minion.cs) block attacks through the affected owner's next turn, then thaw those minions, including ones with zero attack. A later summon is unaffected.

Run VerifyFrostNova against the published asset for both seats, including thaw timing, the Coin and Mage Pupil. Blizzard retains its own damage effect.

### Arcane Intellect · CS2_023 · DBF 555

**Batch 10 mechanics.** The [published draw spell](../../Tools/VerifyArcaneIntellect.cs) costs three mana and takes no chosen target. [PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs) spends the mana and removes the spell first. The [draw effect](../../Assets/_Project/Scripts/Effects/DrawCardsEffect.cs) receives a [GameContext](../../Assets/_Project/Scripts/Core/GameContext.cs) bound to that hand’s DrawCard method for this cast. It attempts two draws in deck order within the same board action. The shared match context keeps no hand reference.

- Each successful draw moves the exact top copy and publishes CardDrawn with the remaining count. A throwing subscriber is logged separately so later subscribers and the next draw still run. CardResolved and CardPlayed follow the attempts, before result commitment.
- Nine cards including the spell leave room for both draws. At ten, the first draw fills the freed slot and a second available card burns. A burn removes that copy without a successful draw event.
- An empty deck increments fatigue on each attempt. Armour absorbs damage first. If either hero dies, stop immediately and let the existing action cleanup publish the result. With one card left, the first attempt draws and the second causes fatigue.
- [AI](../../Assets/_Project/Scripts/AI/AIController.cs) requires enough deck cards and room to keep both draws after spending the spell. Coin planning counts its freed slot too. A human can still accept a burn or fatigue. The normal AI loop can spend newly drawn copies this turn.
- [Presentation checks](../../Tools/VerifyArcaneDrawPresentation.cs) exercise both sides, refresh, concealed opponent cards, skipped copies already spent by the AI and menu cleanup. [Draw motion](ORIGINAL_CARD_MOTION.md#trigger-and-lifecycle) is serialized per hand while rules remain synchronous. Draw effects bypass the generic projectile aimed at the caster.

Run VerifyArcaneIntellect, VerifyAIParity and VerifyArcaneDrawPresentation in isolated Play mode. Run VerifyArcaneIntellect.Interrupted separately and expect two intentional listener errors.

### Arcane Missiles · EX1_277 · DBF 564

**Batch 11 mechanics.** The [published missile spell](../../Tools/VerifyArcaneMissiles.cs) costs one mana. Self resolution supplies the caster without requiring a chosen target. [RandomMissileEffect](../../Assets/_Project/Scripts/Effects/RandomMissileEffect.cs) resolves three one-damage hits. Before each hit, the enemy hero occupies slot zero and each living enemy minion gets one equally likely slot in board order. Taunt has no influence. A survivor can be hit again. Dead minions stay on the board until the existing [action cleanup](Phase-3-effect-ordering.md) but leave the next selection. Armour absorbs damage first. Hero death ends the cast immediately, with no unused rolls.

[GameContext](../../Assets/_Project/Scripts/Core/GameContext.cs) owns the missile choices. Production uses a separate System.Random instance. Tests supply an index function and check the size of each target pool. No future choices are sampled by previews or the [AI](../../Assets/_Project/Scripts/AI/AIController.cs). The bot gives an affordable spell lethal priority only if the hero is the sole living enemy and the total damage covers health and armour. The normal loop can still cast it against a mixed board or enable it with the Coin.

[PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs) publishes CardResolved, then MissilesResolved, then CardPlayed inside one action. Each entry in the read-only missile list preserves the struck character’s identity, damage, health and armour after that hit, and whether it killed the character. The separate area list stays null. [BattleEffects](../../Assets/_Project/Scripts/UI/BattleEffects.cs) captures views before cleanup and queues the existing Arcane projectile and damage feedback in order. Only the killing hit owns a defeated minion snapshot. The ordinary spell path skips the caster projectile. This uses existing compatibility playback. Dedicated source motion and audio are deferred.

Run VerifyArcaneMissiles, [VerifyAIParity](../../Tools/VerifyAIParity.cs) and [VerifyMissilePresentation](../../Tools/VerifyMissilePresentation.cs) in isolated Play mode. Run VerifyArcaneMissiles.Interrupted separately and expect two intentional listener errors.
