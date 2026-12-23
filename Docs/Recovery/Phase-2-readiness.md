# Phase 2 batch 5 — readiness for Phase 3

23 December 2026 · Reviewed `edd5a10` against the [nine-phase roadmap](../ROADMAP.md) and the end of Phase 1 at `5397907`.

**Ready to begin Phase 3 on the existing 26 cards.** The database supports shared rules work without changing any saved identity. The first risk is that direct calls can act for the wrong player. Start with turn ownership and game-over checks before adding effects. This review changes documentation only. No card retirement, release or class restriction is approved.

## What the database can support

| Question | Evidence at the reviewed commit | Decision |
| --- | --- | --- |
| Can a rule use a card without guessing its identity? | [CardDatabase](../../Assets/_Project/Scripts/Cards/CardDatabase.cs) keeps permanent IDs, frozen v1 aliases and verified print keys separate. [CardData](../../Assets/_Project/Scripts/Cards/CardData.cs) owns the rules. PlayerHand tracks individual copies. | Use the existing definitions and instances. Never resolve a play by display name or portrait. |
| Can saved and newly generated decks coexist? | [DeckArchive](../../Assets/_Project/Scripts/Cards/DeckArchive.cs) resolves the full catalogue. [DeckSelection](../../Assets/_Project/Scripts/Cards/DeckSelection.cs) restricts additions and checks retained copies per slot. [EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) uses the active list for random decks and checks capacity before reset. | Keep both lists and the existing v1 and v2 behaviour. Do not migrate decks on startup. |
| Can rules work proceed with the current supply? | Both frontend scenes have the same 16 minions and 10 spells in both lists. The Coin is separate. Two copies give 52 eligible cards for each 30-card random deck. | Keep all 26 active. Seven verified Mage and four Neutral prints give just 22 copies. There are no verified Warrior cards. Strict class limits would prevent legal construction today. |

I compared both scenes with `5397907`. Removing the added active list reproduced each earlier scene exactly. All 26 permanent IDs and v1 aliases matched the [frozen fixture](../../Tools/VerifyCardDatabase.cs). The only changes in the 26 card assets were the [11 print records](Phase-2-card-database.md). The Coin asset, Core, Effects, AI and PlayerHand were unchanged.

## First Phase 3 issue — who may act

A temporary Unity probe used separate players, hands and boards. The following observations are reproducible without a saved game. Each accepted call below exposes a gap for a future caller.

| Setup | Direct call | Observed |
| --- | --- | --- |
| Start Player One's turn. Give Player Two a Wisp in hand and four mana. | [PlayerHand.PlayCard](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L114) with Player Two's hand | Accepted |
| During the same turn give Player Two a ready 2/3 minion. | [Combat.TryAttack](../../Assets/_Project/Scripts/Core/Combat.cs#L7) against Player One | Accepted |
| Player Two still has mana and an unused power. | [HeroPower.TryUse](../../Assets/_Project/Scripts/Core/HeroPower.cs#L16) for Armor Up | Accepted |
| On a fresh board set one hero to zero health and give the survivor two mana. | Call Armor Up directly for the survivor | Accepted |

[GameContext](../../Assets/_Project/Scripts/Core/GameContext.cs) contains the board. These calls have no active player to consult. [Drag input](../../Assets/_Project/Scripts/UI/CardDragResolver.cs#L114), [combat input](../../Assets/_Project/Scripts/UI/CombatInputController.cs) and [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs#L68) already check turns. The lifecycle test confirmed that normal AI lethal resolution skips Armor Up. The probe bypassed those callers. It gives no evidence of a player bypassing controls in the live UI.

**Recommended Phase 3 batch 1 on Ultra.** Give card, attack and power validation a shared way to check the acting player and whether the match is over before any mutation. Use [TurnManager](../../Assets/_Project/Scripts/Core/TurnManager.cs) as the source of whose turn it is. Exercise both human seats and [AI](../../Assets/_Project/Scripts/AI/AIController.cs) callers. Keep targeting, mana, Taunt, placement and death handling intact.

Acceptance should cover the four cases above, reversed seats, valid actions after a turn change, a draw and Play Again. Rejected actions must preserve hands, board order, mana, health, armour, attack and power availability, and emit no resolution events. Valid actions must resolve once. Include existing tests and isolated match checks before accepting changes. No Phase 3 implementation was started here.

## Follow-up work and limits

- **Phase 3, legal choices.** The probe also confirmed that an affordable Cone of Cold with empty boards and a Wisp facing seven friendly minions were rejected without consuming the cards. [HasVisibleActions](../../Assets/_Project/Scripts/UI/EffectTester.cs#L70) counts affordability alone for cards. [Hand highlighting](../../Assets/_Project/Scripts/UI/NativeHandCardPresentation.cs) checks minion space but omits target availability. This supports [finding P2.6](Phase-1-code-review.md#p26--the-ui-can-suggest-an-unavailable-action) by code inspection. No visual check was performed. Share read-only legality before adding chosen-target minions, then address target cancellation and effect ordering as needed.
- **Phases 4 and 5, card supply.** The [15 prototypes](Phase-2-prototype-review.md) remain unidentified. Mage Pupil still spends four mana to gain one. It shares an effect with the Coin. Keep that binding intact. Recheck exact prints, original assets, mechanics and deck capacity before approving any [proposed additions](Phase-2-replacement-design.md). Extend print coverage for new IDs and check both scene lists. Keep the original 26 identities frozen. A simulated retirement proves compatibility behaviour only.
- **Verification scope.** Unity 6000.6.9f1 Play mode ran in a disposable project with a distinct product name, isolated configuration and in-memory decks. VerifyCardDatabase, [VerifyDeckMigration](../../Tools/VerifyDeckMigration.cs), [VerifyDeckCompatibility](../../Tools/VerifyDeckCompatibility.cs), [VerifyCoreRules](../../Tools/VerifyCoreRules.cs) (11 groups) and [VerifyGameManagerLifecycle](../../Tools/VerifyGameManagerLifecycle.cs) passed. Coverage included 27 slots, 41 synthetic and existing definitions together, interrupted writes, retry, recovery and stale saves. The separate probe recorded the gaps above. The known Editor Search exception recurred at startup.
- **Earlier evidence.** [Batch 4](Phase-2-deck-compatibility.md) covered the projected retirement review, opening, mulligan, moving cards, restart and a Linux player check. Those checks were not repeated. This batch made no full-match, visual, current balance or release assessment. Personal primary and recovery saves were never used. The scratch project, probe and logs remain outside Git.
