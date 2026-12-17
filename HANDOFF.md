# HearthClone — rolling handoff

17 December 2026. Use `git log -1` for this main checkpoint. Previous baseline
52c6dc5. Craig requested High for the My Collection copy badges only. Stop
after the push. Stay on High for visual review or a small positioning fix.
Recommend Ultra and pause before complex source reconstruction. Replace
this file in each main commit.

## Completed

[Unity comparison](Docs/Previews/Collection-copy-badges.png). In
NativeCollectionBook.Decorate the existing ArrowsCardCounts rim is taller
and lighter. Regular Belwe with softer brown ink sits higher inside the
frame. The local card shadow draws over its upper edge using canvas order.
The count remains the number of remaining copies in the draft. No changes
to the shared prefab, deck data, filters, gameplay, arrows or transitions.

## Verification and limits

- Compared page one before and after at 1920 × 1080 against Craig's supplied
  screenshot normalized to the same size. This is a visual match with a
  compatibility material. Outside the badge regions, the largest channel
  difference was one level out of 255 near the heading.
- Three simulated card clicks in a temporary draft produced x0, x1 and x2.
  Checked all eight visible labels against the input entries at 1920 × 1080,
  1240 × 700 and 1200 × 900. No clipping or badge raycast targets. No save,
  full match test or standalone build. Unity stopped on clean HearthstoneTable,
  15 roots, auto tick off, zero errors or warnings. Unity, the reference image,
  complete recovery exports and outputs/Collection-Badges are local.
- Next, wait for Craig. Previous review identified the page-four left arrow
  touching the attack rim and the first tab cropped at 4:3. Inspect
  NativeCollectionPresentation and NativeCollectionBook.Refresh if requested.
  Class data gaps, multi-deck browsing, page turns and transition gaps remain
  separate work.

## Local exclusions

Preserve all 12 unrelated files. MenuSequence.asset, Deck_25_mesh.mat,
Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/
TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs remain outside this commit.
