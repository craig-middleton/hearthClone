# Original collection content handoffs — 13 December 2026

The High review found a black void beneath opening/closing doors and large black
margins in the 1200x900 collection. This checkpoint corrects recovered scene order
and desktop camera behavior using existing original assets; it does not complete
the collection cover, card compositor, source shaders or Play selector.

## Source and implementation

Exact original IL and prefab receipts are in Menu-transition-source. The installed
Assembly-CSharp is read as data with our own Mono.Cecil inspector, never executed.

Original SceneMgr closes the box before scene replacement, waits for all changed
box parts, loads CollectionManager, waits CollectibleDisplay.IsReady, then waits
its source .15s loaded delay before requesting OPEN. LOADING ignores drawer and
camera: from HUB_WITH_DRAWER only the disk changes, .1s delay + .17s rotation.
OPEN then moves doors .35s, camera .7s and desktop drawer 1s; the disk is already
loading and is not replayed. No loading fade exists for hub/collection.

NativeMenuPresentation follows those stages. Local preparation exposes existing
original CollectionManager/page/tray geometry; its synchronous readiness is an
explicit adapter for the real streamed CardVisual assets. Collection UI only becomes
active after OPEN finishes. On return the original geometry stays alive until all
HUB_WITH_DRAWER motion finishes, matching source unload order. Generation checks,
cancellation and parent disable release the retained external world root. Direct
Add/Remove/Save/Clear/paging also reject hidden/transitioning collection actions.

The collection's copied TheBox and camera are disabled during preview. Only the
menu's original box/camera render the collection world geometry beneath the doors.
After completion ownership switches to the settled collection background/camera.
A callback attaches to the existing return, avoiding duplicate transition sounds.

Desktop BoxCamera uses ordinary state bones and serialized vertical FOV20.7.
Alternate min/extra-wide bones are phone-only. Managed setter searches found no
menu FOV adjustment. The custom 16:9 Expand policy raised FOV to27.37146 at4:3,
shrinking the book; it is removed from menu and collection. No source transform,
art, UV, motion curve or replacement backdrop was adjusted. Desktop TableTop
geometry/material/paint already exists; no missing backside art was established.

## Explicit remaining dependencies

Cards, row labels and header text still use screen-space overlay compatibility.
They cannot be correctly occluded by world-space doors. They remain hidden during
motion rather than drawing over the doors. Consequently the transitioning book
shows its original page/tray meshes without the final card/text contents. Recover
the source CardVisual/offscreen page capture/material pipeline to complete that
presentation; no fake screenshot, plate or invented motion was supplied.

CollectionBookCover has not been located in the current export; this does not prove
absence from the installation. Source page-turn clips/rig exist but their capture
pipeline is still unbound. Main-menu labels, original masks/gradients/highlights/
haze/lighting, and a separate Play/deck-selection presentation remain incomplete.
Play still enters the existing match after its previous OPEN sequence; no early
match start was added to fill its missing selector. Saved deck key/JSON/IDs,
composition and match/mulligan/moving-card production code are unchanged.

## Verification

Fresh production compilation passed. VerifyMenuContentHandoffs passed at actual
1240x700 and1200x900: loading/ready/OPEN/return content order, pause, ignored loading
camera/drawer, single source camera, hidden overlay/input, direct mutation locks,
cancellation in every entry phase, repeated return, parent disable and saved bytes.
The first fixture runs exposed a broad camera-mask count and a one-frame pause
assumption, both corrected in the verifier; a cold first-start readiness timeout
was not counted as a pass. The existing menu deadline was extended for the added
source loading/readiness stages. Production timing was not shortened for tests.

Final VerifyNativeMenu passed at1200x900, then from fresh FullHD Play with actual
startup movement/pause observed. VerifyNativeCollection passed at1240x700 and
1200x900, including explicit on-screen control-centre bounds plus real card/row/
arrow/back/clear raycasts. VerifyFrontEnd passed copy/count/removal, exact saved
composition/load/no-rewrite, actual opening/kept cards and fresh-match reset; it
restored exact original preference presence/bytes. All final verifier diagnostics
were empty. Broader old match suites were not rerun for frontend-only changes.

Six actual source=screen captures were inspected:1240x700 ready(.1s), OPEN(.3s),
settled collection, return(.3s), settled hub;1200x900 settled collection. Sampling
used temporary captureDeltaTime .1 and frozen scaled time, restored to0/TimeScale1
afterward. These are static phase proofs, not real-time speed/performance/audio or
current-client pixel-equivalence certification. Empty draft shown; no preview save.
The book/tray visibly replace the previous empty interior; large narrow top/bottom
margins disappear. Transitional pages lack overlay cards/text as disclosed above;
small black border areas and cramped footer remain. Three tracked images below;
all six plus a user-facing report live in this chat outputs/Frontend-source-handoffs.

Final HearthstoneTable clean15roots, Play stopped, auto-tick off, prior safeFullHD
restored, temporary sizes removed, Console ground truth0errors0warnings without
manual clearing. Authoring installers were exercised, then generated scene/row ID
churn was removed: final scene edit is only the new collection background reference.
Shared TableCard/row prefabs, match/core/mulligan/moving-card production code and the
four unrelated files are unchanged in this checkpoint.

![Original collection beneath opening doors](../Previews/Menu-content-leave.png)

![Retained collection beneath closing doors](../Previews/Menu-content-return.png)

![Source desktop FOV at1200x900](../Previews/Menu-content-narrow.png)
