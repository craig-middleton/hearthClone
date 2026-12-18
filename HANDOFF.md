# HearthClone — rolling handoff

18 December 2026. Use `git log -1` for the containing main checkpoint.
Previous baseline 9674efb. Craig requested Ultra for My Collection card
details only. Stop after push. Recommend High and wait for visual review
before any more changes. Replace this document in every main commit.

## Completed

[Matched Unity captures](Docs/Previews/Collection-card-details.png).
DeckCollectionEntry fits the recovered Belwe stat and Franklin Gothic rules
fonts on visible book copies. NativeCollectionWorldContent uses the original
description UV2 and the set icon for each verified variant. The unassigned
study spiral and its stripes are gone from Ironfur Grizzly and Fireball.
Tools/InstallCollectionCardFrames.cs binds the original gem meshes, paints,
set icons and collection materials to the entry prefab in clean Edit mode.
No change to TableCard, card data, deck storage, gameplay, mulligan, match
presentation, menu, copy badges or navigation.

## Evidence and limits

- The local desktop Hearthstone Card Database Cards.json and raw CARD_SET
  table identify four common cards and one rare. Six Basic cards have no
  gem or stamp. The 15 prototypes without source IDs remain unmarked.
  The two set icons and rarity atlas byte-match Craig's local recovery
  export. The PNGs and baked assets are tracked. The database, full export,
  Unity, scratch probes and chat outputs/Collection-Detail are local only.
- Compatibility rendering uses the original gem cloud inputs and UVs,
  with TMP fitting and the existing surface shader. Exact client shader
  and type layout parity remain unverified. No full match or standalone run.
- Captured all four pages before and after at 1920 × 1080, the Mage filter
  and the first page at 1240 × 700 and 1200 × 900. Outside lower card faces
  only the two animated study mana gems differed between Full HD frames.
- Tools/VerifyNativeCollection.cs passed all 26 cards at both smaller sizes,
  including gem order, icon assignment, rules and stat fit, filters, page
  navigation, draft edits, tray scrolling, input projection and unchanged
  saved-deck bytes. Unity stopped on clean HearthstoneTable, 15 roots,
  auto tick off and zero warnings or errors.
- For High review inspect Wisp and Arcane Bolt on page one, Grizzly on
  page two and Blizzard on page three. Confirm contrast and spacing against
  Craig's screenshot. Wait for Craig before expanding scope.

## Local exclusions

Preserve all 12 unrelated files. MenuSequence.asset, Deck_25_mesh.mat,
Deck_50_mesh.mat, Deck_75_mesh.mat, Assets/_Recovery.meta, ProjectSettings/
TimeManager.asset, Docs/Previews/Native-hero-powers-first.png,
SourceCollectionPageTurn.shader and meta, NativeCollectionTurnLibrary.cs
and meta, and Tools/InstallNativeCollectionTurns.cs remain outside this commit.
