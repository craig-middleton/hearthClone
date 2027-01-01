# HearthClone — rolling handoff

1 January 2027. Use `git log -1` for the containing main checkpoint. The previous verified main was `05e8720`. Overwrite this file in every main commit.

## Phase 5 batch 15B — stop here

[In-play effects](Docs/Recovery/Phase-5-in-play-effects.md) are complete for this batch on HearthstoneTable. Compare [before](Docs/Previews/Phase-5-15B-before.png), [after](Docs/Previews/Phase-5-15B-after.png) and [thaw](Docs/Previews/Phase-5-15B-thaw.png).

- Green readiness follows turn eligibility and CanAttack. Hover uses the supplied brighter profile. Selection preserves the minion's flare phase and existing targeting feedback.
- The shared Taunt shield rises with the supplied timing and sound once per instance. Grizzly alone retains its body movement. Its study reference now matches the verified portrait.
- The old solid blue oval was hiding frozen minions. Source ice geometry, mist, thaw shards and the three shatter sound choices now use the board actor. Layout resolves before first emission. Simultaneous bursts start at their own minion positions.
- This checkpoint includes the connected table prefab and presentation code, source-derived assets, importer, regression checks, previews and documentation. No gameplay, card definitions, deck identities, hand movement, arrow, opening sequence or scene changes.

## Actual verification

Unity 6000.7.1f1 used a separate project with disposable company, product and configuration paths. Linux baseline and updated players completed. Fourteen matched PNG pairs cover staged effects and three resolutions. Six Taunt instances triggered six cues, with no extra cue on selection or refresh. The updated player captured two further shatter moments. The board was arranged in manual mode for comparisons.

Fifteen Editor checks passed across two runs, including the 18-case highlight shader test, owner thaw, effect cleanup, Charge, parity, native minions, Grizzly, placement, drag, moving-card projection, deck compatibility and three attack scenarios. The Editor exited unexpectedly during the first run after nine passes. All six interrupted or pending checks passed in the retry. The existing Search startup exception and Linux ComputeBuffer cleanup warnings recurred. No full-match or profiling claim. Sound bindings, pitch and dispatch were checked without a listening review. Missing original shaders required compatibility shading and blending. Taunt gleam, root fade, death effects and voices remain unverified or outside this batch.

## Next boundary

Craig selected **Ultra** for 15B. Stop and wait. Recommend **High** for reviewing 15B and planning [batch 16](Docs/Recovery/Phase-5-presentation.md) on draw, fan, hover, drag, return and placement continuity. Start with `HandFanLayout.cs`, `CardView.cs` and `NativeCardDrawPresentation.cs`. Revisit the [15A](Docs/Recovery/Phase-5-card-faces.md) observation of the source and moving copy visible together at drag start. Recommend **Ultra** and pause before complex motion reconstruction. Only Craig can switch. Targeting and frame pacing follow in 17 and 18.

Follow the [nine phases](Docs/ROADMAP.md). Two heroes and 29 active choices remain live toward [six heroes and 100 cards](Docs/Recovery/Phase-5-expansion.md). Preserve mixed decks, [exact save identities](Docs/Recovery/Phase-2-deck-compatibility.md), 13 saved-only prints, 26 aliases, both custom Nature spells and the two-mana Mage Pupil. Protect approved menus, collection, opening, mulligan, Coin audio and layering. Continue isolated tests.

Craig's exports, Unity installation, scratch projects, test logs and local HTML comparison remain outside Git. Keep the sibling `../HearthClone-private-8317ff0/` archive intact, including manifests, five Phase 8 page-turn files, early preview and recovery copies. Leave both ignored recovery scenes in place.
