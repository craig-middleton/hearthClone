# Original green-highlight assets and bindings

2 December 2026. Source dependency/state/geometry audit for the authorised Ultra
green-ready-highlight pass. This note records exact laptop inputs and discrepancies
in the previous compatibility adapters. Original GPU math is independently recovered
under [Green-highlight-source](Green-highlight-source/); source preparation does not
change existing bindings, shaders, prefabs, scenes or gameplay.

## Reproducible original inputs

`Tools/PrepareNativeHighlights.py` reads the external Box-complete-source export,
validates/copies five original PNGs byte for byte, and records material/state data
plus the complete original plane payload in
`Assets/_Project/Art/NativeHighlights/SourceConfiguration.json`. It rejects a
different pre-existing destination file. No original MonoBehaviour or managed
client method is imported/executed. Existing recovered GUID assets are untouched;
new copies receive their own Unity import GUIDs. The JSON retains original source
GUIDs, file paths/SHA-256, texture import settings, prefab hashes, source component
IDs, material settings and complete highlight-plane transform chains.

Source root (external to Git):
`/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Box-complete-source/ExportedProject/Assets`.

| Original texture | Source GUID | Use |
|---|---|---|
| GenFX_Lines.png | cb589f180b6800f41a1ba964eb117a67 | Original flare texture, 128×128 grayscale RGB; alpha255 |
| GenFX_Black32x32.png | a0de1001b8aa85149ad96c1c6147122a | Original unassigned MainTex default, 32×32 black |
| Card_InHand_Ally_Silhouette.png | 0ce406ca9f2f80d4c9bf506e232d5ec2 | Original ordinary minion-hand mask, 128×128 |
| Card_Inhand_Ability_Silhouette.png | 92e6669e1b8ed5d458ba85e1f32a37d0 | Original ordinary spell-hand mask, 128×128 |
| Hero_Power_Silhouette.png | feb8f726b8a303d4e92eefe59e81e58d | Original static circular hero-power halo, 128×128 |

The first two are in essential_base_global-texture-2.unity3d; the masks are in
essential_base_global-texture-0.unity3d. Their five exact SHA-256 values are retained
in the generated JSON. All masks are opaque grayscale RGB, not alpha masks.
Source materials have texture scale(1,1), offset(0,0) for both MainTex and FlareTex.
Original import metadata records sRGB1, no mipmaps, repeat UV wrapping; masks use
bilinear filtering/mip bias0, Lines/Black use trilinear/mip bias−0.5. These are
recorded source values, not a recommendation to change them arbitrarily.

Existing project GenFX_Lines/Black under RecoveredInterface and the two hand masks
under NativeMinions match the Box PNG bytes exactly, despite export-GUID aliases.
Existing Art/HearthstoneTable/Hero_Power_Silhouette.png has different PNG encoding
but identical decoded128×128 RGBA pixels to the original Box mask (pixel SHA-256
f0d1ea68e7d2fcf51e716b36841ec30511814d61d4d5860544e22f87a86329a7).
The new source copy retains exact Box bytes for reproducibility. The previously
generated NativeHeroEffects/HeroPowerSourceSilhouette.png is a different image.

## Exact state/material family

Original HighlightState component GUID is00f3f6ae0ce9ff7dfc22cb8e9b7135e7. The
relevant prefabs are all under essential_base_global-prefab-0.unity3d:

| Original prefab | States4/5/6 | Hover state7 | Static ordinary mask |
|---|---|---|---|
| Card_Hand_Ally | GenFX_HighlightGreen | GenFX_HighlightGreenMouseOver | Card_InHand_Ally_Silhouette |
| Card_Hand_Ability | GenFX_HighlightGreen | GenFX_HighlightGreenMouseOver | Card_Inhand_Ability_Silhouette |
| Card_Play_Ally | HighlightGreenInPlay | HighlightGreenMouseOverInPlay | None: original runtime capture |
| Card_Play_HeroPower | HighlightGreenInPlay | HighlightGreenMouseOverInPlay | Hero_Power_Silhouette |

Every listed state offset is zero. Source material GUIDs:

- GenFX_HighlightGreen: ac11f79907137e54791b0ac817a7b3d6.
- GenFX_HighlightGreenMouseOver:03f92cf9f28837b4ea99174ac2656cd2.
- HighlightGreenInPlay:8675311982939f345bcbf53c2835d5ca.
- HighlightGreenMouseOverInPlay:e0df137643a72aa4ba48a23c693c68d2.

All use Custom/Selection/Highlight. The standard raw Vector values are
Color(.043137256,.8117647,0,1), HiColor(.3764706,.7294118,.32941177,1),
Colorize(.25882354,.7294118,.1882353,1), ColorIntensity1.5 and Intensity1.3.
The green families share these ready values; arbitrary recoloring is not justified.
Hand uses UflareScale.35, while in-play/power uses.15. Both use VflareScale.2,
VflareSpeed2.7 and FlareIntensity.6. Hover raises ColorIntensity/Intensity to1.6/1.4,
VflareSpeed to4 and uses its separately saved Colorize value. Full original values
and texture references remain in JSON.

Saved MoteIntensity/Uscale/Vscale/Vspeed/Umote/Vmote values also exist in these
materials. They are absent from the active shader's exported declarations and,
critically, the recovered original DXBC never references them. They are stale
saved material data for this shader, not grounds to add a new mote/noise effect.

## Plane, UVs and vertex weights

All four source highlight render planes use pPlane2.asset, source GUID
7412b7c3c3195f240a43d4260fa4e8b2, under essential_base_global-mesh-0.unity3d.
Its original32vertices/111indices, positions, Color32 values, UV0 and UV1 are
recorded without mesh simplification in the JSON. It is not an interchangeable
four-vertex rectangle.

- UV0 is the planar silhouette map, range approximately0–1 on both axes.
- UV1 (`Mesh.uv2`) is a non-affine perimeter/radial flare unwrap, U−.42083168 to
 1.42083168 and V.07–.95. Several center vertices share position(0,0,0) while
 having UV1(.49251,.07),(.99811,.07) and(.00189,.07). A single affine fit cannot
 represent this channel.
- Vertex red is1 for twelve inner/center vertices and0 for twenty outer vertices;
 G/B are0 and alpha1 throughout. The original shader uses red in flare/alpha math.

Recovered DXBC independently confirms MainTex uses UV0; UV1 supplies flare
coordinates blended by TexCoordTwoWeight. The active blend is
SrcAlpha/OneMinusSrcAlpha; source color properties are Vector rather than Color.
See the shader evidence for the actual arithmetic, not the dummy exported body.

Source local plane scale is4 for either hand,3.0068629 in play and2.501773 for
hero power; authored translations/rotations/ancestor transforms are in the JSON.
These values describe original planes. UI/world composition must preserve the
approved card/board layout while applying their exact local relationship.

## Previous live binding discrepancies

InstallNativeHandOutlines reads HighlightGreenInPlay rather than the original hand
GenFX_HighlightGreen profile and displays a RawImage with rectangular UVs/uniform
vertex color. Its shape-fitting step aligns a source mask to the baked body bounds;
it does not retain the original perimeter UV/color payload required by flare math.

InstallNativeHeroPowers reads the template's GenFX_HighlightGreen rather than the
state-selected HighlightGreenInPlay, and replaces the available original static
power halo with a NativeHighlightBaker result. Normal/taunt minions also use that
compatibility baker. The baker chooses UV1 and fits a global affine map from three
vertices. Its saved normal/power masks visibly become narrow needle shapes; the
taunt mask becomes a tall column. These are projection defects, not new authentic
mask resources. Source in-play has no static normal/taunt PNG: recover the original
capture/compositor path with the actual normal/settled-taunt geometry, rather than
substituting a hand/power mask.

NativeSelectionHighlight then samples MainTex with UseUV2=1 and ignores original
vertex red/Colorize/flare; NativeHandOutline likewise omits the flare and uses only
its rectangular mask. Both blend SrcAlpha/One, differing from the recovered source
blend. Current ready/selected eligibility logic is a separate gameplay concern;
this source audit does not change it or invent missing hover transitions.

## Verification boundary

Preparation ran successfully, then a repeated run produced identical source/config
hashes. All five copied PNGs match their original bytes; geometry retains32vertices,
111indices, both UV channels and the exact12/20 red-weight split. Original masks,
state selections, texture ST and sampler metadata were checked independently from
source prefabs/materials. No existing source/rendering/gameplay bindings changed in
this preparation. Actual shader/baker authoring, import, rendering, input/cleanup
regressions and reference comparison belong to the main integration checkpoint.
