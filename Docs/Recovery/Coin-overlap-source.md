# Coin/fourth-card overlap: source evidence

12 December 2026. Independent read-only source audit. No repository file changed,
Unity API used, or original client code/assemblies executed. Repo examined:
`/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone`.

## Finding

The settled physical Coin is behind the fourth regular card in recovered source
world space. It occupies the same screen area. The current adapter captures Coin
without card depth, then places its UI surface above the mulligan panel. That
turns a valid source-world overlap into a card-obscuring UI overlap. No source
root/scale/curve/FOV change is supported by this evidence.

`Tools/InstallOriginalOpening.cs:62` puts the standalone physical Coin surface at
`mulliganPanel.GetSiblingIndex()+1`. `NativeOpeningSequence.cs:81` through 83
captures physical Coin/summon draws only; `NativeMulliganConfirmSurface.cs:80`
clears that offscreen target's depth. Cards consequently cannot occlude Coin in
that target. At visual completion `NativeOpeningSequence.cs:71` restores ordinary
panel cards and removes the moving-card clones; panel cards are below Coin's UI
surface. Before that, the moving-card overlay is inserted above panel at line47.

## Actual source depth state and provenance

Source state is from `Docs/Recovery/Coin-shader-source/*/SerializedShader.json`,
not inferred from placeholder exported shader text. Own reader entry point:
`Tools/PrepareCoinShaderEvidence.py`, delegating to
`Tools/PrepareOriginalHighlightEvidence.py` (UnityPy serialized shader objects,
LZ4/DXBC as data). Exact input provenance is recorded in
`Docs/Recovery/Coin-shader-source/Manifest.json`.

Installed bundle root:
`/home/craig-middleton/.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Data/Win`.

| Source shader | Bundle / source object path ID | Main-pass depth state |
| --- | --- | --- |
| Custom/Card/UnlitTextureReflection | essential_base_global-shader-0.unity3d / 2114911788129993780 | zTest4=LEqual, zWrite1, CullBack, Opaque |
| Hero/AddMultiply/AddMultiplyFXScrollingManual | same / -2418971604062054018 | zTest4=LEqual, zWrite0, Transparent |
| Hero/Unlit/Unlit_Dissolve | same / -3072726488366958506 | zTest4=LEqual, zWrite0, Transparent |
| Obsolete/Pegasus/SphereGlowFresnel | same / 4625158185646996402 | zTest4=LEqual, zWrite0, Transparent |
| Hero/Particle/Particle Additive | same / 240134070624251049 | zTest4=LEqual, zWrite0, Transparent |

Shared shader bundle SHA256:
`dcda1b2da1fdd06accf9502fb2712983659ca65b5d5acb41b4347ae7b82b9f5e`;
CAB `CAB-c394926ba464822396a05cbfae08a8b3`.

Reflection source object SHA256:
`8612a42bd8204eaa5fa02ac0d51d16c72395c11f45f15effb5c94b6c441b6ae0`;
compressed blob SHA256:
`36024b3c46a9fdaa85eab402b4d2a68dd6b034c9cddfbc648c380938ba466a49`.
Reflection serialized main-pass zTest/zWrite are lines459/463 of its JSON.
The copied source Coin body material has `m_CustomRenderQueue:-1`; the selected
Go2Card curve changes only renderer enabled state in its scalar channels, so
there is no identified material/curve depth override to defeat this state.

## Exact poses and independent projection

Source `DealStartingCards.il.txt` IL0724–0780 copies MulliganCoinPosition world
position/localEulerAngles and calls CoinEffect.DoAnim. Source constructor/dispatch
in `Coin-opening-source/Coin-effect.il.txt` selects MulliganCoinDropGo2Card for
friendly second. Source root is (-3.4434102,.18274975,-4.9946103), identity/unit.
Source GameObject wrapper scale is3.3881936; selected body's final local position
is0, rotation(-2.1463253e-9,-.31018704,-6.578162e-9,.95067555),
scale(.008325351,.008325351,.008325352).

Body source mesh `Assets/_Project/Art/NativeCoinOpening/Source/TheCoin_mesh.asset`
has640 original vertices. Parsing its raw position stream as data and applying
the retained source hierarchy gives mesh-bounds centre world
(-3.443954403,.144895297,-4.994132149).

Fourth card's source row centre is(-3.990872,2.87161303,-4.751679), desktop X/Z
scale1.1, nominal source rectangle2.17×3.255 before scale. Source camera is
(-7.795346,19.597504,-5.965445), quaternion(.68707883,0,0,.7265829).
Projection below uses the existing disclosed4:3 framing adapter. Screen Y is
bottom-up. Coin bounds are actual640 projected body vertices, not a guessed
screen radius. Card bounds use the four source rectangle corners.

| Viewport | Coin centre XY | Coin vertex screen XY bounds | Fourth card rectangle XY bounds |
| --- | --- | --- | --- |
|1240×700|950.798,341.140|883.801..1017.836 /274.768..407.637|849.190..1063.983 /215.894..531.288|
|1920×1080|1472.203,526.282|1368.466..1576.005 /423.511..629.245|1314.875..1647.458 /332.352..820.704|
|1200×900|920.127,441.426|855.291..985.003 /377.194..505.778|821.797..1029.661 /320.220..625.440|

For all three viewports, all Coin body vertices have camera depth
19.321053..19.652923. The card's four source corners have depth
16.667595..16.867549. The complete settled Coin body is farther away than the
card, with substantial separation. Raw34.870445 source FOV also keeps their
centres aligned; the framing adapter magnifies the common overlap and does not
create the reversed depth order.

The source rectangle is the existing card adapter reference, not a claim that
all pixels of the original shaped card mesh cover the rectangle. The material
depth state and relative body/card depths establish the ordering defect.

## Lifecycle and narrow repair boundary

`Source/MulliganCoinDropGo2Card.anim:425` ends movement at1.8666668 with local0;
line451 keeps exact original scale. Scalar track line463 has only m_Enabled:
0 at.6333333 then1 at.6666667. It has no later hide key and no events (line527).
Glow is separate and ends disabled at3.9. Source DealStartingCards has no Coin
destroy/hide between flip and choice. Post-confirm Birth and eventual destruction
are separate source phases; removing Coin early would change that lifecycle.

Do not blindly put Coin behind cards for its entire flip. Its body is elevated
while spinning: at flip+.6666667, evaluated source localY1.550585832 under wrapper
scale3.3881936 gives worldY5.436434742, nearer than settled cardY2.87161303.
Preserve the established initial flip composition unless implementing a shared
depth compositor.

A narrowly supported UI adaptation is to put the **friendly-second settled
physical-Coin-only surface** below the mulligan panel/moving-card overlay and
above ambient, beginning at existing `BonusDealAge`4.47 (source flip+2s wait;
`DealStartingCards.il.txt` IL07cf–07e9), and through choice. Body has already
settled at nominal4.3366668; fourth regular card does not launch until4.47.
Keep first-player clip handling, the original source motion/scales, and later
Coin-card Summon/reflow stacking separate. The first-player branch has different
six-second channels and is not certified by this second-player depth proof.

After Confirm, if maintaining this behind-cards ordering through kept-card exit,
restore the existing summon-surface order when `summon` is created; no static
mulligan card should remain then. Recheck real captures at the source boundary,
choice, kept-card exit, Birth, and Summon rather than claiming a full shared-depth
renderer from a sibling-order repair.
