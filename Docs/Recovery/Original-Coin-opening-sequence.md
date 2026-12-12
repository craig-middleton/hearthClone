# Original Coin opening sequence: source audit

3 December2026. Focused safe metadata/IL investigation following b207869 kept-card
phase. No original client assembly was loaded or invoked, no original actor played,
and no Unity API/production code/assets were changed. Reproducible new tool:
Tools/PrepareOriginalCoinOpeningEvidence.py. Exact original DLL/prefab hashes,
focused IL, method filters and board-bone transform chains are recorded in
Coin-opening-source/Source.json. Source input is the Interface-native-source export;
other recovery exports have different GUID aliases and must be resolved within their
own source root rather than mixing aliases.

## There are two actors and two different times

The physical 3D Coin is not the Coin hand card. MulliganManager.coinPrefab resolves
Interface GUID1fa875dfdeffe6345b4446ce47a3bfc3 to Coin.prefab. It owns CoinEffect,
CoinSpawn, coin/drop/glow geometry, particles, Animation and PlayMaker events.
The eventual hand Coin is a Card with its own actor Summon spell and completion
callback. CoinDrop clips alone do not constitute that card's materialisation.

HandleGameStart IL00c8–00e0 instantiates the physical Coin and sets it INACTIVE.
11 December correction: the earlier query accidentally targeted BeginMulligan,
which ends0049 and contains no creation code. The focused evidence and manifest
now target the actual method; see Opening-deal-source.md for the full initial deal.
DealStartingCards activates it before choice/Confirm, in this order:

1. Base-card deal loop launches source movement, then waits1.1seconds (IL069b–06b6).
2. Await GameEntity.DoActionsAfterDealingBaseMulliganCards and DoActionsBeforeCoinFlip.
3. If physical Coin exists, find MulliganCoinPosition and copy its WORLD position
   and localEulerAngles to Coin; set active; call CoinEffect.DoAnim(firstPlayer).
   This is IL0713–0780. Play FX_MulliganCoin03_CoinFlip sound; create result text.
4. Wait2seconds (IL07cf–07e9), then await DoActionsAfterCoinFlip.
5. If friendly SECOND, deal its bonus fourth regular card. If first, release the
   opposing bonus-card DoNotSort and update opposite hand instead.
6. Await DoActionsAfterDealingBonusCard, wait1.75seconds, then spreading/remaining
   source UI setup. Selection colliders and m_waitingForUserInput become enabled
   substantially later in this same coroutine (IL10ff–11bf excerpt).

Thus playing the whole six-key-second CoinDrop movie AFTER Confirm is incorrectly
ordered. Post-confirm Birth is a continuation on the already active/settled Coin.
The source call sites, not an exported clip's unreliable StopTime, define staging.

## CoinEffect dispatch

The original CoinEffect.DoAnim(bool) selects names from constructor defaults:

| Branch | Coin body clip | Glow clip |
|---|---|---|
| firstPlayer=true | MulliganCoinDrop2_Edit | MulliganCoinDrop2Glow_Edit |
| firstPlayer=false (friendly second) | MulliganCoinDropGo2Card | MulliganCoinDrop1Glow_Edit |

Both also use CoinSpawn1_edit on CoinSpawn. DoAnim activates all three objects,
Stop/Play each selected Animation by name. It does not mean the body clip is the
Coin CARD's Summon spell. Original prefab exports carry mixed event/material curves;
never call AnimationClip.SampleAnimation on them. A compatibility actor must safely
bake/evaluate supported source channels and decode events/particles/audio explicitly.

## End-of-mulligan conditional handling

ShouldHandleCoinCard returns IsMulliganPhase && GameEntityOption.HANDLE_COIN (8).
EndMulligan first updates hand layouts and splits board surface; it then starts
EndMulliganWithTiming. That coroutine awaits HandleCoinCard when enabled.

Friendly FIRST: destroy physical Coin; if m_coinCardIndex>=0, clear DoNotSort on the
opponent Coin card and update opposing hand; no friendly Summon or second-player
.5/.1/1-second waits occur.

Friendly SECOND: if physical Coin exists AND activeSelf, wait.5seconds, send Birth
to coinObject.GetComponentInChildren<PlayMakerFSM>(), wait.1seconds. The remainder
also executes if that physical actor was missing/inactive. Source may issue the
one-time Innkeeper tutorial quote, then GetCoinCardFromFriendlyHand returns the
LAST existing friendly zone card (not a new generated card). If non-null, copy the
MulliganCoinCardSpawnPosition bone's world position/localScale (NOT rotation) and
activate that card actor's SpellType2 with CoinCardSummonFinishedCallback. Regardless
of card presence, wait1second. All WaitForSeconds here are scaled time.

The Summon-finished callback separately refreshes actor/components, clears
DoNotSort, destroys physical Coin, sets transitionStyle VERY_SLOW2 and calls
friendlyZone.UpdateLayout(null,true). Existing original ZoneHand evidence gives
VERY_SLOW as1second in/out cubic; this callback is the hand-reflow trigger, not the
fixed1second wait itself. Do not replace actual spell completion with an arbitrary
assumed timer.

After this optional Coin coroutine, source restores colliders/idle, enables DragPlane,
raises board lights and fades powers, then begins its1.5second board-start wait.
A universal1.5second delay from Confirm would misplace this second-player stage.

## Exact desktop bones

BoardStandardGame/Bones parents are identity transforms in this export:

- Physical Coin: MulliganCoinPosition world(-3.4434102,.18274975,-4.9946103),
  rotationidentity, localScale1. Prefab root position is overwritten at runtime.
- Coin CARD: MulliganCoinCardSpawnPosition world(-5.152034,7.417501,-6.066995),
  localScale(1.1,1.1,1.1); method does not copy rotation.

Current overlay board/card UI remains a projection adapter. Blindly dropping these
world points into overlay-space values would not restore original actor placement.

## Next safe integration boundary / missing dependencies

Restore physical Coin actor's initial pre-Confirm flip stage, its exact source
clip/material/particle/audio dependencies and Birth continuation before layering
in its post-confirm hand-card spawn. Avoid pretending a generic deck draw is Coin
summon. Actor spawn must occur before Confirm, and ordinary hand/deck rules must
retain their accepted CardInstance identities and later first-turn draw ordering.

The standard Card_Hand_Ability actor references Card_Hand_Ability_SpellTable, whose
m_Type2 points to Card_Hand_Ability_SummonIn.prefab (Interface GUID
58d7bdf9c104f4c1fb04bd97e3435ebc). This is a candidate dependency only: the exact
Coin CardDef→actor/skin/override binding is not established by this read. Generic
SummonIn contains echo/condensation and its own spell lifecycle; do not silently
substitute it until the Coin's active actor binding is proven. Physical Coin Birth
uses its own Coin2Card clip/particles/audio, also distinct from the card Summon.

This audit does not certify original shader parity, emit source dependencies into
Assets, or install a completed Coin sequence. Source material programs and lifecycle
must be restored rather than replaced with invented glow or timing.
