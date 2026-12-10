# Mulligan and Confirm visual review

Later 10 December Ultra corrections supersede the settled-only/no-glow adapter: see [reference comparison](Mulligan-reference-comparison.md). Earlier results below describe their own checkpoint.

10 December 2026. Craig confirmed High for this review, then reported a blue overlay
on the button. This checkpoint changes verification and documentation only; no
runtime code, scene, original asset or material was changed.

## Observed layers

Fresh Play on the saved HearthstoneTable, normal seeded four-card opening. At actual
1136×768 the visible blue control is the source Button_Floaty2 texture on the
128-vertex projected body. The root Image has RGBA(0,0,0,0), no sprite, and a white
CanvasRenderer tint. Body and caption have white Graphic/CanvasRenderer tints.
There are exactly three Graphics: transparent input Image, source body and glyphs.
All four source world Renderers are disabled, including glow/echo/disabled variants.
Global TMP scan found no separate Confirm text and no leaked preview canvas.

Temporarily disabling only the body Graphic removes all blue and leaves the caption
on the hero. Restoring it restores the blue button. This isolates the reported blue
to the original body paint; no separate blue overlay was found. The experiment was
Play-only and was discarded. Original blue pixels alone do not establish correct
brightness, shading or full composition. No arbitrary recolouring was applied.

![Fresh normal four-card opening](../Previews/Mulligan-confirm-review.png)

Original paint: [Button_Floaty2](../../Assets/_Project/Art/NativeMulliganConfirm/Source/Button_Floaty2.png).
Local isolation capture (not in Git): chat workspace outputs/Mulligan-body-isolation.png.
The first capture used a 1136×768 output from a wider live GameView; the tracked image
above was recaptured after setting the ACTUAL GameView to 1136×768.

## Actual checks

Existing VerifyNativeMulliganConfirm passed freshly before changes. Expanded it to
check the transparent background, exact source texture/white tint, absence of extra
Graphics/world renderers and the global editor baking canvas. Both starters pass
keep-all and one-card replacement paths, real card/Confirm centre raycasts, source
hover/restoration, keep/replace/X/glow state and rejected-instance removal. Menu,
deck collection and restart checks find no visible button or leaked baking canvas.
The expanded verifier compiled and passed at actual 1136×768. These are automated
UI checks, not manual approval or a full-match test. No fresh build/audio/profile.

Final Editor: clean saved HearthstoneTable, 14 roots, Play stopped, auto-tick off,
temporary aspect setting removed and previous GameView setting restored. Console
reported 0 errors and 0 warnings; no filters or clearing were used.

## Visual work remaining

The control still looks pale/flat and sits over the player hero in this composition.
The source pose is established, but its appearance in the reconstructed scene is
not visually approved. Source birth fade, echo, particles and full opening
choreography remain absent. Hero/banner composition, hand/deal/Coin sequence and
broader lighting/material response remain incomplete. Layer isolation does not
certify colour-space handling, perspective texture interpolation, TMP rasterization
or current-live pixel equality.

Next: Ultra, after Craig confirms the switch. Compare the full original button
material/UV/render state and enabled/birth setup against this adapter; investigate
colour-space and projection differences with measured evidence, and repair proven
mismatches using original dependencies. Then proceed to initial-deal/Coin ordering.
See Mulligan-confirm-assets-source.md, Original-mulligan-confirm-source.md,
Mulligan-confirm-shader-source/ and Confirm-and-title-integration.md. Do not guess a
new colour, extra halo or button position from the current screenshot alone.
