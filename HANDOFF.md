# HearthClone — rolling handoff

13 December 2026: source collection scene order and desktop camera checkpoint.
Use git log -1 for containing commit. Previously verified pushed baseline e9b901d
High frontend review/label click, eb46eef Coin repair, ad7d0df initial menu rebuild.

## Priority / effort boundary

Startup/intro/main menu/Play-deck selection/collection/buttons/transitions remain
Craig's priority, replacing deferred translucent card-edge investigation. Craig
continued after Ultra recommendation; actual effort setting cannot be inspected or
changed by agent. This source checkpoint is complete. Recommend HIGH and pause for
visual review of doors/narrow framing. Recommend ULTRA and pause again before
complex original Play-selector, cover/page-compositor or shader reconstruction.
Preserve this reminder across compaction. Original installed/Desktop assets only.

## Completed / architecture

Read Docs/Recovery/Menu-content-handoffs.md and Menu-transition-source first.
Original SceneMgr/Box IL proves HUB->LOADING(disk only .1+.17s; camera/drawer ignored)
->collection ready->source .15s loaded delay->OPEN. Original OPEN door.35s/camera.7s/
desktopdrawer1s curves/poses remain. Source return retains collection until all box
motion completes; no hub/collection loading fade. Implemented that order with local
synchronous world-content readiness, not original streamed CardVisual readiness.

NativeMenuPresentation has explicit phases and return completion. Collection preview
keeps existing world book/page/tray beneath moving doors, disabling its duplicate
TheBox/camera. Overlay deck screen stays inactive until OPEN finishes. On return
its world geometry remains until source HUB_WITH_DRAWER settles. Generation locks,
cancellation, repeated ShowMenu and frontend disable clean detached roots. Hidden
Add/Remove/Save/Clear/paging reject mutation. Return callback attaches to the existing
OnEnable transition once, avoiding doubled source sounds. Play remains its prior
OPEN->existing match adapter; missing selector is not filled with an early match.

Desktop source uses fixed vertical FOV20.7 and normal state bones. Phone-only
alternate aspect bones were not repurposed. Removed custom16:9 Expand FOV from menu
and collection. Source TableTop art/mesh/material already exists; no missing backside
asset was established. No replacement art/tween/plate/stretch/source-pose adjustment.

Final scene edit is ONE backgroundRoot reference. Installer reproduction was exercised
then regenerated scene/row file-ID churn removed. No shared prefab, match/core/
mulligan/moving-card production edits. NativeMenuLibrary/config/generator retain
source collectionReadyDelay .15; InstallNativeCollection authors background reference.

## Actual verification / limits

Fresh production compile passed. VerifyMenuContentHandoffs passed1240x700 then1200x900:
loading/ready/OPEN/return order, pause, ignored loading camera/drawer, single source
camera/box, hidden UI/input, direct mutation gates, cancellation in each entry phase,
repeated return, frontend disable and saved bytes. First fixture assumptions/cold
readiness timeout corrected/disclosed in Menu-content-handoffs; not counted as passes.
Existing menu fixture deadline extended to cover added source loading/readiness.

Final VerifyNativeMenu passed1200x900, then fresh FullHD Play with startup movement/
pause observed. VerifyNativeCollection passed1240x700/1200x900, now explicitly checking
control-centre screen bounds as well as real raycasts. VerifyFrontEnd passed copies/
count/removal, exact persistence/composition/load-no-rewrite, real match opening/
kept-first-turn and repeated fresh match; exact original PlayerPrefs restored. All
final diagnostics empty. Old broad match suites were not rerun for frontend changes.

Six inspected actual source=screen samples:1240x700ready.1s,OPEN.3s,collection,
return.3s,hub;1200x900collection. Temporary captureDeltaTime.1/frozen scaled time for
phase sampling restored to0/TimeScale1. Not realtime speed, performance, listening,
build, full manual match or current-client pixel-equivalence certification. Preview
shows empty draft; no Save. User images/report in chat outputs/Frontend-source-handoffs;
three representative PNGs tracked as Docs/Previews/Menu-content-{leave,return,narrow}.

Final Unity HearthstoneTable clean15roots, PlaySTOPPED, auto-tickOFF, TimeScale1,
prior safeFullHD restored, temporary sizes removed. Console ground truth0errors/
0warnings, no manual clearing. Serialize Unity API sessions; no Assets edits in tests.

## Remaining / concrete next work

High visual review next. Book/tray now visible behind doors; large narrow margins
removed. Transitional pages still lack cards/labels: existing screen-space overlays
cannot be occluded by world doors. Original CardVisual/offscreen page capture/material
pipeline is required; no fake photo/plate was used. Small black border areas, cramped
Clear/count footer, bright row-art contrast and blank hub slots/effects remain.

After review, Ultra source audit/recovery of Play/deck selector (TournamentTrayV2 and
tournament_screen_select_hero source candidates, not established complete scene),
CollectionBookCover (not located in current export, not proven absent from install),
source page-turn capture/material/compositor. Source rig/clips already recovered.
No invented replacement art/motion. Shaders/haze/gloss/highlights/text metrics/mixer
remain compatibility gaps. Saved key HearthClone.SelectedDeck.v1, JSON/stable
CardData.name IDs/validation/composition unchanged.

Coin repair eb46eef unchanged: settled physical Coin behind card4 from source
BonusDealAge4.47 through kept exit, then above BOTH panel/CardStage.Display at Summon.
Initial flip/reset unchanged. Source shader/depth and pixel proof in Coin-occlusion-fix
and Coin-overlap-source; do not restart solved dimming/occlusion work.

## Reproduction / external assets / Git

Clean stopped authoring: InstallNativeMenu THEN InstallNativeCollection. Do not blindly
rerun art preparation/reset shader bindings. Source assembly is read as data only by
own Mono.Cecil/UnityPy tools, never executed. Original exports and Editor unavailable
from GitHub alone. Complete260bundle export external in this chat work/Collection-source/
complete/ExportedProject/Assets; selected217visual assets/zero selected GUID gaps.
Own source receipts in work/door-source and work/aspect-source; selected exact excerpts
tracked in Docs/Recovery/Menu-transition-source. Unity6000.6.9f1 authenticated
Tools/editor_api.py reads ignored token; never print. No4K GameView; preserve live
user matches. Mulligan installer order Confirm/ambient/originalFX/ProjectionLAST.

Main commits authorized: overwrite this HANDOFF in SAME commit, stage intended only,
verify push. Four unrelated files preserved byte-for-byte and excluded this checkpoint:
Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
Assets/_Recovery.meta
Docs/Previews/Native-hero-powers-first.png
