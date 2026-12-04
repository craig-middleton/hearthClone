# Original opening Coin actor: asset inventory

3 December2026. Read-only source inventory for the next opening stage. This is
asset evidence, not an installed or visually verified effect. No original client
logic, prefab behaviours, shader or Animation played; no production binding changed.

## Canonical binding and reproducibility

Box-complete-source's `MulliganManager.prefab.coinPrefab` points to GUID
537ad633a30e47341a5046734be9899c, `essential_base_global-prefab-0.unity3d/Coin.prefab`.
This is the physical opening effect. `TheCoin.prefab` in the mesh bundle, the card
portrait, Resource_Coin and shop coins are not interchangeable actor replacements.
Export aliases differ in Interface recovery; follow each export's own reference
chain, not GUIDs borrowed from another export.

`Tools/PrepareOriginalCoinInventory.py` reads Box YAML/bytes and writes only
`Coin-opening-assets-source.json`: original manager/actor hashes,17 transform/active
states,36 relevant component bindings and36 direct dependencies, clip paths/key
limits/events, material saved properties, shader families and texture bindings.
Direct file hashes were independently checked against the originals. No art copied,
source dependencies modified, Unity API used, source scripts executed or shader
math reconstructed by this tool. Laptop source paths remain external to Git.

The actor contains17 GameObjects/Transforms,9 MeshFilters/MeshRenderers,5 particle
systems/renderers,5 Animation players,8 original MonoBehaviours and2 AudioSources.
Root CoinEffect binds CoinSpawn, the drop-coin mesh and its glow. Original behaviours
include CoinEffect, TargetAnimUtils, TransformOverride, Spinner, PlayMakerFSM and
SoundDef. Do not instantiate this unsanitized actor. Keep its mesh/UV/normal/vertex
colour data and authored hierarchy, but use an owned safe adapter for source channels
and events; never call SampleAnimation on this mixed legacy export.

The authored root position is(-3.3888233,.15,-4.930731), but this is NOT proof of the
runtime pose: MulliganManager overrides it using the source board Coin bone. Refer
to the independent managed-sequence audit before placing the effect in the scene.
Current board-camera coordinates and UI Coin hand destination are also separate.

## Clips and channels

| Clip | Maximum observed key time | Relevant channels |
|---|---:|---|
| CoinSpawn1_edit |1s| child transforms; materialColour; legacy emit toggle |
| MulliganCoinDrop1_Edit |6s| root transform keys through1.8667; renderer enable; burst activation; sound events |
| MulliganCoinDrop2_Edit |6s| root transforms through1.2; glint/brightness; renderer/burst state; sounds |
| MulliganCoinDrop1Glow_Edit |3.9s| root transforms; glint offset; brightness; renderer state |
| MulliganCoinDrop2Glow_Edit |3.9s| root transforms; glint offset; brightness; renderer state |
| MulliganCoinDropGo2Card |1.8667s| root transforms; renderer enable |
| Coin2Card |1.1667s| container transforms; mana-cap dissolve; glow/colour channels |

All seven exported clips say StopTime1 despite longer authored keys. Their active
source dispatch, clip-time metadata and events must decide playback; a generic1s
clip.length assumption or using maximum key time as the whole opening duration is
unsupported. Source first/second-player choices differ. Do not unconditionally play
all available clips or append dormant clip sound events to another selected clip.

## Original rendering dependencies

| Source material group | Original shader | Input textures / requirement |
|---|---|---|
| Drop coin body | Custom/Card/UnlitTextureReflection | CoinB_D, CoinB_S, GenFX_Reflection01; normals/reflection/specular |
| Coin glint | Hero/AddMultiply/AddMultiplyFXScrollingManual | GradientB, GenFX_white32x32; source scroll/offset channels |
| Mana cap | Hero/Unlit/Unlit_Dissolve | CoinB_D, GenFX_clouds6b; source dissolve; EdgeDetailTex is null saved binding, not a proven missing file |
| Coin glow | Obsolete/Pegasus/SphereGlowFresnel | no saved textures; original fresnel/electricity math required |
| Spawn trails/stars | Hero/Particle/Particle Additive +1 | CometSweep1, StarBurst1, GenFX_CometSweepStars |
| Hover glow | Hero/Particle/Particle Additive | CoinB_D |
| Blue/gold/burst motes | Hero/Additive/Additive | GenFX_moteB, GenFX_moteFlamed1 |

These source files are present. The exported shader text is not a substitute for
its original GPU program; specific Coin-compatible kernels/bindings are not yet
installed in the project. Reuse an existing compatibility shader only after checking
its actual math/state, otherwise recover the installed program as with the selection
highlight. Rendering one CoinB_D plane would omit the source actor's material effects.

## Audio

Physical actor audio and Coin-card summon are different cue paths. Original
FX_MulliganCoin01_HeroCoinDrop.ogg and the_coin_card.wav are available in the Box
audio export. Drop1/Drop2 Animation events point to SoundDefs at2.5s
(FX_GameStart21_CoinShimmer) and3.2667s (FX_GameStart25_CoinPoof_FULL). Those SoundDefs
store resource-address strings rather than exported AudioClip object references.
Exact matching original WAV filenames exist under Desktop/Hearthstone Export/
AudioClip; their paths/hashes and the association limit are recorded. The logical
resource ID was not independently mapped to an original AudioClip object by this
inventory. Source dispatch must decide whether those events are active at all.

## Integration boundary

A safe full actor needs source lifecycle/branch selection, sampled transform and
material/visibility channels, original particle ownership/Spinner rotation, exact
sound dispatch, compatible source shaders and cancellation after menu/restart.
Source Coin-to-card callbacks must coordinate with actual Coin CardInstance identity,
hand sorting and the later first draw/board wait. No placeholder trajectory, timing,
noise texture, audio substitute or opening-completion claim follows from this list.
