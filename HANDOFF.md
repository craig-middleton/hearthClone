# HearthClone — rolling handoff

4 December2026 hotfix after0e6278b. User reported a large Confirm label on every
screen. Found EXACT orphan: Temporary active Confirm text canvas/Temporary Confirm
source glyph generator, sceneNULL, DontSave root, stillactive after an earlier
failed authoring run. This was NOT the actual mulligancontrol's visibility logic.
Removed1ownedorphan from LIVE Editor without navigating/resetting user'smatch.
Secondcleanup removed0; globalTMPscan found0temporaryConfirm labels; liveGameView
capture shows middleclear/realConfirm inactive. Current USER PLAY SESSION LEFT
RUNNING/untouched, NOT stopped orautotickchanged bythishotfix.

Tools/InstallNativeMulliganConfirm.cs now wraps glyph generation intry/finally so
DestroyImmediate(textStage) alwaysruns; dry-runcompilation passed. New narrowrepair
Tools/CleanupMulliganConfirmPreview.cs only matches ownedname+DontSave+glyphchild,
neverrealbutton/fontassets. No runtime/scene/art changes inthishotfix. Didnot reset
currentgame to testmenu/collection; the removedpersistentcanvas was screenindependent.
Previouscontroltests below testedrealcontrol only and missedthisEditororphan.
Docs/Recovery/Confirm-preview-regression.md records cause/fix/verification limits.

Use git log -1 for containingcommit. Previousverified/pushed baseline0e6278b.
SINGLEhand off included in SAME maincommit; verifyremote beforepushclaim. Recommend
High for next routinevisualreview; no settingchange requested duringurgentbugfix.

## Completed here

- User reported weird/mispositioned Confirm. Source revealed old UI used alternate
  MulliganManager/ConfirmButton widget atX1000; normalconstructed uses dynamically
  loaded MulliganButton.prefab. Correct128vertexbutton mesh/nativebevel/textureST,
  rootScale1.1471478 and runtimepose(-7.740872,2.87161303,-8.0540152), Euler90/90/90.
- Existinghero/shade overlay hidesdirectworldbutton; NativeMulliganConfirmPresentation
  projects fullsourcebody and glyphs into sameUI composition, sourcefaceculling and
  depthordering bakedfornormalcamera. No fullboardplate/new art. Inputrectangle
  projects originalROOTcollider1.9x.9x.28. Hovercopies onlysourceMouseOverBoneWORLD
  position; exitrestorescachedlocalpos, no inventedtween. Canonicalactor safeclasses
  onlyTransforms/MeshFilters/MeshRenderers; source scripts neverexecuted/imported.
- Caption now exactoriginalBelwe_Outline TTF in dedicatedstaticTMPatlas with7glyphs;
  oldnumeric-onlyfontfallback removed. Source40font/5charactersize/.81x.47box,
  blackoutline2 conversion. Project28usedvertices/42indices, fullUV0.w+UV1; avoidTMP
  sparebufferquad. BodyshaderDXBC provesLightingBlend0/defaultwhite+textureRGB.
  Settledbody/text only; sourceBirthfade/motes/echo timing stillnotinstalled.
-47baseline titlePNGs rebakedfromoriginalsharedBelwe/actorformatting, uniforminkfit
  andcentering, replacing Y-onlystretch. Descenders/longnames nowfit withoutborder
  clipping. All47installedSHA/borderchecksrecorded; existingPNGpaths/GUIDs/meshes/
  UV/art/data/libraryrefs retained.2priorstudy overridesretainpriorassets. Canonical
  Tools/InstallSourceCardTitles.cs; RefreshNativeCardNames uses samebaker. Owned
  titlepreviewfolder deleted; no unrelatedfont/materialSaveAssets performed.
- Kept-card phase sampled/inspected atactual1136x768:.08s pausedsample3snapshots,
  clockoff. This is controlledphaseevidence, not recordedrealtimeanimation.
- Coin research/provenance complete: physicalCoin starts BEFOREConfirm afterbase
  deal/1.1swait/hooks, then2swait andbonusfourthcard; postconfirmBirth continuesrig.
  No wrongpostconfirmCoinDrop installed. ExactCoin-cardSummon override stillunproven;
  fullinitialdeal/Coin/board sequencing remains nextmajorstep.

## Actual verification

- Final productioncompilation clean. New narrowConfirminstaller completed/savedscene.
- Fresh VerifyNativeMulliganConfirm passedBOTHstarters: canonical128body/28glyph
  vertices inliveCanvas, sourcepose/scale, no unsafeactorcomponents, realvisiblecentre
  raycast/click, exacthover/restore, confirm/menu/restartcleanup.
- Fresh VerifyNativeCards passed nativevalues/curvedtitlebinding/concealment,
  mulliganidentity/tint/raycasts, hover/dragghost andcollection/manualreveal checks.
- Fresh enhancedVerifyKeptMulliganTransition passed both3/4starters, no premature
  Coin/draw/AI/clock, input/reentry, identities/counts/cancel/stalecallback/restart;
  sourceprojectedcorners at0/.5, outExpo.125point andscaledTimepause included.
-47installed titlePNGhashes verified againstmanifest; allclearcaptureedges. Compared
  sameaspect/injected3cardtitlefixture before/after (NOT normaldeal). NewConfirm
  inspected innormal seeded4cardmulligan. Trackedpreviews underDocs/Previews.
- Final HearthstoneTable clean14roots, PlaySTOPPED, auto-tickOFF, referenceGameView
  restored tosafeFullHD. FinalConsole0errors/0warnings withoutfiltering. No savedtest
  fixture. No fullmatch/build/audio/profile/wholevisualparityclaim.

## Files / next effort boundary

Main integration/evidence: Docs/Recovery/Confirm-and-title-integration.md,
Original-mulligan-confirm-source.md, Mulligan-confirm-assets-source.md and
Mulligan-confirm-{source,shader-source}/. Card-title-fit-manifest.json and
Card-titles-before/after.png. Normal screenshot Original-mulligan-confirm.png;
Kept-card-exit-sample.png ispausedphase only. SourceCoin docs:
Original-Coin-opening-sequence.md, Coin-opening-assets-source.md/.json,
Coin-opening-source/. Prep/authoring/verification scripts underTools.

Current effort ULTRA last explicitlyconfirmed. This sourcebutton/title checkpoint
is finished. Recommend HIGH for Craig's next visual review/routine layout work and
PAUSE for switch/continue. Agent cannot inspect/change UI effort. RecommendULTRA
again before majororiginalinitialdeal/Coin/shader/sequence reconstruction.

User focus remains firstTWO PLAYERturns inclopponent turns using ONLY laptoporiginal
assets/transforms/curves/fonts/audio. Screenshotreference:
/home/craig-middleton/Pictures/Screenshots/Screenshot From 2026-11-13 13-25-59.png
Late10mana/Warlock/fullboard isappearance, not openingrules/classchange. Preserve
approvedboard/mana/sourceportraits, FOV34.870445/heightmatch/rows andsourcegreen shader.
Unfinished: fullintro/deal/Coin/replacement/board split/lights/powerfade/sounds,
sourcehandgeometry, history/lighting and15prototypeidentity/artbindings. GlyphTMP/
outline/projection/depthcomposition are compatibility, not exactUberText shader.
No arbitrarysourcewidening or fakeCoinplane. Keep-all .5phase remainsinstalled;
wholeopeningclockstilldiffers fromoriginalCoin-dependentboardwait. Sourcebutton
Birthglow/motes/intro omitted honestly; ordinarysettledcontrol isrestored.

## Workspace / safe continuation

Project /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
GitHub https://github.com/craig-middleton/hearthClone.git — main,GitLFS. Unity6000.6.9f1
open; Hubonly ifneeded. Never SampleAnimation mixedoriginalclips (nativecrash),
never execute/importclientmanagedlogic. Source recovery/Steam/Desktop paths and
hashes inDocs; GitHub alone doesnot provideexternalLaptop source/Editor access.
Tools/editor_api.py readsignoredcredentialsprivately; neverprinttokens. Freshnetwork
permission granted4December. SerializeAPIcommands, finishlongscriptsbeforecapture;
longscriptsneedlongHTTPtimeout too. VerifyPlaystate beforefixture; neverrunUIShowMenu
inEdit. Restorefixture/GameView, StopPlay, auto-tickOFF; never savefixtures.
Keep safeFullHD;1136x768reference fitsreported128MBbudget. Don'trestore4Kindex6.

## Preserve unrelated/unowned files — EXCLUDE

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

All intendedbutton/title/sourceevidence/docs belong incheckpoint. No secondcommit
solely to addcontaininghash; verify origin/main andLFS afterpush.
