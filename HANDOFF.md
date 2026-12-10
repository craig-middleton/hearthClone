# HearthClone — rolling handoff

10 December 2026: High mulligan/Confirm visual review completed. This checkpoint
changes a verification tool, documentation and one screenshot ONLY. No runtime
code, scene, original art or material changed. Use git log -1 for this commit;
previous verified/pushed checkpoint c899788 (orphaned Confirm canvas hotfix).

## User instruction and effort boundary

Craig confirmed HIGH for the mulligan screen/Confirm check, reported a blue overlay,
and reiterated that the target is the real game's exact appearance using original
laptop assets. Asked “high or ultra?”; recommended ULTRA for next original material/
effect reconstruction. PAUSE for Craig to switch and say continue. Do not claim that
layer checks prove visual parity. Agent cannot inspect/change the setting.

## Findings and verification

- Fresh normal seeded four-card opening at actual 1136×768 inspected. Root input
  Image RGBA(0,0,0,0), no sprite; body/caption Graphic and renderer tints white.
  Exactly three UI Graphics: invisible input, source128-vertex body,28-vertex text.
  All four original world Renderers are off (including glow/echo/disabled body).
- Temporarily disabling body removes ALL blue, leaving caption. Restored in Play;
  no saved change. Blue comes from original Button_Floaty2 texture; no separate
  blue overlay found. This DOES NOT prove correct colour-space/shading/composition.
- Existing VerifyNativeMulliganConfirm passed before changes. Expanded verifier
  passed both starters at actual1136×768: original pose/scale/mesh/font, transparent
  background/source paint/no extra Graphics or world renderers, real centre
  card+Confirm raycasts, original hover/restore, keep-all and one-card replacement,
  X/replace/keep/glow isolation, rejected instance removed, menu/deck/restart cleanup.
  Global exact-name baking-canvas guard now checks the independent editor transient
  previously missed. No orphan found. Tool compiled through Pipeline; no production
  code recompile required. No full match/build/audio listening/performance check.
- Tracked Docs/Previews/Mulligan-confirm-review.png is actual1136×768 normal opening,
  not a screenshot resize from16:9. Chat outputs/Mulligan-body-isolation.png is local
  untracked evidence. First wider-aspect capture is not the tracked reference.
- Final Editor saved HearthstoneTable clean,14roots; Play STOPPED, auto-tick OFF,
  temporary aspect removed, previous GameView restored. Console0errors/0warnings,
  no clearing/filtering. Session began in clean Edit; no user's match was displaced.

## Next work, after Ultra switch

Read Docs/Recovery/Mulligan-confirm-visual-review.md. Control remains pale/flat and
covers hero in current composition; source pose is proven, visual approval is not.
Inspect full source material/UV/render state and enabled/birth setup, measure
colour-space/projection differences, fix demonstrated mismatches using original
assets/dependencies. Do not arbitrarily recolour/reposition or invent effects.
Canonical source: Original-mulligan-confirm-source.md, Mulligan-confirm-assets-source.md,
Mulligan-confirm-shader-source/, Art/NativeMulliganConfirm/SourceConfiguration.json.
Runtime NativeMulliganConfirmPresentation projects body and glyphs into overlay;
NativeDamageSplatGraphic is shared with damage text. Tools/InstallNativeMulliganConfirm
uses try/finally around glyph stage (c899788); CleanupMulliganConfirmPreview narrowly
repairs older orphan. Do not execute original behaviour or SampleAnimation mixed clips.

## Prior installed checkpoint and limits

0e6278b restored ordinary MulliganButton source128-vertex geometry, original font,
source pose/scale/hover/collider;47baseline titlePNGs now fit uniformly without
clipping, no art/data/mesh substitutions. See Confirm-and-title-integration.md and
Card-title-fit-manifest.json. TMP/UI projection are compatibility, not exact original
shader/rasterization. Birth fade/echo/particles remain absent.
b207869 restored source keep-all exit (.5s position/.25s rotation-scale,outExpo,
scaled time), no early Coin/draw/AI/clock/input; cancellation/identity tests recorded.
GameView4K flood was fixed by safeFullHD; don't restore4Kindex6 or suppress warnings.
Original green-highlight source shader math/geometry installed37315f7; preserve it.

Full initial deal/Coin/board sequence NOT installed. Physical Coin starts BEFORE
Confirm; do not append a guessed postconfirm drop. Postconfirm Birth continues rig.
Exact Coin-card Summon binding still unproven. See Original-Coin-opening-sequence.md,
Coin-opening-assets-source.md/.json and Coin-opening-source/. Broader lighting,
history, sourcehand geometry and15prototype card identities remain unresolved.
User scope: first TWO PLAYER turns incl opponent turns, original laptop assets only.
Late10mana supplied screenshot is appearance/layout/glow reference, not opening state.
Preserve board, mana recess, source portraits, FOV34.870445/heightmatch/rows.

## Workspace and commit discipline

Project /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
Unity6000.6.9f1; original sources are external laptop install/Desktop/recovery, not
all available from GitHub. Tools/editor_api.py reads ignored credentials privately;
never print tokens. Session network granted for loopback10December. Serialize Unity
commands, await running scripts; don't edit Assets during runtime tests. Hub only
if Editor needs opening. Never save test fixtures or execute original client logic.
Main commits authorized; stage intended files only; overwrite THIS handoff in same
commit. Verify push before claiming success. No follow-up just to embed own hash.

## Unrelated/unowned files — preserve and exclude

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png
