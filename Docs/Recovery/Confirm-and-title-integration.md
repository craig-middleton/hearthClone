# Confirm control and card-title checkpoint

Later 10 December Ultra corrections supersede the settled-only/no-glow adapter: see [reference comparison](Mulligan-reference-comparison.md). Earlier results below describe their own checkpoint.

4 December2026. User reported a strange-looking/mispositioned Confirm button while
credits were running out; resumed after interruption to finish verification.

## Ordinary Confirm corrected

The previous flatcontrol was baked from MulliganManager/ConfirmButton, an alternate
widget parked at sourceX1000. Normal constructed mulligan instead dynamicallyloads
MulliganButton.prefab/NormalButton. Source proof is in
Original-mulligan-confirm-source.md, Mulligan-confirm-source/ and
Mulligan-confirm-assets-source.md. The canonical128vertex bevel mesh, original
textureST, source childtransforms and rootScale1.1471478 are preserved. Runtimepose
is(-7.740872,2.87161303,-8.0540152), Euler90/90/90: startingzoneX, friendlyhandY and
friendlyheroZ. This places Confirm near/in front of the hero, not legacyY−155.

A direct world render was hidden behind this project's overlay hero/shade. The
adapter projects every sourcebodyvertex into the existing overlay composition,
with camera-facing triangles sortedfar-to-near, originalUV0/ST and sourceopaque
textureRGB. Actual bodyshaderDXBC proves LightingBlend0 uses defaultwhite vertices
and textureRGB; saved_Color is stale. No new button painting or boardoverlay.
Projection/affineUV/depth composition remain compatibility, not bit-exact world
rasterization. Source introfade/motes/echo are not installed; settledbody/text are.

Caption uses original Belwe_Outline.ttf (samebyte-exact file already in splatSource),
a dedicated static TMP atlas containing all seven Confirm glyphs, source40font/
5character-size and .81x.47 fitting, blackoutline2 using documented TMPconversion.
The old reusedfontasset held onlynumericglyphs and would fallback; this atlas avoids
that. Sourceglyphgeometry/UV0.w/UV1 is projected with the same proven splatadapter.
TMPcapacity32 is truncated to28 usedvertices,42indices. No fontfallback artwork.

Input retains the existing Button/controller. Its rectangle comes from projecting
all8 original rootcollider corners(1.9,.9,.28), not a fixed170x85 guess. Hover copies
only MouseOverBone WORLDposition onto the sourcebuttonchild; exit restores original
localposition, with no addedtween. Normal menu/confirm disabling hides theownedactor
and overlaychildren. Authoring: Tools/PrepareNativeMulliganConfirm.py then
Tools/InstallNativeMulliganConfirm.cs; narrowSaveAssetIfDirty, savedscene14roots.

![Correct ordinary source Confirm](../Previews/Original-mulligan-confirm.png)

## Card titles corrected

The older generic name baker stretched Y independently. All47baseline titlePNGs
now use original shared actor source typography: Belwe; minion1.9x.3/font40min20,
spell1.9x.28/font40min30, outlined fit-without-growth. TMP conversion additionally
centres actual ink and fits it UNIFORMLY inside outline padding; no glyphaxis stretch.
This also prevents descender/longtitle clipping (initialpreview exposed9 duplicated
entries touching edges, including ArcaneExplosion). Final47 previews have noborder
ink and were copied over originalPNGs withGUIDs retained. NoCardData, portrait,
mesh/UV, stat, cost or libraryreference changed. Existingtwo source-study overrides
remain their prior assets; no claim of exact original UberText rasterkernel.
Canonical titletool: Tools/InstallSourceCardTitles.cs, generating/validating ALL
previews before any install. Old RefreshNativeCardNames now uses the same baker.
Manifest includes47before/after hashes and bordercheck; ownedpreviewfolderdeleted.

![Before title fit](../Previews/Card-titles-before.png)
![After title fit](../Previews/Card-titles-after.png)

Those titlecomparison frames use a disposable injected three-card hand; not a
normaldeal. Same1136x768aspect/layout/cards were used. Confirm remainedlegacy in
those frames; the separate normal seed above shows the newcontrol.

## Actual validation

Fresh production compilation clean. VerifyNativeMulliganConfirm passed forcedboth
starters: sourcepose/scale,128body/28glyphvertices in liveCanvas meshes, no unsafe
sourcebehaviours, no input interception, realcentre raycast/click, exacthover/restore,
confirm/menu/restartcleanup. VerifyNativeCards passed rebind/nativecurvednames,
face-down concealment, mulliganidentity/tint/raycasts, hover/dragghost, collection and
manualreveal/reconceal. Enhancedkept-phase verification also rerun; see handoff for
finalresult. Installed47PNG hashes and transparentcaptureedges independentlychecked.

Kept-card sourcephase was visuallyinspected at paused.08s at actual1136x768 with
threeactive snapshots/no runningclock. Kept-card-exit-sample.png is controlledphase
evidence, not a recorded realtimeanimation or fullopeningparity approval.

## Coin research, not installed

CanonicalCoin rig starts BEFOREConfirm after basedeal/hook/1.1s delay, then2s wait
and bonusfourthcard/sourceUIenable. PostconfirmBirth continues that existingrig;
fullsourceCoin-cardSummon binding stillunproven. See Original-Coin-opening-sequence.md,
Coin-opening-source/ and Coin-opening-assets-source.json/.md. No guessed postconfirm
CoinDrop effect was installed. Nextmajor sourcework mustrestore the initialdeal/Coin
ordering and checkedshader/particle/audio dependencies. Broader prototypeidentities,
lighting, history and intro/deal/replacement/board choreography remain incomplete.
