using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using UnityEngine;
using UnityEngine.UI;
namespace HearthstoneClone.UI
{
 [DefaultExecutionOrder(100)]
 public sealed class NativeOpeningSequence : MonoBehaviour
 {
  public NativeOpeningLibrary library;
  public NativeMulliganOpeningDeal Deal;
  public EffectTester match;
  public NativeMulliganPresentation layout;
  public NativeMulliganConfirmSurface surface;
  public Camera boardCamera;
  public Image ambientShade;
  public bool IsDealing=>Deal!=null&&Deal.IsRunning&&!Deal.Ready;
  public bool IsFinishing {get;private set;}
  public bool IsBusy=>IsDealing||IsFinishing||coinCard!=null;
  public bool SelectionReady=>Deal!=null&&Deal.Ready&&!IsFinishing;
  public GameObject CoinActor=>coin?.Root;
  public int ParticleCount=>coin?.ParticleCount??0;
  readonly List<NativeOpeningCardVisual> dealt=new List<NativeOpeningCardVisual>();
  readonly List<NativeMulliganParticleSet.Draw> draws=new List<NativeMulliganParticleSet.Draw>();
  NativeOpeningActor coin,summon;
  NativeOpeningCardVisual coinCard;
  public NativeMovingCardStage CardStage {get;private set;}
  CardInstance coinInstance;
  CardView[] sourceCards;
  float flipStarted,birthStarted=-1,summonStarted=-1,reflowStarted=-1;
  bool friendlyFirst,choiceShown;
  bool outStarted,fadeStarted;
  Quaternion coinSpawnRotation;
  float lightsStarted=-1;
  Material ownedShade,originalShade;
  AudioSource audio;
  Coroutine finish;
  public void Begin(bool first)
  {
   Cancel();friendlyFirst=first;choiceShown=false;Deal.layout=layout;Deal.Begin(first);
   if(ambientShade!=null){originalShade=ambientShade.material;ownedShade=new Material(originalShade){hideFlags=HideFlags.HideAndDontSave};ambientShade.material=ownedShade;ambientShade.gameObject.SetActive(true);}
   sourceCards=match.mulliganPanel.GetComponentsInChildren<CardView>();
   CardStage=new NativeMovingCardStage(match.mulliganPanel.parent,layout.boardCamera,2);
   CardStage.Display.transform.SetSiblingIndex(match.mulliganPanel.GetSiblingIndex()+1);
   foreach(var view in sourceCards){if(view.button!=null)view.button.interactable=false;dealt.Add(new NativeOpeningCardVisual(view,CardStage));}
   match.confirmMulliganButton.gameObject.SetActive(false);surface.gameObject.SetActive(true);
  }
  void LateUpdate()
  {
   if(ownedShade!=null)
   {
    float t=lightsStarted<0?0:Mathf.Clamp01((Time.time-lightsStarted)/3);
    float raised=NativeCardMotionMath.InOutPower(t,2);ownedShade.SetFloat("_OpeningBlend",1-raised);
    if(t>=1)ReleaseShade();
   }
   if(Deal!=null&&Deal.IsRunning)
   {
    if(coin==null&&Deal.Age>=NativeMulliganOpeningDeal.CoinFlipAge)Flip();
    if(!choiceShown&&Deal.Ready)
    {
     choiceShown=true;match.confirmMulliganButton.gameObject.SetActive(true);match.confirmMulliganButton.interactable=true;
     foreach(var view in sourceCards)if(view!=null&&view.button!=null)view.button.interactable=true;
    }
    if(dealt.Count>0)
    {
     for(int i=0;i<dealt.Count;i++)
     {bool visible=Deal.SourcePose(i,dealt.Count,out var p,out var q,out var s);dealt[i].Pose(layout.boardCamera,p,q,s,visible,Deal.Ready);if(sourceCards[i]!=null){dealt[i].Hide(sourceCards[i],Deal.Ready);dealt[i].Selection(sourceCards[i],Deal.Ready);}}
     if(Deal.VisualComplete){foreach(var v in dealt)v.Dispose();dealt.Clear();}
    }
   }
   if(coin!=null)
   {
    coin.Sample(Time.time);
    if(birthStarted>=0&&Time.time-birthStarted>=.1f){coin.Particles("GameObject/FX_Motes",false);coin.Particles("GameObject/FX_Motes2",false);birthStarted=-1;}
   }
   UpdateSummon();
   if(dealt.Count==0&&coinCard==null){CardStage?.Dispose();CardStage=null;}
   // The physical Coin settles behind the bonus-card slot before that card
   // launches. Its original LEqual shaders would be occluded by the nearer card;
   // separate UI surfaces must preserve that order during this source phase.
   SetCoinBehindCards(!friendlyFirst&&coin!=null&&coinCard==null&&Deal!=null&&
    ((Deal.IsRunning&&Deal.Age>=NativeMulliganOpeningDeal.BonusDealAge)||IsFinishing));
   draws.Clear();var camera=layout.boardCamera;
   coin?.Append(camera,draws);summon?.Append(camera,draws);
   if(draws.Count>0)surface.RenderDraws(camera,draws);else surface.gameObject.SetActive(false);
  }
  void SetCoinBehindCards(bool behind)
  {
   if(surface==null||match==null||match.mulliganPanel==null)return;
   var panel=match.mulliganPanel;var overlay=surface.transform;
   if(overlay.parent!=panel.parent)return;
   if(behind)
   {
    if(overlay.GetSiblingIndex()>panel.GetSiblingIndex())overlay.SetSiblingIndex(panel.GetSiblingIndex());
    return;
   }
   // The original foreground surface is also above its moving-card capture.
   // Restore that complete order for the initial flip and later Summon.
   var boundary=panel;var display=CardStage?.Display;
   if(display!=null&&display.transform.parent==overlay.parent&&display.transform.GetSiblingIndex()>boundary.GetSiblingIndex())boundary=display.transform;
   if(overlay.GetSiblingIndex()<boundary.GetSiblingIndex())overlay.SetSiblingIndex(boundary.GetSiblingIndex());
  }
  void Flip()
  {
   coin=new NativeOpeningActor(library,library.coinPrefab);coin.Root.transform.SetPositionAndRotation(new Vector3(-3.4434102f,.18274975f,-4.9946103f),Quaternion.identity);
   flipStarted=Time.time;
   coin.Play("CoinSpawn1_edit","CoinSpawn",flipStarted);
   coin.Play(friendlyFirst?"MulliganCoinDrop2_Edit":"MulliganCoinDropGo2Card","GameObject/MulliganCoinDrop1",flipStarted);
   coin.Play(friendlyFirst?"MulliganCoinDrop2Glow_Edit":"MulliganCoinDrop1Glow_Edit","GameObject/MulliganCoinDrop1_Glow",flipStarted);
   PlayOpeningSound(library.coinFlip,.7f);
   surface.gameObject.SetActive(true);
  }
  void PlayOpeningSound(AudioClip clip,float volume)
  {
   if(clip==null)return;
   if(audio==null)
   {
    audio=gameObject.AddComponent<AudioSource>();
    audio.playOnAwake=false;
    audio.spatialBlend=0;
   }
   audio.PlayOneShot(clip,volume);
  }
  public bool BeginFinish(Action grantCoin,Action completed)
  {
   if(IsFinishing||!SelectionReady)return false;
   foreach(var v in dealt)v.Dispose();dealt.Clear();Deal.Cancel();IsFinishing=true;choiceShown=false;
   finish=StartCoroutine(Finish(grantCoin,completed));return true;
  }
  IEnumerator Finish(Action grantCoin,Action completed)
  {
   if(friendlyFirst){coin?.Dispose();coin=null;grantCoin?.Invoke();}
   else
   {
    if(coin!=null)
    {
     yield return new WaitForSeconds(.5f);coin.Play("Coin2Card","GameObject",Time.time);birthStarted=Time.time;
     coin.Particles("GameObject/FX_Motes",true);coin.Particles("GameObject/FX_Motes2",true);
     PlayOpeningSound(library.coinBirth,.35f);
     yield return new WaitForSeconds(.1f);
    }
    grantCoin?.Invoke();StartSummon();yield return new WaitForSeconds(1);
   }
   // Source EndMulliganWithTiming starts this wait after optional Coin handling.
   lightsStarted=Time.time;
   yield return new WaitForSeconds(1.5f);
   // The Coin can finish its move in LateUpdate after the board wait expires.
   // Start the draw, clock and first input refresh together, once it has landed.
   while(coinCard!=null)yield return null;
   IsFinishing=false;finish=null;completed?.Invoke();
  }
  void StartSummon()
  {
   var target=match.handDisplay.handPanel.GetComponentsInChildren<CardView>().LastOrDefault(v=>v.Card.Data==match.coinCard);if(target==null)return;
   if(CardStage==null){CardStage=new NativeMovingCardStage(match.mulliganPanel.parent,layout.boardCamera,2);CardStage.Display.transform.SetSiblingIndex(match.mulliganPanel.GetSiblingIndex()+1);}
   coinInstance=target.Card;coinCard=new NativeOpeningCardVisual(target,CardStage);
   float depth=boardCamera.WorldToScreenPoint(new Vector3(-8.1490879f,2.87161303f,-9.713717f)).z;
   coinCard.TargetPose(target,layout.boardCamera,depth,out _,out coinSpawnRotation,out _);
   summon=new NativeOpeningActor(library,library.summonPrefab);summon.Root.transform.SetPositionAndRotation(new Vector3(-5.152034f,7.417501f,-6.066995f),Quaternion.identity);summon.Root.transform.localScale=Vector3.one*1.1f;
   summon.Particles("GameObjectContainer/FX_Condensation",true);summonStarted=Time.time;reflowStarted=-1;outStarted=fadeStarted=false;surface.gameObject.SetActive(true);
  }
  void UpdateSummon()
  {
   if(coinCard==null)return;
   var target=match.handDisplay.handPanel.GetComponentsInChildren<CardView>().FirstOrDefault(v=>v.Card==coinInstance);
   // A missing hand view must not stop the clip clock or strand the opening.
   if(target!=null)coinCard.Hide(target);
   float age=Time.time-summonStarted;var outClip=library.Find("Secret_AbilityEchoOut");var fade=library.Find("Secret_AbilityEchoFade");
   float revealed=.5f+outClip.duration;float done=revealed+fade.duration;
   if(summon!=null)
   {
    if(age>=.5f&&!outStarted){summon.Play("Secret_AbilityEchoOut","GameObjectContainer/AbilityCard_Echo_Quad",summonStarted+.5f);outStarted=true;}
    if(age>=revealed&&!fadeStarted){summon.Play("Secret_AbilityEchoFade","GameObjectContainer/AbilityCard_Echo_Quad",summonStarted+revealed);fadeStarted=true;}
    summon.Sample(Time.time);
   }
   if(age>=done&&reflowStarted<0){reflowStarted=Time.time;summon?.Dispose();summon=null;coin?.Dispose();coin=null;}
   var position=new Vector3(-5.152034f,7.417501f,-6.066995f);var rotation=coinSpawnRotation;var scale=Vector3.one*1.1f;
   if(reflowStarted>=0)
   {
    float t=Mathf.Clamp01((Time.time-reflowStarted)/1f);
    if(target!=null)
    {
     float eased=NativeCardMotionMath.InOutPower(t,3);
     float depth=boardCamera.WorldToScreenPoint(new Vector3(-8.1490879f,2.87161303f,-9.713717f)).z;
     coinCard.TargetPose(target,layout.boardCamera,depth,out var end,out var endRotation,out var endScale);
     position=Vector3.LerpUnclamped(position,end,eased);rotation=NativeCardMotionMath.Euler(coinSpawnRotation.eulerAngles,endRotation.eulerAngles,eased);scale=Vector3.LerpUnclamped(scale,endScale,eased);
     coinCard.Pose(layout.boardCamera,position,rotation,scale,true);
    }
    if(t>=1){coinCard.Dispose();coinCard=null;coinInstance=null;}return;
   }
   coinCard.Pose(layout.boardCamera,position,rotation,scale,age>=revealed);
  }
  public void Cancel()
  {
   SetCoinBehindCards(false);
   if(finish!=null)StopCoroutine(finish);finish=null;IsFinishing=false;Deal?.Cancel();
   foreach(var v in dealt)v.Dispose();dealt.Clear();sourceCards=null;
   coinCard?.Dispose();coinCard=null;coinInstance=null;CardStage?.Dispose();CardStage=null;coin?.Dispose();coin=null;summon?.Dispose();summon=null;
   birthStarted=summonStarted=reflowStarted=-1;
   lightsStarted=-1;ReleaseShade();
   if(audio!=null){audio.Stop();Destroy(audio);audio=null;}if(surface!=null)surface.gameObject.SetActive(false);
  }
  void ReleaseShade()
  {
   if(ownedShade==null)return;
   if(ambientShade!=null){if(ambientShade.material==ownedShade)ambientShade.material=originalShade;ambientShade.gameObject.SetActive(false);}
   Destroy(ownedShade);ownedShade=null;originalShade=null;
  }
  void OnDisable()=>Cancel();
 }
}
