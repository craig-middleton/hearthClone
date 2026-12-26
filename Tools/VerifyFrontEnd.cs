using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public static class VerifyFrontEnd
{
    static void Check(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    static async Task Frame(){int n=Time.frameCount;var timer=System.Diagnostics.Stopwatch.StartNew();while(n==Time.frameCount){if(timer.Elapsed.TotalSeconds>10)throw new Exception("No game frame");await Task.Delay(30);}}
        static async Task Until(Func<bool> condition,string message)
        {
            var timer=System.Diagnostics.Stopwatch.StartNew();
            while(!condition()){if(timer.Elapsed.TotalSeconds>20)throw new Exception(message);await Frame();}
        }
    static void Click(UnityEngine.UI.Button button)=>ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
    public static Task<string[]> Main() => Run(new Dictionary<string, string>());

    static async Task DeactivateCollection(FrontEndController ui)
    {
        // Populate both the visible page and the spare page under DeckScreen.
        Click(ui.nextButton);
        await Frame();
        var entries = ui.deckScreen.GetComponentsInChildren<DeckCollectionEntry>(true);
        var native = ui.deckScreen.GetComponent<NativeCollectionPresentation>();
        Check(entries.Any(e => e.gameObject.activeInHierarchy) &&
            entries.Any(e => !e.gameObject.activeSelf && e.transform.parent == ui.deckScreen.transform) &&
            native.LiveContent != null, "Expected visible and cached cards before deactivation");

        // Direct shutdown skips the normal closing preview. Unity logs invalid
        // parenting here without throwing an exception or failing the exit code.
        string error = null;
        void Capture(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                error ??= message;
        }
        Application.logMessageReceived += Capture;
        try
        {
            ui.deckScreen.SetActive(false);
            await Frame();
        }
        finally { Application.logMessageReceived -= Capture; }
        Check(error == null, "Collection deactivation logged " + error);
        Check(entries.All(e => e == null) && native.LiveContent == null && ui.collectionGrid.childCount == 0,
            "Closing the collection retained cards or projected content");
        ui.ShowMenu();
        await MatchReadiness.MenuReady(ui);
    }

    public static async Task<string[]> Run(Dictionary<string, string> preferences)
    {
        if(!EditorApplication.isPlaying)throw new Exception("Play mode required");
        const string key = DeckArchive.CurrentKey;
        var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var ui=e.frontEnd;
        var oldFirst=e.startingPlayer;bool oldManual=e.manualControlMode;
        return await ui.VerifyWithDeckPreferences(preferences, async reload =>
        {
            try
            {
                return await Verify(reload);
            }
            finally
            {
                if(e!=null){e.startingPlayer=oldFirst;e.manualControlMode=oldManual;}
            }
        });

        async Task<string[]> Verify(Action reload)
        {
            // Deck editing/composition is independent of random first-player selection.
            // Freeze only this fixture's opening choice; flow parity covers both sides.
            e.startingPlayer=StartingPlayerSelection.PlayerOne;e.manualControlMode=true;
            Check(ui.mainMenu.activeInHierarchy&&!ui.tableSurface.activeSelf,"Project must start at its menu");
            // Original TheBox intro intentionally disables its buttons while opening.
            await MatchReadiness.MenuReady(ui);
            var menu=ui.mainMenu.GetComponent<NativeMenuPresentation>();
            if(menu!=null)
            {
                // Public action calls must obey the same source transition lock
                // as actual pointer clicks, including conflicting destinations.
                ui.ChooseDeck();ui.Play();ui.ChooseDeck();
                await Until(()=>ui.deckScreen.activeInHierarchy,"Choose Deck transition never completed");
                Check(!ui.tableSurface.activeSelf,"A conflicting direct Play call started a match");
                ui.ShowMenu();await MatchReadiness.MenuReady(ui);
                ui.Play();ui.ShowMenu();await MatchReadiness.MenuReady(ui);await Frame();
                Check(ui.mainMenu.activeInHierarchy&&!ui.deckScreen.activeSelf&&!ui.tableSurface.activeSelf,
                    "Canceled source transition changed screens or started a stale match");
            }
            Click(ui.chooseDeckButton);
            await Until(()=>ui.deckScreen.activeInHierarchy,"Collection screen did not follow source leave transition");
            int initial=ui.DeckCount;
            var original=ui.SavedDeck?.ToArray();
            Check(ui.BrowsingDecks&&!ui.SaveDeck()&&ui.Draft.Count==0,"Expected My Decks first");
            int index=Math.Min(initial,FrontEndController.DeckLimit-1);
            if(initial<FrontEndController.DeckLimit)ui.NewDeck();
            else {ui.EditDeck(index);ui.clearButton.onClick.Invoke();}
            await Frame();
            Check(ui.deckScreen.activeInHierarchy&&!ui.saveButton.interactable,"Empty deck can be saved");
            var card=ui.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>().First().view.Card.Data;
            for(int n=0;n<2;n++){var view=ui.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>().First(v=>v.view.Card.Data==card);Click(view.view.button);await Frame();}
            Check(ui.Draft.Count==2,"Library pointer clicks did not add copies");ui.AddCard(card);Check(ui.Draft.Count==2,"Third copy accepted");
            var firstRow=ui.selectedList.GetComponentsInChildren<DeckListEntry>().First();Click(firstRow.button);await Frame();Check(ui.Draft.Count==1,"Deck row does not remove one copy");
            var active = e.Database.ActiveCards;
            ui.clearButton.onClick.Invoke();
            foreach (var c in active.Take(DeckSelection.DeckSize / 2)) { ui.AddCard(c); ui.AddCard(c); }
            await Frame();
            Check(ui.Draft.Count==30&&ui.saveButton.interactable,"Valid 30-card deck is not saveable");
            ui.AddCard(active.Last());Check(ui.Draft.Count==30,"31st card accepted");
            var chosen=ui.Draft.Copy();Click(ui.saveButton);Check(ui.mainMenu.activeInHierarchy&&ui.HasCustomDeck,"Save did not return to menu");
            await MatchReadiness.MenuReady(ui);
            string persisted=preferences[key];
            reload();
            int expected=Math.Min(FrontEndController.DeckLimit,initial+1);
            Check(ui.DeckCount==expected,"Save overwrote another slot");
            Check(ui.SavedDeck!=null&&ui.SavedDeck.Count==30&&chosen.All(c=>ui.SavedDeck.Count(x=>x==c)==chosen.Count(x=>x==c)),"Saved deck did not reload with its exact composition");
            Check(preferences[key]==persisted,"Loading a chosen deck rewrote saved bytes");
            async Task Reopen()
            {
                Click(ui.chooseDeckButton);
                await Until(()=>ui.deckScreen.activeInHierarchy,"Browser failed to reopen");
                await Frame();
                Check(ui.BrowsingDecks&&ui.DeckCount==expected,"Lost deck slots");
            }
            await Reopen();
            await DeactivateCollection(ui);
            await Reopen();
            Check(ui.collectionGrid.childCount == 8 && preferences[key] == persisted,
                "Reopening after deactivation lost the first page or changed the saved deck");
            if(initial==1&&original!=null)
            {
                ui.EditDeck(0);
                Check(ui.Draft.Cards.SequenceEqual(original),"New Deck changed the existing deck");
                Click(ui.backButton);await Frame();
            }
            ui.EditDeck(index);
            Check(ui.Draft.Cards.SequenceEqual(chosen),"Reopened wrong tile");
            var replacement=active.First(c=>!chosen.Contains(c));
            ui.RemoveCard(chosen[0]);ui.AddCard(replacement);
            chosen=ui.Draft.Copy();
            Click(ui.saveButton);await MatchReadiness.MenuReady(ui);
            reload();
            Check(ui.DeckCount==expected&&ui.SavedDeck.SequenceEqual(chosen),"Edit duplicated or lost a slot");
            if(initial==1&&original!=null)
            {
                await Reopen();
                ui.EditDeck(0);
                Check(ui.Draft.Cards.SequenceEqual(original),"Editing a second deck changed the first");
                Click(ui.saveButton);await MatchReadiness.MenuReady(ui);reload();
                Check(ui.SavedDeck.SequenceEqual(original)&&ui.DeckCount==expected,"Failed to select the earlier deck");
                await Reopen();ui.EditDeck(index);
                Check(ui.Draft.Cards.SequenceEqual(chosen),"Changing selection reordered the browser");
                Click(ui.saveButton);await MatchReadiness.MenuReady(ui);reload();
            }
            Check(!e.StartNewGame(chosen.Take(29).ToList()),"Match accepts 29-card custom deck");
            await MatchReadiness.Begin(e);
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var hand=(PlayerHand)typeof(EffectTester).GetField("playerOneHand",flags).GetValue(e);
            var actual=hand.Deck.Concat(hand.Hand).Select(c=>c.Data).ToArray();
            Check(actual.Length==30&&chosen.All(c=>actual.Count(x=>x==c)==chosen.Count(x=>x==c)),"Chosen composition was not used in the real match");
            Check(hand.Hand.Count==4&&e.faceView.Player.Health==30,"New match did not start normally");
            await MatchReadiness.Open(e);
            Check(e.faceView.Player.Health==30&&e.mulliganPanel.gameObject.activeSelf,"Play from menu reused a stale match");
            return new[]{"Menu opens first; source transition gates direct/conflicting actions and reset cancels stale destinations", "Empty/29-card decks rejected; collection clicks add copies; third copies/31st card blocked; deck rows remove one", "New Deck, edit, stable slots and selection persist 30 IDs without load rewriting; Play uses exact composition and completes the normal opening", "Returning to menu then Play creates a new game; fixture uses disposable preferences and restores the original deck selection"};
        }
    }
}
