# HearthClone — rolling handoff

28 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `7789fcc`. Overwrite this file in every main commit.

## Separate maintenance — Unity 6.7 startup warnings

Unity 6000.7.1f1 reported three UAL0010 type warnings and five UAL0013 field warnings. All eight were present before Phase 4 batch 3. Domain reload is disabled on Play. Five specific fields now use `NoAutoStaticsCleanup` to keep fixed data available across sessions. Unity still checks other static fields. No warning filters or project settings changed.

- [NativeCollectionBook](Assets/_Project/Scripts/UI/NativeCollectionBook.cs) retains the fixed class tab and atlas table.
- [MatchReadiness](Assets/_Project/Editor/MatchReadiness.cs) caches two FieldInfo objects. It reads the current match controllers on each check.
- The imported TextMesh Pro example at `Assets/TextMesh Pro/Examples & Extras/Scripts/TextMeshProFloatingText.cs` retains its frame and delay instructions. Both references are now readonly. Reimporting Examples & Extras could overwrite this small local change.

## Verification and limits

A fresh disposable project reproduced the eight original warnings exactly. With the fixes, Unity recompiled UI, Assembly-CSharp and Assembly-CSharp-Editor. The Editor Console reported zero errors and zero warnings both at idle startup and after opening HearthstoneTable. The copy matched all 167 local C# files, including the untracked collection turn library. A separate Linux build with all 166 tracked C# files succeeded.

Two consecutive Play sessions with domain reload disabled retained all five caches. Both exercised all 12 collection filters, checked Mage results, completed the mulligan and confirmed the current GameManager. The wait objects were checked directly without running the sample scene.

Verification used separate product names and configuration directories. Personal primary and recovery preferences were untouched. The probes and logs are external to Git. No changes to deck storage, gameplay, scenes or assets. No full match, visual review or standalone player run this time. Prior Editor Search, shader and Linux ComputeBuffer diagnostics, intermittent virtual drag cancellation and [page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain separate issues.

## Next boundary

Craig requested High for this separate maintenance commit. Stop here. The last development checkpoint remains [Phase 4 batch 3](Docs/Recovery/Phase-4-hero-selection.md#batch-3-implementation). Choose Heroes lasts through Play Again. Ordinary Play keeps the configured defaults. Preserve [Save Deck, Clear Deck and recovery rules](Docs/Recovery/Phase-2-deck-compatibility.md).

Recommend **High for Phase 4 batch 4** to review remaining deck management and readiness for Phase 5. Pause for Craig to choose scope and setting. Only Craig can change it.

Check [My Decks](Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs#L128-L152) and FrontEndController.DeckName. The legacy Mage titles and Jaina tile still represent mixed decks, independently of hero choice. Review what needs addressing before expanding the roster. Keep all 26 cards playable. Verified Mage plus Neutral supplies 22 cards and Warrior plus Neutral supplies 8 of 30. The [15 prototypes](Docs/Recovery/Phase-2-prototype-review.md) lack verified classes. Defer class restrictions until the pool supports both seats.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Use original assets only. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Define [death ordering](Docs/Recovery/Phase-3-effect-ordering.md) before triggers. Reserve card releases for Phase 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
