# Phase 3 batch 5 — Effect ordering and death resolution

26 December 2026 · Reviewed main `0b2e236` · [Roadmap](../ROADMAP.md)

**Keep the existing 26 cards. Resolve the area target mismatch before releasing a minion that can change its own effect's neighbours.** The four active area effects are spells. All ten tested casts reported exactly the characters they hit. A disposable minion using an existing adjacency effect exposed a difference between damage and the list sent to presentation. Two deliberately disruptive listeners also exposed gaps in cleanup. This review changes no gameplay.

## 1. Area effects can report the wrong deaths

[PlayerHand.PlayCard](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L153-L200) validates the current turn, held copy, mana, space, slot and chosen character. It calls `GetAffectedMinions` before payment. It then pays, removes the copy, inserts a minion if applicable and executes the effect. [ConeOfColdEffect.Execute](../../Assets/_Project/Scripts/Effects/ConeOfColdEffect.cs#L13-L37) selects neighbours again. The two selections see different boards when a summon changes adjacency. `CardResolved` reports the chosen character, then `CardPlayed` publishes the **first** list.

### Reproduction

Give the acting player three friendly minions A, B and C with three health each. Give them a temporary one-mana minion X with one health, `AnyMinion` and the existing Cone of Cold effect. Choose gap 1 and target B. Call `PlayCard` once and record `CardPlayed` before running cleanup.

| Observation | Minions in board order |
| --- | --- |
| Original row and reported hits | A, B, C |
| Row when the effect executes | A, X, B, C |
| Actually damaged and frozen | X, B, C |
| After removing dead minions | A, B, C |

X dies unreported. A takes no damage but appears in the hit list. This affects any observer using that list. [AreaSpellAnimator](../../Assets/_Project/Scripts/UI/AreaSpellAnimator.cs#L150-L188) also skips characters without a view, which a just-inserted minion may lack. The probe measured model state and event payloads only.

### Scope of the mismatch

For each seat, start both rows with the same length from one to six. Use fresh three-health minions, try each of the acting row's gaps and target each original minion on one side at a time. Compare ordered model references in `CardPlayed` with health changes and Freeze flags. Finish each play through `AfterGameAction`.

| Target row | Plays | Different lists | Lethal X omitted | Untouched neighbour included |
| --- | ---: | ---: | ---: | ---: |
| Friendly | 224 | 84 | 84 | 60 |
| Enemy | 224 | 0 | 0 | 0 |

Every difference occurred when X entered immediately beside the friendly target. At an outside edge X adds a neighbour. Inside the row X displaces one. These counts describe only this fixture. [AI targeting](../../Assets/_Project/Scripts/AI/AIController.cs#L109-L129) currently scores enemy centres for this effect. Human targeting permits either side.

**Recommended next batch on Ultra.** Preserve validation against the pre-summon board and today's insertion-before-effect rule. Select the actual area members once at execution, before the first hit, and use that same ordered set for damage, secondary effects and the event. Keep the [read-only preview](../../Assets/_Project/Scripts/Effects/IAreaDamageEffect.cs) available to AI. Moving the first lookup alone would still leave two independent selections. Keep Effects independent of Cards.

Acceptance should repeat the 448 cases with zero differences, retain all ten active spell controls and cover a lethal centre, empty enemy row, missing view and rejected play. Keep one payment and one event pair. Check both human and AI callers and preserve capture before cleanup. A card that explicitly excludes itself from splash damage would need its own rule.

## 2. Where deaths settle today

| Path | Resolution and cleanup |
| --- | --- |
| Human card, either seat | [Drag](../../Assets/_Project/Scripts/UI/CardDragResolver.cs#L258-L266) or [deferred choice](../../Assets/_Project/Scripts/UI/MinionTargeting.cs#L125-L144) calls the same hand rules. On success the caller runs [AfterGameAction](../../Assets/_Project/Scripts/UI/GameManager.cs#L78-L88). It removes dead minions from both rows, clears a dead selection, commits a win or draw once and refreshes. |
| Attack | [Combat](../../Assets/_Project/Scripts/Core/Combat.cs#L95-L104) applies outgoing damage, then retaliation even when the defender died, then marks the attacker spent. [Human input](../../Assets/_Project/Scripts/UI/CombatInputController.cs#L112-L129) publishes an accepted attack before cleanup. Both seats' 1/1 trades exposed both dead models at that event and neither at refresh. |
| Hero power | [HeroPower](../../Assets/_Project/Scripts/Core/HeroPower.cs#L19-L29) pays and marks use before damage or armour. [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs#L70-L76) publishes the power before cleanup. Fireblast killed a selected friendly minion. The observer could still find its owner and the next refresh had no dead selection. |
| AI | [TakeTurn](../../Assets/_Project/Scripts/AI/AIController.cs#L43-L93) removes dead minions after each successful card and [each attack](../../Assets/_Project/Scripts/AI/AIController.cs#L236-L258). A test sweep killed the last Taunt. It was absent at the next card event and a ready attacker hit the hero. Lethal blocks further choices including the optional power. |
| Turn change | [DrawCard](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L34-L51) increments fatigue on an empty deck and applies damage through armour. [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs#L90-L165) checks the result before starting AI. Fatal fatigue stopped AI on both an opening draw and a normal handoff. A separate busy AI fixture held the return draw until presentation finished, then applied fatal fatigue once. |

[Board.GameOver](../../Assets/_Project/Scripts/Core/Board.cs#L26-L40) blocks actions as soon as either hero falls. Result commitment is permanent and checks both heroes for a draw. [Hero death presentation](../../Assets/_Project/Scripts/UI/NativeHeroDeathPresentation.cs#L79-L102) can delay showing the result. [Presentation subscriptions](../../Assets/_Project/Scripts/UI/EffectTester.cs#L447-L466) capture lethal targets before the Player Two board refresh. Held views do not occupy gameplay slots after the sweep. Preserve this ordering from [P2.3](Phase-1-code-review.md#p23--opponent-area-spells-lose-lethal-hit-feedback).

A single turn change can cause several refreshes. In the busy AI fixture, an armour power and the enclosing End Turn caused two refresh callbacks before handoff and a third after the return draw. There was one power use and one turn advance back. Avoid triggering future death effects from refreshes or animation completion.

## 3. Gaps before adding triggered effects

The following tests injected listeners into a disposable hand. Neither demonstrates an ordinary player action in the current build.

- **A listener can interrupt cleanup.** Kill a one-health Taunt with Arcane Explosion and throw from `CardResolved`. The exception escaped after payment. `CardPlayed` never fired and the dead Taunt remained on the board. [Taunt lookup](../../Assets/_Project/Scripts/Core/Board.cs#L66-L83) still blocked a hero attack until explicit cleanup. The [area animation guard](../../Assets/_Project/Scripts/UI/AreaSpellAnimator.cs#L72-L105) protects its own iterator only. A future fix should isolate presentation failures and guarantee cleanup of an accepted play without retrying payment.
- **A listener can start a second play immediately.** In the same lethal scenario, have the first `CardResolved` listener play a legal minion. The order was first resolved → second resolved → second played → first played. The dead Taunt was still attached when the second call began. [RemoveDeadMinions](../../Assets/_Project/Scripts/Core/Board.cs#L66-L70) simply removes entries. It records no death order. Before adding death triggers, define when a new action may start, which deaths belong together, how ties resolve and when to check the result. Do not rely on observer subscription order for these rules.

## Verification limits

Unity 6000.6.9f1 Play mode used a disposable project, a distinct product name and isolated preferences. All 122 tracked runtime scripts, 41 ScriptableObject assets and the HearthstoneTable scene matched the workspace. [Core rules](../../Tools/VerifyCoreRules.cs) passed 14 groups, [AI](../../Tools/VerifyAIParity.cs) eight, [Mage spells](../../Tools/VerifyMageSpells.cs) six and [lifecycle](../../Tools/VerifyGameManagerLifecycle.cs) passed. The separate probe exercised Blizzard, Flamestrike, Arcane Explosion and Cone of Cold from each seat, plus friendly Cone from each seat. Each used two lethal targets and one survivor. The temporary minion, injected failures, probe and logs stayed outside Git.

No personal primary or recovery preferences were used. The known Editor Search startup exception recurred. No runtime changes, Linux rebuild, complete match, visual review or external rules comparison in this batch.
