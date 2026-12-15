# HearthClone — rolling handoff

15 December 2026 · Approved mid-gold opening title and local Game view repair.
Use `git log -1` to identify the containing checkpoint. The previous verified
baseline was 97cfdae.

Craig chose mid gold after reviewing the C and L at High. Keep High for visual
review and small fixes. Recommend Ultra and pause before complex recovery.
Craig controls the setting. Stop at this checkpoint unless Craig requests more.

## Included in this commit

- MenuSequence uses the separate transparent TavernTitleMidGold.png in
  Assets/_Project/Art/NativeMenu. The approved image-generated C and L with
  their surrounding bevel replace S and T. The original registration mark
  is absent from the new title. This is a specific exception for the logo.
  The original TavernTitle.png is unchanged. No new motion, door artwork,
  glow changes or additional screen overlays.
- Tools/InstallNativeTavern.cs binds the approved atlas on reinstall.
  Tools/VerifyNativeStartup.cs now checks its path. Tools/PrepareNativeTavern.py
  regenerates the source atlases from the external desktop export. It does
  not create or overwrite the approved version. For a full reinstall, run
  InstallNativeTavern after InstallNativeMenu and InstallNativeStartup.
  Serialize Tools/editor_api.py calls and only change Assets in clean Edit.
- Matched Unity captures at 1240 × 700 and 0.70 seconds
  [before](Docs/Previews/Tavern-title-0700.png) and
  [after](Docs/Previews/HearthClone-mid-gold.png). No gameplay, match,
  mulligan, Coin, layering, deck data or other menu changes.

## Tests and local state

- An initial run missed the first pulse check. On fresh Play the same
  timing assertions passed at 1240 × 700 and 1920 × 1080, including both
  spirals, light planes, fade, pause, input gates, 18 slots, box effects and
  hub restoration. A 960 × 720 check confirmed title framing, alpha 0.216
  at 0.30 seconds, interrupted cleanup and no replay on re-enable.
- The local 4K UHD Game view exceeded the budget Unity computed from 128 MB
  reported graphics memory. Tools/SetSafeGameViewResolution.cs selected Full HD
  before taking temporary captures. After restoring the view, Unity reported
  1920 × 1080 unclamped, including 30 repaints. Saved the fitted zoom and
  selection in the ignored local layout. No player settings or log filters
  changed. Restart persistence was not tested. If the warning returns,
  check the active preset before capturing and restore Full HD with that tool.
- Stopped on clean HearthstoneTable, 15 roots, time scale 1, capture delta 0,
  auto-tick off, zero errors and warnings. No standalone or match run.
- The installed client, export and Unity session are local. This chat's
  outputs/Logo-proof/HearthClone-balanced-gold.png, work/PackApprovedTitle.cs
  and further captures in outputs/Opening-screen are external. The atlas
  and matched after capture are in Git LFS. The atlas was resampled from
  the approved proof, so small edge differences are possible.
- For a requested visual review, compare the 0.70 second frame and Full HD
  capture against the approved proof. No further reconstruction was started.

## Preserve excluded work

Leave ProjectSettings/TimeManager.asset, SourceCollectionPageTurn.shader
and NativeCollectionTurnLibrary.cs with both meta files, and
Tools/InstallNativeCollectionTurns.cs untouched. Preserve the standing exclusions.

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

Overwrite this HANDOFF.md with every main commit. Stage only intended paths
and verify the remote after pushing.
