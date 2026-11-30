# Original attack impact and sound source audit

Source investigation began 28 November 2026; the 29 November presentation pass
adds a safe data adapter for the three available world-impact tiers. This records
source evidence and compatibility limits; consult HANDOFF.md for actual Editor
installation, runtime verification and visual findings. No original managed client
code is executed or imported by the adapter.

## Source locations

The primary export is external to Git:

`/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Box-complete-source/ExportedProject/Assets`

All prefab/clip names below resolve beneath
`AssetBundles/essential_base_global-prefab-0.unity3d/` in that export unless stated.
The Interface-native-source export contains matching attack controller/impact
assets and was also searched for the missing large tier. Desktop WAV originals are
under `/home/craig-middleton/Desktop/Hearthstone Export/AudioClip/`.

## Impact tier selection

`AttackSpellController.prefab` serializes the following `m_ImpactDefHandles` ranges:

| Range | Original prefab handle | Local recovery |
|---|---|---|
| 0–2 | ReuseFX_Ally_Attack_Impact_Small_PREFAB.prefab:d507b4e4c8918fa4fb96a889f5181c00 | Present |
| 3–5 | FX_Ally_Attack_Impact_PREFAB.prefab:6c71198e5d017044d904c9095071972f | Present |
| 6–7 | FX_Ally_Attack_Impact_Large_PREFAB.prefab:9de87064a0d9231479ec94c43c218741 | Not present in searched exports |
| 8–9999 | FX_Ally_Attack_Impact_Mega_PREFAB.prefab:17d6b20302c03fb4f810aefb2df1b5ef | Present |

The controller's default impact handle is the medium prefab; critical impact
handles are empty. Its staging point is 1 and source-impact offset is -0.25.
Read-only Mono.Cecil inspection of installed Assembly-CSharp now establishes the
range input: AttackSpellController.DetermineImpactSpellPrefab calls
source.GetEntity().GetATK() at IL_0000–000b, then passes this integer to
SpellUtils.GetAppropriateElementAccordingToRanges at IL_0027–0055. It is attacking
entity ATK, independently of armor absorption, shields or actual health damage.
Critical bins are considered only when nonempty and the attack was critical.
The standard serialized controller has no critical bins. The no-range-match
fallback at IL_0072–0078 is the medium handle: negative ATK and ATK greater than9999
therefore select medium in the adapter. The missing local6–7 prefab still has an
original matching handle, so absence from this export does not justify fallback.

Managed metadata source (external to Git):
`/home/craig-middleton/.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Hearthstone_Data/Managed/Assembly-CSharp.dll`.
Inspection uses recovery/card-animation-audit/InspectManagedMetadata.exe through
Mono.Cecil, never loads/invokes gameplay types. Assembly SHA-256 at this audit:
`2408c5eae3d5ab083b8b290a7278147159e79a3c6e72e1d922ef44028ed16afb`.

Searches for the large prefab's filename and original asset handle across all
Box-complete-source and Interface-native-source prefab/asset/meta files found only
the references in each AttackSpellController. Filename searches of recovery and
Desktop assets also found no large impact prefab. This does not prove the installed
client lacks the asset. Do not silently substitute medium or mega for that tier
and claim original parity. `FX_Minion_AttackImpactLarge.prefab` is a SoundDef, not
the missing visual prefab.

## Recovered impact composition

| Prefab | Geometry/effects | Authored state |
|---|---|---|
| Small | 6 ParticleSystems, 2 Animation components, no decal mesh | DEATH_STATE, SpellState m_StateType 5, delay 0 |
| Medium | 7 ParticleSystems, 2 Animation components, WeldSparkQuad decal mesh | DEATH_STATE, SpellState m_StateType 5, delay 0 |
| Mega | 10 ParticleSystems, 3 Animation components, WeldSparkQuad decal mesh | DEATH_STATE, SpellState m_StateType 5, delay 0 |

Direct GUID references from these three prefabs resolved against their export's
metadata index. Preserved materials include GenFX_ManaMotes1, GenFX_RedSplat1,
GenFX_Debris2/GenFX_Debris02, GenFX_FlareTP_A and GenFX_SpikeHit2. Medium/mega use
Decal_Splat1. Mega additionally uses FX_ShockwaveFire1b, GenFX_DustA and
GenFX_ShockwaveFire2. These are original inputs; their unavailable original shader
bodies still require disclosed compatibility rendering.

The medium DEATH state references AllyAttack_WorldImpact_AnimEvents,
AllyAttack_WorldImpact_Decal, AllyAttack_DEATH_Flare1 and AllyAttack_DEATH_HitSpike1.
Small additionally references FX_PlayNewParticlesChildsFrame0; mega references the
ShakeMega event variant and that particle-trigger clip. Several original script
components also control particle playback. A safe stripped prefab requires an
adapter to recover these exact state/curve/particle commands; it does not become a
complete original effect merely by retaining the hierarchy.

## Safe state, particle and curve adapter

`Tools/PrepareNativeAttackImpacts.py` reads the prior NativeAttacks source manifest
and original YAML, and writes only NativeAttackImpacts/SourceConfiguration.json.
It reuses the existing safe source prefab/texture/mesh/clip/WAV assets and their
GUIDs. `Tools/InstallNativeAttackImpacts.cs` creates a separate
NativeAttackImpactLibrary, three playable prefab copies and ten compatibility
materials. It never modifies recovered originals or scenes. The runtime
NativeAttackImpacts presenter accepts source ATK and two immutable world Card
pivots through TryPlay; the combat caller captures these at acceptance.

Managed AttackSpellController.ActivateImpactEffects first unparents the effect,
sets source and target, then uses target Card.transform.position at IL_0041–004f
and Quaternion.LookRotation(m_sourceToTarget) at IL_0054–0062. The adapter uses
that world placement/orientation. Hero pivots currently use the existing native
board-plane projection adapter rather than a recovered original hero Card root;
this limits exact hero-target placement parity.

Small and mega use frame-zero FX_PlayNewParticlesChildsFrame0 events. Managed
PlayNewParticles.PlayNewParticles3andChilds specifically plays
m_Target2.GetComponent<ParticleSystem>().Play(true); each source component's
m_Target2 points at its own debris root. The adapter resolves that exact field,
then recursively plays small FX_Debris2_new or mega FX_Debris1_new. It does not
guess from a clip filename. Medium instead has seven playOnAwake systems and no
explicit playback callback. All retained particle modules/transforms remain from
the source prefabs. Managed ParticlePlaybackSpeed.Init collects descendants and
Update assigns m_ParticlePlaybackSpeed directly; it does not multiply the old
speed. Small and mega therefore run all descendants at1.5; medium's two debris
systems remain1 and its other five systems1.5.

Medium serializes seven external animation entries whose m_GameObject is null and
m_Target is0. Managed SpellStateAnimObject.OnLoad logs a missing object for this
case, and Play returns without playing it. These Flare/HitSpike entries are kept
as explicit omissions in generated evidence; no replacement target is invented.
The valid medium/mega decal clip has only Material._Color.a keys:1 at0 and5s,
0 at6s, with source slopes/weights retained. A MaterialPropertyBlock evaluates
only that validated channel. No mixed AnimationClip.SampleAnimation call is used;
all copied Animation components remain disabled, so original callbacks cannot run.

Material installation reuses the existing Fireball Source Surface compatibility
shader for the four evidenced Hero shader families, and the existing URP particle
shader for the already exported URP RedSplat material. Only declared source shader
properties are read; stale saved parameters from other families are ignored.
The original cutout/depth/blend intent, texture scale/offset, colors and declared
multipliers are retained where supported. Original GPU kernels, lighting blend,
glow composition and soft-particle behavior are not reconstructed. No new shader,
paint, procedural noise, shake or authored motion is added.

## Exact sound bindings

The embedded impact SoundDefs in the effect prefabs are authoritative for those
effects. They differ from the separately exported generic SoundDef of the same name.

| Binding | Original clip(s) | Pitch | Volume | State delay |
|---|---|---|---|---|
| Launch SoundDef | FX_Minion_AttackLaunch.wav | 1 | 1 | Set by attack sequence, not this SoundDef |
| Small impact | FX_Minion_AttackImpact.wav, one weighted clip | 0.9–1.1 | 1 | 0 |
| Medium impact | FX_Minion_AttackImpact.wav, one weighted clip | 0.9–1.1 | 1 | 0 |
| Mega impact | FX_Minion_AttackImpactLarge.wav, one weighted clip | 0.9–1.1 | 1 | 0 |
| Medium crowd | tavern_crowd_play_reaction_quite_positive_1.wav through _5.wav, equal weight | 0.9–1.1 | 0.8 | 0.1 s |
| Mega crowd | tavern_crowd_play_reaction_very_positive_1.wav through _5.wav, equal weight | 0.8–1.1 | 0.8 | 0.1 s |

Small has no crowd AudioSource. Embedded state audio entries have
`m_PlayGlobally: 0`, `m_StopOnStateChange: 0` and `m_Enabled: 1`. SoundDefs have
category 1, ducking enabled (`m_IgnoreDucking: 0`) and no instance limit. Original
mixer/ducking parity is not established by the clip bindings alone.

The standalone FX_Minion_AttackImpact and FX_Minion_AttackImpactLarge SoundDefs use
pitch 0.8–1.1 rather than the embedded 0.9–1.1. Do not mix their settings. WAV names
are serialized logical asset keys; AssetRipper's exported audio is named `.ogg`
with regenerated export GUIDs. The Desktop WAV originals exist and avoid that
logical-key/export-GUID mismatch.

| Desktop WAV | Bytes | SHA-256 |
|---|---:|---|
| FX_Minion_AttackLaunch.wav | 12604 | 93b27ad0744f75d7a8be7ea595e9194b58f3a6ae3cff17b7819e66ee9adc209d |
| FX_Minion_AttackImpact.wav | 143168 | b471ccc0612fa785e13f43206c18423a0467ef9d50368ad091cdf1b82dd7d86a |
| FX_Minion_AttackImpactLarge.wav | 157232 | c1c397f98a0153b080a60962fc4798b3c8a28cc7f3cd4b26b96f229991f2084f |

## Animation events and shake limits

AllyAttack_WorldImpact_AnimEvents serializes StartShake at 0.016666668 seconds and
OnStateFinished at 7.016667. The Mega variant also invokes
ShakeAllMinionsRandomLarge at 0.016666668. Both serialize `m_StopTime: 1`, so the
stop marker must not be mistaken for the duration of their authored event schedule.
The export's one-second stop marker conflicts with both its later event and its
decal keys through6s. The adapter deliberately uses the raw source event/key
schedule instead of sampling a potentially truncated imported clip. Managed
Spell.OnStateFinished changes state, and
AttackSpellController.OnImpactSpellStateFinished releases the spell when its
active state is0. The safe adapter independently retires each impact at the
source7.016667s finish marker; this tail does not extend the combat input lock.
Menu/reset stops all its audio and deactivates/destroys all owned roots immediately.
The longest recovered mega crowd clip is5.466s; even pitch0.8 plus its0.1s delay
finishes before7.016667s. The lifetime therefore preserves every recovered tail.

The medium CameraShaker has amount (0.05, 0.05, 0.05), intensity keys 0→1 and
0.25→0 with slope -4, hold disabled. Data alone does not supply the shake kernel;
do not invent random shake and label it original. Never call SampleAnimation on
these mixed exported bindings: safe evaluation must select supported original
channels and explicitly handle known event commands.

## Damage splats are a separate subsystem

Card_Play_Ally_DamageSplat contains original BloodSplat/BloodSplatB, heal, poison,
critical and skull geometry plus an UberText DamageText using Belwe_Outline.ttf.
Its DamageSplatSpell component selects those objects. Card_Play_Hero_DamageSplat
also has armor/health variants and original Armor_Splat_Damage.wav and
Blood_Splat_Damage.wav SoundDefs, both volume 0.75 and pitch 1. These are distinct
from the world-impact particles. Replacing a generic impact burst does not recover
damage-number/splat motion or prove timing parity; those need their own source
state/managed-metadata investigation.

## Feasible integration boundary

Recover small, medium and mega impact prefabs with their original transforms,
particles, meshes, textures, data channels and SoundDef selections. Strip executable
original scripts/colliders and adapt known state/audio/particle commands. Keep the
missing large visual tier explicit. Preserve gameplay damage and the approved
snapshot ownership/refresh behavior. Disclose unported shader/shake/mixer kernels,
damage splats, card-specific attack voice lines and any unrecovered dependency.

The initial audit performed no Unity import/runtime/visual/listening test.
The subsequent data preparation has run successfully and validates concrete
channels/targets while leaving original files untouched. Installation/runtime
verification belongs to the main agent's Editor pass. VerifyNativeAttackImpacts
covers selector boundaries/fallback, missing6–7, particle counts/startup/speed,
explicit callback targets, decal hold/fade keys, exact sound lists/ranges and
tail length. Real accepted attacks, direction/position, natural cleanup and menu
reset require the separate Play mode integration verification; do not infer visual
approval or complete graphics parity from source/asset checks.
