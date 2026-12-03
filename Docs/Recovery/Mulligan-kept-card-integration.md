# Kept-card exit integration checkpoint

3 December2026. Craig authorised Ultra, then explicitly asked to finish/commit/stop.
This step installs only the original keep-all card movement. It is not a completed
mulligan/opening reconstruction. See Mulligan-kept-card-motion-source.md and its
focused hashed IL evidence for original .5second move/.25second rotation-scale,
easeOutExpo, scaled-time clock and lack of stagger/arcs.

## Installed behavior

Confirm with no selected replacements accepts once and disables selection/Confirm.
MulliganComplete stays false while original-style kept cards travel. Native draw's
owned worldCanvas snapshots follow the source straight movement, shortest-axis
Euler rotation and scale timing. Actual visible overlay poses retarget both ends;
this intentionally retains current UI composition/hand fan rather than applying
source world actor scale (.62,.125,.62) or pre-rotationZ352.5 to flattened UI.
Source start/end shape corner continuity is checked independently.

Existing hand views are hidden/input-blocked during travel and rebound by real
CardInstance identity. For a human second player, the fan reserves one later Coin
slot without creating/granting a model Coin. Completion restores/destroys owned
snapshots, then the existing callback grants second-only Coin, starts the first
real draw/AI/clock and refreshes. Only this opening phase is globally busy; ordinary
successful deck draws remain independent and do not lock EndTurn/other cards.

Menu/newmatch cancels controller completion BEFORE resetting presenters. Stale
callbacks are inert, and all snapshots/hidden groups are released. Replacement
selections retain their existing immediate path; no substitute replacement motion
was invented. Missing presenter/camera falls back to that existing instant behavior.

## Limits

The .5second callback finishes the kept-card phase only. The original subsequent
Coin handling, native board split/lights/power fade and Coin-dependent1.5second
board wait are NOT installed. Starting the gameplay callback after this one phase
is a disclosed integration boundary; overall source opening duration is not matched.
Applying1.5seconds universally from Confirm would misread the original second-player
sequence. Initial deal, replacement clips/travel/audio, full3D hand/materials and
card-name/identity gaps remain. No visual screenshot/video of this new transition
was captured before Craig requested stop; do not claim visual approval.

## Actual checks

Fresh production compilation clean. VerifyKeptMulliganTransition passed both forced
starters/three-four kept identities, deferred Coin/draw/AI/clock, input/selection/
Confirm reentry rejection, exact final counts, menu/cancel/restart/stale callbacks.
Enhanced check also passed source face screen-corners at ages0/.5, independently
transcribed outExpo position at .125, and TimeScale0 pause. VerifyMatchFlowParity
(openings) passed both starters and the real replacement case; existing verifier
now waits for keep-all phase before final counts. Updated VerifyOriginalDrawAndDecks
passed firstdraw, refresh continuity, hidden-card input, fourcorner handoff, ordinary
draw EndTurn availability, both deck thickness widgets, menu and restart. Other
older verifiers with immediate Confirm assumptions need the same phase await before
being interpreted. No fullmatch/build/audio/profile/fullvisualparity claim.
