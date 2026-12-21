# HearthClone — rolling handoff

21 December 2026. Use `git log -1` for this main checkpoint. Previous main was `489387c`. Overwrite this single file in each main commit.

## Phase 1 remediation batch 4

[Review P1.4](Docs/Recovery/Phase-1-code-review.md) and the [roadmap](Docs/ROADMAP.md) guide this checkpoint. A clean build of the prior game with a runtime lookup probe already included URP Particles/Unlit and found it supported here. The suspected shader loss did not reproduce.

[AreaSpellAnimator](Assets/_Project/Scripts/UI/AreaSpellAnimator.cs) now takes a serialized URP ParticlesUnlit material from HearthstoneTable. NativeBoardStudy has the same binding to keep the existing component usable. Each scene changed by one reference only. InstallMageSpells assigns it for authoring. Runtime materials keep the existing shader defaults, supplied textures and additive blending. Missing or unsupported dependencies skip the cast effect with a warning. A guarded iterator handles setup and delayed animation failures and releases the cast stage and held views. No rules, deck code, animation timing or new visual assets changed.

## Verification and limits

- Unity 6000.6.9f1 built two clean Linux x86-64 players from an isolated export with the HearthstoneTable scene, separate product name and isolated XDG_CONFIG_HOME. No personal deck data was used. The second build report contained both the material and shader. Both players exited 0 on AMD Radeon 860M, OpenGL Core 4.6.
- [VerifyAreaSpellPlayer](Tools/VerifyAreaSpellPlayer.cs) ran from the scratch Assets folder with the flag and product name in its header. Through the live menu, opening and mulligan it reached manual play. PlayerHand and GameManager resolved Flamestrike, Arcane Explosion, Cone of Cold and Blizzard on both turns with a lethal and a survivor. Checks covered spent mana, card removal, damage, dead removal, transparent particle materials, pixels in each capture, stage cleanup and End Turn through turn 3. A ninth cast with the material deliberately disconnected logged the expected warning and resolved safely before the normal casts.
- No player exceptions or shader errors. Both players logged a ComputeBuffer disposal warning at shutdown. The build also logged a TextMeshPro shader pragma deprecation. No Vulkan run, autonomous AI, full visual review, installer execution, experimental scene playtest or injected mid-animation exception. A painted capture does not establish lethal feedback on every victim. The batch 2 intermittent manual Player Two End Turn observation did not recur here.

## Next boundary

High was recommended for this batch. The agent cannot inspect the actual setting. Stop here. Recommend **High for Phase 1 batch 5** when Craig resumes. Address P2.3–P2.5 in the review, covering Player Two lethal area feedback (EffectTester and BoardDisplay), restart cleanup (NativeHeroDeathPresentation and EffectTester) and timeout audio/smoke lifetime. Keep the nine phases, original-assets-only rule and Phase 8 visual polish boundary. Preserve the batch 3 deck archive and use isolated preferences for tests.

## Local exclusions

Preserve the 14 unrelated, uncommitted changes. They comprise BelweStats.mat, FranklinRules.mat, MenuSequence.asset, Deck_25_mesh.mat, Deck_50_mesh.mat, Deck_75_mesh.mat, ProjectSettings/TimeManager.asset, Assets/_Recovery.meta, Docs/Previews/Native-hero-powers-first.png, SourceCollectionPageTurn.shader and its meta, NativeCollectionTurnLibrary.cs and its meta, and Tools/InstallNativeCollectionTurns.cs. The scratch Unity project, focused probe and logs are external to Git.
