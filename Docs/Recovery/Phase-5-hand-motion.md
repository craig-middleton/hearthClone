# Phase 5 batch 16A · Hand interaction

1 January 2027 · Baseline `1053b3b` · [Roadmap](../ROADMAP.md) · [Presentation plan](Phase-5-presentation.md)

[Watch the matched comparison](../Previews/Phase-5-16A-comparison.mp4). The left side shows 15B and the right side shows 16A. The white diamond marks the scripted pointer. Scrub around 4.0 s to see the grip and around 5.3 s to see the cancelled return.

## What changed

The baseline showed two faces of the same Arcane Missiles during a drag. The moving copy discarded the fan rotation and scale, centred on the pointer and disappeared on cancellation. The hand also received only one exit event when a pointer crossed a card edge. Ignoring that event inside the padded margin could leave the card raised indefinitely.

- [HandFanLayout](../../Assets/_Project/Scripts/UI/HandFanLayout.cs) remembers the entry footprint and the moving padded rectangle. A deferred exit clears when the pointer leaves both. Re-entry, a new hover, pickup or a rebuilt hand discards the pending exit. The entry footprint protects the upper manual hand when the entire face moves away from a stationary pointer.
- [CardView](../../Assets/_Project/Scripts/UI/CardView.cs) keeps the accepted copy and its original slot alive for the resolver. The root Canvas visual inherits the current world pose. The source temporarily loses visibility and interaction. The local grip follows the raw pointer through the scale transition even when the pointer stops. Neither copy intercepts the drop.
- On release the held visual deactivates, the fan unlocks and the existing CanvasGroup settings return. The resolver sees the live hand position and unmodified pointer. A successful play retires the view. A deferred minion target keeps the same hand transform. When a cancelled or rejected card remains eligible in the same fan, the view begins at the last visible pose and settles into its own slot.
- The returning card ignores board clicks and suppresses its hand outline during the initial scale and tilt transition. It uses the existing hover-exit ordering delay so its overlap settles while moving. Another card can be picked up immediately. Escape, right-click, expiry, focus loss and view deactivation clear the accepted gesture and stale releases cannot spend mana.

## Motion evidence and limits

The local [draw audit](ORIGINAL_CARD_MOTION.md) documents the earlier November build and existing interpolation helpers. The installed assemblies inspected for 16A have different hashes. The inspection used read-only metadata and IL. Client binaries, decompiled output and local paths remain outside this change.

| Current assembly | SHA-256 |
| --- | --- |
| Assembly-CSharp.dll | `65e8b8e52c0cf9a62da3c9e649dfd470dbb3b1d64ba9f2fe772245b7e9b60b88` |
| Blizzard.T5.iTween.dll | `0a781fedab3027846561de1e677feb82233ab2f2b163cbc305897518416949cd` |

| Evidence | Application to the UI hand |
| --- | --- |
| `ZoneHand.GetCardScale` at `0030–003f` and `InputManager.GrabCard` at `0049` and `0135–013a` | The desktop friendly hand uses 0.62 and an ordinary pickup uses 0.70 over 0.2 s. Apply their ratio to the resting UI scale. The play-zone value is a different branch. |
| `InputManager.PositionHeldCard` and `DragRotator.Awake` | Follow the pointer directly and start in the captured pose. The UI grip offset preserves the selected point. Keep the starting angle. Velocity-dependent rotation and shadow settings have no verified binding here. |
| `DropCanceledHeldCard`, `ReturnHeldCardToHand` and `ZoneHand.FocusCard` at `0242–0270` and `0738–0773` | The ordinary desktop return uses 0.5 s for movement and 0.25 s for rotation and scale. The shorter position branch belongs to hand enlargement. |
| `iTween.Defaults` and [NativeCardMotionMath](../../Assets/_Project/Scripts/UI/NativeCardMotionMath.cs) | Exponential ease-out, shortest-axis rotation and exact endpoint poses. |

HearthstoneTable retains its existing hover lift, scale, neighbour spread, tilt, damping and overlap delay. The scene and prefab are unchanged. The UI grip, two-seat adaptation and overlap handling are compatibility choices. This pass leaves draw paths, successful placement, targeting graphics, audio, gameplay and saves unchanged.

## Verification

The isolated Linux comparison uses the same manual six-card setup and scripted EventSystem inputs on each side. After the normal opening and mulligan, the capture replaces the test hand and starts at eight mana. Each side has 371 frames at 1240 × 700 with a fixed 30 Hz simulation. The sequence includes a hover sweep, cancelled Arcane Missiles with a late release, an invalid Frost Nova drop and an accepted Wisp play. The two rejected actions leave six cards and eight mana. Wisp leaves five cards, eight mana and one minion.

The recordings demonstrate pose and input transitions at a controlled step. They do not measure frame pacing, physical mouse latency or audio. Frame pacing remains batch 18.

### Isolated checks

Unity 6000.7.1f1 used copies of the project, disposable company and product names, and separate editor and player configuration directories. The real project was never opened for verification.

- The first Editor pass completed 11 checks covering drag input, native cards, both hand layouts, outlines, deferred minion targeting, shared aiming, placement, turn expiry, moving-card projection, Arcane Intellect draws and kept-card transitions for both starters.
- After refining overlap timing and adding the stationary entry footprint, the final Editor pass completed five focused checks. [Hand motion](../../Tools/VerifyHandMotion.cs) covers 1–10 cards, repeated definitions, mirrored tilt, a competing pointer, padded exit, stationary upper hover, off-centre grip, drop origin, restoration of previous CanvasGroup settings and settling order. [Drag input](../../Tools/VerifyCardDragInput.cs) includes focus loss and deactivation. [Native cards](../../Tools/VerifyNativeCards.cs) compares all four pickup corners. [Hand bounds](../../Tools/VerifyNativeCardLayout.cs) and [spell targeting](../../Tools/VerifySharedTargeting.cs) also passed.
- The existing Unity Search startup exception and Linux ComputeBuffer disposal warnings recurred. No full-match, performance or listening review was performed.

### Next review

16B should compare retained identities across hand-size changes, the final moving card against the first visible fan frame and consecutive draw arrivals. Check both hands, opening Coin reservation, concealment and interruption before changing [HandDisplay](../../Assets/_Project/Scripts/UI/HandDisplay.cs) or [NativeCardDrawPresentation](../../Assets/_Project/Scripts/UI/NativeCardDrawPresentation.cs). Placement and summon continuity stay in 16C.
