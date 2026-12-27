# HearthClone — rolling handoff

27 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `88a03a0`. Overwrite this file in every main commit.

## Phase 3 batch 11 — readiness review

[Ready to begin Phase 4](Docs/Recovery/Phase-3-readiness.md) with hero and power ownership. Keep mixed decks playable. This checkpoint changes documentation only. No hero selection, class restriction, card changes, new save fields or power fixes are included.

- [Board](Assets/_Project/Scripts/Core/Board.cs) guards turn ownership, game over and nested actions during card resolution. Keep [targeted placement](Docs/Recovery/Phase-3-targeted-minions.md) and [lethal capture before cleanup](Docs/Recovery/Phase-3-effect-ordering.md). Death grouping, tie breaking and result timing are needed before adding triggered effects.
- [GameManager](Assets/_Project/Scripts/UI/GameManager.cs#L61-L76) chooses the power by seat. [EffectTester](Assets/_Project/Scripts/UI/EffectTester.cs#L280-L305) aims for Player One only. Player Two and AI currently target themselves for Armor Up. Swapping the power alone could make Fireblast hit its caster.
- [Two injected HeroPowerUsed callbacks](Docs/Recovery/Phase-3-readiness.md#protect-power-cleanup-before-adding-listeners) exposed separate risks. Throwing left a dead Taunt on the board. A second case allowed a card play before the power's cleanup. These are model probes. Normal power controls passed.
- At two copies each, verified Mage plus Neutral supplies 22 cards and Warrior plus Neutral supplies 8. Each deck needs 30, excluding the Coin. Keep all 26 active. The [15 prototypes](Docs/Recovery/Phase-2-prototype-review.md) have no verified class. Check capacity for both sides before enforcement.
- [DeckArchive](Assets/_Project/Scripts/Cards/DeckArchive.cs) rewrites resolved slots on save. In a synthetic v2 test, saving slot 1 dropped experimental hero fields at the root and in slot 0. Both lists and selection survived. Plan compatibility before persisting choices. Preserve [deck recovery and existing slot rules](Docs/Recovery/Phase-2-deck-compatibility.md), Save Deck and Clear Deck.

## Verification and limits

Disposable [Unity 6000.7.1f1](ProjectSettings/ProjectVersion.txt) projects used a scratch product name and isolated configuration. Both matched the 165 checked project inputs. Deck tests used memory stores. Personal primary and recovery preferences were untouched. Both frontend scenes have matching catalogue and active lists. Scratch projects, logs, probes and original recovery exports are external to Git.

Ten Play mode checks passed including database, migration and compatibility at 27 slots, rules, lifecycle, AI, frontend, both opening seats and restart, powers and battle, plus the capacity and metadata probe. The separate batch mode probe reproduced both listener gaps. The Editor Search startup exception recurred. No new Linux build, complete match, visual review or performance profile. Prior TextMeshPro shader and Linux ComputeBuffer warnings remain open.

## Next boundary

Craig requested High for this review only. Stop here. Recommend **Ultra for Phase 4 batch 1** to establish hero and power ownership and protect power resolution. Start with [Player](Assets/_Project/Scripts/Core/Player.cs), [HeroPower](Assets/_Project/Scripts/Core/HeroPower.cs), GameManager and EffectTester. Test default and swapped assignments, both manual seats and AI, readiness, targets, cancellation, listener failures, lethal cleanup and Play Again. Pause for Craig to choose scope and setting. Only Craig can change it.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Preserve menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Use original assets only. [Page and search spikes](Docs/Recovery/Phase-1-optimisation.md) remain open. Reserve card releases for Phase 5, combined lethal decisions for Phase 6 and visual polish for Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
