# HearthClone — rolling handoff

18 December 2026. Use `git log -1` for the containing main checkpoint.
Previous baseline e83cf5e. Craig requested High for step 1 only, collection
descriptions and stat weight. Stop after push. Stay on High for visual
review. Recommend Ultra and pause before step 2, gem lighting and watermark
contrast, if requested. Replace this document in every main commit.

## Completed

[Matched Unity crops](Docs/Previews/Collection-lettering.png).
DeckCollectionEntry.FitLettering and BookRules adjust Franklin Gothic
spacing and line breaks on visible My Collection copies. The book's
BelweStats material gives attack and health a heavier white stroke at the
existing size and anchors. Tools/InstallCollectionCardFrames.cs reproduces
both materials. Shared fonts, names, card data, search text, mana, rarity,
watermarks, gameplay, mulligan and deck persistence are unchanged.

## Checks and limits

- Compared e83cf5e and current Game view captures of all four pages and
  the Mage filter at 1920 × 1080, plus page one at 1240 × 700 and 1200 × 900.
  Full captures and scratch trials are local in the chat workspace. Only
  the comparison is committed. No new external assets are required.
- Tools/VerifyNativeCollection.cs passed on all 26 cards at both smaller
  sizes. Checks include unchanged parsed wording, no overflow, intact short
  endings, stats and set assignments, filters, navigation, draft and tray
  interactions, camera cleanup and byte-identical saved deck. Unity stopped
  on clean HearthstoneTable with 15 roots, auto tick off, no errors or warnings.
- The line fitting is tuned for this English card pool and TMP. Other
  languages, a standalone build and a full match were not tested. The 15
  prototypes without verified identities still have no gem or set mark.
- Wait for Craig. Review Shieldbearer and Arcane Bolt on page one, Grizzly
  on page two, Mage Pupil and Blizzard on page three. Defer edits to gem
  materials or PrototypeCardSurface until separately requested.

## Local exclusions

Preserve all 12 unrelated files. MenuSequence.asset, Deck_25_mesh.mat,
Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/
TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs remain outside this commit.
