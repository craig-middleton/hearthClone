using System;
using System.Collections;
using System.Collections.Generic;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // Presentation observes resolved actions; it never applies damage or spends mana.
    public class BattleEffects : MonoBehaviour
    {
        public RectTransform overlay;
        public NativeSpellPresentation originalSpells;
        public NativeAttackPresentation originalAttacks;
        public NativeAttackImpacts originalAttackImpacts;
        public NativeDamageSplatPresentation originalDamageSplats;
        public Sprite fire, frost, arcane, impact, slash;
        public Material lightMaterial;
        public TMP_FontAsset font;
        public Material numberMaterial;
        public AudioClip fireSound,arcaneSound,frostSound,hitSound;
        public bool IsBusy {get;private set;}
        public event Action Completed;
        Board board;BoardDisplay oneBoard,twoBoard;FaceView oneFace,twoFace;
        readonly Queue<IEnumerator> queue=new Queue<IEnumerator>();
        readonly List<GameObject> temporary=new List<GameObject>();
        sealed class HiddenView
        {
            public CanvasGroup group;public float alpha;
            public NativeMinionPresentation native;public bool nativeVisible;
        }
        readonly List<HiddenView> hidden=new List<HiddenView>();
        Minion attacking;
        AudioSource audioSource;
        CardData coinCard;
        NativeOpeningLibrary coinAudio;
        public void Bind(Board model,BoardDisplay one,BoardDisplay two,FaceView a,FaceView b,
            CardData coin=null,NativeOpeningLibrary opening=null)
        {
            ResetEffects();board=model;oneBoard=one;twoBoard=two;oneFace=a;twoFace=b;
            coinCard=coin;coinAudio=opening;
        }
        public void ResetEffects()
        {
            StopAllCoroutines();queue.Clear();IsBusy=false;
            if(originalSpells!=null)originalSpells.ResetEffects();
            if(originalAttacks!=null)originalAttacks.ResetEffects();
            if(originalAttackImpacts!=null)originalAttackImpacts.ResetEffects();
            if(originalDamageSplats!=null)originalDamageSplats.ResetEffects();
            if(audioSource!=null)audioSource.Stop();
            attacking=null;RestoreHidden();
            foreach(var go in temporary)if(go!=null){go.SetActive(false);Destroy(go);}temporary.Clear();
        }
        Transform View(Target target)
        {
            if(target==null)return null;
            if(target.TargetPlayer!=null)return target.TargetPlayer==board.PlayerOne?oneFace.transform:twoFace.transform;
            var view=oneBoard.GetViewTransform(target.TargetMinion);
            if(view==null)view=twoBoard.GetViewTransform(target.TargetMinion);return view;
        }
        GameObject Ghost(Transform source)
        {
            if(source==null)return null;
            var copy=Instantiate(source.gameObject,overlay,true);copy.name="CombatSnapshot";
            var native=copy.GetComponent<NativeMinionPresentation>();
            if(native!=null)native.CaptureSnapshotFrom(source.GetComponent<NativeMinionPresentation>());
            foreach(var view in copy.GetComponentsInChildren<MinionView>())view.enabled=false;
            foreach(var button in copy.GetComponentsInChildren<Button>())button.enabled=false;
            foreach(var graphic in copy.GetComponentsInChildren<Graphic>())graphic.raycastTarget=false;
            foreach(var canvas in copy.GetComponentsInChildren<Canvas>())canvas.overrideSorting=false;
            var group=copy.GetComponent<CanvasGroup>();if(group==null)group=copy.AddComponent<CanvasGroup>();group.alpha=1;group.blocksRaycasts=false;
            temporary.Add(copy);return copy;
        }
        void Enqueue(IEnumerator routine){queue.Enqueue(routine);if(!IsBusy){IsBusy=true;StartCoroutine(Run());}}
        void HideAttacker()
        {
            var live=attacking!=null?View(new Target(attacking)):null;if(live==null)return;
            var group=live.GetComponent<CanvasGroup>();if(group==null)group=live.gameObject.AddComponent<CanvasGroup>();
            if(hidden.Exists(h=>h.group==group))return;
            var native=live.GetComponent<NativeMinionPresentation>();
            hidden.Add(new HiddenView{group=group,alpha=group.alpha,native=native,nativeVisible=native!=null&&native.IsPresentationVisible});
            group.alpha=0;native?.SetPresentationVisible(false);
        }
        void RestoreHidden()
        {
            foreach(var view in hidden)
            {
                if(view.group!=null)view.group.alpha=view.alpha;
                if(view.native!=null)view.native.SetPresentationVisible(view.nativeVisible);
            }
            hidden.Clear();
        }
        // Draw completion can rebuild the board during an accepted attack. Apply the
        // same visibility to its replacement view before the next rendered frame.
        void LateUpdate(){if(attacking!=null)HideAttacker();}
        IEnumerator Run()
        {yield return null;while(queue.Count>0)yield return queue.Dequeue();IsBusy=false;Completed?.Invoke();}
        void Remove(GameObject go){if(go==null)return;temporary.Remove(go);Destroy(go);}
        Image Image(string name,Sprite sprite,Vector3 position,float size,Color tint)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(overlay,false);
            var image=go.GetComponent<Image>();image.sprite=sprite;image.material=lightMaterial;image.color=tint;image.raycastTarget=false;
            image.rectTransform.sizeDelta=Vector2.one*size;image.rectTransform.position=position;temporary.Add(go);return image;
        }
        void Sound(AudioClip clip,float volume=.65f)
        {if(clip==null)return;if(audioSource==null)audioSource=gameObject.AddComponent<AudioSource>();audioSource.PlayOneShot(clip,volume);}

        // GAME_005 has its own start and sustained cues. Run the volume envelope
        // independently so neither the action queue nor input waits for the tail.
        IEnumerator CoinSustain(AudioClip clip)
        {
            var go=new GameObject("Coin cast sustain",typeof(AudioSource));
            go.transform.SetParent(transform,false);
            temporary.Add(go);
            var source=go.GetComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
            source.clip=clip;
            source.volume=0;
            source.Play();
            // ReuseFX_Holy_Untargeted_01 SoundVolume. The action ends at .7s
            // on the quadratic rise, then ActionFadeOut starts at full gain.
            const float hold=.7f;
            float start=Time.time;
            for(float age=0;age<hold+1f;age=Time.time-start)
            {
                source.volume=age<hold ? age*age : 1f-(age-hold);
                yield return null;
            }
            source.Stop();
            Remove(go);
        }
        Sprite SpriteFor(SpellSchool school)=>school==SpellSchool.Fire?fire:school==SpellSchool.Frost?frost:school==SpellSchool.Arcane?arcane:impact;
        Color Tint(SpellSchool school)=>school==SpellSchool.Nature?new Color(.35f,1,.4f):school==SpellSchool.None?new Color(1,.85f,.35f):Color.white;
        void React(Target target)
        {var live=View(target);if(live==null)return;var face=live.GetComponent<FaceView>();if(face!=null)face.PlayDamageReaction();else live.GetComponent<MinionView>()?.PlayDamageReaction();}
        Func<Matrix4x4?> CaptureActorPose(Target target,GameObject snapshot=null)
        {
            Matrix4x4? last=null;
            Matrix4x4? Pose()
            {
                var source=snapshot!=null?snapshot.transform:View(target);
                var native=source!=null?source.GetComponent<NativeMinionPresentation>():null;
                if(native!=null&&native.TryGetCardPivot(out _)&&native.actor!=null)
                    last=native.actor.localToWorldMatrix;
                return last;
            }
            Pose();return Pose;
        }
        bool ShowDamage(int amount,bool hero,Vector3 position,Func<Vector2> follow=null,Func<Matrix4x4?> actorPose=null)
            => amount>0&&originalDamageSplats!=null&&originalDamageSplats.TryShow(amount,hero,position,follow,actorPose);
        public void PlayAttack(Minion attacker,Target target)
        {
            var source=View(new Target(attacker));var destination=View(target);if(destination==null)return;
            var ghost=Ghost(source);var victim=target.TargetMinion!=null&&target.TargetMinion.IsDead?Ghost(destination):null;
            // AI decisions can mutate these models again before their queued animation
            // reaches contact. Presentation belongs to this accepted action's values.
            int damage=attacker.CurrentAttack;
            int retaliation=target.TargetMinion!=null?target.TargetMinion.CurrentAttack:0;
            Vector3? targetPivot=null;
            var targetNative=destination.GetComponent<NativeMinionPresentation>();
            if(targetNative!=null&&targetNative.TryGetCardPivot(out var pivot))targetPivot=pivot;
            Vector3? sourcePivot=null;
            var sourceNative=source!=null?source.GetComponent<NativeMinionPresentation>():null;
            if(sourceNative!=null&&sourceNative.TryGetCardPivot(out var sourcePoint))sourcePivot=sourcePoint;
            Vector3? impactTarget=targetPivot;
            if(!impactTarget.HasValue&&sourceNative!=null)impactTarget=sourceNative.AttackTargetPivot(destination.position);
            var targetPose=CaptureActorPose(target,victim);
            var attackerPose=CaptureActorPose(new Target(attacker),ghost);
            if(ghost!=null)ghost.SetActive(false);
            Vector3 from=source!=null?source.position:(board.GetOwnerOf(attacker)==board.PlayerOne?oneFace:twoFace).transform.position;
            Enqueue(Attack(attacker,target,ghost,victim,from,destination.position,targetPivot,damage,retaliation,
                sourcePivot,impactTarget,targetPose,attackerPose));
        }
        IEnumerator Attack(Minion attacker,Target target,GameObject ghost,GameObject victim,Vector3 from,Vector3 to,Vector3? targetPivot,int damage,int retaliation,
            Vector3? sourcePivot,Vector3? impactTarget,Func<Matrix4x4?> targetPose,Func<Matrix4x4?> attackerPose)
        {
            attacking=attacker;HideAttacker();
            if(ghost!=null)ghost.SetActive(true);
            void Contact()
            {
                bool nativeDamage=ShowDamage(damage,target.TargetPlayer!=null,to,actorPose:targetPose);
                bool nativeRetaliation=ShowDamage(retaliation,false,ghost!=null?ghost.transform.position:from,
                    ()=>ghost!=null?(Vector2)ghost.transform.position:(Vector2)from,attackerPose);
                // A configured source presenter deliberately omits the missing6–7
                // visual tier. Do not disguise that gap with the old generic burst.
                if(originalAttackImpacts!=null)
                {
                    if(sourcePivot.HasValue&&impactTarget.HasValue)
                        originalAttackImpacts.TryPlay(damage,sourcePivot.Value,impactTarget.Value);
                }
                else
                {
                    Sound(hitSound);
                    StartCoroutine(Burst(to,slash,new Color(1,.85f,.5f),nativeDamage?0:damage,.45f));
                    if(retaliation>0)StartCoroutine(Burst(from,impact,Color.white,nativeRetaliation?0:retaliation,.4f));
                }
                if(!nativeDamage)React(target);
                Remove(victim);
            }
            if(originalAttacks!=null&&originalAttacks.TryCreate(ghost,to,targetPivot,Contact,out var original))
            {
                yield return original;
                Remove(ghost);attacking=null;RestoreHidden();yield break;
            }
            float t=0;Vector3 hit=Vector3.Lerp(from,to,.82f);
            while(t<.19f){t+=Time.deltaTime;if(ghost!=null)ghost.transform.position=Vector3.Lerp(from,hit,Mathf.SmoothStep(0,1,t/.19f));yield return null;}
            Contact();t=0;
            while(t<.22f){t+=Time.deltaTime;if(ghost!=null)ghost.transform.position=Vector3.Lerp(hit,from,Mathf.SmoothStep(0,1,t/.22f));yield return null;}
            Remove(ghost);attacking=null;RestoreHidden();yield return new WaitForSeconds(.22f);
        }
        public void PlaySpell(CardData card,Player caster,Target target)
        {
            // These effects publish their own presentation data. Self resolution
            // must not also launch a generic projectile at the caster.
            if (card.cardType != CardType.Spell ||
                card.onPlayEffect is IAreaDamageEffect or DrawCardsEffect or RandomMissileEffect) return;
            var destination=View(target);
            int damage=CardDamage.GetAmount(card.onPlayEffect,caster);
            if(originalSpells!=null&&destination!=null)
            {
                Vector3 last=destination.position;GameObject victim=null;
                Func<Matrix4x4?> pose=null;
                if(originalSpells.TryCreate(card,(caster==board.PlayerOne?oneFace:twoFace).transform.position,
                    ()=>{var live=View(target);if(live!=null)last=live.position;return last;},
                    ()=>{if(!ShowDamage(damage,target.TargetPlayer!=null,last,actorPose:pose))React(target);Remove(victim);},out var original))
                {
                    if(target.TargetMinion!=null&&target.TargetMinion.IsDead)victim=Ghost(destination);
                    pose=CaptureActorPose(target,victim);
                    Enqueue(original);return;
                }
            }
            if(card.visualShape==SpellVisualShape.BoardSweep)
            {
                var enemy=board.GetOpponent(caster);var targets=new List<Target>();foreach(var minion in enemy.BoardMinions)if(!minion.IsDead)targets.Add(new Target(minion));
                Enqueue(Sweep(targets,card.spellSchool));return;
            }
            // The saved Mage Pupil spell shares the mana effect with the Coin.
            // Only the granted card itself owns this sound.
            PlayProjectile((caster==board.PlayerOne?oneFace:twoFace).transform.position,target,card.spellSchool,damage,
                coinCast:card==coinCard && coinAudio!=null && coinAudio.coinCastStart!=null);
        }
        public void PlayMissiles(Player caster, SpellSchool school, IReadOnlyList<MissileHit> hits)
        {
            var source = (caster == board.PlayerOne ? oneFace : twoFace).transform.position;
            // Capture positions before cleanup. Only the killing hit owns a
            // snapshot, even if earlier hits struck the same now-dead minion.
            foreach (var hit in hits)
            {
                var target = hit.Hero != null ? new Target(hit.Hero) : new Target(hit.Minion);
                PlayProjectile(source, target, school, hit.Damage, hit.Lethal);
            }
        }

        public void PlayPower(Player caster,HeroPowerKind kind,Target target,Transform button)
        {
            if(kind==HeroPowerKind.ArmorUp)Enqueue(Burst((caster==board.PlayerOne?oneFace:twoFace).transform.position,arcane,new Color(.65f,.8f,1),0,.7f));
            else PlayProjectile(button.position,target,SpellSchool.Fire,1);
        }
        void PlayProjectile(Vector3 source, Target target, SpellSchool school, int damage, bool? lethal = null, bool coinCast=false)
        {
            var view=View(target);if(view==null)return;
            var victim = target.TargetMinion != null && (lethal ?? target.TargetMinion.IsDead) ? Ghost(view) : null;
            Enqueue(Projectile(source,target,view.position,school,damage,victim,CaptureActorPose(target,victim),coinCast));
        }
        IEnumerator Projectile(Vector3 source,Target target,Vector3 destination,SpellSchool school,int damage,GameObject victim,Func<Matrix4x4?> actorPose,bool coinCast)
        {
            if(coinCast)
            {
                Sound(coinAudio.coinCastStart,1f);
                if(coinAudio.coinCastLoop!=null)StartCoroutine(CoinSustain(coinAudio.coinCastLoop));
            }
            var projectile=Image("NativeSpellProjectile",SpriteFor(school),source,95,Tint(school));
            float t=0;while(t<.38f)
            {
                t+=Time.deltaTime;float p=Mathf.Clamp01(t/.38f);
                var live=View(target);if(live!=null)destination=live.position;
                projectile.rectTransform.position=Vector3.Lerp(source,destination,p)+Vector3.up*(Mathf.Sin(p*Mathf.PI)*45);
                projectile.rectTransform.localRotation=Quaternion.Euler(0,0,p*140);yield return null;
            }
            Remove(projectile.gameObject);
            bool nativeDamage=ShowDamage(damage,target.TargetPlayer!=null,destination,actorPose:actorPose);
            Remove(victim);if(damage>0&&!nativeDamage)React(target);
            if(!coinCast)Sound(school==SpellSchool.Fire?fireSound:school==SpellSchool.Frost?frostSound:arcaneSound);
            yield return Burst(destination,SpriteFor(school),Tint(school),nativeDamage?0:damage,.65f);
        }
        IEnumerator Sweep(List<Target> targets,SpellSchool school)
        {foreach(var target in targets){var view=View(target);if(view!=null)StartCoroutine(Burst(view.position,SpriteFor(school),Tint(school),0,.8f));yield return new WaitForSeconds(.08f);}yield return new WaitForSeconds(.8f);}
        IEnumerator Burst(Vector3 position,Sprite sprite,Color tint,int amount,float duration)
        {
            var image=Image("NativeImpact",sprite,position,155,tint);TMP_Text number=null;
            if(amount>0)
            {
                var go=new GameObject("ImpactDamage",typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));go.transform.SetParent(overlay,false);temporary.Add(go);
                number=go.GetComponent<TMP_Text>();number.font=font;number.fontSharedMaterial=numberMaterial;number.text="-"+amount;number.fontSize=43;number.alignment=TextAlignmentOptions.Center;number.raycastTarget=false;
                number.rectTransform.sizeDelta=new Vector2(130,65);number.rectTransform.position=position;
            }
            float t=0;while(t<duration)
            {
                t+=Time.deltaTime;float p=Mathf.Clamp01(t/duration);image.rectTransform.localScale=Vector3.one*Mathf.Lerp(.45f,1.35f,p);
                image.color=new Color(tint.r,tint.g,tint.b,Mathf.Sin(Mathf.PI*p));
                if(number!=null){number.rectTransform.position=position+Vector3.up*p*30;number.color=new Color(1,1,1,1-p*p);}yield return null;
            }
            Remove(image.gameObject);if(number!=null)Remove(number.gameObject);
        }
        void OnDestroy(){ResetEffects();}
    }
}
