# High visual review after original mulligan effects

11 December2026. Craig selected High and requested review against his Paladin
mulligan reference after verified/pushed implementation0852451. Review only: no
production code, assets, layout, camera or saved scene changed.

## Evidence and limits

Inspected tracked Docs/Previews/Mulligan-original-effects.png and two fresh real
screen-source captures at ACTUAL1240×700, normal seeded3card opening. First sampled
at BirthAge1.52seconds, captionalpha1,168Confirm/251bannerparticles; later frame
shows different native particle/cloud positions. No card/mana/health injection.
Local evidence in chat outputs/Mulligan-effects-High-review-A.png and -B.png;
not duplicated into Git. These are sampled frames, not a continuous recording.

Comparison uses the attached620×350reference already viewed in this thread and
its earlier approximate bounds in Mulligan-high-visual-review.md. Original JPEG
/home/craig-middleton/Downloads/hs-paladin-mulligan-2.jpg is now absent; filename
search of Downloads/Desktop/Pictures/chat found no replacement. No new reference
pixel measurement or colour score is claimed. The attachment/earlier review still
supports the qualitative comparison. Golden/normal cards, different identities,
board details and native random particles prevent a whole-frame equality score.

## Findings

| Area | Result after effects pass | Difference still visible against reference |
|---|---|---|
| Banner glow | Moving blue perimeter and original gas/motes now present | Reference reads as a sharper/brighter blue rim; ours has more soft purple haze in sampled frames |
| Confirm | Blue surrounding light, native motes/gas and settled readable caption | Body remains small/high; reference has a larger luminous surround. Assess radiance after composition is corrected |
| Particle rendering | No obvious rectangular background or former horizontal streaks in samples | Native random density varies; these frames do not certify every phase or full original compositor |
| Card row | Green glows retained, no incorrect KEEP labels, vertical centre remains close | Cards still look smaller and the row narrower than reference |
| Header | Original parchment/text preserved and effects now animate | Header is still lower and narrower than reference |
| Background | Dark blue separation from bright interactive foreground retained | Current ambient multiplier and moving native board shadows remain a lighting approximation |
| Card finish | Normal card frames/portraits remain | Golden variants/animated portraits in reference are not supplied by the new control effects |

The missing-effects gap is substantially reduced. Composition is now the largest
remaining mismatch. Earlier static body/layout measurements remain applicable:
reference-scale620×350cardcentres201,312,423 versus approximate172,320,469; cardrow
Y165.8 versus reference165–168. ConfirmcentreY276.6 versus~313, bodywidth55.4
versus~70–73; header top41 versus near5. These are earlier measurements retained
because layout was unchanged, not new measurements of the missing local JPEG.

The reference cannot establish animation timing, exact source-era appearance or
whether a particular render-transfer difference causes the softer halo. Original
shader-equation checks support the implemented math; they do not prove exact
reference lighting/composition. Do not recolour/densify effects by guesswork.

## Recommended next step

Ultra source investigation of mulligan viewport/projection/composition, followed
by a coherent correction for row width, card scale, header and Confirm placement.
Preserve the improved effect baseline and the now-close vertical card centre.
Inspect complete source camera projection/aspect/viewport mapping and runtime
parent transformations; standalone prefab poses/FOV were already audited. FOV25
alone was Mercenaries-specific and remains insufficient proof for a constructed
mulligan zoom. Keep normal approved board/mana framing intact.

Full opening/deal/replacement/Coin/lighting and original audio hookup remain later.
No changes or repeat gameplay/shader regressions were required for this review.

## Cleanup

Play stopped; temporary1240×700 entry removed and previous safeFullHD restored;
auto-tickoff. Saved HearthstoneTable clean14roots. Current ground-truth Console
0errors/0warnings, no clearing/filtering; Pipeline session retains4historicalwarnings.
Unrelated two deck materials/recoverymeta/earlyhero-powerpreview preserved.
