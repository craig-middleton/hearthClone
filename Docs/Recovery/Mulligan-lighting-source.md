# Original mulligan board lighting and banner contrast

10 December 2026. Read-only original client/asset investigation requested after the
Paladin mulligan reference showed a dark board behind bright cards, banner and
Confirm. The source uses lighting changes, not a proven fullscreen black scrim.
This document records evidence, not a completed rendering integration.

## Exact board state and lifecycle

Own Mono.Cecil metadata inspector read the installed client DLL; no client code was
loaded/invoked. `Mulligan-lighting-source/Source.json` records hashes and query names.

- `MulliganManager/<DimLightsOnceBoardLoads>.MoveNext` waits for Board.Get(), then
  calls Board.SetMulliganLighting (IL003d–0042).
- Board.SetMulliganLighting assigns RenderSettings.ambientLight to its
  MULLIGAN_AMBIENT_LIGHT_COLOR, then sets its directional Light.intensity to0.
- Board::.ctor defines that ambient colour exactly as
  **(.1607843,.1921569,.282353,1)** (IL0035–004e).
- Normal original ORG.prefab has m_AmbientColor
  **(.8088235,.7031458,.642301,1)** and m_DirectionalLightIntensity **.275**.
- Board.RaiseTheLights() delegates speed1. RaiseTheLights(float) restores ambient
  and the directional intensity using two iTween.ValueTo calls, duration3/speed,
  EaseType2 (easeInOutQuad), then marks lights raised. Source opening calls this after
  its board-animation wait; that full Coin-dependent sequence is not installed.

The recovered display's `.4` black UI Image is an earlier compatibility choice in
Tools/InstallNativeMulligan.cs, not an original opacity recovered from these methods.
Increasing its opacity by eye would not restore the source lighting behaviour.

## Current board adapter limitation

Most current RecoveredOrgrimmar materials use GUID7612e040f509924bdbeb8cf4458bf7d7,
Assets/_Project/Art/RecoveredBoardPaint.shader (Recovered Paint With Shadows).
It samples paint RGB, reads only main-light shadowAttenuation, and multiplies by
lerp(white,ShadowTint,ShadowStrength*(1-shadow)). It never reads ambient light or
main-light colour/intensity. Merely assigning the source lighting values therefore
cannot darken this board. ORG_ZeppNetting separately uses Unlit/Transparent.

The original assets use multiple lit families: ORG_Combined uses
Hero/Diffuse/Diffuse; FRAME uses Hero/Diffuse/Diffuse Render Late Split;
GameplayArea_D uses Hero/Diffuse/Diffuse Render Late Split Mask. Those source
shaders and their split/mask inputs have not all been ported by this investigation.
An exact original full-lighting claim would be unjustified.

A narrow compatibility integration can explicitly bind a board-only lighting
factor/state, driven by the recovered mulligan ambient and directional endpoints,
and restore the existing normal rendering on cleanup. It must cover the separate
netting route and avoid dimming the unlit foreground cards/banner/Confirm. If used,
its transfer function and relation to original diffuse lighting must be stated and
measured; raw source ambient RGB is not a proven fullscreen Image colour/alpha.
Remove/bypass the existing black shade for that route to avoid applying both.
Restoring the original lit shader families is the fuller source rendering solution.

## Banner glow dependencies

Original BannerMulligan prefab has an enabled BannerMulliganGlow_mesh renderer.
The Mulligan_Banner_Choose wrapper and original transforms are required; standalone
banner size is not its final game size. Current ordinary header preserves the
wrapper-derived geometry, but its simple UI paint graphic lacks this original
scrolling glow shader and particles.

Source material: Box-complete-source/.../essential_base_global-material-0.unity3d/
Mulligan_Banner_Glow.mat. Shader **Hero/AddMultiply/AddMultiplyFXScrolling**, original
GUIDd4c350685606388458e4184fc8416228; installed shader bundle pathID
**-8682043857861559096**, CAB-c394926ba464822396a05cbfae08a8b3.

- MainTex = Mulligan_Banner.png, source GUIDa30c27ef26fe5854bb2f89e2e56e07c0.
- FxTex = GenFX_clouds6b.png, source GUID4028c1bc3426d5044bb9cc414531d161.
- Raw vector _Color=(.06415994,.18876508,.58431375,1).
- _Intensity1, _FxIntensity2.22, _ScrollX1, _ScrollY1, _ScaleX1, _ScaleY1,
  _LightingBlend0, _GlowIntensity0; identity MainTexST.
- Original primary blend **One, OneMinusSrcAlpha**, CullOff, ZWriteOff,
  ZTestLEqual. Secondary additive pass contributes zero at GlowIntensity0.
- Primary vertex output is 2*vertexRGBA*Intensity*Color.a*FxIntensity for
  LightingBlend0. FX UV is sourceUV*(ScaleX,ScaleY)+_Time.x*(ScrollX,ScrollY).
- Fragment: base=MainTex(UV), fx=FxTex(FXUV);
  output=saturate(fx*float4(base.rgb*Color.rgb,base.a*(Color.a-base.a))
  *interpolatedVertexOutput). This is a coloured scrolling source effect, not a
  static blue flat overlay. No replacement noise or animation is justified.

The ordinary wrapper additionally owns original motes/gas particle systems. Their
full renderer/shader/audio dependencies remain separate work. Do not reproduce the
banner halo with the Confirm shader; the original shader/formula differs.
