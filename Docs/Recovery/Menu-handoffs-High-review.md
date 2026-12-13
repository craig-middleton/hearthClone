# High visual review of content handoffs — 13 December 2026

Reviewed pushed implementation1c95b19. This is a review checkpoint with no production,
scene, prefab, art or motion changes. The source camera/geometry repairs improve the
presentation but do not establish a complete original frontend.

## Samples and findings

Twelve fresh actual source=screen images:1240x700 and1200x900, each with OPEN.2s,
lateOPEN.950000s, populated settled collection, page2, return.2s and settled hub.
Temporary captureDeltaTime.05 and frozen scaled time were used for static samples.
Collection shows five UNSAVED draft cards; no Save clicked. Samples do not certify
real-time speed, audio, performance or exact live-client equivalence.

| Result | Observation | Consequence / next work |
| --- | --- | --- |
| Improved | Original book/tray remain behind doors in both directions | Original world geometry is no longer an empty interior. Keep repaired source state order. |
| Improved | Narrow collection fills vertically; all eight cards remain visible | Preserve fixed desktop FOV and normal source bones. Outer wood is cropped at4:3, with functional controls retained. |
| Unfinished, priority1 | LateOPEN.95s still shows a bare page; settled view adds all card faces, heading, counts, button labels and rows. Return removes those immediately | Recover original CardVisual/page capture/material pipeline. Current overlay cannot be occluded by doors; no timing tweak or invented fade is warranted. |
| Unfinished, priority1 | Return.2s exposes broad rectangular black bands above/below book, especially1200x900 | Earlier description as small borders understated this phase. Audit original backdrop/occlusion/material/compositor setup. Source geometry behind doors alone does not complete the transition. No missing art dependency or precise cause proven by this review. |
| Unfinished, priority2 | Both page arrows remain visible in transition preview; page1 later hides left arrow | Preview retains stale arrow/page state from page2 until settled Render. Prepare current destination page/control state before exposing preview; retain source presentation, do not simply paint over arrows. |
| Unfinished | Page2 replaces all eight faces immediately | Original page-turn capture/rig pipeline remains unbound. No replacement motion added. |
| Unfinished | Clear/count footer overlaps visually; bright portrait art interferes with white row names | Recover original footer/text metrics, portrait gradient/mask/material behavior. Source-anchored controls remain functional. |
| Unfinished | Hub has blank mode slots, small low My Collection label and incomplete surface/effect richness | Source labels/material/effects and missing Play selector still require recovery. |

## Camera and interaction checks

A separate live camera check recorded three world-anchor projections using the menu
camera at the complete source OPEN bone, then compared them with the active settled
collection camera. Maximum error0pixels at1240x700 and1200x900. This addresses the
actual handoff, not every moving vertex or all frames. An initial comparison with
an inactive camera had stale cached aspect values and was not treated as evidence
of a visible jump; the live check supersedes that diagnostic.

VerifyNativeCollection was rerun for actual1240x700/1200x900 control bounds/raycasts,
page navigation, row removal/aspect, camera lifecycle and unchanged saved preference
bytes. Prior1c95b19 startup, handoff-cancellation, frontend/save/composition/opening
results remain previous-checkpoint evidence; those full suites were not rerun for
a documentation-only review. No new production compile was necessary.

Final HearthstoneTable clean15roots, Play stopped, auto-tick off, TimeScale1,
captureDeltaTime0, selected1920x1080 restored, temporary sizes removed and Console
ground truth0errors0warnings without clearing. Unsaved fixtures discarded. No source reconstruction
or visual defect correction was attempted in this High review.

## Next boundary

Recommend ULTRA and pause. First audit/recover the original CardVisual/page capture
and backdrop/material dependencies, including preparation of current page/control
state, then original cover/page-turn behavior. Play/deck-selection remains in scope
and follows this transition work. CollectionBookCover is still not located in the
current export; absence from the installation is not established. High is appropriate
again for visual review after the next reconstruction.

![Late OPEN bare page](../Previews/Menu-review-late-open.png)

![Populated narrow collection](../Previews/Menu-review-populated.png)

![Black bands on return](../Previews/Menu-review-return.png)
