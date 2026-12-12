# HearthClone — rolling handoff

12 December2026: HIGH frontend review completed and visible collection-label click
fixed. Use git log -1 for containing checkpoint. Verified pushed baselines:
ad7d0df menu/collection rebuild, eb46eef physical Coin/card4 occlusion repair.

## Priority and effort boundary

Startup/intro/main menu/Play-deck selection/collection/buttons/transitions remain
Craig's priority, replacing the deferred translucent card-edge investigation.
High review is now complete. Recommend ULTRA and PAUSE for Craig's switch/continue
before original scene-content/readiness/aspect reconstruction. Agent cannot inspect
or change the actual setting. High is appropriate again for visual review after
that reconstruction; preserve this reminder across compaction.

Read Docs/Recovery/Frontend-High-review.md first. Major findings:
1. Doors expose an empty black interior during collection leave/return. Destination
   content currently activates only after leave completes and hides at return entry;
   source scene readiness/content-under-box and backside/material setup need audit.
2. Narrow1200x900 collection has large black gaps above/below the book. Existing
   FOV/Expand adapter is functional, not original aspect/framing approval.
3. Separate original Play/deck-selection presentation is absent: Play starts the
   existing saved/random-deck match. TournamentTrayV2 and tournament_screen_select_hero
   prefabs are source candidates in the complete export, not a proven full screen.
4. Blank hub slots, small/low drawer text, row portrait contrast, crowded Clear/count
   footer and unsupported haze/lit/glow/mask/scroll/text metrics remain visible gaps.

Do not conceal these with invented plates, tints, art offsets or replacement motion.
At Ultra, first reconstruct original content/backdrop/visibility order through doors,
then source aspect handling and Play selector dependencies; cover/page turns follow.
CollectionBookCover remains not located in the current export; no claim absent from
installation. Original page rig/clips recovered but capture/material pipeline unbound.

## Small fix completed

Visible My Collection text was outside the icon mesh hit rectangle and ignored
raycasts. At1240x700 label centre(831.21,52.35) missed; model centre(833.58,105.61).
NativeMenuPresentation now enables raycastTarget for explicitly source-anchored labels.
Events bubble to the existing parent Button and existing action/transition gates.
No source pose/geometry/animation/layout/scene/material or saved-deck change.

VerifyNativeMenu now checks model AND label raycasts, dispatching collection pointer
click from the real label through its parent hierarchy. Actual1200x900 after fix:
label point(804.40,161.95) hits Label; previously none. Normal mesh-contained labels
retain previous behavior. Production diff is three lines in NativeMenuPresentation.

## Actual review / verification

Nine fresh source=screen phase samples:1240x700 startup.7137s, camera3.5144s,
settledhub5.5054s+drawer1.0003s, hover.1s, leave.2165s, collection;1200x900
collection, return.2079s and settledhub. Each phase froze scaled time for capture.
Not realtime video, exact-client speed comparison or physical audio listening.
Collection preview used five temporary UNSAVED draft cards; no fixture saved.

Fresh compile passed. VerifyNativeMenu passed at actual1920x1080 with fresh startup
clock/pause observed, then1200x900 with startup already complete. Label/model
raycasts, label-routed click, source motion, leave/pause, direct/conflicting action
rejection, cancellation and repeated menu/collection/match lifecycle passed.
VerifyFrontEnd passed save/load/copy/count/removal, exact chosen composition, fresh
match and exact original PlayerPrefs presence/bytes restoration. Older match suites
not rerun for a label raycast flag; no Coin/moving/card/core/shared prefab code edit.
Final ground-truth Console0errors0warnings; historical pipeline errors remain;
no manual clearing. HearthstoneTable clean15roots, PlaySTOPPED, auto-tickOFF,
TimeScale1, safeFullHD restored, temporary review sizes removed. No build/full
manualmatch/performance/current-client pixel equivalence claimed.

## Preserved opening / deck baseline

Coin fixeb46eef keeps friendly-second settled physical Coin behind the fourth card
from sourceBonusDealAge4.47 through kept exit, then restores above BOTH panel and
Coin-card capture for Summon. Initialflip/firstbranch/reset unchanged; no pose/scale/
curve/FOV/motion changes. Independent original shaderLEqual and640vertex depth proof.
Actual44,460px card4details region: visiblecorrectCoin versus hidden0changed; forced
foreground30,876changed; restore0. Final focused order and bothstarter kept suites
passed; bothstarter OriginalOpening passed that repair batch. See Coin-occlusion-fix,
Coin-overlap-source and its pixel-proof JSON. Do not restart solved dimming work.

Saved key HearthClone.SelectedDeck.v1/JSON/stable CardData.name IDs/validation and
composition unchanged. FrontEndController still gates leave completion and cancels
stale callbacks. Match resets release all existing draw/battle/mulligan/targeting work.

## Reproducibility / artifacts

Docs/Recovery/Frontend-High-review.md has defect priorities/evidence/limits. Four
tracked representative images: Docs/Previews/Frontend-High-{startup,hub,leave,narrow}.png.
All nine captures and user-facing Review.md are local chat outputs/Frontend-High-review.
Source startup/high snapshots and unsaved collection fixture were discarded on stop.

Original menu/collection evidence and pipelines: Docs/Recovery/Menu-rebuild.md;
Menu-source-evidence; Assets/_Project/Art/NativeMenu and NativeCollection manifests.
217selected collection visual assets/zero selected GUID gaps, complete260bundle
export external at this chat's work/Collection-source/complete/ExportedProject/Assets.
Read original assemblies only as data via own Mono.Cecil/UnityPy, never execute.

Menu authoring clean stopped Edit: InstallNativeMenu THEN InstallNativeCollection.
Do not blindly rerun art preparation that resets shader bindings. Mulligan canonical
order remains Confirm/ambient/originalFX/ProjectionLAST. External originals/Editor
are not supplied by GitHub alone. Unity6000.6.9f1 via Tools/editor_api.py; never print
ignored token. Serialize entire API sessions, preserve user live matches, never edit
Assets during tests; Hub-only launch/no4K GameView.

Main commits authorized: overwrite this HANDOFF in SAME commit, stage only intended
paths, verify push. Preserve/exclude four unrelated files (unchanged this review):
Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
Assets/_Recovery.meta
Docs/Previews/Native-hero-powers-first.png
