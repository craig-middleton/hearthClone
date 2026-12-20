# HearthClone — rolling handoff

20 December 2026. Use `git log -1` for the containing main checkpoint.
Previous baseline 360c86e. Craig requested Ultra for My Collection step 1
only. Stop after push. Recommend High for the My Decks visual review and
wait for Craig before further changes. Replace this file in every main commit.

## Completed

[Unity before and after](Docs/Previews/Collection-My-Decks.png). My Collection
opens My Decks with the real deck count, gold portrait tiles, New Deck and
empty slots. Selecting a tile edits a draft. Clear Deck clears only the draft.
Back discards it and returns to the browser. Save Deck stores and selects the
30 cards for Play and returns to the hub. Existing single-deck saves still
load without rewriting. New decks append up to the reference limit of 27.

FrontEndController owns navigation and persistence. NativeCollectionPresentation
and NativeCollectionWorldContent share the projected tray. DeckTiles.prefab
uses original mesh data, the existing Mage portrait, button and lettering,
and three PNGs from the local export. Tools/InstallCollectionDecks.cs can
rebuild it with the external AssetBundles folder described in PROJECT_HISTORY.
HearthstoneTable has one new prefab reference. No gameplay, card, opening,
mulligan, class, search or filter changes.

## Verification and limits

- VerifyNativeCollection passed at 1240 × 700 and 1200 × 900. Verified tile
  alignment and raycasts, empty slots, editor navigation, cancellation,
  copies, bars, scrolling, filters and all 26 cards. VerifyMenuContentHandoffs
  passed at 1920 × 1080 including the door and camera transitions.
- VerifyFrontEnd passed including a second deck, editing, reloading, switching
  both ways, exact selected match composition and a fresh second opening.
  Allow at least 100 seconds for this fixture. It restores PlayerPrefs in
  finally. Verified the original single 30-card preference byte for byte.
- Temporary in-memory test covered 0, 8 and 27 decks, scrolling, last-tile
  input and capacity. No full match, standalone build or physical-input test.
  Unity stopped in clean HearthstoneTable, 15 roots, auto tick off, original
  Full HD size restored, Console zero errors and warnings.
- For High review compare the saved Mage tile, gold outlines, New Deck and
  count with Craig's screenshot. All decks use the project's one player
  portrait and automatic names. Renaming, deleting and a class picker are
  outside this pass. This is a compatibility projection. Exact original
  lighting and animations are unverified. No invented motion.
- Full captures in the chat's outputs/My-Decks, temporary probes, Unity
  installation and recovery export remain external. The tracked comparison
  and baked assets are in this commit. Verify remote status with Git.

## Local exclusions

Preserve 14 unrelated files. BelweStats.mat, FranklinRules.mat,
MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat,
Assets/_Recovery.meta, ProjectSettings/TimeManager.asset,
Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader
and meta, NativeCollectionTurnLibrary.cs and meta, and
Tools/InstallNativeCollectionTurns.cs remain outside the commit.
