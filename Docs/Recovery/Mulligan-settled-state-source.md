# Settled mulligan card row, badges and Confirm state

10 December 2026. Read-only original metadata/IL audit followed by narrow changes
to the settled card-row adapter. Craig supplied
`/home/craig-middleton/Downloads/hs-paladin-mulligan-2.jpg`: three widely spaced cards,
green selectable outlines, no green KEEP badges, a dim board, and blue effects on
the banner/Confirm. The image is a visual reference; local source determines the
values and state logic below. No source scripts, actors or Animation were executed.

## Source inputs and method

Managed binaries are in the installed game's `Hearthstone_Data/Managed` under
Steam compatdata2505554610. Read using the existing Mono.Cecil metadata inspector
through `Tools/PrepareOriginalMulliganTransition.py`'s `read` helper; original client
code is inspected as data, never loaded or invoked.

| Input | SHA-256 |
| --- | --- |
| Assembly-CSharp.dll | `2408c5eae3d5ab083b8b290a7278147159e79a3c6e72e1d922ef44028ed16afb` |
| Blizzard.T5.PlayMakerCustomActions.Runtime.dll | `e995499480cf27061ed94d5a2a1876ada522fff7fe60b2f46d441eeb461a90fe` |
| Interface-native-source MulliganButton.prefab | `3a74fedf5da7da2367578c2343cc3d5a13da10a06149fe6edcc5033794ecb363` |
| Box-complete-source MulliganButton.prefab | `fb11db5268545dca58e39bd1935cf15ee96e9448747699f9b7af4e4ef957faa1` |

Both prefabs are at `recovery/<export>/ExportedProject/Assets/AssetBundles/essential_base_global-prefab-0.unity3d/MulliganButton.prefab`,
relative to `/home/craig-middleton/Documents/Codex/2026-11-12/if-x20`.
GUID aliases differ between exports; compare their own graphs, not mixed aliases.

FSM actions were parsed from the original prefabs with **yaml.BaseLoader**, then
actionStartIndex/paramDataType/paramDataPos were decoded as little-endian32-bit
arrays, byteData as bytes and actionEnabled as one byte per action. This matters:
earlier `safe_load` source JSON converts some all-digit hex strings into YAML1.1
numbers and loses the original binary representation. The original files are
unchanged. Existing SourceConfiguration.json remains provenance/raw field evidence,
not a reliable substitute for original encoded action arrays.

## Ordinary cards have no KEEP badge

In `MulliganManager/<DealStartingCards>::MoveNext` IL0d66–0d9c, ordinary choosing
initializes `m_replaceLabels` and adds a **null** entry for each starting card. No
keep or replace label is instantiated there. The field `mulliganKeepLabelPrefab`
exists but is not used by the ordinary branch.

`MulliganManager::ToggleHoldState(int,bool,bool)` branches on
`m_handCardsMarkedForReplace[index]` at IL009e–00a6:

- Kept: IL00bc–00dc destroys any X; IL00e1–00f2 destroys the replace label. It does
  not instantiate a KEEP label.
- Replaced: IL0135–0193 instantiates the original X at the card's position/rotation;
  IL0194–01b3 creates `mulliganReplaceLabelPrefab` through
  `CreateNewUILabelAtCardPosition`.

`MulliganReplaceLabel::Awake` localizes `GAMEPLAY_MULLIGAN_REPLACE`.
The existing source badge position is preserved: card position plus Y.1 and
Z minus StartingHandZone collider depth/2.6 for desktop. Green card readiness
outlines remain; the supplied reference visibly includes them.

Adapter change: `NativeMulliganPresentation.Decorate` no longer creates the dormant
green Keep graphic. `NativeMulliganCard` keeps its serialized `keep` field for
compatibility with older authored views, but always hides an assigned value.
Replacement X/badge and existing glow eligibility are unchanged. Layout tolerates
the absent Keep object. No new artwork or replacement motion was added.

## Source settled row is wider than the initial deal

The source starting-zone collider width is W10. `DealStartingCards` IL0246–0255
computes `spaceForEachCard = W / startingCards.Count`; IL025a–026a separately
computes the narrower `W/(count+1)` initial spacing. These values are not equivalent.

For a friendly second player, IL02de–02f1 selects `spaceForEachCard` for the deal.
`GetStartingLists` IL004d–0055 removes the separately handled Coin from the local
starting-card list before this calculation; the visible four cards occupy four
cells, not five. Initial xOffset is half a cell (IL0417–0424), card endpoint is
leftSide+xOffset (IL04ce–0505), and the deal loop advances by a cell (IL0625–062c).

For a friendly first player, after the initial deal/Coin result,
IL0b44–0c1d explicitly reflows the cards right-to-left. The endpoint expression at
IL0b8e–0bae is `rightSide - spaceForEachCard - xOffset + spaceForEachCard/2`,
with xOffset initially0 and advanced by spaceForEachCard. This gives the same
settled equal-cell row:

```text
x(index,count) = zoneCentreX - W/2 + (index + 0.5) * W/count
```

| Visible count | Offsets from zone centre | X values for centre−7.740872, W10 |
| --- | --- | --- |
| 3 | −W/3, 0, +W/3 | −11.074205, −7.740872, −4.407539 |
| 4 | −3W/8, −W/8, +W/8, +3W/8 | −11.490872, −8.990872, −6.490872, −3.990872 |

The source first-player reflow itself is .9333333seconds/ease enum5
(IL0be2–0c03). This checkpoint changes **only the settled position**; it does not
invent or install the missing initial-deal/reflow choreography. Existing card scale,
camera, Z, Y, composition offset, source paints and green glows are preserved.

`VerifyNativeMulligan` now checks independent normalized three/four endpoint values,
no initial Keep/Replace badges, replacement-only X/badge and glow restoration on
deselection. Root records the actual Unity compilation/runtime result; editing this
tool alone is not a verification claim.

## Corrected Confirm settled-state reading

Both original prefabs agree on these FSM data:

- State1 hides normal and disabled containers recursively; no reset on exit.
- BirthState has only its conditional expression enabled. The other six listed
  actions are disabled in actionEnabled=`00000000000001`.
- Enabled State4 hides **both** normal/disabled containers, then explicitly plays
  **Echo** `AllyInHandScryLines` at speed1.5. Both visibility actions have
  includeChildren=true/resetOnExit=false.
- State2 enables the normal container recursively, plays its particles and fades
  caption alpha to1 over.4seconds, ease enum21, scaled time. Its visibility action
  has includeChildren=true/resetOnExit=false.
- Disabled State6→State5 chooses the disabled container instead.

In `Blizzard.T5.PlayMakerCustomActions.Runtime.dll`, `SetVisibilityRecursiveAction`
OnEnter IL002a calls GetComponentsInChildren<Renderer>; IL0053–0060 sets every
descendant's enabled state to the requested value. OnExit IL0001–0008 returns
without restoration for resetOnExit=false. State2's visible normal container
therefore includes its **main Glow**.

The main Glow Animation component has playAutomatically0. Only Echo is the target
of explicit SetAnimationSpeed/AnimationPlaythrough actions. Echo's clip ramps
TintColor alpha0→.5019608→0 and disables its renderer at1.35clipseconds; this does
not turn off the distinct unplayed main Glow. The persistent main material tint is
(.053825453,.11775625,.27450982,.7019608), using its original four-vertex geometry,
UVs and additive shader. Earlier documentation's settled body+caption-only claim
was incorrect and is corrected in Mulligan-confirm-assets-source.md. The exact
additive shader formula is recovered separately from original DXBC.

Main Glow presence is a proven missing layer, not a proposal to invent a blue halo.
Birth particles, Echo motion/fade, original audio and complete opening timing are
separate integrations. Source State4 includes a .2second Wait, but total phase
length must also account for AnimationPlaythroughAction and other enabled actions;
do not equate that Wait alone with the whole phase.

## Desktop height, banner and camera follow-up

Desktop DealStartingCards uses cardHeightOffset0 (IL037c–0382); Phone alone assigns7.
Y remains friendly-hand worldY, Z starting-zoneZ−.3. Current historical75unit extra
UI lift has no source equivalent and is removed from default/scene. Actual rect
screen centres are checked independently against the original board-camera projection.
CreateBannerIfNeeded places the source wrapper at ChoiceBanner bone
(-7.7557516,4.371788,-1.8), identity rotation, preserved root1.75/mesh1.630027 scales.
Original BoardCameras main FOV34.870445 and PC card scale(1.1,.28,1.1) remain.
A broader managed-reference scan found the zoomed FOV25 consumer in
LettuceMissionEntity/TweenCameraZoom (Mercenaries), not ordinary mulligan. Relevant
camera FSM controls blur; no constructed-mulligan zoom was established. Do not use
that field alone to justify a visual zoom to match the supplied older image.
