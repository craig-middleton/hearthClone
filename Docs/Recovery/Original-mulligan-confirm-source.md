# Original ordinary mulligan Confirm control

3 December2026. Focused read-only original metadata/serialized-data audit after Craig
reported that Confirm looked wrong and was misplaced. No Unity API or production
changes. `Tools/PrepareOriginalMulliganConfirmEvidence.py` records exact input hashes,
five focused IL queries, original hierarchy/text and FSM state data under
`Mulligan-confirm-source/Source.json`. The source root is Interface-native-source;
resolve its GUID aliases there, not across another export's aliases.

## Correct ordinary control

The old nested `MulliganManager/ConfirmButton` at localX1000 is not the ordinary
constructed-match control to restore. Manager's `WaitForBoardThenLoadButton` waits
for BoardLayout; when MULLIGAN_REQUIRES_CONFIRMATION option5 is enabled, it dynamically
loads `MulliganButton.prefab:f58c065fc711b604c891cefd1faf722a` and obtains NormalButton.
OnMulliganButtonLoaded sets localised GLOBAL_CONFIRM on both possible controls. In
ordinary non-choose-one mode it hides the embedded MulliganButton widget; that widget
is a separate control for choose-one/hero modes. Ordinary runtime uses NormalButton.
The current earlier adapter extracted artwork from the offscreen nested widget,
so it does not establish the correct ordinary control appearance/geometry.

## Runtime pose, not prefab placeholder

DealStartingCards MoveNext IL0dfb–0e6e assigns the loaded NormalButton world position:

- X = startingHandZone.transform.position.x
- Y = friendlySideHandZone.transform.position.y
- Z = myHeroCardActor.transform.position.z

It then assigns localEulerAngles(90,90,90). The embedded widget receives the SAME
world position at IL0e8c–0edb, but is not the ordinary visible control. Neither its
X1000 placeholder nor the loaded prefab's serialized position is the live position.

For the audited default desktop BoardStandardGame hierarchy, this evaluates to
**(-7.740872,2.87161303,-8.0540152)**:

- StartingHandZone worldX -7.740872.
- ZoneMgr worldY -.34758997 + Zone_Friendly_Hand localY3.219203 =2.87161303.
- ZoneMgr worldZ -4.5 + Zone_Friendly_Hero localZ -3.5540152 =-8.0540152.

ZoneHero.UpdateLayout changes only Y by Actor.ZoneHeroPositionOffset, preserving Z.
Custom modes/hero lobby overrides must be audited separately. The usual source hero
socket clips move the child socket presentation, not this normal root Z. The
loaded root scale **1.1471478** is retained; no runtime root-scale overwrite occurs
in these placement instructions. Its `Button_FloatyButton` child scale is
(1.2145845,1.2145833,1.2145845), plus its authored rotation. Preserve the full chain.

Project world geometry/text through the existing board camera, then convert to the
relevant overlay parent's coordinates. These world numbers are not screen pixels
or anchoredPosition. Source width2.17/card reference or the old170x85 rectangle is
not authority for button dimensions; use the actual source button mesh bounds.

## Text and input

NormalButton references the child Button_FloatyButton, its UberText and MouseOverBone.
Original root BoxCollider size is(1.9,.9,.28), before root scale. The existing UI
Button can remain the input adapter if its rectangle matches the projected control
and original art children remain non-raycastable.

Original UberText uses `Belwe_Outline.ttf` (source GUID0a1b1588a1eed1641a961c70d546e14a),
source width.81, height.47, FontSize40, CharacterSize5, ResizeToFittrue, minfont4,
outline2 black, centre/alignment values1. Its own child local position is
(.013739956,.12679097,-.014141757), uniform scale1.0554689 and authored rotation
approximately(0,-.7071068,.7071068,0). Raw initial text RGBA is(1,1,1,0): the birth
state makes it visible. Do not leave settled text invisible by copying raw alpha0.
GLOBAL_CONFIRM is localised; source English text is Confirm.

## Hover and birth/visibility

NormalButton.Awake caches Button_FloatyButton.localPosition (ordinary0). OnOver:
if MouseOverBone exists, copy its WORLD POSITION to the body; otherwise change body
localY to originalY + userOverYOffset(-.05). OnOut restores cached LOCAL position.
There is no tween in NormalButton itself. Do not invent a hover scale animation.

The actual MouseOverBone is a ROOT CHILD at localposition
(0,-1.299178e-08,-.108982965), quaternion(-.7071068,0,0,.7071068),
scale(.8717273,.8717271,.8717271). **Only its position is copied**, not rotation or
scale. These are not UberText's local coordinates; the source JSON separates them.

After row setup, manager registers RELEASED UI event2 and starts a coroutine that
yields one frame, then sends `Birth` to NormalButton.m_button's PlayMakerFSM. Source
Birth branches Enabled/Disabled. The enabled/disabled settled states choose their
respective GameObjectContainer/Disabled geometry and expose text after source fade.
Full action arrays/parameters are preserved in JSON; they were not executed here.
Initial state hides both geometry containers and makes source material colours
transparent. Source2D projection must choose a settled state deliberately rather
than treating that inactive template as its ready visual.

The Confirm collider is enabled after initial tutorial/notification handling at
DealStartingCards IL118c–11a5. On release, accepted decision-making input disables
both applicable controls and begins replacement processing. Existing HearthClone
controller owns confirmation/rules; recovered presentation must not add another
listener that survives restarts or change per-copy mulligan selection semantics.

## Limits

This proves the ordinary prefab, runtime pose, wrapper scales, text anchor, hover
position and control branch. It does not restore original shaders, particles,
AllyInHandScryLines clip/fades/audio, native input system or choose-one widget modes.
Safe Ubuntu integration should preserve original geometry/paint and source values,
with explicitly disclosed UI projection and shader/state adapters. No arbitrary
size/position or contrast tint is justified by this audit.
