using System;
using System.Collections.Generic;
using HearthstoneClone.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    public sealed class NativeMenuPresentation : MonoBehaviour
    {
        [Serializable] public sealed class Channel { public string property; public AnimationCurve curve; }
        [Serializable] public sealed class Slot
        {
            public Renderer source;
            public Vector3[] sourcePoints;
            public RectTransform hitbox;
            public TMP_Text label;
            public Transform labelSource;
            public Vector2 labelSourceSize;
        }
        public GameObject menuRoot;
        public Camera menuCamera,gameplayCamera;
        public AnimationClip originalCameraClip;
        public Channel[] cameraChannels;
        public Slot[] slots;
        Slot diskSlot;
        // The idle captions stay inert. Only the chooser uses these faces as buttons.
        HeroSelectionMenu heroes;
        internal void SetHeroLabels(HeroKind one, HeroKind two, bool manual) => heroes.SetHeroes(one, two, manual);
        readonly List<(Transform anchor,Vector2 size,TMP_Text label)> modeLabels=new();
        readonly List<(Transform anchor,TMP_Text label)> trayLabels=new();
        public RectTransform deckLabel;
        bool showDeckWarning;

        internal void SetDeckWarning(bool visible)
        {
            showDeckWarning = visible;
            if (deckLabel == null) return;
            if (visible)
            {
                deckLabel.anchorMin = deckLabel.anchorMax = new Vector2(.5f, 0);
                deckLabel.anchoredPosition = new Vector2(0, 32);
            }
            deckLabel.gameObject.SetActive(visible && InputReady);
        }

        public Transform drawer;
        public Vector3 drawerOpenPosition;
        public float sourceFieldOfView=20.7f;
        public Vector3 restingCameraPosition=new Vector3(0,31.171715f,-.9112549f);
        public Quaternion restingCameraRotation=new Quaternion(.7071068f,0,0,.7071068f);
        public NativeMenuLibrary library;
        public enum Phase { Startup, Hub, Loading, DestinationReady, Opening, Returning }
        public Phase CurrentPhase {get;private set;}
        bool introPlayed,runningIntro,transitionPlaying;
        float minimumDuration;
        float introTime,transitionTime;
        Action completed;
        AudioSource audioSource;
        readonly List<Move> moves=new List<Move>();
        readonly List<SurfaceOverride> boxOverrides=new List<SurfaceOverride>();
        readonly List<SurfaceOverride> introOverrides=new List<SurfaceOverride>();
        MaterialPropertyBlock properties;
        sealed class SurfaceOverride
        {
            public Renderer renderer;
            public Material[] materials;
            public bool enabled;
            public MaterialPropertyBlock block;
        }

        GameObject diskRecess;

        // The closed box and hub share the same paint and rotating disk. Only
        // the intro's light effects and drawer visibility end at the handoff.
        GameObject startupDrawer;
        void BindBox(bool intro)
        {
            RestoreBox();
            if(intro)
            {
                var closed=At(library.rig.drawer).gameObject;
                if(closed.activeSelf){startupDrawer=closed;closed.SetActive(false);}
            }
            var haze=At(library.rig.haze);
            var fill=At("RootObject/Light_pointFill1");
            var key=At("RootObject/Light_Spot");
            foreach(var surface in library.startupSurfaces??Array.Empty<NativeMenuLibrary.StartupSurface>())
            {
                var target=At(surface.path);
                var renderer=target!=null?target.GetComponent<Renderer>():null;
                if(renderer==null||surface.material==null)continue;
                bool introOnly=target==haze||renderer is ParticleSystemRenderer;
                if(introOnly&&!intro)continue;
                var overrides=introOnly?introOverrides:boxOverrides;
                var materials=renderer.sharedMaterials;
                if(surface.slot<0||surface.slot>=materials.Length)continue;
                if(!overrides.Exists(x=>x.renderer==renderer))
                {
                    var original=new MaterialPropertyBlock();
                    renderer.GetPropertyBlock(original);
                    overrides.Add(new SurfaceOverride{renderer=renderer,materials=renderer.sharedMaterials,
                        enabled=renderer.enabled,block=original});
                }
                materials[surface.slot]=surface.material;
                renderer.sharedMaterials=materials;
                renderer.enabled=true;
                if(surface.material.HasProperty("_Fill")&&fill!=null&&key!=null)
                {
                    var block=new MaterialPropertyBlock();
                    renderer.GetPropertyBlock(block);
                    block.SetVector("_FillPosition",fill.position);
                    block.SetVector("_KeyPosition",key.position);
                    renderer.SetPropertyBlock(block);
                }
            }
        }
        void ShowDiskRecess()
        {
            // A real scene sits under the doors on collection return. Only
            // cover the empty aperture for a disk flip with both doors shut.
            var r=library.rig;
            if(library.diskRecess==null||At(r.leftDoor).localRotation!=Quaternion.identity||
                At(r.rightDoor).localRotation!=Quaternion.identity)return;
            if(diskRecess==null)
            {
                var table=At(r.rootObject+"/TableTop").GetComponent<MeshRenderer>();
                diskRecess=new GameObject(library.diskRecess.name){layer=table.gameObject.layer};
                diskRecess.transform.SetParent(table.transform,false);
                diskRecess.AddComponent<MeshFilter>().sharedMesh=library.diskRecess;
                var renderer=diskRecess.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=table.sharedMaterial;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                var block=new MaterialPropertyBlock();
                table.GetPropertyBlock(block);
                renderer.SetPropertyBlock(block);
            }
            diskRecess.SetActive(true);
        }
        void HideDiskRecess()
        {
            if(diskRecess!=null)diskRecess.SetActive(false);
        }
        static void RestoreSurfaces(List<SurfaceOverride> overrides)
        {
            foreach(var saved in overrides)
            {
                if(saved.renderer==null)continue;
                saved.renderer.sharedMaterials=saved.materials;
                saved.renderer.enabled=saved.enabled;
                saved.renderer.SetPropertyBlock(saved.block.isEmpty?null:saved.block);
            }
            overrides.Clear();
        }
        void RestoreBox()
        {
            RestoreSurfaces(introOverrides);
            ShowDrawer();
            RestoreSurfaces(boxOverrides);
            HideDiskRecess();
            if(diskRecess!=null)Destroy(diskRecess);
            diskRecess=null;
        }
        void ShowDrawer()
        {
            if(startupDrawer!=null)startupDrawer.SetActive(true);
            startupDrawer=null;
        }
        sealed class Move
        {
            public Transform target;
            public Vector3 from,to;
            public Quaternion rotation;
            public bool angular;
            public NativeMenuLibrary.Transition timing;
        }
        // SplashScreen.Job_AnimateStartupSequence waits two seconds after the logo job.
        // Job_FadeOutSplashscreen fades the whole splash with iTween ease 21.
        const float TitleFade=.5f,TavernHold=2f,TavernFade=.5f;
        RawImage title,blue,cyan,upper,lower;
        float TavernFadeStart=>TavernHold+(title!=null?TitleFade:0);
        RawImage tavern;
        public bool TavernVisible=>tavern!=null;
        public float TavernTime {get;private set;}

        void ShowTavern()
        {
            var canvas=new GameObject("Tavern splash",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=short.MaxValue;
            tavern=new GameObject("Tavern doors",typeof(RawImage)).GetComponent<RawImage>();
            var rect=tavern.rectTransform;
            rect.SetParent(canvas.transform,false);
            rect.anchorMin=Vector2.zero;
            rect.anchorMax=Vector2.one;
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            tavern.texture=library.tavernDoors;
            tavern.raycastTarget=false;
            var layers=library.tavernLayers;
            if(layers!=null&&library.tavernTitle!=null&&library.tavernSpirals!=null&&library.tavernLight!=null)
            {
                upper=Layer("Upper light",layers.upper,library.tavernLight);
                lower=Layer("Lower light",layers.lower,library.tavernLight);
                blue=Layer("Glow1",layers.blue,library.tavernSpirals);
                cyan=Layer("Glow2",layers.cyan,library.tavernSpirals);
                title=Layer("English title",layers.title,null);
            }
            TavernTime=0;
            FrameTavern();
            SampleTavern();
        }
        RawImage Layer(string label,NativeMenuLibrary.TavernQuad quad,Material material)
        {
            var image=new GameObject(label,typeof(RawImage)).GetComponent<RawImage>();
            image.rectTransform.SetParent(tavern.transform,false);
            image.raycastTarget=false;
            image.texture=material!=null?material.mainTexture:library.tavernTitle;
            image.material=material;
            var uv=quad.uv;
            image.uvRect=new Rect(uv.x,uv.y,uv.z,uv.w);
            return image;
        }
        static void PlaceLayer(RawImage image,Vector4 frame,float height)
        {
            image.rectTransform.anchoredPosition=new Vector2(frame.x,frame.y)*height;
            image.rectTransform.sizeDelta=new Vector2(frame.z,frame.w)*height;
        }
        void FrameTavern()
        {
            // Top 1024 x 576 of LoadingScreen. Exclude the queue signs below it.
            float aspect=Screen.width/(float)Mathf.Max(1,Screen.height);
            float width=Mathf.Min(1,aspect*9/16);
            float height=Mathf.Min(9f/16,width/Mathf.Max(.001f,aspect));
            tavern.uvRect=new Rect((1-width)*.5f,1-(9f/16+height)*.5f,width,height);
            if(title==null)return;
            // The lights share the door crop. The title uses the independent PegUI camera.
            float doorHeight=Screen.height*(9f/16)/height;
            var layers=library.tavernLayers;
            PlaceLayer(upper,layers.upper.frame,doorHeight);
            PlaceLayer(lower,layers.lower.frame,doorHeight);
            PlaceLayer(blue,layers.blue.frame,doorHeight);
            PlaceLayer(cyan,layers.cyan.frame,doorHeight);
            PlaceLayer(title,layers.title.frame,Screen.height);
        }
        static Color Tint(float alpha)=>new Color(1,1,1,alpha);
        void SampleTavern()
        {
            float fade=1-Mathf.Clamp01((TavernTime-TavernFadeStart)/TavernFade);
            tavern.color=Tint(fade);
            if(title==null)return;
            // LogoAnimation.Job_FadeLogoIn uses iTween easeInCubic. Both exits are linear.
            float t=Mathf.Clamp01(TavernTime/TitleFade);
            title.color=Tint(t*t*t*fade);
            upper.color=lower.color=Tint(fade);
            // SplashScreen.FadeGlowInOut drives _TintColor.a from 0 to .4 to 0.
            // The second pulse begins one second later. FadeTo takes over at exit.
            float age=Mathf.Min(TavernTime,TavernFadeStart);
            blue.color=Tint(.4f*Mathf.Clamp01(1-Mathf.Abs(age-1))*fade);
            cyan.color=Tint(.4f*Mathf.Clamp01(1-Mathf.Abs(age-2))*fade);
        }
        void HideTavern()
        {
            if(tavern==null)return;
            var root=tavern.transform.parent.gameObject;
            root.SetActive(false);
            Destroy(root);
            tavern=title=blue=cyan=upper=lower=null;
        }
        public bool IntroPlaying=>runningIntro;
        public bool IntroStarted=>introPlayed;
        public float IntroTime=>introTime;
        public bool TransitionPlaying=>transitionPlaying;
        public float TransitionTime=>transitionTime;
        public bool InputReady=>isActiveAndEnabled&&introPlayed&&!runningIntro&&!transitionPlaying;
        Transform At(string path)=>string.IsNullOrEmpty(path)?menuRoot.transform:menuRoot.transform.Find(path);

        void Start(){if(!introPlayed)BeginIntro();}
        void OnEnable()
        {
            if(menuRoot==null||menuCamera==null)return;
            menuRoot.SetActive(true);menuCamera.enabled=true;
            if(!Application.isPlaying){RestCamera();return;}
            BindClassicHub();
            if(!introPlayed)BeginIntro();
            else if(library!=null){BindBox(false);BeginState(false);}
            else RestCamera();
        }
        void OnDisable()
        {
            completed=null;moves.Clear();runningIntro=false;transitionPlaying=false;
            HideTavern();
            foreach(var row in modeLabels)row.label.enabled=false;
            foreach(var row in trayLabels)row.label.enabled=false;
            RestoreBox();
            if(audioSource!=null)audioSource.Stop();
            if(menuRoot!=null)menuRoot.SetActive(false);
        }
        void BeginIntro()
        {
            if(!Application.isPlaying||originalCameraClip==null||menuRoot==null)return;
            introPlayed=true;introTime=0;runningIntro=true;transitionPlaying=false;completed=null;CurrentPhase=Phase.Startup;
            HideTavern();
            if(library!=null&&library.tavernDoors!=null)ShowTavern();
            if(library!=null)
            {
                SetClosedStartup();
                BindBox(true);
                var motes=At(library.rig.motes);
                if(motes!=null)foreach(var p in motes.GetComponentsInChildren<ParticleSystem>(true))
                {var main=p.main;main.simulationSpeed=library.startup.particleSpeed;p.Play(false);}
                SampleSource(library.Find("StartOfGame_BoxLightHaze"),At(library.rig.haze),0);
            }
            SampleCamera(0);RefreshLayout();
        }
        void SetClosedStartup()
        {
            var r=library.rig;
            At(r.leftDoor).localRotation=Quaternion.identity;At(r.rightDoor).localRotation=Quaternion.identity;
            At(r.disk).localRotation=Quaternion.identity;
            At(r.drawer).position=At(r.closedDrawer).position;
            var logo=At(r.logo);if(logo!=null)logo.gameObject.SetActive(false);
            SetLight(0);
        }
        void RestCamera()
        {
            if(menuCamera==null)return;
            menuCamera.transform.localPosition=restingCameraPosition;menuCamera.transform.localRotation=restingCameraRotation;
        }
        void SampleCamera(float time)
        {
            if(menuCamera==null||cameraChannels==null)return;
            var p=menuCamera.transform.localPosition;var q=menuCamera.transform.localRotation;
            foreach(var c in cameraChannels)
            {
                int axis=c.property.EndsWith("x",StringComparison.Ordinal)?0:c.property.EndsWith("y",StringComparison.Ordinal)?1:c.property.EndsWith("w",StringComparison.Ordinal)?3:2;
                if(c.property.StartsWith("m_LocalPosition.",StringComparison.Ordinal))p[axis]=c.curve.Evaluate(time);
                else if(c.property.StartsWith("m_LocalRotation.",StringComparison.Ordinal))q[axis]=c.curve.Evaluate(time);
            }
            menuCamera.transform.localPosition=p;menuCamera.transform.localRotation=q.normalized;
        }
        void SampleSource(NativeOpeningLibrary.Clip clip,Transform root,float age)
        {
            if(clip==null||root==null)return;
            NativeTurnTimerLibrary.Apply(clip.transforms,root,age);
            foreach(var scalar in clip.scalars)
            {
                var target=string.IsNullOrEmpty(scalar.path)?root:root.Find(scalar.path);if(target==null)continue;
                float value=scalar.curve.Evaluate(age);
                if(scalar.property=="m_IsActive")target.gameObject.SetActive(value>.5f);
                else if(scalar.property=="m_Enabled")
                {var renderer=target.GetComponent<Renderer>();if(renderer!=null)renderer.enabled=value>.5f;}
                // Preserve source material channels without mutating shared source assets.
                else if(scalar.property.StartsWith("material._Color.",StringComparison.Ordinal)||scalar.property.StartsWith("_TintColor.",StringComparison.Ordinal))
                {
                    var renderer=target.GetComponent<Renderer>();if(renderer==null)continue;
                    string field=scalar.property.StartsWith("_TintColor.",StringComparison.Ordinal)?"_TintColor":"_Color";
                    if(!renderer.sharedMaterial.HasProperty(field))continue;
                    if(properties==null)properties=new MaterialPropertyBlock();
                    renderer.GetPropertyBlock(properties);
                    var color=properties.HasColor(field)?properties.GetColor(field):renderer.sharedMaterial.GetColor(field);
                    char component=scalar.property[scalar.property.Length-1];int index=component=='r'?0:component=='g'?1:component=='b'?2:3;
                    color[index]=value;properties.SetColor(field,color);renderer.SetPropertyBlock(properties);properties.Clear();
                }
            }
        }
        void SetLight(float age)
        {
            if(library==null)return;var target=At(library.rig.backLight);var light=target!=null?target.GetComponent<Light>():null;
            var a=library.startup.lightFrom;var b=library.startup.lightTo;
            if(light!=null&&a?.Length==4&&b?.Length==4)light.color=Color.Lerp(new Color(a[0],a[1],a[2],a[3]),new Color(b[0],b[1],b[2],b[3]),Mathf.Clamp01(age/library.startup.lightFadeSeconds));
        }
        // SceneMgr keeps the box closed until the destination is ready. Collection
        // preparation is local/synchronous; the source scene-loaded delay is scaled.
        public bool TryLeave(Action onCompleted,Action prepareDestination=null)
        {
            if(!InputReady)return false;
            if(library==null){prepareDestination?.Invoke();onCompleted?.Invoke();return true;}
            if(prepareDestination==null){BeginState(true);completed=onCompleted;return true;}
            moves.Clear();transitionTime=0;minimumDuration=0;transitionPlaying=true;CurrentPhase=Phase.Loading;
            ShowDiskRecess();
            RotateTo(At(library.rig.disk),0,library.transitions.disk);PlaySound("DiskLoading");
            completed=()=>
            {
                prepareDestination();
                moves.Clear();transitionTime=0;minimumDuration=library.transitions.collectionReadyDelay;
                transitionPlaying=true;CurrentPhase=Phase.DestinationReady;
                completed=()=>{BeginState(true,true);completed=onCompleted;};
            };
            RefreshLayout();return true;
        }
        public void ReturnToHub(Action onCompleted)
        {
            if(!isActiveAndEnabled||library==null){onCompleted?.Invoke();return;}
            // OnEnable already starts the return; attach once without replaying audio.
            if(!transitionPlaying||CurrentPhase!=Phase.Returning)BeginState(false);
            completed=onCompleted;
        }
        public void CancelTransition()
        {
            completed=null;
            if(runningIntro||!introPlayed||library==null||!gameObject.activeInHierarchy)return;
            moves.Clear();transitionPlaying=false;CurrentPhase=Phase.Hub;
            var r=library.rig;
            At(r.leftDoor).localRotation=Quaternion.identity;At(r.rightDoor).localRotation=Quaternion.identity;
            At(r.disk).localRotation=Quaternion.Euler(0,0,180);
            HideDiskRecess();
            ShowDrawer();
            At(r.drawer).position=At(r.openDrawer).position;
            menuCamera.transform.SetPositionAndRotation(At(r.hubCamera).position,At(r.hubCamera).rotation);
            RefreshLayout();
        }
        void MoveTo(Transform target,Transform bone,NativeMenuLibrary.Transition timing)
        {moves.Add(new Move{target=target,from=target.position,to=bone.position,rotation=target==menuCamera.transform?bone.rotation:target.rotation,timing=timing});}
        void RotateTo(Transform target,float z,NativeMenuLibrary.Transition timing)
        {
            var angles=target.localEulerAngles;
            for(int i=0;i<3;i++)if(angles[i]>180)angles[i]-=360;
            moves.Add(new Move{target=target,from=angles,to=new Vector3(0,0,z),angular=true,timing=timing});
        }
        void BeginState(bool open,bool diskAlreadyLoading=false)
        {
            moves.Clear();transitionTime=0;minimumDuration=0;transitionPlaying=true;
            CurrentPhase=open?Phase.Opening:Phase.Returning;
            var r=library.rig;var t=library.transitions;
            if(!open)ShowDiskRecess();
            MoveTo(menuCamera.transform,At(open?r.openCamera:r.hubCamera),t.camera);
            RotateTo(At(r.leftDoor),open?-180:0,t.doors);RotateTo(At(r.rightDoor),open?180:0,t.doors);
            if(!diskAlreadyLoading)RotateTo(At(r.disk),open?0:180,t.disk);
            MoveTo(At(r.drawer),At(open?r.openBoxDrawer:r.openDrawer),open?t.drawerClose:t.drawerOpen);
            PlaySound(open?"DoorsOpen":"DoorsClose");PlaySound(open?"DrawerClose":"DrawerOpen");
            if(!diskAlreadyLoading)PlaySound(open?"DiskLoading":"DiskMainMenu");
            RefreshLayout();
        }
        public void PlaySound(string name)
        {
            var sound=Array.Find(library?.sounds??Array.Empty<NativeMenuLibrary.Sound>(),s=>s.name==name||s.name.StartsWith(name+"/",StringComparison.Ordinal));
            if(sound?.clip==null)return;
            if(audioSource==null){audioSource=gameObject.AddComponent<AudioSource>();audioSource.playOnAwake=false;audioSource.spatialBlend=0;}
            // All installed source event sounds have zero delay; delayed source events are not approximated.
            if(sound.delay==0)audioSource.PlayOneShot(sound.clip,sound.volume);
        }
        static float Ease(float t,int ease)
        {
            t=Mathf.Clamp01(t);
            switch(ease)
            {
                case 0:return t*t;
                case 4:return 1-Mathf.Pow(1-t,3);
                case 21:return t;
                case 24:
                    if(t<1/2.75f)return 7.5625f*t*t;
                    if(t<2/2.75f){t-=1.5f/2.75f;return 7.5625f*t*t+.75f;}
                    if(t<2.5f/2.75f){t-=2.25f/2.75f;return 7.5625f*t*t+.9375f;}
                    t-=2.625f/2.75f;return 7.5625f*t*t+.984375f;
                default:throw new InvalidOperationException("Unrecovered menu easing "+ease);
            }
        }
        void LateUpdate()
        {
            if(menuRoot==null||menuCamera==null)return;
            if(runningIntro)
            {
                if(TavernVisible)
                {
                    TavernTime+=Time.deltaTime;
                    FrameTavern();
                    SampleTavern();
                    if(TavernTime>=TavernFadeStart+TavernFade)HideTavern();
                    // Keep the box camera at the first source frame through the fade.
                    return;
                }
                introTime+=Time.deltaTime;SampleCamera(Mathf.Min(originalCameraClip.length,introTime));
                if(library!=null){SampleSource(library.Find("StartOfGame_BoxLightHaze"),At(library.rig.haze),introTime);SetLight(introTime);}
                float duration=library!=null?library.startup.hubSpellSeconds:originalCameraClip.length;
                if(introTime>=duration)
                {
                    runningIntro=false;
                    RestoreSurfaces(introOverrides);
                    // Local readiness replaces the real client's login/download callback.
                    if(library!=null)BeginState(false);else RestCamera();
                }
            }
            else if(transitionPlaying)
            {
                transitionTime+=Time.deltaTime;bool done=transitionTime>=minimumDuration;
                foreach(var move in moves)
                {
                    var timing=move.timing;float age=transitionTime-timing.delay;
                    if(age<timing.seconds)done=false;
                    float t=Ease(age/Mathf.Max(.0001f,timing.seconds),timing.ease);
                    if(move.angular)move.target.localRotation=Quaternion.Euler(Vector3.LerpUnclamped(move.from,move.to,t));
                    else {move.target.position=Vector3.LerpUnclamped(move.from,move.to,t);move.target.rotation=move.rotation;}
                }
                if(startupDrawer!=null&&transitionTime>library.transitions.drawerOpen.delay)ShowDrawer();
                if(done)
                {
                    HideDiskRecess();
                    moves.Clear();transitionPlaying=false;
                    var action=completed;completed=null;
                    if(CurrentPhase==Phase.Returning)CurrentPhase=Phase.Hub;
                    action?.Invoke();
                }
            }
            RefreshLayout();
        }
        // The supplied classic layout uses the original V2 drawer and earlier
        // English captions on the same rotating disk. Bind once per menu.
        void BindClassicHub()
        {
            if(modeLabels.Count!=0||library==null||slots==null)return;
            var play=Array.Find(slots,s=>s.source!=null&&s.source.name=="TournamentButton_Visual");
            var collection=Array.Find(slots,s=>s.source!=null&&s.source.name=="CollectionButton");
            if(play?.label==null||collection?.label==null)return;
            var disk=At(library.rig.disk+"/TheBox_CenterDisk_mesh");
            diskSlot=play;
            var tray=BindClassicDrawer(collection);
            var shop=drawer.Find("BoxButtonParent/Box_Button_Store/ButtonStore");
            AddCaption(shop,"Shop",29.5f,-8).rectTransform.localRotation=Quaternion.Euler(0,0,8);
            AddCaption(tray.Find("Tray_Button_OpenPacks_mesh"),"Open\nPacks",29.5f,11).lineSpacing=-18;
            AddCaption(tray.Find("PackCount_mesh"),"0",24,0);

            play.label.text="Play";
            play.label.fontSharedMaterial=play.label.font.material;
            play.label.color=library.modeTextColor;
            SetType(play.label,29.5f);
            AddMode("SecondButton","Solo Adventures",9.81f);
            AddMode("ThirdButton","The Arena",9.77f);
            AddMode("FourthButton","Tavern Brawl",6.8f);
            var front = GetComponentInParent<FrontEndController>();
            if (front != null && front.matchMenuButton != null)
                heroes = new HeroSelectionMenu(front, play.label, collection.label);

            void AddMode(string button,string caption,float width)
            {
                var anchor=disk.Find(button+"/"+button+"_Visual/Text");
                if(anchor==null)throw new InvalidOperationException("Missing menu text anchor for "+button);
                var label=CopyLabel(play,button+" Label",caption);
                modeLabels.Add((anchor,new Vector2(width,1.15f),label));
            }
            TMP_Text AddCaption(Transform anchor,string caption,float size,float lift)
            {
                var label=CopyLabel(collection,anchor.name+" Label",caption);
                SetType(label,size,lift);
                var rect=label.rectTransform;
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
                rect.sizeDelta=new Vector2(160,100);
                trayLabels.Add((anchor,label));
                return label;
            }
        }
        static void SetType(TMP_Text label,float size,float lift=0)
        {
            // Centre on the painted face without displacing the projected hitbox.
            label.margin=new Vector4(0,0,0,lift*2);
            label.enableAutoSizing=false;
            label.fontSize=size;
            label.textWrappingMode=TextWrappingModes.NoWrap;
        }
        static TMP_Text CopyLabel(Slot slot,string name,string text)
        {
            var label=Instantiate(slot.label,slot.hitbox.parent,false);
            label.name=name;
            label.enabled=false;
            label.raycastTarget=false;
            label.text=text;
            return label;
        }
        Transform BindClassicDrawer(Slot collection)
        {
            var source=library.classicTray;
            var tray=Instantiate(source,drawer,false).transform;
            tray.name=source.name;
            var modern=drawer.Find("PC_Drawer");
            // V2 has its own woodwork, pack counter and original button meshes.
            // Preserve its child poses and the desktop drawer travel/scale.
            tray.localPosition=new Vector3(.12f,0,.08f);
            tray.localRotation=Quaternion.identity;
            tray.localScale=modern.localScale;
            foreach(var face in tray.GetComponentsInChildren<MeshRenderer>())
            {
                face.gameObject.layer=modern.gameObject.layer;
                face.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                face.receiveShadows=false;
            }
            modern.gameObject.SetActive(false);
            var buttons=drawer.Find("BoxButtonParent");
            buttons.Find("Box_Button_Packs").gameObject.SetActive(false);
            buttons.Find("Box_Button_Collection").gameObject.SetActive(false);

            // Place the existing coin and quest medallion beside V2, measured
            // from the supplied 600 x 375 reference in the resting camera.
            var store=buttons.Find("Box_Button_Store");
            store.localPosition=new Vector3(7.55f,0,.44f);
            store.Find("ButtonStore").localScale=Vector3.one*5.68f;
            var quest=At(library.rig.rootObject+"/QuestLogButton");
            quest.SetParent(drawer,true);
            quest.localPosition=new Vector3(4.69f,-.43f,.24f);
            quest.Find("QuestLogButton").gameObject.SetActive(true);
            quest.gameObject.SetActive(true);

            var action=tray.Find("Tray_Button_Collection_mesh");
            collection.source=action.GetComponent<Renderer>();
            collection.sourcePoints=library.classicCollectionPoints;
            collection.labelSource=null;
            collection.label.text="My Collection";
            collection.label.color=Color.white;
            collection.label.fontSharedMaterial=library.trayLettering;
            SetType(collection.label,29.5f,15);
            collection.hitbox.GetComponent<NativeMenuButton>().visual=action;
            return tray;
        }
        public void RefreshLayout()
        {
            if(menuRoot==null||menuCamera==null)return;
            menuCamera.ResetAspect();
            // Desktop BoxCamera uses the ordinary pose bones and serialized FOV.
            // Alternate aspect bones are gated to the source phone UI path.
            menuCamera.fieldOfView=sourceFieldOfView;
            // The disk faces the camera before the drawer finishes bouncing.
            // Show its captions then, with input still gated by the full sequence.
            bool showDisk=InputReady;
            if(transitionPlaying&&CurrentPhase==Phase.Returning)
            {
                var t=library.transitions;
                showDisk=transitionTime>=Mathf.Max(t.disk.delay+t.disk.seconds,t.doors.delay+t.doors.seconds);
            }
            foreach(var slot in slots??Array.Empty<Slot>())Place(slot,showDisk);
            heroes?.Show(InputReady);
            bool choosing = heroes?.Choosing == true;
            for (int i = 0; i < modeLabels.Count; i++)
            {
                var row = modeLabels[i];
                row.label.enabled = showDisk && !choosing;
                var label = choosing ? heroes.RowLabel(i) : row.label;
                if (label.isActiveAndEnabled)
                    ProjectLabel(label.rectTransform, row.anchor, row.size, label.canvas.rootCanvas);
            }
            foreach(var row in trayLabels)
            {
                row.label.enabled=InputReady;
                if(row.label.enabled)row.label.rectTransform.position=(Vector2)menuCamera.WorldToScreenPoint(row.anchor.position);
            }
            if(deckLabel!=null)deckLabel.gameObject.SetActive(showDeckWarning && InputReady);
        }
        void Place(Slot slot,bool showDisk)
        {
            if(slot.source==null||slot.hitbox==null||slot.sourcePoints==null||slot.sourcePoints.Length==0)return;
            var lo=new Vector2(float.PositiveInfinity,float.PositiveInfinity);var hi=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
            foreach(var point in slot.sourcePoints)
            {
                var screen=menuCamera.WorldToScreenPoint(slot.source.transform.TransformPoint(point));
                lo=Vector2.Min(lo,screen);hi=Vector2.Max(hi,screen);
            }
            slot.hitbox.position=(lo+hi)*.5f;
            var canvas=slot.hitbox.GetComponentInParent<Canvas>()?.rootCanvas;
            slot.hitbox.sizeDelta=(hi-lo)/Mathf.Max(.001f,canvas!=null?canvas.scaleFactor:1);
            var button = slot.hitbox.GetComponent<Button>();
            if (button != null) button.interactable = InputReady && (slot == diskSlot || heroes?.Choosing != true);
            if(slot.label!=null)
            {
                slot.label.enabled=slot==diskSlot?showDisk:InputReady;
                // Source-positioned labels can extend beyond the model hitbox.
                // Their pointer events bubble to the existing parent Button.
                slot.label.raycastTarget=slot.labelSource!=null;
                slot.label.rectTransform.anchorMin=Vector2.zero;slot.label.rectTransform.anchorMax=Vector2.one;
                slot.label.rectTransform.offsetMin=Vector2.zero;slot.label.rectTransform.offsetMax=Vector2.zero;
                var origin=menuCamera.WorldToScreenPoint(slot.source.transform.position);
                var direction=menuCamera.WorldToScreenPoint(slot.source.transform.TransformPoint(Vector3.right))-origin;
                float angle=Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg;if(angle>90)angle-=180;if(angle< -90)angle+=180;
                slot.label.rectTransform.localRotation=Quaternion.Euler(0,0,angle);
                if(slot.labelSource!=null)
                    ProjectLabel(slot.label.rectTransform,slot.labelSource,slot.labelSourceSize,canvas);
            }
        }
        void ProjectLabel(RectTransform rect,Transform source,Vector2 size,Canvas canvas)
        {
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
            var p0=(Vector2)menuCamera.WorldToScreenPoint(source.TransformPoint(new Vector3(-size.x*.5f,-size.y*.5f,0)));
            var p1=(Vector2)menuCamera.WorldToScreenPoint(source.TransformPoint(new Vector3(size.x*.5f,size.y*.5f,0)));
            rect.position=(p0+p1)*.5f;
            rect.sizeDelta=new Vector2(Mathf.Abs(p1.x-p0.x),Mathf.Abs(p1.y-p0.y))/Mathf.Max(.001f,canvas!=null?canvas.scaleFactor:1);
        }
    }
}
