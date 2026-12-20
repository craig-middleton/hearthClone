# HearthClone — rolling handoff

20 December 2026. Use `git log -1` for this main checkpoint. Previous
baseline 2fdade3. Craig chose High for three My Decks refinements only.
Stop after push and wait for Craig. Stay on High for visual review.
Replace this file in every main commit.

## Completed

[Unity before and after](Docs/Previews/Collection-Deck-Trim.png).
NativeCollectionPresentation now draws the original inner shadow over
the browser tiles and shows the reverse face of DeckTrayV3_ScrollBar
when scrolling is unnecessary. The card editor retains its old draw
order and track. The original FlipBlank and FlipScroll endpoint poses
are used without animation. DeckTiles.prefab and InstallCollectionDecks
bind DeckSlotTrim.mat to empty outlines only. Its compatibility shader
narrows the existing texture's soft edges. No new art, scene edits,
deck storage, button, gameplay or match changes.

## Verification and limits

- Reviewed 1920 × 1080 before and after and checked the updated panel
  at 1240 × 700 and 1200 × 900. The full captures, temporary probes
  and local recovery export are external. See chat outputs/Deck-Trim.
- Temporary Play fixtures checked the wooden cover and thumb at 0, 7,
  8 and 27 saved decks, scrolling and clicking the last tile. The actual
  one-deck preference remained byte-identical. Menu content handoffs passed.
- The complete VerifyNativeCollection run exceeded 100 seconds after
  Unity slowed to about one frame per second. Its focused browser checks
  passed separately at both narrow sizes, including shader, shadow order,
  scroll faces, projection, raycasts, New Deck, discard and Back. No full
  suite pass, standalone build, match or exact client shader parity claimed.
- Unity stopped on clean HearthstoneTable, 15 roots, auto tick off, Full HD
  restored, Console zero errors and warnings. For High review inspect the
  upper frame shadow, thin gold trim and smooth right strip against Craig's
  reference. Rerun Tools/VerifyNativeCollection.cs at normal editor speed
  for the broader checks. Use Ultra before complex source reconstruction.

## Local exclusions

All 14 pre-existing files remain outside this commit. Preserve BelweStats.mat,
FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat,
Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/TimeManager.asset,
Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader
and meta, NativeCollectionTurnLibrary.cs and meta, and
Tools/InstallNativeCollectionTurns.cs.
