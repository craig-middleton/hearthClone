using System.Collections.Generic;
using UnityEngine;
namespace HearthstoneClone.UI
{
 public sealed class NativeMulliganBannerEffects : MonoBehaviour
 {
  public Camera boardCamera;public GameObject actor;public Transform glow;
  public Transform body;public Mesh bodyMesh;public Material depthMaterial;
  public Mesh glowMesh;public Material glowMaterial;public NativeMulliganConfirmSurface surface;
  NativeMulliganParticleSet particles;readonly List<NativeMulliganParticleSet.Draw> draws=new List<NativeMulliganParticleSet.Draw>();
  public int ParticleCount=>particles!=null?particles.ParticleCount:0;
  void OnEnable(){if(actor==null)return;actor.SetActive(true);particles=new NativeMulliganParticleSet(actor);particles.Play();}
  void LateUpdate()
  {
   if(particles==null||surface==null)return;draws.Clear();draws.Add(new NativeMulliganParticleSet.Draw{mesh=bodyMesh,pose=body.localToWorldMatrix,material=depthMaterial});draws.Add(new NativeMulliganParticleSet.Draw{mesh=glowMesh,pose=glow.localToWorldMatrix,material=glowMaterial});particles.Append(boardCamera,draws);surface.RenderDraws(boardCamera,draws);
  }
  void OnDisable(){particles?.Dispose();particles=null;if(actor!=null)actor.SetActive(false);}
 }
}
