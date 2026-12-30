# Phase 5 batch 15A · Card faces

30 December 2026 · Baseline `ebceff9` · [Roadmap](../ROADMAP.md) · [Presentation plan](Phase-5-presentation.md)

Compare the same eight face objects at 1240 × 700 [before](../Previews/Phase-5-15A-before.png) and [after](../Previews/Phase-5-15A-after.png). Check Shieldbearer and Wisp for stats and tribe, Frost Nova for the school plate, Arcane Missiles for wrapping and the Coin for artwork. These are unedited Unity player captures on a test background.

## What changed

- The [Coin definition](Coin-card-binding-source/GAME_005.CardDef.json) points to `coin_D.psd:5839c0547088885449a462a81548aca9`. The supplied manifest resolves this portrait through `cardtexture_base_global-244154c1-texture-1.unity3d`. The [512 × 512 export](../../Assets/_Project/Art/VerifiedCardPortraits/coin_D.png) replaces a 128 × 128 mana icon on the card face only. PNG SHA-256 `6e953cdc25ecb8ce8c69ffb783469e32a96b798a26b3765da13b19e8b657ce19`. Keep the mana icon, physical flip and audio independent.
- [NativeCardFace](../../Assets/_Project/Scripts/UI/NativeCardFace.cs) uses the study surfaces and the collection's five matching frame textures on the table. The frame files have the same pixels with uncompressed, trilinear mipmaps. Preserve the existing portrait UVs, silhouette, material channels and gem order. Curved titles still resolve by card reference. Only their sampling changed. [The baker](../../Assets/_Project/Editor/PrototypeCardTypographyBaker.cs) carries those import settings forward.
- The table and book share Belwe stat sizing, Franklin rules spacing and print fittings. Attack and health have room for 42-point text. The school anchor follows the plate. The Coin and historical Mage Pupil spell keep a plain panel. Short endings and bold runs are formatted for display, including cloned cards. Search and rules retain the original text.
- Tribe uses the recorded print, including Undead for Wisp and Draenei for Shieldbearer. The five supported Common prints and Rare Blizzard use their set marks and stones. Rebinding to a plain face clears the fittings. Use the current study asset and append new title bindings. The historical study installer predates this catalogue and these references.

## Verification and limits

Unity 6000.7.1f1 used a separate project, company, product and configuration directories. A reused cache produced missing-script warnings, so the baseline was rebuilt from a clean import. The comparison uses that clean baseline and the updated Linux player on HearthstoneTable.

Ten Editor suites passed. [Card study](../../Tools/VerifyNativeCardStudy.cs) and [collection](../../Tools/VerifyNativeCollection.cs) checked identities, plates, title and portrait bindings, layers and reuse. Native cards and layout covered concealment, clones, hover and screen edges. Additional checks covered moving-card projection, Coin order, starting decks, drag input, the original opening and deck compatibility.

All 19 before/after pairs matched in dimensions. Neither run reported overflow across 474 label samples. Attack and health increased from 27.7 and 26.9 to 42 in the sampled faces. The capture harness used all 42 definitions plus the Coin at 1920 × 1080 and sampled sheets at 1240 × 700 and 1200 × 900. It also captured the collection, mulligan, hand, hover and drag. The hand and board were arranged in manual mode for repeatable comparisons. The opponent's revealed cards are intentional. The board minion provides scale only.

The existing Unity Search startup exception appeared in the Editor and both players logged ComputeBuffer disposal warnings. The held capture shows the source and dragged card together at drag start. Review that transition in batch 16. The checks do not certify a full match, every lighting or motion state, or exact source shader reproduction. In-play status effects belong to 15B. Movement, targeting and frame pacing remain separate.
