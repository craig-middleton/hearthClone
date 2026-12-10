# Mulligan reference comparison and corrections

10 December 2026. Craig supplied hs-paladin-mulligan-2.jpg and asked what was missing.
The supplied 620×350 image is appearance evidence, not a replacement game asset or
an instruction to change the Mage/Warrior pool into a golden Paladin deck.
Local reference: /home/craig-middleton/Downloads/hs-paladin-mulligan-2.jpg
SHA256: 4266c95ae53495e0c7de4b6e158391af66c6ac75cffc7387475f5c68ef760589
The reference remains external to Git; before/after captures below are tracked.

## Differences identified

| Area | Before this pass | Reference / current remaining gap |
|---|---|---|
| Background | Bright warm board with arbitrary .4 black shade | Strong dim blue background; original source uses ambient(.1607843,.1921569,.282353), directional0 |
| Row spacing | Initial-deal W/(count+1) treated as settled | Settled source uses W/count, giving wider3/4card rows |
| Row height | Historical75UIunit lift | Source desktop extra offset0; actual camera projection now used |
| Per-card badges | Green KEEP shown under every kept card | Ordinary source starts with no badges; only replacement shows X/label |
| Confirm | Body+text only, affine projected UVs | Original persistent main Glow was incorrectly omitted; original mesh perspective/depth now restored |
| Header | Original parchment/text without full glow/motes | Reference has blue scrolling glow and particles; still missing |
| Proportions | Banner lower/smaller, Confirm higher/smaller, cards smaller than reference | Still different. Source camera/bones/scale verified; no arbitrary zoom or rescale installed |
| Card finish | Normal frames and static portraits | Supplied example has golden frames/portraits/effects; those require actual golden variants |
| Motion/audio | Partial settled screen and keep-all exit | Full source banner/Confirm birth, motes, deal/replacement/Coin choreography and sound remain incomplete |

The green selectable outlines already exist and remain intact. Golden/non-golden
frame and type/font differences should not be conflated with a missing blue layer.
The screenshot's exact game era is not established; no claim that it is the current
live client. Current-live rules remain the selected project baseline.

## Implemented here

Corrected settled three/four-card midpoint spacing, removed initial Keep graphics,
and removed the75unit screen offset (both default and scene serialization). Retained
replacement X/label, green glows, selection identity and existing transition rules.
Source proof: Mulligan-settled-state-source.md. Desktop cardHeightOffset0,
worldY=friendlyHandY and worldZ=startingZoneZ−.3 are source placement. Source camera
FOV34.870445 and card scale1.1 are preserved. FOV25 is referenced by Mercenaries
mission camera zoom, not a proven constructed-mulligan camera state. Original
ChoiceBanner bone and wrapper scale match current installer; reference proportion
matching needs further investigation, not a guessed generic zoom.

NativeMulliganConfirmSurface now renders ORIGINAL128vertexbody+4vertexmainGlow
through the board camera into one cropped, button-sized ARGBHalf depth target.
Original body ST(.95,.95)+(.025,.025), opaque RGB and face culling are preserved.
Main glow uses original mesh/UV/transform, source Color tint and source additive
formula/pass; no looping pulse is invented. SetColor follows Unity's original Color
property path (Linear project converts RGB; alpha unchanged). Output alpha carries
body coverage; a premultiplied UI pass combines body and additive light over existing
UI. Caption remains original-font TMP projection. On disable/destroy/resize, owned
GPU targets/command buffers are released; original world renderers remain off.
This fixes the former affine depth/UV approximation without a full-board image,
new artwork, per-card cameras or changed game input. Birth/Echo/particles remain out.

MulliganAmbientAdapter replaces the existing grey shade with a compatibility
MULTIPLIER on the rendered board/hero/HUD underlay, before cards/header/Confirm.
It uses the recovered ambient colour converted to the current Linear colour space.
It is necessary because current board/hero adapters are unlit and ignore the real
ambient/directional state. The three original diffuse/split/mask shader families,
normal-dependent lighting, exact original colour transfer and3second RaiseTheLights
sequence are NOT restored by this pass. It is an explicit rendering adaptation,
not proof that ambientLight itself is a fullscreen tint. No source geometry,
paintings, approved normal board framing or mana socket changed.

Before, normal seeded3card opening, ACTUAL1240×700 viewport:

![Before](../Previews/Mulligan-reference-before.png)

After, same seed/starter/aspect/cards, no model injection:

![After](../Previews/Mulligan-reference-after.png)

## Actual verification and limits

- Fresh final production compilation clean. Narrow installers saved14-root scene.
- VerifyNativeMulligan passed after final zero-offset change: independent source
 3/4X endpoints, independent actual-screen-centre projection, no initial badge,
 replacement/deselection/glow/per-copy identity and full viewport dismissal.
- VerifyNativeMulliganConfirm passed both starters/keep-all/replacement, real
 card/Confirm raycasts, original pose/font/hover, owned target cleanup,
 menu/deck/restart cleanup and global orphan-preview guard.
- VerifyKeptMulliganTransition passed BOTH starters after final geometry change,
 including corner continuity/outExpo/scaled-time, deferred Coin/draw/AI/clock,
 cancellation/reentry/stale completion and identity/count checks.
- VerifyOriginalConfirmRendering passed6 independent additive texture/tint/alpha
 GPU cases, including zero-alpha Echo and original Color-property upload conversion.
 An initial test expected raw tint RGB and exposed the Color upload conversion;
 oracle was corrected, production upload was retained.
- VerifyOriginalConfirmProjection independently renders a full-camera reference,
 then crops its readback. At1240×700,1136×768,1920×1080 it matches the owned cropped
 surface with mean per-channel error≤.000002, maximum≤.000977 and0>.02 error pixels.
 Outside-body additive light, coverage, UI bounds, release/destroy/re-enable pass.
- VerifyMulliganAmbientAdapter passes source endpoint/conversion, independent
 multiplicative RGB/retained alpha, clip inside/outside and nonblocking live Image.
- Earlier body-only4738pixel readback matched original source texture sampling
 (mean8bit error.280,95th percentile1). Extra sRGB encode/decode predictions produced
 mean errors41/56, supporting no arbitrary body colour correction. This measured
 the old affine body, not the new complete scene or reference pixel equality.
- Final Edit clean/not dirty,14roots, Play stopped, auto-tick off, safeFullHD restored,
 temporary viewport entries removed, Console0errors/0warnings without clearing.
 No build, full match, audio listening, performance or user visual approval claim.

Canonical narrow authoring: Tools/InstallNativeMulliganConfirm.cs, then
Tools/InstallMulliganAmbientAdapter.cs (also removes historical row lift). Do not rerun
old broad InstallNativeMulligan over this scene: it authors the superseded Confirm,
black shade and older layout. Source/verification tools are under Tools/.

Next review: compare the tracked after image with Craig's supplied reference in
High. Remaining source work should return to Ultra: banner glow/motes and Confirm
birth/particles, source camera/viewport composition investigation, golden variants
where requested, then initial deal/Coin/board-lighting sequence. Do not call this
screen identical; header/control/card proportions and full effects remain visibly
unfinished.
