# Phase 5 batch 15B · Effects on played minions

1 January 2027 · Baseline `05e8720` · [Roadmap](../ROADMAP.md) · [Presentation plan](Phase-5-presentation.md)

Compare [before](../Previews/Phase-5-15B-before.png), [after](../Previews/Phase-5-15B-after.png) and [thaw](../Previews/Phase-5-15B-thaw.png). These are direct 1040 × 500 framebuffer regions from a 1920 × 1080 Linux player. The two six-minion rows were arranged for inspection. Six simultaneous thaws stress the placement of effects. Ordinary turns thaw the eligible owner's minions.

## Readiness and selection

The [green highlight work](Original-green-highlight-integration.md) already supplied two masks, a world shader and the original highlight plane. [BoardDisplay](../../Assets/_Project/Scripts/UI/BoardDisplay.cs) replaces its views on refresh. Selecting the same Wisp used to change the flare seed from 0.5939086 to 0.5668141 in the controlled run. It now stays at 0.5939086 through selection, cancellation and the later refresh. A weak table on [NativeBoardPresentation](../../Assets/_Project/Scripts/UI/NativeBoardPresentation.cs) stores the seed and freeze time by played minion instance. It never keys on portrait, deck ID or name.

[NativeMinionPresentation](../../Assets/_Project/Scripts/UI/NativeMinionPresentation.cs) requires the existing turn eligibility flag and `Minion.CanAttack`. A stale selection cannot override Freeze, death, zero attack, summoning sickness or a spent attack. [The supplied profiles](../../Assets/_Project/Art/NativeHighlights/SourceConfiguration.json) share HighlightGreenInPlay for states 4–6. State 7 uses HighlightGreenMouseOverInPlay. The four active changes are the colorize vector, colour intensity, intensity and flare speed. Pointer exit clears just the per-renderer overrides and reapplies the mask and seed. Selection keeps the targeting feedback. Attack snapshots suppress the ready glow.

## Taunt

[The shield source](../../Assets/_Project/Art/GrizzlyPrototype/Source.json) is Card_Play_Ally_Taunt. The shield waits 0.6 seconds, springs from 0.1 to 0.9775736 over 0.4 seconds and plays `taunt_shield_up` once at the start of the rise. Its board director tracks the individual minion through view rebuilds. Readiness follows the plain outline until the shield reaches full size. All Taunt minions use this path, including the historical Shielded Guardian.

[Grizzly's presenter](../../Assets/_Project/Scripts/UI/GrizzlyTauntPrototype.cs) still gates its separate 0.4833-second body animation by name and exact artwork. Its old portrait reference no longer matched [the corrected binding](Card-portrait-bindings.md). The study now points to the live `W6_239_D` sprite. This fixed a silent baseline even with Ironfur Grizzly on the board. The Linux fixture registered six shield starts for six instances, including two Shieldbearers, with no increase on selection, refresh or thaw. Taunt gleam, root fade, death effects and voice work are outside this pass.

## Freeze and thaw

The playable table previously displayed a flat opaque oval over frozen portraits and stat gems. [The narrow importer](../../Tools/PrepareInPlayFreeze.py) reads Craig's supplied `Interface-native-source` export and three supplied WAVs. The Ally spell table associates type 14 with `Card_Play_Ally_Frozen.prefab`, GUID `30dfeba50160a49888aa75e91fddb9e0`. The importer checks the source prefab hash, preserves local transform ancestry and excludes client scripts. The [resulting assets](../../Assets/_Project/Art/NativeMinions/Frozen) are tracked. The local exports are only needed for regeneration.

- The non-Mercenary branch enables the original hollow shell, frost and inner disk. Mist follows the source mesh. On refresh the new view reconstructs the current mist from the minion's seed and elapsed time. The old UI image is hidden on the native path.
- When an observed live minion thaws, [NativeIceShatter](../../Assets/_Project/Scripts/UI/NativeIceShatter.cs) releases the original shard system and its child burst at the minion's board position. Row layout must resolve before the first LateUpdate or the bursts cluster at the row centre. Each burst can finish independently of view replacement. Menu shutdown removes it. A dead or held minion does not generate an extra thaw.
- The status exit references three equal-weight `Shared_Frost_Impact_Small` clips with pitch 1–1.2 and volume 1. Cosmetic audio selection uses its own random stream. No additional turn delay or spell hit was added.
- The exported shader references were missing. The Linux compatibility shader uses source textures, alpha and an approximation of the shell reflection. The board particle shader uses additive blending on the two light textures and alpha on the shard atlas. Ordinary alpha on the light textures produced black rectangles in a discarded test build.

## Evidence and limits

The scratch Unity 6000.7.1f1 project used a separate company and product, disposable config directories and the enabled HearthstoneTable scene. The baseline and updated Linux builds each passed their scripted run. Fourteen corresponding PNGs had matching dimensions, including full-board views at 1240 × 700, 1200 × 900 and 1920 × 1080. Two additional updated moments cover the shatter and its decay. The full comparison gallery, raw captures and logs remain outside Git.

[In-play checks](../../Tools/VerifyInPlayEffects.cs) cover both seats, Charge, sleep, zero attack, spent and selected attackers, hover overrides, repeated board refresh, overlapping Taunt and Freeze, owner turn change, source meshes, shatter position, audio selection and menu cleanup. [Grizzly checks](../../Tools/VerifyGrizzlyTauntPrototype.cs) cover the separate body motion and two distinct shield births. The fixture forces Player One to start because a random AI opening with Shieldbearer legitimately plays an earlier cue. [GPU checks](../../Tools/VerifyOriginalHighlightRendering.cs) now use a disposable copy of the GPU-only plane through Unity's read-only Editor mesh API.

The Editor reported its existing Search startup exception. One long run exited unexpectedly during the native minion checks with a native shutdown error. The first nine checks passed and all six interrupted or pending checks passed on retry. The combined 15 checks include the 18-case shader comparison, native minions, placement and card dragging, moving-card projection, deck compatibility, Charge and parity, attack-impact assets, attacks in both directions and a queued mutual lethal case. The Linux players logged the existing ComputeBuffer cleanup warnings. No full match, frame-time profile, subjective audio mix review or exact source shader parity is claimed.
