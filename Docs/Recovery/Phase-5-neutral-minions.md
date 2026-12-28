# Phase 5 batch 1 — two Neutral minions

28 December 2026. Baseline `765ecbe`. Both frontend scenes now contain 28 permanent definitions and 26 active choices. New decks and random draws use the active list. Existing slots keep every original reference through loading, play and rematch.

| Active position (one-based) | Available now | Print and DBF ID | Cost · stats | Permanent deck ID | Retained for existing decks |
| ---: | --- | --- | --- | --- | --- |
| 7 | [War Golem](../../Assets/_Project/ScriptableObjects/KeywordMinions/WarGolem.asset) | CS2_186 · 712 | 7 · 7/7 | `d54afda68d5442b6b3ab2cd7108d1a05` | Ancient Colossus · `71271437ff2b4c8ec9d2f0bc5e5b97e6` |
| 21 | [Sen'jin Shieldmasta](../../Assets/_Project/ScriptableObjects/KeywordMinions/SenjinShieldmasta.asset) | CS2_179 · 635 | 4 · 3/5 Taunt | `001b8ca30a2e4087b653cb2f6be2b6d3` | Shielded Guardian · `908ccdb689e8b651293079ea61486a43` |

## Evidence

I checked the first two records in the [candidate evidence](Phase-2-candidate-evidence.json) against the local 14 October DBF export, including the full JSON hash, collectible CSV, exact IDs, class, cost, stats, rarity, type, tribe, keywords and English rules. Neither card requires a chosen target, Charge or an on-play effect. Only Sen'jin has Taunt. Both are Free Neutral minions with no gameplay tribe. The [War Golem](https://hearthstone.wiki.gg/wiki/War_Golem) and [Sen'jin](https://hearthstone.wiki.gg/wiki/Sen%27jin_Shieldmasta) public records for these DBF IDs agree on stats and rules. [Blizzard's Sen'jin listing](https://hearthstone.blizzard.com/en-us/cards/635/) also confirms Taunt. The public set label is Legacy. The project records the export's BASIC set tag, consistent with its other Free Basic cards. This establishes neither Standard legality nor a specific live server build.

The installed bundle hash matched. Each recorded CardDef resolved through its owning GameObject to the exact card ID and portrait key. The imported [War Golem](../../Assets/_Project/Art/VerifiedCardPortraits/WOW_LEAD_043_D.png) and [Sen'jin](../../Assets/_Project/Art/VerifiedCardPortraits/W3_018_D.png) PNGs match the supplied Texture2D exports byte for byte. Their single full-rectangle sprites retain the original RGB and alpha. No web imagery was imported.

Only the two new names were baked with [PrototypeCardTypographyBaker](../../Assets/_Project/Editor/PrototypeCardTypographyBaker.cs) and the recovered Belwe font. Both captures contained lettering with no ink touching the border. The [library](../../Assets/_Project/Art/NativeCards/NativeCards.asset) keeps all 47 earlier title bindings. The existing compatibility renderer supplies the plain Free Basic panel and the board's Taunt presentation. No new card audio, effects or visual changes to existing cards.

## Compatibility and repeatable checks

The 26 original catalogue references remain first, including the Ancient Colossus under Art/HearthstoneTable. Each addition has a fresh GUID-seeded ID and an empty v1 alias. The Coin stays separate. Only the two active references changed. Neither stats nor positions translate saved cards. Keep every published definition on rollback. The [slot protections](Phase-2-deck-compatibility.md) apply to both retired IDs independently. No format, migration, class restriction or runtime rule changed.

Use a disposable Unity project with its own company, product and preferences. Run the tools below in Play mode at the HearthstoneTable hub.

- [VerifyCardDatabase](../../Tools/VerifyCardDatabase.cs) checks the original 26 keys and ordered release, exact print lookups, titles, portraits, copy limit and excluded alternate prints. Run [migration](../../Tools/VerifyDeckMigration.cs) and [archive compatibility](../../Tools/VerifyDeckCompatibility.cs) alongside it.
- [VerifyRetiredDecks](../../Tools/VerifyRetiredDecks.cs) runs against this release with in-memory data. It covers book searches, saved tray rows, declined and confirmed removals, original recovery bytes, mixed play and rematch. For the older stress case in a separate copy, use the first 26 catalogue entries and only original entries 12–26 as active.
- [VerifyBoardsAndCharge](../../Tools/VerifyBoardsAndCharge.cs) exercises both new cards on either side, including mana, targeting, summoning sickness, the AI and the forced Taunt trade. [VerifyStartingDecks](../../Tools/VerifyStartingDecks.cs) checks active-only random decks and the separate Coin. Keep the existing collection, frontend, hero and moving-card checks.

See [HANDOFF](../../HANDOFF.md) for this checkpoint's test results and limits.
