using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace HearthstoneClone.UI
{
    // Original ordinary NormalButton actor; overlay Button retains game input.
    // Original source runtime pose, mesh depth, text/hover anchors are preserved.
    public sealed class NativeMulliganConfirmPresentation : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public Button input;
        public Camera boardCamera;
        public Transform actor,buttonBody,mouseOverBone;
        public Renderer body;
        public Transform glow;
        public NativeMulliganConfirmSurface paint;
        public NativeDamageSplatGraphic caption;
        public Transform textAnchor;
        public GameObject particlePrefab;
        public Transform echo;
        public Mesh echoMesh;
        public AnimationCurve echoAlpha,echoEnabled;
        public bool sourceEffects=true;
        public float BirthAge=>birthAge;
        public int ParticleCount=>particles!=null?particles.ParticleCount:0;
        float birthAge;int birthFrame;bool particlesStarted;
        GameObject particleRoot;NativeMulliganParticleSet particles;
        readonly List<NativeMulliganParticleSet.Draw> draws=new List<NativeMulliganParticleSet.Draw>();
        MaterialPropertyBlock bodyProperties,echoProperties;
        Vector3 restingBody;
        bool hovered;
        void Awake(){if(buttonBody!=null)restingBody=buttonBody.localPosition;}
        void OnEnable()
        {
            birthAge=0;birthFrame=Time.frameCount;particlesStarted=false;
            bodyProperties=new MaterialPropertyBlock();echoProperties=new MaterialPropertyBlock();
            if(Application.isPlaying&&particlePrefab!=null&&buttonBody!=null)
            {particleRoot=Instantiate(particlePrefab,buttonBody.Find("GameObjectContainer"),false);particleRoot.name="Owned original Confirm particles";particles=new NativeMulliganParticleSet(particleRoot);}
        }
        void OnDisable()
        {
            hovered=false;particles?.Dispose();particles=null;
            if(particleRoot!=null){particleRoot.SetActive(false);Destroy(particleRoot);particleRoot=null;}
            if(actor!=null)actor.gameObject.SetActive(false);
        }
        public void OnPointerEnter(PointerEventData e){if(input!=null&&input.IsInteractable())hovered=true;}
        public void OnPointerExit(PointerEventData e){hovered=false;}
        void LateUpdate()
        {
            if(actor==null||input==null||boardCamera==null)return;
            actor.gameObject.SetActive(input.gameObject.activeInHierarchy);
            if(!actor.gameObject.activeSelf)return;
            // NormalButton.OnOver copies world position only; OnOut restores localpos.
            if(hovered&&input.IsInteractable())buttonBody.position=mouseOverBone.position;
            else buttonBody.localPosition=restingBody;
            // Project the original collider rather than keeping the legacy170x85 rect.
            Vector3 center=new Vector3(0,0,0);var min=new Vector2(float.MaxValue,float.MaxValue);var max=new Vector2(float.MinValue,float.MinValue);
            for(int i=0;i<8;i++)
            {
                var corner=new Vector3((i&1)==0?-.95f:.95f,(i&2)==0?-.45f:.45f,(i&4)==0?-.14f:.14f);
                var p=(Vector2)boardCamera.WorldToScreenPoint(actor.TransformPoint(center+corner));
                min=Vector2.Min(min,p);max=Vector2.Max(max,p);
            }
            var rect=(RectTransform)input.transform;var canvas=input.GetComponentInParent<Canvas>().rootCanvas;
            rect.position=(min+max)*.5f;rect.sizeDelta=(max-min)/canvas.scaleFactor;
            // Existing heroes/shade are overlay UI. Project the full source mesh
            // and glyph geometry into that same composition, retaining 3D pose.
            if(!sourceEffects){paint.Render(boardCamera,body.transform,glow);caption.Project(boardCamera,textAnchor.localToWorldMatrix,1,true);return;}
            if(Time.frameCount>birthFrame)birthAge+=Time.deltaTime;
            if(birthAge>=.2f&&!particlesStarted){particles?.Play();particlesStarted=true;}
            draws.Clear();
            bodyProperties.Clear();bodyProperties.SetTexture("_MainTex",paint.paint);bodyProperties.SetVector("_BodyTextureST",paint.bodyTextureST);bodyProperties.SetColor("_TintColor",paint.glowTint);
            if(birthAge>=.2f)
            {
                draws.Add(new NativeMulliganParticleSet.Draw{mesh=paint.bodyMesh,pose=body.transform.localToWorldMatrix,material=paint.sourceMaterial,properties=bodyProperties});
                draws.Add(new NativeMulliganParticleSet.Draw{mesh=paint.glowMesh,pose=glow.localToWorldMatrix,material=paint.sourceMaterial,properties=bodyProperties,pass=1});
            }
            if(echo!=null&&echoMesh!=null&&echoEnabled!=null&&echoEnabled.Evaluate(birthAge*1.5f)>.5f)
            {
                echoProperties.Clear();echoProperties.SetTexture("_MainTex",paint.paint);
                echoProperties.SetColor("_TintColor",new Color(.16761245f,.3155933f,.6784314f,echoAlpha.Evaluate(birthAge*1.5f)));
                draws.Add(new NativeMulliganParticleSet.Draw{mesh=echoMesh,pose=echo.localToWorldMatrix,material=paint.sourceMaterial,properties=echoProperties,pass=1});
            }
            particles?.Append(boardCamera,draws);paint.RenderDraws(boardCamera,draws);
            caption.Project(boardCamera,textAnchor.localToWorldMatrix,Mathf.Clamp01((birthAge-.2f)/.4f),true);
        }
    }
}
