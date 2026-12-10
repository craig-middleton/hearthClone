# HearthClone — rolling handoff

The new Confirm-surface script metadata received a final newline during file normalization. That whitespace-only change is saved; its GUID and importer behavior are unchanged. Verified/pushed implementation baseline22ba3ce. This note corrects the earlier description as importer-setting normalization. No new code/art/scene change or test claim accompanies the metadata cleanup.

10 December 2026, Ultra source mulligan corrections after Craig's supplied Paladin
mulligan reference. Use git log -1 for this containing checkpoint; older verified/
pushed baseline7256b10 (High review), c899788 (orphan Confirm canvas hotfix).
This pass changes runtime presentation, narrow authoring/verification, scene/assets,
source evidence and before/after captures. It does NOT make the screen identical.

## Effort / user boundary

Craig said continue after recommendation to switch to Ultra, then supplied
/home/craig-middleton/Downloads/hs-paladin-mulligan-2.jpg asking what was missing.
Compared at its620×350aspect using actual1240×700normal3card opening. No golden
Paladin deck/class switch implied; existing Mage/Warrior rules retained.
Recommend HIGH for next visual review and PAUSE for Craig to switch/continue.
Agent cannot inspect/change actual effort. Return to ULTRA for later complex
banner/particles/full original opening reconstruction.

## Implemented / demonstrated source corrections

- Settled card X uses midpoint cells W/count for both3/4cards. Old W/(count+1) was
  initial-deal spacing, not first-player settled endpoint. No invented reflow added.
- No ordinary green KEEP graphics; replacement X/label and green selectable outline
  retain correct toggle/instance behavior. Legacy keep field retained/nullsafe.
- Removed historical75UIunit card lift: both default and scene compositionOffset0.
  Source desktop cardHeightOffset0, Y=friendlyhandY,Z=startingzoneZ−.3. Independent
  real rectscreen centres now match camera.WorldToScreenPoint(sourceworldcentres).
- Restored original persistent4vertexmainGlow for Confirm. Prior settled-body-only
  assumption was wrong: State2 recursively enables renderers; only Echo is animated
  away. Corrected docs also State4 hides both containers. BaseLoader required for
  original FSM hex arrays; previous safe_load corrupted some hex-as-number evidence.
- NativeMulliganConfirmSurface renders128vertexbody+4vertexGlow with original
  camera perspective/depth into a tiny cropped ARGBHalf target, then premult UI
  composite. Original meshes/UV/ST(.95,.95,.025,.025)/tint/pose/hover preserved;
  world renderers remain disabled to prevent duplicates. Original-font TMP caption
  unchanged. Owns/reuses/releases target and command buffer on resize/disable/destroy.
  Not a full-board bitmap or per-card camera. Birth/Echo/particles not installed.
- Blue ambient MULTIPLIER replaces old .4black shade on existing underlay before
  cards/header/Confirm. Source ambient(.1607843,.1921569,.282353) converted to current
  Linear colourspace. This is DISCLOSED compatibility: existing board/hero adapters
  ignore ambient/directional lighting. It is not the originalDiffuse/Split/Mask
  shader family, exact normal-dependent lighting or3secondRaiseTheLights sequence.
  Source ambient/directional0 evidenced, not an original scrimopacity. Avoid doubling
  oldshade. Normal board presentation/sourcepaint/mana socket/camera remain unchanged.

## Actual verification

- Final production compile clean; narrow installers saved14rootHearthstoneTable.
- VerifyNativeMulligan final: independent3/4sourceX endpoints and real projected
  centres, no initialbadges, replace/deselect/glow isolation, identity and dismissal.
- VerifyNativeMulliganConfirm final: both starters, sourcepose/mesh/font/hover,
  actualcentrecard/Confirm raycasts, keep-all/replacement, resource cleanup,
  menu/deck/restart and global orphaned bakingcanvas guard. No orphan found.
- VerifyKeptMulliganTransition final both starters after zerooffset change:
  projectedcorners/outExpo/scaledtime; identities/counts, deferredCoin/draw/AI/clock,
  input/reentry/cancel/stalecallback/restart allpass. Replacement motion still absent.
- VerifyOriginalConfirmRendering6 independent original additive GPU cases pass,
  including zeroalphaEcho/sourceColorupload. First expectedrawRGB failed; oracle
  now independently applies Color-property Linear conversion, production unchanged.
- VerifyOriginalConfirmProjection fullcamera GPU readback cropped independently
  matches production at1240×700,1136×768,1920×1080: meanerror≤.000002,max≤.000977,
  zero pixels witherror>.02. Outsidebody additive, coverage, UIbounds, disable release/
  deferredDestroy/re-enable pass. Last geometry-only rowlift did not change surface.
- VerifyMulliganAmbientAdapter final pass: sourceendpoint/Linearconversion,
  independent multiplicativeRGB/retainedalpha, clipinside/outside, no input capture.
- Final before/after ACTUAL1240×700, same seed/firststarter/3cards, no modelinjection.
  Docs/Previews/Mulligan-reference-{before,after}.png. SuppliedJPEG external toGit.
- Final stopped in clean Edit,14roots, auto-tickOFF, temporary viewport entries
  removed, safeFullHD restored. Console0errors/0warnings without clearing/filtering.
  No standalonebuild/fullmatch/audio listening/performance/userapproval claim.

## Next work and files

Read Docs/Recovery/Mulligan-reference-comparison.md, Mulligan-settled-state-source.md,
Mulligan-lighting-source.md + sourceIL directory. Normalbluebody colours matched
4738pixels mean8biterror.28 before pass; no arbitrary bodyrecolour justified.
New sourceglow/lighting brings closer, not visualcompletion. Reference still differs:
header lower/smaller without scrolling bluehalo/motes; card/control proportions;
Confirm birth/particles; golden variants/animatedportraits; full intro/deal/replacement/
Coin/boardlights/sounds. Golden reference doesnot imply every normalcard gets gold.
Source ChoiceBanner bone and cameraFOV34.870445/cardscale1.1 are correct; FOV25 is
Mercenaries zoom, not proven ordinarymulligan. Don't guess a genericzoom tofitimage.
Next Ultra stage should restore sourcebanner glow/motes and Confirmbirth/particles,
then sourceviewport/composition investigation and fullinitialdeal/Coin ordering.

Runtime NativeMulliganPresentation/Card, NativeMulliganConfirmPresentation/Surface.
New OriginalConfirmSurface/Composite shaders underArt/NativeMulliganConfirm;
MulliganAmbientAdapter underArt/NativeMulligan. NativeDamageSplatGraphic remains
shared unchanged. Canonical authoring: Tools/InstallNativeMulliganConfirm THEN
Tools/InstallMulliganAmbientAdapter (also resets rowlift). Do NOT rerun old broad
InstallNativeMulligan over this scene: it authors superseded Confirm/greyshade/layout.
Tools/VerifyOriginalConfirmRendering/Projection, VerifyMulliganAmbientAdapter and
existing mulligan/kept verifiers record scopes above.

## Prior checkpoints / remaining global scope

0e6278b ordinarysourcebutton/font +47uniformfit titles, originalPNGpaths/GUIDs retained;
see Confirm-and-title-integration.md/Card-title-fit-manifest.json. b207869 source
keep-all exit(.5position/.25rotscale,outExpo,scaledtime), no earlyclock/modelgrant.
Originalgreenhighlight shader/geometry37315f7 preserved. Sourceportraits/staticframing
c43405b and attack/splatsba0f8cf remain previous tested checkpoints, not freshly
broadregressed here.15prototypeidentities still unmapped; no guessed portrait fixes.
First TWO PLAYERturns incl opponent remain user scope, only original laptopassets.
PhysicalCoin starts BEFOREConfirm; postconfirmBirth continues rig. ExactCoin-card
Summon binding unproven; no guessedpostconfirmDrop. See Original-Coin-opening-sequence,
Coin-opening-assets-source and Coin-opening-source/. Fullboard/choreography absent.

## Workspace / safety / commit rules

Project /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
Unity6000.6.9f1. OriginalexternalSteam/Desktop/recovery sources are not all inGitHub.
Tools/editor_api.py reads ignoredcredentials privately; never print tokens. Loopback
network granted10December. Serialize UnityAPIcalls and await runtime scripts;
never editAssets during tests. Neverexecuteoriginalclient/Animation.SampleAnimation
mixedclips(nativecrash). Hubonly ifEditorneedsopening. Never savefixtures. FullHD
fits128MB budget; don'trestore4Kindex6 or suppressGameViewwarnings.
Main commits authorized. Stage intendedfiles only; overwrite THIS single HANDOFF in
samecommit. Verifypush beforeclaim. No secondcommit justtoembed containinghash.

## Preserve/exclude unrelated files

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png
