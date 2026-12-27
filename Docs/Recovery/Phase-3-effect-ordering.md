# Phase 3 batches 5, 6, 9 and 10 — Effect ordering and death resolution

26 December 2026 · Reviewed main `0b2e236` · Review committed in `b66df2a` · [Roadmap](../ROADMAP.md)

**Batch 6 fixed area hit reporting. Batches 9 and 10 fixed interrupted cleanup and nested plays.** The 26 active cards are unchanged. All four active area cards are spells. Only a temporary minion exposed the mismatch in batch 5. Death ordering for future triggers remains open in section 3.

## 1. How insertion changed the reported hits

In batch 5, `PlayerHand.PlayCard` checked the current turn, held copy, mana, space, slot and chosen character. It called `GetAffectedMinions` before payment, then paid, removed the copy, inserted a minion if applicable and executed the effect. `ConeOfColdEffect.Execute` selected neighbours again. The two selections saw different boards when a summon changed adjacency. `CardResolved` reported the chosen character, then `CardPlayed` published the **first** list.

### Reproduction at the batch 5 checkpoint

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

### Batch 6 fix

[PlayerHand.PlayCard](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L154-L205) still validates the choice before the summon exists. After payment and insertion, [ExecuteArea](../../Assets/_Project/Scripts/Effects/IAreaDamageEffect.cs) selects the living targets once before the first hit. Each implementation returns its local list to the caller. `CardResolved` still precedes `CardPlayed`, which now supplies exactly the ordered targets used for damage and Freeze. In the example, both the rules and event use X, B, C. A non-area play passes null. A legal area play on an empty row passes an empty list.

[Cone](../../Assets/_Project/Scripts/Effects/ConeOfColdEffect.cs) still damages and freezes each neighbour in order. [Blizzard](../../Assets/_Project/Scripts/Effects/EnemyBoardFrostDamageEffect.cs) still damages the whole row before freezing it. [Plain damage](../../Assets/_Project/Scripts/Effects/EnemyBoardDamageEffect.cs) uses the same contract. Direct `Execute` calls delegate to the same implementation. AI previews remain read-only. No per-cast state lives on a shared card or effect asset. Any future card that explicitly excludes itself would need its own rule.

### Batch 6 regression checks

The original probe repeated the 224 friendly and 224 enemy cases through `AfterGameAction` with **zero mismatches, omitted lethal hits or extra neighbours**. All ten active controls agreed. The permanent checks use disposable models or isolated matches.

- [VerifyCoreRules.AreaPlacementMatrix](../../Tools/VerifyCoreRules.cs) runs all 448 placements on demand. It checks the exact hand copy, payment, event order, hit order, health, Freeze on both rows and references after cleanup. The standard run includes a lethal summon on each side of a friendly target.
- [VerifyMageSpells](../../Tools/VerifyMageSpells.cs) checks the ten casts including friendly Cone, a lethal centre, an empty enemy row and insufficient mana. [VerifyAIParity](../../Tools/VerifyAIParity.cs) checks enemy selection and three lethal hits with both a spell and a temporary minion.
- [VerifyTargetedMinions](../../Tools/VerifyTargetedMinions.cs) drops X between A and B, then clicks a one-health B from each seat. The new X has no view to animate. The event includes X, B and C. The animator retains B's view through cleanup and releases it after the effect. A stays untouched. The test observes capture at the played event because the click resolves in LateUpdate.

## 2. Where deaths settle today

| Path | Resolution and cleanup |
| --- | --- |
| Human card, either seat | [Drag](../../Assets/_Project/Scripts/UI/CardDragResolver.cs#L258-L266) or [deferred choice](../../Assets/_Project/Scripts/UI/MinionTargeting.cs#L125-L144) calls the same hand rules. On success the caller runs [AfterGameAction](../../Assets/_Project/Scripts/UI/GameManager.cs#L78-L88). It removes dead minions from both rows, clears a dead selection, commits a win or draw once and refreshes. |
| Attack | [Combat](../../Assets/_Project/Scripts/Core/Combat.cs#L95-L104) applies outgoing damage, then retaliation even when the defender died, then marks the attacker spent. [Human input](../../Assets/_Project/Scripts/UI/CombatInputController.cs#L112-L129) publishes an accepted attack before cleanup. Both seats' 1/1 trades exposed both dead models at that event and neither at refresh. |
| Hero power | [HeroPower](../../Assets/_Project/Scripts/Core/HeroPower.cs#L19-L29) pays and marks use before damage or armour. [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs#L70-L76) publishes the power before cleanup. Fireblast killed a selected friendly minion. The observer could still find its owner and the next refresh had no dead selection. |
| AI | [TakeTurn](../../Assets/_Project/Scripts/AI/AIController.cs#L43-L93) removes dead minions after each successful card and [each attack](../../Assets/_Project/Scripts/AI/AIController.cs#L236-L258). A test sweep killed the last Taunt. It was absent at the next card event and a ready attacker hit the hero. Lethal blocks further choices including the optional power. |
| Turn change | [DrawCard](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L34-L51) increments fatigue on an empty deck and applies damage through armour. [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs#L90-L165) checks the result before starting AI. Fatal fatigue stopped AI on both an opening draw and a normal handoff. A separate busy AI fixture held the return draw until presentation finished, then applied fatal fatigue once. |

[Board.GameOver](../../Assets/_Project/Scripts/Core/Board.cs#L48-L57) blocks actions as soon as either hero falls. Result commitment is permanent and checks both heroes for a draw. [Hero death presentation](../../Assets/_Project/Scripts/UI/NativeHeroDeathPresentation.cs#L79-L102) can delay showing the result. [Presentation subscriptions](../../Assets/_Project/Scripts/UI/EffectTester.cs#L447-L466) capture lethal targets before the Player Two board refresh. Held views do not occupy gameplay slots after the sweep. Preserve this ordering from [P2.3](Phase-1-code-review.md#p23--opponent-area-spells-lose-lethal-hit-feedback).

A single turn change can cause several refreshes. In the busy AI fixture, an armour power and the enclosing End Turn caused two refresh callbacks before handoff and a third after the return draw. There was one power use and one turn advance back. Avoid triggering future death effects from refreshes or animation completion.

## 3. Gaps before adding triggered effects

The following tests injected listeners into a disposable hand. Neither demonstrates an ordinary player action in the current build.

- **Interrupted cleanup, fixed in batch 9.** Kill a one-health Taunt with Arcane Explosion and throw from `CardResolved`. On `8da59b1` the exception escaped after payment. `CardPlayed` never fired and the dead Taunt remained on the board. [Taunt lookup](../../Assets/_Project/Scripts/Core/Board.cs#L84-L101) still blocked a hero attack until explicit cleanup. The [area animation guard](../../Assets/_Project/Scripts/UI/AreaSpellAnimator.cs#L72-L105) protects its own iterator only.
- **Nested play, fixed in batch 10.** On `3a37d26` the first `CardResolved` listener in the same scenario tried to play a legal minion. The order was first resolved → second resolved → second played → first played. The dead Taunt was still attached when the second call began. [RemoveDeadMinions](../../Assets/_Project/Scripts/Core/Board.cs#L84-L88) simply removes entries. It records no death order.

### Batch 9 fix

After the effect finishes, [PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L196-L223) takes a snapshot of the subscribers to each event as it begins. It calls each one in order and logs any exception with the card asset. A failure leaves the remaining listeners free to inspect the same target and hit list. The play returns success once. Human and AI callers still own cleanup, so lethal views can be captured before either row is swept.

The exception handler covers only the individual callbacks for `CardResolved` and `CardPlayed`. Payment, insertion and effect execution stay outside it. No operation is retried. This cannot undo changes a subscriber made before throwing or repair its presentation.

Run [VerifyGameManagerLifecycle.InterruptedCleanup()](../../Tools/VerifyGameManagerLifecycle.cs) separately from its normal `Main()` in an isolated Play mode project. Expect seven intentional exception logs. For each manual seat and AI, a listener throws at each event before a healthy observer. The test checks event order, the lethal Taunt's owner at capture, one payment, the remaining duplicate, the next hero attack and turn ownership. A final throwing listener on a lethal AI spell tests result commitment without an extra turn or power.

### Batch 10 fix

[Phase 4 batch 1](Phase-4-hero-ownership.md#safe-resolution) extended this guard to powers and renamed `TryResolveCard` to `TryResolveAction`.

A card must finish resolving before another play can begin on that board. [PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L154-L205) validates the copy, position and target first. [Board.TryResolveAction](../../Assets/_Project/Scripts/Core/Board.cs#L28-L46) then blocks new actions on that board from payment through the effect, `CardResolved` and `CardPlayed`. During that interval both legal-play queries and any nested `PlayCard` return false. There is no payment, insertion, event or queue for the rejected play. A different hand or context on the same board shares the restriction. Other matches remain independent.

Using `CanAct` also prevents a listener from reentering the AI turn, attacking, using a power or ending the turn during a card play. Otherwise an inner AI turn could sweep the board before the outer cast had published its hits. The guard releases in `finally`, including on a rule exception. A failed effect still propagates and any earlier payment stands.

The guard covers the synchronous call. After a successful return the existing human and AI callers sweep deaths before choosing their next action. Direct callers must also perform cleanup. No rule waits for a frame or animation. Before adding triggered effects, define which deaths belong together, how to break ties and when to check the result. These rules should be independent of subscriber order.

[VerifyCoreRules](../../Tools/VerifyCoreRules.cs) tests both seats, nested attempts during the effect and both notifications, an independent match, an explicit follow-up and an effect exception. [VerifyAIParity](../../Tools/VerifyAIParity.cs) reenters the AI during a lethal sweep and checks that capture, cleanup, the next card and the attack stay in order.

## Batch 5 verification limits

Unity 6000.6.9f1 Play mode used a disposable project, a distinct product name and isolated preferences. All 122 tracked runtime scripts, 41 ScriptableObject assets and the HearthstoneTable scene matched the workspace. [Core rules](../../Tools/VerifyCoreRules.cs) passed 14 groups, [AI](../../Tools/VerifyAIParity.cs) eight, [Mage spells](../../Tools/VerifyMageSpells.cs) six and [lifecycle](../../Tools/VerifyGameManagerLifecycle.cs) passed. The separate probe exercised Blizzard, Flamestrike, Arcane Explosion and Cone of Cold from each seat, plus friendly Cone from each seat. Each used two lethal targets and one survivor. The temporary minion, injected failures, probe and logs stayed outside Git.

No personal primary or recovery preferences were used. The known Editor Search startup exception recurred. No runtime changes, Linux rebuild, complete match, visual review or external rules comparison in this batch.
