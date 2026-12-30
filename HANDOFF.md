# HearthClone — rolling handoff

30 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `ebceff9`. Overwrite this file in every main commit.

## Phase 5 batch 15A — stop here

[Card faces](Docs/Recovery/Phase-5-card-faces.md) now use the study surfaces, collection frame textures, Belwe stat sizing, Franklin rules spacing and print-specific details on the native table. Compare [before](Docs/Previews/Phase-5-15A-before.png) and [after](Docs/Previews/Phase-5-15A-after.png). The Coin uses the supplied GAME_005 portrait. Its physical flip, mana icon and [audio](Docs/Recovery/Phase-5-coin-audio.md) are unchanged. Wisp and Shieldbearer show their tribes. School-less spells keep plain panels. Title textures still bind by card reference.

This checkpoint includes the face and collection code, study and texture bindings, title import settings and baker, Coin portrait and metadata, four updated checks, two player captures and documentation. No rules, saves, deck choices, camera, motion, opening, input or in-play effects changed.

## Verification and limits

- Unity 6000.7.1f1 ran in a scratch project with disposable product, company and configuration directories. A reused cache caused missing scripts. Discarded that build and used a clean import for the baseline. Craig's Editor and real preferences were left alone.
- Ten Editor suites passed, covering the catalogue and Coin, collection, native faces, layout, moving-card projection, Coin order, starting decks, drag input, original opening and deck compatibility.
- Compared 19 matched Linux capture pairs across three sizes. No TMP overflow across 474 label samples per run. The hand and board were arranged in manual mode. The drag-start capture shows both the source and moving copy. Review that transition in 16. No full-match, exact shader, performance or subjective sign-off. Existing Editor Search startup and Linux ComputeBuffer cleanup warnings recurred.

## Next boundary

Craig selected **Ultra** for 15A. Stop and wait. Recommend **High** for the review of 15A and planning **15B**. Start with [presentation notes](Docs/Recovery/Phase-5-presentation.md), `NativeMinionPresentation.cs` and `MinionView.cs`. Compare readiness, Taunt, Freeze, selection and overlapping states on both sides before changing effects. Recommend **Ultra** and pause before complex shader, material or sequence reconstruction. Only Craig can switch. Movement, targeting and frame pacing follow in 16–18.

Keep the [nine phases](Docs/ROADMAP.md), [six-hero and 100-choice goal](Docs/Recovery/Phase-5-expansion.md), two currently playable heroes, 29 active cards, mixed decks and [exact save identities](Docs/Recovery/Phase-2-deck-compatibility.md). Protect the 13 saved-only prints, 26 aliases, both permanent custom Nature spells and the two-mana Mage Pupil. Preserve approved menus, collection, opening, mulligan and moving-card layering. Continue isolated tests.

The full capture sets, local comparison HTML, scratch project, logs and Craig's source exports are outside Git. Keep the private sibling archive `../HearthClone-private-8317ff0/` intact, including its manifests, five Phase 8 page-turn files, early preview and recovery copies. Both ignored recovery scenes stay in place.
