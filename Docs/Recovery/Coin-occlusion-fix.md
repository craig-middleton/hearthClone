# Physical Coin obscuring the fourth mulligan card

Craig reported the fourth card's name/details were covered during selection. A
fresh normal second-player opening at1920x1080 reproduced it at dealage7.507s.
The fourth card centre was(1480.18,577.98), while the physical Coin body centre was
(1472.20,526.28). Menu rebuild checkpointad7d0df had preserved this existing match
presentation bug; the menu changes did not alter these source poses.

## Source-backed correction

The source physical Coin is behind the fourth regular card after settling. Every
settled body vertex has source camera depth19.321..19.653, whereas fourth-card
corners are16.668..16.868. Its original compiled shaders use LEqual, not Always.
The separate UI Coin surface had been placed above the mulligan card panel, losing
that occlusion. See Coin-overlap-source.md for installed-bundle/CAB/hash/pass-state
provenance, original clip lifetime, vertex projection and source semantic boundary.
That audit describes the baseline before this repair; old line numbers refer to it.

NativeOpeningSequence now lowers the friendly-second physical Coin surface behind
mulligan cards starting at source BonusDealAge4.47s. By then its original body clip
has settled and the bonus fourth card begins arriving. Initial elevated/spinning
Coin order stays unchanged. Source positions, scale, camera, clips/curves, timing,
particles, sounds and model card identities are unchanged. Coin is not deleted or
hidden early; it remains physically present behind the card.

The lower order remains through the kept-card exit, avoiding a Coin flash when
Confirm is clicked. Once the distinct Coin-card Summon is created, its original
surface order above BOTH the mulligan panel and moving Coin-card capture is restored. First-player branch and menu/reset return to the prior
order. The helper compares relative sibling order before moving, so it does not
oscillate on consecutive frames. No new geometry, art, motion or camera tuning.

## Actual image proof

Four actual1920x1080 source=screen captures from one paused normal second-player
selection. No card/deck/health/mana injection or source pose changes. The controlled
region is screen-bottom-origin x1365/y407/width228/height195 (44,460 pixels), inside
the fourth card's name/details area.

- Correct layer versus same Coin surface tinted fully transparent:0 changed RGB
  pixels, maximum difference0.
- Temporary foreground Canvas control reproducing the bad overlay:30,876 changed
  RGB pixels, maximum channel difference245.
- Removing that disposable Canvas/restoring normal order:0 changed pixels.

The temporary sorting Canvas and transparent tint were removed/restored before
further tests; no fixture saved. Final capture: Docs/Previews/Mulligan-Coin-fixed.png.
Controls/coordinates are in Coin-occlusion-pixel-proof.json. The 640-vertex source
depth proof is independent of those image comparisons.

VerifyCoinSurfaceOrder passed initialflip, settled-second source depth/ordering,
paused stability without pose/scale/projection changes, no foreground flash at
Confirm, later Summon order, menu/GPU reset and unchanged first-player order.
VerifyOriginalOpening and VerifyKeptMulliganTransition final results are recorded
in HANDOFF.md. The kept verifier now waits for source menu ready/leave transitions;
its match assertions are unchanged. Broader shader/art/intro and realtime original
client equivalence remain open; this fixes the reported card obstruction only.

High is appropriate for this review and narrow layer repair. Before further complex
menu/cover/page-turn/shader reconstruction, recommend Ultra and pause as usual.
