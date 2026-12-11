# Original banner and Confirm visual effects

11 December2026. Craig explicitly switched to Ultra for original banner glow and
Confirm effects; after workers hit a usage limit, root completed integration and
verification. Preserves the approved improved layout; does not claim exact parity.
Previous verified/pushed review checkpoint042e0d9; containing commit via git log -1.

## Installed source-backed presentation

Banner now uses original BannerMulliganGlow_mesh, original atlas and GenFX_clouds6b,
with original scrolling AddMultiplyFX shader math, source material properties and
source time/20. Its three original native particle systems (floaty motes and two
gas/smoke layers) retain their original serialized emission, gradients, velocity,
size, shape, rotation, simulation-space and transform data. Existing parchment/text
and source ChoiceBanner pose/scales remain. Original banner body also writes depth
into the effect surface without writing colour; particles behind it remain occluded.

Confirm now plays original Echo mesh and AllyInHandScryLines alpha/enabled curves
at1.5speed, with original tint. Source AnimationPlaythroughAction starts the clip and
immediately finishes, so the separate State4 Wait .2 is the actual transition delay;
Echo continues independently until its original enabled curve ends (~.9seconds).
State2 exposes body/mainGlow, starts the native three particle systems and fades the
existing original-font caption linearly over.4seconds (source ease21). Starts after
the original one-frame Birth dispatch; uses scaled time, not invented pulses.
No new delay is added to rules, mulligan decisions, Coin/AI or turn-clock ownership.

Shared particle ports implement original three families: motes multiply ALL RGBA by
ColorMul and source _Color (not stale _TintColor); additive gas uses2×vertex×Tint;
transparent gas uses2×vertex×Tint then RGBIntensity/alphaAlpha and straight-alpha
blending. Source colour properties follow Unity's Linear upload semantics. MainTexST
is intentionally ignored by original motes shader, retained by other families.
Original secondary glow passes are zero at saved GlowIntensity0 and are omitted.
Shader program bytes/disassembly, serialized states/properties and hashes are under
Mulligan-effect-shader-source; original action IL/hash underMulligan-effect-timing-source.
Source image/material/particle provenance is in each new asset SourceConfiguration.
Original laptop files remain unchanged; new copies have deterministic GUID remaps.

## Compatibility and ownership

NativeMulliganParticleSet simulates the original native modules. World renderers are
disabled to avoid duplicates; culling mode AlwaysSimulate is a scheduler adaptation
for hidden renderers. Baked meshes explicitly include RotationAndScale|Position and
render with identity matrix: Unity's world-oriented horizontal billboards must not
be rotated again. Initial preview exposed exactly that error; world-up regression
now guards the correction. Three emitters per control, no substitute emitters/textures.

NativeMulliganConfirmSurface accepts original mesh draw lists, preserving camera
perspective/depth in cropped HDR targets. Banner uses its own effect-sized target;
Confirm reuses its existing one. Transparent particle coverage is adapted to the
premultiplied UI composite; additive light does not create opaque rectangle coverage.
Targets grow in32pixel buckets and do not shrink during an activation, preventing
per-frame allocation churn as particle bounds vary. All targets, command buffers,
baked meshes and owned Confirm particle roots are released on disable/cancel/menu.
Existing menu/mulligan controller and input/raycast ownership remain unchanged.

Source client MonoBehaviours and Animation players are stripped. Only native safe
Transform/MeshFilter/MeshRenderer/ParticleSystem/ParticleSystemRenderer data is used.
AnimationUtility reads curve data at authoring; Animation.SampleAnimation is never
called. No original client logic executed. Native particle simulation in Unity6,
baked sorting, HDR/UI coverage and current Linear transfer remain compatibility;
not bit-identical original game compositor/soft-lighting equivalence.

## Canonical preparation / authoring

- Tools/PrepareNativeMulliganBannerEffects.py prepares banner safe hierarchy/source.
 Add --confirm for safe Confirm particle-only root; run before compatibility binding.
 Never rerun preparation blindly over authored compatibility materials.
- Tools/PrepareMulliganEffectShaderEvidence.py extracts original DXBC metadata.
 Tools/PrepareMulliganEffectTimingEvidence.py extracts original action IL/hash.
- Tools/InstallOriginalMulliganEffects.cs runs in clean Edit AFTER existing narrow
 InstallNativeMulliganConfirm and InstallMulliganAmbientAdapter. It binds copied
 materials, installs the safe banner actor/UI surface and assigns Confirm particles/
 original curve data. Saves only HearthstoneTable,14roots. No broad SaveAssets.
- Do not run old broad InstallNativeMulligan: it authors superseded controls/shade.

## Actual verification

Fresh production compilation completed cleanly after final depth integration.
VerifyMulliganEffectShaders passed12 independent original DXBC GPU cases, including
nonwhite vertex/tint, Color upload, cloud bilinear sampling/time, intensity/alpha,
saturation and premultiplied coverage. VerifyMulliganDepth passed front/behind
occlusion and unchanged colour/coverage during original body depth-only drawing.

VerifyMulliganEffects passed both starters at actual1240×700 and1920×1080:
initial zero-scaled-time birth, original Echo keys, State4 before.2, partial caption
at.4, native particles delayed to State2, paused birth/particle clocks, settled
6systems with real particles, world-up horizontal billboards, no input/world-render
interception, menu GPU/mesh/root cleanup, restart and cancellation during birth.

VerifyNativeMulliganConfirm passed both starters (waits for source birth to settle),
real centre card/Confirm raycasts, source pose/font/hover, keep-all/replacement,
menu/deck/restart/orphan cleanup. VerifyNativeMulligan passed current source row,
selection/deselection and dismissal. VerifyKeptMulliganTransition passed both
starters with original counts/geometry/clock/cancel/stale-callback checks. These
flow checks ran before the final banner-only depth write; effect lifecycle/depth
checks ran after it. VerifyOriginalConfirmRendering6cases passed. Projection oracle
passed at1240×700 using the intentionally isolated static body+mainGlow route, not
claiming that dynamic particle rasterization matches the full original client.

Inspected real screen-source1240×700 settled normal seeded3card opening; no cards/
mana injected. Capture age~23seconds, captionalpha1,251Confirm/283bannerparticles
at sampling. Native random particles vary. This still image is not an exported
animation recording. Birth timings/pause were exercised by the live fixture.

![Original source effects installed](../Previews/Mulligan-original-effects.png)

Final saved scene clean14roots, Play stopped, auto-tick off, temporary reference
viewport removed, safeFullHD restored. Ground-truth Console0errors/0warnings, no
clearing/filtering. Pipeline session retained4earlier diagnostic/import warnings;
current Unity Console was clean. No standalonebuild/fullmatch/audio listening or
performance profile. No visual parity approval claimed.

## Remaining differences

Card/header/control proportions from High review remain; no camera/scale/pose guess
was introduced. Golden card variants/portrait animation, full intro/deal/replacement/
Coin/board-lighting sequence and source audio routing remain unfinished. Original
Confirm has two AudioSources with null serialized clips, so no guessed birth sound
was substituted for the missing original SoundDef hookup. Banner/Confirm layout
and base glyph rasterization retain their existing compatibility limits.

Recommend High for next visual review and pause for Craig's switch. Later full
source opening/shader/sequence reconstruction should return to Ultra.
