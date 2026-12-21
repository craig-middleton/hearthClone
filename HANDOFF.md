# HearthClone — rolling handoff

21 December 2026. Use `git log -1` for this main checkpoint. Previous main was `a57910d`. Overwrite this single file in each main commit.

## Phase 1 remediation batch 2

[Review P1.3](Docs/Recovery/Phase-1-code-review.md) and the [nine-phase roadmap](Docs/ROADMAP.md) guide this batch. [MatchReadiness](Assets/_Project/Editor/MatchReadiness.cs) lives in the Editor assembly so the Tools scripts can run individually. It waits for hub input, fresh player identities and controller, selectable mulligan, completion, draws, queued actions, End Turn and the released result. Tests use the gate appropriate to the assertion. The timer test samples the clock before the first draw animation finishes. The deck and opening checks count cards after the draw settles.

[VerifyStartingDecks](Tools/VerifyStartingDecks.cs) now has an asynchronous Main and stages lethal to expose Play Again. [VerifyMatchFlowParity](Tools/VerifyMatchFlowParity.cs) checks both starters, card identity during replacement, random starts, expiry and AI handoff. [ObserveMatchParity](Tools/ObserveMatchParity.cs) uses real UI controls through the result and rematch. [VerifyMageSpells](Tools/VerifyMageSpells.cs) checks five-damage Flamestrike, both snapshot targets and three-mana Cone of Cold with the Linux asset spelling. The frontend still uses the batch 1 disposable deck store. Edits are confined to verification and this handoff.

## Verification and gaps

Unity 6000.6.9f1 ran a scratch copy of HearthstoneTable with separate product and preference paths. The scene and runtime scripts matched the working copy. The logs, scratch project and harness are external to Git.

- VerifyCoreRules, VerifyGameManagerLifecycle, VerifyAIParity, VerifyCurrentCardParity and VerifyMageSpells passed.
- VerifyStartingDecks and VerifyMatchFlowParity passed the forced 3/4-card openings, keep-all and single-copy replacement, second-player Coin and 30 regular cards each. All 12 random openings were valid (seven Player One, five Player Two). The busy Flamestrike deadline, AI attack queue and AI-first handoff passed.
- VerifyTurnTimer and VerifyFrontEnd passed, including result restart, cancellation, exact selected deck in a match and menu re-entry. Both scratch PlayerPrefs keys stayed absent.
- ObserveMatchParity.Main(2) completed two automated UI matches at normal speed with the 75-second timer, 43 human-side actions, Play Again and menu cleanup. Both games ended in Player Two wins on turns 23 and 17. No custom deck was active for those games.
- VerifyNativeSpells, VerifyNativeCombatSnapshots and VerifyNativeHeroDeath.Main passed. The hero death run covered the opponent. The separate Player and Both entry points were not exercised.
- **Open observation for batch 5** — Two tests in the initial run reached the first manual Player Two turn after confirmation and then timed out after 60 seconds waiting for End Turn. The deck tests now wait for completed rules, draws and queued actions before counting. Tests using the control still wait for button readiness. A separate forced manual Player Two probe saw the button enabled at confirmation completion and two seconds later. The cause remains unconfirmed. Recheck the timing of NativeOpeningSequence.UpdateSummon, EffectTester.RefreshFaceDisplay and the button state after the Coin settles.
- Results span two runs. After separating confirmation, draw completion and button readiness, Unity recompiled the scripts. The focused rerun passed both forced openings, starting decks, timer, frontend and normal AI-first play. The two full matches, random starts, staged area/AI tests and native checks ran before that refinement. Unity Search logged its startup indexing exception in both scratch sessions. No standalone build, visual review or full historical suite run. Other historical fixtures with direct Play/Confirm calls, including VerifyNativeMatchControls and VerifyNativeMulligan, remain outside this baseline.

## Next boundary

Batch 2 was authorised after recommending Ultra. The agent cannot inspect the active effort setting. Pause here. Recommend **Ultra for Phase 1 batch 3** when Craig resumes. Start with P1.2, FrontEndController.LoadDeck and SaveDeck, CardData and the existing deck isolation tests. Plan stable identifiers and backward-compatible migration with exact slot order, selection, composition, duplicate names and recovery fixtures before changing saves. Linux player and shader checks belong to batch 4. Visual polish remains Phase 8.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
