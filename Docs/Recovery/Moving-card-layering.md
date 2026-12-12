# Moving cards above board dimming

12 December2026. Repair to opening checkpoint ad52ad2. The board and hero UI
receive the existing ambient multiplier; cards should retain their own paint.

## Cause and implementation

Initial deal, kept-card exit and Coin-card snapshots used world-space Canvases.
Their camera rendered before the Screen Space Overlay dimming graphic, so that
graphic multiplied the cards along with the board. Changing card tint or source
motion would not repair this ordering error.

NativeMovingCardStage now isolates only moving card Canvases in a transparent
HDR colour/depth-stencil target. A RawImage in the existing overlay composites
that pass above dimming. This captures no board/hero/background art and adds no
replacement texture, geometry or animation. Normal Canvas rendering retains TMP
uploads/submeshes, masks/stencil pop instructions and perspective-correct UVs.
CPU projection was rejected because ordinary overlay clipW would make UVs affine
and TMP can bypass Graphic mesh modifiers.

Each active presenter owns one stage: friendly draws/kept cards, opposing draws,
or initial deal/Coin-card. Original poses remain local source coordinates under
an isolated translated stage. Its camera copies the appropriate existing camera
and adds that same translation, preserving the projection matrix. Opening uses
the existing reference-derived mulligan projector; ordinary draws use the normal
board camera. Source cameras, FOV/framing, timings, card identities and model rules
are unchanged. Front/back dispatch and native material/mesh/UV/text bindings stay.

Layer29 plus separated capture locations prevent other cameras/stages from seeing
these cards. Offsets (2000+slot*2000,2000,2000) avoid the numerical error observed
at24000–32000. Their translation is a capture isolation detail, not changed source
placement. The scene ambient graphic also moves below both persistent hand
panels, so bright snapshots do not hand back into a dimmed card at animation end.
Board/hero/HUD underlay and settled mulligan composition retain their order.
Tools/InstallMovingCardLayers.cs applies only this sibling change; canonical
InstallOriginalOpening.cs reproduces it. No broad art installer was rerun.

Targets follow the current viewport, capped at2,236,962 pixels per stage, and use
24-bit depth/stencil. Each FullHD HDR colour target is about16.6MB plus depth;
this is not an aggregate memory budget or a performance certification. Allocation
is reused until resize, released on resize, last flight, reset/menu or disposal.
Cameras, overlay graphics and composite materials are owned and destroyed too.
No new AudioListener, input receiver or permanent source camera is introduced.

## Verification

Fresh production compilation clean. VerifyMovingCardProjection passes9 cases:
3viewports1240x700/1200x900/1920x1080 × front/tilted/back. 15,945 native layer,
TMP and back vertices match an independent source-world projection; UV/UV1,
normals, colours, triangle order and material/texture references retained.
Viewport resize/old RT release, source camera unchanged, input exclusion,
visibility, alpha restoration and camera/image/root/texture cleanup pass.
The final run also checks both static hands above ambient after scene repair.

Before the final sibling-only scene repair, the full live group passed:
VerifyOriginalOpening(both starters/cancel/pause/clock/count/identity),
VerifyKeptMulliganTransition(both starters/endpoint corners/source easing),
VerifyOriginalDrawAndDecks(refresh/endpoint/nonblocking/restart),
VerifyNativeMulligan, VerifyNativeMulliganConfirm, VerifyMulliganProjection(6layouts),
and VerifyMulliganEffects(original effects/pause/cleanup). After that repair,
VerifyMovingCardProjection and VerifyKeptMulliganTransition were rerun and PASS. No scene fixture or synthetic gameplay state saved.

Paused actual1240x700 second-player flip captured before final hand sibling change.
Toggling only ambient.enabled off/on produced exact zero RGB difference across
three interior card regions (125x200,125x200,115x170 pixels); board region changed
by meanRGB(160.25,125.46,75.64). This independently confirms cards bypass ambient.
Final normal-deal/exit captures were inspected: Docs/Previews/Moving-cards-fixed-flip.png,
Moving-cards-fixed-kept.png and Moving-cards-fixed-Coin-reflow.png; not a video or exact
client screenshot parity claim. Coin frame can differ with sampled animation age.

## Compatibility limits / next review

Current native faces remain layered/flattened UI adapters. Transparent UI shaders
with straight alpha can accumulate squared edge alpha in a transparent target;
compositing may differ at translucent rims compared with direct rendering.
Opaque card interior invariance is verified; no exact halo/compositor equivalence
is claimed. No source shader colour/curve tuning was made for this ordering fix.
Original intro/result-text, replacement-return, some audio/legacy emitter bindings
and full lighting recovery remain separate unfinished work from the opening audit.

High is appropriate for the next visual review; pause for Craig's effort switch.
