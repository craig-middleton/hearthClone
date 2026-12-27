# Phase 4 batch 2 — Hero selection and saved decks

27 December 2026 · Reviewed main `b112e1a` · [Nine-phase roadmap](../ROADMAP.md)

**Ready for match-only hero selection.** Offer an optional choice for each seat before Play. Keep ordinary Play available with Jaina and Garrosh as the current defaults. Use the existing selected deck or random-deck path. Keep the choice through Play Again and discard it on return to the hub. This is a proposal. The current build still takes its heroes from [Inspector or code settings](Phase-4-hero-ownership.md).

## Where a choice can go wrong

**The collection does not identify the hero.** [FrontEndController](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L30-L54) numbers every saved deck as a Mage deck. [The browser](../../Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs#L128-L152) clones a shared tile whose [installer](../../Tools/InstallCollectionDecks.cs#L126-L137) supplies Jaina. Class tabs filter the book. A player can select Garrosh and use the very same mixed deck. Show the actual hero and power for each seat in setup. Treat the collection name and portrait as legacy presentation. Never derive a hero from those, the last filter, card counts or the starting player.

**Play accepts input before it reads the heroes.** [Play and LeaveMenu](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L130-L175) check availability, then wait for the native transition. Only the completion callback reads `SavedDeck` and calls [StartNewGame](../../Assets/_Project/Scripts/UI/EffectTester.cs#L277-L290), which reads both mutable hero fields. A disposable test switched the fields programmatically after Play accepted the click. The opening used the later pair while the selected 30 cards stayed intact. This matters when controls are added. There is no user-facing selector today.

**A saved deck has no durable hero identity.** [DeckArchive.Load](../../Assets/_Project/Scripts/Cards/DeckArchive.cs#L86-L161) converts every resolved slot into a list of card IDs. [Save](../../Assets/_Project/Scripts/Cards/DeckArchive.cs#L196-L232) rebuilds the root. In a healthy three-slot v2 archive, one unchanged save discarded experimental root and slot hero fields across all three slots. It made a single primary write and no backup. In a second test an unresolved slot retained its raw object, and recovery preserved the original bytes. That exception cannot protect fields on resolved slots.

## Recommended launch flow

1. **Choose.** While the hub accepts input, offer Jaina with Fireblast or Garrosh with Armor Up for each seat. Allow mirrors, manual Player Two and AI. Keep the existing default Play path. Keep any edits local to setup. Back discards them. Use original assets and preserve the [existing transition](Menu-content-handoffs.md). The warning label is [hidden outside warning states](../../Assets/_Project/Scripts/UI/NativeMenuPresentation.cs#L31-L44), so it cannot carry the normal choice.
2. **Confirm.** Check deck availability before leaving. If the selected deck is unavailable, the first Play must still show the warning. A separate second Play authorizes a random deck. Cancel, changing the choice or leaving setup should invalidate that confirmation. A hero choice alone never authorizes a fallback.
3. **Capture once.** On the accepted launch, capture both validated heroes and a copy of the ordered selected cards, or an explicit random choice. Pass these values into the existing match construction path. Keep the current no-argument and deck-only entry points for other callers. Disable conflicting input and keep the transition version check. A cancelled or obsolete callback must start nothing. Reject invalid values before resetting the board or substituting another deck.
4. **Start and replay.** Keep seats, starter, control mode, 30 regular cards, Coin and mulligan independent. Player Two still draws from the active pool. [Play Again](../../Assets/_Project/Scripts/UI/EffectTester.cs#L529-L534) already retains the heroes and any chosen human deck. Random decks are generated again. Returning to the hub should release transient choices and restore the configured defaults for the next setup.

## Compatibility requirements

| Starting state or action | Behaviour to preserve |
| --- | --- |
| No deck data | First Play starts random. Choosing a hero creates no deck, preference or recovery entry. |
| Valid v1 or v2 selection | Play the exact saved composition under either hero. Preserve slot order, copies and IDs. Opening, choosing, playing and replaying must leave all stored bytes alone. A valid v1 selection migrates only on explicit Save Deck. |
| Missing or unresolved selection | Keep the warning and second-press fallback. Do not silently select a valid sibling. Keep unavailable slots in place. A valid selection alongside an unresolved sibling remains playable. |
| Unreadable or missing primary with recovery data | Inspect readable v2 backups from the highest contiguous suffix down, then legacy sources. Recovery choices require explicit selection. Save preserves a damaged v2 primary in a free recovery key or reuses identical bytes. Keep v1 primary and recovery untouched. |
| Unsupported v2 version or excess slots | An unknown version blocks writes and automatic selection even with a readable backup. More than 27 slots is read-only. A valid selected slot in the first 27 can still play. At exactly 27, editing and selecting existing valid slots still work. |
| Edit, Clear Deck or Back | A tile opens a copy. Clear affects the draft. Back leaves the saved slot and selection unchanged. During retired-card review preserve the separate Cancel and Remove & Save controls. |
| Save Deck | Only an explicit successful save selects the destination. Keep [destination limits, confirmation, stale-source checks, backup and readback](Phase-2-deck-compatibility.md#editing-and-recovery). Do not use Save Deck to apply a hero. A failed save keeps the draft open. |

### If persistent choices are requested later

First decide whether the preference belongs to a seat across matches or to an individual deck. A seat preference can live independently of the archive. Isolate it in verification and fall back to the configured default on unknown data. A saved opponent choice must never follow a human deck automatically.

For per-deck persistence, plan a separately versioned archive with stable hero identifiers and explicit treatment of older decks with no choice. A slot number alone can point to different cards after recovery. A card list cannot distinguish two identical decks, which the current archive permits. Keep previous keys readable and unchanged, define rollback when an older client edits v2, and verify migration, interrupted writes and recovery together before shipping. No new fields or keys are needed for the proposed match-only flow.

Keep mixed decks playable. The [verified pool](Phase-3-readiness.md#deck-capacity-and-compatibility) supplies 22 Mage plus Neutral cards or 8 Warrior plus Neutral cards at two copies each. Neither reaches 30. The 15 unidentified cards cannot establish class eligibility.

## Verification and repeatable checks

Four checks passed in a disposable Unity 6000.7.1f1 Editor project. The 165 checked project inputs matched the working tree before and after testing. The copy had its own product name and configuration directory. Tests used dictionaries for all synthetic primary and recovery data.

- [Migration](../../Tools/VerifyDeckMigration.cs) and [compatibility](../../Tools/VerifyDeckCompatibility.cs) exercised 27 slots, ordered IDs, retired copies, backups, interrupted writes, retry and stale sources. [Frontend](../../Tools/VerifyFrontEnd.cs) covered competing transitions, cancellation, collection editing, saved composition, mulligan and a fresh game.
- The additional disposable probe used three slots A, B, B, with the last selected. A and B used two copies each of the first and last 15 active cards respectively. It tested unknown fields, an unresolved sibling, 28 slots, an unsupported version and a damaged primary with v1 and multiple v2 recovery sources. Explicit recovery preserved the original strings.
- Through [VerifyWithDeckPreferences](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L276-L348), the probe cleared A and backed out. Play still used B. Changing the defaults during the transition reproduced the late read. With a corrupt primary, the first Play warned and the second launched random. Returning to the hub reset confirmation. Those interactions left each dictionary unchanged.

The probe and logs are outside Git. Unity Editor Search raised its known startup exception. No personal preferences, new Linux build, full match or visual review were involved.

For the implementation, repeat the transition test with the opposite expectation. The accepted pair must survive later changes. Add double-click, Back, menu reset, invalid choice and stale callback checks. Exercise both starters, both mirrors, manual and AI turns, Play Again and a fresh launch. Compare every primary and recovery string before and after selection. Use [swapped power checks](../../Tools/VerifyPowersAndBattle.cs) and [opening checks](../../Tools/VerifyStartingDecks.cs) to verify each hero, power, button, original portrait and deck.
