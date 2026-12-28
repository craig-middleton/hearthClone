using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

public static class VerifyStartingDecks
{
    static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static PlayerHand Hand(EffectTester e,string name)=>(PlayerHand)typeof(EffectTester).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(e);
    static Board MatchBoard(EffectTester e) => ((GameContext)typeof(EffectTester).GetField("context",
        BindingFlags.Instance | BindingFlags.NonPublic).GetValue(e)).Board;
    static string Counts(EffectTester e)
    {
        var one=Hand(e,"playerOneHand");var two=Hand(e,"playerTwoHand");var a=one.Deck.Concat(one.Hand).ToArray();var b=two.Deck.Concat(two.Hand).ToArray();
        Check(e.coinCard!=null,"Playable match is missing The Coin");
        Check(a.Count(c=>c.Data!=e.coinCard)==30&&b.Count(c=>c.Data!=e.coinCard)==30,"Each constructed deck must contain thirty regular cards, separate from Coin");
        bool mulligan=e.mulliganPanel.gameObject.activeSelf;
        int coinCount=a.Concat(b).Count(c=>c.Data==e.coinCard);
        Check(coinCount==(mulligan?0:1)&&a.Length+b.Length==(mulligan?60:61),"Coin must appear only after mulligan as one extra instance");
        var turns=(TurnManager)typeof(EffectTester).GetField("turnManager",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(e);
        bool oneFirst=turns.CurrentPlayer==one.CorePlayer;
        // Manual control keeps both openings unplayed, whichever random side starts.
        Check(turns.TurnNumber==1&&one.Hand.Count==(oneFirst?(mulligan?3:4):(mulligan?4:5))&&
            two.Hand.Count==(oneFirst?(mulligan?4:5):(mulligan?3:4)),"Random starter's 3/4 opening, first draw or Coin hand count is wrong");
        Check(mulligan||a.Count(c=>c.Data==e.coinCard)==(oneFirst?0:1),"Coin was granted to the starter");
        Check(a.Concat(b).Distinct().Count()==a.Length+b.Length,"A CardInstance was shared between slots or players");
        bool ActiveOrCoin(CardInstance c) => c.Data == e.coinCard || e.Database.IsActive(c.Data);
        Check(b.All(ActiveOrCoin) && (e.frontEnd.HasCustomDeck || a.All(ActiveOrCoin)),
            "Generated deck contains a retired card");
        Check(a.Where(c=>c.Data!=e.coinCard).GroupBy(c=>c.Data).All(g=>g.Count()<=e.copiesPerCard)&&b.Where(c=>c.Data!=e.coinCard).GroupBy(c=>c.Data).All(g=>g.Count()<=e.copiesPerCard),"Deck exceeds the per-card copy limit");
        Check((oneFirst?one:two).CorePlayer.MaxMana==1&&(oneFirst?two:one).CorePlayer.MaxMana==0,"Opening mana did not follow the actual starter");
        return $"starter={(oneFirst?"P1":"P2")}; P1={one.Deck.Count} deck + {one.Hand.Count} hand; P2={two.Deck.Count} deck + {two.Hand.Count} hand; Coin={coinCount}";
    }
    public static async Task<string[]> Main()
    {
        Check(EditorApplication.isPlaying, "Play mode required");
        var e = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        bool oldManual = e.manualControlMode;
        var oldFirst = e.startingPlayer;
        try
        {
            e.manualControlMode = true;
            e.startingPlayer = StartingPlayerSelection.PlayerOne;
            await MatchReadiness.Open(e);
            Check(!e.IsOpponentTurn, "Expected Player One to start");
            string initialOpening = Counts(e);
            await MatchReadiness.ConfirmAndSettle(e);
            string turnOne = Counts(e);
            var firstBoard = MatchBoard(e);
            Check(firstBoard.CanAct(e.faceView.Player) && !firstBoard.CanAct(e.opponentFaceView.Player),
                "Opening turn belongs to the wrong player");
            int previous = e.boardThemes.CurrentIndex;

            // Stage a result so restart exercises the visible Play Again button.
            var enemy = e.opponentFaceView.Player;
            enemy.TakeDamage(enemy.Health + enemy.Armor);
            var manager = (GameManager)typeof(EffectTester).GetField("gameManager",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(e);
            manager.AfterGameAction();
            e.startingPlayer = StartingPlayerSelection.PlayerTwo;
            await MatchReadiness.PlayAgain(e);
            Check(e.IsOpponentTurn, "Expected Player Two to start the rematch");
            string opening = Counts(e);
            Check(e.boardThemes.CurrentIndex >= 0 && e.boardThemes.CurrentIndex < e.boardThemes.boards.Count,
                "Restart did not choose a valid board");
            Check(e.boardThemes.boards.Count(b => b != null && b.activeSelf) == 1, "Restart must show exactly one board");
            if (e.boardThemes.boards.Count > 1)
                Check(e.boardThemes.CurrentIndex != previous, "Restart did not choose a different board");
            await MatchReadiness.ConfirmAndSettle(e);
            string restarted = Counts(e);
            var nextBoard = MatchBoard(e);
            Check(firstBoard.GameOver && !firstBoard.CanAct(firstBoard.PlayerOne) &&
                nextBoard.CanAct(e.opponentFaceView.Player) && !nextBoard.CanAct(e.faceView.Player) &&
                !nextBoard.CanAct(enemy), "Play Again retained a finished turn or accepted a stale player");
            await MatchReadiness.PassOpeningTurn(e);
            return new[] { "Initial opening: " + initialOpening, "Turn one: " + turnOne,
                "Restart opening: " + opening, "Restart turn one: " + restarted,
                "Thirty regular cards per deck, extra Coin, distinct instances, copy limits, restart board and Player Two End Turn passed" };
        }
        finally
        {
            e.startingPlayer = oldFirst;
            e.manualControlMode = oldManual;
            await MatchReadiness.ReturnToMenu(e);
        }
    }
}
