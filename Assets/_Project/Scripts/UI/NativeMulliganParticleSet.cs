using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace HearthstoneClone.UI
{
 // Native particle modules simulate normally; only their renderer is adapted to
 // the existing overlay composition. No source scripts or replacement emitters.
 public sealed class NativeMulliganParticleSet : IDisposable
 {
  public sealed class Draw
  {
   public Mesh mesh;public Matrix4x4 pose;public Material material;public MaterialPropertyBlock properties;public int pass,submesh;
  }
  readonly ParticleSystem[] systems;
  readonly ParticleSystemRenderer[] renderers;
  readonly Mesh[] meshes;
  public int ParticleCount{get{int n=0;foreach(var p in systems)if(p!=null)n+=p.particleCount;return n;}}
  public NativeMulliganParticleSet(GameObject root)
  {
   systems=root.GetComponentsInChildren<ParticleSystem>(true);renderers=new ParticleSystemRenderer[systems.Length];meshes=new Mesh[systems.Length];
   for(int i=0;i<systems.Length;i++)
   {
    systems[i].Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
    var main=systems[i].main;main.playOnAwake=false;main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
    renderers[i]=systems[i].GetComponent<ParticleSystemRenderer>();renderers[i].enabled=false;
    meshes[i]=new Mesh{name="Owned original mulligan particle mesh",hideFlags=HideFlags.HideAndDontSave};
   }
  }
  public void Play(){foreach(var p in systems)if(p.gameObject.activeInHierarchy)p.Play(false);}
  public void Stop(){foreach(var p in systems)if(p!=null)p.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);}
  public void Append(Camera camera,List<Draw> list)
  {
   var pending=new List<Draw>();
   for(int i=0;i<systems.Length;i++)
   {
    meshes[i].Clear();if(!systems[i].gameObject.activeInHierarchy||systems[i].particleCount==0)continue;
    renderers[i].BakeMesh(meshes[i],camera,ParticleSystemBakeMeshOptions.BakeRotationAndScale|ParticleSystemBakeMeshOptions.BakePosition);
    if(meshes[i].vertexCount>0)pending.Add(new Draw{mesh=meshes[i],pose=Matrix4x4.identity,material=renderers[i].sharedMaterial});
   }
   pending.Sort((a,b)=>camera.WorldToScreenPoint(b.pose.MultiplyPoint3x4(b.mesh.bounds.center)).z.CompareTo(camera.WorldToScreenPoint(a.pose.MultiplyPoint3x4(a.mesh.bounds.center)).z));list.AddRange(pending);
  }
  public void Dispose(){Stop();foreach(var m in meshes)if(m!=null){if(Application.isPlaying)UnityEngine.Object.Destroy(m);else UnityEngine.Object.DestroyImmediate(m);}}
 }
}
