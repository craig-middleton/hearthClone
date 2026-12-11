# HearthClone — rolling handoff

11 December2026: High visual review of corrected mulligan composition completed.
Verified/pushed implementationaee26b2. This checkpoint records review ONLY; no
production code/art/layout/camera/scene changed. Use git log -1 for containingcommit.

## User / effort boundary

Craig explicitly selected HIGH and requested reference comparison. Agent review
finds substantially closer composition, not exact parity or new user approval.
Keep current layout/effects as workingcheckpoint. No perUnitylaunch announcements
needed; preserve userplay sessions. Currentreview began cleanEdit/no active match.
Recommend ULTRA for original opening/deal/replacement/Coin/boardlighting sequence
work and PAUSE for Craig's switch/continue. Source Coin exactSummonbinding remains
unproven; don't add guessed postconfirmCoinDrop. Agent cannot change/read effort.

## Fresh visual review

Docs/Recovery/Mulligan-layout-visual-review.md records result/limits. Fresh actual
1240×700normal3card screen capture inspected aftersettled1.50s, caption1,
164Confirm/255bannerparticles, no modelinjection. Localchat evidence
outputs/Mulligan-layout-High-review.png; tracked projection-corrected image remains
representative. An earlier capture caughtmenu duringcleanup and was discarded;
recapture visiblyconfirmed the mulligan before cleanup. Reference attachedimage/
priorapproximatebounds used, localJPEG stillmissing. No newreferencepixel score.

Major layout gap largelyresolved: spacing111→147(ref~149), ConfirmY276.6→310
(ref~313), width55.4→73.7(ref~70–73), headerpaper top41→7. RowY162.7(ref165–168).
These checkpointmeasurements retain scope; not newly remeasured referenceJPEG.
Remaining:~7–9pxhorizontaloffset, typography/frame/portraitfinish, softerpurple-grey
haze vsrefcoolrim, goldenvariants andopening-stateUI. Don't guessper-itemnudges or
hue/density changes. OriginalcameraRuntime wasn't recovered; framing stays
explicitreferencecompatibility. Currenteffects/nativegeometry preserved.

Final cleanHearthstoneTable14roots,PlaySTOPPED,auto-tickOFF,temporaryviewportremoved,
prior safeFullHD restored; currentConsole0errors/0warnings. Pipeline historical
implementationerrors retained, no clear/filter. No extra gameplay/GPU/build/audio/
performance suite rerun for visual-only review. Fourunrelated files excludedbelow.

## Finding / correction / disclosure

Source audit48clientDLLs ruled OUT a proven original4:3camera law. Raw sourcecamera
verticalFOV34.870445/fullviewport/unitpose matches maincamera. URPoverridepass
belongs to modernPopupRoot, not ordinarymulligan. Header has no sourceaspectoffset.
No cardnormalization/Canvasdouble-scale fault found. See
Docs/Recovery/Mulligan-projection-source-audit.md and source/IL/hash directory.

Implemented explicit REFERENCE-DERIVED compatibility framing, not claimedsource
runtime: designaspect4:3 with originalbaseFOV, separateDISABLEDzero-cull/no-audio
projection Camera for mulligan visuals. Normal board camera/hand-draw destination
unchanged. Cards, badges, Confirmbody/caption/collider/effects, bannerFX and source
parchment/textanchors nowproject coherently and responsively. Whole banner gets
shared pixeltranslation to2%paper topmargin.4:3and2% are calibrationchoices.
No sourceworldpose/cardscale/art/shadercolour/particles/timing change.

At620×350coordinates cardX201/312/423→165/312/460; spacing111→147(ref~149).
ConfirmY276.6→310(ref~313),width55.4→73.7(ref~70–73). HeaderpaperTop41→7.
CardY165.8→162.7(ref165–168). Residual~8pxhorizontal referenceoffset not guessed
away; golden/normalframes/typography/compositor/era differences remain. Original
JPEG still absent locally; attachedimage/priorapproximatebounds are reference.
No exactpixel-equality claim. Docs/Recovery/Mulligan-projection-integration.md.

## Verification / clean state

Initial header-margin preview tried unreadable banner mesh.vertices inPlay,
causing invalidpositions/errorflood. Fixed by caching originalvertices/textcorners
in authoring; runtime handlesmissing/nonfinitecache without invalidlayout writes.
Regressioninjectionpassed. No corrupt runtime fixture saved.
Final productioncompileclean. VerifyMulliganProjection6layouts passed:1240×700,
1200×900,1920×1080 × bothstarters; measuredpositions, allbindings, topmargin/text
visibility, enlargedraycasts, invalidcacheguards, disabledprojector, normalcamera/
drawroutepreserved, confirmation/menu cleanup. VerifyNativeMulliganConfirm both
starters passed realcentreinput/hover/keep/replacement/menu/deck/restart/orphan.
VerifyNativeMulligan, VerifyKeptMulliganTransition and VerifyMulliganEffects passed;
enlargedopeningcorners/counts/clock/cancel/stalecallback, nativeFXtiming/pause/
resourcecleanup retained. No unnecessary unchangedshader reruns.
Actual1240×700normal3card screen capture after1.5s inspected, no modelinjection;
Docs/Previews/Mulligan-projection-corrected.png. Not a realtimevideo/parityapproval.
Final cleanHearthstoneTable14roots,PlaySTOPPED,auto-tickOFF,temporaryviewport
removed/prior safeFullHD restored. CurrentConsole0errors/0warnings. Pipeline
historicalerrors retain failedpreview; no manualclear/filter. No build/fullmatch/
audio/performance claim. Userunrelated4files remainexcludedbelow.

## Runtime / authoring / next

NativeMulliganProjection onmulliganPanel owns responsivecamera/groupbindings.
NativeMulliganConfirmSurface.presentationOffset iszero normally; banner uses it
for matchedpaper/text/FXtranslation. Tools/InstallMulliganProjection.cs MUST RUN
LAST after existingnarrowConfirm/ambient/originaleffects installers (they replace
banner references). Caches read-only originalMeshdata inEdit; no liveMeshreads.
Tools/VerifyMulliganProjection.cs verifies framing. PrepareMulliganProjectionEvidence
reproduces source audit. Keep normalboard/mana/handcamera untouched. FOV25 was
Mercenaries-specific; referencefit isn't proof that camera switched there.
Next Highreview: inspect correctedcomposition and residualdifferences. Later broad
sourcework stilloriginalgoldenvariants/portraitanimation/audio/fullopening/Coin/
lighting. Do not reintroduce guesses or overwrite improvedeffects.

## Installed source effects

- Banner: original GlowOutline mesh, banner atlas/cloud texture and scrolling
  AddMultiplyFX math/time/20.3native particle systems with original modules,
  gradients/shapes/emission/velocity/size/rotation/transforms. Existing parchment/
  text/ChoiceBanner position/scales unchanged. Originalbody depth-only pass ensures
  behind-particles are occluded without repainting the existingUIparchment.
- Confirm: originalEcho mesh/tint and AllyInHandScryLines alpha/enabled curves at
  speed1.5. AnimationPlaythroughAction starts clip then immediatelyFinish; original
  State4 .2Wait controls transition, Echo continues ~.9s. State2 body/mainGlow,
  native3particle systems and linear.4captionfade. One-frame Birth dispatch and
  scaled time preserved. No new gameplay/clock/Coin/AI or decision delay.
- Exact3particle shaderfamilies recovered asDXBC: motes ColorMul affectsRGBA and
  _Color (staleTintignored), additive2vertexTint, transparentIntensity/Alpha.
  SavedsecondaryGlowIntensity0 contributeszero. OriginalColor upload follows
  currentLinearUnitysemantics; GPUoracle explicitly tests that path.
- NativeMulliganParticleSet uses original native systems, worldrenderersOFF and
  AlwaysSimulate scheduler adaptation. World BakeRotationAndScale|BakePosition,
  identitydrawmatrix; initialdouble-rotation causingstreaks corrected andguarded.
- Surface shared originalmesh drawlists in small croppedHDRtargets; premultUI
  coverage adapter permits additive halos with no opaque rectangles.32pixelbucket
  grow-only active allocation avoids particlebounds churn; disable/menu releases
  GPUtargets/commandbuffers, meshes andownedConfirmroot. No fullboardimage/newart.

## Actual checks and limits

Final production compileclean after originalbanner depth integration.
VerifyMulliganEffectShaders12independentGPUcases passed: sourceRGBA/ColorMul/tint/
Intensity/Alpha, cloudUV/time/bilinear sampling/saturation andcoverage blend.
VerifyMulliganDepth passed front/backocclusion and no depth-only colour/alpha write.
VerifyMulliganEffects BOTHstarters atactual1240×700 and1920×1080passed original
Echo/caption/State4 timing,scaledpause,6nativePSparticles,world-upbillboards,
noinput/worldduplicates,menuGPU/mesh/rootcleanup,restart/mid-birthcancel.
VerifyNativeMulliganConfirm bothstarters passed withsource-readywait, realcard/button
raycasts, pose/font/hover,keep/replacement andmenu/deck/restart/orphanguard.
VerifyNativeMulligan and VerifyKeptMulliganTransition bothstarters passed; existing
sourcegeometry/identities/clock/cancel/stalecallback behavior retained. Those flow
checks preceded only finalbannerdepth change; lifecycle/depth were rerunafter.
VerifyOriginalConfirmRendering6cases passed; fullcamera-vs-crop body/mainGlow
projection at1240×700passed with sourceEffects intentionallyisolated=false during
oracle. Not a claim dynamicPS equalsfulloriginalcompositor.

Actual source=screen1240×700normal3card capture inspected after settling (age~23s,
caption1,251Confirm/283bannerparticles atsample), no model injection. Tracked
Docs/Previews/Mulligan-original-effects.png. Native particles random; staticimage
isnot realtimevideo. Timeline/pause was exercised by liveverificationfixture.
No build/fullmatch/audio listening/performanceprofile/userparityapproval claim.
Final savedHearthstoneTable CLEAN14roots, PlaySTOPPED, auto-tickOFF, temporary
1240×700entry removed, safeFullHD restored. CurrentConsole0errors/0warnings, no
clearing/filtering; Pipeline session retains4old diagnostic/importwarnings.

## Files / next work

Docs/Recovery/Mulligan-original-effects-integration.md is fullintegration/limits.
Mulligan-effect-shader-source/ containsoriginalprograms/serializedstates/hashes;
Mulligan-effect-timing-source/ containsoriginal IL/hash. Earlier source docs and
Mulligan-high-visual-review.md remain measured layout/reference evidence.
Runtime: NativeMulliganBannerEffects, NativeMulliganParticleSet,
NativeMulliganConfirmPresentation/Surface. Shaders underArt/NativeMulliganEffects.
Sourcecopies: Art/NativeMulliganBannerEffects and NativeMulliganConfirmEffects,
withsourceConfiguration hashes and safe native-only prefabs. No originalclient
scripts/Animation players. AnimationUtility reads original curves inauthoring;
NEVERSampleAnimation mixedclips (nativecrash), neverexecuteoriginalclientlogic.

Canonical prep PrepareNativeMulliganBannerEffects.py (normalbanner; --confirm for
particle-onlyroot), shader/timingEvidence scripts. Preparation resetscopiedmaterials;
do NOT blindly rerun overcompatibilitybindings. CleanEdit authoring order:
InstallNativeMulliganConfirm, InstallMulliganAmbientAdapter, THEN
InstallOriginalMulliganEffects, then InstallMulliganProjection LAST. Effects installer rebindsoriginalcurves; projection installer rebindscurrentbanner and cachesgeometry. Do NOT
rerun oldbroadInstallNativeMulligan; it resetsapprovedcontrols/shade/layout.

Remaining: measuredcard/header/controlproportions, goldenvariants/portraitanimation,
sourceSoundDef/audiohookup, fullintro/deal/replacement/Coin/boardlightingsequence.
OriginalConfirm2AudioSources have nullserializedclips; no guessedbirthsound added.
Backgroundblueambient remains explicitunlit-renderer multiplier, not fullsource
Diffuse/Split/Mask lighting. NativePSUnity6/bakedsorting/HDR/UIcoverage/colourtransfer
remain compatibility. No arbitraryzoom/scale/position or inventedmotion inserted.
Next Highreview should assessnewglows/particles againstPaladinreference, keeping
currentbaseline. ReturnUltra for nextsourcecomposition/fullopeninginvestigation.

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
