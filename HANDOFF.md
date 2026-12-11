# HearthClone — rolling handoff

11 December2026: Ultra original banner/Confirm effects integrated and verified.
Previous verified/pushed checkpoint042e0d9 (High visual review); implementation
baseline22ba3ce. Use git log -1 for containing commit. This checkpoint changes
runtime effects, safe original asset copies, shaders, narrow installer/tests,
source evidence, scene and screenshot. Improved layout is preserved.

## User / effort boundary

Craig explicitly switched to ULTRA and asked for original banner glow and Confirm
effects; resumed with “continue” after worker usage limits. Root completed the work.
He previously said “that looks much better”; preserve improved board/layout.
No per-Unity-launch announcements needed. Preserve any active user match.
Recommend HIGH for next visual review and PAUSE for Craig to switch/continue.
Agent cannot inspect/change effort. Return Ultra for future complex source opening.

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
InstallOriginalMulliganEffects. LastinstallsFX and rebindsoriginalcurves. Do NOT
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
