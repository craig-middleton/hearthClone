# HearthClone — rolling handoff

21 December 2026. Use `git log -1` for this main checkpoint. Previous main was `70f7f95`. Overwrite this single file in each main commit.

## Phase 1 remediation batch 5

[Review P2.3–P2.5](Docs/Recovery/Phase-1-code-review.md) and the [nine-phase roadmap](Docs/ROADMAP.md) guide this checkpoint. See [history](PROJECT_HISTORY.md) for implementation details.

- EffectTester refreshes Player Two's board after area hit capture. The killed minion stays visible for the original damage feedback. Card rules and PlayerHand event order are unchanged.
- MatchReset restores the previous hero and clears the timer before applying new mulligan visibility. RandomBoardTheme and NativeBoardPresentation restart active corner and chimney interactions on same-board replay.
- NativeTurnTimerPresentation waits for the accepted timeout sound and smoke independently of the AI queue. Menu disable and replay release the actor. No source timings, scenes, moving-card layers or deck storage changed.

## Verification and limits

Unity 6000.6.9f1 ran HearthstoneTable in disposable exports with separate product names and XDG_CONFIG_HOME. No real saved decks or recovery keys were used. The harnesses, builds, diagnostic probes and logs are external to Git.

- VerifyNativeHeroDeath passed after either loss and simultaneous lethal. Both replay and menu re-entry restored chimney smoke and gate state, showed both faces and hid both powers for the new mulligan.
- VerifyTurnTimer passed mixed lethal/survivor Arcane Explosion casts for the human and actual AI, both lethal holds, two damage numbers per cast, payment, cleanup, timeout sound and smoke across LateUpdate, one handoff and a fresh clock. VerifyNativeTurnTimer passed manual turn expiry, rope, audio, button and cleanup checks. VerifyNativeCombatSnapshots passed.
- The background Editor sometimes ran at one frame per second. The initial fixed ten-second death waits expired. ResultReady now waits for the actual UI and the tests check completion counts. The first combined run passed five checks and failed a timer assertion assuming two injected updates take under one second. The final focused rerun passed with the actual unscaled deltas. The recurring Unity Search startup exception was separate from gameplay.
- A clean standalone Linux x86-64 build passed all six checks, exit 0. Scratch copies of the tools used Application.isPlaying for the player. The player ran the earlier timer assertion, while the Editor rerun covered its final revision. The same runtime sources ran in both. The prior ComputeBuffer disposal warning recurred on player shutdown. No full visual review or performance profiling.

## Next boundary

Craig requested High for batch 5. The agent cannot inspect the actual setting. Stop here. Recommend **High for Phase 1 batch 6** when Craig resumes. Profile collection rebuilds and match performance per the review, including hand, board and AI refresh, cameras and transient effects. Record reproducible baseline conditions and distinguish Editor throttling from player costs. Reserve optimization for batch 7 and visual polish for Phase 8. Keep original assets and isolated preferences. The earlier intermittent manual Player Two End Turn observation remains unconfirmed.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
