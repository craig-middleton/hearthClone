# HearthClone — Phase 1 code review

**Review complete, 21 December 2026.** The baseline was [main at c020445](https://github.com/craig-middleton/hearthClone/tree/c020445509e0f83433fc14da26549f94aceb1c16), the My Decks trim checkpoint. See the [nine-phase roadmap](../ROADMAP.md) and [current handoff](../../HANDOFF.md).

The project has a sound foundation for continued development. Keep the existing game and extend it incrementally. The immediate priorities are protecting personal deck saves, making regression tests trustworthy and securing card identity before expanding the database. The review found no evidence of existing deck corruption. It did not inspect personal preference contents.

This report records the findings at the reviewed revision. The subsequent documentation commit publishes the report and plan. **No fixes have been applied as part of this review.** Source line references refer to the baseline.

## 1. Scope and method

| Area | Inventory at review |
| --- | ---: |
| Tracked runtime C# scripts | 117 |
| Runtime C# lines | 12,643 |
| Editor helpers | 7 |
| Project-specific shaders | 35 |
| Verification scripts | 59 |
| C# development tools including verification | 128 |
| Python development tools | 47 |
| Playable cards in the active collection | 26 |
| Project files reached by tracing serialized references from the active scene, including the scene itself | 1,281 |

The runtime inventory comprises 9 Core, 4 Cards, 12 Effects, 2 AI and 90 UI scripts. The review covered gameplay, combat and targeting, AI, deck management, the collection and menus, startup and mulligan, animation and audio, rendering, resource lifetimes, asset dependencies, architecture and verification. Historical tools were inspected selectively, particularly tools capable of modifying project files or saved data. Inventory totals describe the project and do not imply a line-by-line audit of all historical utilities.

The review used static source inspection, scene and asset data, dependency checks and existing test records. Unity was not launched. No tests, profiling or standalone builds were run. The earlier [production audit](Code-audit.md) records prior corrections. Its historical passes remain useful evidence for that revision. They cannot establish current runtime behaviour.

## 2. Overall assessment

These are engineering judgements about readiness for expansion.

| Area | Assessment |
| --- | --- |
| Core game architecture | Good |
| Combat and targeting | Good foundation |
| Mulligan and opening sequence | Good foundation |
| Saved deck management | Needs protection |
| Card database | Significant expansion required |
| AI decision-making | Basic |
| Match lifecycle | Some remaining defects |
| Memory and performance | Needs profiling |
| Asset organisation | Generally good |
| Automated verification | Needs attention |
| Standalone Linux build | Unverified |
| Multiplayer readiness | Future work |

## 3. High-priority findings

### P1.1 — The frontend verifier can overwrite personal decks

**High priority. Confirmed write paths.** This is the first recommended fix.

[VerifyFrontEnd.cs, lines 27–138](../../Tools/VerifyFrontEnd.cs#L27-L138) saves the original value of `HearthClone.SelectedDeck.v1`, then exercises the real save path repeatedly. With all 27 slots occupied it edits slot 27. The fixture restores the primary preference and reloads the selection in a finally block.

An interruption before cleanup can leave the test deck in the live save. There is a second failure mode even on ordinary completion. If the existing payload loads only partially, [FrontEndController.SaveDeck, lines 186–209](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L186-L209) can overwrite `HearthClone.SelectedDeck.v1.recovery`. The verifier neither snapshots nor restores that key. A byte-identical primary preference alone does not prove that the recovery copy survived.

**Recommendation.** Give verification disposable storage for all reads, writes, reloads, recovery and cleanup. Retain normal production storage and the existing save format. Exercise empty, single, multiple, full and partially unreadable fixtures. Include an interrupted or failed run and check that both live keys remain untouched. Preserve the real in-memory selection after the fixture. Avoid running the old verifier on personal data to demonstrate the problem.

### P1.2 — Saved decks depend on fragile identifiers

**High priority before Phase 2. Confirmed from source.** [FrontEndController, lines 192–245](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L192-L245) stores Unity asset names such as `TestCard_Fireball` and reconstructs cards through a name dictionary.

- An asset rename or removal can invalidate an entire slot. Invalid slots are skipped.
- A missing primary cards array causes an early return even when secondary slots are readable.
- Duplicate names can throw during dictionary construction. No duplicate names were found among the current 26 cards.
- An invalid selection leaves the active deck null. [Play](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L92-L105) can then start a [random deck](../../Assets/_Project/Scripts/UI/EffectTester.cs#L338), while [the native menu hides the status label](../../Assets/_Project/Scripts/UI/NativeMenuPresentation.cs#L622).

There is a useful existing safeguard. On a later save the code can preserve the old unreadable payload in a single recovery key. A subsequent recovery can replace that copy.

**Recommendation.** Introduce persistent identifiers, versioned saves and backwards-compatible migration. Preserve the original payload, recover valid slots independently, retain order and selection, warn before random fallback and keep legacy prototypes addressable until their identities are established. Test rename, removal, duplicate names, missing primary data and malformed slots. Keep migration separate from verifier isolation.

### P1.3 — Historical tests have fallen behind gameplay and transitions

**High priority. Confirmed mismatches.** Several fixtures still call Play, invoke Confirm and then examine match state immediately. [Menu departure](../../Assets/_Project/Scripts/UI/NativeMenuPresentation.cs#L360-L375) is asynchronous. [Mulligan confirmation](../../Assets/_Project/Scripts/UI/MulliganController.cs#L125-L129) rejects input before [selection readiness](../../Assets/_Project/Scripts/UI/NativeOpeningSequence.cs#L59-L66). A fixture can therefore fail on uninitialised state or examine a previous match.

| Example | Mismatch |
| --- | --- |
| [VerifyStartingDecks](../../Tools/VerifyStartingDecks.cs#L40-L49) | Counts immediately after Play, Confirm and restart. |
| [VerifyMatchFlowParity](../../Tools/VerifyMatchFlowParity.cs#L39-L47) | Confirms inline. Its [random opening loop](../../Tools/VerifyMatchFlowParity.cs#L102-L114) also inspects the turn immediately. |
| [VerifyNativeCombatSnapshots](../../Tools/VerifyNativeCombatSnapshots.cs#L41), [VerifyNativeHeroDeath](../../Tools/VerifyNativeHeroDeath.cs#L19), [VerifyNativeSpells](../../Tools/VerifyNativeSpells.cs#L49) | Start and confirm without waiting for the deal. |
| [ObserveMatchParity](../../Tools/ObserveMatchParity.cs#L274-L289) | Waits for menu readiness but immediately expects mulligan and an available Confirm after Play. |
| [VerifyMageSpells](../../Tools/VerifyMageSpells.cs#L21-L30) | Expects four Flamestrike damage. The [bound effect](../../Assets/_Project/ScriptableObjects/CurrentParity/FlamestrikeDamage.asset#L15) deals five. |
| [VerifyMageSpells AI check](../../Tools/VerifyMageSpells.cs#L50-L52) | Expects Cone of Cold to spend all four mana. The [current card](../../Assets/_Project/ScriptableObjects/MageSpells/ConeofCold.asset#L19) costs three. |

**Recommendation.** Share readiness checks for the menu, a fresh player graph, selection, completion, queued effects and button availability. Use bounded waits with helpful failure messages. [VerifyOriginalOpening](../../Tools/VerifyOriginalOpening.cs#L76) and the readiness helpers in [VerifyFrontEnd](../../Tools/VerifyFrontEnd.cs#L14-L22) are useful references. Keep expected rules explicit. Re-establish a baseline for both starters, deck composition, mulligan replacements, full matches, restart and menu return. No conventional project test assembly was found in the tracked project.

### P1.4 — The standalone player may lack a particle shader

**High impact if reproduced. Build verification required.** [AreaSpellAnimator, lines 298–321](../../Assets/_Project/Scripts/UI/AreaSpellAnimator.cs#L298-L321) passes the result of a runtime lookup for `Universal Render Pipeline/Particles/Unlit` straight to a material constructor. No direct serialized project reference to this shader or entry in [Always Included Shaders](../../ProjectSettings/GraphicsSettings.asset#L29-L37) was found. The default material reference identified in URP was in editor resources. Static inspection cannot prove what a player build will include.

[PlayerHand, lines 167–185](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L167-L185) spends mana, removes the card and executes its effect before invoking synchronous presentation events. If material creation throws, it can interrupt the remainder of the action, including refresh and cleanup.

**Recommendation.** Bind the material as a player dependency and contain presentation failures so rules can finish. Test a clean standalone Linux build with area spells from both sides, including lethal hits. Check mana, hand, deaths, next action availability and logs. Schedule this smoke test before the full Phase 7 release work.

## 4. Medium-priority gameplay findings

These findings follow from code paths and asset values. The scenarios below are proposed tests.

### P2.1 — Mage Pupil spends four mana to gain one

The active [Mage Pupil asset](../../Assets/_Project/Art/HearthstoneTable/Cards/TestCard_MagePupil.asset#L15-L25) costs four and has only a [one-mana gain](../../Assets/_Project/ScriptableObjects/Effects/Effect_GainMana1.asset#L15). The net cost is three mana with no additional benefit. [The AI](../../Assets/_Project/Scripts/AI/AIController.cs#L209-L211) rejects it, leaving the card in hand.

[Random construction](../../Assets/_Project/Scripts/UI/EffectTester.cs#L464-L485) samples 30 cards from 52 available copies. With two copies of Mage Pupil, the probability of including at least one is 1 − (22 × 21)/(52 × 51), approximately **82.6%**. This is a theoretical deck inclusion probability. Draw and play frequencies were not measured.

**Recommendation.** In Phase 2, resolve or quarantine placeholders for new decks while retaining compatibility with old saved lists. Avoid guessing a replacement from artwork.

### P2.2 — The AI misses some guaranteed wins

At eight health with no armour and one non-Taunt 1/1 minion, the human can be defeated by an AI with four mana, Fireball and a ready two-attack minion. [Spell targeting](../../Assets/_Project/Scripts/AI/AIController.cs#L167-L203) can spend Fireball on the 1/1 because six damage alone is insufficient. [The attack phase](../../Assets/_Project/Scripts/AI/AIController.cs#L237-L249) then considers attacks separately.

**Recommendation.** In Phase 6, check combined spell and attack lethal before spending resources on trades. Test the example and variations with armour, Taunt and insufficient mana.

### P2.3 — Opponent area spells lose lethal hit feedback

[PlayerHand](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L179-L185) emits CardResolved before CardPlayed. The [Player Two callback](../../Assets/_Project/Scripts/UI/EffectTester.cs#L393-L401) refreshes both boards between the events. [BoardDisplay](../../Assets/_Project/Scripts/UI/BoardDisplay.cs#L72-L90) clears the view lookup and skips dead minions. [AreaSpellAnimator](../../Assets/_Project/Scripts/UI/AreaSpellAnimator.cs#L84-L104) then skips missing views before it can hold lethal victims or capture their positions.

An AI Arcane Explosion against one one-health and one two-health minion can make the killed target disappear before its burst and damage number. The rules still apply damage.

**Recommendation.** Capture affected targets before refreshing either side. Verify equivalent human and AI casts with mixed lethal and surviving targets. Preserve the established moving-card and combat presentation.

### P2.4 — Play Again can carry presentation state into the next match

[Hero death](../../Assets/_Project/Scripts/UI/NativeHeroDeathPresentation.cs#L129-L136) caches the power's previous visibility. [New match setup](../../Assets/_Project/Scripts/UI/EffectTester.cs#L315-L326) hides both powers for mulligan, then changes face owners. [The subsequent reset](../../Assets/_Project/Scripts/UI/NativeHeroDeathPresentation.cs#L45-L68) can restore the defeated hero's old visibility.

The [single board in the active scene](../../Assets/Scenes/HearthstoneTable.unity#L44889-L44891) can also remain enabled across [direct restart](../../Assets/_Project/Scripts/UI/EffectTester.cs#L426-L429). [Board selection](../../Assets/_Project/Scripts/UI/RandomBoardTheme.cs#L14-L25) need not trigger the enable and disable hooks used by [chimney smoke](../../Assets/_Project/Scripts/UI/NativeChimneyInteraction.cs#L17-L24) and [corner interactions](../../Assets/_Project/Scripts/UI/NativeCornerInteractions.cs#L75-L106). The player and board models themselves are reconstructed.

**Recommendation.** Complete presentation teardown before applying fresh-match visibility and reset per-match interactions explicitly. Test Play Again after either side loses and after changing the chimney. Inspect both powers during the new mulligan. Compare direct replay with going through the menu.

### P2.5 — Timeout audio and smoke can end prematurely

[Timeout presentation](../../Assets/_Project/Scripts/UI/NativeTurnTimerPresentation.cs#L81-L101) starts sound and smoke. If an AI action queues effects, [the clock stops](../../Assets/_Project/Scripts/UI/EffectTester.cs#L187-L216) while [opponent completion is pending](../../Assets/_Project/Scripts/UI/GameManager.cs#L108-L134). [Timer LateUpdate](../../Assets/_Project/Scripts/UI/NativeTurnTimerPresentation.cs#L42-L45) can then destroy the actor carrying those effects in the same frame. [The existing timer verifier](../../Tools/VerifyNativeTurnTimer.cs#L29-L31) uses manual mode.

**Recommendation.** Let accepted timeout effects finish independently of the decision clock. Test normal AI play with queued actions. Verify exactly one turn advance and a fresh decision clock. No turn-rule failure was established here.

### P2.6 — The UI can suggest an unavailable action

[HasVisibleActions](../../Assets/_Project/Scripts/UI/EffectTester.cs#L62-L64) counts any affordable card. [Hand highlights](../../Assets/_Project/Scripts/UI/NativeHandCardPresentation.cs#L47-L54) also check minion capacity but omit target availability. [End Turn](../../Assets/_Project/Scripts/UI/NativeTurnButtonPresentation.cs#L27-L32) uses the broader hint. With empty boards, three mana, an already-used power and only Cone of Cold, the card can glow and End Turn can stay non-green even though there is no legal target. A full board with only an affordable minion creates another discrepancy.

**Recommendation.** Share a read-only legal-action query across hints, AI and the action validation path. Cover targetless spells, full boards and unavailable hero powers.

## 5. Database and expansion readiness

| Active pool at the baseline | Count |
| --- | ---: |
| Playable cards | 26 |
| Minions | 16 |
| Spells | 10 |
| Established source identities | 11 |
| Unmapped or ambiguous prototypes | 15 |
| Identified Mage | 7 |
| Identified Neutral | 4 |
| Identified Warrior | 0 |

The [scene pool](../../Assets/Scenes/HearthstoneTable.unity#L271714-L271744) excludes the separate Coin. The class tabs are display filters. Strict Mage plus Neutral enforcement today would allow just 22 identified copies at two per card. A valid deck needs 30. Keep existing decks playable while improving identity and eligibility data. See [card identity evidence](Current-card-parity-source.md).

- [Class mapping](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L281-L290) and [rarity and set marks](../../Assets/_Project/Scripts/UI/DeckCollectionEntry.cs#L74-L88) use separate switches. Move metadata into the card database so classification and presentation stay consistent.
- [Hero powers](../../Assets/_Project/Scripts/UI/GameManager.cs#L68-L77) are selected by player position. Associate them with chosen heroes in Phase 4.
- [Minion dragging](../../Assets/_Project/Scripts/UI/CardDragResolver.cs#L178-L184) supplies the default target, which [is null for a chosen target](../../Assets/_Project/Scripts/Cards/CardData.cs#L44-L65). A future targeted Battlecry needs a human target-selection step and a cancellation path before committing placement.
- [GameContext](../../Assets/_Project/Scripts/Core/GameContext.cs#L3-L10) carries the board alone. Direct [card](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L114-L162), [combat](../../Assets/_Project/Scripts/Core/Combat.cs#L7-L94) and [power](../../Assets/_Project/Scripts/Core/HeroPower.cs#L16-L23) calls lack active-turn authority. Normal UI callers already gate turns. Future callers should share an authoritative action boundary, including post-lethal rejection.
- [Shuffling](../../Assets/_Project/Scripts/Cards/PlayerHand.cs#L58-L63), starting player and random deck generation share Unity randomness with music, [highlight seeds](../../Assets/_Project/Scripts/UI/NativeMinionPresentation.cs#L43-L44) and [board sounds](../../Assets/_Project/Scripts/UI/NativeChimneyInteraction.cs#L44-L45). Separate gameplay randomness to support repeatable matches and future replay or networking work.

Retain the Core, Cards and Effects split. Add these capabilities incrementally as the relevant phases begin.

## 6. Performance and memory

### Collection rebuilds

[Adding or removing a card](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L173-L184) can [clear and recreate the deck list](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L247-L280) and [rebuild all eight library entries](../../Assets/_Project/Scripts/UI/FrontEndController.cs#L330-L343). [Content invalidation](../../Assets/_Project/Scripts/UI/NativeCollectionPresentation.cs#L179-L195) forces canvas layout and [rebuilds the projected visual hierarchy](../../Assets/_Project/Scripts/UI/NativeCollectionWorldContent.cs#L102-L125), including the visible card copies and tray. [Search input](../../Assets/_Project/Scripts/UI/NativeCollectionBook.cs#L195) also drives library rebuilds. The dirty flag avoids continuous full rebuilds when content and viewport size stay unchanged.

The [card prefab](../../Assets/_Project/Prefabs/HearthstoneTable/TableCard.prefab) contains 47 GameObjects. Its [collection wrapper](../../Assets/_Project/Prefabs/HearthstoneTable/DeckCollectionEntry.prefab#L422) adds three. Eight entries and eight projected copies imply approximately **800 GameObjects per full page reconstruction** before the deck list and additional details. This is a static estimate of construction work.

At `c020445` the full VerifyNativeCollection run exceeded 100 seconds after Unity slowed to about one frame per second. Focused browser checks passed separately at 1240 × 700 and 1200 × 900. The cause of the slowdown remains unknown. The [previous handoff](https://github.com/craig-middleton/hearthClone/blob/c020445509e0f83433fc14da26549f94aceb1c16/HANDOFF.md) records the limits of those checks.

### Other profiling targets

| Area | Observation |
| --- | --- |
| [Hand display](../../Assets/_Project/Scripts/UI/HandDisplay.cs#L32-L71) | Repeated refreshes destroy and recreate card views. |
| [Board display](../../Assets/_Project/Scripts/UI/BoardDisplay.cs#L58-L104) | Refresh reconstructs surviving minion views. |
| [AI actions](../../Assets/_Project/Scripts/UI/EffectTester.cs#L391-L401) | Multiple board refreshes and forced canvas updates can occur within one turn. |
| [Cameras](../../Assets/_Project/Scripts/UI/UIParticleBurstRenderer.cs#L47-L64) | Check the spell-burst camera and gameplay camera while opaque menus are visible. |
| [Combat](../../Assets/_Project/Scripts/UI/BattleEffects.cs#L59-L70) and [spell effects](../../Assets/_Project/Scripts/UI/AreaSpellAnimator.cs#L110-L148) | Snapshots, temporary objects, cameras and render textures have creation and disposal costs. |

Explicit cleanup exists for moving-card stages, particle meshes and combat snapshots. No major leak was established through static inspection. Profile frame time, allocation, live objects, render textures and camera work across repeated edits, searches, matches and restarts. Compare the same scenarios before and after any selective reuse or incremental updates. Protect the repaired mulligan and moving-card paths.

## 7. Asset integrity and development tools

[Build settings](../../ProjectSettings/EditorBuildSettings.asset#L7-L13) enable HearthstoneTable. The static scan traced serialized YAML dependencies against tracked project metadata and the installed package cache. It checked the working tree and the committed versions of modified assets.

| Check | Result |
| --- | ---: |
| Reachable project files including the active scene | 1,281 |
| Unresolved external GUIDs in the scan | 0 |
| Missing local object references in the active scene | 0 |
| Duplicate tracked asset GUIDs | 0 |
| [Menu source manifest](../../Assets/_Project/Art/NativeMenu/SourceManifest.json) entries located | 149/149 |
| [Collection source manifest](../../Assets/_Project/Art/NativeCollection/SourceManifest.json) entries located | 217/217 |
| Recorded hashes for files other than materials and prefabs | Matched |

Materials and prefabs undergo compatibility and component-processing steps. The hash comparison excludes those transformed files. The moving-card composite shader is reachable through serialized references. These checks establish reference resolution within the scan's scope. They cannot certify shader variants in a standalone player, dynamic lookups, exact client rendering or availability of external recovery exports on another machine.

### Historical authoring hazards

- [BuildHearthstoneTable](https://github.com/craig-middleton/hearthClone/blob/c020445/Tools/BuildHearthstoneTable.cs#L58-L64) copies TestScene over the production scene during regeneration. [Earlier instructions](../VISUAL_OVERHAUL.md#L51) also warn about this.
- [InstallFrontEnd](https://github.com/craig-middleton/hearthClone/blob/c020445/Tools/InstallFrontEnd.cs#L33-L37) destroys the existing frontend and [saves all open scenes](https://github.com/craig-middleton/hearthClone/blob/c020445/Tools/InstallFrontEnd.cs#L74-L77). This can overwrite subsequent menu and collection bindings or save unrelated work.
- [PrepareNativeCollection](https://github.com/craig-middleton/hearthClone/blob/c020445/Tools/PrepareNativeCollection.py#L42-L67) can write in place before reporting unresolved dependencies. [PrepareNativeMenu](https://github.com/craig-middleton/hearthClone/blob/c020445/Tools/PrepareNativeMenu.py#L113-L154) reports missing references without necessarily failing the run.

Separate historical regeneration utilities from supported maintenance. Validate scene identity, clean state, input dependencies and output paths before writes. Limit saves to the intended scene and flag obsolete instructions. No regeneration tools ran in this review.

## 8. Existing strengths to preserve

- Separate Core, Cards, Effects, AI and UI assemblies.
- Per-copy card identity for duplicate cards, shared deck validation, copy limits and match-entry checks.
- Target validation before spending mana, combat ownership checks and Taunt handling.
- Mulligan replacements drawn before set-aside cards return to the deck. Confirmation guards and cancellation of stale opening and menu callbacks.
- AI turn completion waits for accepted presentation work before handing control back.
- Separate moving-card rendering, explicit cleanup, and the repaired handoff between moving and resting card layers.
- Game-over evaluation considers both hero deaths, including simultaneous lethal damage.

These are reasons to favour incremental work over a wholesale rewrite.

## 9. Recommended remediation order

| Batch | Work | Recommended effort |
| --- | --- | --- |
| 1 | Isolate verification from real saved deck preferences, including recovery | High |
| 2 | Repair obsolete verification scripts and establish a regression baseline | Ultra |
| 3 | Protect legacy decks with stable identifiers and migration support | Ultra |
| 4 | Verify Linux player operation and address shader dependencies | High |
| 5 | Correct restart, AI area effects and timeout lifecycle | High |
| 6 | Profile collection and match performance | High |
| 7 | Address confirmed bottlenecks and repeat the measurements | Ultra |
| 8 | Safeguard historical development tools | High |

The [roadmap](../ROADMAP.md) gives completion criteria. Keep database expansion, new rules and broader AI planning in their assigned phases. Craig can prioritise individual batches without having to complete every future improvement first.

## 10. Roadmap and review boundary

The agreed order is **1** review and stability assessment, **2** proper card database, **3** gameplay mechanics and rules, **4** heroes, classes and deck management, **5** playable card expansion, **6** AI, **7** single-player completion and Linux release, **8** deferred visual polish and **9** optional multiplayer.

At review completion, local main and the recorded origin/main pointed to `c020445`. The read-only review changed no project files, touched no saved data, launched no Unity processes and made no commits or pushes. The 14 existing local changes were preserved. The later request to publish this report, the [plan](../ROADMAP.md) and the [rolling handoff](../../HANDOFF.md) covers documentation only.
