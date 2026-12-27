# Phase 3 batch 11 — readiness for Phase 4

27 December 2026 · Reviewed main `88a03a0` · [Nine-phase roadmap](../ROADMAP.md)

**Follow-up.** [Phase 4 batch 1](Phase-4-hero-ownership.md) implemented ownership and fixed both listener failures. The seat mappings and probes below describe the reviewed checkpoint.

**Ready to start Phase 4 with hero and power ownership. Keep the current mixed decks playable.** Neither class has enough identified cards for a legal 30-card deck. A saved hero choice also needs a compatibility design before it can be persisted. This review changes documentation only.

## What Phase 3 supplies

| Existing behaviour | What Phase 4 should preserve |
| --- | --- |
| [Board](../../Assets/_Project/Scripts/Core/Board.cs#L28-L57) checks the live turn owner, terminal state and whether a card is resolving. [PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs) shares legal choices with hints and AI. | Hero choice must never change seat, control mode, who starts or who receives the Coin. Keep the common action checks. |
| [Targeted minions](Phase-3-targeted-minions.md) retain the exact copy, position and turn while awaiting a target. [Card resolution](Phase-3-effect-ordering.md#batch-10-fix) rejects nested plays and isolates failing listeners. | Preserve cancellation without spending and capture lethal targets before cleanup. Hero powers have their own input and notification paths. |
| [Starting decks](../../Tools/VerifyStartingDecks.cs) exercise both opening seats and Play Again. [Frontend verification](../../Tools/VerifyFrontEnd.cs) covers saved composition and closing the collection. | Preserve the separate Coin, 30 regular cards per side, normal mulligan, Player Two End Turn, fresh match state, Save Deck and Clear Deck. |

The current 26 cards and two powers do not require a new death trigger system to choose a hero. Define death groups, tie breaking and result timing before adding triggered effects. This review does not establish support for weapons, hero attacks, new keywords or all modern rules.

## First Phase 4 decisions

**Separate the hero from the seat.** [Player](../../Assets/_Project/Scripts/Core/Player.cs) has no hero identity. [HeroPower.TryUse](../../Assets/_Project/Scripts/Core/HeroPower.cs#L8-L29) accepts a caller-supplied kind and checks eligibility, target, two mana and once-per-turn use. A disposable model used each kind from each seat. Resolve power ownership from match state at the rule boundary so callers cannot choose a different power. Keep Core independent of card metadata and UI. Preserve Player One with Fireblast and Player Two with Armor Up as defaults.

**Choose the target by power.** [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs#L61-L76) picks the kind by seat. [EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs#L280-L305) routes aim and target clicks to Player One and immediately targets Player Two for its power. The [AI fallback](../../Assets/_Project/Scripts/UI/GameManager.cs#L106-L118) also targets itself. Swapping only the kind would allow self-damage. A direct self-target test on either seat gave 29 health with Fireblast or two armour with Armor Up. This is a future swap hazard. The current AI uses Armor Up.

Keep the acting player through aim, cancel and confirmation. Give the AI a legal target for the chosen power. Keep legitimate friendly Fireblast targets. Bind [power feedback](../../Assets/_Project/Scripts/UI/BattleEffects.cs#L209-L213), the correct portrait and [power model](../../Assets/_Project/Scripts/UI/NativeHeroPowerPresentation.cs) to that same choice using verified original assets. Keep screen position, input ownership and hero identity separate.

### Protect power cleanup before adding listeners

[GameManager.TryUseHeroPower](../../Assets/_Project/Scripts/UI/GameManager.cs#L70-L88) calls `HeroPowerUsed` after paying and applying the effect, then calls `AfterGameAction`. The card guards from batches 9 and 10 cover only card resolution. I reproduced two gaps with deliberately injected callbacks. Neither required or demonstrated an ordinary player input sequence.

Start a disposable manual turn with four mana, a two-mana minion in hand and an enemy 1/1 Taunt. Use Fireblast on the Taunt. Run each case on a fresh board.

| Callback | Observed on `88a03a0` |
| --- | --- |
| Throw from `HeroPowerUsed` | Two mana remained and the power was spent. The exception escaped. The dead Taunt still had an owner and there were zero refreshes. An explicit cleanup removed it. |
| Play the minion from `HeroPowerUsed` | The listener saw the dead Taunt still attached. The play succeeded and spent the remaining two mana before the outer cleanup. |

Cover both cases in the first power changes. Later listeners must still be able to capture lethal targets, a failing observer must not prevent cleanup, and a nested action must spend nothing. Preserve one payment, the final result and the next legal action. Keep actual rule failures visible.

## Deck capacity and compatibility

Both [HearthstoneTable](../../Assets/Scenes/HearthstoneTable.unity) and [NativeBoardStudy](../../Assets/Scenes/NativeBoardStudy.unity) have identical ordered catalogue and active lists at this commit. They contain 16 minions and 10 spells with distinct permanent IDs. The Coin is separate. I filtered verified [print metadata](../../Assets/_Project/Scripts/Cards/CardPrint.cs) in memory and added up to two copies per definition through [DeckSelection](../../Assets/_Project/Scripts/Cards/DeckSelection.cs).

| Eligible pool | Definitions | Available copies | Shortfall for 30 |
| --- | ---: | ---: | ---: |
| Current mixed | 26 | 52 | 0 |
| 7 Mage and 4 Neutral | 11 | 22 | 8 |
| 0 Warrior and 4 Neutral | 4 | 8 | 22 |

At the current copy limit Mage needs at least four more eligible definitions and Warrior eleven. New Neutral cards can count toward both. The [15 prototypes](Phase-2-prototype-review.md) remain unknown. Do not count them as Neutral or treat [proposed replacements](Phase-2-replacement-design.md) as released.

- [Collection filters](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L438-L466) change visibility. The fixed Mage deck label is display text. Neither establishes a deck's class.
- [CardDatabase.CanBuildDeck](../../Assets/_Project/Scripts/Cards/CardDatabase.cs#L18-L24) counts the whole active pool. Before enforcing classes, share eligibility across new additions, save validation and [random generation](../../Assets/_Project/Scripts/UI/EffectTester.cs#L528-L548). Check each generated side before resetting a game, including a random opponent against a saved deck and [Play Again](../../Assets/_Project/Scripts/UI/EffectTester.cs#L486-L493).
- Preserve [existing slot and recovery rules](Phase-2-deck-compatibility.md). Restore through the full catalogue. Keep exact IDs, counts, order, selection, unavailable slots, recovery bytes and per-slot retention. Loading, browsing, clearing a draft and cancelling must leave saved bytes alone. Do not silently replace incompatible decks.

**Do not rely on an extra v2 field to store a hero.** I saved two synthetic decks in memory, added test fields to the root and slot 0, reopened the archive, then saved slot 1. Loading left the bytes untouched. Saving dropped both extra fields while preserving the two compositions and selection. [Load](../../Assets/_Project/Scripts/Cards/DeckArchive.cs#L117-L145) re-encodes resolved slots and [Save](../../Assets/_Project/Scripts/Cards/DeckArchive.cs#L198-L232) builds a new root. This was a compatibility simulation using invented fields. Current saves contain no supported hero choice. Decide how older clients, missing choices, explicit saves and recovery should work before writing any new metadata.

## Recommended starting point and checks

Use **Ultra for Phase 4 batch 1** to establish hero and power ownership and protect power resolution. Start with the current two powers. Test the default and swapped assignments with both starters, manual Player Two and AI. Check out-of-turn, insufficient mana, repeat use, dead or stale targets, aim cancellation, timeout, lethal, restart and the two injected cases above. Ensure the power offered, legal targets, cost, actual effect and presentation agree. Keep save format changes and strict class enforcement separate.

## Verification on 27 December

Unity 6000.7.1f1 used disposable projects with a distinct product name and isolated configuration directories. Both matched 165 checked runtime scripts, asset definitions and scene inputs. All deck writes used in-memory stores. No personal primary or recovery preferences were used.

- Ten Play mode checks passed. [Database](../../Tools/VerifyCardDatabase.cs), [migration](../../Tools/VerifyDeckMigration.cs) and [compatibility](../../Tools/VerifyDeckCompatibility.cs) covered frozen identities, 27 slots, interrupted writes, retry, stale writers and recovery. [Rules](../../Tools/VerifyCoreRules.cs), [lifecycle](../../Tools/VerifyGameManagerLifecycle.cs) and [AI](../../Tools/VerifyAIParity.cs) covered action authority, results and nested card rejection.
- [Frontend](../../Tools/VerifyFrontEnd.cs) played the saved test composition. [Starting decks](../../Tools/VerifyStartingDecks.cs) exercised a staged win, Play Again and Player Two End Turn. [Powers and battle](../../Tools/VerifyPowersAndBattle.cs) exercised aiming, cancellation, lethal Fireblast, retaliation and AI armour. The tenth check was the disposable capacity, save-field and self-target probe above.
- The separate batch mode model probe confirmed the two power listener risks. The probes, scratch projects and logs are external to Git. The known Unity Editor Search startup exception recurred. Batch 10's Linux results were reviewed. No fresh Linux build, complete match, visual approval or performance assessment in this review.
