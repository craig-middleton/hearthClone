# Original minion attack motion source audit

28 November 2026. Source/metadata investigation only. This document establishes the
normal constructed minion attack motion contract; runtime verification and actual
adapter scope are recorded in HANDOFF. It does not certify shader/compositor parity.
No original managed client method was executed or imported into the game.

## Evidence locations and identity

Export investigated:
`/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Box-complete-source/ExportedProject/Assets/AssetBundles/essential_base_global-prefab-0.unity3d/`.
The Interface-native-source export has equivalent named assets with different export
GUIDs; never copy a GUID across exports without resolving its local meta file.

Installed managed metadata:
`/home/craig-middleton/.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Hearthstone_Data/Managed/`.
Read with the project's existing recovery/card-animation-audit/InspectManagedMetadata.exe
and FindManagedCalls.exe, using Unity's bundled Mono. These tools use Mono.Cecil to
read types/fields/instructions and do not load or invoke the original assemblies.

| File (basename; roots above) | SHA-256 |
|---|---|
| AttackSpellController.prefab | `259cb821b2f76c9f4a50ec77c477c5fc5e0060c1d71d71354dd5cb7c55ccac08` |
| Card_Play_Ally_Friendly_Attack.prefab | `6947d8263b49e77743073f44e927e33296d4be62ee0b34c1e186f5f278d9d0fa` |
| Card_Play_Ally_Opponent_Attack.prefab | `6f3bf520a0acb210e1e85975a4a8d1313041048faaa73e11d9dc29c780c4b7a8` |
| AllyInPlay_ReadyAttack.anim | `189bfa3d6010edfba308fc8e45eae639f38b4429a94b0cf3a547e09978fd78b8` |
| AllyInPlay_FinishAttack.anim | `dea5b04da142fe15413efd9ee6e3c389edaf50920c15493470b1aabffd9510cb` |
| AllyAttack_Freindly_BIRTH_AnimEvents.anim | `8d3322b7e026acb8dac07a91e7e723c4ff84e3adec51678f70619f2fdbbf6200` |
| AllyAttack_DEATH_AnimEvents.anim | `9310073d3b11ac282e77b9e78f035afcd050ce15b40041db0736c8bd04acd4c9` |
| AllyAttack_Freindly_BIRTH_AnimEvents_sound.anim | `01c67fcebe31e43802f256c2a30595542be3c8516686f5405f5e8eeebf8263e1` |
| Assembly-CSharp.dll | `2408c5eae3d5ab083b8b290a7278147159e79a3c6e72e1d922ef44028ed16afb` |
| Blizzard.T5.iTween.dll | `04f0721435ac1cd14e68ffebd373db46205818cdbd4408d39ad72ee20021e1b3` |

## Normal attack phase contract

`Card_Play_Ally_Friendly_Attack.prefab` and its Opponent counterpart both bind
BIRTH state1 to external caster animation `AllyInPlay_ReadyAttack`, speed1, layer0,
crossfade0, start delay0. The Box GUID is285e57284a0100a429d84ad52bb4a702.
Its root-path local curves rise0->.3007102 and scale1->1.14 over.25s; the quaternion
curve includes the source small X tilt at.2 then identity at.25. Exact slopes and
keyframes belong to the original animation asset, not a replacement tween.

BIRTH's events object uses `AllyAttack_Freindly_BIRTH_AnimEvents`, Box GUID
9a04a612ab4e28c4982f0c38805fae0e. `OnStateFinished` occurs at.53333336s.
The clip's serialized stop marker1s is not the state-completion trigger.
`AttackSpellController.OnSourceAttackStateStarted(Spell,SpellStateType,object)`
IL0007-0013 sends IDLE2 immediately to ACTION3; IL0019-0037 launches the attack when
ACTION starts. `OnProcessTaskList` IL0456-04e5 starts BIRTH for a resting source;
when already in IDLE/ACTION it advances directly to ACTION. Proposed/held attacks
can therefore have performed BIRTH before acceptance; the clone's click-selection
adapter must state whether it models that proposal phase.

ACTION has no external caster transform clip. Global Card movement starts then.
The misleadingly named `AllyAttack_Freindly_BIRTH_AnimEvents_sound` is bound to the
ACTION3 state, not BIRTH. Its time0 `PlayDefaultSound` references original
FX_Minion_AttackLaunch (Box AudioClip GUID1aae5f7f54a599f42aed85f9d0b6ebe9).
The ACTION events clip also calls `StopWaitingToAct` at0, and source particle clips
call `PlayNewParticles3`/`PlayNewParticles3andChilds` at0. The recorded source launch
sound is thus synchronized with the lunge, after BIRTH, not initial acceptance.

Controller prefab `m_AllyInfo.m_MoveToTargetDuration=.12`, ease enum21=`linear`.
`MoveSourceToTarget(Card,Entity,Vector3)` IL003c-0053 reads these fields and
IL0060-00c1 constructs the position/time/easetype tween and completion callback.
`LaunchAttack` IL00cb-00f3 saves **Card.transform.position** for source and target,
not actor or portrait mesh visual centers. It moves source to the computed endpoint
and target to impact staging concurrently (`MoveTargetToSource`, same duration/ease).

At lunge completion `OnMoveToTargetFinished` IL0033-0041 applies task/impact work.
The normal nonhero branch IL0087-00a2 clears source DoNotSort and calls source
Zone.UpdateLayout. IL00b7-00b9 updates the target layout. IL00ec-00f2 activates the
source attack DEATH5. These are concurrent global layout return and local actor pose,
not a new controller-authored.22s return tween.

DEATH5 binds `AllyInPlay_FinishAttack` (Box GUID72f59f8299e919a4e9bcb3105bd587e6)
to caster, speed1/layer0/crossfade0. Root-path local position starts y1.263741,
reaches.07222223 at.25 and0 at.3. Source scale1.24 reaches1 at.13333334. The original
quaternion tumble has ten keys ending identity at.3; evaluate the supplied curves.
`AllyAttack_DEATH_AnimEvents` (Box GUID963850182de50b747b1f8ad4e0a71364) emits
OnSpellFinished at.51666665 and OnStateFinished at.53333336. Controller completion
can precede the residual zone-layout return. A clone may hold its action queue for
the full displayed return for input safety; disclose that scheduling adaptation.

## Card container versus Actor local transform

`SpellStateAnimObject.OnLoad(SpellState)` IL0021-0065 resolves target1 by finding
the parent **Actor** and choosing `Actor.gameObject`. Target2 (IL006b-00b4) would
choose `Actor.GetRootObject()`, but these minion clips use target1. The clips have an
empty root path. Apply their local transforms to the exported Actor prefab root,
not its child named RootObject. The original Card container's world transform is
the separate coordinate channel used by the controller and zone layout.
The Opponent attack prefab uses the same two caster clips, not mirrored negative
local curves. Only heroes invoke OrientSourceHeroToTarget; normal minions travel
along the computed global vector without a controller-authored facing rotation.
No controller code changes Actor-local y between Ready and Finish; the latter's
higher initial y/scale are source clip data, not grounds to invent a smoothing blend.

`SpellStateAnimObject.SetupAnimation` IL0027-0057 disables automatic playback,
adds the original clip and sets its layer. Play IL0045-006b enables it, sets source
speed and plays directly for crossfade0. Safely bake/evaluate specific transform
channels; never call AnimationClip.SampleAnimation on exported mixed bindings.
The original Box `Card_Play_Ally.prefab` (SHA-256 `a779b693d3d1a67c3333eefccf1f995651cabe8d879f4bce81ed2646eacc39a2`)
has an Animation component111976365255789935 on root Actor GO1709254077376921
(lines1838-1871), preloaded with Ready/Finish among other clips. Its wrapMode0,
playAutomatically0, animatePhysics0, updateMode0 and cullingType0 are explicit.
The geometry-only renderable clone strips that Animation component. Neither the
original component nor SpellStateAnimObject.SetupAnimation specifies ClampForever.
A search of current Assembly-CSharp IL for set_wrapMode found texture setters only,
no Animation or AnimationState wrap setter. Both transform assets are legacy clips
with serialized wrapMode0 (default). Their
last transform key time differs from the state event finish time. A compatibility
adapter evaluating curves after the last key holds their endpoint. A disposable
runtime probe in the actual Unity6000.6.9f1 Editor confirmed this retention: cloned
original ReadyAttack, retained only transform bindings (removed nontransform fields,
Euler hints and events), then used ordinary legacy Animation.Play with component
wrapDefault and clip wrapDefault. Imported length was.25s. Near.2s local y was.30
and scale1.14; after approximately.42s the same pose remained although IsPlaying was
false. No SampleAnimation or original client logic ran, no fixture was saved. Probe
source is temporary external chat work/ProbeAttackClip.cs. This verifies the modern
compatibility renderer's endpoint behavior, not the original client's Unity-version
engine behavior or complete source Actor-state composition.

## Bounds-derived source impact endpoint

`ComputeImpactPos()` IL0015-0030 computes
`P = sourceCardPosition + stagingPoint * (targetCardPosition-sourceCardPosition)`.
Normal stagingPoint is1. Proposed attack type2 applies an extra scalar.5, which is
not the normal accepted attack path.

`ComputeImpactOffset(Card,Vector3)` IL0018-0043 takes
`Actor.GetMeshRenderer(false).bounds`, then recenters that AABB at saved source
Card position (IL0044-004c). Construct a ray from P toward the recentered AABB;
intersect it (IL0051-006b), or return zero if no renderer/intersection. Let E be its
near intersection and C the bounds center. IL0092-00cf computes
`diameter = (2*C-E)-E`, then offset=`(.5-sourceImpactOffset)*diameter`.
The prefab sourceImpactOffset is-.25, so this is.75 times that inward diameter.
The attacker destination isP+offset; the defender destination isP. This is based on
the visible source mesh dimensions, not an arbitrary.82 fraction of attack distance.
`Actor.GetMeshRenderer(false)` IL0013-0020 returns m_meshRenderer (main card mesh).

## Global zone return and easing

`ZonePlay.UpdateLayout()` IL0284-02e3 makes iTween.MoveTo on **Card.gameObject**,
position=`GetCardPosition(index)`, delay=`Card.GetTransitionDelay()` and
time=`m_transitionTime`; it supplies no easing override. Related code scales and
rotates the same Card container to its zone pose. Constructor IL0037-0048 sets both
m_transitionTime and m_baseTransitionTime to1s. BoardStandardGame's ZonePlay
serialization does not override these private fields.

`Blizzard.T5.iTween.dll`, `iTween/Defaults..cctor()` IL0020-0022 sets ease enum16
=`easeOutExpo`; IL0031-0032 sets isLocal=false. Its easeOutExpo(start,end,value)
IL0000-0027 computes`start+(end-start)*(1-Pow(2,-10*value))`, with no endpoint
special-case in that function. At normalized1 this is.9990234375, not exactly1.
A final pose snap during adapter cleanup is a lifecycle adaptation if used.

This establishes the normal/default return policy. Special source flows can override
transition time (PoisonSeeds.01s, deck-to-play1.6s, Battlegrounds base.5s); this audit
is not a reconstruction of those flows or Windfury/proposed/cancel/hero attacks.

## Impact asset selection and limits

Controller normal impact bins are attacker ATK0-2 small,3-5 medium,6-7 large,
8-9999 mega. DetermineImpactSpellPrefab(Card,Card) IL0000-0055 reads the source ATK
and picks the corresponding range; default is medium. ActivateImpactEffects
IL0041-0062 positions it at target Card position and orients by LookRotation of the
saved source-to-target vector. Separate critical ranges exist but are empty in the
standard controller prefab.

Original attack/impact particles, sounds, damage splats, shader response, lighting,
compositor shake and secondary reactions must be independently traced and verified.
Recovering transform motion alone does not complete original attack presentation.
The clone's approved board/minion sizing and UI projection differ from the original
Card/Actor hierarchy; an adapter must preserve those approved placements, separate
Card-stage translation from Actor local clips, and disclose the mapping limits.
No original gameplay/rule code is to be run; gameplay remains clone-owned.
