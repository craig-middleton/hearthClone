using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEngine;

public static class VerifyBoardsAndCharge
{
    static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static void CheckNeutralPair(CardData humanCard, CardData botCard, int friendlyHealth, int enemyHealth)
    {
        var human = new Player("Human");
        var bot = new Player("AI");
        var board = new Board(human, bot);
        var turns = new TurnManager(board);
        var context = new GameContext(board);
        turns.StartGame(human);
        var hand = new PlayerHand(human, new List<CardData>());
        hand.AddCardToHand(humanCard);
        var copy = hand.Hand.Single();
        human.CurrentMana = humanCard.manaCost - 1;
        Check(!hand.HasLegalPlay(copy, context), "Unaffordable minion marked playable");
        human.CurrentMana++;
        Check(hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context, new Target(bot)) &&
            hand.Hand.Single() == copy && human.CurrentMana == humanCard.manaCost && human.BoardMinions.Count == 0,
            "Enemy target accepted or rejected play consumed resources");
        Check(hand.PlayCard(copy, context) && hand.Hand.Count == 0 && human.CurrentMana == 0,
            "Untargeted summon failed for " + humanCard.cardName);
        var friendly = human.BoardMinions.Single();
        Check(!friendly.CanAttack && friendly.Artwork == humanCard.artwork, "Wrong summon state or portrait");

        turns.EndTurn();
        bot.CurrentMana = botCard.manaCost;
        var aiHand = new PlayerHand(bot, new List<CardData>());
        aiHand.AddCardToHand(botCard);
        var ai = new AIController(aiHand, context, board);
        ai.TakeTurn();
        var enemy = bot.BoardMinions.Single();
        Check(aiHand.Hand.Count == 0 && bot.CurrentMana == 0 && !enemy.CanAttack &&
            enemy.Artwork == botCard.artwork && enemy.MinionName == botCard.cardName,
            "AI summon failed for " + botCard.cardName);
        turns.EndTurn();
        // Let the AI attack into a friendly Taunt. Otherwise exercise player targeting.
        if (humanCard.hasTaunt)
        {
            turns.EndTurn();
            ai.TakeTurn();
        }
        else
        {
            if (botCard.hasTaunt)
                Check(!Combat.TryAttack(friendly, new Target(bot), board, out _) && friendly.CanAttack,
                    botCard.cardName + " failed to block the hero");
            Check(Combat.TryAttack(friendly, new Target(enemy), board, out _), "Legal trade rejected");
            board.RemoveDeadMinions();
        }

        bool Matches(Minion minion, Player owner, CardData data, int health) =>
            minion.CurrentAttack == data.attack && minion.HasTaunt == data.hasTaunt &&
            (health == 0 ? minion.IsDead && board.GetOwnerOf(minion) == null :
                minion.CurrentHealth == health && board.GetOwnerOf(minion) == owner);

        Check(human.Health == 30 && bot.Health == 30 && (humanCard.hasTaunt ? enemy : friendly).HasAttackedThisTurn &&
            Matches(friendly, human, humanCard, friendlyHealth) && Matches(enemy, bot, botCard, enemyHealth),
            "Wrong trade or cleanup for " + humanCard.cardName + " against " + botCard.cardName);
    }

    static void CheckCharge(CardData card, bool ai)
    {
        var owner = new Player(ai ? "AI" : "Human");
        var opponent = new Player("Opponent");
        var board = ai ? new Board(opponent, owner) : new Board(owner, opponent);
        new TurnManager(board).StartGame(owner);
        var context = new GameContext(board);
        var hand = new PlayerHand(owner, new List<CardData>());
        hand.AddCardToHand(card);
        var copy = hand.Hand.Single();
        owner.CurrentMana = card.manaCost - 1;
        Check(!hand.HasLegalPlay(copy, context), "Unaffordable " + card.cardName);
        owner.CurrentMana++;
        Check(hand.HasLegalPlay(copy, context), "No legal play for " + card.cardName);
        if (ai)
            new AIController(hand, context, board).TakeTurn();
        else
        {
            Check(hand.PlayCard(copy, context, new Target(owner)), "Charge summon failed for " + card.cardName);
            var attacker = owner.BoardMinions.Single();
            Check(attacker.CanAttack && Combat.TryAttack(attacker, new Target(opponent), board, out _),
                "Could not attack immediately with " + card.cardName);
        }

        var body = owner.BoardMinions.Single();
        Check(hand.Hand.Count == 0 && owner.CurrentMana == 0 && body.HasCharge && body.HasAttackedThisTurn &&
            body.Artwork == card.artwork && body.CurrentHealth == card.health && opponent.Health == 30 - card.attack &&
            !body.CanAttack && !Combat.TryAttack(body, new Target(opponent), board, out _),
            "Wrong resources, summon or same-turn attack for " + card.cardName);
    }

    static void CheckChargeTrade(CardData first, CardData second)
    {
        var defender = new Player("Defender");
        var attacker = new Player("Attacker");
        var board = new Board(defender, attacker);
        var turns = new TurnManager(board);
        turns.StartGame(defender);
        Minion Summon(Player owner, CardData card)
        {
            var hand = new PlayerHand(owner, new List<CardData>());
            hand.AddCardToHand(card);
            owner.CurrentMana = card.manaCost;
            Check(hand.PlayCard(hand.Hand.Single(), new GameContext(board)), "Untargeted summon failed for " + card.cardName);
            return owner.BoardMinions.Single();
        }
        var target = Summon(defender, first);
        turns.EndTurn();
        var body = Summon(attacker, second);
        Check(Combat.TryAttack(body, new Target(target), board, out _), "Same-turn trade rejected for " + second.cardName);
        board.RemoveDeadMinions();
        Check(body.IsDead && target.IsDead && attacker.BoardMinions.Count == 0 && defender.BoardMinions.Count == 0,
            "Both Charge minions should die in the trade");
    }

    static void CheckFourManaMulligan(CardDatabase db)
    {
        var bot = new Player("Mulligan AI");
        var board = new Board(new Player("Opponent"), bot);
        var hand = new PlayerHand(bot, new List<CardData> {
            db.ByLegacyName("TestCard_Warhorse"), db.BySourceId("CS2_182"), db.BySourceId("CS2_119"),
            db.BySourceId("CS2_121"), db.BySourceId("CS2_172")
        });
        var cards = hand.Deck.ToArray();
        hand.DrawOpeningHand(3);
        var random = UnityEngine.Random.state;
        try
        {
            new AIController(hand, new GameContext(board), board).PerformMulligan();
            Check(hand.Hand.SequenceEqual(new[] { cards[0], cards[3], cards[4] }) &&
                hand.Deck.Count == 2 && hand.Deck.Contains(cards[1]) && hand.Deck.Contains(cards[2]),
                "AI should keep Warhorse and replace both four-mana minions");
        }
        finally { UnityEngine.Random.state = random; }
    }

    public static string[] Main()
    {
        var results=new List<string>();
        var p1=new Player("Charge owner");var p2=new Player("Defender");var board=new Board(p1,p2);
        new TurnManager(board).StartGame(p1);
        var ordinary=new Minion("Ordinary",3,5);var charge=new Minion("Charge",3,5,false,null,true);
        Check(!ordinary.CanAttack&&charge.CanAttack,"Charge/summoning sickness incorrect");p1.BoardMinions.Add(charge);
        var taunt=new Minion("Taunt",1,5,true);p2.BoardMinions.Add(taunt);
        Check(!Combat.TryAttack(charge,new Target(p2),board,out _),"Charge bypassed Taunt");
        Check(Combat.TryAttack(charge,new Target(taunt),board,out _)&&taunt.CurrentHealth==2&&charge.CurrentHealth==4,"Charge cannot attack Taunt immediately");
        Check(charge.HasAttackedThisTurn&&!charge.CanAttack,"Charge incorrectly grants repeated attacks");p2.BoardMinions.Clear();
        Check(!Combat.TryAttack(charge,new Target(p2),board,out _),"Charge attacked twice");
        var frozen=new Minion("Frozen Charge",3,5,false,null,true);frozen.Freeze();Check(!frozen.CanAttack,"Charge bypassed Freeze");
        results.Add("Charge: immediate attack, one attack per turn, with Taunt and Freeze still enforced");
        var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        var rocketeer = e.Database.BySourceId("CS2_213");
        var knight = e.Database.BySourceId("CS2_131");
        foreach (var card in new[] { rocketeer, knight, e.Database.BySourceId("CS2_124"),
            e.Database.ByLegacyName("TestCard_ChargingRhino"), e.Database.ByLegacyName("StormwindRider") })
        {
            CheckCharge(card, false);
            CheckCharge(card, true);
        }
        CheckChargeTrade(rocketeer, knight);
        CheckChargeTrade(knight, rocketeer);
        results.Add("Human and AI same-turn attacks with all five Charge cards, Rocketeer and Knight trades in both orders");
        var golem = e.Database.BySourceId("CS2_186");
        var senjin = e.Database.BySourceId("CS2_179");
        CheckNeutralPair(golem, senjin, 4, 0);
        CheckNeutralPair(senjin, golem, 0, 4);
        results.Add("War Golem and Sen'jin on both sides, mana, targeting, AI play and Taunt trades");
        var crocolisk = e.Database.BySourceId("CS2_120");
        var ogre = e.Database.BySourceId("CS2_200");
        CheckNeutralPair(crocolisk, ogre, 0, 5);
        CheckNeutralPair(ogre, crocolisk, 5, 0);
        results.Add("Crocolisk and Ogre on both sides, mana, targeting, AI play and ordinary trades");
        var grunt = e.Database.BySourceId("CS2_121");
        var raptor = e.Database.BySourceId("CS2_172");
        CheckNeutralPair(raptor, grunt, 0, 0);
        CheckNeutralPair(grunt, raptor, 0, 0);
        results.Add("Frostwolf Grunt blocks hero attacks and both minions die in the Raptor trade on either side");
        var snapjaw = e.Database.BySourceId("CS2_119");
        var yeti = e.Database.BySourceId("CS2_182");
        CheckNeutralPair(snapjaw, yeti, 3, 3);
        CheckNeutralPair(yeti, snapjaw, 3, 3);
        CheckFourManaMulligan(e.Database);
        results.Add("Snapjaw and Yeti both survive at three health. AI swaps both at four mana and keeps Warhorse");
        var raider = e.Database.BySourceId("CS2_168");
        var creeper = e.Database.BySourceId("CS1_069");
        CheckNeutralPair(raider, creeper, 0, 4);
        CheckNeutralPair(creeper, raider, 4, 0);
        results.Add("Fen Creeper blocks hero damage and survives Murloc Raider at four health on either side");
        var active = e.Database.ActiveCards;
        Check(active.Count==29&&active.Count(c=>c.hasTaunt)==5&&active.Count(c=>c.hasCharge)==3,"Keyword cards missing from active pool");
        Check(e.cardPool.All(c=>c.artwork!=null),"Missing artwork in expanded card pool");
        var themes=e.boardThemes;Check(themes.boards.Count>0,"No board variants available");int old=themes.CurrentIndex;var random=UnityEngine.Random.state;var seen=new HashSet<int>();int last=-1;
        for(int i=0;i<100;i++)
        {
            themes.ChooseNextBoard();if(themes.boards.Count>1)Check(themes.CurrentIndex!=last,"Immediate board repeat");
            Check(themes.boards.Count(b=>b.activeSelf)==1,"More than one board visible");seen.Add(themes.CurrentIndex);last=themes.CurrentIndex;
        }
        themes.ShowBoard(old>=0?old:0);UnityEngine.Random.state=random;
        Check(seen.Count==themes.boards.Count,"Random selection did not cover all board variants");
        results.Add($"Boards: all {themes.boards.Count} variants selected across 100 picks, one visible at a time; multiple variants do not immediately repeat");
        return results.ToArray();
    }
}
