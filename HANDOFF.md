# HearthClone — rolling handoff

16 December 2026. Classic main menu box and drawer only. Use `git log -1`
for this checkpoint on main. Previous baseline c4b4928. Craig switched to
Ultra for the rebuild. Stop after the push. Recommend **High** for visual
review, then pause and recommend Ultra before any complex reconstruction.
Craig controls the setting. Replace this document in every main commit.

## What changed

Craig's 600px-Main_menu.jpg replaces the modern hub as the visual target.
The disk now reads Play, Solo Adventures, The Arena and Tavern Brawl on
four original light faces. The V2 drawer includes Open Packs, zero counter
and My Collection with the existing Shop coin and QuestLog medallion beside it.
Only Play and My Collection have actions. The other controls and count are
presentation only. Existing game logic, saves, scene and deck editor untouched.

- Tools/PrepareNativeMenu.py and SourceManifest.json record the additional
  original V2 prefab, three meshes and the separate desktop PC atlas. The
  prefab and meshes are from Box-complete-source, shared mesh bundle. The
  matching button UVs use TheBox_Catchup_PC from the desktop Texture2D export.
  These five files and their metadata are included. The complete source
  dumps, reference JPEG and Unity installation are external.
- Tools/InstallNativeStartup.cs updates MenuSequence in clean Edit mode.
  It bakes the collection face vertices and binds the tray, coin, disk
  materials, source enabled colour and a menu-local Belwe outline preset.
  NativeMenuPresentation.BindClassicHub and BindClassicDrawer mount the
  meshes on the existing drawer, disable the duplicate controls and move
  the collection click area. The original camera and movement curves remain.
  This change required no scene reinstall.
- The earlier captions use the supplied screenshot as the English wording
  reference. Lettering, framing and medallion placement are visual fits.
  The compatibility lighting is brighter than the JPEG, and the background
  cloth and small details differ. No screenshot texture is used in game.

## Verification and limits

- In a separate output directory, the preparation script resolved 149
  assets with no missing references. The five new assets and metadata
  matched exactly. All 144 prior source records were preserved.
- Fresh Play at 1920 × 1080 passed Tools/VerifyNativeStartup.cs and a
  separate Tools/VerifyNativeMenu.cs run. Checked 27 startup slots, 24
  retained surfaces, the disk text during the drawer bounce, input gates,
  both sides of the new target, retired target, cancellation, collection
  and match entry and return. The menu verifier also passed at 1200 × 750.
- Tools/VerifyMenuContentHandoffs.cs passed at 1920 × 1080 including
  repeated returns, transition phases, cleanup and unchanged saved bytes.
  No full match, standalone build or game service integration tested.
- [Before and after](Docs/Previews/Classic-box-comparison.png) shows
  1200 × 750 live Game View captures. Local frames and transition samples
  are in this chat's outputs/Classic-box. Also checked Full HD and 1200 × 900.
  Restored the prior viewport and clock. Unity stopped on a clean
  HearthstoneTable with 15 roots, auto tick off, no warnings or errors.

## Next boundary

Wait for Craig's High visual review of the classic box. Compare disk and
drawer placement against the supplied reference and review the opening
and return at normal speed. See NativeMenuPresentation.cs and
Tools/InstallNativeStartup.cs if a specific correction is requested.
No new modes or other frontend work started.

## Excluded local work

All 11 pre-existing files remain outside this checkpoint. Preserve
Deck_25_mesh.mat, Deck_50_mesh.mat and Deck_75_mesh.mat under RecoveredDecks,
Assets/_Recovery.meta, ProjectSettings/TimeManager.asset,
Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader
and its meta, NativeCollectionTurnLibrary.cs and its meta, and
Tools/InstallNativeCollectionTurns.cs. Their SHA-256 checks passed.
