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
        const string RecoveryKey = SaveKey + ".recovery";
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
        public const int DeckLimit = 27;
        readonly List<List<CardData>> decks = new();
        List<CardData> savedDeck;
        int editing = -1;
        string unreadableSave;
        bool HasBrowser => CollectionPresentation!=null&&CollectionPresentation.deckTiles!=null;
        public bool BrowsingDecks { get; private set; }
        public int DeckCount => decks.Count;
        public static string DeckName(int index) => index == 0 ? "Mage Deck" : "Mage Deck " + (index + 1);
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
        // Keep the active 30 IDs at the original v1 location. A one-deck
        // save has no other slots and defaults to position zero.
        [Serializable] class Slot { public string[] cards; }
        [Serializable] class Saved : Slot
        {
            public int selected;
            public Slot[] others;
        }

        public void Initialize(EffectTester owner)
        {
            if(initialized)return;initialized=true;game=owner;
            collection=game.cardPool.Where(c=>c!=null).OrderBy(c=>c.manaCost).ThenBy(c=>c.cardName,StringComparer.Ordinal).ToList();
            results=collection;
            draft=new DeckSelection(collection,game.copiesPerCard);
            LoadDeck();
            playButton.onClick.AddListener(Play);
            chooseDeckButton.onClick.AddListener(ChooseDeck);
            backButton.onClick.AddListener(()=>
            {
                if(!DeckInputReady)return;
                if(BrowsingDecks||!HasBrowser)ShowMenu();
                else BrowseDecks();
            });
            saveButton.onClick.AddListener(()=>SaveDeck());
            clearButton.onClick.AddListener(()=>{if(DeckInputReady&&!BrowsingDecks){draft.Clear();Render();}});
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
                deckScreen.SetActive(true);
                if(HasBrowser)BrowseDecks();
                else EditDraft(decks.IndexOf(savedDeck));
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
        void BrowseDecks()
        {
            BrowsingDecks=true;
            editing=-1;
            draft.Clear();
            ResetTray();
        }

        public void EditDeck(int index)
        {
            if(!DeckInputReady||!BrowsingDecks||index<0||index>=decks.Count)return;
            EditDraft(index);
        }

        public void NewDeck()
        {
            if(!DeckInputReady||!BrowsingDecks||DeckCount>=DeckLimit)return;
            EditDraft(-1);
        }

        void EditDraft(int index,CardData first=null)
        {
            BrowsingDecks=false;
            editing=index;
            draft.Clear();
            if(index>=0)foreach(var card in decks[index])draft.Add(card);
            if(first!=null)draft.Add(first);
            ResetTray();
        }

        void ResetTray()
        {
            selectedScroll.StopMovement();
            selectedScroll.content.anchoredPosition=Vector2.zero;
            Render();
        }

        public void AddCard(CardData card)
        {
            if(!DeckInputReady||!draft.CanAdd(card))return;
            if(BrowsingDecks)
            {
                if(DeckCount>=DeckLimit)return;
                EditDraft(-1,card);
            }
            else if(draft.Add(card))Render();
        }

        public void RemoveCard(CardData card){if(DeckInputReady&&!BrowsingDecks&&draft.Remove(card))Render();}

        public bool SaveDeck()
        {
            if(!DeckInputReady||BrowsingDecks||!DeckSelection.IsValid(draft.Cards,collection,game.copiesPerCard))return false;
            int index=editing<0?DeckCount:editing;
            if(index>=DeckLimit)return false;
            var chosen=draft.Copy();
            string[] Ids(List<CardData> deck)=>deck.Select(c=>c.name).ToArray();
            var file=new Saved
            {
                cards=Ids(chosen), selected=index,
                others=decks.Where((_,i)=>i!=index).Select(d=>new Slot{cards=Ids(d)}).ToArray()
            };
            // Retain the exact payload if a removed card or malformed slot
            // prevented a complete load. Simply browsing never writes preferences.
            WriteDeckPreferences(JsonUtility.ToJson(file));
            unreadableSave=null;
            if(index==DeckCount)decks.Add(chosen);
            else decks[index]=chosen;
            savedDeck=chosen;
            ShowMenu();
            return true;
        }

#if UNITY_EDITOR
        Dictionary<string, string> verificationPreferences;

        // Keep the override local to this controller and alive across awaited UI work.
        public async System.Threading.Tasks.Task<T> VerifyWithDeckPreferences<T>(
            Dictionary<string, string> preferences, Func<Action, System.Threading.Tasks.Task<T>> verify)
        {
            if (!initialized || !mainMenu.activeInHierarchy || tableSurface.activeSelf ||
                leavingMenu || returningMenu || verificationPreferences != null)
                throw new InvalidOperationException("Deck verification requires an idle main menu.");

            var previousDecks = decks.ToArray();
            var previousSelection = savedDeck;
            var previousUnreadableSave = unreadableSave;
            var previousDraft = draft;
            int previousEditing = editing;
            bool previousBrowsing = BrowsingDecks;

            verificationPreferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
            try
            {
                draft = new DeckSelection(collection, game.copiesPerCard);
                LoadDeck();
                ShowMenu();
                return await verify(LoadDeck);
            }
            finally
            {
                decks.Clear();
                decks.AddRange(previousDecks);
                savedDeck = previousSelection;
                unreadableSave = previousUnreadableSave;
                draft = previousDraft;
                editing = previousEditing;
                BrowsingDecks = previousBrowsing;
                try
                {
                    if (this != null && mainMenu != null && game != null)
                        ShowMenu();
                }
                finally
                {
                    verificationPreferences = null;
                }
            }
        }
#endif

        string ReadDeckPreference()
        {
#if UNITY_EDITOR
            if (verificationPreferences != null)
                return verificationPreferences.TryGetValue(SaveKey, out var value) ? value : null;
#endif
            return PlayerPrefs.HasKey(SaveKey) ? PlayerPrefs.GetString(SaveKey) : null;
        }

        void WriteDeckPreferences(string payload)
        {
#if UNITY_EDITOR
            if (verificationPreferences != null)
            {
                if (unreadableSave != null)
                    verificationPreferences[RecoveryKey] = unreadableSave;
                verificationPreferences[SaveKey] = payload;
                return;
            }
#endif
            if (unreadableSave != null)
                PlayerPrefs.SetString(RecoveryKey, unreadableSave);
            PlayerPrefs.SetString(SaveKey, payload);
            PlayerPrefs.Save();
        }

        void LoadDeck()
        {
            decks.Clear();
            savedDeck=null;
            unreadableSave=null;
            unreadableSave=ReadDeckPreference();
            if(unreadableSave==null)return;
            Saved file;
            try{file=JsonUtility.FromJson<Saved>(unreadableSave);}
            catch(ArgumentException){return;}
            if(file?.cards==null)return;
            var byName=collection.ToDictionary(c=>c.name,StringComparer.Ordinal);
            List<CardData> Read(Slot slot)
            {
                if(slot?.cards?.Length!=DeckSelection.DeckSize)return null;
                var loaded=new List<CardData>();
                foreach(var id in slot.cards)
                {
                    if(id==null||!byName.TryGetValue(id,out var card))return null;
                    loaded.Add(card);
                }
                return DeckSelection.IsValid(loaded,collection,game.copiesPerCard)?loaded:null;
            }
            savedDeck=Read(file);
            foreach(var slot in file.others??Array.Empty<Slot>())
            {
                var deck=Read(slot);
                if(deck!=null)decks.Add(deck);
            }
            if(savedDeck!=null)
            {
                if(DeckCount==(file.others?.Length??0))unreadableSave=null;
                decks.Insert(Mathf.Clamp(file.selected,0,DeckCount),savedDeck);
            }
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
            RenderLibrary();
            Clear(selectedList);
            clearButton.interactable=!BrowsingDecks&&draft.Count>0;
            saveButton.interactable=!BrowsingDecks&&draft.Complete;
            if(BrowsingDecks)
            {
                deckCount.text=DeckCount+"/"+DeckLimit;
                deckHint.text="Choose a deck or start a new one.";
                CollectionPresentation.BuildDeckBrowser();
                return;
            }
            foreach(var group in draft.Cards.GroupBy(c=>c).OrderBy(g=>g.Key.manaCost).ThenBy(g=>g.Key.cardName,StringComparer.Ordinal))
            {
                var card=group.Key;var row=Instantiate(selectedEntryPrefab,selectedList);
                row.cardName.text=card.cardName;row.mana.text=card.manaCost.ToString();row.quantity.text="x"+group.Count();row.artwork.sprite=card.artwork;
                row.button.onClick.AddListener(()=>RemoveCard(card));
            }
            deckCount.text=draft.Count+" / 30";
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
                entry.view.button.interactable=BrowsingDecks?DeckCount<DeckLimit:draft.CanAdd(card);
                entry.copies.text="x"+(game.copiesPerCard-draft.CountOf(card));
            }
            pageLabel.text="Page "+(page+1)+" / "+Math.Max(1,(ResultCount+PageSize-1)/PageSize);
            previousButton.interactable=page>0;nextButton.interactable=(page+1)*PageSize<ResultCount;
            CollectionPresentation?.InvalidateContent();
        }
    }
}
