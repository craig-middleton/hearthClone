# HearthClone — rolling handoff

30 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `878583c`. Overwrite this file in every main commit.

## Phase 5 batch 13 — stop here

**Planning only.** Craig wants six playable heroes and 100 active card choices, with graphics, sound, spell effects and smoothness addressed throughout Phase 5. This supersedes the blanket delay until Phase 8. Keep the [nine phases](Docs/ROADMAP.md). Phase 8 retains final polish, consistency and the archived collection work.

- [Expansion plan](Docs/Recovery/Phase-5-expansion.md) covers hero powers, deck compatibility, balance risks, proposed batches 14–54 and the Phase 6 decision. Rexxar, Anduin, Uther and Gul'dan are proposals. The [roster CSV](Docs/Recovery/Phase-5-roster.csv) distinguishes 29 live choices from 71 candidates. No class restrictions or new save format were approved. Recheck opening hands as the spell share grows.
- Live state remains [batch 12](Docs/Recovery/Phase-5-custom-spells.md#batch-12--joint-mage-release). Jaina and Garrosh, 42 definitions, 29 active choices, 13 saved-only identities, 26 legacy aliases and a separate Coin. Keep Verdant Growth, Rebirth's Touch and the two-mana Mage Pupil permanently. Preserve the historical four-mana spell separately. Protect [exact saved IDs](Docs/Recovery/Phase-2-deck-compatibility.md), 27 slots, 30-card mixed decks and two copies per identity.
- Craig reported silent Coin audio, odd card appearance, clunky movement and awkward aiming. Address these first in the [presentation plan](Docs/Recovery/Phase-5-presentation.md). Preserve approved menus, collection, board geometry, opening, mulligan, moving-card layering and rules. Check current spells, minions and powers before adding heroes. Include graphics, animation and sound in later releases.

## Verification and limits

Checked both scenes' active order, live deck IDs and artwork, the supplied JSON and collectible CSV records, candidate CardDef ownership, portrait paths and hashes. All 100 roster rows matched. Six table portrait candidates and six power records were located. Jaina's existing table art is available but her hero CardDef was unresolved in this base scan. Portrait evidence cannot confirm animation or sound.

No runtime, scene, asset, preference or gameplay changes. No Unity run, live editor control, listening review, frame profiling or visual sign-off in batch 13. The 21 Editor checks, seeded decks, isolated Linux save and spell checks and ordinary automated match belong to batch 12. None established balance or presentation quality.

## Next boundary

Craig selected **High**. Wait for his next request. Recommend **High** for batch 14 review of the Coin only. Start with `OriginalOpening.asset`, `NativeOpeningSequence.Flip` and `Tools/InstallOriginalOpening.cs`. The tracked flip WAV has no binding or dispatch there. Verify the active library, then check birth and spending separately. Do not assume the missing flip explains every silent moment. Record both starters and listen before and after any authorised fix.

Use disposable Unity projects and isolated preferences for future tests. A scratch preview can shorten feedback on visuals and sound. Leave Craig's open Editor and real saves untouched. Recommend **Ultra** and pause before complex source, shader, sequencing or motion reconstruction. Only Craig can change the setting.

The plans and CSV are in Git. Craig's local database and asset exports, Editor, captures, probes, builds and logs are external. Keep the private sibling archive `../HearthClone-private-8317ff0/` outside Git, including its manifests, five Phase 8 page-turn files, early preview and recovery copies. Both ignored recovery scenes stay in place.
