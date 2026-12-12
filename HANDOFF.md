# HearthClone — rolling handoff

12 December2026: HIGH visual review completed. This checkpoint records review
only; production implementation73363c7 remains unchanged. Use git log -1 for the
containing review commit. Craig asked whether to start a new conversation because
of context length; answer yes, after this checkpoint is saved/pushed.

## Next task and effort boundary

Current confirmed setting HIGH. Recommend ULTRA for targeted translucent card-edge
coverage comparison/correction, and pause for Craig's switch/continue. Agent cannot
inspect or change effort. No exact-parity signoff inferred. Read
Docs/Recovery/Moving-card-High-review.md and Moving-card-layering.md first.

Do not resume the solved dimming issue from scratch. Review found moving and
returned cards bright, with no obvious sampled brightness/scale/position snap.
Next issue is a known technical limitation: straight-alpha shaders can accumulate
squared edge alpha in a transparent target. Compare direct and captured edges
with source-supported GPU evidence before changing anything; visual review did
not establish a new visible defect. No guessed tints, offsets or replacement art.

## Actual review / evidence

Seven fresh actual1240x700 normal seeded openings, no gameplay model injection.
Source motion ran to samples, then TimeScale0 froze capture. First deal1.50859s;
first kept .47247/.55737s after Confirm; second kept .47884/.55746s; second Coin
3.03484/3.28331s. All inspected. Not a realtime video or matching-client speed test.
Last Coin sample includes ordinary opponent activity after opening completion;
changed board/health/mana is not a handoff failure. Board lights also rise normally.

Four tracked review images under Docs/Previews: High-review-first-kept-end.png,
High-review-first-kept-hand.png, High-review-second-coin-end.png,
High-review-second-coin-hand.png. All seven in local chat outputs. No code/art/
scene/layout/material change; older numeric suites not unnecessarily rerun.
Current Console0errors0warnings, HearthstoneTable clean14roots, PlaySTOPPED,
auto-tickOFF, TimeScale1, temporary1240viewport removed/prior safeFullHD restored.
No fixture saved or diagnostic clearing; no build/fullmatch/audio/performance claim.

## Installed rendering repair (73363c7)

NativeMovingCardStage owns isolated moving-card-only HDR/depth-stencil capture
and premult overlay above ambient. No board/hero/background captured, no newart.
World Canvas retains TMP/submeshes, stencil/pop masks and perspective-correct UVs.
NativeOpeningCardVisual uses shared stage for deal/Coin-card;
NativeCardDrawPresentation uses it for kept/friendly/opposing draws. Source poses
remain local under translated stage; capturecamera copies source plus translation.
Layer29 and offsets(2000+slot*2000,2000,2000) isolate cameras. Larger offsets caused
~.4px precision error; reduced instead of weakening the test. Targets follow view,
cap2,236,962pixels per stage, release on resize/lastflight/menu/reset. FullHD colour
~16.6MB/stage plus depth; not an aggregate GPU budget or performance certification.
Ambient scene graphic is below both persistent hands, above board/hero HUD.
Tools/InstallMovingCardLayers narrow sibling installer; InstallOriginalOpening
reproduces order. Source camera/framing/curves/input/counts/rules unchanged.

Prior verified checks: VerifyMovingCardProjection9cases/3viewports/15,945 original
layer/TMP/back vertices; UV/UV1/normals/colours/triangles/materials/textures and
source cameras unchanged; visibility/input/resize/GPU/root/material cleanup.
OriginalOpening both starters/cancel/pause/counts/clock; KeptTransition both
starters/easing/endpoint corners; OriginalDrawAndDecks; NativeMulligan/Confirm;
MulliganProjection6layouts; MulliganEffects all passed. After final sibling change,
MovingProjection and KeptTransition reran/pass. Prior pixelproof: toggling ambient
changed no interiorRGB across three card regions while boardRGB changed.

## Broader source limits / preserve

Original laptop assets/curves/transforms/sounds only. Compatibility rendering
authorized; do not claim original textures on adapted geometry equal full source
effects. No full-board image overlays or invented motion. Broad first TWO PLAYER
turns including intervening opponent turns remain scope. Preserve approved board,
mana recess, normal camera and settled mulligan framing. Current faces/hand fan
remain layered UI adapters; exact source hand geometry not certified.

Opening baseline ad52ad2 has source initial deal, physical Coin, distinct proven
GAME_005 Card_Hand_Ability_SummonIn, scaled motion and concurrent kept/Coin waits.
Source hooks/intro/result-text layout, replacement return/redeal, some audio and
legacy emitter bindings remain incomplete. Initial flip WAV proof/assets recovered
but not runtime-bound. Drop TargetAnimUtils nulltarget disables sound receiver;
do not activate dormant or unproven events. FX_SparksSuckin legacy path and invalid
TheCoinManaCap slot1 remain skipped. Imported EchoOut .666667/Fade .35 measured;
original MuscleStop1 legacy timing remains a limit. Ambient fade is an unlit
multiplier rather than original litboard. Original camera4:3 law remains unproven;
reference-derived mulligan projector preserved. See Opening-sequence-integration.

## Workspace / reproducibility

Project /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
Unity6000.6.9f1. Tools/editor_api.py reads private ignored credentials; never print.
Network may need renewal. Serialize API commands, await entire sessions before
next API, preserve user live matches. Never edit Assets during running tests.
Never mixed AnimationClip.SampleAnimation or execute original client assemblies.
Hub-only Editor launch, no 4K GameView; FullHD fits reported budget.

Local work/PreviewOriginalOpening.cs now has kept-end/kept-hand/coin-end/coin-hand
phases and reports actual exitAge/busy flags. It restores starter/Random, not time;
CleanupOpeningReview restores TimeScale1/menu. RestoreMulliganReferenceSize removes
actual temporary viewport. Do not repeatedly add sizes without restoring.
Source art preparation tools reset copied shader bindings: never blindly rerun.
Canonical mulligan installer order Confirm/ambient/originalFX/ProjectionLAST.
External originals/Editor are not available through GitHub alone.

Main commits authorized; overwrite this single handoff in SAME commit. Stage only
intended paths, verify push. Preserve/exclude unrelated:
Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
Assets/_Recovery.meta
Docs/Previews/Native-hero-powers-first.png
