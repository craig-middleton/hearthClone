# HearthClone — rolling handoff

12 December2026: moving-card dimming repair completed and verified on ULTRA.
Use git log -1 for containingcheckpoint. Prior verified/pushed baseline ad52ad2.
Read Docs/Recovery/Moving-card-layering.md for architecture/evidence/limits.

## User / effort boundary

Craig confirmed ULTRA and requested fixing moving cards beneath dimming. Done.
Recommend HIGH for next visualreview and PAUSE for his switch/continue. Agent
cannot inspect/change effort. No user exact-parity signoff inferred. Original
laptopassets only, source motion unchanged; compatibility renderer disclosed.
Broad first TWO PLAYERturns including opponent remain scope. No perlaunch notices
needed; preserve any liveuser match. This turn began cleanEdit/noactive match.

## Completed / files

NativeMovingCardStage.cs owns an isolated moving-card-only HDR/depth-stencil pass
and premult overlay image above ambient. No board/hero art captured; no new art,
mesh payload, shader recolouring or inventedmotion. World Canvas retains TMP
updates/submeshes and stencil/pop masks; GPU keeps perspective-correct UVs.
CPU screen-vertex projection rejected because TMP can bypass BaseMeshEffect and
ordinary overlay loses homogeneousW. No original client code executes.
NativeOpeningCardVisual now uses shared stage fordeal/Coincard;
NativeCardDrawPresentation uses stage forkept/ordinaryfriendly/opponentdraw.
Source localposes preserved; capturecamera copies existingcamera plus translation.
Opening still uses reference-derived mulliganprojector; normaldraw normalcamera.
Original cameras/sourcecurves/counts/input/rules/settled layout untouched.

Layer29, isolated offsets(2000+slot*2000,2000,2000) separatecaptures. Larger24000
offsets caused~.4pxprecisionerror; reduced rather than looseningnumericoracle.
Targets followviewport, cap2,236,962pixels each; reused, released onresize/last
flight/menu/reset. Owned camera/root/composite/display cleaned. NoAudioListener.
FullHDcolour~16.6MB/stageplusdepth; noaggregateGPUbudget/performancecertificate.

Ambient scenegraphic moved below both persistenthands, above board/heroHUD;
prevents brightflight handing back into darkUIcard. Narrow authoringtool
Tools/InstallMovingCardLayers.cs; canonical InstallOriginalOpening updated to
reproduce order. No broad art/effects installer rerun. Only savedscene change is
this siblingorder. Editor-generated whitespace normalized; TimeManager automatic
serialization migration reverted (clean atturnstart; unrelated tofix).

## Actual verification

Production compileclean. New VerifyMovingCardProjection PASS9cases:1240x700,
1200x900,1920x1080 xfront/tilted/back.15,945native/TMP/backvertices independent
source-worldoracle, UV/UV1/normals/colours/triangles/material/texture intact.
Camera/sourceprojectionunchanged, noinput, RTresize/release, visibility/alpha/
root/camera/image/texturecleanup. Finalrun alsoasserts bothhandsaboveambient.

Before final sibling-onlyscene change, full live PASS: VerifyOriginalOpening both
starters/cancels/pause/clock/identities/counts; VerifyKeptMulliganTransition both
starters/sourceeasing/endpointcorners/stalecallback; VerifyOriginalDrawAndDecks
nonblocking/refresh/endpoint/restart/decks; VerifyNativeMulligan;
VerifyNativeMulliganConfirm; VerifyMulliganProjection6layouts; VerifyMulliganEffects.
After final siblingchange, VerifyMovingCardProjection and bothstarter
VerifyKeptMulliganTransition rerun PASS. Tools adapt worldpoints throughcapture
camera and sourceposes throughroot.localPosition; no easedmotionchange.

Pixelproof: pausedactual1240x700secondflip, toggleambientonly:3cardinteriorregions
RGBdifference exactly0; boardmeanRGBdifference160.25/125.46/75.64. Freshfinal
normalmodelcaptures inspected: Docs/Previews/Moving-cards-fixed-flip.png,
Moving-cards-fixed-kept.png, Moving-cards-fixed-Coin-reflow.png. Not a video or
clientparityscore. Flipframeage3.25275; realkept~.12afterConfirm/reflow~2.6.
No modelinjection or scene fixture saved.

An early request toenterPlay duringcompilation timedout; a wronglyearly preview
hit uninitialized frontend inEdit. Awaited completion then cleanPlay/tests, no
fixture saved. InitialnewtoolGetMesh API corrected toUnity6zeroarg and copies
only borrowedmesh forowned destruction. Pipelinehistoricaldiagnostics retained,
no clearing/filtering. FinalcurrentConsole0errors0warnings, productioncompileclean,
HearthstoneTable clean14roots, PlaySTOPPED,auto-tickOFF,TimeScale1restored,temporary
1240size removed/prior safeFullHDrestored. No build/fullmatch/audio listening/
performance/fullclientcompositorequivalence claimed.

## Next / limits

HIGH visualreview against suppliedPaladinmulligan reference and originalopening
references: inspect deal/flip/kept/Coinreflow contrast, translucentrims and handoff
finish. Pause for switch before dependentreview. Current cards remain native
layered/flattened UI adapters. Straight-alpha shader edges accumulate squared
alpha intransparenttarget; premultcomposition may differ at translucent halos.
Opaqueinteriorinvariance proven; no exacthalo/compositor claim. No sourcecolour/
curves were tuned for layering. Preserve currentboard/mana/framing and effects.

Broader opening still misses original intro/resulttext font/layout, recovered
replacementreturn/redeal, someaudio andlegacyemitter bindings. Source Coin initial
flip/audioevidence and soundassets recovered inpriorcheckpoint but not runtime
bound. Do not activate unproven Drop soundevents: TargetAnimUtils nulltarget.
Broken FX_SparksSuckin legacypath and TheCoinManaCap invalidslot1 remain skipped.
Coin-card exactactor binding isproven; importedEchoOut.666667/Fade.35 is measured
but originalMuscleStop1 remainslegacytiminglimit. Existing ambientfade isunlit
multiplier, not original litboard. Sourcefullcamera4:3law remainsunproven;
reference-derived projector preserved. See Opening-sequence-integration.md.

## Workspace / safety / reproducibility

Project /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
Unity6000.6.9f1. Tools/editor_api.py privateignoredcredentials; neverprint. Network
may needrenewal afterpause. SerializeAPI and await allscripts/sessions BEFORE
nextAPI; oldbatchedPlaycompile request demonstrated why. Runtime tests180s use
HTTP200+. Don't editAssets duringPlaytests. NevermixedClip.SampleAnimation; no
original clientassemblies execute. Hubonly launch. Never4KGameView; FullHDsafe.

Tools/InstallMovingCardLayers is narrow idempotentsibling change. SourceCoin/
mulliganpreparers RESET materialshaders; don'trerunblindly. Existingmulligan
installorder Confirm/ambient/originalFX/ProjectionLAST stillapplies. Stagefix
requiresno newinstallerbesidessiblingorder. Localwork/PreviewOriginalOpening
freezesnormalphases, CleanupOpeningReview restoresTimeScale1/menu,
RestoreMulliganReferenceSize removesactualtemporaryview. No repeatedsizecreation
withoutrestore. Externaloriginalsources/Editor unavailablefromGitHubalone.

Maincommits authorized; overwriteTHISsinglehandoff inSAMEcommit; intendedfiles
only, verify push. Preserve/excludeunrelated:
Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
Assets/_Recovery.meta
Docs/Previews/Native-hero-powers-first.png
