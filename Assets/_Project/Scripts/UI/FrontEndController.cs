using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    public class FrontEndController : MonoBehaviour
    {
        const string SaveKey = "HearthClone.SelectedDeck.v1";
        const int PageSize = 8;
        public GameObject mainMenu, deckScreen, tableSurface;
        public Button playButton, chooseDeckButton, backButton, saveButton, clearButton, previousButton, nextButton, matchMenuButton;
        public Transform collectionGrid, selectedList;
        public DeckCollectionEntry collectionEntryPrefab;
        public DeckListEntry selectedEntryPrefab;
        public TMP_Text deckCount, pageLabel, deckHint, menuDeckLabel;
        public ScrollRect selectedScroll;
        EffectTester game;
        DeckSelection draft;
        List<CardData> savedDeck;
        List<CardData> collection;
        List<CardData> results;
        int page;
        bool initialized;
        bool leavingMenu,returningMenu;
        bool DeckInputReady=>initialized&&!leavingMenu&&!returningMenu&&deckScreen.activeInHierarchy;
        NativeCollectionPresentation CollectionPresentation=>deckScreen.GetComponent<NativeCollectionPresentation>();
        int transitionVersion;
        public bool HasCustomDeck => savedDeck != null;
        public IReadOnlyList<CardData> SavedDeck => savedDeck?.AsReadOnly();
        public DeckSelection Draft => draft;
        public int ClassFilter { get; private set; } = -1;
        public int ManaFilter { get; private set; } = -1;
        public string SearchFilter { get; private set; } = "";
        public int ResultCount => results?.Count ?? 0;
        [Serializable] class Saved { public string[] cards; }

        public void Initialize(EffectTester owner)
        {
            if(initialized)return;initialized=true;game=owner;
            collection=game.cardPool.Where(c=>c!=null).OrderBy(c=>c.manaCost).ThenBy(c=>c.cardName,StringComparer.Ordinal).ToList();
            results=collection;
            draft=new DeckSelection(collection,game.copiesPerCard);
            LoadDeck();
            playButton.onClick.AddListener(Play);
            chooseDeckButton.onClick.AddListener(ChooseDeck);
            backButton.onClick.AddListener(ShowMenu);
            saveButton.onClick.AddListener(()=>SaveDeck());
            clearButton.onClick.AddListener(()=>{if(DeckInputReady){draft.Clear();Render();}});
            previousButton.onClick.AddListener(()=>{if(DeckInputReady){page=Math.Max(0,page-1);RenderLibrary();}});
            nextButton.onClick.AddListener(()=>{if(DeckInputReady&&(page+1)*PageSize<ResultCount){page++;RenderLibrary();}});
            matchMenuButton.onClick.AddListener(ShowMenu);
            selectedScroll.onValueChanged.AddListener(_=>CollectionPresentation?.RefreshTray());
            ShowMenu();
        }
        public void ShowMenu()
        {
            // Both directions invalidate stale destination callbacks. Retain source
            // collection geometry until the closing box has finished, as SceneMgr does.
            int version=++transitionVersion;leavingMenu=false;
            bool fromCollection=deckScreen.activeInHierarchy;
            var menu=mainMenu.GetComponent<NativeMenuPresentation>();var native=CollectionPresentation;
            menu?.CancelTransition();
            tableSurface.SetActive(false); game.CancelPendingInput();game.ResetPresentation();
            gameObject.SetActive(true);
            if(fromCollection)native?.BeginPreview();else native?.EndPreview();
            deckScreen.SetActive(false);mainMenu.SetActive(true);returningMenu=fromCollection;
            menuDeckLabel.text=savedDeck==null?"Random deck - 30 cards":"Your chosen deck - 30 cards";
            if(fromCollection&&menu!=null)
                menu.ReturnToHub(()=>{if(version==transitionVersion){returningMenu=false;native?.EndPreview();}});
            else{returningMenu=false;native?.EndPreview();}
        }
        void OnDisable()
        {transitionVersion++;leavingMenu=false;returningMenu=false;CollectionPresentation?.EndPreview();}
        public void Play()
        {
            LeaveMenu(()=>
            {
                tableSurface.SetActive(true);
                if(game.StartNewGame(savedDeck)){gameObject.SetActive(false);}
                else{tableSurface.SetActive(false);ShowMenu();}
            });
        }
        public void ChooseDeck()
        {
            LeaveMenu(()=>
            {mainMenu.SetActive(false);deckScreen.SetActive(true);},()=>
            {
                // Prepare data, layout and source arrows before notifying the box
                // that its destination is ready. No frame exposes overlay/input.
                SetFilters(-1,-1,"");
                deckScreen.SetActive(true);draft.Clear();
                if(savedDeck!=null)foreach(var card in savedDeck)draft.Add(card);
                selectedScroll.verticalNormalizedPosition=1;Render();
                CollectionPresentation?.BeginPreview();deckScreen.SetActive(false);
            });
        }
        void LeaveMenu(Action completed,Action prepareDestination=null)
        {
            if(!initialized||leavingMenu||returningMenu||!mainMenu.activeInHierarchy)return;
            var presentation=mainMenu.GetComponent<NativeMenuPresentation>();
            if(presentation!=null&&!presentation.InputReady)return;
            int version=++transitionVersion;leavingMenu=true;
            Action finish=()=>
            {
                if(!leavingMenu||version!=transitionVersion||!mainMenu.activeInHierarchy)return;
                leavingMenu=false;completed();
            };
            if(presentation==null){prepareDestination?.Invoke();finish();}
            else if(!presentation.TryLeave(finish,prepareDestination)&&version==transitionVersion)leavingMenu=false;
        }
        public void AddCard(CardData card){if(DeckInputReady&&draft.Add(card))Render();}
        public void RemoveCard(CardData card){if(DeckInputReady&&draft.Remove(card))Render();}
        public bool SaveDeck()
        {
            if(!DeckInputReady||!DeckSelection.IsValid(draft.Cards,collection,game.copiesPerCard))return false;
            savedDeck=draft.Copy();
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(new Saved{cards=savedDeck.Select(c=>c.name).ToArray()}));PlayerPrefs.Save();
            ShowMenu();return true;
        }
        void LoadDeck()
        {
            try
            {
                if(!PlayerPrefs.HasKey(SaveKey))return;
                var saved=JsonUtility.FromJson<Saved>(PlayerPrefs.GetString(SaveKey));
                if(saved?.cards==null)return;
                var byName=collection.ToDictionary(c=>c.name,StringComparer.Ordinal);
                var loaded=new List<CardData>();
                foreach(var id in saved.cards){if(id==null||!byName.TryGetValue(id,out var card))return;loaded.Add(card);}
                if(DeckSelection.IsValid(loaded,collection,game.copiesPerCard))savedDeck=loaded;
            }
            catch(ArgumentException){savedDeck=null;}
        }
        static void Clear(Transform parent)
        {
            // Destroy is deferred. Detach retired rows before the visual copy is
            // built so a batch edit cannot duplicate every intermediate deck.
            for(int i=parent.childCount-1;i>=0;i--)
            {
                var child=parent.GetChild(i);
                child.gameObject.SetActive(false);
                child.SetParent(null,false);
                Destroy(child.gameObject);
            }
        }
        void Render()
        {
            RenderLibrary();Clear(selectedList);
            foreach(var group in draft.Cards.GroupBy(c=>c).OrderBy(g=>g.Key.manaCost).ThenBy(g=>g.Key.cardName,StringComparer.Ordinal))
            {
                var card=group.Key;var row=Instantiate(selectedEntryPrefab,selectedList);
                row.cardName.text=card.cardName;row.mana.text=card.manaCost.ToString();row.quantity.text="x"+group.Count();row.artwork.sprite=card.artwork;
                row.button.onClick.AddListener(()=>RemoveCard(card));
            }
            deckCount.text=draft.Count+" / 30";saveButton.interactable=draft.Complete;
            deckHint.text=draft.Complete?"Deck complete. Save it to play.":"Click a card to add it. Click a deck row to remove a copy.";
        }
        // Indices follow the recovered class tabs. Only the collectible IDs
        // identified in Current-card-parity-source.md have known classes.
        // Unmapped prototypes remain visible under All.
        static int CollectionClass(CardData card) => card.sourceCardId switch
        {
            "CS2_024" or "CS2_025" or "CS2_028" or "CS2_029" or
                "CS2_032" or "EX1_275" or "RLK_843" => 4, // Mage
            "CS2_231" or "EX1_405" or "CS2_125" or "CS2_124" => 11, // Neutral
            _ => -1
        };

        public int ClassCount(int index)
        {
            if(collection==null)return 0;
            return index==-1?collection.Count:collection.Count(card=>CollectionClass(card)==index);
        }

        public void FilterCollection(int classIndex,int mana,string query)
        {
            if(!DeckInputReady||classIndex < -1||classIndex > 11||mana < -1||mana > 7)return;
            query??="";
            if(classIndex==ClassFilter&&mana==ManaFilter&&query==SearchFilter)return;
            SetFilters(classIndex,mana,query);
            RenderLibrary();
        }

        void SetFilters(int classIndex,int mana,string query)
        {
            ClassFilter=classIndex;
            ManaFilter=mana;
            SearchFilter=query;
            page=0;
            // Filtering only affects the book. Draft limits and saved decks
            // continue to use the complete pool, including hidden cards.
            string term=query.Trim();
            results=collection.Where(card=>
                (classIndex==-1||CollectionClass(card)==classIndex)&&
                (mana==-1||Math.Min(7,card.manaCost)==mana)&&
                (term.Length==0||MatchesSearch(card,term))).ToList();
        }

        static bool MatchesSearch(CardData card,string term)
        {
            if((card.cardName??"").IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0)return true;
            // Match the visible rules text even across a bold keyword or line break.
            string rules=(card.description??"").Replace("<b>","").Replace("</b>","").Replace('\n',' ');
            return rules.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0;
        }

        void RenderLibrary()
        {
            Clear(collectionGrid);
            foreach(var card in results.Skip(page*PageSize).Take(PageSize))
            {
                var entry=Instantiate(collectionEntryPrefab,collectionGrid);
                entry.view.SetCard(new CardInstance(card),canDragPredicate:()=>false);
                entry.view.button.onClick.AddListener(()=>AddCard(card));
                entry.view.button.interactable=draft.CanAdd(card);
                entry.copies.text="x"+(game.copiesPerCard-draft.CountOf(card));
            }
            pageLabel.text="Page "+(page+1)+" / "+Math.Max(1,(ResultCount+PageSize-1)/PageSize);
            previousButton.interactable=page>0;nextButton.interactable=(page+1)*PageSize<ResultCount;
            CollectionPresentation?.InvalidateContent();
        }
    }
}
