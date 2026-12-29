# Phase 5 — permanent custom cards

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
| Batches 8–9 | 39 | 26 | 23 | 3 | 0 | 13 |
| Proposed joint spell release | 42 | 29 | 26 | 3 | 0 | 13 |

- All three custom designs remain active through the proposed Mage spell release. All original aliases and every published ID remain resolvable.
- The database, deck builder and collection use active references. The original 26-entry v1 fixture stays frozen. [Database checks](../../Tools/VerifyCardDatabase.cs) pin the actual release, artwork and effect references, target legality, copy limits and AI use. [Retirement checks](../../Tools/VerifyRetiredDecks.cs) search and add all three custom cards and distinguish mixed Mage Pupil rows by cost.
- [Compatibility checks](../../Tools/VerifyDeckCompatibility.cs) simulate 29 choices with temporary clones and in-memory storage. A historical deck holds two of each retired card and both original Nature spells twice. A fresh deck takes all 29 choices plus a second copy of one custom spell. Check selection, recovery, confirmation and the 27-slot limit. This fixture supplies no future gameplay definitions.
- When the three new spells ship, update the exact roster assertions in the database, [Charge](../../Tools/VerifyBoardsAndCharge.cs) and retirement checks. Separate appended spell IDs from paired minion replacements. Keep the old save fixtures intact. Check the last collection page, ten Mage choices, random generation, AI, both starters, restart and rematch against real assets. Deck size stays 30 with two copies per identity.

## Mechanics reviewed for later batches

The [candidate manifest](Phase-2-candidate-evidence.json) supplies source records and portrait hashes. All three external PNGs matched those hashes in this review. Recheck the selected print, source ownership and supported bindings before admission. No new spell or artwork entered the game in batch 7.

### Frost Nova · CS2_026 · DBF 587

**Batch 9 · mechanics only.** The [three-mana Frost fixture](../../Tools/VerifyFrostNova.cs) loads the existing [freeze-only effect](../../Assets/_Project/ScriptableObjects/Effects/Effect_FreezeAll1.asset). Self resolution supplies the caster without asking for a target. [FreezeAllEffect](../../Assets/_Project/Scripts/Effects/FreezeAllEffect.cs) visits the opposing row once and counts only living minions newly frozen. It ignores missing entries, dead bodies and existing Freeze. Heroes and friendly minions are unaffected. Damage and its hit list remain exclusive to separate effects such as [Blizzard](../../Assets/_Project/Scripts/Effects/EnemyBoardFrostDamageEffect.cs).

A player may spend three mana on an empty or fully frozen board. [AIController](../../Assets/_Project/Scripts/AI/AIController.cs) checks the same eligibility rule for an immediate cast and when considering the Coin. A fresh enemy makes the spell useful. No threat scoring was added. Existing [turn rules](../../Assets/_Project/Scripts/Core/Minion.cs) block attacks through the affected owner's next turn, then thaw those minions, including ones with zero attack. A later summon is unaffected.

At the joint release, replace the temporary definition and absence check in VerifyFrostNova with the admitted card. Verify the print, artwork, permanent ID, school, cost, untargeted board sweep and effect binding. Keep the same both-seat cast, timing, Coin and Mage Pupil cases. Never repurpose either historical Blizzard card.

### Arcane Intellect · CS2_023 · DBF 555

[PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs) removes the spell before executing it. DrawCard already removes the top card, burns at ten cards, increments fatigue on an empty deck and sends CardDrawn only for a successful draw. [GameContext](../../Assets/_Project/Scripts/Core/GameContext.cs) exposes only the board. Plan a narrow route to the acting hand and reuse DrawCard twice in order. Test the first draw filling the hand, a burned second draw, one or zero cards left, armour, lethal and the rule for stopping resolution. Protect the second draw from a failing presentation listener. Check both [draw queues](../../Assets/_Project/Scripts/UI/NativeCardDrawPresentation.cs) and opponent visibility.

### Arcane Missiles · EX1_277 · DBF 564

Use three separate one-damage choices. Select among the living enemy hero and living enemy minions again for every hit. [Board](../../Assets/_Project/Scripts/Core/Board.cs) deliberately defers removal during an action, so dead minions can remain in the list. Filter them out between hits. Preserve hit order and repeats for observers. Resolve the lethal cutoff explicitly before implementation. Test deterministic choices independently of visual randomness, single targets, armour and repeated hits. Keep the existing [action and cleanup boundaries](Phase-3-effect-ordering.md). Define death ordering before adding triggers.
