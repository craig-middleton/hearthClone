# HearthClone — rolling handoff

12 December2026: physical Coin/fourth-card occlusion repair following Craig's High
visual feedback. Use git log -1 for this containing checkpoint. Menu rebuild
checkpointad7d0df was committed AND verified pushed before this repair. That menu
work remains installed and is still a source-supported checkpoint, not full parity.

## Current priority and effort

Craig's startup/intro/main menu/collection/buttons/transitions rebuild still replaces
the deferred translucent card-edge investigation. The moving-card dimming repair is
preserved. His new report was Coin obscuring the fourth selectable mulligan card;
that specific defect is now repaired by compositing order, with no pose/scale/FOV
or original clip/timing changes.

Craig asked High or Ultra. High was recommended for reproducing/reviewing this
layering defect; last explicitly confirmed setting remains High, actual UI effort
uninspectable. Stay on/recommend HIGH for current visual review and small fixes.
Before complex menu shader/dynamic-cover/page-turn/compositor reconstruction,
recommend ULTRA, explain why and pause for Craig's switch/continue. Do not drop this
reminder after compaction. No exact-client visual signoff has been given.

## Coin repair / source evidence

A normal seeded second-player opening at actual1920x1080 reproduced a physical Coin
at(1472.20,526.28) over fourth card centre(1480.18,577.98), obscuring name/details.
Source body vertices are depth19.321..19.653, while card corners are16.668..16.868;
original compiled Coin shaders use LEqual. The independent UI target cleared its
own depth and was painted above the card panel, reversing original occlusion.

NativeOpeningSequence now places only the friendly-second settled physical Coin
surface behind mulligan cards after source BonusDealAge4.47. The initial elevated
flip keeps its old order. The lower order persists through kept-card exit to avoid
a foreground flash at Confirm. Once Coin-card Summon exists, restore above BOTH
mulligan panel and CardStage.Display, matching the previous stack. First-player
branch/menu/reset keep the prior order. Relative-order guards prevent frame-to-
frame sibling oscillation. Geometry, camera, source curves/scales/timing/sounds,
particles, saved deck and rules are unchanged; Coin is not destroyed/hidden early.

Read Docs/Recovery/Coin-occlusion-fix.md and Coin-overlap-source.md for source bundle/
CAB/hash/depth evidence, exact source phase boundary and remaining limits. The
source audit describes baselinead7d0df; old line references are historical.

## Actual verification

Fresh production compilation passed. VerifyCoinSurfaceOrder passed after final
foreground-stack correction: initialflip above moving-card capture, settled second
Coin depth/order, paused stability with unchanged pose/scale/projection, no Confirm
flash, Summon above its Coin-card capture, menu/GPU reset and first branch unchanged.

VerifyOriginalOpening passed both starters' poses/cadence/early-input/pause/source
Coin geometry/particles/deferred first turn/counts plus both-role mid-deal and post-
Confirm cancellation, actor/material/GPU cleanup, old callbacks and restart. That
run preceded the last foreground-boundary refinement; final focused ordering and
kept transition reruns cover that refinement. VerifyKeptMulliganTransition was
updated only to wait for async menu ready/leave, with original match assertions
retained; its final rerun passed both starters, original3/4kept identities, deferred Coin/draw/clock, input/double-confirm guards, source motion/corner endpoints, counts, cancellation, AI withholding, stale callbacks and fresh restart.

Actual four frozen1920x1080 source=screen captures prove card4 details are unaffected
by the correctly layered Coin. Region x1365/y407/w228/h195 (44,460px): correct Coin
versus hiddenCoin0changedRGBpx/max0; forced foreground control30,876changed/max245;
restored order0changed/max0. Temporary Canvas/tint removed, no pose/model injection
and no fixture saved. Numeric proof: Coin-occlusion-pixel-proof.json. Actual inspected
fixed capture: Docs/Previews/Mulligan-Coin-fixed.png, with local user-facing copy in
this chat's outputs. No new art, replacement motion or arbitrary offsets.

Prior menu checkpoint checks still apply: NativeMenu/Collection/FrontEnd source
clock/pause/direct/conflicting actions, lifecycle, actual card/row/arrow/control
raycasts at1240x700 and1200x900, original saved preference presence/bytes/exact chosen
composition. MovingCardProjection9cases/3viewports/15,945vertices passed that batch;
no projection/brightness production code changed for Coin. Shared TableCard,
match/card data/core/AI and saved deck format are untouched by this repair.
No build/full manual match/audio listening/performance/exact-parity claim.

## Menu rebuild remains installed / remaining work

NativeMenuLibrary/Presentation/NativeMenuButton use original closed startup,
HUB_WITH_DRAWER and OPEN transitions, source camera/haze channels and source sounds.
Startup ready is a disclosed local adapter after source5.5s spell, not original
network readiness. FrontEndController gates actions and invalidates canceled
callbacks; saved key HearthClone.SelectedDeck.v1/JSON/stable IDs/validation retained.

Recovered *_cm_* family and complete260-bundle CAB closure;217selected visual assets
with zero unresolved selected GUIDs. NativeCollectionPresentation uses original
book/page/tray/row/arrow/buttons and source4x2 slots; native UI cards/TMP remain
adapters. Separate collection world/camera explicitly hide in matches. See
Docs/Recovery/Menu-rebuild.md for details and shader/gradient/typography/aspect/
streaming/mixer gaps. Dynamic CollectionBookCover is not yet located in the export;
original page-turn capture/material/skin pipeline remains unbound. No invented
cover/flip motion was added. Empty other hub mode slots have no new routes.

HIGH visual review of menu/collection and this Coin fix is the next useful step.
ULTRA next for those complex original dependencies. The current mulligan framing
adapter is explicitly reference-derived4:3, not recovered camera law; don't move
Coin/card roots or tune scale/FOV to hide the depth issue.

## Files, reproducibility and workspace

Coin production change: Assets/_Project/Scripts/UI/NativeOpeningSequence.cs only.
Tests: Tools/VerifyCoinSurfaceOrder.cs, VerifyKeptMulliganTransition.cs (menu waits).
OriginalOpening and moving-card stages/camera/art/materials are preserved.

Menu authoring: PrepareNativeMenu uses external ../../recovery/Box-complete-source;
PrepareNativeCollection --source needs complete source export. Clean stopped Edit:
InstallNativeMenu THEN InstallNativeCollection. Do not blindly rerun other art
preparation tools that reset shader bindings. Canonical mulligan installer order
still Confirm/ambient/originalFX/ProjectionLAST. Source assemblies are read as data
through own Mono.Cecil/UnityPy tooling, never executed/imported.

Current complete collection export/copies and scratch review/pixel controls remain
external under:
/home/craig-middleton/Documents/Codex/2026-12-12/continue-hearthclone-in-home-craig-middleton/work
User-facing images in this chat's outputs: Menu-rebuilt.png, Collection-rebuilt.png,
Mulligan-Coin-overlap.png (before), Mulligan-Coin-fixed.png (after). Collection image
uses a temporary five-card UNSAVED draft discarded on stop. GitHub alone does not
supply external originals or access to Craig's Unity Editor.

Unity6000.6.9f1 via Tools/editor_api.py; ignored credential must never be printed.
Serialize API sessions, preserve user live matches, never edit Assets during tests.
Hub-only launch, no4KGameView; use safeFullHD. Do not clear diagnostics to claim clean.

Main commits authorized: overwrite this HANDOFF in SAME commit, stage only intended
paths, verify push. Four unrelated files preserved byte-for-byte and excluded:
Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
Assets/_Recovery.meta
Docs/Previews/Native-hero-powers-first.png


## Final stopped state

HearthstoneTable loaded/active/not dirty,15roots. PlaySTOPPED, auto-tickOFF,
TimeScale1, safe1920x1080 FullHD. Final Console ground truth0errors0warnings;
no new warning/error entries in the final ordering/kept run, no diagnostic clearing.
No fixture saved; no scene/art/material/curve file changes in this Coin repair.
