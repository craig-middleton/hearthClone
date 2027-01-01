# HearthClone — rolling handoff

1 January 2027. Use `git log -1` for the containing main checkpoint. The previous verified main was `1053b3b`. Overwrite this file in every main commit.

## Phase 5 batch 16A — stop here

[Hand interaction](Docs/Recovery/Phase-5-hand-motion.md) covers hover, pickup, dragging, cancellation and rejected drops. [Watch the comparison](Docs/Previews/Phase-5-16A-comparison.mp4) with 15B on the left and 16A on the right. The diamond shows the scripted pointer.

- A deferred hover exit tracks the moving card and the original entry footprint. A stationary pointer can keep the top card raised. The fan owns overlap order and allows only one accepted drag.
- The held card starts at the visible pose and keeps the grab point under the pointer. The source remains in its slot, hidden and non-interactive. Resolve against that slot before moving anything back. A pending minion target retains the same live origin.
- Cancelled or rejected cards return on their original view with recovered desktop timing. Previous CanvasGroup settings are restored. Escape, right-click, timeout, loss of focus and deactivation release the gesture.
- This commit includes presentation and input code, tests, the MP4 comparison and documentation. No scene, prefab, gameplay, deck, database, draw-path, accepted placement, targeting artwork or audio changes.

## Actual verification and limits

Unity 6000.7.1f1 used scratch projects with disposable company, product and configuration directories. The first Editor run passed 11 checks including native cards, drag, both hand layouts, outlines, targeting, placement, timeout, projection, draws and kept-card transitions for both starters. After refining overlap and stationary upper hover, five focused checks passed on the final scripts including [hand motion](Tools/VerifyHandMotion.cs), [input](Tools/VerifyCardDragInput.cs), native cards, both hand layouts and spell targeting.

Matched Linux runs completed 371 frames per side at 1240 × 700. A cancelled Arcane Missiles and invalid Frost Nova kept six cards and eight mana. Playing Wisp left five cards, eight mana and one minion. The silent 30 Hz recording uses staged input and fixed simulation steps. No full match, physical input latency, audio or frame-time review. Hover geometry and pointer grip use UI adaptations. Dynamic rotation and shadows lack verified bindings. The existing Editor Search startup exception and Linux ComputeBuffer cleanup warnings recurred.

## Next boundary

Craig selected **Ultra** for 16A. Stop and wait. Recommend **High** for reviewing the comparison and planning [16B](Docs/Recovery/Phase-5-presentation.md), hand reflow and draw arrival. Start with [HandDisplay](Assets/_Project/Scripts/UI/HandDisplay.cs), [NativeCardDrawPresentation](Assets/_Project/Scripts/UI/NativeCardDrawPresentation.cs), [HandFanLayout](Assets/_Project/Scripts/UI/HandFanLayout.cs) and [draw evidence](Docs/Recovery/ORIGINAL_CARD_MOTION.md). Measure single and consecutive arrivals and retained identities before editing. Recommend **Ultra** and pause before complex motion reconstruction. Only Craig can switch. Placement and summon continuity follow in 16C, targeting graphics in 17 and frame pacing in 18.

Follow the [nine phases](Docs/ROADMAP.md). Two heroes and 29 active choices remain live toward [six heroes and 100 cards](Docs/Recovery/Phase-5-expansion.md). Preserve mixed decks, [exact saved identities](Docs/Recovery/Phase-2-deck-compatibility.md), 13 saved-only prints, 26 aliases, both custom Nature spells and the two-mana Mage Pupil. Protect approved menus, collection, opening, mulligan, Coin audio, moving-card layering, 15A faces and 15B board effects. Continue isolated tests.

Craig's exports, Unity installation, scratch projects, logs and local HTML viewer remain outside Git. Keep the sibling `../HearthClone-private-8317ff0/` archive intact, including manifests, five Phase 8 page-turn files, early preview and recovery copies. Leave both ignored recovery scenes in place.
