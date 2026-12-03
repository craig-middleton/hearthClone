# HearthClone — rolling handoff

3 December2026. Craig requested finish/commit/STOP now. STOP after this checkpoint
and verified push; do not begin another source step. Use git log -1 for containing
commit; previous verified/pushed baseline a2ac564. This SINGLE handoff is overwritten
in SAME main commit. No future push success claimed in this document.

## Completed in this Ultra session

- Source kept-card exit recovered safely from original managed metadata: .5s direct
  move, .25s rotate/scale, outExpo, scaled clock, no arc/per-indexstagger. Original
  client code was never executed/imported. NEW source docs/prep/focused hashed IL:
  Docs/Recovery/Mulligan-kept-card-motion-source.md and Mulligan-transition-source/;
  Tools/PrepareOriginalMulliganTransition.py reads originals as data.
- Keep-all Confirm now animates through NativeCardDrawPresentation owned worldCanvas
  snapshots instead of instantly destroying the row. MulliganComplete false gates
  input/AI/clock/Coin/firstdraw until that .5s phase completes. CardInstance identity,
  hand rebuild rebinds and original ordinary-draw ownership retained. Second-player
  fan reserves futureCoin slot without granting it early. Actual UI endpoints are
  retargeted; source hand anisotropic scale/pre-rotation are not blindly applied.
- Confirm/selection reentry blocked; menu/newmatch cancels before presenter reset;
  stale callbacks cannot restart old games. Replacements/missingpresenter retain
  existing immediate behavior. No invented replacement animations.
- Requested GameView warning fix: selected4K exceeded Unity's128MB renderer budget.
  SetSafeGameViewResolution selects existing FullHD1920x1080, checks clampedfalse,
  and repairs saved reference-fixture restore index. No warning suppression/scene
  render setting change. Exact cause/numericproof: Docs/Recovery/Game-view-size-warning.md.

## Verification actually performed

- Fresh production compilation clean.
- Enhanced VerifyKeptMulliganTransition passed forced3/4starters: identities/counts,
  no prematureCoin/draw/AI/clock, rejectedinput/doubleconfirm/selection, correct final
  hand/decks/Coin, cancellation/restart/stalecallbacks. Native-face projected corners
  at0/.5s, independent sourceoutExpo point at.125s, scaledTime pause passed too.
- VerifyMatchFlowParity(openings) passed BOTH starters and real replacement path.
- Updated VerifyOriginalDrawAndDecks passed firstdraw/refresh continuity/hiddeninput/
  fourcornerhandoff, ordinarydraw EndTurn availability, bothdeckwidgets and restart.
- GameView repair twice: FullHD target, clampedfalse; clear old Console then30live
  repaints again produced0errors/0warnings. No log filtering. Stop afterward.
- Final HearthstoneTable clean/notdirty,14roots; PlaySTOPPED, auto-tickOFF. No fixture
  saved. No new transition screenshot/video before requested stop. No fullmatch,
  build/audio listening/profile/exactvisualparity approval. Earlier glow GPU18/hand
  tests and normal firsttwo-turn captures remain previous-checkpoint evidence.

## Limits / precise next step after resume

Current effort ULTRA explicitly confirmed. No switch request now because Craig asked
stop. Resume source work here without restarting the wholeaudit. Recommend High at
next routine review boundary and pause; Ultra before further complex reconstruction.

This installs ONLY keep-all card phase. Original Coin sequence, source board split/
lights/powerfade and1.5second board wait AFTER optionalCoin handling remain unported.
The callback currently starts game after .5s phase; wholeopening timing is NOT source
parity. Do not add a universal1.5s delay atConfirm (wrong for secondplayer). Details:
Docs/Recovery/Mulligan-kept-card-integration.md. Initialdeal/replacement travel/clips/
audio/full3D hand/hover remain. First resume capture/inspect newkeep-all movement at
actual referenceaspect, then recover next distinctCoin/board/replacement stage.

Other visible gaps: compressed card names,15unresolvedprototypeidentities/duplicate
portraits, native history/lighting. Reference and preceding review:
Docs/Recovery/First-two-turn-visual-review.md; original screenshot
/home/craig-middleton/Pictures/Screenshots/Screenshot From 2026-11-13 13-25-59.png.
Focus firstTWO PLAYERturns includingAI. Screenshot10mana/Warlock/fullboard is visual
reference, not openingrules or mandate tochange class. Original laptop assets ONLY;
no generated replacements/tweens/boardplates. Preserve approved mana/board/source
portraits/framingFOV34.870445/rowanchors and original green shader.

## Workspace and safe continuation

Project /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
Main GitHub https://github.com/craig-middleton/hearthClone.git, GitLFS. Unity6000.6.9f1
open; Hub only if needed. Never SampleAnimation mixed original clips (nativecrash).
Only own safe channel evaluation; never execute original clientmanaged logic.
Source recovery external if-x20/recovery, Desktop exports and Steam install; exact
paths/hashes in source docs. GitHub alone has no Editor/external laptop source access.
Tools/editor_api.py privately reads ignored credentials; never print tokens. Commands
serialize: finish longscripts before anotherAPIcommand/capture; extended scripts also
need extendedHTTPtimeout. Play+auto-tick for tests; stop+auto-tickoff; never savefixtures.
Keep GameView at FullHD; temporary1136x768 reference fitsmemorybudget and must restore
FullHD, not old4K index6. Repair tool can be rerun in any clone's Editor.

## Preserved unrelated/unowned edits — EXCLUDE

Leave untouched/uncommitted:
- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

Intended source/code/tests/tools/docs belong in this checkpoint. No follow-up commit
solely for embedding its hash; verify origin/main hash/LFS before reporting push.
