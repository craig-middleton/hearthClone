# HearthClone compared with current live Hearthstone

Prepared 29 November 2026. Craig selected the **current live game**, rather than
Classic, an old snapshot, or the prototype's previous custom balance, as the
comparison target. The main comparison is ordinary constructed play and the
present Mage/Warrior experience. Whole-client omissions are also recorded, without
pretending that every mode is already part of this local prototype.

## Reading this checkpoint correctly

There are two distinct states in this report:

- **Committed baseline `bbcdf39`:** recovered native board/interface, Fireball and
  Frostbolt source effects, turn rope, resource-lifetime fixes, independent combat
  snapshots and the newly recovered original minion attack movement/launch audio.
  The prototype card balance, fixed opening arrangement, append-only placement
  and older AI/turn-flow behavior still existed at that checkpoint.
- **This checkpoint:** targeted card/effect corrections, chosen placement,
  randomized starting player with corrected regular-deck/Coin composition, AI
  decisions and presentation/turn timing were implemented after Craig's detailed
  report. The verification section records the actual results. Use git log -1
  for the containing checkpoint; this document does not embed its own final hash.

This is a fresh inspection of the actual relevant implementation, serialized live
card-pool references, saved preview images and recovered source evidence. It does
not claim that every historical tool, asset, shader kernel or live-game interaction
was re-audited. Older roadmap entries were treated as history, not requirements or
proof that an item remains broken.

## Live reference and original-source limits

The reference date is **29 November 2026**, in the live 37.0.2-era game. Blizzard's
37.2 announcement is an advance notice for **1 December**; its upcoming Season 15
and 2v2 Brawl must not be described as already-live features on this audit date.
See the [official 37.2 announcement](https://hearthstone.blizzard.com/en-us/news/24316976/an-early-look-at-patch-372-battlegrounds-season-15-2v2-tavern-brawl-and-more).

The laptop's original Card Database was extracted on 14 October 2026. It is primary
original game data, useful for IDs/tags/text and source discovery, but not proof of
later live balance or Standard legality. Current official card-library text and,
where necessary, official card renders were checked as separate evidence. A base
CardID does not by itself identify a current Core/Legacy print, format eligibility,
collectibility, or the correct tutorial/token/cosmetic version.

**Fixes may use only Craig's original assets already on the laptop.** Web pages and
official renders are comparison evidence; they are not a new in-game asset source.
No remotely obtained reference image may be imported into the game to fill a gap.
Missing artwork, animation, sound, mesh, shader or dependency must remain explicitly
missing until its original laptop source is found. Do not invent or substitute
artwork, motion, indicators or generic effects and label them recovered originals.
Custom integration and disclosed Ubuntu compatibility rendering remain permitted.

## What is already established

- A playable local match against AI, with data-driven cards, costs, mana, drawing,
  mulligan, combat, hero health/armor, basic powers, wins/draws and restart.
- Recovered Orgrimmar world geometry and source scenery, rather than a full-board
  image overlay; approved native mana recess, deck pockets and hand/card typography.
- Source minion models, readiness silhouettes, targeting geometry, End Turn model,
  rope rig/curves/particles/audio, interactive corners and hero-death presentation.
- Native card-face layers and source fonts; baked curved names and data-bound
  cost/stat/rich-description labels. Forty-seven card assets have rendering support,
  but the **playable pool is only 26**, not forty-seven current collectible cards.
- Original ordinary card-draw paths and Fireball/Frostbolt source effects, with
  explicit rendering/sequence compatibility limits.
- At `bbcdf39`, source minion attack preparation/travel/finish and layout-return
  motion plus launch audio. This did not also recover world-impact particles,
  original damage splats, card-specific voices or all combat shake/material behavior.
- Ten recovered match music tracks, chosen per new match, and existing menu music.

These are foundations to preserve. Rebuilding the board or replacing approved
typography would discard established work without addressing the largest remaining
differences.

## All 26 playable cards: baseline and working corrections

The table was derived from `HearthstoneTable.unity`'s actual `cardPool` GUIDs,
`git show bbcdf39:<asset>` and the working card/effect assets. It does not substitute
similarly named historical TestScene assets. Costs below are mana; minion numbers
are Attack/Health. A dash in the ID column means no canonical collectible identity
has been established, not that an original card should be guessed from the artwork.

| Playable name | Baseline `bbcdf39` | Current working state | Source identity / remaining qualification |
|---|---|---|---|
| Boulderfist | 5, 4/4 | Unchanged | Unmapped near-name; not automatically Boulderfist Ogre |
| Fireball | 4; deal 3 | 4; deal 6 | CS2_029; current official text confirmed |
| Goblin | 2, 2/2 | Unchanged | Unmapped prototype; Goblin Blastmage artwork is not identity proof |
| River Crocodile | 3, 2/3 | Unchanged | Unmapped near-name; not automatically River Crocolisk |
| Wisp | 2, 1/1 | 0, 1/1 | CS2_231; current official numeric render checked by root |
| Watchman | 2, 3/1 | Unchanged | Unmapped prototype |
| Ancient Colossus | 7, 7/7 | Unchanged | Unmapped prototype |
| Arcane Bolt | 3; deal 3 | 1; deal 2, Manathirst (8): 3 instead | RLK_843; current official text and original record |
| Bear | 4, 3/6 | Unchanged | Unmapped prototype, shares art with Grizzly |
| Charging Rhino | 6, 5/5 Charge | Unchanged | Unmapped prototype |
| Mage Pupil | 4; gain 1 temporary Mana | Unchanged | Unmapped prototype; not a justified current collectible match |
| Murloc | 1, 1/1 | Unchanged | Unmapped prototype; token names do not establish a collectible identity |
| Shieldbearer | 3, 1/5 Taunt | 1, 0/4 Taunt | EX1_405; current official numeric render checked by root |
| Stone Guardian | 6, 4/8 | Unchanged | Unmapped prototype, shares art with Shielded Guardian |
| Warhorse | 3, 3/3 | Unchanged | Unmapped prototype, shares art with Stormwind Rider |
| Frostbolt | 2; deal 1, Freeze minion targets only | 2; deal 3 and Freeze the character | CS2_024; current official text; hero Freeze state added |
| Blizzard | 4; Freeze enemy minions, no damage | 6; deal 2 to enemy minions and Freeze them | CS2_028; current official text/table |
| Verdant Growth | 3; give a minion +3/+3 | Unchanged | Unmapped prototype |
| Rebirth's Touch | 3; restore 6 to a friendly character | Unchanged | Unmapped prototype |
| Ironfur Grizzly | 3, 3/3 Taunt | Numbers unchanged; stable source ID recorded | CS2_125; original collectible record; no blanket current-print certification |
| Shielded Guardian | 4, 3/5 Taunt | Unchanged | Unmapped prototype |
| Wolf Rider | 3, 3/1 Charge | Numbers/name artwork unchanged; stable source ID recorded | CS2_124, canonical name Wolfrider |
| Stormwind Rider | 5, 5/2 Charge | Unchanged | Unmapped near-name; several possible replacements, none selected |
| Flamestrike | 7; deal 4 to enemy minions | 7; deal 5 to enemy minions | CS2_032; current official text/table, not historical VANILLA damage |
| Arcane Explosion | 2; deal 1 to enemy minions | Numbers unchanged; stable source ID recorded | CS2_025; normal collectible original record, not tutorial variant |
| Cone of Cold | 4; deal 1 and Freeze target/adjacent minions | 3; same damage/adjacency/Freeze | EX1_275; current official cost render checked by root |

The Coin is an additional generated opening card, not one of these 26 deck-pool
entries. Its existing one-temporary-Mana behavior remains; working opening changes
grant it to the second player after mulligan instead of counting it as a regular
deck card.

Eleven playable entries now have established source IDs. Fifteen remain unmapped:
three ambiguous near-names and twelve other prototypes. A complete current-card
import still needs class, rarity, print/version, set, collectibility, tribes,
keywords and legality data, not just a `sourceCardId` string. Do not rename/rebalance
the remaining prototypes into guessed originals based on their portrait filenames.

The earlier unresolved numeric gates in `Current-card-parity-source.md` were later
resolved by root's current official OG-card render checks:
[Wisp](https://hearthstone.blizzard.com/en-us/cards/179-wisp/) 0/1/1,
[Shieldbearer](https://hearthstone.blizzard.com/en-us/cards/866-shieldbearer/)
1/0/4 Taunt and [Cone](https://hearthstone.blizzard.com/en-us/cards/430-cone-of-cold/)
cost 3. The Shieldbearer render also shows Draenei; correcting its numbers does not
implement that current tribe metadata/rendering. Root enabled the targeted installer gates
and applied them to the actual playable assets. This is asset/evidence status;
runtime verification remains separate below. Remote renders were retained only as
external work/reference evidence, never imported as game artwork.

For the underlying original snapshot, official links, targeted installer and effect
separation, see [Current-card-parity-source.md](Current-card-parity-source.md).
Fireball and Arcane Bolt no longer share one globally changed damage asset.
Manathirst uses the caster's MaxMana, not remaining mana or temporary Coin mana;
AI/presentation read caster-aware damage through the shared damage helper.

## Opening, rules and turn flow

| Area | Committed baseline | Working correction / remaining difference |
|---|---|---|
| Starting player | Player One always first | Random default; deterministic PlayerOne/PlayerTwo test overrides. Randomness chooses among the existing two fixed heroes, not arbitrary hero/class selection. |
| Regular decks | Player One 30, Player Two 29 plus Coin | Both regular decks 30; Coin is additional. This intentionally supersedes the previous prototype policy after Craig selected current parity. |
| Mulligan | Fixed 3/4 roles; Coin already in Player Two hand before mulligan | Opening hand size follows chosen first/second role; Coin granted after mulligan to the second player. Original replacement batching/instance identity is retained. |
| First-turn draw/mana | Normal turn-one draw on the fixed starter | Starter-aware turn initialization/draw; if AI starts, it must play its first turn, not wait for human End Turn. |
| Minion positions | Every summon appended | Optional validated rules index and actual drop-X insertion. Existing AI/default callers still append. No invented placement indicator or animation is added. |
| AI turn end | Synchronous AI rules returned control before its queued presentation finished | Pending completion retains the AI's turn through accepted battle/AoE presentation, then starts the human turn and clock. |
| AoE input gate | Area stage did not contribute to ActionEffectsBusy | Area IsBusy/Completed now joins the shared presentation gate. Accepted AoE must finish before another action or turn advance. |
| Human time | Local clock could start while AI action effects were still playing | Root observed about 5.75 seconds consumed before control in a baseline fixture. Working handoff starts the fresh clock after AI completion; its completion tick must not charge the preceding AI frame to the human. |
| Spell damage | Several prototype amounts and no Manathirst | Targeted current corrections listed above; no universal card interpreter or whole live-card coverage. |
| Freeze | Minion owner-end logic, no hero Freeze field | Working hero Freeze lifecycle supports Frostbolt character targets. Hero weapon/attack systems are still absent, so this is not a complete hero-combat implementation. |

Root also reproduced a baseline AoE timing fault: an actual visible area stage was
active while ActionEffectsBusy was false, and immediate End Turn advanced the turn.
This is an observed behavioral defect, not a judgment based only on reading a
function name. The working change addresses that shared timing boundary.

Existing supported limits include the ten-card hand with burn, seven-minion board,
mana growth/cap, fatigue, one supported minion attack phase, Taunt, Charge, Freeze,
armor-before-health and basic target ownership checks. Preserve those boundaries
while changing presentation. They are not proof of every modern exceptional card
or server rule: deck-size/mana/hand modifications, extra attacks, triggered ordering
and other card-defined exceptions require additional systems.

The rope uses a configurable local 75-second turn and final 20-second display.
Opening/AFK/card-modified/server timeout policy, networking latency and original
server scheduling are not recovered by the local timer. A source rope skin and
sound do not establish full live timeout parity.

## AI decisions and pacing

The AI is local heuristic code, not a recreation of live PvP or all practice-AI
behavior. The baseline played affordable cards greedily, used first matching
targets for several effects and calculated some lethal decisions too early.
Working changes include:

- Prefer affordable immediate lethal direct damage before another low-value play.
- Account for hero armor in lethal damage/attack totals and use caster-aware
  Manathirst damage.
- Recompute board lethal after individual attacks, including after clearing the
  last Taunt, rather than locking one initial estimate for the whole attack phase.
- Score actual Cone adjacency candidates; avoid damaging an arbitrary friendly
  minion merely because the target category is AnyMinion.
- Choose a useful healing target and skip ineffective healing when appropriate.
- Avoid empty area casts and ineffective repeated Freeze; preserve temporary mana
  unless it enables an actual play or power.
- Stop rules actions after lethal and retain corpse sweeps/target validity checks.

These remain heuristics. There is no general search/planning opponent, deck
archetype knowledge, hidden-information model, complete card-combo evaluation,
competitive matchmaking or online human opponent. The working AI still resolves a
batch of rules synchronously and queues its presentation; delaying its end-of-turn
handoff is not the same as implementing the live client's complete event scheduler.

Draw presentation deliberately owns only its drawn card rather than locking every
other action for the full flight. Combat/AoE gate other actions. Exact live input
buffering, animation overlap and server pacing are separate future comparisons.
Background Editor throttling encountered by test fixtures is not a measured
standalone-game performance result.

## Placement, targeting, inspection and interaction

### Placement

The new rules parameter defaults to append, validates before mana/hand/effects/events
change, and uses Insert for a chosen minion slot. The UI derives that slot from
actual living model/view screen positions. It does not count retained dead views,
pending-destroy children or unrelated hierarchy objects. Both players' list/screen
order and left/between/right drops need actual verification. Chosen ordering must
feed existing adjacency effects such as Cone, not merely change draw order.

There is still no original insertion preview/reflow/summon sequence. An arbitrary
arrow, gap tween, shimmer or new sprite would violate the current asset rule.

### Targeting

The existing native ribbon is shown by the Fireblast power selection path. Selected
minion combat and targeted hand-card drops do not yet share that native aiming
presentation. Combat is select-attacker then click-target; targeted spells resolve
by dropping the entire card on a character. There is no general second-step
targeting flow for a minion with a chosen-target battlecry.

Right-click/Escape cancellation, accepted pointer ownership, invalid targets and
expired input protections are established work to preserve. A native strip texture
and cursor mesh alone do not recover the original source state machine, target
eligibility feedback, hover states, sounds and spell/attack interaction timing.

### Inspection and hover

The hand has an interactive fan, enlarged hover, neighbor separation and exit
hysteresis. Its layout/hover curves are custom code; original provenance is not
established merely because the card face uses original meshes/fonts.

The inspected implementation has no general board-minion inspection card, power
description tooltip, keyword explanation, enchantment list, action-history hover
or collection-card detail view. Only hand-card and End Turn pointer-enter behavior
is present. This is a frequent player-visible gap: a board minion's portrait and
stats do not provide its full identity or readable effects when inspecting it.

## Graphics, animation, effects and audio

### Preserve established board/card work

The native world board, mana socket, decks, card fonts and geometry are not
throwaway placeholders. The approved width/framing adaptations and Ubuntu
compatibility choices are documented. Do not reintroduce full-board image plates
or rerun broad historical installers over the approved scene.

Actual playable artwork bindings were resolved. None points to the historical
generated JPEG still stored elsewhere in the repository. Several prototypes do
share original portraits: Bear/Grizzly, Stone Guardian/Shielded Guardian and
Warhorse/Stormwind Rider. That is an identity/content gap, not evidence that the
currently bound portraits were newly generated.

### Remaining broad presentation gaps

| System | What exists | What is not yet source-complete |
|---|---|---|
| Card faces | Source geometry/fonts, individual original artwork, baked curved names, live text | Full original shader response/light/gloss, every class/rarity/tribe/print treatment, golden/diamond/signature presentations and exact raster/material parity |
| Deck draw | Original ordinary draw/reveal paths, concealment and cleanup | Full opening deal/hero introductions, generated-card/burn/overdraw presentation and every manual/opponent override |
| Hand play | Drag ghost and successful rules resolution | Original lift/commit/discard, spell-card release and targeted battlecry state flow |
| Minion summon/death | Source resting actors; isolated Grizzly studies; rules sweep | General original summon/death/shield/VO sequences across playable cards; source studies are not universal playable integration |
| Attack | Source preparation, .12-second travel, bounds contact, finish/layout return and launch audio | World impact tiers, original damage splats, crowd/card-specific VO, original shake/compositor and all combat animation variants |
| Powers | Source ready/spent/restore button model curves | Fireblast/Armor Up action sequences still use generic projectile/burst presentation |
| Direct spells | Original Fireball/Frostbolt source effects | Other spell sequences and source kernels; exact lighting/bloom/noise/distortion/composition remain partial |
| Area spells | Isolated functional stages, held lethal views, supplied original particle textures | Synthetic title, Nova/FrostFan/burst paths and generic school audio are still fallback presentation, not original Flamestrike/Blizzard/Explosion/Cone sequences |
| Damage feedback | Working health/stats updates and generic floating labels/bursts | Separate original DamageSplatSpell geometry/text/timing, armor/heal/critical variants and proper source reactions |
| Hero idle/reaction | Functional portrait and damage feedback | FaceView sine-based breathing/sway and triangular red flash are custom motion; replace only after finding original source behavior |
| Board | Native Orgrimmar and recovered corner interactions | Current live board selection/cosmetics and exact full render response are not certified |
| Audio | Recovered music, board/corner sounds, selected source spell/rope/death/launch audio | Per-card summon/attack/death/response VO, full UI selection/cancel/burn sequences, original mixer/ducking/spatial/compositor behavior |

Impact source evidence is in [Attack-impact-source-audit.md](Attack-impact-source-audit.md).
Small/medium/mega original prefabs are available; the referenced large visual tier
for the 6–7 range was not found in the searched exports. Its similarly named audio
SoundDef is not that visual prefab. Do not substitute another tier or invent a
particle burst and call the missing dependency recovered.

Card movement and idle/reaction code must not be called original merely because
original textures are attached to it. Conversely, compatibility shader code may
be necessary and authorised without a claim of bit-identical original GPU output.

### Observed saved previews versus unverified aesthetics

Saved preview images inspected for this comparison:

- `Native-cards-verified.png`: source board/hero/power/minion/card/deck composition.
- `Native-Cards-Refined-Hover.png`: enlarged hand card and board keyword/readiness
  presentation. It is an earlier fixture, not a new current-reference capture.
- `Native-mulligan-source-layout.png`: source Starting Hand wrapper, Keep labels,
  cards and Confirm composition are already present.
- `Native-menu-verified.png`: original box framing contains two custom labels,
  two blank menu bars and a custom saved-deck status.
- `Native-attack-return.png`: source attack pose is shown while generic damage
  numbers remain visible.

These prove what those frames show. They do not prove current live parity, exact
motion, all resolutions or a present gameplay defect. Some intentionally use manual
opponent reveal or unusual staged stats. Do not report those fixture choices as
information leaks or normal-game balance faults.

Exact lighting, brightness, bloom/gloss, relative sizes, shadow alignment, blur and
current-client composition still need calibrated same-resolution reference captures
and actual source investigation. No numerical pixel-match score or current-client
visual approval is claimed by this report.

## Deck building, frontend and whole-client scope

FrontEndController currently offers Play and Choose Deck, one saved deck in local
PlayerPrefs, eight-card collection pages and removable selected rows. DeckSelection
validates count thirty, pool membership and one uniform copy limit. It does not
implement current class/format/rarity/print legality or card-specific deck exceptions.

Missing constructed/frontend features include multiple named decks, hero/class
choice, class/set/mana/text filters, search, deck codes, recipes, collection details,
mana curve, owned-card counts, crafting/disenchanting, cosmetic variants, format
selection and robust current-data updates. No copied full-screen screenshot should
be used to impersonate functioning original screens.

The local match also lacks a general action-history panel, emotes, card/power
inspection, concession/settings flow, player identity/rank panels and a complete
win/defeat/reward journey. Basic restart/game-over handling is not that surrounding
client experience.

The rules representation covers minions/spells and a small set of effects. There
is no general weapon/durability/hero-attack system, general deathrattle/battlecry
trigger queue, auras, Secrets, Discover/choice screens, Silence, Divine Shield,
Windfury/Rush, lifesteal/poison/stealth/immune framework or full modern keyword/card
coverage. Some narrow effects can be written directly, but that does not supply a
general current Hearthstone rules engine. New classes/content cannot be certified
from matching a few Mage cards and two power buttons.

At whole-client level there is no Battle.net account/session, online human
multiplayer, matchmaking/reconnect/spectating/friends, ranked/casual progression,
collection economy, pack opening/shop, current Journal/rewards/profile, supported
Arena/Battlegrounds/Brawl clients or seasonal/cosmetic systems. Blizzard's
[37.0 notes](https://hearthstone.blizzard.com/en-us/news/24301454/370-patch-notes)
document the current expansion/Journal/rewards setting. These omissions are honest
scope differences, not a promise to build every commercial service in this pass.

## Recommended order and effort boundaries

1. Finish and verify the authorised working corrections: opening roles/Coin/decks,
   shared AoE/AI timing, targeted card rules, meaningful AI choices and actual minion
   placement. **High** is appropriate for routine integration and regression review.
2. Resolve the fifteen unmapped card identities and choose a coherent current
   Mage/Warrior/neutral subset using verified original metadata and available
   original art. Do not fill the pool with guessed identity replacements. Metadata
   and ordinary code are **High**; uncertain source reconstruction is **Ultra**.
3. Recover shared native targeting and board/power inspection, then original
   placement/hand-play/summon/death/damage-splat/power/area sequences. These affect
   most actions and give broader gains than repeated tiny typography changes.
   Source sequence/shader/dependency work requires **Ultra**.
4. Expand deck/class management and rules systems for that selected subset using
   original UI assets. Ordinary model/UI behavior is **High**; recovering missing
   original state-machine/material/animation behavior is **Ultra**.
5. Perform matched-resolution visual and audio QA and measure actual gameplay
   performance before making aesthetic or optimization claims. Preserve approved
   scene assets and typography throughout.

At a useful effort switch, explain the reason, stop dependent work and wait for
Craig to switch and say continue. The agent cannot inspect/change the actual UI
effort setting. Current user authorisation supersedes older prototype-balance notes;
this audit is not an invitation to invent assets or silently broaden the current
implementation into every whole-client feature listed above.

## Actual verification —29November2026

Unity6000.6.9f1 production compilation completed with compilationFailed=false.
The targeted installer saved the intended live cards and separate effect assets;
no scene, original artwork, font, model, animation or sound was rewritten.

| Check | Actual result and scope |
|---|---|
| VerifyCurrentCardParity | Passed: live costs/stats/IDs, separate effects, both owners' spell damage, hero/friendly-minion Freeze, enemy-board Blizzard, Manathirst at7/8/10maximum, spent/temporary mana, live native cost/description binding. |
| VerifyCoreRules / VerifyGameManagerLifecycle | Passed all11core groups and lifecycle checks. |
| VerifyAIParity | Passed7outcome groups: armored lethal priority, conditional damage, useful heal/Freeze/mana, Cone target and immediate lethal after removing Taunt. |
| VerifyMinionPlacement0/1/2 | Passed isolated atomicity/cap/adjacency and real left-pointer drops before/between/after living minions for both sides; held-dead views excluded. |
| VerifyMatchFlowParity all | Passed both forced3/4openings, separate Coin, starter draws/mana, four-card row raycasts/replacement,12random openings, real Flamestrike input/deadline lock, AI queue clock/handoff and AI-first opening. Random sample4human/8AI starts is reported, not a statistical fairness proof. |
| VerifyFrontEnd / VerifyStartingDecks | Passed actual collection/save/play/restart, restored prior preference and in-memory deck,30regular each+extraCoin,60/61distinctinstances, both starter roles across restart and copy limits. |
| VerifyTurnTimer | Passed manual expiry, aiming/ghost cancellation, currentFireball deadline lock, exactly-once handoff, pendingAI without humanclock and fresh restart. |
| VerifyNativeSpells | Passed actual current-damage Fireball and lethal Frostbolt, original geometry/audio bindings, source-tail/capture isolation and menu/new-match cleanup. |
| ObserveMatchParity(2) | Passed two ordinary UI-driven games through result/PlayAgain/result,44human actions, no injected health/mana/decks/deadline or altered timescale. AI won at turn19; human won at turn16. Both random seeded openings happened to be AI-first; focused tests separately cover human-first. Menu cleanup passed. |

The ordinary-match policy uses actual CardView pointer drag paths and EventSystem
raycasts, minion/power/End Turn button events, production75second turns and timeScale1.
It uses two disclosed random seeds and retains the normally dealt hands. It is an
automated UI smoke, not physical manual play or Blizzard AI. Accepted AI queues show
zero human clock while pending, followed by a fresh75seconds; the normal human draw
animation then uses part of that human turn. This does not certify every sequencing
rule or a general server-style action/trigger pipeline.

An initial four-card row fixture tested before Canvas Graphics registered for
raycasts; waiting one frame corrected the fixture. All four centers are reachable;
no production layout was changed for that false alarm. A capture requested during
the long smoke timed out before starting because Editor commands serialize; it did
not run or change the match. A later completed source=screen1280x720 normal mulligan
capture was inspected: Fireball reads6damage, Shieldbearer reads1mana0/4, four KEEP
cards are present. This verifies that frame, not aesthetic equivalence. The capture
and full smoke trace remain external chat work evidence, not in-game assets or a
requirement supplied by a GitHub clone.

Final Editor: HearthstoneTable active/loaded/not dirty with14roots, Play stopped,
auto-tick off, compiling=false, Console0errors/0warnings. No disposable fixture saved.
No standalone build, physical speaker listening, exact live-client visual approval
or exhaustive modern-rules certification is claimed. The substantial presentation,
content and rules gaps above remain open; passing these tests does not complete them.
