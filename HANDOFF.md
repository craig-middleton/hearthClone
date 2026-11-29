# HearthClone — rolling handoff

Updated29November2026: current-live comparison and supported-match corrections.
Use git log -1 for the containing checkpoint; this file is overwritten in the SAME
main commit as the code/data/tests. Previous verified baseline: bbcdf39 (original
normal-minion attack motion/audio), following39e8dfa and7b6abfb. Push verification
happens after committing; this document does not claim its own future push succeeded.

## Active user objective and effort boundary — PAUSED FOR SWITCH

Craig explicitly stopped the old roadmap and requested a fresh detailed comparison
against CURRENT LIVE Hearthstone, then fixes. He selected current live, required
ONLY original game assets already on his laptop, and said the mechanics/graphics
look nothing like the real game and must improve. The detailed initial comparison
was delivered before production edits. Current-live-parity-audit.md is the durable
whole-project report, with all26cards, baseline/current states and remaining gaps.
This checkpoint improves supported mechanics; it does not complete that objective
or claim graphical parity. Old custom-balance/inclusive-Coin preferences are
superseded by his selected current-live target after the detailed explanation.

1. Read AGENTS.md, this file, PROJECT_STATUS.md, Docs/Recovery/Code-audit.md,
   Docs/Recovery/Current-live-parity-audit.md and relevant PROJECT_HISTORY.md entries.
   Inspect git status; preserve the three unrelated files below. Use this checkout.
2. High was recommended for this audit/routine integration pass. The agent cannot
   inspect/change the actual UI effort setting. The checkpoint is verified.
3. NEXT recommend **Ultra** for major original graphics/sequence/shader recovery,
   explain why, and PAUSE. Wait for Craig to switch and say continue before dependent
   source reconstruction. Prioritize shared targeting/inspection and common original
   summon/death/damage-feedback/power/area sequences from the fresh comparison,
   using actual screen/action pacing. Avoid another low-impact typography loop.
4. After that complex source work, recommend High again for routine review/playtest
   at a useful boundary; pause for his switch. Do not lose reminders at compaction.
5. Credits may interrupt. Craig explicitly wants us to resume where saved when he
   says continue/credits restored, not restart the comparison or ask the baseline again.
   Stop promptly whenever he says stop. No extra per-part approval is required.
6. Significant work goes directly to main/GitHub. Stage only intended files. Before
   EVERY main commit overwrite this single HANDOFF.md and include it in SAME commit.
   Never create dated/numbered handoffs or a follow-up commit just for its own hash.

## Installed this checkpoint

- Current confirmed card values/effects: Fireball4mana6; Frostbolt2mana3and character
  Freeze; Blizzard6mana2enemy-area+Freeze; Flamestrike7mana5; ArcaneBolt1mana2with
  Manathirst8=3; Wisp0mana1/1; Shieldbearer1mana0/4Taunt; Cone3mana. Stable source IDs
  for11confirmed identities;15unmapped/uncertain playable identities remain explicit.
- Targeted Tools/InstallCurrentCardParity edits actual26livepool references only,
  saving intended data/effects with SaveAssetIfDirty. New isolated effects live in
  ScriptableObjects/CurrentParity. Historical shared damage/art/name assets retained.
  No broad art/name/board installer was rerun; no scene or new art/audio/curves saved.
- CardDamage.GetAmount handles caster-dependent Manathirst for rules/AI/presentation;
  threshold uses MaxMana, including spent crystals, excluding temporary Coin mana.
  Player stores hero Freeze and owner-phase hooks; weapons/hero attack system absent.
- Both decks30regular cards, randomized actual starter,3/4opening, separate Coin
  to second player after mulligan. Forced starter settings exist for isolated tests.
  AI-first normal opening runs and hands back to the human correctly.
- Minion drop position selects insertion among living views, including both players;
  invalid indexes reject before any spending/mutation/event. Default model append
  preserved for existing callers; cap7and Cone adjacency use actual chosen order.
- Area stages now join shared input/End Turn lock. GameManager retains AI turn until
  accepted battle/area queues drain, then advances/draws once and starts fresh human
  clock; Update does not subtract the preceding AI frame. Model AI still selects
  its actions synchronously; no general server-style action/trigger pipeline added.
- AI prioritizes immediate legal spell lethal through Armor, caster-aware damage,
  useful healing/Freeze/mana, Cone groups and lethal after removing the last Taunt.
  This remains a local policy, not Blizzard's proprietary AI.

## Evidence / actual verification

Actual Unity6000.6.9f1,29November2026:
- Production compilation completed, compilationFailed=false.
- VerifyCurrentCardParity passed live costs/stats/IDs, both owners' corrected damage,
  Freeze/Blizzard ownership/dead filtering, Manathirst7/8/10with spent/temporary mana,
  hero Freeze phase hooks and Play-mode native cost/rich-description binding.
- VerifyCoreRules all11groups, VerifyGameManagerLifecycle, VerifyAIParity7groups passed.
- VerifyMinionPlacement0/1/2 passed rule atomicity/events/cap/actual Cone adjacency and
  real left-pointer insertion before/between/after living minions for both players,
  excluding held-dead views. Disposable isolated fixtures, no scene/assets saved.
- VerifyMatchFlowParityall passed both forced openings/Coin/draw/mana/replacement,
  four-card center raycasts,12random openings (4human/8AI, not a fairness proof),
  real Flamestrike action/deadline lock and exactly-once handoff, queued AI Fireball+
  twoattacks with no human clock, plus normal AI-first opening.
- Updated VerifyFrontEnd, VerifyStartingDecks, VerifyTurnTimer and VerifyNativeSpells
  all passed. They now test current balance/opening/deferredAI assumptions; frontend
  restores persisted AND in-memory deck selection. Prior preferences retained.
- ObserveMatchParity(2) passed normal UI-driven result/PlayAgain/result,44humanactions,
  AIwinTurn19thenhumanwinTurn16, menuCleanup=true, no injected health/mana/decks/timer,
  production75seconds and timeScale1. Both disclosed seeded random openings happened
  AI-first; focused checks separately cover human-first. No custom deck was saved.
  This is automated UI input/raycast evidence, not a physical manual match.
- Actual1280x720 source=screen normal four-card mulligan capture inspected: Fireball6,
  Shieldbearer1mana0/4, fourKEEPcards. It does not establish visual parity. Capture and
  full smoke trace live in this chat's work folder outside repo, not game assets.
- Final HearthstoneTable active/loaded/notdirty,14roots; Play STOPPED, auto-tick OFF;
  compiling=false, Console0errors/0warnings. No preview fixture saved.

One early mulligan fixture checked raycasts before Canvas Graphics registered; waiting
one frame fixed that fixture, all centers reachable, no production layout modified.
A capture requested during the long smoke timed out before starting (commands are
serialized); it did not affect the match. Later capture succeeded after tests ended.
No standalone build, physical speaker listening, performance profile, exact live-client
approval or exhaustive modern rules/card certification claimed. Other historical
verifiers were not all rerun; no new exhaustive audit of every source file claimed.

## Remaining work and original-assets constraints

See Current-live-parity-audit.md for the detailed comparison. The26card pool is still
partly prototype content without class/rarity/print/format/tribe metadata or coherent
class-legal decks. No general weapon/hero attacks, battlecry/deathrattle/trigger queue,
auras/Secrets/Discover/modern keyword framework or complete client/network/economy.
Do not claim matching a few Mage cards makes the full current game implemented.

Graphics still materially differ: generic impacts/floating labels/hit audio, power
projectiles and area sequences; incomplete original summon/death/VO/hand-play/opening
and shared targeting/inspection; custom hero sway/flash and hand hover; missing source
shader/noise/glow/bloom/distortion/compositor/lighting response. Only Fireball/Frostbolt
source spell VFX installed. Original normal-minion attack motion/launch installed at
bbcdf39; small/medium/mega impacts recovered but not integrated, large6–7 visual absent
from searched exports. Do not silently substitute another tier. Prior native board,
mana recess, deck pockets, source geometry/fonts/typography must be preserved.

Use ONLY recovered original laptop assets, sounds, curves, transforms and effect
settings. No invented replacement motion/art/effects or full-board screenshot overlay.
Ubuntu compatibility integration/rendering is authorised with limits disclosed;
original shader bodies are missing. Web official renders are reference evidence ONLY,
not game assets. Temporary downloaded Wisp/Shield/Cone renders stay outside Assets.
Original local database dates14Oct2026; official29Nov references verify selected values.
Live37.0.2listing was checked; announced37.2is1Dec, not already live on29Nov.
Card evidence: Docs/Recovery/Current-card-parity-source.md. Full source studies:
Native-attack-integration.md, Attack-motion-source-audit.md,
Attack-impact-source-audit.md, Turn-timer-source-audit.md in Docs/Recovery.

## Workspace / Editor / safe continuation

Project: /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Current chat workspace: /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
GitHub: https://github.com/craig-middleton/hearthClone.git — main, Git LFS.
Scene: Assets/Scenes/HearthstoneTable.unity. Unity6000.6.9f1 already open.
Open via Unity Hub, never launch Editor binary from restricted tool shell.
Never AnimationClip.SampleAnimation mixed original exports (native crash); safely
bake/evaluate selected transform channels. Inspect source managed metadata only;
never execute/import original client gameplay logic into our game.

External ORIGINAL sources, NOT supplied by a GitHub-only checkout:
/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Box-complete-source/ExportedProject/Assets
/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/Interface-native-source/ExportedProject/Assets
/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/recovery/ORG-native-source
/home/craig-middleton/Desktop/Hearthstone Export
/home/craig-middleton/Desktop/Hearthstone Extraction
/home/craig-middleton/Desktop/Hearthstone Card Database
Installed original client managed metadata:
/home/craig-middleton/.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Hearthstone_Data/Managed

Tools/editor_api.py validates project and PRIVATELY reads ignored Library/Pipeline
localhost credentials. NEVER print/copy/commit tokens/descriptors. Network session
permission was granted for localhost/GitHub; a fresh session may need the narrow
request_permissions grant. Use helper get /api/editor_status first. For tests:
script recompile -> wait completed/up_to_date and compilationFailed=false; Play start;
editor set_auto_tick enabled=true interval-ms=0 persist=false; script run with documented
file/args/timeout. Stop Play then auto_tickfalse afterward; never save test fixtures.
Commands serialize: finish long script before capture/other exec commands. Default
HTTP65s; long scripts need editor_api.request(...,timeout=...) as well as script timeout.
ObserveMatchParity(2) used850script/880HTTP and completed in132seconds this run.

## Preserved unrelated local edits — EXCLUDE

These were present before this task and remain untouched/uncommitted:
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

No other unfinished production work is intended to remain outside this checkpoint.
If credits interrupt before commit, git status distinguishes local work. No push
success may be claimed until origin/main remote hash equals the new local main hash.
