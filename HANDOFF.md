# HearthClone — rolling handoff

17 December 2026. Use `git log -1` for this main checkpoint. The previous
baseline is 3fb7979, the classic box. Craig moved focus to the screen that
opens from My Collection. The last confirmed setting is High. Stay on High
for visual review and small changes. Recommend Ultra and wait before complex
card rendering or page reconstruction. Craig controls the setting. Replace
this file in every main commit.

## My Collection

NativeCollectionPresentation refreshes canvas scale before projecting a
resized layout. Clear and its input moved from below the count to the footer,
beside Save Deck. NativeCollectionWorldContent reuses the original button
frame, gives the tray its My Deck caption and empty instruction, keeps
selected names readable over portraits, and shows the current page below
the card counts. The existing crafting bottle is hidden on this screen.

The compatibility material for PageA and Tools/InstallNativeCollection.cs
use the original paint with a white multiplier and 0.5 alpha cutout. This
is an unlit presentation choice. No original source files, scene, card
prefabs, deck storage, gameplay or classic box changes. No scene reinstall
needed. See [the comparison](Docs/Previews/My-Collection-comparison.png).
The full Unity captures are local in this chat's outputs/Collection-review.
Unity, external exports and the complete source evidence are local.

## Verification

- Fresh Play captures at 1920 × 1080 with empty, five-card and 30-card
  drafts and a second page. The full draft image matched byte for byte
  after resizing to 1200 × 900 and back with the collection open.
- Tools/VerifyNativeCollection.cs passed at 1240 × 700 and 1200 × 900,
  including the new tray and page text, Clear hit position, card clicks,
  row removal, scrolling, paging and saved deck preservation.
- Tools/VerifyMenuContentHandoffs.cs passed at 1920 × 1080 including
  pause, cancellation, return, cleanup and unchanged saved bytes. No
  new saved deck written, standalone build or full match tested.
- Restored the view and clock. Unity stopped on clean HearthstoneTable,
  15 roots, auto tick off, no warnings or errors.

## Next review

Review the selection screen with Craig before deeper reconstruction.
The existing card faces, attack and health ornament edges, page turns,
tabs and filters were outside this readability pass. The black bands
seen briefly behind the closing box during the earlier classic box review
remain a separate issue. For further collection work inspect
NativeCollectionWorldContent.cs and NativeCollectionPresentation.cs first.
Keep match presentation isolated and preserve original-assets-only rules.

## Excluded local changes

The 12 files present before this work remained identical by SHA-256.
Preserve NativeMenu/MenuSequence.asset (including the local text material
value), Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat,
Assets/_Recovery.meta, ProjectSettings/TimeManager.asset,
Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader
and its meta, NativeCollectionTurnLibrary.cs and its meta, and
Tools/InstallNativeCollectionTurns.cs. None are part of this checkpoint.
