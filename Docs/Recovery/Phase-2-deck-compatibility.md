# Phase 2 batch 4 — saved decks and active cards

Based on `6b4089b`. The playable roster remains 26 cards, including all 15 prototypes. The [candidate list](Phase-2-replacement-design.md) is still a proposal. This batch implements the support needed to change availability without redirecting existing deck IDs.

## Which cards the game uses

| Operation | Membership | Behaviour |
| --- | --- | --- |
| Load v1 or v2, edit an existing slot, start a saved match | Full catalogue | Preserve exact references and order. The separate Coin is never a deck card. |
| Book, search, class totals, first click and new additions | Active cards | A retired card stays in the tray if already saved. Removing it cannot add another copy to the book. |
| Random player, opponent and replay | Active cards for every generated deck | Check the supply of 30 regular cards before resetting a match. Play Again reuses a selected human deck. |
| Save | Destination slot plus active cards | Each retired ID can retain at most its own saved quantity. A new slot has no allowance. |

[EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) passes the authored `cardPool` and `activeCardPool` to one [CardDatabase](../../Assets/_Project/Scripts/Cards/CardDatabase.cs). HearthstoneTable and NativeBoardStudy list the same 26 references in the original order in both fields. The historical standalone TestScene has no frontend and keeps its original pool.

An explicit active list must be nonempty, contain unique catalogue references and exclude the Coin. Missing artwork, invalid minion or spell data, and catalogue identity conflicts prevent activation. A rejected list yields no active cards. It never enables the entire catalogue as a fallback. The archive can still resolve unique IDs for inspection. There is no live replacement service. Reject a failed build and retain the previous approved release. On rollback, retain definitions for all published IDs even if some leave the active list.

## Editing and recovery

[DeckSelection](../../Assets/_Project/Scripts/Cards/DeckSelection.cs) restores an existing slot in one operation. The tray includes its retained copies even if a filter returns no results. Back discards draft edits. Clear Deck leaves the saved slot untouched. Saving an unchanged deck still selects it at the 27-slot limit.

When an edit would remove retired copies, **Save Deck** first shows the exact names and quantities in the scrollable **Cards to remove** tray. The draft is held while the tray is open. **Cancel** or Back returns to the draft. **Remove & Save** uses the other button, so pressing Save twice cannot approve the loss. This review never appears on today's all-active roster.

[DeckArchive](../../Assets/_Project/Scripts/Cards/DeckArchive.cs) checks the destination slot, archive snapshot and ordered draft again. A changed selection, stale source, unconfirmed removal or excess copy is rejected. It preserves the complete v2 primary in the next free recovery key before saving a removal, verifies the backup by reading it back and reuses identical bytes on retry. It checks the primary readback before publishing the new selection. A v1 migration keeps the original v1 primary and recovery keys. The v2 format and recovery key names are unchanged. These checks do not make PlayerPrefs transactional or protect against disk failure.

## Verification recipe

Use a disposable copy with a unique product name and isolated preferences. Do not regenerate the scenes. Use the normal all-active copy for [database](../../Tools/VerifyCardDatabase.cs), [migration](../../Tools/VerifyDeckMigration.cs), [archive compatibility](../../Tools/VerifyDeckCompatibility.cs), [collection](../../Tools/VerifyNativeCollection.cs), [frontend](../../Tools/VerifyFrontEnd.cs), starting deck, opening and moving-card checks. Keep the frozen 26 v1 aliases and permanent IDs intact. The archive fixture adds 15 temporary same-name clones with independent IDs, then exercises 41 catalogue entries, 26 active cards and the maximum 27 saved slots using in-memory data.

For [VerifyRetiredDecks](../../Tools/VerifyRetiredDecks.cs), use a separate test configuration in the disposable HearthstoneTable scene. Before Play mode, leave `cardPool` intact and put only its last 15 references, in order, in `activeCardPool`. This deliberately hides the first 11 cards, including Fireball, to test search, class counts and direct calls. At two copies each the opponent must use exactly the 15 remaining cards twice. The fixture loads a synthetic 30-card slot, cancels a multi-card review, confirms a single removal, checks original recovery bytes and plays the saved composition. Restore the disposable scene from the all-active version before building the normal player.

Before a future retirement, update the active release expectation, check every added ID and binding, and run both configurations again. For real content admission, follow the [nine-phase roadmap](../ROADMAP.md).
