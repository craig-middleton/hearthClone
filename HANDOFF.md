# HearthClone — rolling handoff

1 December2026. Craig asked to wrap up at a sensible point for tonight. STOP after
this checkpoint/push verification. Use git log -1 to identify containing commit;
previous verified/pushed baseline ba0f8cf. This SINGLE HANDOFF is overwritten in SAME
main commit; no future push success claimed here. Preserve unrelated3files below.

## User target / next effort boundary

User supplied EXACT visual reference:
/home/craig-middleton/Pictures/Screenshots/Screenshot From 2026-11-13 13-25-59.png
It targets card appearance/placement and green ready glow, using ONLY original game
install/Desktop assets. Scope narrowed to opening through FIRST TWO PLAYER TURNS,
including intervening opponent turns. Work step by step, show visual checkpoints.
Plan: measure reference -> exact card appearances -> static placement -> source green
halo -> opening/mulligan/draw/play/turn sequences -> continuous opening comparison.
Do not restart the whole-project audit or focus only on mechanics passing tests.

Craig CONFIRMED HIGH for this session. These static/data/layout fixes are complete.
NEXT recommend ULTRA for original green highlight shader/flare/mote/compositor and
opening sequence reconstruction; explain why and PAUSE for his switch/continue.
He asked to keep recommending High/Ultra as appropriate; actual UI effort cannot be
inspected/changed by agent. Tonight he requested stop, so do not ask a switch now.
If credits interrupt/refill, resume this exact checkpoint without restarting audit.

## Installed static reference checkpoint

-7wrong original portraits corrected using exact CardDef-to-owningGameObject-to-
  portrait bindings, not guessed name/image associations: Wisp, Shieldbearer,
  IronfurGrizzly, Wolfrider, Blizzard, Cone, ArcaneBolt. Original PNGs copied byte-
  identical from Desktop. Four other verified portraits and15unmapped cards unchanged.
  No geometry/name/font changes. Source manifest/hash/bundle/pid/logicalGUID evidence:
  Docs/Recovery/Card-portrait-bindings.md/.json. Targeted prepare/install tools under
  Tools; seven new sprites in Art/VerifiedCardPortraits. Source data still26card pool.
- Canvas height matching plus NativeBoardPresentation.matchReferenceHeight preserves
  original34.870445verticalFOV at narrow reference aspect, instead of shrinking all
  board/card composition with width-fit Expand. Existing other scenes defaultlegacy.
  Friendly/enemy board rowY−50/+140 measured from reference. Original meshes, mana
  recess, decks, fonts and hand fan/motion preserved. Authoring tool:
  Tools/InstallReferenceCardLayout.cs. No handx/hover/shader guesses made.
- Actual1136x768game render (2x568x384reference) used, NOT stretching16:9capture.
  Full-row frame inspected with corrected canonical portraits and closer layout.
  Disposable10mana/7friendly/4enemy/8hand fixture is NOT normal first-turn balance.
  TemporaryGameView customsize removed and original selection restored; no fixture
  saved. Work/ReferenceCardFixture.cs and captures live only in this chat workspace.
- Existing dirty BelweOutline.asset/.mat were exact TMP-derived shader ratioA12/13,
  C.75 recalculation. Included as related generated compatibility maintenance. Source
  font/glyph/atlas unchanged. Original3unrelated files preserved/excluded.

## Actual verification

- Production compilation completed cleanly before runtime tests. Both targeted
  installers passed:7artchanges/19untouched, static layout bound with14roots retained.
- At reference1136x768aspect: VerifyMatchFlowParity(openings) BOTH forced starters,
  actual3/4mulligan/four-card center raycasts, extraCoin/draw/mana/replacement PASSED.
  VerifyMinionPlacement(-1) all isolated/cap/adjacency and both-side real left/middle/
  right drops PASSED. VerifyNativeCards nativevalues/art/curvednames/concealment,
  real mulligan/hover/ghost/collection/manualreveal PASSED.
- On resume BEFORE these static layout/art changes: fresh ObserveMatchParity(2)
  PASSED2/2,44humanactions, realPlayAgain andmenuCleanupTrue. Last interrupted smoke
  had merely said Playmode required after prior stop; no gameplay fault inferred.
  No fresh fullmatch after static layout; targeted affectedUI tests above passed.
- Original feedback baseline ba0f8cf had all11feedback scenarios,58assetchecks,
  SharedTargeting3, CardDragInput, Core11 andLifecycle passes; not all repeated now.
- Final activeHearthstoneTable clean/notdirty,14roots, PlaySTOPPED, auto-tickOFF,
  compilingfalse, Console0errors/0warnings after tests. Final comment-only code change
  does not alter logic. No build/physicalspeaker/profile/fullvisualparity approval.

## Still visibly incomplete — do NOT claim screenshot matched

The source green shader colors/intensity/eligibility were already correctly copied;
zeroATK minion unlit in reference matches rule. Existing simple silhouette/one-mask
additive shaders lack source flare/mote/time/kernel/compositor behavior. Material
name difference handGreen vsInPlay is NOT grounds for random recoloring (the four
currently used constants are identical). Source hand flareUscale.35 vsinplay.15 and
missing dependencies need Ultra study. Reference green is much richer than current.

Rarity/race/class/card detail metadata,15prototype identities, native fullhand/hover,
source summon/death, actual born/held attack timing, original freeze shells, power/
area sequences, hero intro/opening deal and full shaders/lighting remain incomplete.
Both heroes already serialize sway/breath0: do NOT falsely fix inactive defaults.
Screenshot's Warlock hero/history/late10mana board are reference appearance, not a
request to fabricate late-game state during first turns or silently change class.
Preserve approved source board/mana geometry while refining matching composition.

## Next concrete steps after resume/Ultra switch

1. Read AGENTS/HANDOFF/STATUS/source docs; inspect gitstatus and preserve unrelated
   files. Review outputs/Reference-card-layout.md and reference/after PNGs in chat.
2. Reproduce screenshot readiness states using real source assets. Recover source
   highlight material/flare/mote properties, geometry/blur/compositor behavior; only
   disclosed Ubuntu compatibility code allowed. No invented replacement art/motion.
3. Show controlled idle comparisons and normal first-two-player-turn captures, then
   source opening/mulligan/draw/play sequences one action at a time. Source Grizzly
   special study can show a birth pose until allowed to settle; never call its staged
   pose a normal gameplay flaw. Input/clock uses unscaled time even iftimeScale0;
   fixtures used3600s locally only, production remains75s. Stop/discard fixtures.
4. Main commits/pushes with same-commit HANDOFF overwrite, verify remote hash andLFS.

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
