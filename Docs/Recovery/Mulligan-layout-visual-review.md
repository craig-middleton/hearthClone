# High review of the corrected mulligan composition

11 December2026. Craig confirmed High and requested visual review after verified/
pushed implementationaee26b2. No production code, assets, camera or scene changed.

## Evidence

Inspected tracked Mulligan-projection-corrected.png and fresh real screen-source
1240×700 normal seeded3card opening. Caption settled at1.50seconds,164Confirm/
255bannerparticles atsampling; no card/mana/health injection. Local fresh evidence:
chat outputs/Mulligan-layout-High-review.png. Existing tracked capture remains
representative, so no duplicate image is added. An earlier attempted fresh capture
caught the menu during cleanup and was discarded; the fresh review above was
recaptured before cleanup and visually confirmed to show the mulligan.

Comparison uses the attached620×350Paladin reference and its prior approximate
bounds. Its original localJPEG is still missing; no new reference-pixel or colour
measurement is claimed. Values below are from the verified framing checkpoint,
retained because this visual-only pass changed no geometry or layout.

## Result

The major cramped/high-button/low-header composition mismatch is largely resolved.
Cards occupy the central field with wider separation and a scale much closer to
the reference. Header is visibly at the top with readable text and no parchment
clipping. Confirm is lower/larger and its caption/body/particles remain together.
The original blueeffects and green card outlines survive the framing change.

| Item, normalized620×350 | Before framing fix | Current | Reference approximately |
|---|---:|---:|---:|
| Card centre spacing |111|147|148–149|
| Card row centreY |165.8|162.7|165–168|
| Confirm centreY |276.6|310.0|313|
| Confirm body width |55.4|73.7|70–73|
| Header paper top |41|7|Near7|

## Residual differences and interpretation

- Horizontal cardcentres165/312/460 remain about7–9referencepixels left of the
 earlier172/320/469estimates. Reference crop/era and different frame variants are
 unresolved; an independent8pixel nudge is not justified as recovered source.
- Header/cardtext and outline weights, frame richness and portrait finish still
 differ. The reference uses golden variants; no basis to make every normal card
 gold. Golden frame/portrait effects require actual variant bindings.
- Reference blue light appears sharper/cooler. Current gas gives softer purple/
 grey haze, especially around Confirm. Native random particle phases vary and
 colour/compositor equivalence remains unproven; no guessed tint/density change.
- Original fullscene lighting is not restored by the underlay multiplier. Native
 moving board shadows vary between samples. Exact board/class content is different.
- Reference secondaryUI retains a dim EndTurnface/power, unlike our current
 opening-state visibility. Track with source opening choreography, preserving
 gameplay input ownership.
- This static reference does not establish deal/replacement/Coin or audio timing.
 The full opening sequence remains a larger gap in the first-two-turn experience.

Do not call the screen identical or infer new user approval: this is the agent's
review of the improved checkpoint. Preserve current layout/effects as the working
baseline. Recommend Ultra for original deal/replacement/Coin/board-lighting sequence
work; next source stage should begin with existing initial-deal/Coin evidence and
explicitly unresolved exact Coin-card Summon binding. Fine spatial/material tuning
can follow a more precise same-variant reference if required.

## Cleanup and verification scope

Unity clean savedHearthstoneTable14roots, Play stopped, auto-tickoff, temporary
1240×700entry removed and previous safeFullHD restored. Current ground-truthConsole
0errors/0warnings, no manualclear/filter; Pipeline retains historical failed-preview
errors from implementation. No new gameplay/GPU/build/audio/performance tests were
needed or claimed for this visual-only review. Four unrelated files preserved.
