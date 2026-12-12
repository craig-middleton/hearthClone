# Moving-card and handoff visual review

12 December 2026. Craig confirmed High. Review of implementation73363c7; no
production code, assets, scene, material, animation or layout changed.

Seven fresh actual1240x700 screen captures were inspected, from normal seeded
Mage/Warrior openings. Temporary starter/Random settings restored; no hand, deck,
mana or clock injection. Source motion ran normally to each sampled phase, then
scaled time was paused for the screen capture. These are phase samples, not a
real-time video or a claim that every intermediate frame was inspected.

| Sample | Actual age | Observation |
|---|---:|---|
| First-player deal |1.50859s from opening start|Bright fronts, perspective tilt and readable text; third card partially outside right viewport during source travel.|
| First kept cards, before release |.47247s after Confirm|Three bright cards close to their final fan slots.|
| First kept cards, after release |.55737s|No obvious brightness, scale or positional jump into persistent hand.|
| Second kept cards, before release |.47884s|Four bright cards; physical Coin still active.|
| Second kept cards, after release |.55746s|Four-card fan looks consistent; physical Coin Birth particles visible.|
| Coin reflow, near completion |3.03484s|Coin card close to final slot; opening still busy.|
| Coin in persistent hand |3.28331s|Coin position/scale/brightness consistent with near-end sample; opening no longer busy.|

The final Coin sample also shows ordinary opponent activity (mana/health/effects
changed after opening completion). Those board differences are not a handoff
failure or a frame-identical comparison. Lighting deliberately rises during the
post-Confirm sequence, so board brightness differences are expected.

Tracked phase pairs: Docs/Previews/High-review-first-kept-end.png and
High-review-first-kept-hand.png; High-review-second-coin-end.png and
High-review-second-coin-hand.png. All seven captures remain in this chat's local
outputs directory. Prior flip/kept/reflow captures and numeric projection/endpoint
tests are in Moving-card-layering.md; those tests were not rerun for this
review-only checkpoint.

The original dark-card fault is no longer apparent in these samples. Card fronts
and returned hand cards stay distinct from the dim board. No obvious snap, duplicate
card or flash appears across the sampled boundaries. Small raster/edge differences
between offscreen and direct UI remain possible. Original source hand geometry,
full lighting, intro/result text and replacement sequences remain incomplete;
this is not exact Hearthstone parity or user visual signoff. No matching original
game video was available to certify speed, smoothness or pixel equivalence.

Next recommendation: Ultra for a targeted direct-versus-offscreen translucent
edge/coverage comparison. Straight-alpha accumulation is a known mathematical
compatibility limitation, not a newly proven visible defect in this review. Make
corrections only with measured/source support; do not guess brightness or offsets.

Cleanup verified: menu returned, TimeScale1, temporary viewport removed, safe
prior FullHD restored, Play stopped, auto-tick off. HearthstoneTable clean14roots;
current Console0errors0warnings. No fixture saved, diagnostics cleared, build,
full match, audio-listening or performance claim.
