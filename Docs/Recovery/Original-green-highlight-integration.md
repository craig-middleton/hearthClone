# Original green highlight integration

3 December 2026. This checkpoint replaces the simplified ready outlines with a
source-derived Ubuntu implementation. It improves one visual step; it does not
certify exact Hearthstone presentation or the opening sequence.

## What changed and why

The previous mask bake fitted the non-affine perimeter UV1 as a single planar map.
Most of the body and stat-gem coordinates fell outside that map, leaving clipped
arches/streaks. Its assumed blur/composite operations also differed from source.
The old hand RawImage discarded the original plane's second UV channel and vertex
red weights; the old shaders used additive blending and a simple colour ramp.

Original installed bundle DXBC and managed metadata were read without executing
original client logic. The port now uses planar UV0 for the mask, original radial
UV1 for flare, original32vertices/111indices and vertex-red weights, exact source
Vector colours, quadratic colour/alpha math, GenFX_Lines texture, straight-alpha
blending and the source scaled-time/20 rate. Each actor retains one original-style
Random.value seed. UI seed transport uses unused UV1.z and preserves both sourceXY
channels; UI clipping/Canvas alpha are compatibility integration.

Hand ready materials use GenFX_HighlightGreen (flareUscale.35); played minions and
powers use HighlightGreenInPlay (.15). The exact static source power silhouette
replaces its unnecessary corrupted generated mask. No mote effect was added:
stale saved mote parameters are not referenced by the recovered active shader.

Normal and taunt masks now use the original camera projection, R8 intermediate
quantization, .25/.5/.75 source replacement greys, max(blur(first),second) passes
and final1.2*(blurredMain-blurredClip) clamped subtraction. Only body portrait/frame
submeshes and the enabled, settled original taunt shield have the source Highlight
tag. Attack/health gems, shadow and gleam are excluded. CPU raster edge coverage,
float/UNORM rounding and clipping remain compatibility limits.

Canonical narrow authoring: Tools/InstallOriginalHighlights.cs. It touches only
highlight materials, masks and the hand prefab, using SaveAssetIfDirty rather than
broad SaveAssets. Do not rerun older full minion/power/hand installers over this
checkpoint without reapplying this narrow pass. Original raw assets remain intact.
Source provenance: Native-highlight-assets-source.md, Native-highlight-shader-audit.md
and Green-highlight-source/Manifest.json plus Capture-material-tags.json.

## Verification actually performed

- Fresh Unity production compilation completed with no compilation errors.
- Narrow installer completed; existing scene layout/14roots preserved. Final source
  sRGB/noMip/repeat/filter import settings checked against source metadata; no extra
  lossy recompression of original decoded PNGs.
- VerifyOriginalHighlightRendering passed18 world/UI GPU cases against an independent
  DXBC register oracle: raw vectors, both UV channels/ST, vertex weights, source clock,
  material/UI seeds and straight-alpha RGB/alpha blending. Temporary diagnostics are
  disposed; no diagnostic artwork is installed.
- VerifyNativeHandOutlines passed: original geometry, actual Canvas mesh UV0/UV1,
  vertexRGBA, stable per-instance seed/shared material, affordability/boardcap,
  raycasts/clipping, other-turn/concealment, drag ghost, mulligan and collection.
  Unity6.6 requires the no-argument CanvasRenderer.GetMesh (engine-owned mesh).
  Independent expected channels are read from authenticated source JSON because
  source Mesh getters returned empty channels during this live test. This is a
  test-data access limitation, not a claim of a proven engine root cause.
- Actual1136x768 frozen full-row image was inspected, matching reference aspect
  (2x568x384), with six ready minions and one0ATK unlit. Full oval and taunt contours
  are visible. A matching highlight-off capture isolates the halo. This disposable
  10mana/7friendly/4enemy fixture is appearance evidence, not legal first-turn play.
  Tracked preview: ../Previews/Original-green-highlights.png. This2December preview
  precedes the final3December source sampler correction; no new full-row capture
  after that metadata correction.

The previous checkpoint passed normal3/4opening, placement and native-card tests.
No fresh normal first-two-turn capture, full match, build, audio/profile check or
pixel-identical overall parity is claimed by this glow checkpoint. Hero/card size,
hand composition, typography, lighting, hover materials and opening/mulligan/draw/
summon/death sequencing still require comparison and source work.
