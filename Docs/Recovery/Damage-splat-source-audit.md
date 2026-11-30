# Original damage-splat recovery

29 November 2026. Read-only original asset/managed-metadata inspection informed
the new NativeDamageSplats adapter. No original client logic was executed or
imported; no exported mixed clip was sampled. Root integration and actual Unity
verification are separate work and must record their own results.

## Source and reproducibility

Original Box export root:
`/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Box-complete-source/ExportedProject/Assets`.
Both prefabs are in `AssetBundles/essential_base_global-prefab-0.unity3d/`:

| Original file | SHA256 |
| --- | --- |
| Card_Play_Ally_DamageSplat.prefab | cb030dbccfdb52cbefe41920a2baf2e340fedca27d45fb9e5b5c339c1a6453b7 |
| Card_Play_Hero_DamageSplat.prefab | 012424ebbef61f6cd2d065e3a314bc43cda706367a160fcecc5ccf92f624d744 |

Managed metadata root:
`/home/craig-middleton/.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Hearthstone_Data/Managed`.
Mono.Cecil inspection used the existing external
`recovery/card-animation-audit/InspectManagedMetadata.exe` and
`FindManagedCalls.exe`, run by the Unity-bundled Mono interpreter. These tools
read assembly metadata/IL; they do not invoke the inspected client methods.

| Assembly | SHA256 |
| --- | --- |
| Assembly-CSharp.dll | 2408c5eae3d5ab083b8b290a7278147159e79a3c6e72e1d922ef44028ed16afb |
| Blizzard.T5.Game.dll | ef016f552918c101ae36d8a58c10b9729d76eb2ab53df8d27e9596c6ba69ded5 |
| Blizzard.T5.iTween.dll | 04f0721435ac1cd14e68ffebd373db46205818cdbd4408d39ad72ee20021e1b3 |
| Blizzard.T5.UberText.Runtime.dll | 09fb757690d86a436eafd02d8846f760c3592bf18021388172eb046957bccb7c |

`Tools/PrepareNativeDamageSplats.py` copies only original Mesh/PNG/TTF dependencies
and writes `Assets/_Project/Art/NativeDamageSplats/SourceConfiguration.json`.
The manifest contains original prefab/component data, per-variant transforms,
material properties, source shader names, source paths and hashes. It reuses
existing project GUIDs without rewriting those assets. No prefab, script,
Animation/Animator, original event handler or AudioSource is imported. Unused
variants remain evidence; they do not silently become live game behavior.

## Amount, selection and ordinary armor

`Card.OnMetaData(Network.HistMetaData)` in Assembly-CSharp.dll reads
`HistMetaData.Data` at IL00ae–00bd, negating only the healing metadata type2.
It passes the integer directly to `DamageSplatSpell.SetDamage(int)` at IL00d3–00d5.
It does not derive the text from the character's later remaining Health/Armor.
Consequently the integration snapshots accepted amount/identity before queuing
the presentation. This inspected client code does not establish whether the
server's integer is requested damage or capped actual damage in every overkill
case. The supported local rules currently supply accepted nominal damage; that
remaining server-accounting parity limit must be disclosed.

`DamageSplatSpell.UpdateElements()` selects in this order:

| Condition | IL | Mesh/text |
| --- | --- | --- |
| Negative signed damage with heal available | 0063–0098 | HealSplat, `+abs(amount)` |
| Poison with mesh available | 009d–00c1 | PoisonSplat, hide text |
| Critical hit with mesh available | 00c6–00ee | BloodCritSplat, `-amount!` |
| Alternate cost Health=1 | 00f3–0116 | HealthSplat |
| Alternate cost Armor=2 | 0118–013b | ArmorSplat |
| Alternate cost Corpses=3 | 013d–0160 | CorpseSplat |
| Ordinary/default | 0162–0177 | StandardSplat, `-amount` |

The armor splat is selected by `TAG_CARD_ALTERNATE_COST`, **not the target's armor
absorbing an ordinary hit**. Card.OnMetaData IL0137–015f supplies alternate-cost
type1 for metadata27 and type2 for metadata28, otherwise zero. No Player/Core
armor-damage receipt is needed to select the ordinary yellow source splat.
Standard minion/hero meshes both use BloodSplatYellow material and BloodSplatA.png.
Healing meshes/negative formatting are recovered, but ordinary integration does
not infer healing magnitude from later state. Armor gain is not damage and must
not call this ordinary-damage presenter. Poison/crit/alternate-cost branches
remain unsupported by the current game's presentation inputs.

## Exact lifetime and source math

`DamageSplatSpell.<SplatAnimAsync>d__28.MoveNext()`:

1. IL0020–0031 updates elements and sets the spell root scale to Vector3.zero.
2. It yields once. IL009b–009c calls Spell.OnSpellFinished immediately after that
   yield; the remaining visual tail does not block the action stream.
3. IL00a8–00f5 starts ScaleTo(Vector3.one), time1 second, ease enum30=OutElastic.
4. IL00fa–010d chooses a delay of2 seconds, or .8 for poison. The normal adapter
   uses2. Delay respects scaled game time (IL0115 false ignoreTimeScale).
5. IL017b–018b calls FadeTo(gameObject,0,1 second). iTween's default easing is
   enum16=OutExpo. IL0190 onward delays another1.1 seconds before hiding the
   renderers and finishing the active state at IL0201 onward.

Thus ordinary damage pops elastically for1 second, starts its fade at2 seconds,
and is cleaned up at3.1 seconds plus the initial yield. There is no source upward
floating-number travel in this method. Keeping a new combat queue blocked for
the full3.1 seconds would contradict the early OnSpellFinished callback.

`iTween.easeOutElastic(float start,float end,float value)` IL0000–0092 in
Blizzard.T5.iTween.dll has period .3, phase .075 and 2π literal6.283185. For0→1
it is `pow(2,-10*t)*sin((t-.075)*6.283185/.3)+1`, with explicit0/1 endpoints.
`easeOutExpo` has no special terminal clamp: opacity for1→0 is `pow(2,-10*t)`;
the renderers are subsequently disabled. The library copies this behavior and
the source timing instead of generating a new curve.

## Parent, position, scale and original transforms

`Actor.LoadSpell(SpellType)` IL014f–0161 attaches the spell with
`TransformUtil.AttachAndPreserveLocalTransform` to `Actor.GetSpellParent()`.
GetSpellParent IL0015–006b creates a `Spells` child under Actor and resets its
local position/rotation/scale to zero/identity/one. Damage feedback therefore
follows the source Actor pose and its parent Card's attack travel/return.

Both prefab spell components have Location2=SOURCE_AUTO, SetParentToLocation=false
and Facing0=NONE (enum names in Blizzard.T5.Game.dll). Spell constructor IL0049–004b
marks position dirty. `Spell.OnAction(SpellStateType)` IL0000–0001 invokes
UpdateTransform; Spell.UpdatePosition delegates to
`SpellUtils.SetPositionFromLocation(Spell,bool)`. That helper can set world position
to a source Card when Source is supplied, but the ordinary actor-owned damage
splat path does **not** supply one. Both original prefab Source fields are null.
Card.OnMetaData→GetActorSpell→Actor.GetSpell/GetLoadedSpell→LoadSpell→
SpellTable.GetSpellInstance/GetSpell→SpellManager.GetSpell/CreateSpell does not
set Source. SpellManager.CreateSpell IL0025–0048 passes only asset reference and
options to InstantiatePrefab then GetComponent; there is no character context to
bind. Actor.LoadSpell attaches locally and calls OnLoad; Spell.OnLoad only visits
child SpellState objects. An exact setter-reference search finds the source
property setter in Spell.SetSource/RemoveSource and Spell_SuppressPlayAudio only;
SetSource callers do not include this normal Actor/SpellTable/Card.OnMetaData path.

Therefore FindSourceAutoObjectForSpell IL0000–0018 returns null for this ordinary
actor-owned splat. SetPositionFromLocation IL0000–0011 returns false without changing
position, and Spell.UpdatePosition still clears the dirty flag. Saved root
position/rotation must be preserved. They are minion(-.076654285,.36,.26) and
hero(-.11199316,.27198243,.050059535), both rotation identity. Card-pivot compensation
would incorrectly discard this source placement. A separate explicitly sourced
custom spell could take the other branch; that is outside the supported path.
Source ScaleTo(one) does overwrite the saved .877193 hero root scale, which must
not be multiplied twice. Runtime uses Actor matrix * saved root position/rotation
* elastic scale * each source child matrix.

Source child settings retained in the library include:

| Item | Minion | Hero |
| --- | --- | --- |
| Standard mesh position | (.063,0,-.277) | (.063,-.06,-.143) |
| Standard mesh scale | (14.487423,14.487424,14.487424) | (14.487421,14.487421,14.487421) |
| Mesh rotation | Quaternion(0,1,0,-4.371139e-8) | Quaternion(0,1,0,-4.371139e-8) |
| Text position | (.06508564,.015753329,-.18139337) | (.06278367,.029873874,-.034067463) |
| Text rotation | Quaternion(.70132345,-.09025206,.09025206,.70132345) | same |

Mesh is the original WeldSparkQuad (4vertices,6indices), source SHA256
`c2ab4a8a466315d9e56bcde4a63e30c4ac89836117b8fd631dd4ef48051b3964`.
The already imported matching GUID under NativeMenu/Source is reused. All source
mesh vertices/UVs/indices and hierarchy matrices are retained; projection through
the actual board camera adapts them to the existing overlay. Native minion callers
can supply Actor.localToWorldMatrix, preserving refresh-independent attack ghosts
and return motion. The matrix contains presentation transforms, no mutable model
damage/state. The hero HUD lacks a source Card actor, so its accepted screen point
is projected to the existing source hero-height2.48 board plane; that remains an
explicit placement adapter. Minion screen-only fallback uses plane1.3304632.
Each splat adds a decorative nested Canvas with order11 and TexCoord1 enabled.
This puts feedback above the existing held-target order1 and areaVFX order10;
these Canvas numbers are explicit UI compatibility composition, not recovered
source render-queue constants. It has no GraphicRaycaster or input behavior.

## Typography, materials and sound limits

Both prefabs use the exact original `Belwe_Outline.ttf`, GUID
`d2ff47d496f734641a53674a55752dc4`, SHA256
`b11672b2f3561919382ba46048cf666fe66554c17593c6ae30334dbca0925550`.
UberText fields: FontSize70, CharacterSize7.79, MinCharacterSize1, Width/Height1,
Center/Middle alignment, no wrapping, ResizeToFit on, ResizeToFitAndGrow off,
white text and black outline size3.09. Original UberText.SetupTextAndCharacterSize
IL0000–0019 multiplies character size by .01 before TextMesh; ReduceText_CharSize
IL00ca–00ec reduces by .95 up to40 times, clamped to minimum character size.

The adapter uses TMP to generate original-font glyph geometry and maps it into
the original source text transform. Its character-size/pixel-unit conversion,
SDF rasterization and outline width are compatibility rendering, not certified
bit-identical UberText output. `Tools/BakeNativeDamageSplats.cs` creates only the
new font/material/library assets with SaveAssetIfDirty; no scene changes. Original
font, original color/outline settings and recorded fitting limit are retained.
Actual visual verification remains necessary; metadata cannot certify the modern
font renderer's output.

The first actual contact capture exposed a compatibility bug: source star meshes
were visible but their number centers were blank. Installed TMP_MeshInfo.cs
documents current UV0 as Vector4: XY atlas coordinates, Z texture-array index,
W signed SDF scale. TextMeshProUGUI.cs lines4850–4870 writes that W, and its
UpdateSDFScale method lines5600–5629 scales W when geometry scale changes. The
installed TMP_SDF and TMP_SDF-Mobile shaders multiply their distance-field scale
by abs(input.texcoord0.w); a Vector2 Mesh.uv copy zeroes W and cannot display text.
The adapter now copies full Mesh.GetUVs(0,List<Vector4>) into UIVertex.uv0,
preserves Z/sign, and scales W by the glyph-unit/projection factor. UV1 stays
unchanged as modern TMP normalized face/outline mapping. Root runtime capture
and rendered-vertex verification are required after this correction; a nonzero
glyph vertex count alone does not establish visible numbers.

The source material shader is `Hero/Unlit/Unlit_TransparentColor`, with white Color,
LightingBlend0, MainTex scale1/offset0. Its exported shader body is explicitly
DummyShaderTextExporter. The original BloodSplatA/HealSplatA PNGs, source UVs and
colors are preserved through Unity UI alpha rendering; missing original shader
implementation/compositing is not claimed recovered. No replacement texture,
new full-board image or invented movement is introduced.

Hero prefab FSM costArmor plays Armor_Splat_Damage.wav at .08s and .75 volume;
costHealth plays Blood_Splat_Damage.wav at0s and .75 volume; costCorpses references
NullSilence.wav. These are alternate-cost branches. The ordinary costMana branch
does not establish an ordinary-hit splat sound. No one of these is substituted
for attack/spell impact audio, and this presenter adds no ordinary-hit audio.
Root impact/audio recovery owns the separate impact branch.

## Integration contract and ownership

New runtime files are exclusively in
`Assets/_Project/Scripts/UI/NativeDamageSplats/`.
`NativeDamageSplatPresentation.TryShow(int signedDamage,bool hero,Vector2 screenPosition,
Func<Vector2> follow=null,Func<Matrix4x4?> actorPose=null)` returns false if required
source/library/camera data are unavailable. Accepted amount and kind are immutable;
only the provided presentation anchor/matrix can be followed. It requires explicit
library, overlay and boardCamera bindings, has no singleton, mutates no gameplay
model, creates no Camera, accepts no input and marks every Graphic raycastTarget=false.
Each active splat owns its geometry objects and material clone. ResetEffects,
disable and destruction clean them up; the nonblocking tail belongs to this owner.

The library path is `Assets/_Project/Art/NativeDamageSplats/NativeDamageSplats.asset`.
PlayedCount, ActiveCount and RecentSplats provide bounded diagnostic evidence;
recent records hold values/matrices only and retain no gameplay/view references.
The root agent owns scene binding, BattleEffects/area integration, actual Unity
compilation/runtime tests and screenshots. This source audit alone claims none
of those tests passed.
