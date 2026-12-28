# Phase 4 batch 4 — deck management and Phase 5 readiness

28 December 2026 · Reviewed `a77f59a` on Unity 6000.7.1f1.

**Ready to start Phase 5 with mixed decks.** Hero choice and deck selection work independently, including at the 27-slot limit. Keep all 26 current cards active until each proposed change is verified. This review authorizes no card substitutions and changes no game files.

## What players can do

- Opening a saved tile loads a draft. **Save Deck** on a complete draft selects that slot for Play. **Clear Deck** empties the draft. Back abandons the edit. To switch without changing any cards, open the desired tile and save it unchanged. [FrontEndController](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L222-L316) handles these paths.
- At 27 slots, New Deck disappears and clicking a collection card cannot start an extra deck. Players can edit an available deck in place. An unavailable slot still counts and cannot be overwritten. Recovering its missing definition restores access while keeping its place. There is no delete, rename or reorder command.
- **The browser can mislead players.** Every available tile uses the same Jaina portrait and a numbered Mage Deck name, even for a deck with no verified Mage cards. The [browser](../../Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs#L128-L152) does not distinguish the selected slot. [DeckName](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L33-L38) supplies the title and the [saved tile template](../../Tools/InstallCollectionDecks.cs#L130-L137) supplies Jaina. Neither determines eligibility or the hero in play.

When revisiting deck management, use class-neutral titles for mixed decks and distinguish the selected slot. Decide separately whether to allow direct selection without saving. Avoid inferring a stored class from a tile, a collection filter or the last match. Keep [hero choice](Phase-4-hero-selection.md#batch-3-implementation) independent and retain the [existing save and recovery rules](Phase-2-deck-compatibility.md#editing-and-recovery). These usability decisions can wait while the first Neutral cards are evaluated. Leave visual polish for Phase 8.

## When can classes work?

Each seat needs 30 cards. At two copies per eligible definition that requires at least 15 distinct cards, excluding the Coin. The table counts available copies before the deck-size cap. Each proposed row starts from today's roster, replacing one active prototype per addition.

| Active roster | Mage | Neutral | Warrior | Unknown | Mage + Neutral copies | Warrior + Neutral copies |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Today | 7 | 4 | 0 | 15 | 22 | 8 |
| First two Neutral additions | 7 | 6 | 0 | 13 | 26 | 12 |
| Four Neutral additions | 7 | 8 | 0 | 11 | 30 | 16 |
| Eleven Neutral additions | 7 | 15 | 0 | 4 | 44 | 30 |
| [Full proposal](Phase-2-replacement-design.md#proposed-roster) | 10 | 16 | 0 | 0 | 52 | 32 |

Four Neutral additions would force Mage to take every eligible pair. Eleven would do the same for Warrior. Even the full proposal supplies no Warrior-specific cards. Plan Warrior content and meaningful choice before enforcing classes. Agree how a deck acquires a class, how hero changes interact with it and how existing mixed decks remain playable. Apply one eligibility rule across editing, saving, random decks, AI, match start and rematch. Never discard a saved card to satisfy a new restriction.

## First Phase 5 decision

The [candidate evidence](Phase-2-candidate-evidence.json) has 12 Neutral minions and three Mage spells. Their source IDs and DBF IDs are distinct from one another and the 11 identified cards. The first two candidates match the current cost, stats and keyword behaviour of the following slots. These are **one-based active positions** in both scenes, never a mapping for loading saves.

| Position | Current asset under Assets/_Project | Candidate | Shared rules |
| ---: | --- | --- | --- |
| 7 | [Ancient Colossus](../../Assets/_Project/Art/HearthstoneTable/Cards/TestCard_AncientColossus.asset) | War Golem · CS2_186 · 712 | 7 mana, 7/7 |
| 21 | [Shielded Guardian](../../Assets/_Project/ScriptableObjects/KeywordMinions/ShieldedGuardian.asset) | Sen'jin Shieldmasta · CS2_179 · 635 | 4 mana, 3/5 Taunt |

There are two assets named TestCard_AncientColossus. Both scenes reference the Art/HearthstoneTable one with deck ID `71271437ff2b4c8ec9d2f0bc5e5b97e6`. The similarly named asset under ScriptableObjects/Cards is outside both lists. Leave both intact.

1. Recheck the proposed prints, balance target and original local assets against the [admission criteria](Phase-2-replacement-design.md#evidence-required-for-each-addition). Verify the actual sprites and native name bindings for new and retained cards. Defer any candidate whose evidence or presentation is incomplete.
2. Give each accepted card a new asset and permanent ID with no legacy alias. Append to the catalogue and change only the corresponding active positions in HearthstoneTable and NativeBoardStudy. Both accepted would mean 28 catalogue entries and 26 active. Preserve every old ID, alias, effect and appearance. Keep the Coin separate. Rollback must still resolve any IDs already saved.
3. Keep the original 26 fixtures in [VerifyCardDatabase](../../Tools/VerifyCardDatabase.cs). Separate the expected active order from that baseline. The existing print assertions use legacy names, so also assert each new print by permanent ID, source ID and DBF ID. Guard against alternate prints granting extra copies.
4. Test the real release lists with old and new decks, including removal confirmation, cancellation, recovery and random selection. Check collection filters, both seats, match play, Taunt, AI and rematch. The synthetic retirement test alone cannot certify a release. Later batches need Murloc metadata and separate freeze, draw, fatigue and missile-order checks. Define [death ordering](Phase-3-effect-ordering.md) before triggers.

## Verification and limits

Unity ran five checks in a disposable project with a separate product name and configuration directory. The 167 local C# files matched the working tree before adding test tools. All deck data was synthetic. No personal primary or recovery preference was used.

- [Migration](../../Tools/VerifyDeckMigration.cs) and [compatibility](../../Tools/VerifyDeckCompatibility.cs) passed, including v1/v2, interrupted writes, retry, stale writers, unavailable siblings and a simulated 41-card catalogue with 15 retirements.
- A temporary 1920×1080 check filled 27 slots. An unknown ID in slot 27 blocked replacement and append with zero writes. With valid data restored, all 27 titles and portraits indicated Mage. Scrolling to the bottom and clicking slot 27 twice reached the correct draft. Clear then Back preserved both strings. Saving unchanged selected slot 27, preserving the slots and recovery copy. A Garrosh mirror reached mulligan with exactly two of each of the 15 prototypes across Player One's hand and deck. Launch left both strings intact.
- [Collection](../../Tools/VerifyNativeCollection.cs) and [hero selection](../../Tools/VerifyHeroSelection.cs) passed, including projected controls, filters, draft isolation, both starters, cancellation, rematch and random confirmation. All 26 current native library name lookups returned entries.
- A read-only comparison found the same ordered catalogue and active lists in both scenes, all 26 original IDs and aliases, two copies per card and the separate Coin. It compared the committed candidate records with the referenced assets. No external source re-extraction, new card authoring, full match, Linux build or visual review was performed. Temporary probes and logs remain outside Git.
