# HearthClone — rolling handoff

2 January 2027. Use `git log -1` for the containing main checkpoint. The previous verified main was `6fea398`. Overwrite this file in every main commit.

## Phase 5 batch 16B — stop here

[Hand reflow and draw arrivals](Docs/Recovery/Phase-5-hand-reflow.md) follow [16A hand interaction](Docs/Recovery/Phase-5-hand-motion.md). [Watch the comparison](Docs/Previews/Phase-5-16B-comparison.mp4) with 16A on the left and 16B on the right.

- HandDisplay preserves compatible views by exact CardInstance. It retires departed copies synchronously. Fan slots follow model order independently of temporary hover order. Existing pickups, returns and deferred targeting keep their owners.
- HandFanLayout moves surviving cards from their displayed positions. New slots, explicit reorders and the reserved opening layout still place immediately. Queued copies stay hidden until their own movement. The friendly hand opens after reveal and the concealed hand opens at flight start.
- NativeCardDrawPresentation shares the projection stage between consecutive flights. EffectTester no longer rebuilds minions on draw completion, which had caused one render without their frames.
- This checkpoint includes runtime presentation, regression tools, the comparison and documentation. Rules, card data, saves, scenes, prefabs, approved layouts, targeting artwork, opening paths and audio are unchanged.

## Verification and limits

Unity 6000.7.1f1 used separate projects, disposable product and company names and isolated editor and player configuration. A first Editor process exited unexpectedly after six passes. A batch-mode retry lacked Game View and virtual cancellation input, then exited during a draw test. The interactive retries covered the affected checks. A copied scratch build with missing script bindings was discarded. The final player used a clean import. The pre-existing Search startup exception and Linux ComputeBuffer cleanup warnings recurred.

The final two graphical Editor runs passed nine checks including reflow, startup and restart, ordered draws, burn and fatigue, concealment, input, projection, targeting and both kept openings. Both Linux runs completed 655 frames with ten friendly cards, five mana and three minions. The recording includes both fans and a staged full hand. The timing of each slot is a local adaptation with the existing source draw paths and serial queue. Friendly arrival still accelerates rapidly over its final frames. No full-match, listening or performance claim.

## Next boundary

Craig selected **Ultra** for 16B. Stop and wait. Recommend **High** for review and planning [16C](Docs/Recovery/Phase-5-presentation.md), accepted release through placement and summon. Start with [CardView.Release](Assets/_Project/Scripts/UI/CardView.cs), [CardDragResolver](Assets/_Project/Scripts/UI/CardDragResolver.cs), [BoardDisplay](Assets/_Project/Scripts/UI/BoardDisplay.cs), [NativeMinionPresentation](Assets/_Project/Scripts/UI/NativeMinionPresentation.cs) and [placement checks](Tools/VerifyMinionPlacement.cs). Trace the exact copy, slot and board actor for both seats. Keep deferred targeting, mana and effect order intact. Recommend **Ultra** and pause before complex motion reconstruction. Only Craig can switch. Targeting graphics follow in 17 and frame pacing in 18.

Follow the [nine phases](Docs/ROADMAP.md). Two heroes and 29 active choices remain live toward [six heroes and 100 cards](Docs/Recovery/Phase-5-expansion.md). Preserve mixed decks, [exact saved identities](Docs/Recovery/Phase-2-deck-compatibility.md), 13 saved-only prints, 26 aliases, both custom Nature spells and the two-mana Mage Pupil. Protect approved menus, collection, opening, mulligan, Coin audio, moving-card layering, 15A faces and 15B board effects. Continue isolated tests.

Craig's exports, Unity installation, scratch projects, logs and local HTML viewer remain outside Git. Keep the sibling `../HearthClone-private-8317ff0/` archive intact, including manifests, five Phase 8 page-turn files, early preview and recovery copies. Leave both ignored recovery scenes in place.
