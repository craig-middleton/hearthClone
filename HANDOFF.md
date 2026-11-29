# HearthClone — rolling handoff

Updated 29 November 2026: original normal-minion attack motion and exact launch
WAV integrated and verified. Use git log -1 to identify the containing checkpoint.
This ONE handoff is included in the same main commit as the code/assets/verifiers.
Previous verified checkpoint: 39e8dfa (burst Material/RenderTexture lifetime fixes),
following 7b6abfb (original rope and production-code audit). A push is verified after
committing; this document does not claim its own future push already succeeded.

## Incoming agent / next effort boundary

1. Read AGENTS.md, this file, PROJECT_STATUS.md, Docs/Recovery/Code-audit.md and
   relevant PROJECT_HISTORY.md sections. Inspect git status; preserve the three
   unrelated changes listed at the end. Use this existing checkout, not a new clone.
2. Craig continued after the Ultra recommendation for source attack reconstruction,
   then resumed after credits refilled. The motion/launch checkpoint is complete.
   The agent cannot inspect or change his actual effort UI setting.
3. Recommend **High next for visual review/playtest** of this checkpoint. Pause for
   Craig to switch and say continue. Review both directions, hero/minion targets,
   lethal retaliation, repeated turns and the original windup/return feel.
4. Recommend **Ultra again before impact shader/state reconstruction**. Explain why,
   stop dependent work, and wait for the switch. Do not silently drop these reminders
   after compaction. Continue routine review/layout/small fixes at High.
5. Significant work goes directly to main/GitHub. Stage intended files only. Before
   EVERY main commit overwrite this root HANDOFF.md and include it in that SAME commit.
   No dated handoff copies or follow-up commit just to add its own hash.

## Original-assets requirements

Use recovered original assets, sounds, curves, transforms and effect settings. No
invented replacement animation or full-board image overlays. Ubuntu compatibility
rendering is authorised, with limits disclosed; original shader bodies are missing.
Preserve approved native board/mana recess, deck pockets, geometry and card typography.
Do not silently rebalance prototype cards: Fireball remains3damage, Frostbolt1 with
minion-only freeze; inclusive30/Coin deck policy remains. No original client gameplay
code is executed/imported. Continue in Codex; no alternate-model handover setup needed.

## Installed attack checkpoint

- BattleEffects captures independent source/lethal-victim snapshots and native minion
  target Card pivots synchronously at acceptance, before sweeps/refreshes. AI queue
  items retain their original models, portrait Materials and coordinates.
- NativeAttackPresentation/NativeAttackLibrary separate original Card-container world
  travel from Actor-root local clips. ReadyAttack curves run during .53333336s birth;
  ACTION plays the exact launch WAV and .12s linear lunge. Contact uses the recentered
  main-mesh AABB diameter and source-impact-offset-.25, replacing the old .82 fraction.
- Original FinishAttack curves run concurrently with the normal1s outExpo zone-layout
  return. Opponent uses the same source local clips, without a guessed mirror.
  The disposable native snapshot owns its world pose; UI root/gem labels follow the
  source model. Live models stay hidden through refreshes and restore on completion/reset.
- Targeted InstallNativeAttacks saves only its library and intended HearthstoneTable
  bindings. No new root actor or preview fixture is saved. Existing broad installers
  must NOT be rerun over approved bindings.
- PrepareNativeAttacks recovered51source records plus exact WAVs, safe builtin-only
  hierarchy/rendering copies, original material values, state settings and hashes.
  Existing GUID assets are reused without rewriting them. SourceConfiguration.json
  and SourceManifest.json are under Assets/_Project/Art/NativeAttacks.

Durable implementation/scope: Docs/Recovery/Native-attack-integration.md.
Exact source identities/methods/IL evidence: Attack-motion-source-audit.md and
Attack-impact-source-audit.md in the same folder. Inspect metadata only; never run
original managed client logic or AnimationClip.SampleAnimation on mixed exports.

## Actual verification and stopping state

29 November, actual Unity6000.6.9f1 Editor:

- Final production compilation completed cleanly, compilationFailed=false.
- All SEVEN VerifyNativeAttacks scenarios passed: original source key poses and
  independent known AABB-contact cases; real clicks both directions to hero/minion;
  source phase/world-pivot/Actor pose and label projection; full return ownership;
  live hide/restore and disposal; queued/mutual lethal snapshots; menu reset separately
  in Birth/Travel/Return; accepted-attack timeout input lock and exactly-once handoff.
- VerifyNativeCombatSnapshots, VerifyPowersAndBattle and VerifyNativeSpells all passed
  afterward, including actual attack/retaliation, lethal original Frostbolt, Fireball,
  source viewport/audio bindings, independent tails and menu/new-game cleanup.
- Read-only review verified51manifest source hashes, copied audio hashes, safe prefab
  component sets, retained source-material null shaders and unique new metadata GUIDs.
- Actual source=screen capture inspected: Docs/Previews/Native-attack-return.png.
  This is a frozen disposable mid-return fixture with existing generic damage markers,
  not user visual approval or a saved match. Preview was discarded; no fixture saved.
- Final active HearthstoneTable loaded/not dirty,14roots, Play STOPPED, auto-tick OFF,
  Console0errors/0warnings, compiling=false. No full manual match, standalone build,
  performance profile, physical speaker listening or exact-parity approval claimed.

Earlier development checks were interrupted by a one-frame/sec background Editor.
The motion fixture now supports separate scenarios, timeScale.1 and longer waits;
production timing and75s deadline remain unchanged. Prior fixture mistakes were
corrected: snapshot identity cannot use a cloned private Minion reference, and audio
cleanup must inspect the presenter's own launch AudioSource rather than menu music.
An ineffective frame-pump experiment was removed. A temporary Editor preference probe
restored its previous values. Safe transform-only legacy playback retained ReadyAttack's
endpoint on modern Unity; this is not original-client engine certification.

Scenario numbers:0 friendly->hero,1 friendly->minion,2 opponent->hero,
3 opponent->minion,4 queued/mutual-lethal,5 phase cancellation,6 deadline; -1 all.
On a slow Editor use a sufficient script AND HTTP timeout; Tools/editor_api.py's
normal request timeout is65s, so long runs need its request(...,timeout=...) helper.
Run each lifecycle fixture in its documented state and never save Play previews.

## Remaining presentation / exact-game gaps

This installs source motion and launch audio, NOT complete original combat effects.

- Birth runs after accepted clicks. The original proposed/held-target workflow can
  run it before acceptance; that aiming/proposal presentation remains unimplemented.
- Queue ownership waits for the full1s layout return, while source spell finish is
  .51666665s after contact. Final layout is snapped to its starting pivot at cleanup.
  This safety scheduling/cleanup adaptation is explicit. Special transition overrides,
  hero attacks and full original actor/zone composition are not reconstructed.
- Current UI-sized native actor/projection is preserved. Native minion targets use
  captured Card pivots; hero targets use the existing UI-to-board-plane adapter.
  Target damage/Taunt reactions and damage splats still need source recovery.
- Existing generic impact bursts, damage numbers and hit audio remain at contact.
  Original small/medium/mega world-impact prefabs and sounds are recovered but NOT
  installed. Large attack6-7 visual prefab is absent from searched Box/Interface
  exports; do not silently replace it with medium/mega and claim parity.
- Retained ACTION event clip had an unavailable original AudioClip reference nulled.
  Exact launch WAV is independently proven by its embedded SoundDef and bound directly.
  Original launch/death particles, card VO, shader/shake/compositor/mixer kernels and
  other spell/power/area effects remain work. Only Fireball/Frostbolt source spell VFX
  are installed. Prior hero idle/flash, intro/deal/menu/mulligan and chosen minion
  placement gaps remain. The broader89-file audit is not repeated by this checkpoint.

## Earlier verified work retained

Original turn rope:10-joint skin, source spiral/rollout curves/particles/masks/WAVs;
75s configurable local deadline, final20s rope; source birth .87s/speeds2/1/2,
unscaled deadline, friendly-only timeout pose using actual .85s imported clip,
source fuse volume.4/fades and standard no-tick settings. Input expiry cancels aim,
combat selection and held ghost, locks new input, waits accepted VFX, advances once.
Opening/AFK/card-modified server timeout policy and exact rope mask/shader/shadow/
shake/compositor/ducking remain disclosed gaps. See Turn-timer-source-audit.md.

Core/input audit fixes (7b6abfb) and resource ownership fixes (39e8dfa) are preserved.
VerifySpellBurstResources previously proved all five fallback builders/natural stop,
texture reuse/resize/release, component teardown and external-binding preservation;
it was not rerun for this independent motion checkpoint. All47card assets retain
approved FranklinGothic body typography, original rich text and stat-gem layering.

## Workspace / Editor / source access

Project: /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Workspace: /home/craig-middleton/Documents/Codex/2026-11-12/if-x20
GitHub: https://github.com/craig-middleton/hearthClone.git — main, Git LFS.
Scene: Assets/Scenes/HearthstoneTable.unity. Unity6000.6.9f1.
Editor: /home/craig-middleton/Unity/Hub/Editor/6000.6.9f1/Editor/Unity
Open through Unity Hub; never launch from a restricted tool shell (prior preferences/
GI-cache failures). Never sample exported mixed clips; bake/evaluate selected channels.

External original source roots (not supplied by a GitHub clone):
/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Box-complete-source/ExportedProject/Assets
/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Interface-native-source/ExportedProject/Assets
/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/ORG-native-source
/home/craig-middleton/Desktop/Hearthstone Export
/home/craig-middleton/Desktop/Hearthstone Extraction
/home/craig-middleton/Desktop/Hearthstone Card Database
Installed client managed metadata:
/home/craig-middleton/.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Hearthstone_Data/Managed

Tools/editor_api.py validates the project and PRIVATELY reads ignored localhost
credentials from Library/Pipeline. Never print/copy/commit credentials. Network access
was renewed for localhost/GitHub in this chat; another session may need permission.
Wait for completed/up_to_date recompile_status with compilationFailed=false before
dynamic verification. Check actual screen captures for visual claims. Temporary chat
work scripts/probes are external evidence, not required tracked recovery artifacts.

## Unrelated local files — preserve/exclude

Assets/_Project/RecoveredDecks/Deck_75_mesh.mat (tracked edit)
Assets/_Recovery.meta (untracked)
Docs/Previews/Native-hero-powers-first.png (untracked rejected early proof)

These remain the only pre-existing unrelated changes and are excluded from this
checkpoint. Do not discard/commit them or claim the whole working tree is clean.
