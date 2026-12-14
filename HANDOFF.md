# HearthClone — rolling handoff

14 December 2026 · Tavern splash only · Use `git log -1` for this checkpoint.

Craig requested Ultra for step 1 only. Stop after the main push. High is
appropriate for a later visual review. Recommend Ultra and pause before further
complex reconstruction. Craig controls the setting. Baseline 4d0bb3a is the
previous closed-box checkpoint.

## What changed

The first startup shows the original tavern doors, then fades to the existing
box. NativeMenuPresentation uses a temporary overlay with the top 1024 × 576
of TavernDoors.png, centre cropped to fill. It holds the box camera at frame
zero, blocks menu actions and removes the overlay on fade completion or disable.
The live box effects can run underneath. No changes to match, mulligan, Coin,
moving cards, decks, collection or hub content.

MenuSequence.asset references the unmodified desktop Texture2D/LoadingScreen.png
export as TavernDoors.png. Tools/InstallNativeTavern.cs restores that binding
in clean stopped Edit after InstallNativeMenu and InstallNativeStartup.
The installed SplashScreen.Job_AnimateStartupSequence waits 2 seconds after
the logo job. Job_FadeOutSplashscreen uses 0.5 seconds and ease 21. The local
sequence starts at the hold and uses those timings. The separate logo job,
two glows, client loading gates and exact scene synchronization are unresolved.
No evidence of a physical door swing was found in this sequence. No substitute
motion was added. Desktop export, installed client and work/tavern-il.txt
remain local. The PNG, importer, binding, scripts and new capture are included.

## Verification and limits

- Unity Game view at 1240 × 700 from BeginIntro replay, 0.70 seconds each.
  [Before](Docs/Previews/Opening-0700-after.png) and [after](Docs/Previews/Tavern-opening.png).
- Tools/VerifyNativeStartup.cs passed fresh Play through splash framing, pause,
  blocked actions, fade, overlay removal, 18 box slots, motes, camera, haze
  and hub input restoration. Two obsolete object lookup diagnostics in the
  test were corrected and compile checked. VerifyNativeMenu was compile checked
  only. No standalone build, other aspect ratios, gameplay or matching client
  capture tested. No errors or warnings in Play. Two warnings after viewport
  restoration. Stopped clean HearthstoneTable, 15 roots, auto-tick off,
  capture delta 0, scale 1. Serialize Editor calls and never edit Assets in Play.
- If requested, compare the door and fade against a same-build reference.
  Inspect LogoAnimation and the two SplashScreen glow bindings before adding
  anything. Leave unrelated collection work alone.

## Excluded local files

Preserve ProjectSettings/TimeManager.asset, SourceCollectionPageTurn.shader
and NativeCollectionTurnLibrary.cs with their meta files, and
Tools/InstallNativeCollectionTurns.cs. Also preserve these four exclusions.

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

Overwrite HANDOFF.md in every main commit. Stage intended files only and verify
the remote after pushing.
