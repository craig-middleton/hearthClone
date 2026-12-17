# HearthClone — rolling handoff

17 December 2026. Use `git log -1` for this checkpoint on main. Prior baseline
d5f06f8. Craig requested Ultra for step 1 only. Stop after pushing. Recommend
High for visual review of the book against the supplied desktop screenshot.
Wait for Craig before starting another step. Replace this document in every
main commit.

## Completed

- [My Collection before and after](Docs/Previews/Collection-book.png).
  NativeCollectionBook activates the original class tabs, header, mana rail,
  search panel and empty state. Four ManaSort meshes, existing gem and paint,
  count frames, card shadows and a local page exposure adjustment complete
  the book pass. The two footer actions are Clear Deck and Save Deck.
- FrontEndController filters the sorted library by class, 0 through 7+ mana
  and case-insensitive name or rules text. Click a selected tab or cost again
  to clear it. The X clears text. Reopening clears filters. The draft and
  validation still use the full pool. No changes to card data, saved format,
  match, mulligan, arrows, page turns or door transitions.
- Tools/InstallCollectionBook.cs binds ten loose assets in HearthstoneTable.
  Use it after a fresh stage installation. The four meshes match the local
  Collection-source export byte for byte. Original paint is used with custom
  compatibility rendering and layout. The supplied reference is not an overlay.

## Checks and limits

- Tools/VerifyNativeCollection.cs passed in Unity at 1240 × 700 and 1200 × 900.
  Covered 12 tab and eight mana targets, combined filters, search and reset,
  empty state, copies, pagination, tray scrolling and removal, camera cleanup
  and unchanged saved deck bytes. Additional Full HD captures include a
  filtered 30-card draft with Save Deck enabled. TMP key events for "frost"
  found Frostbolt. Reopening returned to page one unfiltered. No write to
  saved decks, full match test or standalone build in this pass.
- Unity stopped on clean HearthstoneTable, 15 roots, auto tick off, zero
  errors and warnings. The full captures in this chat's outputs/Collection-Book,
  Craig's screenshot, Unity and the complete local export are outside Git.
- Only seven Mage and four Neutral cards have verified class IDs. All 15
  unclassified prototypes remain in the unfiltered pool. The red counts use
  known cards, not account inventory. Other classes show No matches. Four
  gold cosmetic tabs are visual only. The single-deck editor remains in place.
  No set picker, crafting, currency bar or multiple-deck browser.
- Next review the tabs, parchment, copy counts and footer at normal scale.
  The earlier arrow overlap on page four, page turns and black transition
  gaps are separate, deferred tasks.

## Local exclusions

Preserve all 12 unrelated files. MenuSequence.asset, Deck_25_mesh.mat,
Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/
TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs remain outside this commit.
