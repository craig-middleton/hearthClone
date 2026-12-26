using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using UnityEditor;

public static class VerifyMageSpells
{
    static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static CardData Card(string name)=>AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Project/ScriptableObjects/MageSpells/"+name+".asset");
    static Minion M(string name,int health)=>new Minion(name,2,health);

    static void AreaCast(CardData spell, bool second, int cost, int damage, bool freezes, bool friendly = false)
    {
        var one = new Player("One"); var two = new Player("Two");
        var board = new Board(one, two);
        var caster = second ? two : one;
        new TurnManager(board).StartGame(caster);
        caster.CurrentMana = 10;
        var owner = friendly ? caster : board.GetOpponent(caster);
        var guard = M("Other row", 1);
        board.GetOpponent(owner).BoardMinions.Add(guard);
        var row = new[] { M("Left", damage), M("Centre", damage), M("Right", damage + 1) };
        owner.BoardMinions.AddRange(row);
        var hand = new PlayerHand(caster, new List<CardData>());
        hand.AddCardToHand(spell);
        var copy = hand.Hand.Single();
        var target = CardTargeting.RequiresChosenTarget(spell) ? new Target(row[1]) : new Target(caster);
        string label = $"{caster.PlayerName} casting {spell.cardName} on {owner.PlayerName}";
        int stage = 0;
        IReadOnlyList<Minion> hits = null;
        hand.CardResolved += (card, resolved) =>
        {
            Check(stage == 0 && card == copy && resolved.TargetMinion == target.TargetMinion &&
                resolved.TargetPlayer == target.TargetPlayer && hand.Hand.Count == 0 && caster.CurrentMana == 10 - cost,
                label + " resolved out of order or with wrong copy, target or payment");
            Check(row[0].CurrentHealth == 0 && row[1].CurrentHealth == 0 && row[2].CurrentHealth == 1 &&
                row.All(m => m.IsFrozen == freezes) && guard.CurrentHealth == 1 && !guard.IsFrozen &&
                one.Health == 30 && two.Health == 30, label + " damage or Freeze mismatch before CardResolved");
            stage++;
        };
        hand.CardPlayed += (card, affected) =>
        {
            Check(stage == 1 && card == copy && affected != null && affected.SequenceEqual(row) &&
                row.All(m => board.GetOwnerOf(m) == owner), label + " lost pre-cleanup ordered hits");
            hits = affected;
            stage++;
        };
        Check(hand.PlayCard(copy, new GameContext(board), target) && stage == 2, label + " did not resolve exactly once");
        board.RemoveDeadMinions();
        Check(owner.BoardMinions.Single() == row[2] && hits.SequenceEqual(row), label + " cleanup changed the reported hits");
    }

    public static string[] Main()
    {
        var results=new List<string>();
        var flame=Card("Flamestrike");var arcane=Card("ArcaneExplosion");var cone=Card("ConeofCold");
        // The historical ScriptableObjects/Cards copy only freezes. Use the active table asset.
        var blizzard = AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Project/Art/HearthstoneTable/Cards/TestCard_Blizzard.asset");
        Check(flame!=null&&arcane!=null&&cone!=null&&blizzard!=null,"Missing spell asset");
        foreach (bool second in new[] { false, true })
        {
            AreaCast(flame, second, 7, 5, false);
            AreaCast(arcane, second, 2, 1, false);
            AreaCast(blizzard, second, 6, 2, true);
            AreaCast(cone, second, 3, 1, true);
            AreaCast(cone, second, 3, 1, true, friendly: true);
        }
        results.Add("Ten real area casts across both seats retain ordered lethal and surviving hits through cleanup");

        var p1=new Player("Test player");var p2=new Player("Test opponent");var board=new Board(p1,p2);var context=new GameContext(board);
        var turns=new TurnManager(board);turns.StartGame(p1);
        var hand=new PlayerHand(p1,new List<CardData>());hand.AddCardToHand(arcane);
        var copy = hand.Hand.Single();
        int resolvedEvents = 0, playedEvents = 0;
        IReadOnlyList<Minion> captured = null;
        hand.CardResolved += (_, _) => resolvedEvents++;
        hand.CardPlayed += (_, affected) => { playedEvents++; captured = affected; };
        p1.CurrentMana = 1;
        Check(!hand.PlayCard(copy, context) && hand.Hand.Single() == copy && p1.CurrentMana == 1 &&
            resolvedEvents == 0 && playedEvents == 0, "Rejected sweep paid or emitted an event");
        p1.CurrentMana = 2;
        Check(hand.PlayCard(copy, context) && p1.CurrentMana == 0 && hand.Hand.Count == 0 &&
            resolvedEvents == 1 && playedEvents == 1 && captured?.Count == 0, "Legal empty sweep lost its empty hit list");
        results.Add("An empty enemy row produces an empty hit list only for a successful cast");

        var friendly=M("P1",4);var enemy=M("P2",4);
        p1.BoardMinions.Add(friendly);p2.BoardMinions.Add(enemy);
        arcane.onPlayEffect.Execute(context,new Target(enemy),p2);
        Check(friendly.CurrentHealth==3&&enemy.CurrentHealth==4,"Player Two AoE hit wrong board");
        results.Add("Arcane Explosion: Player Two caster hits Player One, even with an unrelated supplied target");

        p1.BoardMinions.Clear();p2.BoardMinions.Clear();var line=new[]{M("A",3),M("B",3),M("C",1),M("D",3),M("E",3)};p2.BoardMinions.AddRange(line);
        cone.onPlayEffect.Execute(context,new Target(line[2]),p1);
        Check(line[0].CurrentHealth==3&&line[4].CurrentHealth==3&&!line[0].IsFrozen&&!line[4].IsFrozen,"Cone hit non-neighbours");
        Check(line[1].CurrentHealth==2&&line[2].IsDead&&line[3].CurrentHealth==2&&line[1].IsFrozen&&line[2].IsFrozen&&line[3].IsFrozen,"Cone adjacency/damage/freeze incorrect");
        results.Add("Cone of Cold: center plus both neighbours, including lethal center, with no spill beyond three targets");

        p2.BoardMinions.Clear();line=new[]{M("A",3),M("Dead",0),M("B",3),M("C",3)};p2.BoardMinions.AddRange(line);
        cone.onPlayEffect.Execute(context,new Target(line[0]),p2);
        Check(line[0].CurrentHealth==2&&line[2].CurrentHealth==2&&line[3].CurrentHealth==3,"Cone edge/dead-slot adjacency incorrect");
        Check(((IAreaDamageEffect)cone.onPlayEffect).GetAffectedMinions(context,new Target(p1),p1).Count==0,"Cone accepted a hero target");
        results.Add("Cone edge/friendly targeting: living adjacency skips corpses; heroes are excluded");

        turns.EndTurn();
        p1.BoardMinions.Clear();p2.BoardMinions.Clear();friendly=M("AI ally",5);enemy=M("AI enemy",1);p2.BoardMinions.Add(friendly);p1.BoardMinions.Add(enemy);p2.CurrentMana=4;
        var aiHand=new PlayerHand(p2,new List<CardData>());aiHand.AddCardToHand(cone);new AIController(aiHand,context,board).TakeTurn();
        Check(enemy.IsDead&&!friendly.IsFrozen&&friendly.CurrentHealth==5,"AI Cone of Cold hit the wrong board");
        Check(aiHand.Hand.Count==0&&p2.CurrentMana==1,"AI Cone of Cold should spend 3 of 4 mana and consume the card");
        results.Add("AI casts Cone of Cold on an enemy for 3 mana and leaves its ally unharmed");

        p1.BoardMinions.Clear();p2.BoardMinions.Clear();p2.CurrentMana=7;aiHand=new PlayerHand(p2,new List<CardData>());aiHand.AddCardToHand(flame);
        new AIController(aiHand,context,board).TakeTurn();Check(aiHand.Hand.Count==1&&p2.CurrentMana==7,"AI wasted AoE on an empty board");
        turns.EndTurn();
        p1.CurrentMana=1;hand=new PlayerHand(p1,new List<CardData>());hand.AddCardToHand(flame);int events=0;hand.CardPlayed+=(c,a)=>events++;
        Check(!hand.PlayCard(hand.Hand[0],context,new Target(p1))&&hand.Hand.Count==1&&p1.CurrentMana==1&&events==0,"Failed cast changed state or fired VFX event");
        results.Add("Invalid/unhelpful casts: insufficient mana spends nothing; AI retains empty-board AoE");
        return results.ToArray();
    }
}
