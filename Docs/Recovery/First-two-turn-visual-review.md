# First two player turns: visual review

3 December2026. HIGH review after37315f7 original glow integration. These are actual
1136x768 Game renders, the same aspect as Craig's568x384 reference. The normal
project game was driven through real UI drag/click paths, with unchanged75second
clock, random starter/dealt cards/decks, mana and AI. A repeatable random seed was
used; no hand/board/mana/health injection. This is project flow, not certification
that its remaining prototype cards form a legal live Hearthstone deck.

## Captured sequence

- Human was second: four-card mulligan, extra Coin and first draw.
- Initial AI turn played Wisp. First human turn: six cards,1mana; Shieldbearer
  dragged from hand, leaving0mana and an unlit0ATK/sick minion.
- Actual End Turn and AI queue: second enemy minion and damage to Shieldbearer.
- Second human turn:2mana, ready power glow; Coin played to3available/2maximum,
  then the project's Warhorse prototype to0mana. New minion unlit, power glow gone.

Snapshots, not an animation/video timing certification:

![Mulligan](../Previews/Opening-mulligan.png)
![First player turn](../Previews/Opening-first-player-turn.png)
![Second player turn](../Previews/Opening-second-player-turn.png)

## Visual findings and order of work

| Area | Observed comparison / implication | Next work |
|---|---|---|
| Readiness | Affordable Coin/Shieldbearer outlined; power unavailable at1mana, green at2, gone after spending.0ATK Shieldbearer and newly played minion unlit. | Preserve existing source glow/eligibility; no arbitrary brightening. |
| Placement | Board rows remain near the reference's two central rows. Hand is fanned below the friendly hero and clears the mana socket. | Keep approved framing/mesh/FOV; compare sparse and full hands separately. |
| Card names | Several names are visibly compressed/warped within the original curved banners, especially long names. | Check original font rasterization/UV/aspect mapping with a large hover card before changing type metrics. |
| Card identities | Warhorse and Stormwind Rider share the rider portrait; fifteen pool identities were already unresolved. | Resolve exact CardDef bindings or identify unsupported prototypes; never guess another original portrait. |
| Mulligan | Starting Hand banner/Keep/Confirm presentation still uses mixed adapters; overlapping large cards and current composition do not establish native opening parity. | Recover source opening/mulligan actor setup and sequence, one step at a time. |
| Motion | Still frames show settled states only. The source hero intro, deal/replace/draw/play staging is not established by this test. | ULTRA source sequence reconstruction next; no invented tweens. |
| History / richness | Reference has a populated left history rail and richer portrait/frame lighting. Project screenshots lack equivalent history presentation and full source lighting. | Recover original dependencies; preserve the approved board rather than painting overlays. |

Craig's reference is a late10mana Warlock board with7friendly/4enemy minions, so
its card count, health totals, class and available actions are not opening rules.
No matching claim based on making our opening copy those late-game values.

## Reproduction / verification limits

External chat fixture: work/ObserveOpening.cs, derived from existing
Tools/ObserveMatchParity.cs UI policy, with captures/trace in outputs/Opening-review.
It is NOT a tracked production script or required game dependency. Random/manual
state restored in finally; menu cleanup performed. Temporary reference GameView
selection restored, Play stopped and auto-tick disabled; no scene/assets saved by
fixture. Saved HearthstoneTable clean14roots. No production gameplay/layout change
was made during this review. Previous18GPU+native-hand passes remain prior evidence;
they were not repeated here. No full match/build/audio/profile/exact-parity claim.

Recorded trace:

```
mulligan: turn=1,owner=AI,P1[hp=30/30,armor=0,mana=0/0,deck=26,hand=4,board=0,fatigue=0],P2[hp=30/30,armor=0,mana=1/1,deck=27,hand=3,board=0,fatigue=0],battleBusy=False,area=0,clock=0.00,expired=False,over=False
player-turn-1-start: turn=2,owner=human,P1[hp=30/30,armor=0,mana=1/1,deck=25,hand=6,board=0,fatigue=0],P2[hp=30/30,armor=0,mana=1/1,deck=26,hand=3,board=1,fatigue=0],battleBusy=False,area=0,clock=68.00,expired=False,over=False
human drag played Shieldbearer
player-turn-1-action-1: turn=2,owner=human,P1[hp=30/30,armor=0,mana=0/1,deck=25,hand=5,board=1,fatigue=0],P2[hp=30/30,armor=0,mana=1/1,deck=26,hand=3,board=1,fatigue=0],battleBusy=False,area=0,clock=64.00,expired=False,over=False
opponent-queue: turn=3,owner=AI,P1[hp=30/30,armor=0,mana=0/1,deck=25,hand=5,board=1,fatigue=0],P2[hp=30/30,armor=0,mana=0/2,deck=25,hand=3,board=2,fatigue=0],battleBusy=True,area=0,clock=0.00,expired=False,over=False
player-turn-2-start: turn=4,owner=human,P1[hp=30/30,armor=0,mana=2/2,deck=24,hand=6,board=1,fatigue=0],P2[hp=30/30,armor=0,mana=0/2,deck=25,hand=3,board=2,fatigue=0],battleBusy=False,area=0,clock=68.00,expired=False,over=False
human drag played The Coin
player-turn-2-action-1: turn=4,owner=human,P1[hp=30/30,armor=0,mana=3/2,deck=24,hand=5,board=1,fatigue=0],P2[hp=30/30,armor=0,mana=0/2,deck=25,hand=3,board=2,fatigue=0],battleBusy=False,area=0,clock=60.00,expired=False,over=False
human drag played Warhorse
player-turn-2-action-2: turn=4,owner=human,P1[hp=30/30,armor=0,mana=0/2,deck=24,hand=4,board=2,fatigue=0],P2[hp=30/30,armor=0,mana=0/2,deck=25,hand=3,board=2,fatigue=0],battleBusy=False,area=0,clock=56.00,expired=False,over=False
```
