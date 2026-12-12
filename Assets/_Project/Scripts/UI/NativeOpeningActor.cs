using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace HearthstoneClone.UI
{
 // One owned sanitized actor. Source transforms and material channels are sampled
 // explicitly; native ParticleSystems retain their authored modules.
 public sealed class NativeOpeningActor : IDisposable
 {
  public GameObject Root {get;private set;}
  public int ParticleCount=>particles.ParticleCount;
  readonly NativeMulliganParticleSet particles;
  readonly Dictionary<Renderer,bool> visible=new Dictionary<Renderer,bool>();
  readonly List<Material> owned=new List<Material>();
  readonly List<Playback> playing=new List<Playback>();
  readonly NativeOpeningLibrary library;
  sealed class Playback {public NativeOpeningLibrary.Clip clip;public Transform root;public float started;}
  public NativeOpeningActor(NativeOpeningLibrary library,GameObject prefab)
  {
   this.library=library;Root=UnityEngine.Object.Instantiate(prefab);Root.name="Owned original opening actor";
   foreach(var r in Root.GetComponentsInChildren<Renderer>(true))
   {
    visible[r]=r.name!="GlowPlane_mesh";
    r.sharedMaterials=r.sharedMaterials.Select(m=>{if(m==null)return null;var copy=new Material(m){hideFlags=HideFlags.HideAndDontSave};owned.Add(copy);return copy;}).ToArray();r.enabled=false;
   }
   particles=new NativeMulliganParticleSet(Root);
  }
  public void Play(string name,string path,float now)
  {
   var root=string.IsNullOrEmpty(path)?Root.transform:Root.transform.Find(path);var clip=library.Find(name);
   if(root==null||clip==null)throw new InvalidOperationException("Missing proven opening clip: "+name+" at "+path);
   playing.RemoveAll(p=>p.root==root);var play=new Playback{root=root,clip=clip,started=now};playing.Add(play);Sample(play,0);
  }
  public void SetVisible(string path,bool value)
  {var t=Root.transform.Find(path);if(t!=null)foreach(var r in t.GetComponentsInChildren<Renderer>(true))visible[r]=value;}
  public void Particles(string path,bool play)
  {var p=Root.transform.Find(path)?.GetComponent<ParticleSystem>();if(p==null)return;if(play)p.Play(false);else p.Stop(false,ParticleSystemStopBehavior.StopEmitting);}
  public void Sample(float now)
  {
   foreach(var p in playing)Sample(p,Mathf.Min(now-p.started,p.clip.duration));
   // Original Spinner: desktop X0, world Y-30 degrees per scaled second.
   var spin=Root.transform.Find("FX_SparksSuckin_new");if(spin!=null)spin.Rotate(Vector3.up,-30*Time.deltaTime,Space.World);
  }
  void Sample(Playback p,float age)
  {
   NativeTurnTimerLibrary.Apply(p.clip.transforms,p.root,age);
   foreach(var c in p.clip.scalars)
   {
    var t=string.IsNullOrEmpty(c.path)?p.root:p.root.Find(c.path);if(t==null)continue;
    float value=c.curve.Evaluate(age);
    if(c.classId==1&&c.property=="m_IsActive")
    {
     bool active=value>.5f;bool before=t.gameObject.activeSelf;t.gameObject.SetActive(active);
     if(active&&!before)foreach(var ps in t.GetComponentsInChildren<ParticleSystem>())ps.Play(false);
     continue;
    }
    var renderer=t.GetComponent<Renderer>();if(renderer==null)continue;
    if(c.property=="m_Enabled"){visible[renderer]=value>.5f;continue;}
    if(c.classId!=21)continue;
    string property=c.property;int index=0;
    if(property.StartsWith("[")){int close=property.IndexOf(']');index=int.Parse(property.Substring(1,close-1));property=property.Substring(close+2);}
    if(index>=renderer.sharedMaterials.Length)continue;var material=renderer.sharedMaterials[index];if(material==null)continue;
    int dot=property.LastIndexOf('.');
    if(dot>=0)
    {
     string key=property.Substring(0,dot);int channel="rgba".IndexOf(property[dot+1]);if(channel<0||!material.HasProperty(key))continue;
     var color=material.GetColor(key);color[channel]=value;material.SetColor(key,color);
    }
    else if(material.HasProperty(property))material.SetFloat(property,value);
   }
  }
  public void Append(Camera camera,List<NativeMulliganParticleSet.Draw> list)
  {
   foreach(var m in owned){m.SetFloat("_SequenceTime",Time.time/20);m.SetVector("_SourceCameraPosition",camera.transform.position);}
   foreach(var r in Root.GetComponentsInChildren<MeshRenderer>(true))
   {
    if(!r.gameObject.activeInHierarchy||!visible[r])continue;var mesh=r.GetComponent<MeshFilter>()?.sharedMesh;if(mesh==null)continue;
    for(int i=0;i<Mathf.Min(mesh.subMeshCount,r.sharedMaterials.Length);i++)if(r.sharedMaterials[i]!=null)list.Add(new NativeMulliganParticleSet.Draw{mesh=mesh,pose=r.transform.localToWorldMatrix,material=r.sharedMaterials[i],submesh=i});
   }
   particles.Append(camera,list);
  }
  public void Dispose()
  {
   particles.Dispose();foreach(var m in owned)if(m!=null)UnityEngine.Object.Destroy(m);
   playing.Clear();if(Root!=null){Root.SetActive(false);UnityEngine.Object.Destroy(Root);Root=null;}
  }
 }
}
