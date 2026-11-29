# Current card parity: identities, evidence and migration scope

Prepared 29 November 2026 for Craig's selected **current live Hearthstone** baseline.
This supersedes the earlier preference to preserve prototype balance as a parity
target. Classic/VANILLA records are not the chosen balance reference. Original
artwork/fonts remain required; the migration does not author replacement artwork.

## Evidence and its dates

The laptop's original card data is
`/home/craig-middleton/Desktop/Hearthstone Card Database/Cards.json`.
Its adjacent README records extraction on **14 October 2026** from the installed
game's `Data/Win/dbf.unity3d`, with English text and full original tag dictionaries.
This is primary game data, but is not automatically proof of a later live patch.
Effects execute on the original server; card text/tags do not supply that code.

Current official Blizzard pages were checked through web retrieval on29 November.
The public library often returned only its application shell on direct fetch;
indexed official card-page text supplied the specific confirmations listed below.
No remote image is used as a game asset. An attempted browser route had no available
browser. Root subsequently fetched the official card-page HTML and inspected each
og:image render for Wisp, Shieldbearer and Cone of Cold on29November. Those temporary
reference images live only in this chat work folder, outside the Unity project. The
playable artwork/fonts/models still come exclusively from original laptop assets.

- [Fireball](https://hearthstone.blizzard.com/en-gb/cards/69501/): official current
  library text confirms6 damage. The official
  [Core table](https://hearthstone.blizzard.com/en-us/cards?set=core&viewMode=table)
  lists4mana Fireball,2mana Frostbolt,6mana Blizzard and7mana Flamestrike.
- [Frostbolt](https://hearthstone.blizzard.com/en-gb/cards/111365-frostbolt/):
  official current text confirms3 damage to a character and Freeze it.
- [Blizzard](https://hearthstone.blizzard.com/en-us/cards/457-blizzard?class=mage&collectible=1&manaCost=7%2C6&set=standard&viewMode=grid):
  official current text confirms2 damage to enemy minions and Freeze them.
- [Arcane Bolt](https://hearthstone.blizzard.com/en-gb/cards/86274-arcane-bolt/):
  official current text confirms2 damage, Manathirst(8)3 damage instead. The
  original RLK_843 snapshot gives1mana and the same effect.
- [Flamestrike](https://hearthstone.blizzard.com/en-gb/cards/1004-flamestrike):
  official current text confirms5 damage to enemy minions. The VANILLA copy's4 is
  the historical balance, not the selected current reference.
- [Wisp](https://hearthstone.blizzard.com/en-us/cards/179-wisp/): current official
  page's linked normal rendering visually confirms0mana1/1.
- [Shieldbearer](https://hearthstone.blizzard.com/en-us/cards/866-shieldbearer/):
  current linked normal rendering confirms1mana0/4Taunt (also shows Draenei tribe;
  general tribe metadata/rendering is a separate remaining feature).
- [Cone of Cold](https://hearthstone.blizzard.com/en-us/cards/430-cone-of-cold/):
  current linked normal rendering confirms3mana and Freeze/adjacent one-damage text.

The root inspected the exact og:image targets returned by those official pages:

- Shieldbearer: https://d15f34w2p8l1cc.cloudfront.net/hearthstone/518ed537e7dede5aabe16b24be53afef4fbcfb55a565368a336f6bd1b6b3432c.png
- Wisp: https://d15f34w2p8l1cc.cloudfront.net/hearthstone/d9e5664cd014df6d0a9114ce5487370b98e67f09265986feca3fb0c9348e3ebe.png
- Cone: https://d15f34w2p8l1cc.cloudfront.net/hearthstone/9a9eec08ff850ce18c8b94a4597fd59c68e0b2d9084e29663fd9f66016a02804.png

Their numeric verification gates are now enabled in the targeted installer. The
reference images are not copied into Assets or used to replace any game artwork.

## Ten directly matched collectible identities

Costs/stat lines below are the pre-migration playable checkpoint values and the
selected current target. Wisp/Shieldbearer/Cone numerical targets were also checked in current official renders.

| Playable name | Original stable CardID | Before | Current target / evidence |
|---|---|---|---|
| Fireball | CS2_029 |4mana,3damage |4mana,6damage; current official text/table |
| Frostbolt | CS2_024 |2mana,1damage, minion Freeze only |2mana,3damage, character Freeze; current official text/table |
| Blizzard | CS2_028 |4mana, Freeze enemy minions, no damage |6mana,2damage and Freeze; current official text/table |
| Arcane Bolt | RLK_843 |3mana,3damage |1mana,2damage; Manathirst(8)3 instead; original record/current official text |
| Flamestrike | CS2_032 |7mana,4enemy-area damage |7mana,5enemy-area damage; current official text/table |
| Arcane Explosion | CS2_025 |2mana,1enemy-area damage |Already matches original normal collectible snapshot; tutorial versions differ |
| Cone of Cold | EX1_275 |4mana,1damage+adjacent Freeze |3mana; original October record plus current official render |
| Wisp | CS2_231 |2mana,1/1 |0mana,1/1; original record plus current official render |
| Shieldbearer | EX1_405 |3mana,1/5Taunt |1mana,0/4Taunt; original record plus current official render |
| Ironfur Grizzly | CS2_125 |3mana,3/3Taunt |Matches original normal collectible snapshot; not independently re-certified current numerical render |

Stable IDs deliberately use the base normal collectible identity, not VANILLA,
tutorial, puzzle, Mercenary, Battleground or cosmetic-token copies. A future full
data import needs print/version metadata as well as a canonical gameplay identity.

## Noncanonical names and twelve unmapped prototypes

Wolf Rider's3mana3/1Charge matches original **Wolfrider**, CS2_124. The targeted
installer records that source ID without changing its approved baked name artwork.
River Crocodile, Boulderfist and Stormwind Rider have no exact canonical collectible
identity assigned. Possible replacements include River Crocolisk CS2_120(2mana2/3),
Boulderfist Ogre CS2_200(6mana6/7), and either Stormwind Knight CS2_131(4mana2/5Charge)
or Reckless Rocketeer CS2_213(6mana5/2Charge); choosing one is an explicit content
replacement, not a justified inference from the prototype's artwork.

The twelve names without an established matching collectible identity are:
Murloc, Goblin, Watchman, Warhorse, Bear, Charging Rhino, Stone Guardian,
Ancient Colossus, Shielded Guardian, Mage Pupil, Verdant Growth and Rebirth's Touch.
The original Murloc name also exists on noncollectible tokens; that does not make
the clone's1mana1/1 a normal collectible match. Existing TCG image filenames do not
establish card identity. These prototypes remain explicitly unmapped, not certified
current original cards. No replacement identity or mechanics are invented here.

## Exact playable files and targeted implementation

The serialized live pool is in `Assets/Scenes/HearthstoneTable.unity`, cardPool
list at the original reviewed line63244. Resolve its GUIDs; do not modify only the
similarly named historical TestScene assets under ScriptableObjects/Cards.

- First19 playable cards:
  `Assets/_Project/Art/HearthstoneTable/Cards/TestCard_*.asset`.
- Four keyword cards:
  `Assets/_Project/ScriptableObjects/KeywordMinions/`.
- Three added Mage spells:
  `Assets/_Project/ScriptableObjects/MageSpells/`.
- Card IDs: `Assets/_Project/Scripts/Cards/CardData.cs`, sourceCardId field;
  empty for unmapped prototypes.
- Original spell corrections: `Tools/InstallCurrentCardParity.cs` targets the
  actual26 playable references and creates isolated effect assets under
  `Assets/_Project/ScriptableObjects/CurrentParity/`. It uses SaveAssetIfDirty only
  for the intended cards/effects; it does not save a scene or run broad installers.
- Fireball and Arcane Bolt previously shared Effect_Deal3Damage. They receive
  separate effect assets; the historical shared asset is not globally rewritten.
- `ManathirstDamageEffect` uses the caster's **MaxMana** threshold, not remaining
  mana or temporary Coin mana. `CardDamage.GetAmount` is shared with AI/presentation
  for caster-aware damage. Base damage remains available through IDamageEffect.
- `EnemyBoardFrostDamageEffect` previews enemy living targets through
  IAreaDamageEffect, damages that captured set then freezes it; it enters the
  existing area presentation route, which remains compatibility/fallback rendering.
- FrostDamageEffect now freezes Player targets too. Player.EndTurn and
  Player.ResetForNewTurn implement the owner-phase Freeze lifecycle; TurnManager
  must invoke those hooks. Hero weapon/attack presentation remains separate work.
- NativeCardFace binds cost/stats/rich descriptions from CardData on each Bind.
  Names alone are baked textures, and these name strings/fonts are unchanged;
  no full card/name installer is needed for the numeric/effect corrections.
- `Tools/VerifyCurrentCardParity.cs` exercises both owners, actual PlayCard spending,
  hero/friendly-minion Freeze, area ownership/dead filtering, Manathirst with spent
  and temporary mana, and (in Play mode) live shared-prefab rich-description/cost
  rebinding. See HANDOFF for actual execution results; this source audit alone
  does not claim a test passed or that the complete game matches Hearthstone.
