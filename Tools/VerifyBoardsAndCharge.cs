using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

public static class VerifyBoardsAndCharge
{
    static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static void CheckNeutralPair(CardData humanCard, CardData botCard)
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
        if (!humanCard.hasTaunt && !botCard.hasTaunt)
        {
            Check(Combat.TryAttack(friendly, new Target(enemy), board, out _), "Ordinary trade rejected");
            board.RemoveDeadMinions();
            var ogre = humanCard.sourceCardId == "CS2_200" ? friendly : enemy;
            var crocolisk = ogre == friendly ? enemy : friendly;
            Check(ogre.CurrentHealth == 5 && ogre.CurrentAttack == 6 && board.GetOwnerOf(ogre) != null &&
                board.GetOwnerOf(crocolisk) == null && human.Health == 30 && bot.Health == 30,
                "Wrong Crocolisk / Ogre trade or cleanup");
            return;
        }
        if (botCard.hasTaunt)
        {
            Check(!Combat.TryAttack(friendly, new Target(bot), board, out _) && friendly.CanAttack &&
                Combat.TryAttack(friendly, new Target(enemy), board, out _), "Sen'jin failed to block the hero");
            board.RemoveDeadMinions();
        }
        else
        {
            turns.EndTurn();
            ai.TakeTurn();
        }
        var golem = botCard.hasTaunt ? friendly : enemy;
        Check(human.Health == 30 && bot.Health == 30 && golem.CurrentHealth == 4 && golem.HasAttackedThisTurn &&
            board.GetOwnerOf(botCard.hasTaunt ? enemy : friendly) == null, "Wrong Taunt trade or cleanup");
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
        var wolf=AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Project/ScriptableObjects/KeywordMinions/WolfRider.asset");
        p1=new Player("Hand owner");p2=new Player("Opponent");board=new Board(p1,p2);
        new TurnManager(board).StartGame(p1);p1.CurrentMana=3;
        var hand=new PlayerHand(p1,new List<CardData>());hand.AddCardToHand(wolf);Check(hand.PlayCard(hand.Hand[0],new GameContext(board),new Target(p1)),"Charge card failed to summon");
        Check(p1.BoardMinions[0].HasCharge&&p1.BoardMinions[0].CanAttack&&p1.CurrentMana==0,"Card Charge flag did not reach runtime minion");
        results.Add("Card-to-model binding: Wolf Rider spends 3 mana and arrives ready to attack");
        p1=new Player("Human");p2=new Player("AI");board=new Board(p1,p2);
        new TurnManager(board).StartGame(p2);p2.CurrentMana=3;
        var aiHand=new PlayerHand(p2,new List<CardData>());aiHand.AddCardToHand(wolf);new AIController(aiHand,new GameContext(board),board).TakeTurn();
        Check(p1.Health==27&&p2.BoardMinions[0].HasAttackedThisTurn,"AI did not use Charge on the summon turn");
        results.Add("AI: a newly summoned Charge minion attacks during that same turn");
        var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        var golem = e.Database.BySourceId("CS2_186");
        var senjin = e.Database.BySourceId("CS2_179");
        CheckNeutralPair(golem, senjin);
        CheckNeutralPair(senjin, golem);
        results.Add("War Golem and Sen'jin on both sides, mana, targeting, AI play and Taunt trades");
        var crocolisk = e.Database.BySourceId("CS2_120");
        var ogre = e.Database.BySourceId("CS2_200");
        CheckNeutralPair(crocolisk, ogre);
        CheckNeutralPair(ogre, crocolisk);
        results.Add("Crocolisk and Ogre on both sides, mana, targeting, AI play and ordinary trades");
        var active = e.Database.ActiveCards;
        Check(active.Count==26&&active.Count(c=>c.hasTaunt)>=3&&active.Count(c=>c.hasCharge)>=3,"Keyword cards missing from active pool");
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
