# Persistent Confirm label regression — 4 December2026

The large centred Confirm on allscreens was an orphaned EDITOR authoring canvas,
not the real mulligan control. A failed glyph-bake assertion exited before its
DestroyImmediate. Its root HideFlags.DontSave lets it survive scene changes; the
childTMP text stayed active in a sceneNULL canvas at screencentre. Previoustests
checked only the actual button/actor lifecycle and missed that independentcanvas.

Removed exactly1matching ownedcanvas from the liveEditor without resetting the
user's match. Resources.FindObjectsOfTypeAll<TMP_Text> then found0Confirm labels;
realConfirm presenter/actor were correctlyinactive. Secondrepair wasidempotent0.
Actuallivegame capture inspected with no centredlabel. No scene/asset changes or
currentgame navigation were required; menu/deck screens were not freshly navigated.

InstallNativeMulliganConfirm now destroys its temporarycanvas in finally, including
when glyph generation throws. Corrected installer dry-run compilation passed.
CleanupMulliganConfirmPreview is a narrow repair for already-open affectedEditors:
matching ownedrootname +DontSave +expectedglyphchild only. It doesnot remove the
realbutton, fontassets or arbitraryUI. No game runtime changes. Sourcebuttonposition
and appearance still require Craig's visualreview; this hotfix addresses the leak.
