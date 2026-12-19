# HearthClone — rolling handoff

19 December 2026. Use `git log -1` for the containing main checkpoint.
Previous baseline be7b347. Craig requested Ultra for step 2 only, rarity
gem lighting, reflections and watermark contrast in My Collection. Stop
after push. Recommend High for visual review. Wait for Craig before further
work. Replace this document in every main commit.

## Completed

[Unity before and after](Docs/Previews/Collection-gem-lighting.png).
The four card detail materials in Art/NativeCollection/CardFrames now use
CollectionDetail.shader. The stone and its reflection use independent UVs.
The set stamp uses the original icon alpha, leaving unmarked parchment
untinted. Tools/InstallCollectionCardFrames.cs reproduces the UVs,
material inputs and sampler choices. No shared shader, font, card data,
match, mulligan, deck or menu changes.

## Verification and limits

- Captured pages 1–3 and the Mage filter at 1920 × 1080 with the existing
  30-card deck. Matched cloud phases on temporary instances in Play mode,
  including two times for Wisp and Blizzard. Page one also checked at
  1240 × 700 and 1200 × 900. Pixel differences stayed within the five
  marked cards' gems and description panels. Three live Mage captures
  confirmed moving reflections with the normal clock.
- Tools/VerifyNativeCollection.cs passed all 26 cards at both smaller
  sizes, including set and shader bindings, UVs, source speeds, text,
  filters, navigation, draft, scrolling and unchanged saved-deck bytes.
  Compiled the installer and ran the detail bake separately to preserve
  local lettering edits. Unity stopped on clean HearthstoneTable, 15
  roots, auto tick off, zero warnings or errors. No standalone or match run.
- The local recovery export, editor, scratch probes and full captures in
  chat outputs/Collection-Polish stay external. The shader uses recovered
  operations adapted to Unity's linear renderer. Exact client colour
  conversion is unverified. Six Basic cards and 15 unmapped prototypes
  still have no markings.
- For High review check Wisp's silver highlight, the stamp under
  Shieldbearer's Taunt, Arcane Bolt's faint helm and Blizzard's blue
  reflection. Compare both animation phases before tuning further.

## Local exclusions

Preserve the existing BelweStats.mat and FranklinRules.mat edits including
TMP scale ratios. These are also excluded from the step 2 checkpoint.

Preserve the other 12 unrelated files. MenuSequence.asset, Deck_25_mesh.mat,
Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/
TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs remain outside this commit.
