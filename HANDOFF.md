# HearthClone — rolling handoff

3 December2026. HIGH normal-opening visual review completed after the verified/pushed
37315f7 glow checkpoint. Use git log -1 for this containing review commit. This single
handoff is included in the SAME main commit; verify push before claiming success.

Latest review: actual1136x768 normal first TWO PLAYER turns completed through real
UI drag/clicks, unchanged75s clock/decks/mana/AI, no model injection. AI started;
human Shieldbearer firstturn; secondturn Coin then Warhorse prototype.7captures and
trace external chat outputs/Opening-review;3selected snapshots tracked inDocs/Previews.
Details/findings: Docs/Recovery/First-two-turn-visual-review.md. New work is review
and evidence only: no production gameplay/scene/layout changes. No exact-game claim.

Latest final state: referenceGameView selection restored, PlaySTOPPED, auto-tickOFF;
HearthstoneTable clean14roots. Prior glow tests below were not rerun this review.
Next recommend ULTRA and PAUSE for source opening/mulligan/hero intro/deal/draw/play
sequence reconstruction. First inspect large hover/name rasterization because names
are visibly compressed; prototype rider-card portraits are unresolved, not guesses
to silently replace. Preserve source glow, camera/mana geometry and unrelated4files.

## User target and effort boundary

Exact user reference:
/home/craig-middleton/Pictures/Screenshots/Screenshot From 2026-11-13 13-25-59.png
568x384; card appearance/placement and green glow. Opening through FIRST TWO PLAYER
TURNS (intervening opponent turns included) is current scope. Only original laptop
install/Desktop/recovery assets, source transforms/motion/audio; Ubuntu compatibility
integration permitted. No generated replacement art, invented tweens or board plates.
Screenshot's10mana/Warlock/fullboard composition is an appearance reference, not a
legal opening or mandate to change the Mage class. Do not restart broad audits.

Craig resumed the recommended HIGH review with continue. Normal opening captures
and comparison are now complete as a focused review; source reconstruction is next.
Recommend ULTRA and pause for his switch/continue. Actual UI effort cannot be inspected
or changed by agent. Credits/refill resumes this checkpoint exactly.

## Completed here

- Recovered original Custom/Selection/Highlight DXBC from installed bundle bytes,
  despite dummy exported shader files. Source arithmetic now ported: planar maskUV0,
  original radialUV1 flare, authored vertex-red weights, rawVector colours, quadratic
  colour/alpha, straight-alpha blend, original GenFX_Lines, scaled clock/20 and one
  fixed original-style Random.value seed per actor. No invented mote/noise effect.
- Replaced hand RawImage quad with NativeHandHighlightGraphic: original32vertices/
  111indices, bothUV channels and vertex colours; source seed rides unusedUV1.z;
  existing input/fan/drag/eligibility ownership retained; no per-card material clones.
- Corrected minion/taunt masks using original camera and recovered R8 pass/kernel
  sequence. Body2submeshes only, plus enabled settledtauntshield; sourcegemshaders
  lack Highlight tag and are excluded. Complete oval/shield contours now visible.
- Hand uses its GenFX_HighlightGreen profile; minion/power InPlay profile. Exact
  source static power silhouette replaces corrupt generated power mask. Only new
  copies of authenticated original textures; five SHA256 checks/provenance recorded.
- Narrow canonical authoring Tools/InstallOriginalHighlights.cs avoids broad
  SaveAssets and changes no scene/layout. Older broad minion/power/hand installers
  are historical and can regress these bindings: reapply narrow pass if rerun.
- Source evidence/docs: Docs/Recovery/Native-highlight-shader-audit.md,
  Native-highlight-assets-source.md, Original-green-highlight-integration.md,
  Green-highlight-source/{Manifest,Capture-material-tags}.json and DXBC/disassembly.
  Art/NativeHighlights/SourceConfiguration.json includes exact material/plane data.

## Actual verification and limits

- Fresh production compilation clean. Narrow installer completed on2December and3December; final source repeat/filter/noMip
  importer settings verified against source metadata without extra lossycompression.
-3December VerifyOriginalHighlightRendering passed18 actual world/UI GPU cases
  against independent DXBC register oracle, after final test cleanup correction.
-3December VerifyNativeHandOutlines passed actual32vertexCanvas geometry/UV0/UV1/
  RGBA, stable seed/shared material, source profiles, affordability/boardcap,
  raycasts/clipping, inactive turn/concealment, drag ghost, mulligan/collection.
  Unity6.6 GetMesh is no-arg/engine-owned. RawMesh channel getters returned empty
  during live fixture; expected values now come from authenticated original source
  JSON. Root cause of raw getter behaviour is NOT certified.
-2December actual1136x768 frozen full-row capture inspected (same2x referenceaspect),
  6ready+one0ATK unlit. Complete original oval/taunt halo visible. Matching OFF frame
  isolated effect. Preview precedes the final3December source sampler correction;
  no fresh full-row capture after that correction. This disposable10mana/7friendly/4enemy/8hand fixture is NOT normal
  first-turn balance. Tracked preview Docs/Previews/Original-green-highlights.png.
- Previous c43405b normal opening3/4, native-card and both-side placement checks
  remain prior evidence. NO fresh normal first-two-turn visual capture/fullmatch
  in this glow commit. No standalone build/audio listening/profile/exact-parity claim.
- Final HearthstoneTable loaded, clean/notdirty,14roots; PlaySTOPPED, auto-tickOFF,
  compilingfalse. Console cleared AFTER diagnostics; then0errors/0warnings. Live
  Editor GameView-size reduction warnings flooded while testing, stopped withPlay;
  not source-shader warnings. Reference fixture restore ran; no fixture was saved.

## Remaining and next concrete step

HIGH capture/review completed above. Captures show correct eligibility states but
compressed names, prototype identity/art duplication and mixed mulligan presentation.
Hover still needs its own large-card comparison. Do not call settled snapshots or
source math/flag tests complete animation/visual parity.

Then ULTRA for original opening/intro/deal/draw/play sequences one action at a time.
CPU raster edge coverage/depthclip/UNORMlastbits and local shader phase origin remain
compatibility limits; full lighting/compositor/hover profiles unfinished. Native full
hand/hover, rarity/tribe/class metadata,15prototype card identities, general summon/
death/freeze/power/AoE presentation and broader modern mechanics remain incomplete.
Both hero sway/breath already0; do not falsely fix inactive defaults. Preserve prior
original portraits, approved board/mana mesh, heightmatch/FOV34.870445 and rowanchors.

## Workspace / safe continuation

Project: /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
Chat work/captures: /home/craig-middleton/Documents/Codex/2026-11-28/continue-hearthclone-in-home-craig-middleton
GitHub https://github.com/craig-middleton/hearthClone.git — main withGitLFS.
Unity6000.6.9f1 open; use Hub if needed, never launch Editor binary in restrictedshell.
Never AnimationClip.SampleAnimation mixed original exports (nativecrash); evaluate
selected channels only. Never execute/import original managed client logic.
Tools/editor_api.py privately validates project/reads ignored localhostcredentials;
never print tokens/descriptors. Session network permission granted3December; fresh
session may require narrow network grant for localhost/GitHub. Commands serialize;
finish longscript beforecapture/anotherexec. Restore fixture GameView selection before
stop; auto-tickOFF afterward; never save fixtures. Scripts with longtimeout also need
longHTTPtimeout via editor_api.request. Source originals outsideGit under if-x20/recovery,
Desktop exports, Steam Hearthstone install; bytecode/texture/mesh copies here are tracked.

## Preserved local edits — EXCLUDE

Unrelated/unowned; leave untouched/uncommitted:
- Assets/_Project/RecoveredDecks/Deck_75_mesh.mat (preexisting)
- Assets/_Project/RecoveredDecks/Deck_50_mesh.mat (appeared between2/3December resumes)
- Assets/_Recovery.meta (preexisting)
- Docs/Previews/Native-hero-powers-first.png (preexisting)

All intended glow source/code/assets/evidence and docs belong in this checkpoint.
Do not claim push succeeded until origin/main equals local main; no follow-up commit
solely to insert this commit hash into the handoff.
