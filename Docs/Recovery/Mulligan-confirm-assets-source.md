# Ordinary mulligan Confirm actor source

3 December2026. The ordinary-mode runtime actor is `MulliganButton.prefab`, not
`MulliganManager/ConfirmButton`. The latter has an offscreen authored position1000
and is the old fallback actor used by our first installer. Independent managed
sequence evidence establishes runtime selection; this document records actual
ordinary actor appearance/dependencies. No original behaviour or Animation executed.

## Safe source preparation

`Tools/PrepareNativeMulliganConfirm.py` reads the Box export reference graph and
writes NEW `Art/NativeMulliganConfirm` only. It preserves the entire original
GameObject/Transform hierarchy (including UberText and MouseOverBone anchors), all
original MeshFilter/MeshRenderer data, active states and internal IDs. Scripts,
Animation players, particles and colliders are removed from the renderable prefab.
All original component/FSM/text data remains JSON evidence, never loaded as runtime
client code. Four material sources retain saved properties with unavailable shader
binding detached. Three original mesh assets, one exact PNG and one clip as data
are dependency-remapped under new deterministic GUIDs. Source hashes and original
GUID mappings are in SourceConfiguration.json. No existing scene/binding changed
by this preparation.

Do not rerun preparation over authored compatibility materials: it prepares the raw
Source subdirectory/prefab. Integration materials should remain separate assets.
The prefab is not ready to render until verified compatibility shaders are assigned.

## Actual body/text/hover hierarchy

Root authored pose: position(-7.7875953,1.8953846,1.5983543), rotationX90,
scale1.1471478. Runtime placement must use recovered widget logic, not assume this
is final. `Button_FloatyButton` child has rotation(0,.7071068,-.7071068,0),
scale1.2145845. Normal `GameObjectContainer/ButtonFloaty2_mesh` has source mesh
GUID3597ec1219452e64b92f8d41b4a430c9,128vertices; preserve its tiny authored tilt
quaternion(-.05137809,.00094495865,.01836485,.99851), position(.00060438516,
.0172996,.0011796847) and full bevel/depth. This differs from old fallback meshGUID
ee7175d6dc610ec4c81a1b3954a5cf16.

UberText is actually `Confirm`, width.81,height.47,fontSize40,resize-to-fit,
outline2,bold1. Its original source font is **Belwe_Outline.ttf**, not oldfallback
Belwe. An exact byte-identical copy already exists at
Assets/_Project/Art/NativeDamageSplats/Source/Belwe_Outline.ttf, SHA256
b11672b2f3561919382ba46048cf666fe66554c17593c6ae30334dbca0925550.
The existing BelweOutline.asset provides a TMP compatibility atlas. Source text
transform: position(.013739956,.12679097,-.014141757), scale1.055469,
quaternion approximately(0,-.7071068,.7071068,0). Its initial text alpha0 is a birth
state, not settled opacity. Do not copy it as final alpha or keep the old flat label.

MouseOverBone is an original empty transform, with NormalButton.userOverYOffset−.05.
There is NO separate Glow_Mouseover object in the ordinary prefab. Do not invent
an idle or hover halo by reusing the old fallback's extra overlay.

## Settled and birth states

Raw prefab active flags are not sufficient: both normal and disabled containers
are authored active. Original FSM State1 recursively hides both. Enabled Birth
State4 hides BOTH GameObjectContainer and GameObjectContainerDisabled, plays the
Echo's AllyInHandScryLines at speed1.5, then State2 recursively shows the normal
container, plays normal particles, invokes UberText.UpdateNow and fades text to
alpha1 over.4s. The earlier version of this document incorrectly said State4
immediately showed the normal container.
NoneState is the settled spell state. Disabled branch State6→State5 shows the
disabled container instead. Do not render both coplanar body variants.

Echo/mainGlow both contain AllyInHandScryLines Animation data, but only Echo is
explicitly played by the enabled Birth/Death actions. Both Animation components
have playAutomatically0. The clip ramps TintColor.a0→.5019608→0 and disables its
renderer at1.35s; this does not disable the separate, unplayed mainGlow. State2's
SetVisibilityRecursiveAction has includeChildren=true and resetOnExit=false. Its
original managed implementation enables every descendant Renderer and leaves the
state in place on exit. MainGlow therefore remains enabled with its saved material
tint(.053825453,.11775625,.27450982,.7019608). The earlier claim that body+opaque text
with both glow/echo off was the source-backed settled endpoint was incorrect.
MainGlow is a persistent additive layer, not a guessed looping pulse. Birth
particles, audio, fades and full FSM are separate integration work; no blanket
compatibility completion claim. See [settled-state re-audit](Mulligan-settled-state-source.md).

10December re-audit read both original prefabs with yaml.BaseLoader to preserve
hexadecimal action arrays. Earlier source JSON prepared with yaml.safe_load can
coerce numeric-looking hex byteData/offsets as YAML1.1 numbers. Use original bytes
for action-enabled/reset/includeChildren decoding; do not trust the coerced JSON
for those binary arrays or rerun preparation over authored assets blindly.

## Exact shader evidence

`Tools/PrepareMulliganConfirmShaderEvidence.py` safely reuses the bundle/DXBC reader
and writes NEW `Docs/Recovery/Mulligan-confirm-shader-source`. It extracts original
Hero/Unlit/Unlit_Texture, Hero/Unlit/Unlit_Texture_Desaturate and Hero/Additive/Additive
program bytes/disassembly with source bundle/CAB/pathID/hashes. No shader executes.

Body shader vertex stage transforms UV0 with MainTexST and sets colour to
lerp(vertexRGBA, source lighting calculation,LightingBlend). Pixel output is
MainTexRGBA * interpolatedVertexRGBA. Original body LightingBlend0 makes it texture
multiplied by vertex colour. `_Color` is NOT an active declared/read uniform here;
it is stale saved material data. This128vertex body mesh has no colour channel, so
Unity supplies default white. Thus a white URPUnlit base-map adapter is reasonable
for the settled body, with source ST(.95,.95)+(.025,.025), preserved mesh, and opaque
One/Zero, ZWriteOn, ZTestLEqual, CullBack state. Do not use stale_Color alpha for body
birth opacity. The current old installer already applied this ST correctly; changing
UV scale/offset arbitrarily would introduce a new defect.

Disabled shader luminance is dot(rgb,(.3,.59,.11)), with source Desaturate1 and
Contrast0. Glow/Echo use original Hero/Additive/Additive; source material tint and
actual clip channels must be handled, not replaced with opaque white graphics.
Generic shader compatibility is not certified by texture names alone.
