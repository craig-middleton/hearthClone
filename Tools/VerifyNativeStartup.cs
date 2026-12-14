using System;
using System.Linq;
using System.Threading.Tasks;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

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
            var doors=UnityEngine.Object.FindObjectsByType<UnityEngine.UI.RawImage>()
                .Single(image=>image.texture==library.tavernDoors);
            var held=menu.TavernTime;
            front.Play();front.ChooseDeck();await Frame();
            Check(held==menu.TavernTime&&menu.IntroTime==0&&doors.color.a==1&&!doors.raycastTarget
                &&doors.uvRect.yMin>=.43749f&&doors.uvRect.yMax<=1.00001f
                &&!front.deckScreen.activeSelf&&!front.tableSurface.activeSelf,"Tavern framing, pause or input gate failed");
            Time.timeScale=1;
            await Until(()=>menu.TavernTime>2.05f);
            Check(menu.TavernVisible&&doors.color.a>0&&Mathf.Abs(doors.color.a-(2.5f-menu.TavernTime)*2)<.001f,"Tavern fade failed");
            await Until(()=>!menu.TavernVisible);
            await Frame();
            Check(doors==null,"Tavern overlay leaked");
            Check(menu.IntroPlaying&&menu.IntroTime<2.5f,"Missed fresh startup");
            Time.timeScale=0;await Frame();
            var time=menu.IntroTime;var camera=menu.menuCamera.transform.localPosition;
            var initial=ReadTint();
            Check(!menu.InputReady&&!front.playButton.interactable&&!front.chooseDeckButton.interactable,"Input unlocked early");
            Check(!At(rig.drawer).gameObject.activeSelf&&!At(rig.logo).gameObject.activeSelf,"Closed state incorrect");
            var slots=library.startupSurfaces;
            Check(slots.Length==18&&slots.All(s=>s.material!=null&&s.material.mainTexture!=null),"Incomplete startup bindings");
            foreach(var s in slots)
            {
                var r=At(s.path).GetComponent<Renderer>();
                Check(r.enabled&&r.sharedMaterials[s.slot]==s.material,"Wrong startup slot at "+s.path);
            }
            var glow=slots.Single(s=>s.slot==1).material;
            Check(glow.GetTexture("_FxTex")!=null&&glow.GetFloat("_FxIntensity")>0,"No disk cloud texture or intensity");
            var motes=At(rig.motes).GetComponentsInChildren<ParticleSystem>();
            Check(motes.Length==2&&motes.All(p=>p.isPlaying&&Mathf.Approximately(p.main.simulationSpeed,library.startup.particleSpeed)),"Mote playback missing");
            front.Play();front.ChooseDeck();await Frame();
            Check(!front.deckScreen.activeSelf&&!front.tableSurface.activeSelf&&menu.IntroTime==time&&ReadTint()==initial,"Paused startup advanced or accepted input");
            Time.timeScale=1;
            await Until(()=>menu.IntroTime>=3.5f);
            Check(menu.IntroPlaying&&ReadTint().r<initial.r&&menu.menuCamera.transform.localPosition!=camera,"Camera or fade failed");
            Check(motes.Sum(p=>p.particleCount)>0,"No particles simulated");
            await Until(()=>menu.InputReady);
            Check(menu.CurrentPhase==NativeMenuPresentation.Phase.Hub&&At(rig.drawer).gameObject.activeInHierarchy,"Hub drawer did not return");
            Check(front.playButton.interactable&&front.chooseDeckButton.interactable,"Hub input stayed locked");
            foreach(var s in slots)
                Check(At(s.path).GetComponent<Renderer>().sharedMaterials[s.slot]!=s.material,"Startup material leaked at "+s.path);
            haze.GetPropertyBlock(block);
            Check(!haze.enabled&&block.isEmpty&&motes.All(p=>!p.GetComponent<Renderer>().enabled),"Startup effects leaked into hub");
            return $"Fresh startup at {Screen.width}x{Screen.height}, tavern splash and fade, 18 slots, two mote systems, haze curves, pause, camera, input gates and hub restoration passed";
        }
        finally{Time.timeScale=scale;}
    }
}
