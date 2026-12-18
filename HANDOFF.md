# HearthClone — rolling handoff

18 December 2026. Use `git log -1` for the containing main checkpoint.
Previous baseline 4ebad30. Craig requested High for the collection arrows
and first-tab clipping only. Stop after the push. Stay on High for visual
review. Recommend Ultra and pause before complex reconstruction. Replace
this document in every main commit.

## Completed

[Matched Unity crops](Docs/Previews/Collection-navigation.png).
NativeCollectionPresentation.PlaceArrow centres both existing arrow meshes
between the projected card rows, including on the two-card final page.
They retain their bone depth and horizontal position at 70% scale. Project
excludes the transparent border from the hit targets. NativeCollectionBook
redistributes the left inset across the class slots at 4:3. The cosmetic
tabs stay fixed and widescreen retains its original tab spacing. No changes
to card visuals, counters, deck data, gameplay, transitions or source assets.

## Checks and limits

- Captured page four before and after at 1920 × 1080 and 1200 × 900, both
  arrows on page two in Full HD and the selected first tab at 4:3. The first
  tab at 1200 × 900 has 9.3 pixels of clearance normally and 7.6 selected.
- Local Unity EventSystem probes at both sizes and 1240 × 700 verified
  forward/back navigation, the first tab near its left edge, the attack
  area's card target and no additions to the draft. After resizing back to
  Full HD, the page-four capture matched the initial corrected frame exactly.
  No deck save, standalone build or full match test. Narrower than 4:3 untested.
- Unity initially clamped the local 4K Game view. Selected the previously
  approved Full HD preset for verification. Stopped on clean HearthstoneTable,
  15 roots, auto tick off, zero errors or warnings. Full captures in the chat's
  outputs/Collection-Navigation, scratch probes, Unity and recovery exports
  are local. Only the comparison is tracked.
- Wait for Craig. For review, inspect both sides of page two, Ancient
  Colossus on page four and the enlarged first class tab at 4:3. Broader
  card details, deck browsing, page turns and transition gaps remain deferred.

## Local exclusions

Preserve all 12 unrelated files. MenuSequence.asset, Deck_25_mesh.mat,
Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/
TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs remain outside this commit.
