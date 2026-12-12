# Original opening-card deal: exact channels and flow

11 December2026. Original installed DLL SHA2562408c5ea… read with our own Cecil
metadata inspector; no original code executed, original behaviour imported, mixed
clip sampled, Unity API used, or scene changed by this audit. Reproduce the five
focused queries and hashes with Tools/PrepareOpeningDealEvidence.py. Full source
methods live in Opening-deal-source/; each instruction retains its original offset.

## Correction to the older Coin audit

The physical Coin is created inactive by **MulliganManager.HandleGameStart** at
00c8–00e0, not BeginMulligan. BeginMulligan ends0049 and schedules
ContinueMulliganWhenBoardLoads. The older Coin-initial-creation focused query
mistakenly targeted BeginMulligan and therefore retained no creation instructions.
Its asset binding and later DealStartingCards staging remain independently proven.

## Initial poses and actual path

Card.Process_OldActorIsNull_ZoneIsHand_IsBeginPhase00d1–00ea sends each ordinary
starting card to its side's ZoneDeck.SetCardToInDeckState. That method sets
localEuler **(275,270,0)**, current thickness-dependent top-of-deck world position,
uniform scale **.88**, and disables zone transitioning. Ordinary post-opening draw
rotation270 is a separate override and must not replace this275 initial pose.
Current constructed decks have27/26 remaining regular cards; both select the
original full-thickness friendly top **(-.666496,-.11390358,-5.9850144175)** already
preserved by NativeCardMotionMath. This is not a new invented spawn point.

DealStartingCards045c–05df uses a three-node Catmull–Rom path:
**[current card position, current position+(0,3.6,0), deal row cell]**. The middle
node has no-.3X offset; regular draws use a different path. Duration is source
static ANIMATION_TIME_DEAL_CARD **1.5s**; path ease33 is the installed
easeInSineOutExpo implementation, OutExpo for positive progress with start0.
Its endpoint residual1023/1024 is preserved; path application does not snap.

Scale moves from.88 to original desktop **(1.1,.28,1.1)** in1.5s. Rotation targets
Eulerzero in1.5s after **1.5/16=.09375s** for base cards or **1.5/8=.1875s** for
the bonus fourth card. Neither channel supplies an ease argument; original
iTween.Defaults.easeType16 is **OutExpo**. Transform channels snap to their exact
target at completion. All these source tweens and waits use scaled time.

## Two row layouts

Source StartingHandZone width10, centre(-7.740872,.0023448467,-4.451679), friendly
handY2.87161303, desktop heightoffset0, rowZ=zoneZ-.3 are already recovered.
Coin is excluded from the regular-card count. Friendly first initially uses
spacingW/(n+1), with first centre at left+spacing/2. This is **left-biased**, not a
centred narrow row. Friendly second usesW/n; its first three cards occupy the
first three final cells, leaving the fourth for the post-flip bonus deal.

Only friendly first spreads later: all three MoveTo calls start in the same loop
(reverse card iteration, no stagger), to the final cell midpointsW/n. Duration
**.9333333s**, easeenum5 **inOutCubic**, direct position interpolation. Source
card colliders/banner/Confirm creation begins after **.6s**, while spreading still
has.3333333s left. Separate selection readiness from animation completion.

## Nominal source timeline

Times below are relative to the start of DealStartingCards and include its initial
**1s** WaitForSeconds, then its external wait for introComplete. Hero intros,
mode hooks, GameState busy and asynchronous loading can extend these times. No
guessed delays stand in for those missing systems. Each WaitForSeconds also resumes
on a frame, so fixed sums are nominal lower timings rather than server timestamps.

| Age | Action |
| --- | --- |
|1|Base card0 launch|
|1.04|Card0 CardsOntoTable sound request|
|1.19|Base card1 launch|
|1.23|Card1 sound request|
|1.28|Base card2 launch|
|1.32|Card2 sound request|
|1.37|Base loop exits; begin1.1s wait|
|2.47|PhysicalCoin DoAnim(first branch), CoinFlip sound/result text; begin2s wait|
|4.47|Friendly second bonus fourth launch; first releases opposing bonus layout|
|4.51|Second fourth-card CardDealSingle sound request|
|6.22 first /6.26 second|After1.75s and busy/mode hooks, first starts spread|
|6.82 first /6.86 second|After.6s, card colliders/banner/button setup begins|
|7.1533333 first|First spread reaches final exact cell positions|

Root coordinator must gate real input until selection-ready, keep first-turn draw,
Coin grant, AI, powers and clock behind the later completion boundary, and cancel
all callbacks on menu/restart. Preserve existing CardInstance identity; showing or
hiding the bonus fourth card does not draw a new model card. Coin BODY and Coin
CARD remain distinct. Do not play the full CoinDrop after Confirm.

NativeMulliganOpeningDeal is a safe **pose/timing provider only**. It changes no
model, UI, camera or scene by itself. Root renderer integration and verification
must be documented separately; the presence of this provider does not certify an
installed, visually identical full original intro or Coin-card Summon.
