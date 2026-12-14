# HearthClone — rolling handoff

14 December 2026 · Collection visibility during door transitions

Use `git log -1` to identify this checkpoint. The previous review was 3bae4b6.
Craig authorised steps 1 and 2 only. Finish the existing prototype, verify it,
show matched frames, commit and push on main, then stop. No further agents or
reconstruction in this pass. Craig also reports that the opening graphics still
look unlike the game. This checkpoint leaves startup and the main hub untouched.

## Included here

- FrontEndController prepares page one, the current saved draft and correct
  arrows before OPEN. The input overlay stays off during movement.
- NativeCollectionPresentation and NativeCollectionWorldContent draw the
  project's existing card layers, text and row graphics on world canvases.
  Door geometry occludes them. The same page survives the camera switch.
  The transparent overlay handles input once settled. Layout updates are
  batched, scrolling moves existing rows, and return or cancellation releases
  the copies. No new art, motion, scene, prefab, match or save format changes.
- The Back and Save Deck labels use the original ButtonText transforms.
  Clear retains CountLabelText bounds and uses the adjacent Done label depth
  to clear the bevel. Tray rows draw at the count text depth. These are
  compatibility choices. The original offscreen page renderer remains unbound.

## Checks and evidence

- Actual Unity Game views at 1240×700, 0.20 seconds into each direction.
  [Opening before](Docs/Previews/Collection-open-before.png) and
  [after](Docs/Previews/Collection-open-after.png) show the prepared first page.
  [Return before](Docs/Previews/Collection-return-before.png) and
  [after](Docs/Previews/Collection-return-after.png) show page two with five
  unsaved rows. The baseline comes from the previous High review. Black bands,
  low contrast on some rows and small footer text remain visible.
- Tools/VerifyNativeCollection.cs passed at 1240×700 and 1200×900 after
  correcting a roughly three-pixel tray projection error. It checks live
  graphics, card and row alignment, raycasts, scrolling, removal, clearing,
  navigation, camera ownership and unchanged preference bytes.
- Tools/VerifyMenuContentHandoffs.cs passed at 1240×700 on the final code.
  It checked pause, camera switch, same-frame draft and page changes, arrow
  reset, input locks, cancellation, repeated return, disable and saved bytes.
- Tools/VerifyFrontEnd.cs passed. The test saved and reloaded a 30-card deck,
  confirmed the exact composition in a match through mulligan and a new game,
  and restored original preference presence and bytes. No full gameplay suite
  or standalone player build in this pass. Saved key HearthClone.SelectedDeck.v1
  and stable CardData.name IDs remain unchanged.
- Unity HearthstoneTable stopped, clean, 15 roots. Auto-tick off, time scale 1,
  capture delta 0, previous Game view restored and temporary sizes removed.
  Zero console errors. The Editor logged repeated Game view size reduction
  warnings. The console was not manually cleared.

## Pending, excluded and external

Craig last requested Ultra for recovery. Only Craig can change that setting.
High is appropriate for visual review. Pause before further complex work and
recommend Ultra. If authorised, compare the actual startup sequence against
Craig's reference, beginning with NativeMenuPresentation.cs,
NativeMenuSourceConfiguration.cs and Docs/Recovery/Menu-rebuild.md. Identify
missing source dependencies before changes. No substitutes for missing art
or motion. The backdrop, cover, page turns and Play selector remain separate.
Keep the Coin repair eb46eef, moving-card layering, mulligan and match intact.

Unfinished page-turn files remain local and excluded. These are
NativeCollectionTurnLibrary.cs and SourceCollectionPageTurn.shader with their
meta files, and Tools/InstallNativeCollectionTurns.cs. No runner or library
wired into the scene. Preserve the pre-existing ProjectSettings/TimeManager.asset
reserialization and the four unrelated files excluded from this commit.

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

The chat workspace holds local recovery evidence under work/Collection-source,
work/compositor-source, work/depth-card-adapter and work/backdrop-recovery.
The full exports, installed game and open Editor are external to GitHub.
Serialize calls through Tools/editor_api.py and keep its token private.
Do not edit Assets during Play. If rebuilding a clean scene, InstallNativeMenu
precedes InstallNativeCollection. Keep the rolling handoff in each main commit
and verify the remote after pushing.
