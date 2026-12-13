> 13 December update: source scene order and desktop camera behavior supersede the
> original transition/aspect adapter below. See [content handoffs](Menu-content-handoffs.md).

# Startup, hub and collection rebuild — 12 December 2026

Craig's new priority replaces the translucent card-edge investigation. Scope is the
startup intro, main menu, collection/deck presentation, buttons and transitions.
Original installed/Desktop assets only. No generated art, replacement motion,
full-board image overlay or change to the repaired match renderer is authorized.

## Audit and source evidence

The earlier frontend played only StartOfGame_BoxCameraPerspective, forced an
already-open drawer, repurposed a second mode button for Choose Deck and used a
stretched Mercenaries Lettuce_Collections_Page for collection. Existing functional
checks established navigation, not resemblance to the original collection.

Original TheBox metadata and inspected client IL distinguish STARTUP, HUB,
HUB_WITH_DRAWER and OPEN. Startup_Hub keeps the doors closed and logo hidden; its
camera/haze and source light fade run concurrently. The spell has a .5s light fade
and 5s wait; the camera clip is 4.983333s. The real login/download readiness callback
subsequently requests HUB_WITH_DRAWER independently. Our local ready adapter waits
for the source startup spell before requesting that state. This is an explicit
local policy, not a recovered fixed network-ready delay.

OPEN is the leave-hub state. Source doors rotate left -180/right +180 in .35s
(easeInQuad); camera moves .7s (easeOutCubic); disk waits .1s then rotates .17s
(easeInQuad); drawer takes 1s (linear close, easeOutBounce open). Bone positions
are sampled in world space, preserving the TheBox root scale9.876499. Source sounds
are selected through active SoundDef fields, which override dormant OneShotClip
values. The safe runtime samples explicit channels and does not execute source
AnimationClip events, Animation players, original MonoBehaviours or assemblies.

A separate installed *_cm_* bundle family had never been exported. Loading its
complete CAB dependency closure recovered the actual CollectionManager,
CollectionPage, BookBack, DeckTray, PagingArrow and DeckCardBarNew geometry. The
narrow imported closure now has217 assets and zero unresolved selected visual GUID
references. The complete260-bundle export and original bundle copies remain outside
Git, under this chat's work/Collection-source. SourceManifest.json records file
hashes, original GUIDs, copied/reused paths and the exact export root.

CollectionManager's original root pose and every nested source mesh/UV/transform
are retained under a translated stage. Collection uses a separate copy of the
source open-box background/camera; menu and collection world roots are mutually
exclusive. Source desktop layout is4x2, scale.73, column spacing1.65, row spacing2.6;
CollectiblePageDisplay.GetCollectionCardVisual supplies slot math. Current page
position(0,.25,0) comes from BookPageManager's static initializer. Original scroll
bounds, label rectangles and arrow bones anchor the UI. The existing native UI card
renderer remains an adapter; the collection's original dynamic CardVisual actor,
lighting and page compositor are not certified by this projection.

## Installed behavior

NativeMenuLibrary stores source states, clips, sound bindings and rig paths.
NativeMenuPresentation owns closed startup, ready drawer, source OPEN leave and
source return. NativeMenuButton uses the original large-button hover clip, press
pose and source pointer sounds. Source material swaps/highlight kernel remain open.
The primary action remains Play with the chosen/random thirty-card deck; collection
is bound to the original drawer. Unsupported additional mode slots have no routes.

FrontEndController gates public actions as well as UI buttons. A destination runs
only after the source leave completes. Generation invalidation prevents a canceled
callback from starting a game. ShowMenu still cancels/reset all match presentation.
The save key HearthClone.SelectedDeck.v1, stable CardData.name IDs, JSON shape,
validation, load behavior and exact chosen composition are unchanged.

NativeCollectionPresentation projects source card slots, source input bounds and
labels. GridLayoutGroup is disabled. Collection-only entry/list prefabs were updated;
TableCard.prefab and match face/fan/mulligan/board/shader code were not edited.
NativeCollectionBar retains the original row mesh/UVs/vertex colors and fits its
aspect to the scroll width. Page arrows switch existing eight-card pages. No
fabricated page-turn animation was added. Clear, removal, Save Deck and Back remain
available; gameplay still starts through the existing StartNewGame(savedDeck).

## Remaining source dependencies / limits

- Source exported shaders are placeholders. Existing unlit/multiply compatibility
  bindings retain paint but do not reproduce lit surface response, gloss, bloom,
  highlight/mask/scrolling shaders or the original compositor. Unsupported layers
  are disabled/transparent. Startup haze channels/light/mote settings are retained,
  but the unsupported visible haze/particles are not a completed original effect.
- CollectionBookCover is a dynamic string AssetReference and is absent from the
  current export. Its cover-open sequence is not installed. This does not prove
  that it is absent from the installed game; its bundle still needs locating.
- PageTurnLeft/Right original clips and rig are recovered, but source offscreen
  front/back-page capture, skinning/material kernels and runtime render orchestration
  are not bound. Page changes are immediate, with no invented motion.
- Original UberText metrics/rasterization, class tabs/search/crafting/other modes,
  multi-deck collection management, original scene streaming/readiness and audio
  mixer/ducking remain unsupported. Source labels are projected TMP compatibility.
- High visual review is required. Functional checks do not certify current-client
  visual equivalence, real-time sequence speed, audio listening, performance or a
  standalone build. Keep Ultra for the next complex dependency reconstruction.

## Reproduction / verification

Tools/PrepareNativeMenu.py targets the existing external Box-complete-source export;
it preserves existing copied material shader bindings. Tools/PrepareNativeCollection.py
requires --source pointing at a complete original export. Never execute source
client assemblies. In clean stopped Edit, compile production, then run
InstallNativeMenu followed by InstallNativeCollection. Reinstalling the menu alone
does not rebuild the separate collection background snapshot.

VerifyNativeMenu covers startup clock/pause, source projection and raycasts, leave
clock/pause, geometry/camera movement, direct/conflicting actions, canceled callbacks,
menu/collection/match lifetime and no startup replay. VerifyNativeCollection covers
actual card/row/arrow/back/clear raycasts, original geometry, source row aspect,
page navigation, listeners/client-script exclusion, camera/root cleanup and unchanged
saved preferences. VerifyFrontEnd covers save/load exact composition and restores
exact original preference presence/bytes even on failure. Their actual final run
results and preservation checks are recorded in HANDOFF.md.

Additional limits: the source aspect-dependent alternate camera bones are retained
but their original interpolation is not bound; the existing Expand/FOV viewport
adapter remains. Deck-row portrait geometry now consumes existing source card art;
its original gradient/mask shader remains a compatibility gap. Source header/text
rectangles are retained, but source font anchor/raster metrics are adapted. Empty
unsupported hub slots remain decoration; no unavailable mode implementation is
claimed. Review images are actual1920x1080 Game-view captures. The collection image
shows a temporary five-card unsaved draft, discarded on stop; no saved composition
was changed by that preview.
