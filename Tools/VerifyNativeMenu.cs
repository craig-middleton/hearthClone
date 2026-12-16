using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class VerifyNativeMenu
{
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static void Click(Button button)=>ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
    static async Task Until(Func<bool> condition,int milliseconds,string message)
    {
        var timer=System.Diagnostics.Stopwatch.StartNew();
        while(!condition()){if(timer.ElapsedMilliseconds>milliseconds)throw new Exception(message);await Task.Delay(25);}
    }
    static async Task Frame()
    {
        int frame=Time.frameCount;
        await Until(()=>Time.frameCount!=frame,3000,"Editor did not supply a game frame");
    }
    static Task Ready(NativeMenuPresentation menu)=>Until(()=>menu.InputReady&&!menu.IntroPlaying&&!menu.TransitionPlaying,12000,"Original hub never became ready");
    static void FirstHit(Button button)=>FirstHitAt(button,button.transform.position);
    static void FirstHitAt(Button button,Vector2 position)
    {
        Check(position.x>=0&&position.x<Screen.width&&position.y>=0&&position.y<Screen.height,"Menu control/label centre outside viewport: "+button.name);
        var hits=new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=position},hits);
        Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==button,"Original menu button covered: "+button.name);
    }
    static void CheckModeLabels(NativeMenuPresentation menu,bool visible)
    {
        var disk=menu.menuRoot.transform.Find(menu.library.rig.disk+"/TheBox_CenterDisk_mesh");
        var play=menu.slots.Single(s=>s.source.name=="TournamentButton_Visual");
        var labels=menu.GetComponentsInChildren<TMP_Text>(true);
        Check(play.label.text=="Play"&&play.label.color==menu.library.modeTextColor&&
            play.label.isActiveAndEnabled==visible,"Classic Play text, tint or visibility mismatch");
        foreach(var (button,caption,mesh) in new[]{("SecondButton","Solo Adventures","Mesh"),
            ("ThirdButton","The Arena","Mesh"),("FourthButton","Tavern Brawl","ButtonMesh")})
        {
            var visual=disk.Find(button+"/"+button+"_Visual");
            var label=labels.Single(l=>l.name==button+" Label");
            Check(label.text==caption&&label.isActiveAndEnabled==visible,"Wrong menu caption or visibility for "+button);
            Check(!label.raycastTarget&&label.GetComponentInParent<Button>()==null,"Unexpected action on "+caption);
            if(!visible)continue;
            var face=visual.Find(mesh).GetComponent<MeshRenderer>();
            Check(face.enabled&&face.gameObject.activeInHierarchy&&face.sharedMaterial==play.source.sharedMaterial,
                "Original button face missing for "+caption);
            Check(label.font==play.label.font&&label.fontSharedMaterial==play.label.fontSharedMaterial&&label.color==play.label.color,
                "Belwe lettering mismatch for "+caption);
            var target=menu.menuCamera.WorldToScreenPoint(visual.Find("Text").position);
            Check(Vector2.Distance(target,label.transform.position)<1,"Misplaced "+caption);
            label.ForceMeshUpdate();
            Check(label.textInfo.lineCount==1&&label.textInfo.characterCount==caption.Length&&
                !label.isTextTruncated&&label.textBounds.size.x<=label.rectTransform.rect.width,
                "Caption wrapped or clipped for "+caption);
        }
    }
    static void CheckDrawer(NativeMenuPresentation menu)
    {
        var collection=menu.slots.Single(s=>s.source.name=="Tray_Button_Collection_mesh");
        var action=collection.hitbox.GetComponent<Button>();
        Check(collection.label.text=="My Collection"&&collection.label.isActiveAndEnabled&&
            collection.label.fontSharedMaterial==menu.library.trayLettering,"Classic collection label missing");
        foreach(float x in new[]{-.35f,.35f})
            FirstHitAt(action,collection.hitbox.TransformPoint(new Vector3(x*collection.hitbox.rect.width,0)));
        // Previous tucked-away label at (415, 319) in the 600 x 375 framing.
        var oldPoint=new Vector2(Screen.width*.5f+.306f*Screen.height,.15f*Screen.height);
        var hits=new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=oldPoint},hits);
        Check(!hits.Any(h=>h.gameObject.GetComponentInParent<Button>()==action),"Old collection target is still live");
        var labels=menu.GetComponentsInChildren<TMP_Text>(true);
        foreach(var caption in new[]{"Shop","Open\nPacks","0"})
        {
            var label=labels.Single(l=>l.text==caption);
            label.ForceMeshUpdate();
            Check(label.isActiveAndEnabled&&!label.raycastTarget&&label.GetComponentInParent<Button>()==null&&
                label.fontSharedMaterial==menu.library.trayLettering&&!label.isTextTruncated,
                "Missing, clipped or interactive drawer caption "+caption);
            hits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=label.transform.position},hits);
            Check(!hits.Any(h=>h.gameObject.GetComponentInParent<Button>()!=null),"Drawer caption activates a button "+caption);
        }
    }
    static void CheckSlots(NativeMenuPresentation menu)
    {
        menu.RefreshLayout();
        CheckModeLabels(menu,true);
        CheckDrawer(menu);
        foreach(var slot in menu.slots)
        {
            var points=slot.sourcePoints.Select(p=>menu.menuCamera.WorldToScreenPoint(slot.source.transform.TransformPoint(p))).ToArray();
            var lo=new Vector2(points.Min(p=>p.x),points.Min(p=>p.y));
            var hi=new Vector2(points.Max(p=>p.x),points.Max(p=>p.y));
            Check(Vector2.Distance((lo+hi)*.5f,slot.hitbox.position)<1,"Original source slot/input projection failed: "+slot.source.name);
            FirstHit(slot.hitbox.GetComponent<Button>());
            if(slot.label!=null)FirstHitAt(slot.hitbox.GetComponent<Button>(),slot.label.transform.position);
        }
    }
    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying,"Play mode required");
        float previousTimeScale=Time.timeScale;
        var runtimeMeshErrors=new List<string>();
        EffectTester game=null;
        Application.LogCallback observer=(message,trace,type)=>
        {
            if(type==LogType.Error||type==LogType.Exception)
                if(message.IndexOf("mesh",StringComparison.OrdinalIgnoreCase)>=0&&
                  (message.IndexOf("isReadable",StringComparison.OrdinalIgnoreCase)>=0||message.IndexOf("not readable",StringComparison.OrdinalIgnoreCase)>=0))runtimeMeshErrors.Add(message);
        };
        Application.logMessageReceived+=observer;
        try
        {
            Time.timeScale=1;
            game=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var front=game.frontEnd;
            // Do not reset a freshly running startup: its real scaled clock and
            // source camera movement are part of this verifier's observation.
            if(!front.mainMenu.activeInHierarchy)front.ShowMenu();
            var menu=front.mainMenu.GetComponent<NativeMenuPresentation>();
            Check(menu!=null&&menu.menuRoot!=null&&menu.menuCamera!=null&&menu.library!=null,"Native menu/source library not installed");
            Check(menu.slots!=null&&menu.slots.Length==2&&menu.slots.All(slot=>slot.source!=null&&slot.sourcePoints!=null&&slot.sourcePoints.Length>0&&slot.sourcePoints.Length==slot.source.GetComponent<MeshFilter>().sharedMesh.vertexCount),"Original menu slot points were not saved by the Edit-mode installer");
            Check(menu.originalCameraClip!=null&&menu.cameraChannels.Length==7,"Complete original camera clip channels missing");
            Check(menu.menuCamera.cullingMask==(1<<30)&&menu.menuRoot.GetComponentsInChildren<AudioListener>(true).Length==0,"Native menu camera/audio isolation failed");
            Check(menu.menuRoot.GetComponentsInChildren<Transform>(true).Length>=242,"Original TheBox transform hierarchy incomplete");
            Check(menu.menuRoot.GetComponentsInChildren<MonoBehaviour>(true).All(b=>b!=null&&(b is UnityEngine.Rendering.Universal.UniversalAdditionalCameraData||b.GetType().Namespace=="HearthstoneClone.UI")),"Original client behaviour imported into menu root");
            await Until(()=>menu.IntroStarted,1500,"Original intro startup callback did not run");
            bool startupSampled=menu.IntroPlaying;
            bool startupCameraMoved=false;
            if(startupSampled)
            {
                CheckModeLabels(menu,false);
                Check(!menu.InputReady&&!front.playButton.interactable&&!front.chooseDeckButton.interactable,"Startup enabled hub controls early");
                // Direct calls must be inert just like actual disabled Buttons.
                front.Play();front.ChooseDeck();
                Check(!front.tableSurface.activeSelf&&!front.deckScreen.activeSelf,"Direct action bypassed startup gate");
                await Until(()=>!menu.TavernVisible,10000,"Tavern splash did not finish");
                float age=menu.IntroTime;
                await Until(()=>menu.IntroTime>age+.05f||!menu.IntroPlaying,3000,"Startup source clock did not advance");
                Check(menu.IntroTime>age,"Startup source clock remained stationary");
                if(menu.IntroPlaying)
                {
                    Time.timeScale=0;await Frame();
                    float pausedAge=menu.IntroTime;var pausedPose=menu.menuCamera.transform.localPosition;
                    await Frame();await Frame();
                    Check(Mathf.Abs(menu.IntroTime-pausedAge)<.00001f&&Vector3.Distance(pausedPose,menu.menuCamera.transform.localPosition)<.00001f,"Paused startup advanced source time/camera");
                    Time.timeScale=1;
                }
                var before=menu.menuCamera.transform.localPosition;
                await Until(()=>
                {
                    startupCameraMoved|=Vector3.Distance(before,menu.menuCamera.transform.localPosition)>.001f;
                    return !menu.IntroPlaying;
                },12000,"Original startup sequence did not complete");
                Check(startupCameraMoved,"Observed startup never moved its source camera");
            }
            await Ready(menu);await Frame();
            Check(Vector3.Distance(menu.menuCamera.transform.localPosition,menu.restingCameraPosition)<.001f,"Source resting camera pose not restored");
            Check(menu.menuRoot.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader.isSupported)),"Unsupported original menu material still visible");
            var disk=menu.menuRoot.GetComponentsInChildren<MeshRenderer>(true).Single(r=>r.name=="TheBox_CenterDisk_mesh");
            Check(disk.enabled&&disk.sharedMaterials.Any(m=>m.HasProperty("_Color")&&m.GetColor("_Color").a>.9f),"Opaque original centre disk was disabled with its glow submesh");
            CheckSlots(menu);float finishedIntroAge=menu.IntroTime;

            // Pause before dispatch so the destination cannot complete before we
            // inspect its gate. Source movement resumes only after scaled time.
            Time.timeScale=0;await Frame();
            var collectionLabel=menu.slots.Single(slot=>slot.hitbox==(RectTransform)front.chooseDeckButton.transform).label;
            FirstHitAt(front.chooseDeckButton,collectionLabel.transform.position);
            ExecuteEvents.ExecuteHierarchy(collectionLabel.gameObject,new PointerEventData(EventSystem.current){position=collectionLabel.transform.position,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
            Check(menu.TransitionPlaying&&!menu.InputReady&&front.mainMenu.activeInHierarchy&&!front.deckScreen.activeSelf,"Choose Deck skipped its source leave phase");
            front.Play();front.ChooseDeck();
            CheckModeLabels(menu,false);
            float transitionAge=menu.TransitionTime;await Frame();await Frame();
            Check(Mathf.Abs(menu.TransitionTime-transitionAge)<.00001f&&!front.deckScreen.activeSelf&&!front.tableSurface.activeSelf,"Paused leave advanced or conflicting calls bypassed it");
            var cameraBefore=menu.menuCamera.transform.localPosition;
            var inset=menu.menuRoot.GetComponentsInChildren<MeshFilter>().Single(f=>f.sharedMesh==menu.library.diskRecess);
            Check(menu.CurrentPhase==NativeMenuPresentation.Phase.Loading&&inset.GetComponent<MeshRenderer>().enabled,
                "Closed loading flip has no backing");
            // Track persistent source transforms separately from the temporary inset.
            var transforms=menu.menuRoot.GetComponentsInChildren<Transform>(true)
                .Where(t=>t!=menu.menuCamera.transform&&t!=inset.transform).ToArray();
            var poses=transforms.Select(t=>t.localPosition).ToArray();var rotations=transforms.Select(t=>t.localRotation).ToArray();
            bool cameraMoved=false,geometryMoved=false;
            Time.timeScale=1;
            await Until(()=>
            {
                if(menu.CurrentPhase!=NativeMenuPresentation.Phase.Loading)
                    Check(inset==null||!inset.gameObject.activeInHierarchy,"Backing obscured the collection preview");
                cameraMoved|=Vector3.Distance(cameraBefore,menu.menuCamera.transform.localPosition)>.001f;
                for(int i=0;i<transforms.Length;i++)geometryMoved|=Vector3.Distance(poses[i],transforms[i].localPosition)>.001f||Quaternion.Angle(rotations[i],transforms[i].localRotation)>.01f;
                return front.deckScreen.activeInHierarchy;
            },8000,"Choose Deck loading/readiness/OPEN never completed");
            Check(cameraMoved&&geometryMoved,"Source leave did not move both the camera and original menu geometry");
            Check(!front.tableSurface.activeSelf&&!menu.menuRoot.activeInHierarchy&&!menu.menuCamera.isActiveAndEnabled,"Collection retained menu root/camera or conflicting match");
            Click(front.backButton);await Ready(menu);await Frame();
            Check(front.mainMenu.activeInHierarchy&&menu.menuRoot.activeInHierarchy&&!menu.IntroPlaying&&Mathf.Abs(menu.IntroTime-finishedIntroAge)<.00001f,"Menu return replayed startup");
            CheckSlots(menu);

            Click(front.playButton);Check(menu.TransitionPlaying,"Play skipped source leave transition");
            front.ShowMenu();await Ready(menu);await Task.Delay(1100);
            Check(front.mainMenu.activeInHierarchy&&!front.tableSurface.activeSelf&&!front.deckScreen.activeSelf,"Canceled leave dispatched a stale destination");
            Click(front.playButton);
            await Until(()=>front.tableSurface.activeInHierarchy&&!front.gameObject.activeSelf,3000,"Play source transition did not enter the match");
            Check(game.mulliganPanel.gameObject.activeInHierarchy&&!menu.menuRoot.activeInHierarchy&&!menu.menuCamera.isActiveAndEnabled,"Fresh match did not hide source menu/camera");
            front.ShowMenu();await Ready(menu);await Frame();CheckSlots(menu);
            Check(!menu.IntroPlaying&&!menu.TransitionPlaying,"Returned hub retained a source sequence");
            Check(runtimeMeshErrors.Count==0,"Native menu accessed non-readable runtime mesh data: "+string.Join("; ",runtimeMeshErrors));
            return "Original hierarchy/library, classic captions and tray, source slot projection/raycasts including retired collection target, camera/audio isolation, scaled leave/pause, direct/conflicting action gates, source camera/geometry transition, collection/back, cancellation and repeated match/menu lifecycle passed. Startup movement/pause "+(startupSampled?"observed in this run.":"was not sampled because startup had already completed; run from fresh Play for that coverage.")+" Visual shader/audio parity is separate.";
        }
        finally
        {
            Time.timeScale=previousTimeScale;
            if(game!=null&&game.frontEnd!=null)game.frontEnd.ShowMenu();
            Application.logMessageReceived-=observer;
        }
    }
}
