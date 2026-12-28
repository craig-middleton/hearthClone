# HearthClone — rolling handoff

28 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `a77f59a`. Overwrite this file in every main commit.

## Phase 4 batch 4 — deck management review

[Ready to start Phase 5 with mixed decks](Docs/Recovery/Phase-4-readiness.md). Documentation only. All 26 cards remain active. No new cards, retirements, class limits, storage changes or UI edits.

- Opening a tile edits a draft. Save Deck selects it. Clear Deck then Back leaves the saved deck intact. At 27 slots, an unavailable slot remains protected and occupies its place. There is no delete command.
- My Decks misleadingly shows Mage and Jaina on every available slot and does not mark the selected slot. Revisit neutral labels and selection feedback when changing deck management. Preserve [optional hero choices](Docs/Recovery/Phase-4-hero-selection.md#batch-3-implementation), ordinary Play defaults, rematches and [saved-deck compatibility](Docs/Recovery/Phase-2-deck-compatibility.md).
- Verified cards supply only 22 Mage plus Neutral copies and 8 Warrior plus Neutral copies of 30. Even the full replacement proposal has no Warrior-specific cards. Plan class supply and compatibility for existing mixed decks before imposing restrictions.

## Verification and limits

Five checks passed in a disposable Unity 6000.7.1f1 project with a separate product and configuration directory. The 167 local C# files matched, including the untracked collection turn library. Migration, simulated retirement, native collection and hero selection passed. A temporary full-browser check confirmed protection of an unavailable slot, cancellation and selection at slot 27, then a Garrosh mirror mulligan with all 30 saved prototype cards. Synthetic primary and recovery data only. Personal preferences were untouched.

A separate read-only check compared both scene lists, original aliases and IDs, the Coin, 11 identified prints and 15 candidate records. No external art or balance recheck, full match, standalone build or visual review this time. Earlier [page and search spikes](Docs/Recovery/Phase-1-optimisation.md), intermittent virtual drag cancellation, Editor Search, shader and Linux ComputeBuffer diagnostics remain separate. Reimporting TMP Examples & Extras could overwrite the startup warning fix in TextMeshProFloatingText.cs.

## Next boundary

Craig requested High for Phase 4 batch 4 only. Stop here. Recommend **Ultra for Phase 5 batch 1** because the first release would coordinate new identities, original assets, both scene lists and playable old saves. Pause for Craig to choose scope and setting. Only Craig can change it.

Start with [War Golem and Sen'jin Shieldmasta](Docs/Recovery/Phase-2-replacement-design.md#proposed-roster). Recheck original local sources and native bindings before admitting either. See the [first release checks](Docs/Recovery/Phase-4-readiness.md#first-phase-5-decision) for exact references, including the duplicate Ancient Colossus filename. Keep the 26 legacy entries intact. Give approved additions fresh IDs, append to the catalogue and change only corresponding active positions. Update [VerifyCardDatabase](Tools/VerifyCardDatabase.cs) and test actual save recovery, collection, AI and match use.

Follow the [nine-phase roadmap](Docs/ROADMAP.md). Use original assets only. Preserve approved menus, collection, opening, Coin, mulligan, moving-card layering, native mana recess and match presentation. Define [death ordering](Docs/Recovery/Phase-3-effect-ordering.md) before triggers. Combined lethal decisions belong to Phase 6 and visual polish to Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
