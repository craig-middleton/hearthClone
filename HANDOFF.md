# HearthClone — rolling handoff

11 December2026: High review of original banner/Confirm effects completed.
Previous verified/pushed implementation0852451. This checkpoint adds review notes
ONLY; no production code/art/layout/camera/scene change. Use git log -1 for commit.

## User / effort boundary

Craig explicitly switched to HIGH and requested reference review. Source effects
are a clear improvement; no new user approval of exact parity. No per-Unity-launch
announcements needed; preserve active user matches. This review began in clean Edit.
Recommend ULTRA for next source viewport/projection/composition investigation and
PAUSE for Craig to switch/continue. Agent cannot inspect/change effort itself.
Do not make guessed camera/position/radiance changes at this review boundary.

## Fresh review / next priority

Docs/Recovery/Mulligan-effects-visual-review.md records findings/limits. Two fresh
normal seeded3card frames at ACTUAL1240×700 inspected, no model injection. First
at BirthAge1.52/caption1/168Confirm+251bannerparticles. Source bluebanner outline,
clouds/motes and Confirmmotes/gas now present; no obvious opaquequad or oldbillboard
streaking in samples. These are snapshots, not realtimeanimation recording.
Reference localJPEG now missing fromDownloads; scoped filename search found no
replacement. Review used attachedreference already seen inthread plus earlier
approximate measurements; no new pixel-equality/colour score claimed.
Currentlocal evidence: chat outputs/Mulligan-effects-High-review-{A,B}.png.
Existing tracked Mulligan-original-effects.png remains representative; no duplicates.

Biggest remaining discrepancy is composition: row remains narrower/smaller, header
lower/narrower, Confirmhigher/smaller. Earlier620×350metrics stillapply because layout
unchanged: rowcentres201/312/423 vsref~172/320/469; rowY165.8 nearref165–168.
ConfirmY276.6 vs~313,width55.4 vs~70–73; header top41 vsnear5. Neweffects reduce
missingvisualenergy; reference rim still sharper/bluer and ourshaze softer/purpler.
Do NOT tune colours/density by guess before spatial context is resolved.
Next Ultra: trace full source camera projection/aspect/viewport mapping and runtime
parenttransforms so cardscale/spacing/header/Confirm can be corrected coherently.
Normal approvedboard/mana and near-correct cardrowY must remain. SourceFOV25 was
Mercenaries-specific, not proven constructedmulligan zoom. Goldenvariants and full
intro/deal/replacement/Coin/lights/audio remain unfinished.

Final Unity CLEAN14roots,PlaySTOPPED,auto-tickOFF,temporaryviewportremoved/prior
safeFullHDrestored. CurrentConsole0errors/0warnings (Pipeline4oldwarnings), no
clearing/filtering. No gameplayregressions/build/audio/performance suite rerun on
this visual-only review. Historical implementation checks below retain their scope.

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
