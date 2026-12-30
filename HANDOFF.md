# HearthClone — rolling handoff

30 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `8317ff0`. Overwrite this file in every main commit.

## Housekeeping complete after Phase 5 batch 11

**Stop before batch 12.** The 14 local edits recorded at batch 11 have been accounted for. Keep the [nine-phase roadmap](Docs/ROADMAP.md). This checkpoint changes no gameplay code, card identities, scenes, deck data, menu animation, geometry or opening sequence.

- The three TextMeshPro materials in BelweStats.mat, FranklinRules.mat and MenuSequence.asset now store the underlay scaling ratios Unity calculates. Only the Classic drawer lettering changed in the menu apart from Unity’s spacing on empty fields.
- The quarter, half and three-quarter deck materials now mirror their existing default card back from `_BaseMap` into `_MainTex`. TimeManager.asset stores Unity’s version 2 representation of the old timestep. Both forms load as the same float.
- Only `/Assets/_Recovery.meta` was added to the ignore rules. Both recovery scenes and their metadata remain private in the original working directory. Do not clear that folder as part of normal work.

## Local archive and Phase 8

Craig’s sibling directory `../HearthClone-private-8317ff0/` is outside Git. Keep it with the project when moving machines. Its README and SHA-256 manifests cover all 14 originals and four files from the ignored recovery folder. A GitHub checkout alone cannot supply these copies, the external recovery assets or Craig’s Editor.

The `phase8/` subtree preserves the original paths of SourceCollectionPageTurn.shader, NativeCollectionTurnLibrary.cs, both Unity metadata files and Tools/InstallNativeCollectionTurns.cs. In Phase 8, verify the manifest and review all five together in an isolated copy before any integration. The installer was never run for this checkpoint. There is no generated turn library or live page turn. See [collection handoffs](Docs/Recovery/Menu-content-handoffs.md). The early hero-power screenshot is in `preview/`. The [later screenshot](Docs/Previews/Native-hero-powers.png) remains tracked.

## Verification and limits

- Unity 6000.7.1f1 ran on disposable copies of the previous commit and candidate with separate product names, an isolated company and separate configuration directories. Both scenes matched on exact IDs, 39 catalogue entries, 26 active choices, the separate Coin, portraits and 60 native titles. No production scene was saved. Probes, logs and captures are outside Git.
- The previous commit regenerated both collection materials and MenuSequence.asset byte for byte. Explicitly saving the migrated time settings reproduced the local file. Both copies loaded identical fixed timestep bits. URP reproduced the three texture assignments. Rewriting those materials from the baseline also wrote the shader defaults for fog and reflections. The candidate stayed stable without adding those two defaults.
- Eight Editor checks passed. They covered the database, saved deck compatibility, collection at two viewport sizes, front end, both starting players, moving-card projection (15,945 vertices in nine cases), menu transitions and core rules. A separate probe checked both piles from empty through full after the opening and mulligan, including all six intermediate material bindings.
- At 1920 × 1080, the My Collection lettering matched pixel for pixel. One menu pixel differed elsewhere. Of 2,480 differing collection pixels, 2,441 were within two pixels of areas that varied between two frames of the same candidate. The other 39 differed by at most two channel levels out of 255. No layout change was apparent. These samples cover one viewport. Full visual review remains deferred.
- The known Unity Search startup exception and shader warnings recurred. No standalone build, physical playthrough, audio review or performance assessment in this housekeeping pass. The main Editor was left open. It may refresh the asset list on focus.

## Next boundary

Craig selected **High** for housekeeping. Stay on **High** to review batch 11 and plan batch 12 when requested. Explain the proposal and wait for approval before editing. Recommend **Ultra** for complex sequencing or source reconstruction. Only Craig changes the setting.

The three [Mage spells](Docs/Recovery/Phase-5-custom-spells.md#roster-and-verification-boundaries) have mechanics coverage with temporary definitions only. Frost Nova, Arcane Intellect and Arcane Missiles remain outside the catalogue. Preserve 39 definitions, 26 active choices, 13 saved-only identities, the separate Coin, all 26 aliases and [exact saved decks](Docs/Recovery/Phase-2-deck-compatibility.md). Keep both Nature spells and the two-mana Mage Pupil active permanently. The historical four-mana spell retains its own ID.

For the proposed joint release, review the [original prints](Docs/Recovery/Phase-2-candidate-evidence.json), artwork, title bindings, schools, costs, targeting and effects. Plan new permanent IDs without v1 aliases. Replace temporary definitions and absence assertions with live tests. Verify 42 catalogue entries and 29 active choices, both seats, random decks, recovery, restart and rematch. Preserve mixed decks, independent heroes, approved menus, collection, mulligan, native mana recess, deck pockets and moving-card layering. [Browser labels and selection](Docs/Recovery/Phase-4-readiness.md) remain open. Combined lethal planning belongs to Phase 6 and visual polish to Phase 8.
