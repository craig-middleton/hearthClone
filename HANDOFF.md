# HearthClone — rolling handoff

15 December 2026 · Tavern title and glow only · Use `git log -1` for the
containing checkpoint. The verified starting point was d2267a4.

Craig requested Ultra for the animated English title and glows, matched
screenshots, a commit to main and a verified push. Stop there. High is
appropriate for the next visual review. Recommend Ultra and pause before
further complex reconstruction. Craig controls the setting.

## Included

NativeMenuPresentation now draws the original English title, two staggered
spiral glows and the warm light at the top and bottom of the existing doors.
The title fades in over 0.5 seconds with cubic easing. The two-second hold
and half-second linear exit follow. Glow1 and Glow2 peak at 1 and 2 seconds.
The box camera starts after the three-second splash. The overlay is removed
on exit or disable. No changes to the box artwork, hub, collection, match,
mulligan, Coin, card layering, gameplay or deck data.

Tools/PrepareNativeTavern.py reads the supplied Box-complete-source export
under the external recovery directory. It projects the English quad and four
light quads from their original transforms and atlas coordinates. The PNGs
match the decoded RGBA pixels in the desktop export. Run this preparation
only to regenerate the inputs. The three atlases, Docs/Recovery/TavernLayers.json,
MenuSequence bindings and two additive materials are in the checkpoint.
Tools/InstallNativeTavern.cs can rebind them in clean stopped Edit without
the external export. Run it after InstallNativeMenu and InstallNativeStartup
when rebuilding the whole menu. Never modify Assets in Play. Serialize
Tools/editor_api.py calls and keep credentials private.

## Verification and limits

- Unity Game view at 1240 × 700. Fixed-step BeginIntro replay at 0.70 seconds
  [before](Docs/Previews/Tavern-opening.png) and [after](Docs/Previews/Tavern-title-0700.png).
  Also [fade-in at 0.30](Docs/Previews/Tavern-title-0300.png) and
  [second pulse at 2.00](Docs/Previews/Tavern-title-2000.png).
- Tools/VerifyNativeStartup.cs passed fresh Play through both glows, title,
  light planes, pause, blocked input, fade and cleanup, then box camera, 18
  slots, haze, motes and hub restoration. No errors or warnings in Play.
  A separate 960 × 720 check measured the title within the viewport, verified
  alpha 0.216 at 0.30 s, disabled the component mid-splash and confirmed
  destruction of all six images and no replay on re-enable.
- Repeating preparation and installation preserved the hashes of all inputs
  and MenuSequence after whitespace normalization. Unity stopped on clean
  HearthstoneTable with 15 roots, auto-tick off, time scale 1 and capture
  delta 0. Two GameView size reduction warnings on viewport restoration.
- Rendering uses the project additive shader adapter and Unity UI. Glows
  are registered to the existing 16:9 doors via the source wide mesh.
  The local clock starts the title and glow sequence together. Client
  network waits, exact brightness and timing against a matching build remain
  unverified. No standalone, ultrawide or gameplay run. If requested next,
  compare the 0.30, 0.70 and 2.00 second captures with a matching recording.
  Look at the spiral alignment and fade before considering further changes.
- The installed client, full export, editor and chat work/title-timing.txt,
  work/tavern-il.txt, work/TitleFrame.cs and work/CheckTitleStop.cs are local.
  They are not supplied by a GitHub checkout.

## Preserve excluded local files

Keep ProjectSettings/TimeManager.asset, SourceCollectionPageTurn.shader and
NativeCollectionTurnLibrary.cs with both meta files, Tools/InstallNativeCollectionTurns.cs,
and the four standing exclusions out of this checkpoint.

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

Overwrite this single HANDOFF.md with every main commit. Stage intended
files only and verify the remote after pushing.
