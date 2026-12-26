# HearthClone — rolling handoff

26 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `44a37c4`. Overwrite this file in every main commit.

## Phase 3 batch 8 — Quitting with the collection open

Reproduced the eight DeckCollectionEntry errors first reported at `7e81489`. Filtering All → Mage → Neutral leaves four visible cards and eight spare entries directly under DeckScreen. When Unity disabled that screen, [ReleaseContent](Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs) called [ReleaseLibrary](Assets/_Project/Scripts/UI/FrontEndController.cs), which tried to detach the spare children during deactivation.

Full cleanup now schedules those views and the visible entries for destruction in place and clears the cache. Live paging, draft edits and the closing preview retain their existing behaviour. Batch 8 changed no card identities, [save or recovery formats](Docs/Recovery/Phase-2-deck-compatibility.md), assets, match rules or opening.

## Verification and limits

Unity 6000.6.9f1 used disposable projects with a distinct product name and isolated preferences. No personal primary or recovery save was used. All 165 compared runtime scripts, assets and scene files matched each project. Scratch projects, player harness, builds, logs and original exports remain outside Git.

- The baseline Linux player logged eight parenting errors on direct quit and eight on direct deactivation, despite successful exit codes. Returning to the menu first logged none. After the fix, post-exit logs showed zero in all five runs. These covered the filtered book, a paged unsaved draft, the unfiltered book, returning to the menu and disabling then reopening the collection. The player checked that the isolated deck keys stayed absent.
- [VerifyFrontEnd](Tools/VerifyFrontEnd.cs) now listens for Unity errors during deactivation with visible and spare cards. It checks deferred cleanup, reopening and saved bytes. Play mode also passed [native collection](Tools/VerifyNativeCollection.cs) at two viewport sizes, [deck migration](Tools/VerifyDeckMigration.cs) and [compatibility](Tools/VerifyDeckCompatibility.cs) using disposable data.
- The Editor Search startup exception and Linux ComputeBuffer disposal warning recurred. The warning also appeared on the menu exit control. Its cause remains open. The 6.6 run was focused on the collection.

## Unity 6.7 compatibility

Craig upgraded the local project to 6000.7.1f1 during this batch. The version, packages, renderer settings and materials are local to the workspace. GitHub retains the earlier Editor and package versions. The 14 original exclusions remain present. The upgrade added 32 more excluded paths. In the original set only the 25, 50 and 75 deck mesh materials changed, each solely from URP asset version 10 to 11. Preserve all 46. Compare the migration separately before committing it.

Both isolated 6.7 copies matched all 4,323 workspace input files before testing, allowing for the scratch product name. Building wrote three render settings assets and two project settings files in the Linux copy only. The Editor copy still matched after Play mode. All 18 checks passed, including menu controls, collection, deck compatibility, card rules, AI, both starters, moving cards, targeting, timer and one complete UI-driven match ending on turn 15 with clean menu return.

All five Linux collection exit scenarios passed again with zero parenting errors. The first separate area test timed out at startup. Enabling background execution in its disposable harness let all four area spells pass from each side, plus the missing-material fallback and turn handoffs. Production background settings are unchanged. No manual visual, audio or performance comparison.

The Editor Search exception recurred. Linux logged two ComputeBuffer disposal warnings per exit compared with one on 6.6. The build warned about two deprecated TextMeshPro surface shaders referenced by example materials and the older debug pragma. No direct example material references were found in Assets/_Project or Assets/Scenes.

## Next boundary and open issues

Craig requested High for batch 8 only. Stop here. Recommend **High** to review the Unity 6.7 migration as a separate checkpoint. Recommend **Ultra for Phase 3 batch 9** for [cleanup interrupted by a failing listener](Docs/Recovery/Phase-3-effect-ordering.md#3-gaps-before-adding-triggered-effects). Pause for Craig to choose the task and setting. Only Craig can change it.

A throwing CardResolved observer can leave a dead Taunt after payment. Start with [PlayerHand.PlayCard](Assets/_Project/Scripts/Cards/PlayerHand.cs), [GameManager.AfterGameAction](Assets/_Project/Scripts/UI/GameManager.cs) and [AIController.TakeTurn](Assets/_Project/Scripts/AI/AIController.cs). Protect single payment, lethal view capture, death cleanup and a single result. Treat nested plays as a separate decision before death triggers. Both findings required injected listeners.

[Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Keep class rules and the [15 unresolved prototypes](Docs/Recovery/Phase-2-prototype-review.md), including Mage Pupil, for Phases 4 and 5. Keep combined spell and attack wins for Phase 6.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, mulligan, Coin, moving-card layering, native mana recess and match presentation. Use original assets only. Visual polish stays in Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
