# Ordinary Coin card: actor and Summon binding

11 December 2026. The previously unproven ordinary GAME_005 hand-card binding is
now established using original installed bundle/type-tree data, client metadata/IL
and source prefab references. This is separate from the physical Coin.prefab rig.
No original managed method, Animation, prefab behavior or shader executed here.

`Tools/PrepareCoinCardBindingEvidence.py` reproduces the evidence under
`Coin-card-binding-source/`. It checks the installed
`carddef_base_global-244154c1-prefab-1.unity3d`, CAB
`CAB-44a1731e53dbbbf681a40ead8d1bfe82`: CardDef pathID4442805947996811336 points to
GameObject1072812434018316360 named GAME_005. The complete CardDef is preserved.
Original hashes of bundle/DLLs/source prefabs/database and focused IL are recorded
in Source.json. Reader programs are our existing data-only UnityFS/type-tree and
Mono.Cecil inspectors; they do not load client assemblies for execution.

The base Coin is SPELL5, BASIC, non-premium0 in the supported opening. Its CardDef
has empty customSummon/customSpawn paths and an empty SpellTableOverrides array.
The laptop CARD_SET_SPELL_OVERRIDE table contains one record, cardSet1143 and
SUMMON_IN_FORGE; it supplies no baseCoin/Summon2 override. This table was checked
rather than assuming that absence of CardDef overrides proves the entire chain.

For a visible friendly hand, ActorNames selects its hand actor. SPELL5 maps to
ACTOR_ASSET1; normal premium0 falls through the ordinary dictionary to
`Card_Hand_Ability.prefab:3c3f5189f0d0b3745a1c1ca21d41efe0`. Its
m_spellTablePrefab is `Card_Hand_Ability_SpellTable.prefab:62c19ebc0789b4f00b9f393b17349cb2`.
That table's m_Type2 entry is
`Card_Hand_Ability_SummonIn.prefab:58d7bdf9c104f4c1fb04bd97e3435ebc`.
Actor.LoadSpell checks card and set overrides, then this shared table. Thus the
previous generic candidate is proven for the ordinary base Coin, under these
conditions. This does not prove every cosmetic Coin identity or server-injected
actor override. Source export GUID aliases differ; each copied hierarchy resolves
within its own export root.

The SummonIn FSM proceeds:

1. Birth initializes Actor/Highlight_Card_Plane, signals SpellStateAction Birth,
   starts FX_Condensation and waits .5seconds, realTimefalse.
2. State2 plays Secret_AbilityEchoOut on the original echo quad.
3. State1 makes Actor visible, turns Highlight_Card_Plane off, and plays
   Secret_AbilityEchoFade.
4. None hides the echo and signals SpellStateAction None; the spell completion
   callback then refreshes/reflows the Coin using the manager's existing source
   callback. See Original-Coin-opening-sequence.md for exact callback semantics.

Both PlayAnimation actions wait for their actual AnimationState completion; their
IL calls Finish only when the state is disabled/finished. They are distinct from
AnimationPlaythroughAction, which finishes immediately. No action changes speed;
the ordinary native Animation state default is1. The latest float keys are
.6666667seconds for Out and .35seconds for Fade. Exported AND original binary
MuscleClip.StopTime are1; that field is not established as the legacy state's
runtime length. Check imported AnimationClip.length independently; do not use the
manager's fixed1second wait as a substituted Summon completion callback. This
read-only evidence pass makes no timing/parity claim about Unity6 import behavior.

`Tools/PrepareNativeCoinSummon.py` prepares safe original assets under
`Art/NativeCoinSummon`: four GameObjects/Transforms, one original echo mesh/renderer,
one original condensation ParticleSystem/renderer, two original meshes, two
materials/textures and two authoring clips. All source MonoBehaviours, Animation
players, colliders and audio components are stripped; renderers/playOnAwake are
explicitly disabled for owned simulation/capture. No events remain in the copied
clips. Source originals are untouched; original curves/transforms/native particle
modules/UVs/gradients are retained. Never call SampleAnimation on these clips.
Preparation detaches copied material shaders; do not rerun over later authored
compatibility bindings without deliberately rebinding them.

The echo material uses Hero/Particle/Particle Additive + 1, already evidenced by
OriginalMulliganParticles kind0. Condensation uses Hero/Additive/Additive, evidenced
by kind1's2vertexTint path. Compatibility shader binding/rendering and live
completion/cleanup tests belong to integration; this preparation pass did not
call the Unity API or test visuals. The Coin face can use the existing original
native card mesh adapter; a copied Coin texture plane would not replace this
SummonIn effect or the separate physical rig.
