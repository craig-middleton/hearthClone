# Phase 5 batch 14 · Coin audio

30 December 2026 · Baseline `50ab64e` · [Roadmap](../ROADMAP.md) · [Presentation plan](Phase-5-presentation.md)

## Three events

- **Flip.** Both starting orders in HearthstoneTable use [OriginalOpening](../../Assets/_Project/Art/NativeCoinOpening/OriginalOpening.asset). The existing [flip evidence](Opening-finish-order-source/Opening-sounds.json) identifies `FX_MulliganCoin03_CoinFlip.wav`. Its tracked GUID and SHA-256 matched. The old slot was empty. [Flip](../../Assets/_Project/Scripts/UI/NativeOpeningSequence.cs) now plays it once after starting the existing drop and glow clips at deal age 2.47 seconds. Gain 0.7, pitch 1. No change to animation dispatch, fourth card, lights, selection or stacking. Shimmer and poof remain disabled per the [receiver finding](Opening-sequence-integration.md).
- **Receipt.** The friendly second player already had a separate `the_coin_card.wav` cue on Coin2Card, half a second after confirmation. The baseline recording confirmed playback, so the gain stays at 0.35. The first-player branch still grants the opponent's Coin without playing the local receipt. One owned 2D source handles both opening cues. Cancel, disable and the next Begin stop and release it. [Installation](../../Tools/InstallOriginalOpening.cs) checks all four bindings. Only the library references were updated in place. The broad scene installer was not run.
- **Spending.** [EffectTester](../../Assets/_Project/Scripts/UI/EffectTester.cs) supplies the granted card reference and opening library when binding [BattleEffects](../../Assets/_Project/Scripts/UI/BattleEffects.cs). Both hands already publish accepted casts through CardResolved. The queued Coin starts its own audio and skips the generic Arcane Explosion impact. The presentation retains its existing visual and input duration. A separate volume curve runs without extending the queue. Reset stops the start cue and retires the temporary source. No matching by name, mana effect or school. The historical Mage Pupil spell shares the effect but keeps its old presentation. The active minion is also unaffected. Scenes without the native opening library keep their previous behaviour.

## Why those two cast sounds

Followed the supplied base [GAME_005 record](Coin-card-binding-source/GAME_005.CardDef.json) through the local manifest and serialized references. The filename and actual effect root differ. The empty sound override list on the card does not rule out audio inside the effect.

| Step | Verified link |
| --- | --- |
| Play effect | `Holy_Untargeted_FX.prefab` GUID `9abe2b276b167a9459cc37d1d50b1660` maps to `initial_base_global-41caf0cf-prefab-12.unity3d`, root `-3734806530679133961`, `ReuseFX_Holy_BuffImpact_ManaGain_Hero_Super`. |
| Active child | SuperSpell `3071782026345097463` enables the friendly area effect with zero delay. External file 8 resolves to `initial_base_global-41caf0cf-prefab-3.unity3d`, component `8695582295512710279` on `ReuseFX_Holy_Untargeted_01`. |
| Start | The Action event enters ActionState1. AudioPlayClipAction uses external file 14, `initial_base_global-ffbd77eb-prefab-11.unity3d` SoundDef `-5663946588880188586`. Delay 0, volume and pitch 1. |
| Sustain | ActionState2 plays the local source with SoundDef `7280571299114450055`. The scaled SoundVolume curve rises from 0 to 1 with slopes 0 and 2. The 0.7 s wait ends during that rise. ActionState3 stops particles. ActionFadeOut starts at 1 and falls linearly to 0 in one second. Omit the remaining silent time. The source WAV is longer than the entire audible interval, so no repeat is needed. |

Both logical clips resolve in `soundspell_base_global-ffbd77eb-audio-11.unity3d`. Both SoundDefs have no random alternatives and fixed pitch and volume multipliers. The two mono 48 kHz WAVs are from Craig's supplied audio export. Their file digests identify the exported audio. The original compressed resources use another encoding.

| File | Logical GUID / AudioClip path ID | SHA-256 |
| --- | --- | --- |
| Holy_Targeted_Start_01.wav | `a1ed1dc4df5e8574d9e3109c074342af` / `911292473258555175` | `97a828f756f1b5d765aebe3c67eb455803cb759afd2e32697b07f22f6611d4eb` |
| Holy_Targeted_Loop_01.wav | `4dd46d33cdc47ec4e92d21ce57b45531` / `-6065507415444410303` | `32b295331efe0749f7a554c669bbdf536d87c7ea69068b4165e809a049378fbd` |

## Verification and limits

Used Unity 6000.7.1f1, a scratch copy with its own company and product, isolated Editor and player configuration directories and disposable preferences. No scene authoring or real saves. Only HearthstoneTable is enabled for the Linux build.

- All six Editor suites passed. [Original opening](../../Tools/VerifyOriginalOpening.cs) now checks the four clip bindings, source creation, reuse and release. [Coin surface order](../../Tools/VerifyCoinSurfaceOrder.cs), [starting decks](../../Tools/VerifyStartingDecks.cs), [moving-card projection](../../Tools/VerifyMovingCardProjection.cs), [native spells](../../Tools/VerifyNativeSpells.cs) and [AI parity](../../Tools/VerifyAIParity.cs) also passed.
- A scratch Linux player at 1200 × 900 recorded one channel at the Unity listener, 48 kHz, with event sample positions. Compared the output to the source waveforms by cross-correlation, resampling the 44.1 kHz references. The baseline silent flip with music off became a clear match at gain 0.70. Both starters produced one flip per complete opening. Friendly receipt remained at 0.35 with no equivalent on the opposing branch. The two old Arcane Explosion matches on Coin casts disappeared. Both casts now match the start and sustain clips. The legacy Mage Pupil still matches its old cue.
- Both starters went through mulligan and an actual turn change. The first run used a local drag and a controlled opponent hand with a two-mana follow-up through AIController.TakeTurn. The harness set one current and maximum mana to check one grant, unchanged maximum, exactly one accepted cast and input return. It also cancelled a drag, tested the minion presentation path directly, reset mid-cast, muted the listener, replayed and returned to the menu. A second updated run reversed which starter had music enabled. It confirmed the same cue matches and checked menu interruption during casting, active receipt and flipping. Both runs passed.
- Output uses 2D compatibility playback. No exact source mixer or spatial equivalence claim. The Coin still uses the existing generic visual. No new cast graphics, unverified shimmer or poof, or changes to rules or decks. Speaker listening and subjective balance remain open. The existing Unity Search startup exception and Linux ComputeBuffer cleanup warnings recurred.

Local recordings, logs and disposable player harnesses stay outside the repository. To repeat the output check, capture the active listener only in a scratch build. Mark flip, confirm, accepted cast and reset. Run both starters with and without music. Check for one start and a simultaneous short sustain, no generic impact on the Coin, unchanged Mage Pupil behaviour, no sound on a rejected drop and no remaining Coin sources on menu return.
