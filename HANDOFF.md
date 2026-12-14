# HearthClone — rolling handoff

14 December 2026 · Opening screen only

Use `git log -1` for this checkpoint. Baseline 009d496 fixed collection visibility.
Craig requested Ultra for the opening screen only, paired screenshots, a main
commit and verified push, then a stop. High is appropriate for visual review.
Pause before further complex reconstruction and recommend Ultra. Craig controls
the setting. No further scope is authorised by this checkpoint.

## Included here

NativeMenuPresentation temporarily binds 18 renderer slots on the existing
closed box. NativeMenuLibrary stores the bindings and MenuSequence holds the
ten startup materials. StartupPaint.shader adapts the original paint, ring and
frame to this project. The existing scrolling and additive shader implementations
draw the centre spiral, spotlight haze and two light mote systems. The player now
reads the clip's _TintColor RGB curves. Back-face culling removes the long panels
behind the doors. The closed drawer is inactive until the drawer transition.

On completion or disable the renderer flags, materials and property blocks are
restored. The hub keeps its previous appearance, so the lighting can change at
the switch. No changes to camera curves, intro duration, input timing, hub
content, collection, saved decks, Coin, match or moving-card presentation.

## Evidence and limits

- Unity Game view, 1240×700. [Before at 0.70 s](Docs/Previews/Opening-0700-before.png)
  and [after](Docs/Previews/Opening-0700-after.png). [Before at 3.50 s](Docs/Previews/Opening-3500-before.png)
  and [after](Docs/Previews/Opening-3500-after.png). Captures replayed BeginIntro
  in Play at fixed steps and froze matching camera times. Particle seeds can vary.
- Tools/VerifyNativeStartup.cs passed on fresh Play at 1240×700. It checked
  all bindings, two particle systems, early and late haze values, camera motion,
  pause, blocked startup actions and restoration of materials, drawer and input
  at the hub. Zero errors or warnings in the test. Unity stopped on clean
  HearthstoneTable with 15 roots, auto-tick off, scale 1, capture delta 0.
  Restoring the previous Game view produced two size reduction warnings.
- Compatibility lighting uses the original DEFAULT white ambient, key and fill.
  The backlight object is inactive in the prefab. No substitute lighting or
  new animation was authored for it. Event-specific dressing, post-processing,
  client login timing and exact colour response remain unverified. No same-build
  client frame, standalone build, full gameplay or audio comparison in this pass.
- For a future authorised review compare the same camera times with a matching
  client recording. Check lighting at the hub switch before any further work.
  Collection backdrop bands, page turns and Play selector remain separate.

## Reproduction and local exclusions

Tools/InstallNativeStartup.cs rebuilds only MenuSequence from existing project
assets in clean stopped Edit. If rebuilding the whole menu, run it after
InstallNativeMenu. Do not edit Assets during Play. Serialize Tools/editor_api.py
calls and never expose credentials. The full external export in recovery/
Box-complete-source, recovery/box-bundles, and this chat's work/box-fsms.json,
thebox-il.txt, startup-uniforms and startup-frame are local evidence. GitHub
alone does not provide the original installation or the Editor.

Excluded local work remains untouched. Preserve ProjectSettings/TimeManager.asset,
the unfinished SourceCollectionPageTurn.shader and NativeCollectionTurnLibrary.cs
with their meta files, Tools/InstallNativeCollectionTurns.cs, and these four files.

- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat
- Assets/_Recovery.meta
- Docs/Previews/Native-hero-powers-first.png

Overwrite this rolling handoff in the same commit on main. Stage intended
files only and verify the remote after pushing.
