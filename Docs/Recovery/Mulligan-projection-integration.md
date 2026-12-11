# Mulligan composition correction

11 December2026. Craig explicitly selected Ultra to investigate viewport/projection
and fix the layout against his attached Paladin reference. Previous verified/pushed
checkpoint2208a0a; use git log -1 for this containing checkpoint.

## Finding and evidence boundary

The source audit did NOT establish a hidden4:3camera law. Source maincamera is
vertical34.870445, fullviewport/unit hierarchy.48clientDLLs were scanned; ordinary
projection/aspect/viewport overrides were not found. CameraOverridePass exists but
its caller is PopupRoot, not an established ordinary mulligan framing path. Header
aspect-position components belong only to mana trays, not the ChoiceBanner chain.
See Mulligan-projection-source-audit.md and reproducible evidence under
Mulligan-projection-source/. Current normal camera matches raw source values.

Card mesh normalization/Canvas scaling were also internally consistent. The common
image discrepancy was close to1.33×, rather than an extra card-only scale. To fulfill
the requested reference appearance, this change installs an EXPLICITLY reference-
derived compatibility framing adapter.4:3 designaspect and2%header topmargin are
calibration choices, not recovered current-client runtime constants. The original
referenceJPEG is absent locally; the attached image and prior approximate bounds
remain the reference. No exact pixel-equality claim is made.

## Implementation

NativeMulliganProjection uses a disabled, zero-culling, no-audio projection-only
Camera. It follows the normal camera's pose and uses the original baseFOV, with
verticalFOV=2atan(tan(baseFOV/2)×designAspect/actualAspect). At1240×700 this is26.5996.
This retains the design view width while the window changes. The original main
board camera is unchanged, including its pose/FOV/projection policy and hand-draw
routing. No geometry, paintings, source cardScale1.1, original worldanchors, shader
colours, particles or timings were changed by this pass.

All mulligan visual consumers share that projection: card positions/sizes/badges,
Confirm body/caption/collider/effects and bannerglow/particles. Existing parchment
and source text anchors now project responsively instead of remaining frozen at
the old installer viewport. Source headline/caption corner data is preserved.
The entire banner group receives one shared screen-space translation placing the
paper's upper bound at2%viewportheight; text andFX follow together. This prevents
the wider composition clipping the banner. It is a disclosed reference layout
adaptation, not a claim that the original ChoiceBanner bone moved.

Meshes may be non-readable in Play. Authoring caches original banner vertices and
text corners; runtime projection uses those serialized arrays. The initial margin
preview exposed an attempted live mesh read and invalid transforms/error flood.
That preview was stopped, cached authoring data installed, and finite/empty-cache
guards added. A regression fixture injects missing/NaNcache data and confirms the
valid layout survives. No invalid runtime layout was saved into the scene.

## Measured improvement

Values use620×350reference coordinates. Earlier reference values are approximate,
not new measurements of the missingJPEG. Cardpositions are independently checked
by live fixtures; Confirm values follow original geometry/projection calculation.

| Item | Before | Corrected | Reference approximately |
|---|---:|---:|---:|
| Three card X centres |201,312,423|165,312,460|172,320,469|
| Card centre spacing |111|147|148–149|
| Card row Y centre |165.8|162.7|165–168|
| Confirm body Y centre |276.6|310.0|313|
| Confirm body width |55.4|73.7|70–73|
| Header paper top |41|7|Near7|

A few pixels of horizontal/vertical residual, golden/normal frame differences,
typography and lighting/compositor differences remain. Do not independently move
world assets or claim the reference-era runtime camera was recovered.

![Corrected reference composition](../Previews/Mulligan-projection-corrected.png)

This is a real source=screen normal seeded3card opening at ACTUAL1240×700, sampled
after1.5seconds; no card/health/mana injection. Native particles vary per frame.

## Actual verification

Final production compilation clean. VerifyMulliganProjection passed6layouts:
1240×700,1200×900,1920×1080 × both starters. Checks measuredcardpositions, shared
visual bindings, header topmargin/headlinevisibility, enlargedcardraycasts,
invalid-cache recovery, disabled/no-audio projector, unchanged normal board pose/
vertical projection and original hand-draw destination, confirmation/menu cleanup.

VerifyNativeMulliganConfirm passed both starters, actual projected-centre click/
hover and keep/replacement/menu/deck/restart/orphan cleanup. VerifyNativeMulligan
passed selection/deselection/sourcepositions and dismissal. Fresh
VerifyKeptMulliganTransition passed both starters including enlarged opening corner
continuity, identities/counts, deferredCoin/draw/AI/clock, cancellation/stalecallback.
VerifyMulliganEffects passed both starters, sourcebirth/scaledpause/nativeparticles/
billboards andownedresource cleanup with the new projection. Unchanged shader math
was not unnecessarily re-tested.

Final savedHearthstoneTable clean14roots; Play stopped, auto-tickoff, temporary
reference entries removed, prior safeFullHD restored. Current ground-truthConsole
0errors/0warnings. Pipeline session still retains historical errors from the failed
non-readable-mesh preview; no explicit Console clearing/filtering was performed.
No fullmatch/build/audio listening/performanceprofile or exact visual approval.

## Authoring / next step

Run Tools/InstallMulliganProjection.cs LAST after existing narrow Confirm, ambient
and originaleffects installers. It binds the current banner controller and caches
source data; replacing the banner actor/controller requires running it again.
Do not run old broad InstallNativeMulligan over this scene.

Recommend High for review of this corrected composition before further source work.
Keep original effects and normal board baseline. Remaining broad tasks: golden
variants/portrait animation, original audiohookup, full intro/deal/replacement/Coin/
lighting sequence and any measured residual reference differences.
