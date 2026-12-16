# HearthClone — rolling handoff

16 December 2026. Step 2 only, on main after the lighting checkpoint 99e072a.
Use `git log -1` for this commit. Craig requested Ultra for this work. Stop
after pushing. Recommend High for a visual review of the disk and drawer.
Before further complex reconstruction, recommend Ultra and pause for Craig
to change the setting. Overwrite this file in every main commit.

## Changes in this commit

- Tools/InstallNativeStartup.cs binds the desktop PC_Drawer to the same
  TheBox_Top paint as the lid. MenuSequence now has 19 startup slots and
  16 shared box slots. NativeMenuPresentation preserves the drawer's own
  orientation and the desktop pose bones, delay and bounce. It keeps the
  tray hidden until travel begins and hides the unused zero-pack frame.
- The original tabletop leaves a hole for destination content. No painted
  hub backing or hub trigger for the tutorial's inside glow was confirmed.
  NativeMenuLibrary.diskRecess stores a local compatibility inset. Two
  triangles join four original tabletop rim samples using their positions,
  UVs and normals. The inset shares the table's paint, lighting and transform
  on the closed-box startup and collection loading flips. It clears for the
  destination, hub, cancellation and disable. No new artwork or timing.
- No edits to the scene, splash, labels, buttons, deck data, match or shared
  shaders. The low drawer position is the recovered desktop endpoint.
  Pack and Collection faces and shadows remain unbound. Mode labels,
  navigation and collection page-turn work remain separate.

## Verification and limits

Tools/VerifyNativeStartup.cs passed from fresh Play at 1920 × 1080.
Tools/VerifyNativeMenu.cs passed from the hub including loading, preview
clearance, back, cancellation and match entry/return. No full match,
standalone build or live-client parity check. Unity stopped clean on
HearthstoneTable, 15 roots, zero warnings/errors, clock restored and auto
tick off. Temporary 1200 × 900 review restored Full HD.

Tracked screenshot crops are in Docs/Previews/Disk-drawer-comparison.png.
External frames are in this chat's outputs/Disk-drawer. Compare before-58
and after-58 at 0.20 s and before-70 and after-70 at 1.00 s. Extra after
samples cover the reverse flip and 4:3. At 1080p the tray extends to y=1073
and at 900p to y=894. The first moving frame still uses the source lip
geometry. Review these samples before changing anything else. The local
Editor, supplied desktop export, managed code evidence and scratch capture
scripts are external.

## Preserve excluded work

All 11 local files matched their initial SHA-256 checksums. Keep excluded
Deck_25_mesh.mat, Deck_50_mesh.mat and Deck_75_mesh.mat under RecoveredDecks,
ProjectSettings/TimeManager.asset, Assets/_Recovery.meta,
Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader
and NativeCollectionTurnLibrary.cs with their meta files, and
Tools/InstallNativeCollectionTurns.cs.
