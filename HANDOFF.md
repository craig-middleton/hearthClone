# HearthClone — rolling handoff

21 December 2026. Use `git log -1` for this main checkpoint. Previous main was `2296e44`. Overwrite this single file in each main commit.

## Phase 1 remediation batch 3

[Review P1.2](Docs/Recovery/Phase-1-code-review.md) and the [roadmap](Docs/ROADMAP.md) guide this checkpoint. All 26 active collectibles have a unique permanent CardData.deckId and a frozen legacyDeckName, including the 15 unmapped prototypes. Preserve both through renames and future source mapping. The separate Coin is outside the constructed pool. [Project history](PROJECT_HISTORY.md) records the authoring rules.

[DeckArchive](Assets/_Project/Scripts/Cards/DeckArchive.cs) reads the original single and multi-deck formats. [FrontEndController](Assets/_Project/Scripts/UI/FrontEndController.cs) writes `HearthClone.SelectedDeck.v2` only on explicit Save Deck. The v1 key and its recovery value are preserved. v2 records the ordered slots, selected index and permanent IDs. The existing Newtonsoft JSON package is now an explicit dependency at the same version. Unavailable slots retain their data and position. Damaged v2 data gets a separate recovery copy before replacement. Backup choices require explicit selection. A missing selection shows a warning and requires a second Play press for a random deck. Unknown versions are read-only.

## Verification and limits

- Unity 6000.6.9f1 ran HearthstoneTable in a scratch copy with its own product name and preference directory. Craig's personal preference files were never inspected or migrated. The scratch harness, logs and synthetic data are external to Git.
- [VerifyDeckMigration](Tools/VerifyDeckMigration.cs) passed disposable single, three and 27-slot migration, exact selection/order/copies, last-slot edit, overflow rejection, missing primary, malformed siblings, renamed and duplicate names, ambiguous IDs, restoration after a card returns, future version protection, stale writer rejection, interrupted write, retry and v1/v2 recovery. Static checks confirmed the 26 card assets differ only by their two identity fields.
- Startup with three synthetic v1 decks selected the middle deck. Browsing, Clear and Back left v2 absent. Saving the third deck through the controller preserved both original v1 strings. A fresh Editor launch selected that third deck from v2 with every slot and ordered card list intact. An interrupted isolated fixture restored the selection.
- Live checks passed for unavailable tile protection, visible warning, explicit random confirmation, surviving slot selection, multi-deck edits and exact match composition. VerifyFrontEnd passed with empty and seeded stores. VerifyCurrentCardParity and VerifyStartingDecks passed. The latter ran before the final backup lookup and prompt cleanup refinements. The final migration, restart and seeded frontend runs exited successfully.
- Unity Search again logged a startup indexing exception. No standalone build or full visual review. Batch 2's intermittent manual Player Two End Turn availability remains an observation for batch 5.

## Next boundary

Batch 3 was authorised after recommending Ultra. The agent cannot inspect the effort setting. Stop here. Recommend **High for Phase 1 batch 4** when Craig resumes. Read P1.4, inspect AreaSpellAnimator and player shader dependencies, then verify Linux player operation and area effects from both sides in isolation. Defer visual polish to Phase 8 and keep the original-assets-only rules.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
