using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Disposable focused presentation fixtures, not a full ordinary match. No source
// assets or preferences modified. Run in Play; stop Play afterward, never save.
public static class VerifySharedTargeting
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    sealed class RuntimeErrors:IDisposable
    {
        Exception first;
        public RuntimeErrors(){Application.logMessageReceived+=Capture;}
        void Capture(string message,string stack,LogType type)
        {
            if(first==null&&(type==LogType.Exception||type==LogType.Error||type==LogType.Assert))
                first=new Exception("Shared targeting first Unity "+type+": "+message+"\n"+stack);
        }
        public void ThrowFirst(){if(first!=null)throw first;}
        public void Dispose(){Application.logMessageReceived-=Capture;}
    }
    static RuntimeErrors runtimeErrors;
    static T Field<T>(EffectTester e,string name)=>(T)typeof(EffectTester).GetField(name,Private).GetValue(e);
    static void Check(bool value,string message){runtimeErrors?.ThrowFirst();if(!value)throw new Exception(message);}
    static void Refresh(EffectTester e){typeof(EffectTester).GetMethod("RefreshAll",Private).Invoke(e,null);Canvas.ForceUpdateCanvases();}
    static async Task Until(Func<bool> done,string message)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();
        while(true)
        {
            runtimeErrors?.ThrowFirst();
            if(!EditorApplication.isPlaying)throw new Exception("Play mode stopped while waiting: "+message);
            if(done()){runtimeErrors?.ThrowFirst();return;}
            if(watch.Elapsed.TotalSeconds>90)throw new Exception(message);
            await Task.Delay(20);
        }
    }
    static async Task Frame()
    {
        int frame=Time.frameCount;
        await Until(()=>Time.frameCount!=frame,"Editor did not advance a targeting-registration frame");
        Canvas.ForceUpdateCanvases();
    }
    static async Task Begin(EffectTester e)
    {
        e.frontEnd.ShowMenu();e.startingPlayer=StartingPlayerSelection.PlayerOne;e.manualControlMode=true;
        e.frontEnd.Play();e.confirmMulliganButton.onClick.Invoke();
        await Until(()=>!e.ActionEffectsBusy&&!e.handDisplay.drawPresentation.IsBusy&&!e.opponentHandDisplay.drawPresentation.IsBusy,"Opening did not settle");
        e.faceView.Player.CurrentMana=10;Refresh(e);await Frame();
    }
    static Transform View(EffectTester e,Minion minion)=>e.boardDisplay.GetViewTransform(minion)??e.opponentBoardDisplay.GetViewTransform(minion);
    static Minion Add(EffectTester e,Player owner,string name,bool taunt=false)
    {
        var minion=new Minion(name,3,20,taunt,e.cardPool.First(c=>c.artwork!=null).artwork);minion.ResetForNewTurn();
        owner.BoardMinions.Add(minion);return minion;
    }
    static void Aim(EffectTester e,Transform destination,bool valid)
    {
        var ribbon=e.targetingRibbon;ribbon.PreviewPointer=destination.position;ribbon.SendMessage("Update");
        Check(ribbon.Visible&&ribbon.HoverValid==valid,"Shared target validity feedback mismatch: "+Diagnostic(e,destination,valid));
        var native=ribbon.nativePresentation;
        Check(native!=null&&native.head.gameObject.activeSelf&&native.dashes.Any(d=>d.gameObject.activeSelf),"Original targeting head/dashes absent");
        Check(native.ring.gameObject.activeSelf==valid,"Original bullseye ring does not follow target legality");
        Check(!ribbon.raycastTarget&&native.GetComponentsInChildren<Graphic>(true).All(g=>!g.raycastTarget),"Targeting presentation intercepts input");
    }
    static string Identity(Target target)=>target==null?"none":target.TargetMinion!=null?
        "minion:"+target.TargetMinion.MinionName+"(hp="+target.TargetMinion.CurrentHealth+")":
        target.TargetPlayer!=null?"hero:"+target.TargetPlayer.PlayerName:"empty";
    static string ObjectIdentity(GameObject go)
    {
        var minion=go.GetComponentInParent<MinionView>();
        if(minion!=null)return Identity(minion.Minion!=null?new Target(minion.Minion):null);
        var face=go.GetComponentInParent<FaceView>();
        return face!=null?Identity(face.Player!=null?new Target(face.Player):null):"non-target";
    }
    static string Diagnostic(EffectTester e,Transform destination,bool expected)
    {
        var ribbon=e.targetingRibbon;var hits=new List<RaycastResult>();
        var point=ribbon.PreviewPointer??(Vector2)destination.position;
        if(EventSystem.current!=null)EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);
        string source=ribbon.source!=null?ribbon.source.name:"none";
        string selected=Field<CombatInputController>(e,"combatInputController").SelectedAttacker?.MinionName??"none";
        return "destination="+destination.name+"/"+ObjectIdentity(destination.gameObject)+" at="+point+
            ", expected="+expected+", visible="+ribbon.Visible+", HoverValid="+ribbon.HoverValid+
            ", hover="+Identity(ribbon.HoverTarget)+", source="+source+", selected="+selected+
            ", turn="+e.TimedTurnNumber+", busy="+e.ActionEffectsBusy+", expired="+e.TurnTimeExpired+
            ", hits=["+string.Join("; ",hits.Take(8).Select(h=>h.gameObject.name+"/"+ObjectIdentity(h.gameObject)+" depth="+h.depth))+ "]";
    }
    static void Hidden(EffectTester e)
    {
        var n=e.targetingRibbon.nativePresentation;
        Check(!e.targetingRibbon.Visible&&!n.head.gameObject.activeSelf&&!n.ring.gameObject.activeSelf&&n.dashes.All(d=>!d.gameObject.activeSelf),"Targeting cleanup retained native parts");
    }
    static PointerEventData Pointer(Transform origin,int id=-1)=>new PointerEventData(EventSystem.current)
    {pointerId=id,button=PointerEventData.InputButton.Left,position=origin.position};
    static async Task<CardView> HandView(EffectTester e,CardData card)
    {
        var hand=Field<PlayerHand>(e,"playerOneHand");hand.Hand.Clear();hand.AddCardToHand(card);Refresh(e);
        await Frame();
        return e.handDisplay.handPanel.GetComponentsInChildren<CardView>().Single(v=>v.Card.Data==card);
    }
    static void Move(EffectTester e,CardView view,PointerEventData pointer,Transform target,bool valid)
    {
        pointer.position=target.position;view.OnDrag(pointer);e.targetingRibbon.SendMessage("Update");
        Check(e.targetingRibbon.Visible&&e.targetingRibbon.HoverValid==valid,"Held spell feedback did not follow its accepted pointer: "+Diagnostic(e,target,valid));
        Check(e.targetingRibbon.nativePresentation.ring.gameObject.activeSelf==valid,"Held spell bullseye feedback mismatch");
    }
    static async Task Attacks(EffectTester e)
    {
        await Begin(e);e.faceView.Player.BoardMinions.Clear();e.opponentFaceView.Player.BoardMinions.Clear();
        var attacker=Add(e,e.faceView.Player,"Shared attacker");var taunt=Add(e,e.opponentFaceView.Player,"Shared Taunt",true);
        Refresh(e);await Frame();var controller=Field<CombatInputController>(e,"combatInputController");
        View(e,attacker).GetComponent<MinionView>().button.onClick.Invoke();await Frame();
        int hp=e.opponentFaceView.Player.Health;int mana=e.faceView.Player.CurrentMana;
        Aim(e,e.opponentFaceView.transform,false);Aim(e,View(e,taunt),true);Aim(e,e.faceView.transform,false);
        Check(!attacker.HasAttackedThisTurn&&e.opponentFaceView.Player.Health==hp&&e.faceView.Player.CurrentMana==mana,"Aiming mutated combat or mana");
        var previousSource=e.targetingRibbon.source;Refresh(e);await Frame();Aim(e,View(e,taunt),true);
        Check(e.targetingRibbon.source==View(e,attacker)&&e.targetingRibbon.source!=previousSource,"Attack arrow retained a destroyed pre-refresh origin");
        e.targetingRibbon.CancelRequested?.Invoke();Hidden(e);Check(controller.SelectedAttacker==null,"Cancel retained attack selection");
        View(e,attacker).GetComponent<MinionView>().button.onClick.Invoke();await Frame();View(e,taunt).GetComponent<MinionView>().button.onClick.Invoke();
        Hidden(e);Check(attacker.HasAttackedThisTurn&&taunt.CurrentHealth==17&&e.faceView.Player.CurrentMana==mana,"Actual attack acceptance changed with aiming");
        await Until(()=>!e.ActionEffectsBusy,"Accepted attack did not finish");
        await Until(()=>!e.endTurnButton.GetComponent<NativeTurnButtonPresentation>().IsTransitioning,"Original button transition stuck");
        e.endTurnButton.onClick.Invoke();await Until(()=>e.TimedTurnNumber==2,"Manual second-player turn absent");
        await Until(()=>!e.handDisplay.drawPresentation.IsBusy&&!e.opponentHandDisplay.drawPresentation.IsBusy,"Second-side draw did not settle");
        var two=Add(e,e.opponentFaceView.Player,"Shared second-side attacker");Refresh(e);await Frame();
        View(e,two).GetComponent<MinionView>().button.onClick.Invoke();await Frame();Aim(e,e.faceView.transform,true);Aim(e,e.opponentFaceView.transform,false);
        int before=e.faceView.Player.Health;e.faceView.button.onClick.Invoke();Hidden(e);
        Check(e.faceView.Player.Health==before-3&&two.HasAttackedThisTurn,"Second-side aiming changed actual combat routing");
        await Until(()=>!e.ActionEffectsBusy,"Second-side attack did not finish");
    }
    static async Task Spells(EffectTester e)
    {
        await Begin(e);e.faceView.Player.BoardMinions.Clear();e.opponentFaceView.Player.BoardMinions.Clear();
        var friendly=Add(e,e.faceView.Player,"Friendly spell target");var enemy=Add(e,e.opponentFaceView.Player,"Enemy spell target");Refresh(e);
        var fire=e.cardPool.First(c=>c.cardName=="Fireball");var view=await HandView(e,fire);var pointer=Pointer(view.transform);
        int mana=e.faceView.Player.CurrentMana;int health=e.opponentFaceView.Player.Health;
        view.OnBeginDrag(pointer);Move(e,view,pointer,e.opponentFaceView.transform,true);Move(e,view,pointer,View(e,friendly),true);
        var foreign=Pointer(e.faceView.transform,77);view.OnDrag(foreign);view.OnEndDrag(foreign);
        e.targetingRibbon.SendMessage("Update");
        Check(e.targetingRibbon.Visible&&Field<CardDragResolver>(e,"cardDragResolver").DragInProgress&&
            e.targetingRibbon.HoverTarget?.TargetMinion==friendly,"Foreign pointer moved or resolved targeted spell aim: "+Diagnostic(e,View(e,friendly),true));
        Check(e.faceView.Player.CurrentMana==mana&&e.opponentFaceView.Player.Health==health,"Holding/foreign release spent a targeted spell");
        e.targetingRibbon.CancelRequested?.Invoke();view.OnEndDrag(pointer);Hidden(e);
        Check(Field<PlayerHand>(e,"playerOneHand").Hand.Count==1&&e.faceView.Player.CurrentMana==mana,"Cancelled targeted spell resolved on late release");

        // Historical source cards supply focused Friendly/AnyMinion contracts without
        // adding them to the current playable pool or changing their assets.
        var heal=AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Project/ScriptableObjects/Cards/TestCard_RebirthsTouch.asset");
        Check(heal!=null&&heal.targetRequirement==TargetRequirement.Friendly,"Friendly targeting fixture asset absent");
        view=await HandView(e,heal);pointer=Pointer(view.transform);view.OnBeginDrag(pointer);
        Move(e,view,pointer,View(e,friendly),true);Move(e,view,pointer,e.faceView.transform,true);Move(e,view,pointer,View(e,enemy),false);
        view.OnEndDrag(pointer);Hidden(e);Check(Field<PlayerHand>(e,"playerOneHand").Hand.Count==1&&e.faceView.Player.CurrentMana==mana,"Invalid Friendly drop spent the card");
        var cone=e.cardPool.First(c=>c.cardName=="Cone of Cold");view=await HandView(e,cone);pointer=Pointer(view.transform);view.OnBeginDrag(pointer);
        Move(e,view,pointer,e.opponentFaceView.transform,false);Move(e,view,pointer,View(e,enemy),true);e.CancelPendingInput();Hidden(e);

        view=await HandView(e,fire);e.faceView.Player.CurrentMana=0;pointer=Pointer(view.transform);view.OnBeginDrag(pointer);
        Move(e,view,pointer,e.opponentFaceView.transform,false);view.OnEndDrag(pointer);Hidden(e);
        Check(Field<PlayerHand>(e,"playerOneHand").Hand.Count==1&&e.opponentFaceView.Player.Health==health,"Unaffordable feedback accepted damage/card spending");
        e.faceView.Player.CurrentMana=10;view=await HandView(e,fire);pointer=Pointer(view.transform);view.OnBeginDrag(pointer);
        Move(e,view,pointer,e.opponentFaceView.transform,true);view.OnEndDrag(pointer);Hidden(e);
        Check(Field<PlayerHand>(e,"playerOneHand").Hand.Count==0&&e.faceView.Player.CurrentMana==10-fire.manaCost&&
            e.opponentFaceView.Player.Health==health-CardDamage.GetAmount(fire.onPlayEffect,e.faceView.Player),"Targeted release changed spell spending/damage");
        await Until(()=>!e.ActionEffectsBusy,"Targeted spell did not finish");
        var coin=e.coinCard;e.faceView.Player.CurrentMana=10;view=await HandView(e,coin);pointer=Pointer(view.transform);view.OnBeginDrag(pointer);
        Hidden(e);e.CancelPendingInput();
    }
    static async Task PowersAndCleanup(EffectTester e)
    {
        await Begin(e);var combat=Field<CombatInputController>(e,"combatInputController");var drag=Field<CardDragResolver>(e,"cardDragResolver");
        var board=Field<Board>(e,"board");
        Check(HeroPower.IsValidTarget(HeroPowerKind.Fireblast,new Target(e.faceView.Player),board)&&
            !HeroPower.IsValidTarget(HeroPowerKind.Fireblast,new Target(new Player("Off-match target")),board)&&
            !HeroPower.IsValidTarget(HeroPowerKind.Fireblast,new Target(new Minion("Off-board target",1,1)),board),
            "Power feedback no longer shares the accepted power target boundary");
        e.heroPowerButton.onClick.Invoke();Aim(e,e.opponentFaceView.transform,true);
        combat.ClearSelection();drag.CancelDrag();Check(e.targetingRibbon.Visible,"Unrelated owner cleanup cleared the power arrow");
        int mana=e.faceView.Player.CurrentMana;int hp=e.opponentFaceView.Player.Health;e.opponentFaceView.button.onClick.Invoke();
        Hidden(e);Check(e.faceView.Player.CurrentMana==mana-2&&e.opponentFaceView.Player.Health==hp-1,"Existing power targeting path changed");
        await Until(()=>!e.ActionEffectsBusy,"Power effect did not finish");
        var fire=e.cardPool.First(c=>c.cardName=="Fireball");var view=await HandView(e,fire);var pointer=Pointer(view.transform);view.OnBeginDrag(pointer);
        Move(e,view,pointer,e.opponentFaceView.transform,true);int before=e.TimedTurnNumber;
        Field<TurnClock>(e,"turnClock").Advance(e.TurnTimeRemaining+1);typeof(EffectTester).GetMethod("Update",Private).Invoke(e,null);
        view.OnEndDrag(pointer);Hidden(e);
        Check(e.TimedTurnNumber==before+1&&!drag.DragInProgress&&Field<PlayerHand>(e,"playerOneHand").Hand.Any(c=>c.Data==fire),"Expiry failed to cancel targeted drag safely");
        await Begin(e);var attacker=Add(e,e.faceView.Player,"Menu-selected attacker");Refresh(e);await Frame();
        View(e,attacker).GetComponent<MinionView>().button.onClick.Invoke();await Frame();Aim(e,e.opponentFaceView.transform,true);
        var oldCombat=Field<CombatInputController>(e,"combatInputController");e.frontEnd.ShowMenu();Hidden(e);
        await Begin(e);e.heroPowerButton.onClick.Invoke();Aim(e,e.opponentFaceView.transform,true);
        oldCombat.ClearSelection();Check(e.targetingRibbon.Visible,"Old match owner cleared the new match's power aiming");
        e.CancelPendingInput();Hidden(e);
    }
    public static async Task<string[]> Main(string scenario="all")
    {
        Check(EditorApplication.isPlaying,"Play mode required");var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(e!=null&&e.frontEnd!=null,"Live match/front end absent");
        bool manual=e.manualControlMode;var first=e.startingPlayer;var random=UnityEngine.Random.state;
        var capture=new RuntimeErrors();var priorCapture=runtimeErrors;runtimeErrors=capture;Exception failure=null;
        try
        {
            Check(new[]{"all","attacks","spells","cleanup"}.Contains(scenario),"Unknown targeting scenario");
            var results=new List<string>();
            if(scenario=="all"||scenario=="attacks"){await Attacks(e);results.Add("Both-side attack aiming, Taunt-invalid hero feedback, original topology/no interception, refreshed origins, cancel and accepted combat passed");}
            if(scenario=="all"||scenario=="spells"){await Spells(e);results.Add("Any/Friendly/minion-only spell feedback, accepted pointer ownership, invalid/unaffordable/cancelled release and actual spend/damage passed; untargeted Coin adds no aiming");}
            if(scenario=="all"||scenario=="cleanup"){await PowersAndCleanup(e);results.Add("Power path/owner isolation, targeted-drag timeout, menu and new-match stale-owner cleanup passed");}
            return results.ToArray();
        }
        catch(Exception error){failure=error;capture.ThrowFirst();throw;}
        finally
        {
            try
            {
                // Exiting Play destroys these scene references. Cleanup must not
                // replace the first runtime failure with MissingReferenceException.
                if(EditorApplication.isPlaying&&e!=null)
                {
                    try{if(e.frontEnd!=null)e.frontEnd.ShowMenu();}
                    finally
                    {
                        if(e!=null){e.manualControlMode=manual;e.startingPlayer=first;}
                        UnityEngine.Random.state=random;
                    }
                }
                if(failure==null)capture.ThrowFirst();
            }
            catch{if(failure==null){capture.ThrowFirst();throw;}}
            finally{runtimeErrors=priorCapture;capture.Dispose();}
        }
    }
}
