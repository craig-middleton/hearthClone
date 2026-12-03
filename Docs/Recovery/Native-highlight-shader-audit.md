# Recovered selection shader and silhouette equations

3 December2026. Original installed Unity bundle bytes were read/decompressed and
SM4 DXBC tokens inspected; original shaders/client managed code were never executed.
Tools/PrepareOriginalHighlightEvidence.py preserves bytecode, disassembly and parsed
shader metadata under Green-highlight-source. Manifest.json records original bundle,
CAB/pathID and SHA256. The main Custom/Selection/Highlight lives in
essential_base_global-material-0.unity3d, CAB-3563ba8b89db13ca6eb196aa111591f1,
pathID-1327719733717699995; decoded segment2508bytes contains VS at266 and PS at1498.

## Main shader

Both maskUV0 and perimeterUV1 are independently transformed by MainTexST.
Flare coordinates use lerp(transformedUV0,transformedUV1,TexCoordTwoWeight).
For mask sample m, source vertex red r and time q=Seed+ShaderTime:

```
a = m * Intensity * 1.2
f = FlareTex(UflareScale * perimeterU + .05*q,
             VflareSpeed*q + VflareScale*a).r
t = 2 * FlareIntensity * a * (a + f*r)
rgb = (Color.rgb + t*(HiColor.rgb*t - Color.rgb)) * ColorIntensity
alpha = t * (1 + ColorAlphaWeight*(r - 1))
output = float4(rgb,alpha) * Colorize
```

No saturation, lighting/fog or mote instructions exist in this program. MainTex is
t0/s0; FlareTex t1/s1. Both use sample_b with global mip bias; installed inputs have
mipmaps disabled, so the port's implicit sampling has no missing mip choice here.
Color,HiColor,Colorize are raw Vectors. Parsed state: CullOff, ZWriteOff, ZTestLEqual,
SrcAlpha/OneMinusSrcAlpha. Prior additive blending was incorrect.

Managed metadata inspection: ShaderTime.UpdateShaderAnimationTime accumulates
Time.deltaTime/20 (IL001c–0027); disabled-animation branch sets1. HighlightState.Setup
chooses one Random.value seed; ChangeState uploads it (IL0118–0123). The port uses
scaled UnityTime.y/20 with a local-session phase origin and fixed per-actor seeds.
It does not implement the original client's global animation-disable mode.

## Original HighlightRender capture

SetupRenderObjects temporarily normalizes root world scale and rotation, takes
bounds from the highlight plane Renderer, sets width=bounds.size.x and
height=max(bounds.size.y,bounds.size.z), H=height/2. Larger texture dimension256;
smaller=floor(256*small/large). Camera view=inverse(TRS(plane.position+overrideOffset,
plane.rotation*Euler(90,180,0),(1,1,-1))). Projection has square -H..H extents and
near/far1±renderScale. These normal minion actors use no camera override.

Original .ctor defaults renderSizeS=1, clipSizeC=1; Card_Play_Ally serializes1/1.
Card_Play_HeroPower serializes1.1/1, but uses its original static mask in this patch.
CreateSilhouetteTexture's managed passchain (IL0388–06bb) and recovered kernels:

1. A .3res, orthoH-.20S, replacement darkgrey.25.
2. B .3res, orthoH-.25S, replacement grey.5.
3. AB .3res = max(four-diagonal-average(A,1.25texels), B(center)).
4. C .5res, orthoH-.01S, replacement lightgrey.75.
5. ABC .5res = max(four-average(AB,1.25), C(center)).
6. D fullres, orthoH+.05S, lightgrey.75.
7. ABCD fullres = max(four-average(ABC,1), D(center)).
8. Full fullres = four-average(ABCD,1.5).
9. Clip .92res, orthoH+.10C, replacement white1.
10. Mask fullres = saturate(1.2*(four-average(Full,.8)-four-average(Clip,.8))).

All intermediate targets R8/Bilinear; quantize each pass. Final clip sampling uses
FULL texture texel offsets for both inputs. MultiSampleBlend blurs its first input
before Max, not Max before blur. MaskBlend is subtractive, not full*(1-clip).
LightGrey/DarkGrey replacement shaders directly output.75/.25, CullOff/ZTestAlways/
ZWriteOff. The grey/white replacement values come from source capture material setup;
not every aliased built-in shader blob was recovered.

Inclusion requires enabled source Renderer and each submesh's original material
Highlight tag. Capture-material-tags.json proves body portrait/frame and settled
taunt shield qualify; attack/health gems, shadow, gleam and death pieces do not.
The taunt renderer must first enter its evidenced settled state: enabled with
scale(.9775736 each axis). Source shape/UV/material state evidence is also recorded
in Art/NativeHighlights/SourceConfiguration.json.

## Compatibility boundaries

NativeHighlightBaker preserves projection, pass math, resolution, source geometry and
R8 quantization. It uses CPU triangle coverage rather than the original GPU edge
rasterization/depth clipping: top-left edge/last-bit differences remain. The normal
flat capture meshes are inside the original depth interval; broader/custom actors
would need a fresh audit. The hand projection and power/board UI adapters remain
custom integration. Source shader arithmetic does not prove complete current-client
lighting, compositor, hover-state or opening-sequence parity. See
Original-green-highlight-integration.md for actual tests and remaining work.
