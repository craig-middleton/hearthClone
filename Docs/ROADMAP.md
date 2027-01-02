# HearthClone development roadmap

Agreed with Craig on 21 December 2026. Use these nine phases as a guide for planning. Craig chooses the scope of each batch. On 30 December Craig moved graphics, sound, spell effects and smoothness into Phase 5 alongside roster expansion. Phase 8 remains the final presentation review.

Read the [rolling handoff](../HANDOFF.md) for the current task and the [full Phase 1 code review](Recovery/Phase-1-code-review.md) for the evidence behind this plan. The review covers the game at `c020445`.

## The nine phases

| Phase | Goal | What to work towards |
| --- | --- | --- |
| 1 | Code review and stability assessment | Review complete. All eight follow-up batches are complete. See the [handoff](../HANDOFF.md) for verification limits. |
| 2 | Proper card database | [Batch 5 review](Recovery/Phase-2-readiness.md) found the [database](Recovery/Phase-2-card-database.md) and [saved-deck protections](Recovery/Phase-2-deck-compatibility.md) ready for Phase 3. Phase 2 kept the original 26 active and documented [15 prototypes](Recovery/Phase-2-prototype-review.md) and the [replacement plan](Recovery/Phase-2-replacement-design.md). |
| 3 | Gameplay mechanics and rules expansion | Batches 1 and 2 share turn ownership, game-over checks and [legal card choices](../Assets/_Project/Scripts/Cards/PlayerHand.cs). Batches 3 and 4 added [targeted minion placement and cancellation](Recovery/Phase-3-targeted-minions.md). Batches 5 and 6 [reviewed death resolution and fixed area hit reporting](Recovery/Phase-3-effect-ordering.md). Batches 7 and 8 fixed [Player Two opening End Turn availability](../Assets/_Project/Scripts/UI/NativeOpeningSequence.cs) and [collection shutdown](../Assets/_Project/Scripts/UI/FrontEndController.cs). Batch 9 [isolated failing card listeners](Recovery/Phase-3-effect-ordering.md#batch-9-fix). Batch 10 [blocked nested card plays](Recovery/Phase-3-effect-ordering.md#batch-10-fix). [Batch 11 review](Recovery/Phase-3-readiness.md) supports starting Phase 4 with hero and power ownership. Define death ordering before adding triggers. Keep the Core, Cards and Effects assemblies. |
| 4 | Heroes, classes and deck management | [Batch 1](Recovery/Phase-4-hero-ownership.md) binds each power to its hero and protects resolution. [Batches 2 and 3](Recovery/Phase-4-hero-selection.md#batch-3-implementation) reviewed saves and added optional hero selection for either seat. [Batch 4](Recovery/Phase-4-readiness.md) found mixed decks ready for Phase 5. Keep Save Deck and Clear Deck. Revisit misleading Mage labels and class limits as the pool grows. |
| 5 | Playable roster and presentation | [Batches 1–6](Recovery/Phase-5-neutral-minions.md) replaced prototypes. [Batches 7–12](Recovery/Phase-5-custom-spells.md) kept three custom cards and released three Mage spells. [Batch 13](Recovery/Phase-5-expansion.md) plans six playable heroes and 100 active cards with sound, effects and smoothness checks throughout. [Batch 14](Recovery/Phase-5-coin-audio.md) restores Coin audio. [Batch 15A](Recovery/Phase-5-card-faces.md) updates card faces. [Batch 15B](Recovery/Phase-5-in-play-effects.md) restores in-play status effects. [Batch 16A](Recovery/Phase-5-hand-motion.md) connects pickup, dragging and return. [Batch 16B](Recovery/Phase-5-hand-reflow.md) keeps surviving cards moving into their new slots as cards leave or arrive. |
| 6 | AI improvements | Improve combined lethal decisions, target choices, trading and mana use. Add reproducible decision scenarios. |
| 7 | Single-player completion and Linux release | Validate the complete offline experience in a standalone player, including persistence, full matches, rematches, performance and packaging. |
| 8 | Final visual and audio polish | Review consistency, mix, frame pacing and remaining gaps across the game. Revisit the archived collection page turns and menu transitions. Preserve approved geometry and interaction. |
| 9 | Optional multiplayer | Reassess with Craig after single-player play is stable. Revisit action authority, deterministic simulation and hidden information before networking. |

The 42-card catalogue has 29 active choices, including 16 identified Neutral minions, ten identified Mage spells, two custom Nature spells and the custom Mage Pupil minion. At two copies per identified card, Mage plus Neutral supplies 52 cards and Warrior plus Neutral supplies 32. Both clear the 30-card minimum, but Warrior has only Neutral choices. Keep mixed decks playable pending [class and deck decisions](Recovery/Phase-4-readiness.md#when-can-classes-work).

## Phase 5 milestones

[Batch 13](Recovery/Phase-5-expansion.md) is a planning checkpoint. The [roster](Recovery/Phase-5-roster.csv) lists the 29 live and 71 proposed identities. Batches 14 through 16B are complete. The remaining proposals stay within Phase 5. Review each before implementation.

| Batches | Focus | Playable heroes / active cards at end |
| --- | --- | --- |
| 14 | [Coin audio](Recovery/Phase-5-coin-audio.md) complete for the playable table. Flip, receipt and cast checked in the Linux listener output. | 2 / 29 |
| 15A | [Card appearance](Recovery/Phase-5-card-faces.md) complete. Compared artwork, frames, print details and text in isolated Linux captures. | 2 / 29 |
| 15B | [In-play effects](Recovery/Phase-5-in-play-effects.md) complete. Stable readiness, hover, shared Taunt shields and Freeze with thaw effects. | 2 / 29 |
| 16A | [Hand motion](Recovery/Phase-5-hand-motion.md) complete. Hover, pickup, pointer tracking and cancelled or invalid drops. | 2 / 29 |
| 16B | [Hand reflow and draw arrival](Recovery/Phase-5-hand-reflow.md) complete. Retained copies and progressive spacing for both seats, including consecutive draws. | 2 / 29 |
| 16C | Accepted release through placement and summon, preserving board order and deferred targets | 2 / 29 |
| 17–18 | Targeting arrow, then measured frame pacing | 2 / 29 |
| 19–22 | Verify existing spell effects, powers, minions, custom cards and audio. Apply the same checks to every new release. | 2 / 29 |
| 23–33 | Hero and power support, deck decisions, Neutral additions, Warrior and weapons | 2 / 47 |
| 34–38 | Rexxar and Hunter | 3 / 59 |
| 39–42 | Anduin and Priest | 4 / 71 |
| 43–47 | Uther, Paladin and two Neutral minions | 5 / 85 |
| 48–52 | Gul'dan, Warlock and final Neutral and Mage additions | 6 / 100 |
| 53–54 | Check all pairings and both starters, saves, balance, presentation and Phase 6 readiness | 6 / 100 |

Protect exact saved identities, the approved menus and collection, opening, mulligan and moving-card layering. Check visible and audible results separately from rules tests. Next review card appearance on High. Recommend Ultra for complex sequence, shader or motion work.

## Recommended work after the Phase 1 review

The review itself is complete. The following batches were completed in order. These are follow-up batches within the plan, not additional phases. The effort column is a recommendation. Only Craig can change the setting.

| Batch | Scope | Evidence of completion | Effort |
| --- | --- | --- | --- |
| 1 | Isolate frontend verification from real deck saves | Tests use disposable storage throughout, including save, reload and recovery. The real primary and recovery keys remain untouched through success and failure. Production format stays unchanged. | High |
| 2 | Repair obsolete verification and establish a regression baseline | Shared readiness checks cover menu transitions, both starting players, mulligan, a full match, Play Again and return to menu. Spell expectations match the active assets. Record passes and gaps. | Ultra |
| 3 | Protect saved decks before database expansion | Versioned migration and permanent identifiers preserve legacy slots, selected deck, exact composition and recoverable data. Test missing, renamed and duplicate names. | Ultra |
| 4 | Check Linux build and shader availability | Exercise area spells from both sides in a clean standalone player. Keep presentation failure from interrupting rule resolution. | High |
| 5 | Correct match lifecycle issues | Verify AI area hits, hero powers and corner state after Play Again, and timeout effects in normal AI play. | High |
| 6 | Profile collection and match performance | Measure frame time, allocation, object creation and camera cost under a repeatable workload. Investigate the collection verification timeout. | High |
| 7 | Optimise measured bottlenecks | Compare before and after with the same workload. Check hand motion, mulligan, targeting, scrolling and input for regressions. | Ultra |
| 8 | Safeguard historical tools | Identify superseded tools, validate inputs before writes, limit scene saves and distinguish regeneration from ordinary maintenance. | High |

## Working agreements

- Read [AGENTS.md](../AGENTS.md), [HANDOFF.md](../HANDOFF.md), [PROJECT_STATUS.md](../PROJECT_STATUS.md) and relevant [history](../PROJECT_HISTORY.md) before editing. Review the older [code audit](Recovery/Code-audit.md) alongside the new report.
- Preserve unrelated edits, saved decks, approved match presentation, mulligan, moving-card layering, native mana recess and working gameplay. Use recovered original assets and disclose missing dependencies. Do not invent replacement art or motion.
- Keep batches small. Report what was actually verified and what remains uncertain. Avoid unrelated visual reviews and respect Craig's credit budget.
- For authorised main commits, overwrite the single rolling handoff in the same commit. Stage intended files only and verify the remote after pushing. Stop at the requested boundary.
