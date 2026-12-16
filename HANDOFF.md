# HearthClone — rolling handoff

16 December 2026. Step 3 only. Use `git log -1` for this checkpoint on main.
Previous baseline 7c0525f. Craig requested Ultra for this work and a stop
after the push. Recommend High for visual review of the three rows.
Pause before any further complex recovery and recommend Ultra. Craig
controls the setting. Overwrite this file in every main commit.

## What changed

NativeMenuPresentation.BindModeLabels restores Battlegrounds, Arena and
Modes on the existing disk meshes. Each uses the original Text anchor and
rectangle under its own visual. The label template comes from the first
row's Belwe font and outlined material. No new art, motion or scene install.
All three captions follow hub readiness, stay outside the two interactive
slots and have no raycasts, game modes or navigation. English only.
The lettering matches the existing Play label via TextMeshPro. Original
client text colour and rasterization parity are unverified. The blue disk
inset, drawer, splash, Play, Collection, match and saves are unchanged.

## Checked in Unity

- Fresh Play at 1920 × 1080 passed Tools/VerifyNativeStartup.cs and,
  in a separate run, the expanded Tools/VerifyNativeMenu.cs including
  captions, input gates, pause, collection/back, cancel and match entry/return.
  The latter also passed from an already open hub.
- Checked before/after at 1920 × 1080, 1240 × 700 and 1200 × 900. The
  settled captures differ only in the three lettering areas. See
  [the comparison](Docs/Previews/Menu-rows-comparison.png). Full frames
  are external in this chat's outputs/Menu-rows. The supplied box export,
  installed English tables, source analysis and Unity are local.
- Restored the Full HD view and clock. Unity stopped clean on HearthstoneTable,
  15 roots, auto tick off and zero warnings or errors. No standalone build,
  full match or saved deck round-trip test in this step.

## Next boundary

Stop for Craig's review. If requested later, the drawer Pack and Collection
faces and shadows still need separate attention in Tools/InstallNativeMenu.cs
and TheBox. No drawer work or new mode actions in this commit.

## Excluded work

Preserve all 11 local files outside the commit. These are Deck_25_mesh.mat,
Deck_50_mesh.mat and Deck_75_mesh.mat in RecoveredDecks, Assets/_Recovery.meta,
Docs/Previews/Native-hero-powers-first.png, ProjectSettings/TimeManager.asset,
SourceCollectionPageTurn.shader and NativeCollectionTurnLibrary.cs with
their meta files, and Tools/InstallNativeCollectionTurns.cs.
