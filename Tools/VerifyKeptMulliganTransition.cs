using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

// Live keep-all transition fixture. Uses normal dealt instances and real Confirm,
// never injects hand/deck/mana/clock state or saves a scene. Forced starter/manual
// settings are restored. Synthetic old-callback delivery verifies cancellation.
public static class VerifyKeptMulliganTransition
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool value,string message) { if(!value)throw new Exception("Kept mulligan: "+message); }
    static T Field<T>(EffectTester match,string name)=>(T)typeof(EffectTester).GetField(name,Private).GetValue(match);
    static MulliganController Controller(EffectTester match)=>Field<MulliganController>(match,"mulliganController");
    static PlayerHand Hand(EffectTester match,bool opponent=false)=>Field<PlayerHand>(match,opponent?"playerTwoHand":"playerOneHand");
    static async Task Until(Func<bool> condition,string message,int seconds=90)
    {
        var timer=System.Diagnostics.Stopwatch.StartNew();
        while(!condition()) { if(timer.Elapsed.TotalSeconds>seconds)throw new Exception(message);await Task.Delay(20); }
    }
    static async Task Frame()
    { int before=Time.frameCount;await Until(()=>Time.frameCount!=before,"Editor did not advance a frame",20); }
    static async Task Ready(EffectTester match)
    {
        var opening=match.GetComponent<NativeOpeningSequence>();
        await Until(()=>opening.SelectionReady&&opening.Deal.VisualComplete,"Source opening did not settle");
        await Frame();
    }
    static async Task Idle(EffectTester match)
    {
        await Frame();
        await Until(()=>!match.ActionEffectsBusy&&!match.handDisplay.drawPresentation.IsBusy&&
            !match.opponentHandDisplay.drawPresentation.IsBusy&&!Field<GameManager>(match,"gameManager").OpponentTurnPendingCompletion,
            "Opening/first draw did not settle");
    }
    static async Task Open(EffectTester match,StartingPlayerSelection starter,bool manual)
    {
        match.frontEnd.ShowMenu();match.startingPlayer=starter;match.manualControlMode=manual;await Until(()=>match.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub not ready");match.frontEnd.Play();await Until(()=>!match.frontEnd.gameObject.activeSelf,"Source leave did not complete");
    }
    static int Coins(PlayerHand hand,EffectTester match)=>hand.Hand.Concat(hand.Deck).Count(c=>c.Data==match.coinCard);
    static void DeliverOldCompletion(MulliganController old)
    { typeof(MulliganController).GetMethod("CompleteConfirmedMulligan",Private).Invoke(old,null); }

    static void Corners(GameObject snapshot,CardView expected,Camera camera)
    {
        var shown=snapshot.GetComponent<NativeCardFace>();var source=expected.GetComponent<NativeCardFace>();
        var a=new Vector3[4];var b=new Vector3[4];
        ((RectTransform)(shown.minionFace.activeSelf?shown.minionFace:shown.spellFace).transform).GetWorldCorners(a);
        ((RectTransform)(expected.Card.Data.cardType==CardType.Minion?source.minionFace:source.spellFace).transform).GetWorldCorners(b);
        for(int i=0;i<4;i++)Check(Vector2.Distance(camera.WorldToScreenPoint(a[i]),b[i])<1.5f,"Kept-card projected corner discontinuity "+i);
    }
    static void Geometry(EffectTester match,CardView[] origins)
    {
        var draw=match.handDisplay.drawPresentation;
        var flights=(IDictionary)typeof(NativeCardDrawPresentation).GetField("flights",Private).GetValue(draw);
        Check(flights.Count==origins.Length,"Kept flight count mismatch");
        foreach(var f in flights.Values)
        {
            var type=f.GetType();var root=(GameObject)type.GetField("root").GetValue(f);
            var front=(GameObject)type.GetField("front").GetValue(f);var target=(CardView)type.GetField("target").GetValue(f);
            var origin=origins.Single(v=>v.Card==target.Card);
            var sample=typeof(NativeCardDrawPresentation).GetMethod("Sample",Private);
            sample.Invoke(draw,new object[]{f,0f});Corners(front,origin,draw.Stage.Camera);
            var start=root.transform.localPosition;
            var args=new object[]{f,null,null,null};typeof(NativeCardDrawPresentation).GetMethod("TargetPose",Private).Invoke(draw,args);
            var end=(Vector3)args[1];sample.Invoke(draw,new object[]{f,.125f});
            // Independent source easeOutExpo at one quarter of the .5s move.
            var expected=start+(end-start)*(float)(1-System.Math.Pow(2,-2.5));
            Check(Vector3.Distance(root.transform.localPosition,expected)<.0001f,"Source .5s outExpo position changed");
            sample.Invoke(draw,new object[]{f,.5f});Corners(front,target,draw.Stage.Camera);
            sample.Invoke(draw,new object[]{f,0f});
        }
    }

    static async Task Complete(EffectTester match,StartingPlayerSelection starter,List<string> result)
    {
        await Open(match,starter,true);await Ready(match);
        var controller=Controller(match);var one=Hand(match);var two=Hand(match,true);
        int humanCount=starter==StartingPlayerSelection.PlayerOne?3:4;
        Check(one.Hand.Count==humanCount&&two.Hand.Count==7-humanCount,"Three/four-card opening changed");
        var accepted=one.Hand.ToArray();var oneDeck=one.Deck.ToArray();var twoDeck=two.Deck.ToArray();
        var row=match.mulliganPanel.GetComponentsInChildren<CardView>();
        var turns=Field<TurnManager>(match,"turnManager");int turn=turns.TurnNumber;
        match.confirmMulliganButton.onClick.Invoke();
        Check(controller.IsConfirming&&!controller.MulliganComplete&&match.handDisplay.drawPresentation.IsOpeningBusy,
            "Keep-all did not enter deferred source transition");
        Geometry(match,row);
        Time.timeScale=0;await Frame();await Frame();
        Check(!controller.MulliganComplete&&match.handDisplay.drawPresentation.IsOpeningBusy,"Source kept phase incorrectly uses unscaled time");
        Time.timeScale=1;
        Check(match.ActionEffectsBusy&&!match.TurnTimerActive&&!match.confirmMulliganButton.interactable,
            "Opening transition did not block actions/clock/Confirm");
        Check(row.All(v=>v==null||!v.button.interactable),"Accepted selection row remains interactive");
        Check(one.Hand.SequenceEqual(accepted)&&one.Deck.Count==oneDeck.Length&&two.Deck.Count==twoDeck.Length&&
            Coins(one,match)==0&&Coins(two,match)==(starter==StartingPlayerSelection.PlayerOne?1:0),
            "Transition changed kept identities/deck counts or granted friendly Coin before Birth");
        Check(!Field<CardDragResolver>(match,"cardDragResolver").CanPlayerOneDrag()&&
            !Field<GameManager>(match,"gameManager").CanUseHeroPower(one.CorePlayer),"Opening transition accepts card/power input");
        // Invoke listeners directly as well as the controller: a disabled Unity
        // button normally filters input, but acceptance must guard re-entry itself.
        match.confirmMulliganButton.onClick.Invoke();controller.OnConfirmMulliganClicked();
        match.endTurnButton.onClick.Invoke();
        foreach(var view in row)if(view!=null)view.button.onClick.Invoke();
        Check(turns.TurnNumber==turn&&one.Hand.SequenceEqual(accepted)&&one.Deck.Count==oneDeck.Length&&Coins(one,match)==0,
            "Repeated Confirm/EndTurn/selection mutated the accepted opening");
        // Kept cards finish at .5s while Coin/board waits run concurrently.
        // Slow scaled time lets this check observe that distinct source boundary.
        Time.timeScale=.25f;
        await Until(()=>!match.handDisplay.drawPresentation.IsOpeningBusy,"Kept .5s motion did not finish");
        Check(!controller.MulliganComplete&&controller.IsConfirming&&!match.TurnTimerActive&&
            match.GetComponent<NativeOpeningSequence>().IsFinishing&&one.Deck.Count==oneDeck.Length&&two.Deck.Count==twoDeck.Length,
            "Kept motion prematurely completed Coin/board wait or started first draw/clock");
        Time.timeScale=1;
        await Until(()=>controller.MulliganComplete,"Source keep-all transition never completed");
        Check(!controller.IsConfirming&&!match.handDisplay.drawPresentation.IsOpeningBusy,
            "Completed transition retained pending state");
        var first=starter==StartingPlayerSelection.PlayerOne?one:two;
        var second=first==one?two:one;
        Check(first.Hand.Count==4&&second.Hand.Count==5&&first.Deck.Count==26&&second.Deck.Count==26,
            "Completion changed original first draw/Coin/deck counts");
        Check(Coins(first,match)==0&&Coins(second,match)==1&&one.Hand.Count(c=>accepted.Contains(c))==accepted.Length,
            "Completion lost kept instances or granted Coin to the wrong side");
        int oneCount=one.Hand.Count,twoCount=two.Hand.Count;
        DeliverOldCompletion(controller);match.confirmMulliganButton.onClick.Invoke();
        Check(one.Hand.Count==oneCount&&two.Hand.Count==twoCount&&Coins(second,match)==1,
            "Completed callback/Confirm duplicated the first draw or Coin");
        await Idle(match);
        Check(!match.mulliganPanel.gameObject.activeSelf&&match.handDisplay.drawPresentation.ActiveCount==0&&
            !match.handDisplay.drawPresentation.IsOpeningBusy,"Completed transition leaked opening/draw presentation");
        result.Add(starter+": original "+humanCount+" kept identities; deferred Coin/draw/clock, input/double-confirm guards, exact completion counts and cleanup passed");
    }

    static async Task Cancel(EffectTester match,StartingPlayerSelection starter,List<string> result)
    {
        // Manual=false checks that an AI starter cannot act before completion.
        await Open(match,starter,false);await Ready(match);
        var old=Controller(match);var one=Hand(match);var two=Hand(match,true);
        int oneCount=one.Hand.Count,twoCount=two.Hand.Count,oneDeck=one.Deck.Count,twoDeck=two.Deck.Count;
        match.confirmMulliganButton.onClick.Invoke();
        Check(old.IsConfirming&&!old.MulliganComplete&&match.handDisplay.drawPresentation.IsOpeningBusy,
            "Cancellation fixture has no pending opening");
        Check(one.CorePlayer.BoardMinions.Count==0&&two.CorePlayer.BoardMinions.Count==0&&
            one.Deck.Count==oneDeck&&two.Deck.Count==twoDeck,"AI/draw began before pending opening finished");
        // The first-player branch grants the opponent's Coin synchronously at
        // EndMulligan entry. Menu cancellation must preserve accepted changes.
        oneCount=one.Hand.Count;twoCount=two.Hand.Count;
        int oneCoins=Coins(one,match),twoCoins=Coins(two,match);
        await Frame();match.frontEnd.ShowMenu();
        Check(!old.IsConfirming&&!old.MulliganComplete&&!match.handDisplay.drawPresentation.IsOpeningBusy&&!match.ActionEffectsBusy,
            "Menu failed to cancel opening pending state");
        DeliverOldCompletion(old);await Frame();
        Check(one.Hand.Count==oneCount&&two.Hand.Count==twoCount&&one.Deck.Count==oneDeck&&two.Deck.Count==twoDeck&&
            Coins(one,match)==oneCoins&&Coins(two,match)==twoCoins,"Cancelled old completion granted Coin/draw or resumed the old match");
        await Until(()=>match.frontEnd.mainMenu.GetComponent<NativeMenuPresentation>().InputReady,"Hub return did not complete");match.frontEnd.Play();await Until(()=>!match.frontEnd.gameObject.activeSelf,"Source leave did not complete");await Frame();var fresh=Controller(match);
        Check(!ReferenceEquals(old,fresh)&&!fresh.IsConfirming&&!fresh.MulliganComplete&&
            match.mulliganPanel.gameObject.activeInHierarchy&&match.GetComponent<NativeOpeningSequence>().IsDealing&&
            !match.confirmMulliganButton.gameObject.activeInHierarchy,
            "Restart retained old controller or skipped the new opening gate");
        DeliverOldCompletion(old);
        Check(!fresh.MulliganComplete&&match.mulliganPanel.gameObject.activeInHierarchy&&match.GetComponent<NativeOpeningSequence>().IsDealing,
            "Late old completion dismissed or completed the new mulligan");
        await Ready(match);
        Check(match.confirmMulliganButton.interactable,"Fresh source choice did not restore Confirm");
        result.Add(starter+": menu cancellation, AI withheld, stale callback ignored, fresh restart/Confirm passed");
    }

    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying&&Mathf.Abs(Time.timeScale-1)<.00001f,"Normal Play/timeScale1 required");
        var match=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(match!=null&&Mathf.Abs(match.turnDurationSeconds-75)<.001f,"Unchanged normal75s clock required");
        var previousStarter=match.startingPlayer;bool previousManual=match.manualControlMode;var previousRandom=UnityEngine.Random.state;
        var result=new List<string>();
        try
        {
            foreach(var starter in new[]{StartingPlayerSelection.PlayerOne,StartingPlayerSelection.PlayerTwo})
            { await Complete(match,starter,result);await Cancel(match,starter,result); }
            return "PASS keep-all source transition: "+string.Join("; ",result)+". No fixture saved; replacement-animation parity is separate.";
        }
        finally
        {
            Time.timeScale=1;match.frontEnd.ShowMenu();match.startingPlayer=previousStarter;match.manualControlMode=previousManual;
            UnityEngine.Random.state=previousRandom;
        }
    }
}
