# Original opening shader oracle

`Tools/VerifyOriginalOpeningShaders.cs` is an independent CPU/GPU comparison for
the five narrow Coin compatibility shaders. The CPU equations were transcribed
from `Coin-shader-source/` DXBC register operations and serialized constant-binding
tables. The compatibility shader implementation files were not consulted to form
the oracle. This document describes intended coverage, not a claim that it ran;
the containing checkpoint's handoff records actual execution and outcome.

The test uses synthetic 8×8 linear floating-point bilinear/repeat textures and an
ARGBFloat linear render target, with nonzero destination colour/alpha. These are
disposable verification inputs, never replacement game assets. Texture sampling
is calculated independently on the CPU. Colour properties use Unity's Linear
colour upload semantics explicitly; vertex colour remains raw. LightingBlend=0
matches the copied Coin materials' unlit branch and avoids asserting the full
original lighting pipeline is installed.

| Source program | Independent coverage |
|---|---|
| Custom/Card/UnlitTextureReflection, VS0038–0207/PS0045–0108 | Main UVST, object-to-world raw normal (no normalization/inverse transpose), world XZ reflection offset, `4 × Time.x × ReflectionRotation`, spec/reflection intensity and saturation. Four transformed/time cases. |
| Hero/AddMultiply/AddMultiplyFXScrollingManual, VS0112–0145 and0242–0264/PS0038–0093 | Main UVST; FxUV = MainUV×Scale+Scroll; ignores FxTexST and obsolete OffsetX; `2×vertex×Intensity×FxIntensity`; RGB Color multiplication and alpha `main.a×(Color.a−main.a)`; no fragment saturation. Four cases, including negative alpha over clear zero. |
| Hero/Unlit/Unlit_Dissolve, VS0112–0131/PS0045–0225 | Main ST drives base AND dissolve lookups, ignores DissolveTexST; edge detail uses `(rawUV + Time.x×Scroll)×Scale`, ignores EdgeDetailTexST; original dark/edge/cutout equations; null edge defaults white. Six cases. |
| Obsolete/Pegasus/SphereGlowFresnel, VS0099–0134/PS0014–0038 | Per-vertex normalized view but RAW object normal; `f=1−saturate(1−dot)`, output `saturate(Color×Brightness×f²)`. Four cases with non-unit and negative normals; test assigns equal dot values at all four vertices so the original vertex interpolation is exact. |
| Hero/Particle/Particle Additive, VS0109 and0204–0219/PS0024–0036 | Main UVST, original `2×Color×vertex×texture`, tint independence and additive RGB. Three cases. |

`_SequenceTime` is the owned adapter input for original `_Time.x`; unrelated global
Unity `_Time` is deliberately different in the fixture. `_SourceCameraPosition`
provides the original camera position to the offscreen Fresnel pass. Each shader's
RGB blend factors match its recovered source state. Offscreen alpha is tested
separately as coverage: straight dissolve uses One/OneMinusSrcAlpha alpha while
additive Fresnel/Hover preserve destination alpha. This differs from native
framebuffer alpha and is an explicit UI compositing adaptation. Manual Glint's
source unsaturated alpha is retained; clear zero avoids assuming driver blend
factor behavior outside [0,1] for the negative-alpha case.

The oracle owns and releases its materials, mesh, textures, target and command
buffer in `finally`/`IDisposable`, restores target and changed globals, does not
mutate scene/material assets and does not execute any original client code. It
does not establish original bloom, sorting, HDR tone mapping, lighting, compositor,
performance or complete opening visual parity.
