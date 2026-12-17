# HearthClone — rolling handoff

17 December 2026. Use `git log -1` for this main checkpoint. Previous
baseline 377b033. Craig requested Ultra for My Collection card rendering
only and reported low credits. Stop after push. Recommend High for the
next visual review. Wait for Craig before any further reconstruction.
Replace this document in every main commit.

## Completed

Tools/InstallCollectionCardFrames.cs imports five byte-identical original
PNGs from RecoveredInterface with independent settings in NativeCollection/
CardFrames. Disabling alpha-as-transparency preserves the metal sword and
droplet colours beneath the effect masks. Uncompressed mipmaps filter the
minion and spell frame paint and banner. DeckCollectionEntry.prefab binds
these copies. NativeCollectionWorldContent uses private card libraries on
the visible book clones, keeps original materials and uses the original
school plaque and anchor for spells with a school. No shared card, match,
mulligan, game logic, saved deck or menu changes.

## Checks and limits

- Captured all four pages before and after in Full HD Unity. Inspected
  minion and spell frames, sword, health and school plaque. All five PNGs
  compared byte-for-byte with their originals. See the [matched crops](Docs/Previews/Collection-card-frames.png).
  Full frames in this chat's outputs/Collection-cards are local.
- Tools/VerifyNativeCollection.cs passed at 1240 × 700 and 1200 × 900,
  including clicks, scrolling, navigation and unchanged saved bytes.
  Unity stopped clean on HearthstoneTable, 15 roots, auto tick off and
  zero warnings or errors. No standalone build or full match tested.
- Next review the frame edges at normal scale, especially on smaller
  screens. The original projected geometry can still show pixel steps.
  Page turns, filters and the black bands during box return remain separate.

## Local exclusions

All 12 pre-existing files are excluded. Preserve MenuSequence.asset,
Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta,
ProjectSettings/TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs. Local Unity and full
external exports are outside Git.
