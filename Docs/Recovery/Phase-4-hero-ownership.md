# Phase 4 batch 1 — Hero and power ownership

27 December 2026 · Previous main `8bbaaf6` · [Roadmap](../ROADMAP.md)

Either seat can play either hero, including two copies of the same hero. Ordinary games still give Player One Jaina and Player Two Garrosh. Starter, control mode, decks, mulligan and the Coin remain independent of the hero.

## Match setup

For a disposable Play mode test, set `playerOneHero` and `playerTwoHero` on [EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) before starting a game. The Inspector and code can set these match defaults. The menus and saved decks have no new fields. The match rejects unknown heroes and invalid decks before resetting the current game. Play Again uses the previous match's two heroes and deck selection, even if the next game's defaults have changed.

[Player](../../Assets/_Project/Scripts/Core/Player.cs) fixes the hero and its power at construction. Each player has a separate usage flag, mana and armor. [HeroAppearance](../../Assets/_Project/Scripts/UI/HeroPowerPresentation.cs) captures both original portraits and power artwork before any reassignment. It reuses the existing sprites and native mesh materials on each new match. The power rigs, masks, motion, button positions and input areas stay with their seats. This relies on the two authored sets and their current mesh bindings.

| Hero | Manual action from either seat | AI or missing aiming controls |
| --- | --- | --- |
| Jaina | Fireblast deals 1 to a chosen living hero or board minion. Friendly targets are legal. Taunt does not restrict it. | Hit the opposing hero. |
| Garrosh | Armor Up immediately gives its owner 2 armor. | Use on the caster. |

[HeroPower](../../Assets/_Project/Scripts/Core/HeroPower.cs) checks the acting player, turn, live match, two mana, unused power and target before payment. An explicit power kind must agree with the owner. Aim uses the same target check. It remembers the owner, turn and originating button. Cancelling, losing focus, timing out or leaving the match clears the pending aim without spending. The AI still considers a power after its usual actions and waits for queued effects before returning control.

## Safe resolution

The [Phase 3 probes](Phase-3-readiness.md#protect-power-cleanup-before-adding-listeners) found that an exception could strand a dead Taunt and a listener could spend the remaining mana on a nested play. Both cases now have regression checks.

1. [Board.TryResolveAction](../../Assets/_Project/Scripts/Core/Board.cs) guards cards and powers on that board. The guard spans payment, effect and synchronous notifications. It blocks further actions, early removal of dead minions and premature result commitment.
2. [GameManager](../../Assets/_Project/Scripts/UI/GameManager.cs) invokes each `HeroPowerUsed` subscriber in order. An observer exception is logged individually. Later observers can still capture the defeated target while it belongs to the board. Rule errors propagate.
3. The board releases the guard in `finally`. After a successful power, GameManager clears deaths and stale combat selection, checks the result and refreshes. A surviving player can make the next legal play.

## Verification

The disposable Unity 6000.7.1f1 Editor and Linux build projects matched 165 checked inputs apiece. Both used a scratch product name and separate configuration directories. Deck tests used memory stores. No personal preferences were used.

- [Core rules](../../Tools/VerifyCoreRules.cs) exercised both seats and mirror matches, wrong powers, unavailable mana, repeat use, reset, dead, foreign and malformed targets.
- [Lifecycle](../../Tools/VerifyGameManagerLifecycle.cs) covered swapped manual and AI turns, lethal and nonlethal hits, nested rejection and the follow-up play. Run `InterruptedPower()` separately for two expected listener errors and `InterruptedCleanup()` for seven card listener errors.
- [Powers and battle](../../Tools/VerifyPowersAndBattle.cs) covered the default assignment. Its `Swapped()` check covered original art bindings, Player Two starting and aiming, cancel, lethal, rematch, expiry, immediate Player One armor and restoration of defaults. [Starting decks](../../Tools/VerifyStartingDecks.cs) checked both starters and the Coin. Turn timer, AI parity, database, migration and compatibility checks passed.
- [Shared targeting](../../Tools/VerifySharedTargeting.cs) passed its cleanup scenario, including arrow ownership and new matches. [Targeted minions](../../Tools/VerifyTargetedMinions.cs) passed on both seats. [Card drag input](../../Tools/VerifyCardDragInput.cs) missed a virtual cancellation immediately afterwards. It passed unchanged in a fresh session, including Escape, right-click and late release. The [previously observed miss](Phase-3-targeted-minions.md) remains unexplained. All 15 Editor checks passed across the runs.
- A disposable Linux player probe started with Player One as Garrosh and the AI as Jaina. Armor fell from 2 to 1 while health stayed at 30. The next human clock began after the effects. Both mirror matches bound the expected portraits and powers. An invalid hero left the live match in place.

The scratch runner, Linux probe and logs are external to Git. Unity Editor Search raised its known startup exception. The build logged TextMeshPro shader warnings and the player logged two ComputeBuffer disposal warnings on exit. These were focused checks without a complete match, visual review or performance profile.

## Remaining Phase 4 work

Design player-facing selection and compatible storage before persisting a hero. The [archive review](Phase-3-readiness.md#deck-capacity-and-compatibility) found that rewriting one v2 slot can discard unknown fields in another. Keep mixed decks playable. Verified Mage plus Neutral supplies 22 cards and Warrior plus Neutral supplies 8 of the 30 needed. The 15 prototypes still lack verified classes.
