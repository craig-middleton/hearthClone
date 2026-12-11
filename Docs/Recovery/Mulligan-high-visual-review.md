# High visual review against the supplied mulligan reference

High review following implementation checkpoint22ba3ce and documentation checkpoint
2ec17aa. Craig explicitly selected High and said the result “looks much better”.
This accepts the improvement; it is not a claim of exact reference parity.
No production code, assets, camera settings or saved scene changed during review.

## Evidence and method

Viewed supplied620×350JPEG and tracked1240×700 after capture. Launched a fresh normal
seeded3card opening at ACTUAL1240×700 and inspected the fresh screen capture. Same
cards/starter/layout as tracked after image. No card/mana/health injection. Read
live UI rectangles and original Confirm body projected vertices through Pipeline.
Fresh local evidence (external to Git): chat outputs/Mulligan-High-review.png.
Tracked implementation evidence remains Docs/Previews/Mulligan-reference-after.png.

All numbers below use620×350coordinates, top-left origin. Current values are live
measurements divided by2. Reference positions are approximate visual readings from
a small compressed JPEG; glow boundaries and different golden/normal card frames
prevent exact bounds equivalence. These are comparison targets, not recovered
world transforms or authority to replace source values arbitrarily.

| Measurement | Reference approximately | Current measured | Finding |
|---|---:|---:|---|
| Three card horizontal centres |172,320,469|201.0,311.8,422.6|Our row is still compressed horizontally; centre spacing111 versus148–149 |
| Card row vertical centre |165–168|165.8|Vertical centre is close; do not move whole row up again |
| Card layout rectangle |No directly measurable root rect; visible frames about90×140|79.3×118.7 root rect|Cards appear smaller; exact scale ratio needs equivalent mesh/frame bounds |
| Header parchment bounds |Roughly210–430x,5–55y including ribbons|221.1x,41.0y,179.7×35.4|Header sits too low and occupies less width; blue halo absent |
| Confirm body centre |About322x,313y|311.6x,276.6y|About36reference pixels too high and10left |
| Confirm body width |About70–73|55.4|Roughly20–25% narrower, excluding glow/particles |

The whole composition reads more tightly packed around the centre than the
reference. Header, row width and Confirm should be investigated together; isolated
arbitrary button offsets would not explain the common proportion discrepancy.
Source poses/camera/cardscale were established previously, so the unresolved issue
is their complete presentation/viewport context and the supplied image's era.
Do not infer that the Mercenaries FOV25 field applies to ordinary mulligan.

## Visual findings

- Darkened blue board now provides clear foreground/background separation; this is
 a substantial improvement. The current global underlay multiplier still lacks
 original normal-dependent lighting and local effects, so colour parity is unproven.
- Green selectable card outlines are present and the incorrect KEEP badges are
 gone. Source spacing is restored, but screenshot spacing/proportions still differ.
- Banner is plain parchment. Reference has a pronounced blue perimeter, scrolling
 energy and particles. Source dependencies/formula are already catalogued in
 Mulligan-lighting-source.md; restoration is the next clear source-effects task.
- Confirm has the restored settled source glow, but is still much flatter than the
 reference's luminous surrounding effect. Birth/Echo/motes/gas are not integrated.
 Current font/outline reads heavier relative to the smaller body; do not substitute
 an invented font. Review together with body proportions and final effects.
- Reference uses golden cards; golden frame/portrait effects require their actual
 variants. This static image cannot prove animation timing or audio correctness.
- Secondary match UI also differs: reference retains a dim END TURN face and a
 visible friendly power, whereas our socket is empty and that power presentation is
 hidden during mulligan. Treat as opening-state/era comparison, not a new rule fix.
- Different card identities and board details preclude a meaningful whole-frame
 pixel score. No fresh live Hearthstone screenshot/version verification performed.

## Next concrete pass

Return to Ultra for original banner scrolling glow/motes and Confirm birth/particles,
with owned lifecycle and the recovered curves/shaders. Preserve this approved
improvement checkpoint. Continue viewport/composition investigation for the measured
size/position gaps; retain normal approved board framing and avoid guessed zoom.
Golden variants and full intro/deal/replacement/Coin/lights sequence remain later.

## Cleanup / validation limits

Play stopped, temporary1240×700entry removed and previous safeFullHD restored;
auto-tick off. Saved HearthstoneTable clean with14roots. Console0errors/0warnings,
no clearing/filtering. This pass measured and reviewed visuals; no gameplay regression
suite, new build/audio/performance checks or source reconstruction were needed.
Craig can see Unity tests on desktop and said individual launch announcements are
unnecessary; run authorized checks as needed. Preserve their real play sessions.
