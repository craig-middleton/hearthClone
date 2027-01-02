# Phase 5 batch 16B · Hand reflow and draw arrivals

2 January 2027 · Baseline `6fea398` · [Roadmap](../ROADMAP.md) · [Presentation plan](Phase-5-presentation.md)

[Watch the comparison](../Previews/Phase-5-16B-comparison.mp4). The left side shows 16A and the right shows 16B. Each side is 1240 × 700. The white diamond marks the scripted pointer. The first play uses a drag. The next two plays and the draws use match calls on a staged hand after the normal opening.

| Time | What to watch |
| --- | --- |
| 1.9–4.5 s | Three Wisps leave from the left, middle and right. The remaining copies close each gap. |
| 5.0–7.0 s | The hand holds its width through the Arcane Missiles reveal, then makes room. Step from frame 208 to 209 to compare the frames around the three minions. |
| 7.5–11.6 s | Arcane Intellect leaves the hand. Two identical Frostbolts arrive in order and each gets its own slot. |
| 12.3–14.1 s | The upper hand opens for a concealed card. |
| 14.6–17.9 s | The same friendly card stays raised as another draw lands. |
| 18.9–21.8 s | A tenth card arrives. A further draw burns without opening another slot. |

## How it works

[HandDisplay](../../Assets/_Project/Scripts/UI/HandDisplay.cs) matches each surviving view by `CardInstance`, including when another copy of the same print leaves. An unchanged hand retains the fast path. A disabled destination, changed face or incompatible binding requires a fresh view. Removed cards deactivate before the drag resolver returns. The visible fan and the full model can have different counts while draws wait.

[HandFanLayout](../../Assets/_Project/Scripts/UI/HandFanLayout.cs) starts each retained card from its actual pose. A second hand change can interrupt it without a jump. New slots, explicit reorders and the opening layout use immediate placement. Hover smoothing takes over from the current pose on pointer changes. A returning card keeps the [16A](Phase-5-hand-motion.md) return and tracks its new slot. The kept opening still reserves the Coin separately.

[NativeCardDrawPresentation](../../Assets/_Project/Scripts/UI/NativeCardDrawPresentation.cs) keeps pending and moving copies hidden and non-interactive. Friendly slots join at the start of the final approach. Concealed slots join when their flight starts. Consecutive draws reuse the projection camera, overlay and render texture until the last flight finishes. A changed destination can rebind without restarting the flight. The manual upper hand remains immediately visible. Rule resolution, draw order, input availability, deck counts and burn or fatigue behavior are unchanged.

The baseline also showed one render with missing minion frames on friendly landing. [EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) used to rebuild the board in the completion callback during LateUpdate. That callback now refreshes the hand and face controls. Gameplay actions still refresh the board normally.

## Evidence and adaptations

The [draw audit](ORIGINAL_CARD_MOTION.md) records the established curves and projected geometry. The [16A assembly hashes](Phase-5-hand-motion.md#motion-evidence-and-limits) identify the newer local metadata. No client assembly or raw IL is added.

| Source evidence | Use in 16B |
| --- | --- |
| `ZoneHand.FocusCard` at `0242–02bf` and `0738–0773` | Normal retained copies use exponential ease-out. Position takes 0.5 s on the friendly side and 1.5 s on the enemy side. Rotation and scale take 0.25 s. The shorter movement branch belongs to hand enlargement. |
| `DrawFriendlyCardWithTiming` state machine 531 at `0039–0042` and `06ce–06d3` | The new copy keeps its slow style, a 1.5 s reveal and a 0.5 s exponential ease-in to the hand. The other cards move with the ordinary style. |
| `DrawOpponentCardWithTiming` state machine 535 at `0069–0078` and `00ca–010d` | The concealed hand refresh precedes the unknown-card path. The moving back follows the existing 1.75 s path. |
| `ZoneHand.CalcCardCountAndScrunch` at `001b–0031` and `GetCardSlot` at `0001–003a` | The source accounts for pending cards and reserved positions. HearthClone admits one slot per queued draw. |

The precise slot admission policy is a local adaptation. The source also refreshes dirty zones and can release the draw tracker earlier. HearthClone keeps its existing serial queue per seat. The original friendly curve accelerates into the hand, so the last 30 fps interval can still cover substantial distance. The projected endpoint and actual remaining inter-frame travel are separate measurements. No substitute easing, extra pause, accelerated draws or crossfade was introduced.

## Verification

Unity 6000.7.1f1 used scratch projects, a verification company and product, and separate configuration paths. The matched standalone captures have 655 frames per side at a target of 30 fps. Both runs ended with ten friendly cards, five mana and three friendly minions. The driver used identical action frames and followed the same copy for hover. It buffered screenshots before encoding.

- At frame 149 the baseline left card moved from x 517.85 to 491.93 pixels in one refresh. The retained view held x 517.85 through frame 194, then moved to 508.26 on frame 195 and 491.93 at landing on frame 209. The three minions kept their frames at the updated landing.
- [First draw and restart](../../Tools/VerifyOriginalDrawAndDecks.cs) checked all four projected corners at the endpoint and the live view after landing within 1.5 pixels. At frame 208 the most distant moving corner still had about 151 pixels to travel in the last interval. This follows the source ease-in and remains visible in slow motion. The concealed draw's last sampled difference was under 0.1 pixel.
- [Hand reflow](../../Tools/VerifyHandReflow.cs) exercised duplicate definitions, interrupted movement, hovering and returning on both fans. [Arcane draw presentation](../../Tools/VerifyArcaneDrawPresentation.cs) covered view retention, forced rebind, one slot at a time, shared projection stage, unchanged board actor, unrelated input, AI immediate spending and menu cleanup.
- The two final graphical Editor runs passed nine checks in total. Additional 16A hand-motion coverage passed earlier. The graphical runs included instance reordering and concealment, drag cancellation, targeting on both sides, nine projection cases at three sizes, kept openings for both starters, Arcane Intellect rules including burn and fatigue, and the three tests linked above.

Two earlier Editor sessions ended with native crashes. The batch session lacked the Game View and virtual input required by two tests. The affected checks passed in graphical retries. A separate scratch player with missing script references was discarded and built from a clean import. The existing Editor Search startup exception and Linux ComputeBuffer cleanup warnings recurred. These recordings are staged comparisons, with no full-match, listening or performance claim.

[16C](Phase-5-presentation.md) covers the accepted card's transition onto the board, including the summon and deferred targeting. This pass changes how the cards left behind move.
