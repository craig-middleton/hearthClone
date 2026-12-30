using System;
using UnityEngine;
namespace HearthstoneClone.UI
{
 // Explicit channels are extracted by our editor tool. Mixed original clips never
 // execute, invoke events, or load the original client behaviours.
 public sealed class NativeOpeningLibrary : ScriptableObject
 {
  [Serializable] public sealed class Scalar { public string path,property; public int classId; public AnimationCurve curve; }
  [Serializable] public sealed class Clip
  {
   public string name; public float duration;
   public NativeTurnTimerLibrary.Track[] transforms; public Scalar[] scalars;
  }
  public GameObject coinPrefab,summonPrefab;
  public Clip[] clips;
  public AudioClip coinBirth,coinFlip;
  public AudioClip coinCastStart,coinCastLoop;
  public Clip Find(string name)=>Array.Find(clips,c=>c.name==name);
 }
}
