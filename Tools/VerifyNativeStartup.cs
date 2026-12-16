using System;
using System.Linq;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class VerifyNativeStartup
{
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    static async Task Until(Func<bool> ready)
    {
        var timer=System.Diagnostics.Stopwatch.StartNew();
        while(!ready()){Check(timer.Elapsed.TotalSeconds<30,"Startup stalled");await Task.Delay(10);}
    }
    static async Task Frame(){int frame=Time.frameCount;await Until(()=>Time.frameCount!=frame);}

    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying,"Run immediately after Play starts");
        var front=UnityEngine.Object.FindAnyObjectByType<EffectTester>().frontEnd;
        var menu=front.mainMenu.GetComponent<NativeMenuPresentation>();
        var library=menu.library;
        Transform At(string path)=>menu.menuRoot.transform.Find(path);
        var rig=library.rig;
        var haze=At(rig.haze).GetComponent<Renderer>();
        var block=new MaterialPropertyBlock();
        var clip=library.Find("StartOfGame_BoxLightHaze");
        Color ReadTint()
        {
            haze.GetPropertyBlock(block);
            var tint=block.GetColor("_TintColor");
            for(int i=0;i<3;i++)
            {
                var curve=clip.scalars.Single(s=>s.property=="_TintColor."+"rgb"[i]).curve;
                Check(Mathf.Abs(tint[i]-curve.Evaluate(menu.IntroTime))<.001f,"Haze drifted from clip");
            }
            return tint;
        }

        var scale=Time.timeScale;
        try
        {
            await Until(()=>menu.IntroStarted);
            Check(menu.TavernVisible&&menu.IntroPlaying&&!menu.InputReady,"Missed tavern splash");
            Time.timeScale=0;await Frame();
            var doors=UnityEngine.Object.FindObjectsByType<RawImage>()
                .Single(image=>image.texture==library.tavernDoors);
            var images=doors.GetComponentsInChildren<RawImage>();
            Check(images.Length==6&&images.All(i=>!i.raycastTarget),"Unexpected splash layers or raycasts");
            Check(AssetDatabase.GetAssetPath(library.tavernTitle)=="Assets/_Project/Art/NativeMenu/TavernTitleMidGold.png",
                "Expected the approved mid-gold HearthClone title");
            var title=images.Single(i=>i.texture==library.tavernTitle);
            var glows=images.Where(i=>i.material==library.tavernSpirals).OrderBy(i=>i.uvRect.x).ToArray();
            var lights=images.Where(i=>i.material==library.tavernLight).ToArray();
            Check(glows.Length==2&&lights.Length==2&&library.tavernSpirals.shader.isSupported
                &&glows[0].uvRect.xMax==glows[1].uvRect.xMin,"Missing additive layers");
            Check(title.uvRect.yMin>.55f&&Mathf.Abs(title.rectTransform.sizeDelta.x/Screen.height-1.273932f)<.001f,
                "HearthClone title atlas or camera framing changed");
            void Sample()
            {
                float t=menu.TavernTime,fade=Mathf.Clamp01((3f-t)*2);
                bool Near(float a,float b)=>Mathf.Abs(a-b)<.001f;
                Check(Near(title.color.a,Mathf.Pow(Mathf.Clamp01(2*t),3)*fade)
                    &&Near(doors.color.a,fade)&&lights.All(l=>Near(l.color.a,fade)),"Title or door fade drifted");
                Check(Near(glows[0].color.a,.4f*Mathf.Max(0,t<1?t:2-t))
                    &&Near(glows[1].color.a,.4f*Mathf.Max(0,t<2?t-1:3-t)),"Spiral pulse drifted");
                Check(menu.IntroTime==0&&!menu.InputReady,"Box or input started before splash exit");
            }
            var held=menu.TavernTime;
            Sample();
            front.Play();front.ChooseDeck();await Frame();
            Check(held==menu.TavernTime&&menu.IntroTime==0&&doors.color.a==1&&!doors.raycastTarget
                &&doors.uvRect.yMin>=.43749f&&doors.uvRect.yMax<=1.00001f
                &&!front.deckScreen.activeSelf&&!front.tableSurface.activeSelf,"Tavern framing, pause or input gate failed");
            Time.timeScale=1;
            await Until(()=>menu.TavernTime>=.7f);
            Sample();
            Check(glows[0].color.a>glows[1].color.a,"First spiral pulse missing");
            await Until(()=>menu.TavernTime>=1.8f);
            Sample();
            Check(glows[1].color.a>glows[0].color.a,"Second spiral pulse missing");
            await Until(()=>menu.TavernTime>=2.55f);
            Check(menu.TavernVisible&&doors.color.a>0&&doors.color.a<1,"Tavern fade missed");
            Sample();
            await Until(()=>!menu.TavernVisible);
            await Frame();
            Check(images.All(i=>i==null),"Tavern overlay leaked");
            Check(menu.IntroPlaying&&menu.IntroTime<2.5f,"Missed fresh startup");
            Time.timeScale=0;await Frame();
            var time=menu.IntroTime;var camera=menu.menuCamera.transform.localPosition;
            var initial=ReadTint();
            Check(!menu.InputReady&&!front.playButton.interactable&&!front.chooseDeckButton.interactable,"Input unlocked early");
            Check(!At(rig.drawer).gameObject.activeSelf&&!At(rig.logo).gameObject.activeSelf,"Closed state incorrect");
            var slots=library.startupSurfaces;
            Check(slots.Length==27&&slots.All(s=>s.material!=null&&s.material.mainTexture!=null),"Incomplete startup bindings");
            foreach(var s in slots)
            {
                var r=At(s.path).GetComponent<Renderer>();
                Check(r.enabled&&r.sharedMaterials[s.slot]==s.material,"Wrong startup slot at "+s.path);
            }
            var glow=slots.Single(s=>s.slot==1).material;
            Check(glow.shader.name=="HearthClone/Startup/Box Spiral"&&glow.shader.isSupported
                &&glow.GetTexture("_FxTex")!=null&&Mathf.Approximately(glow.GetFloat("_FxIntensity"),3.61f),
                "Missing source spiral shader, cloud or intensity");
            var shared=slots.Where(s=>s.path!=rig.haze&&s.path!=rig.motes&&!s.path.StartsWith(rig.motes+"/")).ToArray();
            Check(shared.Length==24,"Incomplete box surfaces");
            var tray=At(rig.drawer+"/"+library.classicTray.name).GetComponent<Renderer>();
            Check(tray.sharedMaterial.mainTexture.name=="TheBox_Catchup_PC"&&
                tray.GetComponentsInChildren<Renderer>(true).Count(r=>r.sharedMaterial==tray.sharedMaterial)==4,
                "Missing classic tray atlas, counter or face");
            Check(library.diskRecess!=null&&library.diskRecess.vertexCount==4,"Missing tabletop inset");
            void CheckBox()
            {
                foreach(var s in shared)
                {
                    var renderer=At(s.path).GetComponent<Renderer>();
                    Check(renderer.enabled&&renderer.sharedMaterials[s.slot]==s.material,"Lost box lighting at "+s.path);
                }
            }
            var motes=At(rig.motes).GetComponentsInChildren<ParticleSystem>();
            Check(motes.Length==2&&motes.All(p=>p.isPlaying&&Mathf.Approximately(p.main.simulationSpeed,library.startup.particleSpeed)),"Mote playback missing");
            front.Play();front.ChooseDeck();await Frame();
            Check(!front.deckScreen.activeSelf&&!front.tableSurface.activeSelf&&menu.IntroTime==time&&ReadTint()==initial,"Paused startup advanced or accepted input");
            Time.timeScale=1;
            await Until(()=>menu.IntroTime>=3.5f);
            Check(menu.IntroPlaying&&ReadTint().r<initial.r&&menu.menuCamera.transform.localPosition!=camera,"Camera or fade failed");
            Check(motes.Sum(p=>p.particleCount)>0,"No particles simulated");
            await Until(()=>!menu.IntroPlaying);
            Check(menu.CurrentPhase==NativeMenuPresentation.Phase.Returning&&!menu.InputReady,"Missed drawer handoff");
            CheckBox();
            await Until(()=>menu.TransitionTime>=.4f);
            Check(menu.slots.Single(s=>s.source.name=="TournamentButton_Visual").label.isActiveAndEnabled&&
                !front.playButton.interactable&&!front.chooseDeckButton.interactable,
                "Disk lettering or input gate incorrect during the drawer bounce");
            var table=At(rig.rootObject+"/TableTop");
            var inset=table.GetComponentsInChildren<MeshFilter>().Single(f=>f.sharedMesh==library.diskRecess);
            Check(inset.gameObject.layer==table.gameObject.layer&&inset.GetComponent<MeshRenderer>().sharedMaterial==
                table.GetComponent<MeshRenderer>().sharedMaterial,"Disk backing lost its tabletop material or camera layer");
            await Until(()=>menu.InputReady);
            Check(!inset.gameObject.activeInHierarchy,"Disk backing persisted into the settled hub");
            Check(menu.CurrentPhase==NativeMenuPresentation.Phase.Hub&&At(rig.drawer).gameObject.activeInHierarchy,"Hub drawer did not return");
            Check((At(rig.drawer).position-At(rig.openDrawer).position).sqrMagnitude<.00001f
                &&tray.gameObject.activeInHierarchy&&!At(rig.drawer+"/Mobile_Drawer").gameObject.activeInHierarchy,
                "Desktop drawer did not settle on its source bone");
            Check(!At(rig.drawer+"/PC_Drawer").gameObject.activeSelf&&
                !At(rig.drawer+"/BoxButtonParent/Box_Button_Packs").gameObject.activeSelf&&
                !At(rig.drawer+"/BoxButtonParent/Box_Button_Collection").gameObject.activeSelf,
                "Duplicate modern drawer, buttons or badge");
            Check(tray.transform.Find("PackCount_mesh").gameObject.activeInHierarchy&&
                At(rig.drawer+"/QuestLogButton/QuestLogButton/pPlane1").gameObject.activeInHierarchy&&
                At(rig.drawer+"/BoxButtonParent/Box_Button_Store/ButtonStore").gameObject.activeInHierarchy,
                "Missing classic badge, quest or shop");
            Check(front.playButton.interactable&&front.chooseDeckButton.interactable,"Hub input stayed locked");
            CheckBox();
            haze.GetPropertyBlock(block);
            Check(!haze.enabled&&block.isEmpty&&motes.All(p=>!p.GetComponent<Renderer>().enabled),"Startup effects leaked into hub");
            return $"Fresh startup at {Screen.width}x{Screen.height}, mid-gold HearthClone title, both spiral pulses, two light planes, fade, 27 slots, tabletop inset, classic tray pose, medallions, zero counter and disk caption timing, two mote systems, haze curves, pause, camera, input gates and continuous box lighting through drawer and hub passed";
        }
        finally{Time.timeScale=scale;}
    }
}
