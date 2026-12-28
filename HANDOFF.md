# HearthClone — rolling handoff

28 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `c76822d`. Overwrite this file in every main commit.

## Phase 4 batch 3 — Player-facing hero selection

[Choose Heroes](Docs/Recovery/Phase-4-hero-selection.md#batch-3-implementation) is beside the drawer in HearthstoneTable. Clicking either hero row switches that seat between Jaina with Fireblast and Garrosh with Armor Up. Mirrors work. Back discards the choices. Play starts with the displayed pair. Ordinary Play still starts with the configured defaults, normally Jaina and Garrosh. Play Again retains the pair and chosen deck. Returning to the hub restores the defaults.

- [HeroSelectionMenu](Assets/_Project/Scripts/UI/HeroSelectionMenu.cs) reuses the original match button artwork and contour and the existing menu lettering. [NativeMenuPresentation](Assets/_Project/Scripts/UI/NativeMenuPresentation.cs) projects setup onto the lower disk faces only while choosing. This is a compatibility layout. Original Play selector reconstruction remains Phase 8 work. No scene, artwork, sound or animation changes.
- [FrontEndController](Assets/_Project/Scripts/UI/FrontEndController.cs#L103-L221) blocks competing collection actions and captures both heroes and the deck decision before the transition. Menu reset invalidates stale callbacks. [EffectTester](Assets/_Project/Scripts/UI/EffectTester.cs#L277-L292) validates before departure and again before resetting a match. The late read from the batch 2 probe is fixed.
- An unavailable selection still requires a second Play on a later frame. Changing heroes, entering setup or backing out clears confirmation. No new preferences, deck fields, class restrictions or automatic recovery. Keep [Save Deck, Clear Deck, legacy slots and recovery rules](Docs/Recovery/Phase-2-deck-compatibility.md).

## Verification and limits

Disposable [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) Editor and Linux projects each matched 167 checked inputs. A scratch product name, separate configuration directories and synthetic memory stores kept personal primary and recovery preferences untouched. The runner, Linux probe, logs, layout captures and recovery exports are external to Git.

[VerifyHeroSelection](Tools/VerifyHeroSelection.cs) exercised real UI hit areas, both starters, cancellation, competing actions, changing deck selection during launch, saved composition, staged rematch, random warning reset and unchanged synthetic primary and recovery strings. All seven Editor checks passed, including migration, deck compatibility, native menu, frontend, starting decks and [swapped powers and battle](Tools/VerifyPowersAndBattle.cs). The Linux build and 1200 × 900 player probe passed button bounds, labels, swapped AI play, queued handoff, both manual mirrors, rejection of invalid heroes and fresh default Play.

The known Editor Search startup exception and two Linux ComputeBuffer disposal warnings recurred. Focused UI inspection only. No complete match, performance profiling or live-client comparison. Prior virtual drag cancellation intermittency, TextMeshPro shader warnings and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open.

## Next boundary

Craig requested Ultra for batch 3 only. Stop here. Recommend **High for Phase 4 batch 4** to review remaining deck management and readiness for Phase 5. Pause for Craig to choose scope and setting. Only Craig can change it.

Check [My Decks](Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs#L128-L152) and FrontEndController.DeckName. The legacy Mage titles and Jaina tile still represent mixed decks, independently of hero choice. Review what needs addressing before expanding the roster. Keep all 26 cards playable. Verified Mage plus Neutral supplies 22 cards and Warrior plus Neutral supplies 8 of 30. The [15 prototypes](Docs/Recovery/Phase-2-prototype-review.md) lack verified classes. Defer class restrictions until the pool supports both seats.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Use original assets only. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Define [death ordering](Docs/Recovery/Phase-3-effect-ordering.md) before triggers. Reserve card releases for Phase 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
