using System;
using System.Collections;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Original Card container travel/layout return plus its child Actor pose clips.
    public sealed class NativeAttackPresentation : MonoBehaviour
    {
        public NativeAttackLibrary library;
        public int PlayedCount { get; private set; }
        public int ImpactCount { get; private set; }
        public string Phase { get; private set; }
        public float PhaseAge { get; private set; }
        public Vector3 SourcePivot { get; private set; }
        public Vector3 ContactPivot { get; private set; }
        AudioSource launch;

        public bool TryCreate(GameObject ghost,Vector3 destination,Vector3? targetPivot,Action onImpact,out IEnumerator routine)
        {
            var native=ghost!=null?ghost.GetComponent<NativeMinionPresentation>():null;
            if(library==null||native==null||native.stage==null){routine=null;return false;}
            routine=Play(native,destination,targetPivot,onImpact);return true;
        }
        IEnumerator Play(NativeMinionPresentation native,Vector3 destination,Vector3? targetPivot,Action onImpact)
        {
            PlayedCount++;native.BeginSourceAttack();SourcePivot=native.stage.position;
            Vector3 target=targetPivot??native.AttackTargetPivot(destination);
            Phase="Birth";PhaseAge=0;
            while(PhaseAge<library.birthDuration)
            {
                native.ApplySourceAttack(SourcePivot,library.ready,PhaseAge);
                yield return null;PhaseAge+=Time.deltaTime;
            }
            native.ApplySourceAttack(SourcePivot,library.ready,library.birthDuration);
            ContactPivot=target+NativeAttackLibrary.ContactOffset(native.AttackMeshBounds,SourcePivot,target,library.sourceImpactOffset);
            if(launch==null){launch=gameObject.AddComponent<AudioSource>();launch.playOnAwake=false;launch.spatialBlend=0;}
            if(library.launch!=null)launch.PlayOneShot(library.launch,1);
            Phase="Travel";PhaseAge=0;
            while(PhaseAge<library.travelDuration)
            {
                native.ApplySourceAttack(Vector3.Lerp(SourcePivot,ContactPivot,PhaseAge/library.travelDuration),library.ready,library.birthDuration);
                yield return null;PhaseAge+=Time.deltaTime;
            }
            native.ApplySourceAttack(ContactPivot,library.ready,library.birthDuration);
            ImpactCount++;onImpact();
            // Source ZonePlay.UpdateLayout starts at contact: default 1s/outExpo.
            // Keep this queue item owned until its return finishes, even though the
            // source spell's finish event occurs sooner (.51666665s after contact).
            Phase="Return";PhaseAge=0;
            while(PhaseAge<library.returnDuration)
            {
                float progress=NativeCardMotionMath.OutExpo(PhaseAge/library.returnDuration);
                native.ApplySourceAttack(Vector3.LerpUnclamped(ContactPivot,SourcePivot,progress),library.finish,PhaseAge);
                yield return null;PhaseAge+=Time.deltaTime;
            }
            native.ApplySourceAttack(SourcePivot,library.finish,library.returnDuration);
            Phase=null;PhaseAge=0;
        }
        public void ResetEffects()
        {
            if(launch!=null)launch.Stop();
            Phase=null;PhaseAge=0;PlayedCount=ImpactCount=0;
        }
        void OnDisable()=>ResetEffects();
    }
}
