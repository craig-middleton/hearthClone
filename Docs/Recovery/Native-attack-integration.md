# Native minion attack motion adapter

29 November 2026. This checkpoint installs original normal-minion motion and the
exact launch WAV. It does not install the recovered world-impact prefabs or claim
complete original combat presentation.

## Runtime boundary

BattleEffects still observes already accepted combat; no damage, targeting, mana,
turn rule or card balance changed. It captures independent attacker/lethal-victim
snapshots and the native defending Card pivot before synchronous sweeps/refreshes.
Queued AI attacks therefore retain their own models, portrait Materials and target
coordinates even after the live source views are gone.

NativeAttackPresentation uses NativeAttackLibrary's safely baked original Actor
root channels: ReadyAttack during the .53333336-second birth event, .12-second
linear Card-container travel, then concurrent FinishAttack Actor-local pose and
one-second out-exponential Card-layout return. The launch WAV starts with ACTION,
after birth. Contact follows the original source-mesh AABB intersection/diameter
and source-impact-offset -.25, rather than a fixed fraction of travel distance.
Opponent minions use the same original local clips; no mirrored substitute added.

NativeMinionPresentation's source-pose flag applies only to the disposable attacking
snapshot. It suspends UI-driven stage remapping during world travel while still
projecting native gem labels. The UI snapshot root follows the body projection.
The ordinary live actor stays hidden through refreshes and is restored at completion
or menu/reset. Existing snapshots retain independent model/material ownership.
The approved board, source geometry, mana recess, decks and card faces are unchanged.

## Source evidence and authoring

Attack-motion-source-audit.md records original prefab/managed-metadata hashes,
method signatures/IL offsets, state/events, local clip targets, bounds math, global
layout defaults and the modern safe legacy-playback probe. Attack-impact-source-audit.md
records impact ranges, exact sound bindings, missing dependencies and shader limits.
No original managed client method is executed or imported as gameplay code.

Tools/PrepareNativeAttacks.py reads the external Box export and exact Desktop WAVs.
It copies only safe builtin hierarchy/rendering data, preserves source hashes,
material properties and original state settings, and reuses existing project GUIDs
without overwriting their assets. SourceConfiguration.json and SourceManifest.json
under Art/NativeAttacks distinguish imported source data and missing dependencies.
The retained animation assets are data; mixed original events are not executed.

Tools/InstallNativeAttacks.cs requires clean HearthstoneTable Edit mode. It checks
original caster target1, speed1, no crossfade, source event times, all10 root pose
channels, controller .12/linear21/-.25 and the exact launch SoundDef/WAV. It saves
only the attack library and intended scene bindings. It never instantiates or saves
an impact preview. Do not rerun broad historical card/board installers.

## Compatibility and unfinished presentation

The original Card/Actor hierarchy is adapted to the existing approved UI-sized
minion models. Native minion targets use acceptance-time source Card pivots;
hero targets still map the existing hero UI position onto the board plane.
These mappings are not a certification of pixel-exact original composition.

The adapter performs birth after accepted click attacks. The original client's
proposed/held-target attack phase can perform birth before acceptance; that aiming
workflow is not reconstructed. For input and snapshot safety this queue item owns
the full one-second return, while the original spell-finish event is .51666665
seconds after contact. The final Card pose is snapped to its starting layout at
cleanup. Source curve values/slopes and the intervening motion are retained.
Special transition overrides, hero attacks, target damage/splat animation, Taunt
reaction sequences, attack VO and source launch/death particles remain separate work.
Existing generic impact bursts, damage numbers and hit audio still run at contact.

Small, medium and mega world-impact assets are recovered safely but are not installed
in the playable scene. The attack6-7 large visual prefab was absent in the searched
Box/Interface exports; no medium/mega substitute was created. An unavailable launch
AnimationEvent AudioClip reference was nulled in its retained source clip; the exact
launch WAV is independently proven by the caster's embedded SoundDef and is bound
in the adapter. Original shader bodies, shake/compositor and audio mixer ducking
remain unported. Source textures and saved material values alone do not prove parity.

## Verification

On29November all seven VerifyNativeAttacks scenarios passed in the live Unity
6000.6.9f1 Editor. VerifyNativeCombatSnapshots, VerifyPowersAndBattle and VerifyNativeSpells also
passed afterward. The actual Game-view return capture was inspected at
Docs/Previews/Native-attack-return.png, then its fixture discarded. Final Editor
was clean Edit, auto-tick off, Console0errors/0warnings; no full manual match, standalone build or user approval is claimed.
VerifyNativeAttacks supports scenario0 friendly-to-hero,1 friendly-to-minion,
2 opponent-to-hero,3 opponent-to-minion,4 queued/mutual-lethal combat,
5 menu interruption at every phase,6 busy attack timeout, or -1 for all.
All fixtures require Play/auto-tick, restore settings and must never be saved.
On the observed throttled background Editor, motion scenarios use timeScale.1 to
observe the short travel over several frames; each can take about55wall-clock
seconds. Run scenarios separately with a sufficient API timeout. Production timing
and the75-second turn setting are not modified by this fixture scaling.
