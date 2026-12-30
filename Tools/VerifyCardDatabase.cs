using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

// Play-mode checks. Only cloned cards and in-memory deck strings may be changed.
public static class VerifyCardDatabase
{
    // Frozen at 5397907, in authored pool order. Never derive compatibility
    // fixtures from the IDs or asset names of the version under test.
    static readonly (string legacy, string id)[] Baseline =
    {
        ("TestCard_Boulderfist", "074cc6e1a87b97819a3281154b8c5296"),
        ("TestCard_Fireball", "e3e0e00adbadf8a608b8a14585cd50a5"),
        ("TestCard_Goblin", "71d4bd64d513a9bd9acdb32061088605"),
        ("TestCard_RiverCroc", "08a61c6f602a6aad195117d738ec06ac"),
        ("TestCard_Wisp", "f50943cea328e13299c7446665bc5f1a"),
        ("TestCard_Watchman", "0e31a5bd274baf95999c5260d703a119"),
        ("TestCard_AncientColossus", "71271437ff2b4c8ec9d2f0bc5e5b97e6"),
        ("TestCard_ArcaneBolt", "c303905c56b41d1448995ab3a98ea96f"),
        ("TestCard_Bear", "894287c84a5563b40b0fd3cdddd92712"),
        ("TestCard_ChargingRhino", "9b0d6fd720829fbf5b18c46f49f74d6d"),
        ("TestCard_MagePupil", "c8b725af26503bdbcbf028a6af6481b1"),
        ("TestCard_Murloc", "1ea897791c11a2b5a948fcdd40eb56aa"),
        ("TestCard_Shieldbearer", "bc678929a97af193392ad7f494487f80"),
        ("TestCard_StoneGuardian", "8b58af1dc1876d75a817af5164034c92"),
        ("TestCard_Warhorse", "ac0a614482f56d2669933d3ef8a841f7"),
        ("TestCard_Frostbolt", "f9ebf41c66f259521b9649aeba60cf58"),
        ("TestCard_Blizzard", "817ae0d320e5a7b6b957f332bbdab78f"),
        ("TestCard_VerdantGrowth", "342e832d65be02aad803a40a07f4dd84"),
        ("TestCard_RebirthsTouch", "461273fa7667c075dae8b80f1348240e"),
        ("IronfurGrizzly", "9afc0c22738ecffd3b386a321522164a"),
        ("ShieldedGuardian", "908ccdb689e8b651293079ea61486a43"),
        ("WolfRider", "60f71baedeada1c88bd121cf1d61c888"),
        ("StormwindRider", "b9c2b1fe77034685d9563239ec8d878b"),
        ("Flamestrike", "a503b23677d3ec4e9907d09c86bcf757"),
        ("ArcaneExplosion", "76bd4a67d7793f7d886f019e2aaa446e"),
        ("ConeofCold", "0eab61cbc1dc32c4bb7b1d2f27f08c00"),
    };

    const string PupilId = "8ecf0c9dbe0d4c8f96a7be302e8245a3";
    const int PupilIndex = 10;

    enum Keyword { None, Taunt, Charge }

    // Appended identities have no v1 alias. Positions refer only to the active release.
    static readonly (int index, string id, string source, int dbf, string name, string portrait,
        CardSet set, CardRarity rarity, CardTribe tribe, (int cost, int attack, int health, Keyword keyword) rules,
        (int cost, int attack, int health, Keyword keyword) original)[] Additions =
    {
        (6, "d54afda68d5442b6b3ab2cd7108d1a05", "CS2_186", 712, "War Golem", "WOW_LEAD_043_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (7, 7, 7, Keyword.None), (7, 7, 7, Keyword.None)),
        (20, "001b8ca30a2e4087b653cb2f6be2b6d3", "CS2_179", 635, "Sen'jin Shieldmasta", "W3_018_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (4, 3, 5, Keyword.Taunt), (4, 3, 5, Keyword.Taunt)),
        (3, "6ed55c23d3394ab19f3ae2532a1d0ec6", "CS2_120", 1369, "River Crocolisk", "W9_A160_D",
            CardSet.Basic, CardRarity.Free, CardTribe.Beast, (2, 2, 3, Keyword.None), (3, 2, 3, Keyword.None)),
        (0, "7fa47a88c17b4ecb820fde66eccfaeed", "CS2_200", 1686, "Boulderfist Ogre", "W17_a123_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (6, 6, 7, Keyword.None), (5, 4, 4, Keyword.None)),
        (2, "1e1b84293513425584429317511701b4", "CS2_121", 41, "Frostwolf Grunt", "W15_A233_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (2, 2, 2, Keyword.Taunt), (2, 2, 2, Keyword.None)),
        (5, "605d853c86ab4953b0a276c0d53895e4", "CS2_172", 216, "Bloodfen Raptor", "WOW_SPE_004_D",
            CardSet.Basic, CardRarity.Free, CardTribe.Beast, (2, 3, 2, Keyword.None), (2, 3, 1, Keyword.None)),
        (8, "374de764fc0b4937b7655496a0866f96", "CS2_119", 1370, "Oasis Snapjaw", "W14_a012_D",
            CardSet.Basic, CardRarity.Free, CardTribe.Beast, (4, 2, 7, Keyword.None), (4, 3, 6, Keyword.None)),
        (14, "bb923f23d2584a0798b933cdb8fe924c", "CS2_182", 90, "Chillwind Yeti", "WOW_ACT_105_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (4, 4, 5, Keyword.None), (3, 3, 3, Keyword.None)),
        (11, "df6ab831489e44a8aeacfccc1db99ecd", "CS2_168", 191, "Murloc Raider", "Bestiary-final_D",
            CardSet.Basic, CardRarity.Free, CardTribe.Murloc, (1, 2, 1, Keyword.None), (1, 1, 1, Keyword.None)),
        (13, "b9090ebc4a6e472fa7d2aef80a9cfd6b", "CS1_069", 602, "Fen Creeper", "W3_269_D",
            CardSet.Expert1, CardRarity.Common, CardTribe.None, (5, 3, 6, Keyword.Taunt), (6, 4, 8, Keyword.None)),
        (9, "bc03645ce5744b3fbbf5e0f15036225d", "CS2_213", 445, "Reckless Rocketeer", "Goblinrocket2_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (6, 5, 2, Keyword.Charge), (6, 5, 5, Keyword.Charge)),
        (22, "a235fda690864979ac6900d0dbbd0f0a", "CS2_131", 622, "Stormwind Knight", "WOW_CHE_027_D",
            CardSet.Basic, CardRarity.Free, CardTribe.None, (4, 2, 5, Keyword.Charge), (5, 5, 2, Keyword.Charge)),
    };

    static readonly (string id, string source, int dbf, string name, int cost, SpellSchool school,
        string portrait, string rules)[] MageSpells =
    {
        ("ff07f01c5a2f4b1fb832eb130f70b3e8", "CS2_026", 587, "Frost Nova", 3, SpellSchool.Frost,
            "WoW_BLZ_004_D", "<b>Freeze</b> all enemy minions."),
        ("4b2c5b3916e24b069156f017cb3e6961", "CS2_023", 555, "Arcane Intellect", 3, SpellSchool.Arcane,
            "WOW_ACT_078_D", "Draw 2 cards."),
        ("90cbfd0068c046cfb3c0f0278517f700", "EX1_277", 564, "Arcane Missiles", 1, SpellSchool.Arcane,
            "W5_247_D", "Deal 3 damage randomly split among all enemies.")
    };

    // Exact normal collectible variants from the 14 October 2026 DBF export.
    static readonly (string legacy, string source, int dbf, CardClass hero, CardSet set,
        CardRarity rarity, CardTribe tribe)[] Prints =
    {
        ("TestCard_Fireball", "CS2_029", 315, CardClass.Mage, CardSet.Basic, CardRarity.Free, CardTribe.None),
        ("TestCard_Wisp", "CS2_231", 179, CardClass.Neutral, CardSet.Expert1, CardRarity.Common, CardTribe.Undead),
        ("TestCard_ArcaneBolt", "RLK_843", 86274, CardClass.Mage, CardSet.ReturnOfTheLichKing, CardRarity.Common, CardTribe.None),
        ("TestCard_Shieldbearer", "EX1_405", 866, CardClass.Neutral, CardSet.Expert1, CardRarity.Common, CardTribe.Draenei),
        ("TestCard_Frostbolt", "CS2_024", 662, CardClass.Mage, CardSet.Basic, CardRarity.Free, CardTribe.None),
        ("TestCard_Blizzard", "CS2_028", 457, CardClass.Mage, CardSet.Expert1, CardRarity.Rare, CardTribe.None),
        ("IronfurGrizzly", "CS2_125", 1182, CardClass.Neutral, CardSet.Basic, CardRarity.Free, CardTribe.Beast),
        ("WolfRider", "CS2_124", 289, CardClass.Neutral, CardSet.Basic, CardRarity.Free, CardTribe.None),
        ("Flamestrike", "CS2_032", 1004, CardClass.Mage, CardSet.Basic, CardRarity.Free, CardTribe.None),
        ("ArcaneExplosion", "CS2_025", 447, CardClass.Mage, CardSet.Basic, CardRarity.Free, CardTribe.None),
        ("ConeofCold", "EX1_275", 430, CardClass.Mage, CardSet.Expert1, CardRarity.Common, CardTribe.None),
    };

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public static string[] Main()
    {
        var game = Object.FindAnyObjectByType<EffectTester>();
        Check(Application.isPlaying && game != null, "Use the playable scene in Play mode");
        var db = game.Database;
        Check(db.Issues.Count == 0, string.Join("\n", db.Issues));
        var catalogue = Baseline.Select(b => b.id).Concat(Additions.Select(a => a.id)).Append(PupilId)
            .Concat(MageSpells.Select(s => s.id));
        Check(db.Cards.SequenceEqual(game.cardPool) && db.Cards.Select(c => c.DeckId).SequenceEqual(catalogue),
            "Changed catalogue order or membership");
        var active = Baseline.Select(b => b.id).ToArray();
        foreach (var addition in Additions) active[addition.index] = addition.id;
        active[PupilIndex] = PupilId;
        Check(db.ActiveCards.Select(c => c.DeckId).SequenceEqual(active.Concat(MageSpells.Select(s => s.id))) &&
            db.ActiveCards.All(db.IsActive), "Changed active release or shuffle input order");
        Check(game.coinCard != null && db.IdentityOf(game.coinCard) == CardIdentity.OutsidePool &&
            !db.Cards.Contains(game.coinCard) && !db.IsActive(game.coinCard), "Coin entered the collectible pool");

        for (int i = 0; i < db.Cards.Count; i++)
        {
            var card = db.Cards[i];
            Check(card.artwork != null && card.manaCost >= 0 &&
                (card.cardType == CardType.Minion ? card.health > 0 : card.onPlayEffect != null),
                "Missing art or rules for " + card.name);
            if (i >= Baseline.Length)
            {
                Check(string.IsNullOrEmpty(card.LegacyDeckName) && db.ByDeckId(card.DeckId) == card &&
                    db.IdentityOf(card) == (card.DeckId == PupilId ? CardIdentity.Custom : CardIdentity.Identified),
                    "Unexpected alias or missing identity for appended card " + card.name);
                continue;
            }
            var (legacy, id) = Baseline[i];
            Check(db.ByDeckId(id) == card && db.ByLegacyName(legacy) == card, "Wrong deck identity for " + legacy);
            if (Prints.Any(p => p.legacy == legacy)) continue;
            var expected = legacy == "TestCard_VerdantGrowth" || legacy == "TestCard_RebirthsTouch"
                ? CardIdentity.Custom : CardIdentity.Prototype;
            Check(db.IdentityOf(card) == expected && string.IsNullOrEmpty(card.sourceCardId) &&
                card.sourcePrint.Equals(default(CardPrint)) && db.PrintFor(card).Equals(default(CardPrint)),
                "Wrong local identity or unexpected source metadata for " + legacy);
        }
        foreach (var expected in Prints)
        {
            var card = db.ByLegacyName(expected.legacy);
            var print = db.PrintFor(card);
            Check(card != null && db.IdentityOf(card) == CardIdentity.Identified &&
                db.BySourceId(expected.source) == card && db.ByDbfId(expected.dbf) == card &&
                print.cardClass == expected.hero && print.set == expected.set &&
                print.rarity == expected.rarity && print.tribe == expected.tribe &&
                card.cardType == (expected.hero == CardClass.Mage ? CardType.Spell : CardType.Minion),
                "Wrong print or type for " + expected.source);
        }
        Check(db.Cards.Count(c => db.IdentityOf(c) == CardIdentity.Prototype) == 13 &&
            !db.ActiveCards.Any(c => db.IdentityOf(c) == CardIdentity.Prototype) &&
            db.ActiveCards.Count(c => db.IdentityOf(c) == CardIdentity.Custom) == 3 &&
            db.Cards.Take(Baseline.Length).Count(c => c.cardType == CardType.Minion) == 16, "Changed baseline breakdown");
        Check(db.ByDeckId(null) == null && db.ByLegacyName("") == null && db.BySourceId("cs2_029") == null &&
            db.BySourceId("Fireball") == null && db.ByDbfId(0) == null, "Missing key or name resolved as an identity");
        Check(db.ActiveCards.Count(c => db.PrintFor(c).cardClass == CardClass.Neutral) == 16 &&
            db.ActiveCards.Count(c => db.PrintFor(c).cardClass == CardClass.Mage) == 10 &&
            db.ActiveCards.Count(c => c.cardType == CardType.Minion) == 17 &&
            db.ActiveCards.Where(c => c.cardType == CardType.Minion && c.DeckId != PupilId).All(c =>
                db.PrintFor(c).cardClass == CardClass.Neutral && db.IdentityOf(c) == CardIdentity.Identified),
            "Expected 16 verified Neutral minions and the custom Mage Pupil");
        CheckMageSpells(game);
        CheckCustomSpells(db);
        CheckMagePupil(game);
        CheckAdditions(game);
        CheckSavedDecks(db);
        CheckInvalidData(db, game.coinCard);
        return new[] { "42 catalogue entries, 29 active, 26 exact prints, three custom cards, 13 retired prototypes and separate Coin",
            "Frozen v1/v2 fixtures, active order, simulated retirement, rejected lists and lookup collisions passed" };
    }

    static void CheckMageSpells(EffectTester game)
    {
        var db = game.Database;
        var titles = game.cardViewPrefab.GetComponent<NativeCardFace>().library;
        var draft = new DeckSelection(db, 2);
        foreach (var expected in MageSpells)
        {
            var card = db.ByDeckId(expected.id);
            Check(card != null && db.IsActive(card) && db.BySourceId(expected.source) == card &&
                db.ByDbfId(expected.dbf) == card && card.cardName == expected.name &&
                draft.Add(card) && draft.Add(card) && !draft.Add(card), "Spell identity or limit " + expected.source);
            var print = db.PrintFor(card);
            Check(print.cardClass == CardClass.Mage && print.set == CardSet.Basic &&
                print.rarity == CardRarity.Free && print.tribe == CardTribe.None &&
                card.artwork.texture.name == expected.portrait && titles.NameFor(card) != null &&
                titles.NameFor(card).name == card.name + "_" + expected.id.Substring(0, 8),
                "Spell print, portrait or title " + expected.source);
            Check(card.cardType == CardType.Spell && card.manaCost == expected.cost &&
                card.spellSchool == expected.school && card.targetRequirement == TargetRequirement.Self &&
                card.description == expected.rules && card.visualShape == (expected.source == "CS2_026"
                    ? SpellVisualShape.BoardSweep : SpellVisualShape.SingleTarget), "Spell rules " + expected.source);
            Check(expected.source switch
            {
                "CS2_026" => card.onPlayEffect is FreezeAllEffect,
                "CS2_023" => card.onPlayEffect is DrawCardsEffect { count: 2 },
                "EX1_277" => card.onPlayEffect is RandomMissileEffect { missileCount: 3, damagePerMissile: 1 },
                _ => false
            }, "Spell binding " + expected.source);
        }
    }

    static void CheckMagePupil(EffectTester game)
    {
        var db = game.Database;
        var pupil = db.ByDeckId(PupilId);
        var spell = db.ByLegacyName("TestCard_MagePupil");
        var coin = game.coinCard;
        var titles = game.cardViewPrefab.GetComponent<NativeCardFace>().library;
        var draft = new DeckSelection(db, 2);
        Check(!db.IsActive(spell) && !draft.Add(spell) && db.IsActive(pupil) &&
            draft.Add(pupil) && draft.Add(pupil) && !draft.Add(pupil), "Mage Pupil availability or copy limit changed");
        Check(pupil.cardName == "Mage Pupil" && pupil.cardName == spell.cardName && pupil.artwork == spell.artwork &&
            pupil.isCustom && string.IsNullOrEmpty(pupil.sourceCardId) && pupil.sourcePrint.Equals(default(CardPrint)) &&
            pupil.cardType == CardType.Minion && pupil.manaCost == 2 && pupil.attack == 2 && pupil.health == 2 &&
            !pupil.hasTaunt && !pupil.hasCharge && pupil.targetRequirement == TargetRequirement.None &&
            pupil.description == "<b>Battlecry:</b> Gain 1 Mana this turn." &&
            pupil.onPlayEffect is GainManaEffect refund && refund.manaAmount == 1 && refund != coin.onPlayEffect &&
            titles.NameFor(pupil) != null && titles.NameFor(pupil) != titles.NameFor(spell), "Wrong minion or mana binding");
        Check(spell.cardType == CardType.Spell && spell.manaCost == 4 && spell.targetRequirement == TargetRequirement.Self &&
            spell.description == "Gain 1 Mana this turn." && spell.onPlayEffect == coin.onPlayEffect &&
            coin.manaCost == 0 && coin.onPlayEffect is GainManaEffect gain && gain.manaAmount == 1,
            "Historical Mage Pupil or Coin changed");

        var human = new Player("Human");
        var bot = new Player("AI");
        var board = new Board(human, bot);
        var turns = new TurnManager(board);
        turns.StartGame(human);
        var context = new GameContext(board);
        var hand = new PlayerHand(human, new List<CardData>());
        hand.AddCardToHand(pupil);
        var copy = hand.Hand.Single();
        human.MaxMana = 2;
        human.CurrentMana = 1;
        Check(!hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context) && human.CurrentMana == 1,
            "Refund paid for its own summon");
        human.CurrentMana = 2;
        for (int i = 0; i < 7; i++) human.BoardMinions.Add(new Minion("Blocker", 1, 1));
        Check(!hand.PlayCard(copy, context) && human.CurrentMana == 2 && hand.Hand.Single() == copy,
            "Full board spent resources");
        human.BoardMinions.Clear();
        Check(!hand.PlayCard(copy, context, new Target(bot)) && hand.PlayCard(copy, context) &&
            hand.Hand.Count == 0 && human.CurrentMana == 1 && human.MaxMana == 2, "Incorrect Battlecry payment");
        var body = human.BoardMinions.Single();
        Check(body.CurrentAttack == 2 && body.CurrentHealth == 2 && !body.CanAttack && body.Artwork == spell.artwork,
            "Wrong Mage Pupil body");
        hand.AddCardToHand(db.BySourceId("CS2_168"));
        Check(hand.PlayCard(hand.Hand.Single(), context) && human.CurrentMana == 0, "Refund unavailable for Murloc Raider");
        hand.AddCardToHand(spell);
        human.CurrentMana = human.MaxMana = 4;
        Check(hand.PlayCard(hand.Hand.Single(), context) && human.CurrentMana == 1 && human.BoardMinions.Count == 2,
            "Saved spell stopped resolving for its original cost or summoned a minion");

        turns.EndTurn();
        // Isolate the Coin decision from the alternative of funding a hero power.
        bot.HasUsedHeroPowerThisTurn = true;
        bot.CurrentMana = bot.MaxMana = 1;
        var aiHand = new PlayerHand(bot, new List<CardData>());
        aiHand.AddCardToHand(coin);
        aiHand.AddCardToHand(pupil);
        new AIController(aiHand, context, board).TakeTurn();
        Check(aiHand.Hand.Count == 0 && bot.CurrentMana == 1 && bot.MaxMana == 1 &&
            bot.BoardMinions.Single().MinionName == pupil.cardName, "AI did not fund the minion and resolve the refund");
        turns.EndTurn();
        turns.EndTurn();
        Check(bot.MaxMana == 2 && bot.CurrentMana == 2, "Temporary mana persisted across turns");
    }

    static void CheckCustomSpells(CardDatabase db)
    {
        var growth = db.ByLegacyName("TestCard_VerdantGrowth");
        var heal = db.ByLegacyName("TestCard_RebirthsTouch");
        var draft = new DeckSelection(db, 2);
        void CheckSpell(CardData card, string name, string text, TargetRequirement target, string portrait, string effect)
        {
            Check(db.IsActive(card) && card.isCustom && card.cardName == name && card.description == text &&
                card.cardType == CardType.Spell && card.manaCost == 3 && card.spellSchool == SpellSchool.Nature &&
                card.visualShape == SpellVisualShape.SingleTarget && card.targetRequirement == target &&
                UnityEditor.AssetDatabase.AssetPathToGUID(UnityEditor.AssetDatabase.GetAssetPath(card.artwork)) == portrait &&
                UnityEditor.AssetDatabase.AssetPathToGUID(UnityEditor.AssetDatabase.GetAssetPath(card.onPlayEffect)) == effect,
                "Custom card definition changed for " + name);
            Check(draft.Add(card) && draft.Add(card) && !draft.Add(card) && draft.Remove(card) && draft.Add(card),
                "Custom card unavailable or exceeded copy limit for " + name);
        }
        CheckSpell(growth, "Verdant Growth", "Give a minion +3/+3.", TargetRequirement.AnyMinion,
            "e26548295d98fb4948e8baa5c27084cf", "1733404f905e4c82a73da00a8c0b6c68");
        CheckSpell(heal, "Rebirth's Touch", "Restore 6 Health to a friendly minion or your hero.", TargetRequirement.Friendly,
            "194c44ac55f64b96f97313e703a2f59e", "8030a61aa43e430d8e0ea82acf29e135");

        var human = new Player("Human");
        var ai = new Player("AI");
        var board = new Board(human, ai);
        var turns = new TurnManager(board);
        turns.StartGame(human);
        var context = new GameContext(board);
        var friendly = new Minion("Friendly", 1, 10) { CurrentHealth = 2 };
        var enemy = new Minion("Enemy", 2, 5);
        human.BoardMinions.Add(friendly);
        ai.BoardMinions.Add(enemy);
        var hand = new PlayerHand(human, new List<CardData>());
        human.CurrentMana = 9;
        human.Health = 28;
        hand.AddCardToHand(growth);
        hand.AddCardToHand(heal);
        hand.AddCardToHand(heal);
        Check(!hand.PlayCard(hand.Hand[0], context, new Target(human)) &&
            !hand.PlayCard(hand.Hand[1], context, new Target(ai)) &&
            !hand.PlayCard(hand.Hand[1], context, new Target(enemy)) && hand.Hand.Count == 3 && human.CurrentMana == 9,
            "Illegal custom targets accepted or spent resources");
        Check(hand.PlayCard(hand.Hand[0], context, new Target(enemy)) && enemy.CurrentAttack == 5 &&
            enemy.CurrentHealth == 8 && enemy.MaxHealth == 8, "Growth failed on an opposing minion");
        Check(hand.PlayCard(hand.Hand[0], context, new Target(friendly)) && friendly.CurrentHealth == 8 &&
            hand.PlayCard(hand.Hand.Single(), context, new Target(human)) && human.Health == human.MaxHealth &&
            hand.Hand.Count == 0 && human.CurrentMana == 0, "Friendly heal amount, cap or cost changed");

        turns.EndTurn();
        ai.CurrentMana = 6;
        ai.Health = 20;
        enemy.CurrentHealth = 7;
        var bot = new PlayerHand(ai, new List<CardData>());
        bot.AddCardToHand(growth);
        bot.AddCardToHand(heal);
        new AIController(bot, context, board).TakeTurn();
        Check(bot.Hand.Count == 0 && ai.CurrentMana == 0 && ai.Health == 26 &&
            enemy.CurrentAttack == 8 && enemy.MaxHealth == 11, "AI failed to use both custom spells");
    }

    static void CheckAdditions(EffectTester game)
    {
        var db = game.Database;
        Check((int)CardTribe.Unknown == 0 && (int)CardTribe.None == 1 && (int)CardTribe.Beast == 2 &&
            (int)CardTribe.Draenei == 3 && (int)CardTribe.Undead == 4 && (int)CardTribe.Murloc == 5,
            "Serialized tribe values changed");
        Check(game.copiesPerCard == 2, "Changed copy limit");
        var draft = new DeckSelection(db, game.copiesPerCard);
        var face = game.cardViewPrefab.GetComponent<NativeCardFace>();
        foreach (var expected in Additions)
        {
            var card = db.ByDeckId(expected.id);
            var print = db.PrintFor(card);
            Check(card != null && card.cardName == expected.name && db.BySourceId(expected.source) == card &&
                db.ByDbfId(expected.dbf) == card && print.cardClass == CardClass.Neutral &&
                print.set == expected.set && print.rarity == expected.rarity && print.tribe == expected.tribe,
                "Wrong print for " + expected.source);
            var retired = db.ByDeckId(Baseline[expected.index].id);
            Check(!db.IsActive(retired) && !draft.Add(retired) && draft.Add(card) && draft.Add(card) &&
                !draft.Add(card), "Wrong availability or copy limit for " + expected.source);
            Check(card.artwork.texture.name == expected.portrait && retired.artwork != card.artwork,
                "Wrong portrait for " + expected.source);
            foreach (var (minion, rules) in new[] { (card, expected.rules), (retired, expected.original) })
            {
                var title = face.library.NameFor(minion);
                var entry = face.study.Find(minion);
                Check((entry?.library ?? face.library).NameFor(minion) == title, "Wrong native title for " + minion.name);
                Check(title != null && title.name.EndsWith("_" + minion.DeckId.Substring(0, 8), StringComparison.Ordinal),
                    "Missing or mismatched native title for " + minion.name);
                Check(minion.cardType == CardType.Minion && minion.manaCost == rules.cost &&
                    minion.attack == rules.attack && minion.health == rules.health &&
                    minion.hasTaunt == (rules.keyword == Keyword.Taunt) &&
                    minion.hasCharge == (rules.keyword == Keyword.Charge) && minion.onPlayEffect == null &&
                    minion.targetRequirement == TargetRequirement.None &&
                    (rules.keyword == Keyword.None ? string.IsNullOrEmpty(minion.description) :
                        minion.description == $"<b>{rules.keyword}</b>"),
                    "Wrong minion rules for " + minion.name);
            }
        }
        // Alternate prints have distinct keys and would otherwise grant another copy allowance.
        foreach (var (source, dbf) in new[] { ("VAN_CS2_186", 68401), ("VAN_CS2_179", 68399), ("CORE_CS2_179", 69542),
            ("VAN_CS2_120", 68381), ("CORE_CS2_120", 69536), ("VAN_CS2_200", 68406), ("Core_CS2_200", 112924),
            ("VAN_CS2_121", 68382), ("VAN_CS2_172", 68397),
            ("VAN_CS2_119", 68380), ("VAN_CS2_182", 68400), ("CORE_CS2_182", 69543),
            ("VAN_CS2_168", 68395), ("VAN_CS1_069", 69745),
            ("VAN_CS2_213", 68408), ("VAN_CS2_131", 68388) })
            Check(db.BySourceId(source) == null && db.ByDbfId(dbf) == null, "Alternate print in catalogue: " + source);
    }

    static void CheckSavedDecks(CardDatabase db)
    {
        // Include all original IDs and valid v2 decks from each published release.
        var deck = Baseline.Concat(Baseline.Take(4)).ToArray();
        var v1 = new JObject { ["cards"] = new JArray(deck.Select(row => row.legacy)) };
        var original = deck.Select(row => row.id).ToArray();
        string[] ReleaseDeck(int additionCount, int first = 2, int second = 5)
        {
            var active = Baseline.Select(row => row.id).ToArray();
            foreach (var addition in Additions.Take(additionCount)) active[addition.index] = addition.id;
            // Exercise both copies of the changing slots on either side of retirement.
            return active.Concat(new[] { active[first], active[second], active[0], active[3] }).ToArray();
        }
        CheckLoad("HearthClone.SelectedDeck.v1", v1, original);
        var oldPupils = ReleaseDeck(12, PupilIndex, 17);
        var mixedPupils = oldPupils.ToArray();
        mixedPupils[PupilIndex] = PupilId;
        var newPupils = mixedPupils.ToArray();
        newPupils[Baseline.Length] = PupilId;
        foreach (var ids in new[] { original, ReleaseDeck(2), ReleaseDeck(4), ReleaseDeck(6),
            ReleaseDeck(6, 8, 14), ReleaseDeck(8, 8, 14), ReleaseDeck(8, 11, 13), ReleaseDeck(10, 11, 13),
            ReleaseDeck(10, 9, 22), ReleaseDeck(12, 9, 22), oldPupils, mixedPupils, newPupils })
        {
            var v2 = new JObject
            {
                ["version"] = 2, ["selected"] = 0,
                ["slots"] = new JArray(new JObject { ["cards"] = new JArray(ids) })
            };
            CheckLoad("HearthClone.SelectedDeck.v2", v2, ids);
        }

        void CheckLoad(string storageKey, JObject fixture, string[] expected)
        {
            var archive = new DeckArchive(db, 2, key => key == storageKey ? fixture.ToString() : null,
                (_, _) => throw new InvalidOperationException("Loading attempted a write"));
            Check(archive.SelectedIndex == 0 && archive.Selected.Select(c => c.DeckId).SequenceEqual(expected),
                "Stored deck failed to resolve in order for " + storageKey);
        }
    }

    static void CheckActiveList(CardDatabase db, CardData coin, CardData outside)
    {
        var retired = db.Cards[0];
        var active = db.Cards.Skip(1).Reverse().ToList();
        var subset = new CardDatabase(db.Cards, coin, active);
        active.Clear();
        Check(subset.Issues.Count == 0 && subset.ActiveCards.SequenceEqual(db.Cards.Skip(1).Reverse()) &&
            subset.ActiveCards.All(subset.IsActive) && !subset.IsActive(retired) &&
            subset.ByDeckId(retired.DeckId) == retired && subset.ByLegacyName(retired.LegacyDeckName) == retired,
            "Active snapshot drifted or retirement removed a saved identity");

        void Reject(string reason, params CardData[] proposed)
        {
            var invalid = new CardDatabase(db.Cards, coin, proposed);
            Check(invalid.Issues.Count != 0 && invalid.ActiveCards.Count == 0 &&
                !db.Cards.Any(invalid.IsActive) && invalid.ByDeckId(retired.DeckId) == retired,
                "Invalid active list accepted or catalogue lost for " + reason);
        }
        Reject("empty");
        Reject("duplicate", retired, retired);
        Reject("missing", retired, null);
        Reject("Coin", retired, coin);
        Reject("outside clone with matching keys", retired, outside);

        var ambiguous = new CardDatabase(db.Cards.Concat(new[] { outside }).ToArray(), coin, db.Cards);
        Check(ambiguous.Issues.Count != 0 && ambiguous.ActiveCards.Count == 0 &&
            ambiguous.ByDeckId(outside.DeckId) == null && !ambiguous.IsActive(retired),
            "A second claimant in the catalogue left an ambiguous release active");
    }

    static void CheckInvalidData(CardDatabase db, CardData coin)
    {
        var original = db.BySourceId("CS2_029");
        var other = db.BySourceId("CS2_024");
        var copy = Object.Instantiate(other);
        try
        {
            CheckActiveList(db, coin, copy);
            var list = db.Cards.Reverse().Select(c => c == other ? copy : c).ToList();
            copy.name = original.name;
            copy.cardName = original.cardName;
            var snapshot = new CardDatabase(list);
            copy.isCustom = true;
            var conflict = new CardDatabase(list, coin, list);
            Check(conflict.Issues.Count > 0 && conflict.ActiveCards.Count == 0 &&
                conflict.IdentityOf(copy) == CardIdentity.InvalidPrint && conflict.ByDeckId(copy.DeckId) == copy &&
                conflict.BySourceId(copy.sourceCardId) == null && conflict.ByDbfId(copy.sourcePrint.dbfId) == null,
                "A custom card claimed a source print or lost its saved identity");
            copy.isCustom = false;
            copy.sourcePrint.dbfId = 0;
            Check(snapshot.PrintFor(copy).dbfId == other.sourcePrint.dbfId &&
                snapshot.ByDbfId(other.sourcePrint.dbfId) == copy, "Metadata drifted from its index");
            copy.sourcePrint = other.sourcePrint;
            copy.sourceCardId = original.sourceCardId;
            var duplicate = new CardDatabase(list);
            Check(duplicate.Issues.Count != 0 && duplicate.BySourceId(original.sourceCardId) == null &&
                duplicate.ByDbfId(copy.sourcePrint.dbfId) == null && duplicate.ByDeckId(copy.DeckId) == copy &&
                duplicate.IdentityOf(original) == CardIdentity.InvalidPrint, "Source collision selected a winner");
            CheckSavedDecks(duplicate);

            copy.sourceCardId = other.sourceCardId;
            copy.sourcePrint.dbfId = original.sourcePrint.dbfId;
            var collision = new CardDatabase(list);
            Check(collision.ByDbfId(original.sourcePrint.dbfId) == null &&
                collision.BySourceId(copy.sourceCardId) == null && collision.BySourceId(original.sourceCardId) == null &&
                collision.PrintFor(copy).set == CardSet.Unknown, "Conflicting DBF identity leaked metadata");

            copy.sourcePrint = default;
            var partial = new CardDatabase(list);
            Check(partial.Issues.Count != 0 && partial.IdentityOf(copy) == CardIdentity.InvalidPrint &&
                partial.BySourceId(copy.sourceCardId) == null, "Accepted a partial print");
            CheckSavedDecks(partial);

            var malformed = new CardDatabase(new[] { original, null, original, coin }, coin);
            Check(malformed.Issues.Count == 3 && malformed.Cards.SequenceEqual(new[] { original }),
                "Null, repeated asset or Coin increased deck capacity");
        }
        finally { Object.Destroy(copy); }
    }
}
