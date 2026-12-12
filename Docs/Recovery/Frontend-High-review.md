# Frontend High review — 12 December 2026

Reviewed the working menu checkpointad7d0df with Coin repaireb46eef preserved.
This pass finds visible/input defects; it does not certify a completed Hearthstone
frontend. Original installed/Desktop assets remain the required source.

## Actual review

Nine new actual Game-view samples, with normal menu flow and no saved scene fixture:
1240x700 startup(.7137s), camera intro(3.5144s), ready hub(startup5.5054s + drawer
transition1.0003s), original hover(.1s), collection leave(.2165s) and collection;
1200x900 collection, return(.2079s) and settled hub. Source time was frozen to capture
each phase, then resumed. These are phase samples, not realtime video/speed parity.

The populated collection is a temporary five-card UNSAVED draft. No save action
was used for that preview. Saved preference restoration/exact deck composition was
separately verified by VerifyFrontEnd. All nine local captures are under this chat's
outputs/Frontend-High-review. Four representative images are tracked below.

## Findings and order of work

| Priority | Finding | Evidence / next action |
| --- | --- | --- |
| Fixed | Clicking visible My Collection text misses its parent button | At1240x700 label(831.21,52.35), icon button centre(833.58,105.61); label hit returned none. Source-positioned label had raycastTarget false and extended beyond model hitbox. Enable its own Graphic raycast so events bubble to existing Button. No pose/layout/motion change. After fix, same1200x900 label point hits Label and parent-button pointer click opens collection. |
| 1 | Door opening/return exposes an empty black interior | Leave at.2165s and return at.2079s show it. FrontEndController activates destination only after leave completion and hides collection at return entry. Source scene readiness/content-under-box and backside/material bindings need audit before reconstruction. Do not cover the gap with an invented plate or adjust source door timing to conceal it. |
| 2 | Narrow collection has large black gaps above/below its book | Actual1200x900 capture. Existing FOV/Expand adapter and original alternate-aspect camera/backdrop inputs need source reconstruction. The current fit is functional, not original framing approval. |
| 3 | Separate original Play/deck-selection screen remains absent | Current Play goes directly to selected/random-deck match after OPEN. Export has TournamentTrayV2.prefab and tournament_screen_select_hero.prefab candidates, but neither establishes a complete selection hierarchy/flow. Audit source references and dependencies next. |
| 4 | Main-menu slots are unlabelled, drawer label small/low | Original mode text/state/font bindings remain incomplete. Additional mode functionality is absent. Recover original labels and enabled/disabled presentation without fabricating routes. |
| 5 | Deck-row names cross bright portrait art; Clear/count footer crowded | Original portrait gradient/mask, text/shadow metrics and control presentation are incomplete. Use original shader/text evidence rather than add arbitrary dark plates, tints or art offsets. |
| 6 | Startup and surfaces lack original effect richness | Unsupported haze/motes/highlight/scrolling/lit material paths remain disabled/partial. Camera and state motion alone do not restore those effects. |

Original collection cover and captured page-turn sequence remain explicit gaps.
No source reconstruction was attempted in this High pass. Filename searches found
no complete CollectionBookCover prefab in the existing export (only the unrelated
Bacon_CollectionBookCoverBG); that is not evidence of absence from the installation.

## Small input correction

NativeMenuPresentation now enables raycasts for labels having an explicit source
text anchor. Their pointer events bubble to the existing parent Button, whose action
and transition gates are unchanged. Labels inside ordinary mesh-bound controls
retain their previous behavior. No hitbox enlargement, source movement, tween,
geometry, shader, saved-deck or match presentation change.

VerifyNativeMenu now raycasts both model centre and label centre, then enters the
collection by dispatching the pointer click from the actual label through its
parent hierarchy. This catches the demonstrated defect rather than testing a direct
Button.onClick shortcut.

## Verification and limits

Fresh compilation passed. VerifyNativeMenu passed at actual1920x1080 with fresh
startup clock/pause observed, and again at1200x900 with startup already completed.
Both cover label/model raycasts, label-routed navigation, original motion, scaled
leave/pause, direct/conflicting action rejection, cancellation and repeated menu/
collection/match lifecycle. VerifyFrontEnd passed exact preference restoration,
save/load/composition/count/copy limits, input/reset gates and fresh match entry.
These are focused frontend tests; older match suites were not unnecessarily rerun
for a label raycast flag. Coin/moving/card/core/shared prefab production files are
unchanged fromeb46eef.

Final scene clean15roots, Play stopped, auto-tick off, TimeScale1, prior safeFullHD
restored and temporary sizes removed. Console ground truth0errors0warnings; no
manual diagnostic clearing. No audio listening, full manual match, build,
performance or current-client pixel equivalence claim.

## Next effort boundary

Recommend ULTRA and pause before dependent work, per Craig's standing effort rule.
First reconstruct the source content/readiness/backdrop order under opening and
closing doors, then the source aspect handling and Play/deck-selection dependencies.
Cover/page turns and material/text fidelity follow. Recover original assets and
behavior; do not mask the missing source setup with invented art or motion.

![Startup sample](../Previews/Frontend-High-startup.png)

![Settled hub](../Previews/Frontend-High-hub.png)

![Empty interior during opening](../Previews/Frontend-High-leave.png)

![Narrow collection framing](../Previews/Frontend-High-narrow.png)
