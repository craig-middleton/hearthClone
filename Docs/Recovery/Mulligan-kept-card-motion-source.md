# Original kept-card exit from mulligan

3 December2026. Read-only Mono.Cecil inspection of the installed original client.
No original assembly was loaded/invoked; no original actor/animation was executed.
Exact DLL hashes, focused IL, method filters and extraction-tool provenance are in
[Mulligan-transition-source/Source.json](Mulligan-transition-source/Source.json).
`Tools/PrepareOriginalMulliganTransition.py` reproduces this evidence using the
existing external recovery/card-animation-audit inspector and Unity's bundled Mono.
Source assets and existing production code were not changed by this investigation.

## Kept cards go through normal hand layout

This is distinct from the1.5second original deck-to-mulligan spline, and distinct
from replacement return-to-deck/redeal or Coin summon. Do not reuse those motions
for a kept card or invent an upward arc/stagger.

`MulliganManager.EndMulligan` destroys the Keep/Replace/X/banner/confirm presentation,
restores hero local positions, then at IL0225–0242 calls friendly
`ForceStandInUpdate`, `SetDoNotUpdateLayout(false)`, `Zone.UpdateLayout`. Opponent
layout follows at IL027b–028d. `Board.SplitSurface` is called at IL02aa–02af.
Then EndMulligan starts its timing coroutine at IL0306–0319.

`ZoneHand.UpdateLayout(Card,bool,int)` IL01d5–01ef sorts the existing card list using
`Zone.CardSortComparison`, then calls `FocusCard`. `CardSortComparison` orders by
Card.GetZonePosition, with Entity.GetZonePosition as tie-break. There is no new
shuffle or hand-card identity change in this presentation step.

For an ordinary stationary desktop friendly hand and NORMAL transition style0:

| Channel | Start / destination | Duration | Ease |
|---|---|---|---|
| Position | Current card world position to GetCardPosition(card) | .5seconds | enum16 easeOutExpo |
| Rotation | Current world Euler to GetCardRotation(card) | .25seconds | enum16 easeOutExpo |
| Scale | Current localScale to GetCardScale() | .25seconds | enum16 easeOutExpo |

`FocusCard` IL0201–0239 first preserves each current EulerX/Y while assigning
world EulerZ352.5. IL023e sets position duration.5, IL0263 sets rotate/scale.25,
IL026a chooses ease16. IL026e–028f consumes per-card transitionDelay and resets it0,
reads transitionStyle and resets it NORMAL0. The Card constructor does not assign
these fields, so ordinary fresh-card defaults are0. No kept-card-specific setter
was found in the normal MulliganManager flow. No index-based delay is added.

ScaleTo/RotateTo/MoveTo hash construction is at IL0618–076f. Position receives a
`position` value, not a `path`. All eligible cards launch from the same synchronous
loop; source scheduling may differ by normal frame granularity only. Rotation is
iTween's shortest-Euler-axis interpolation, not Quaternion.Slerp. At percentage1,
ordinary tweens snap exactly to target; interior normalized easeOutExpo is
`1-pow(2,-10*t)`, so its raw interior formula is .9990234375 at t1 before completion.

Other source branches must remain distinct: enemy position duration1.5;
hand-moving position duration.25; styleSLOW1 uses easeInExpo15 and matches all three
durations to the move duration; VERY_SLOW2 uses easeInOutCubic5 and1second; INSTANT3
sets transforms; FAST4 uses.35seconds. These are not the ordinary kept-card path.

## Clock and count-dependent targets

The tween hashes do not pass ignoretimescale. `iTween.RetrieveArgs` IL0485–048b
uses Defaults.useRealTime, whose static constructor IL0071–0072 explicitly sets
false. `UpdatePercentage` IL0023–0030 therefore accumulates Time.deltaTime. The
original exit is SCALED time. WaitForSeconds in the surrounding coroutine is also
scaled. A new adapter should not silently make this motion unscaled.

Targets are recomputed from sorted hand slots, with GetCardPosition/Rotation/Scale.
Desktop friendly target scale is(.62,.125,.62); the original source geometry is an
XZ card plane. GetCardRotation returns(0,CalcRotationY(...),352.5). The current
project's overlay hand fan is a retargeting boundary, not original world placement.
Projecting the same source endpoints through the native camera preserves depth;
simply swapping Euler labels or dropping sourceY does not reproduce the3D motion.

GetVisualCardCount includes all hand cards plus reserved slots. DoNotSort suppresses
an actor's animation, but does not remove its slot from this count. Thus a Coin
already present may reserve space even while its own summon is pending.
CalcCardCountAndScrunch subtracts TurnStartManager.GetNumCardsToDraw for the friendly
hand. A first-turn draw should not distort the kept-card exit destination; either
stage it after the exit or explicitly account for the pending-draw slot. Do not
assume the source fan count is always exactly the3/4 mulligan cards.

## Whole opening timing is separate

`EndMulliganWithTiming` first awaits HandleCoinCard if ShouldHandleCoinCard. For the
second player with visible Coin object, HandleCoinCard waits.5, sends Birth, waits.1,
activates the Coin card's Summon spell and waits1second. Coin callback later clears
DoNotSort, sets VERY_SLOW2 and updates hand layout. That Coin sequence is not this
kept-card exit.

After optional Coin handling, EndMulliganWithTiming restores colliders/idle, enables
DragPlane, raises board lights and fades powers, then starts
`WaitForBoardAnimToCompleteThenStartTurn` at IL01af–01c2. That coroutine waits1.5
seconds and clears MulliganBusy at IL001e–0044. For the first player/no-Coin case,
this is near the layout-start frame; with Coin it starts later. Therefore neither
"whole opening lasts.5seconds" nor "always wait1.5seconds from Confirm" follows
from this source. Board SplitSurface and native Coin lifecycle remain dependencies
for full opening-sequence parity.

## Integration scope

A focused keep-all exit can reuse the source .5/.25/ease/clock and card identities,
with explicitly disclosed endpoint projection into the existing hand fan. Partial
replacement, initial deal, Coin birth, sounds, original board split, draw scheduling
and full hand3D materials require their own source integration. This evidence does
not justify inventing a partial replacement flight or claiming full client parity.
