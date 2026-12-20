using System;using System.Linq;using System.Threading.Tasks;
using HearthstoneClone.UI;using UnityEditor;using UnityEngine;

public static class VerifyMenuContentHandoffs
{
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static async Task Until(Func<bool> ready,string message)
    {var clock=System.Diagnostics.Stopwatch.StartNew();while(!ready()){Check(clock.Elapsed.TotalSeconds<25,message);await Task.Delay(10);}}
    static async Task Frame(){int f=Time.frameCount;await Until(()=>f!=Time.frameCount,"No frame");}
    static void Preview(FrontEndController front,NativeMenuPresentation menu,NativeCollectionPresentation collection)
    {
        Check(collection.PreviewVisible&&collection.page.gameObject.activeInHierarchy,"Source collection content absent beneath doors");
        var live=collection.LiveContent;
        Check(live!=null&&live.activeInHierarchy,"Collection content missing behind doors");
        var cards=live.GetComponentsInChildren<DeckCollectionEntry>();
        var expected=front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>(true);
        Check(cards.Length>0&&cards.Select(e=>e.view.Card.Data).SequenceEqual(expected.Select(e=>e.view.Card.Data)),"Preview cards differ from input page");
        Check(live.GetComponentsInChildren<DeckListEntry>().Length==front.Draft.Cards.Distinct().Count(),"Preview deck tray is stale");
        if(front.BrowsingDecks)
        {
            Check(live.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text=="My Decks"),"Browser preview title missing");
            Check(live.GetComponentInChildren<UnityEngine.UI.ScrollRect>().content.childCount==front.selectedList.childCount,"Deck preview lost browser tiles");
        }
        foreach(var b in collection.bindings.Where(b=>b.hideWhenDisabled))
            Check(b.source.gameObject.activeSelf==b.target.GetComponent<UnityEngine.UI.Button>().interactable,"Preview arrow is stale");
        Check(!front.deckScreen.activeInHierarchy&&!front.tableSurface.activeSelf,"Overlay collection or match exposed during source motion");
        Check(!collection.backgroundRoot.activeSelf&&!collection.sourceCamera.isActiveAndEnabled,"Duplicate collection box/camera exposed");
        Check(menu.menuRoot.activeInHierarchy&&menu.menuCamera.isActiveAndEnabled&&!menu.InputReady,"Transition lost its box/camera/input lock");
        Check(UnityEngine.Object.FindObjectsByType<Camera>().Count(c=>c.isActiveAndEnabled&&c.cullingMask==(1<<30))==1,"More than one source camera enabled");
    }
    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying,"Play required");float oldScale=Time.timeScale;
        var front=UnityEngine.Object.FindAnyObjectByType<EffectTester>().frontEnd;
        var menu=front.mainMenu.GetComponent<NativeMenuPresentation>();var collection=front.deckScreen.GetComponent<NativeCollectionPresentation>();
        const string key="HearthClone.SelectedDeck.v1";bool had=PlayerPrefs.HasKey(key);string saved=PlayerPrefs.GetString(key,"");
        try
        {
            Time.timeScale=1;front.ShowMenu();await Until(()=>menu.InputReady,"Hub not ready");
            Time.timeScale=0;await Frame();var camera=menu.menuCamera.transform.position;var drawer=menu.drawer.position;
            front.ChooseDeck();Check(menu.CurrentPhase==NativeMenuPresentation.Phase.Loading,"Collection skipped LOADING");
            await Frame();await Frame();Check(menu.TransitionTime==0&&!collection.PreviewVisible,"Paused LOADING advanced");
            Check(menu.menuCamera.transform.position==camera&&menu.drawer.position==drawer,"LOADING moved ignored camera/drawer");
            Time.timeScale=1;await Until(()=>menu.CurrentPhase==NativeMenuPresentation.Phase.DestinationReady,"Readiness not reached");
            Time.timeScale=0;await Frame();Preview(front,menu,collection);float readyAge=menu.TransitionTime;var pausedPhase=menu.CurrentPhase;
            Check(menu.menuCamera.transform.position==camera&&menu.drawer.position==drawer,"Readiness moved camera/drawer");
            await Frame();Check(menu.CurrentPhase==pausedPhase&&menu.TransitionTime==readyAge,"Paused scene-ready delay advanced");
            int count=front.Draft.Count;front.AddCard(UnityEngine.Object.FindAnyObjectByType<EffectTester>().cardPool[0]);front.RemoveCard(UnityEngine.Object.FindAnyObjectByType<EffectTester>().cardPool[0]);front.clearButton.onClick.Invoke();front.nextButton.onClick.Invoke();
            Check(front.Draft.Count==count&&!front.SaveDeck(),"Direct collection mutation bypassed transition lock");
            front.Play();front.ChooseDeck();Preview(front,menu,collection);
            Time.timeScale=1;await Until(()=>menu.CurrentPhase==NativeMenuPresentation.Phase.Opening&&menu.TransitionTime>=.18f,"OPEN not reached");
            Time.timeScale=0;await Frame();Preview(front,menu,collection);float age=menu.TransitionTime;await Frame();Check(menu.TransitionTime==age,"Paused OPEN advanced");
            var opening=collection.LiveContent;
            Time.timeScale=1;await Until(()=>front.deckScreen.activeInHierarchy,"Collection never settled");await Frame();
            Check(opening!=null&&collection.LiveContent==opening,"Camera switch replaced the page");
            Check(!collection.PreviewVisible&&collection.backgroundRoot.activeInHierarchy&&!menu.menuRoot.activeInHierarchy,"Settled collection camera handoff failed");
            Check(Mathf.Abs(collection.sourceCamera.fieldOfView-20.7f)<.001f,"Desktop source FOV changed");
            front.NewDeck();
            front.AddCard(UnityEngine.Object.FindAnyObjectByType<EffectTester>().cardPool[0]);
            front.nextButton.onClick.Invoke();
            // Return in the same frame as the draft and page changes.
            front.ShowMenu();Time.timeScale=0;await Frame();Preview(front,menu,collection);await Frame();Preview(front,menu,collection);
            Time.timeScale=1;await Until(()=>menu.InputReady,"Return never settled");Check(!collection.worldRoot.activeInHierarchy&&collection.LiveContent==null,"Return retained collection content");
            // Cancel once in each entry phase, then cancel an active return. All
            // stale completions must remain inert and release world/camera ownership.
            foreach(var phase in new[]{NativeMenuPresentation.Phase.Loading,NativeMenuPresentation.Phase.DestinationReady,NativeMenuPresentation.Phase.Opening})
            {
                front.ChooseDeck();await Until(()=>menu.CurrentPhase==phase,"Cancellation phase missed");
                if(phase!=NativeMenuPresentation.Phase.Loading)
                {
                    Preview(front,menu,collection);
                    Check(!front.previousButton.interactable&&front.BrowsingDecks&&front.Draft.Count==0,"Opening reused page two or an unsaved draft");
                }
                front.ShowMenu();
                await Until(()=>menu.InputReady,"Canceled entry not ready");await Task.Delay(1600);
                Check(front.mainMenu.activeInHierarchy&&!front.deckScreen.activeSelf&&!front.tableSurface.activeSelf&&!collection.worldRoot.activeSelf&&collection.LiveContent==null,"Canceled entry leaked destination");
            }
            front.ChooseDeck();await Until(()=>front.deckScreen.activeInHierarchy,"Repeat collection failed");front.ShowMenu();
            front.ShowMenu();await Until(()=>menu.InputReady,"Repeated return failed");Check(!collection.worldRoot.activeSelf&&collection.LiveContent==null,"Repeated return leaked preview");
            front.ChooseDeck();await Until(()=>menu.CurrentPhase==NativeMenuPresentation.Phase.Opening,"Disable phase missed");
            front.gameObject.SetActive(false);await Frame();Check(!collection.worldRoot.activeInHierarchy&&!menu.menuRoot.activeInHierarchy&&collection.LiveContent==null,"Disabled frontend leaked detached source roots");front.ShowMenu();await Until(()=>menu.InputReady,"Re-enabled hub failed");
            Check(PlayerPrefs.HasKey(key)==had&&PlayerPrefs.GetString(key,"")==saved,"Handoffs changed saved deck bytes");
            return "Live cards, draft rows, arrow reset, same-page camera switch, LOADING/ready-delay/OPEN/return content order, pause, ignored loading camera/drawer, one source camera/box, hidden overlay/input, mutation gates, cancellation in all entry phases, repeated return, frontend disable cleanup and saved bytes passed at "+Screen.width+"x"+Screen.height;
        }
        finally{Time.timeScale=1;front.ShowMenu();await Until(()=>menu.InputReady,"Cleanup return failed");Time.timeScale=oldScale;}
    }
}
