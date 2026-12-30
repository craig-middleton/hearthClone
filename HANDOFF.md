# HearthClone — rolling handoff

30 December 2026. Use `git log -1` for the containing main checkpoint. Previous verified main was `50ab64e`. Overwrite this file in every main commit.

## Phase 5 batch 14 — stop here

[Coin audio](Docs/Recovery/Phase-5-coin-audio.md) is implemented on HearthstoneTable, the enabled build scene. The physical flip plays once for both starters. Local second-player receipt already worked and keeps its original timing and gain. The accepted Coin cast now plays the supplied mana-gain start and sustain instead of the generic Arcane Explosion impact. The registered Coin reference distinguishes both Mage Pupils. The short sustain does not block input. Opening cancellation and match reset clean up their own audio.

The opening library, installer, runtime presentation, two WAVs with Unity metadata, [opening checks](Tools/VerifyOriginalOpening.cs) and docs belong to this checkpoint. No scene, gameplay, deck, visual timing or layering changes. Scenes without the native library retain their old fallback. The cast visual is still generic. Avoid dormant shimmer and poof events. No exact spatial mix or subjective listening sign-off.

## Actual verification

- Unity 6000.7.1f1 used a scratch project with disposable product and company names and separate configuration directories. All six Editor suites passed for opening, Coin surface order, starting decks, nine moving-card projection cases across three viewports, native spells and AI parity.
- Compared a Linux baseline with two updated 1200 × 900 runs. Listener recordings matched both flip routes, local receipt and both cast clips with music on and off. Checked one grant with unchanged maximum mana, human drag and controlled AI play, cancelled drag, Mage Pupil separation, mute, interrupted playback, Play Again and menu cleanup. See the [evidence and limits](Docs/Recovery/Phase-5-coin-audio.md).
- Existing Unity Search startup exception and Linux ComputeBuffer cleanup warnings recurred. No manual speaker review, full-match run or performance assessment in this batch. Real saves and Craig's Editor were left alone.

## Next boundary

Craig selected **High**. Wait for his next request. Stay on **High** to review batch 14 and plan **15A**. Start with matched captures of the same card across collection, mulligan, hand, hover, drag and board. See [presentation plan](Docs/Recovery/Phase-5-presentation.md), `NativeCardFace.cs` and `NativeMinionPresentation.cs`. Craig also flagged the effects around played cards. **15B** covers readiness, Taunt, Freeze and other in-play indicators. Movement, arrow and frame pacing follow. Recommend **Ultra** and pause before complex material, shader or motion reconstruction. Only Craig can change the setting.

Follow the [nine phases](Docs/ROADMAP.md). Two heroes and 29 active choices remain live. [Six heroes and 100 choices](Docs/Recovery/Phase-5-expansion.md) are the goal. Preserve mixed decks, [exact save identities](Docs/Recovery/Phase-2-deck-compatibility.md), 13 saved-only prints, 26 aliases, both permanent custom Nature spells and the two-mana Mage Pupil. Protect approved menus, collection, opening, mulligan and moving-card layering. Continue isolated tests.

Craig's exports, Editor, scratch projects, recordings and logs are outside Git. Keep the private sibling archive `../HearthClone-private-8317ff0/` intact, including its manifests, five Phase 8 page-turn files, early preview and recovery copies. Both ignored recovery scenes stay in place.
