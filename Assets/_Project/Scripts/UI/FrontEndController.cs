using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    public class FrontEndController : MonoBehaviour
    {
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
        public const int DeckLimit = DeckArchive.Limit;
        DeckArchive archive;
        int editing = -1;
        int randomPromptFrame = -1;
        (HeroKind one, HeroKind two)? heroChoice;
        internal bool ChoosingHeroes => heroChoice.HasValue;
        DeckArchive.RemovalReview review;
        int reviewFrame;
        internal bool ReviewingRemoval => review != null;
        internal bool CanCreateDeck => !archive.ReadOnly && DeckCount < DeckLimit && game.Database.CanBuildDeck(game.copiesPerCard);
        internal bool DeckAvailable(int index) => index >= 0 && index < DeckCount && archive[index] != null;
        bool HasBrowser => CollectionPresentation!=null&&CollectionPresentation.deckTiles!=null;
        public bool BrowsingDecks { get; private set; }
        public int DeckCount => archive?.Count ?? 0;
        public static string DeckName(int index) => index == 0 ? "Mage Deck" : "Mage Deck " + (index + 1);
        List<CardData> catalogue;
        List<CardData> collection;
        List<CardData> results;
        int page;
        // Active entries come first, followed by at most one page of recent cards.
        // Each entry keeps its own CardData and one click listener for its lifetime.
        readonly List<DeckCollectionEntry> entries = new();
        readonly Dictionary<CardData, DeckListEntry> rows = new();
        internal IReadOnlyList<DeckCollectionEntry> LibraryEntries => entries;
        bool initialized;
        bool leavingMenu,returningMenu;
        bool DeckInputReady=>initialized&&!leavingMenu&&!returningMenu&&deckScreen.activeInHierarchy;
        NativeCollectionPresentation CollectionPresentation=>deckScreen.GetComponent<NativeCollectionPresentation>();
        int transitionVersion;
        public bool HasCustomDeck => SavedDeck != null;
        public IReadOnlyList<CardData> SavedDeck => archive?.Selected;
        public DeckSelection Draft => draft;
        public int ClassFilter { get; private set; } = -1;
        public int ManaFilter { get; private set; } = -1;
        public string SearchFilter { get; private set; } = "";
        public int ResultCount => results?.Count ?? 0;

        public void Initialize(EffectTester owner)
        {
            if(initialized)return;initialized=true;game=owner;
            catalogue = game.Database.Cards.OrderBy(c => c.manaCost).ThenBy(c => c.cardName, StringComparer.Ordinal).ToList();
            collection = catalogue.Where(game.Database.IsActive).ToList();
            results = collection;
            draft = new DeckSelection(game.Database, game.copiesPerCard);
            LoadDeck();
            playButton.onClick.AddListener(Play);
            chooseDeckButton.onClick.AddListener(ChooseDeck);
            backButton.onClick.AddListener(()=>
            {
                if(!DeckInputReady)return;
                if (ReviewingRemoval) { CancelReview(); return; }
                if(BrowsingDecks||!HasBrowser)ShowMenu();
                else BrowseDecks();
            });
            // Confirmation uses a different button. Double-clicking Save cannot
            // confirm an unseen list of retired cards.
            saveButton.onClick.AddListener(() =>
            {
                if (!DeckInputReady) return;
                if (ReviewingRemoval) CancelReview();
                else SaveDeck();
            });
            clearButton.onClick.AddListener(() =>
            {
                if (!DeckInputReady || BrowsingDecks) return;
                if (ReviewingRemoval)
                {
                    if (Time.frameCount > reviewFrame) PersistDraft(review);
                    return;
                }
                draft.Clear();
                RefreshDraft();
            });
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
            heroChoice = null;
            menu?.CancelTransition();
            tableSurface.SetActive(false); game.CancelPendingInput();game.ResetPresentation();
            gameObject.SetActive(true);
            if(fromCollection)native?.BeginPreview();else native?.EndPreview();
            deckScreen.SetActive(false);mainMenu.SetActive(true);returningMenu=fromCollection;
            review = null;
            ResetDeckPrompt();
            if(fromCollection&&menu!=null)
                menu.ReturnToHub(()=>{if(version==transitionVersion){returningMenu=false;native?.EndPreview();}});
            else{returningMenu=false;native?.EndPreview();}
        }
        void ResetDeckPrompt()
        {
            randomPromptFrame = -1;
            menuDeckLabel.text = HasCustomDeck ? "Your chosen deck - 30 cards" : "Random deck - 30 cards";
            if (archive.SelectionUnavailable)
                menuDeckLabel.text = archive.ReadOnly ? "Unsupported deck save. Read only." : "Deck unavailable. Check My Collection.";
            mainMenu.GetComponent<NativeMenuPresentation>()?.SetDeckWarning(archive.SelectionUnavailable);
        }
        internal void ChooseHeroes()
        {
            if (!CanLeaveMenu() || ChoosingHeroes || !game.CanStartMatch(SavedDeck, game.playerOneHero, game.playerTwoHero)) return;
            SetHeroChoice((game.playerOneHero, game.playerTwoHero));
        }
        internal void ChangeHero(bool opponent)
        {
            if (!CanLeaveMenu() || !heroChoice.HasValue) return;
            var (one, two) = heroChoice.Value;
            static HeroKind Other(HeroKind hero) => hero == HeroKind.Jaina ? HeroKind.Garrosh : HeroKind.Jaina;
            SetHeroChoice(opponent ? (one, Other(two)) : (Other(one), two));
        }
        internal void BackFromHeroes()
        {
            if (CanLeaveMenu() && ChoosingHeroes) SetHeroChoice(null);
        }
        void SetHeroChoice((HeroKind one, HeroKind two)? choice)
        {
            heroChoice = choice;
            ResetDeckPrompt();
            var menu = mainMenu.GetComponent<NativeMenuPresentation>();
            if (choice.HasValue) menu.SetHeroLabels(choice.Value.one, choice.Value.two, game.manualControlMode);
            menu.RefreshLayout();
        }
        void OnDisable()
        {
            transitionVersion++;
            heroChoice = null;
            randomPromptFrame = -1;
            leavingMenu = returningMenu = false;
            review = null;
            CollectionPresentation?.EndPreview();
        }
        void PromptRandomDeck()
        {
            menuDeckLabel.text = "Press Play again for a random deck.";
            randomPromptFrame = Time.frameCount;
        }

        public void Play()
        {
            if (!CanLeaveMenu()) return;
            var (one, two) = heroChoice ?? (game.playerOneHero, game.playerTwoHero);
            var saved = SavedDeck;
            if (!game.CanStartMatch(saved, one, two)) return;
            if (archive.SelectionUnavailable)
            {
                if (randomPromptFrame < 0) PromptRandomDeck();
                if (randomPromptFrame == Time.frameCount) return;
            }
            // Freeze the accepted choices before the doors move. A null deck
            // explicitly requests random cards, including on Play Again.
            var deck = saved?.ToArray();
            LeaveMenu(()=>
            {
                tableSurface.SetActive(true);
                if(game.StartMatch(deck, one, two)){gameObject.SetActive(false);}
                else{tableSurface.SetActive(false);ShowMenu();}
            });
        }
        public void ChooseDeck()
        {
            if (ChoosingHeroes) return;
            LeaveMenu(()=>
            {mainMenu.SetActive(false);deckScreen.SetActive(true);},()=>
            {
                // Prepare data, layout and source arrows before notifying the box
                // that its destination is ready. No frame exposes overlay/input.
                SetFilters(-1,-1,"");
                deckScreen.SetActive(true);
                if(HasBrowser)BrowseDecks();
                else EditDraft(archive.SelectedIndex);
                CollectionPresentation?.BeginPreview();deckScreen.SetActive(false);
            });
        }
        bool CanLeaveMenu() => initialized && isActiveAndEnabled && !leavingMenu && !returningMenu && mainMenu.activeInHierarchy &&
            (mainMenu.GetComponent<NativeMenuPresentation>()?.InputReady ?? true);

        void LeaveMenu(Action completed,Action prepareDestination=null)
        {
            if (!CanLeaveMenu()) return;
            randomPromptFrame = -1;
            var presentation=mainMenu.GetComponent<NativeMenuPresentation>();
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
            if(!DeckInputReady||!BrowsingDecks||!DeckAvailable(index))return;
            EditDraft(index);
        }

        public void NewDeck()
        {
            if(!DeckInputReady||!BrowsingDecks||!CanCreateDeck)return;
            EditDraft(-1);
        }

        void EditDraft(int index,CardData first=null)
        {
            var next = new DeckSelection(game.Database, game.copiesPerCard);
            if (index >= 0 && !next.TryRestore(archive[index])) return;
            if (first != null && !next.Add(first)) return;
            draft = next;
            BrowsingDecks = false;
            editing = index;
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
            if(!DeckInputReady||ReviewingRemoval||!draft.CanAdd(card))return;
            if(BrowsingDecks)
            {
                if(!CanCreateDeck)return;
                EditDraft(-1,card);
            }
            else if(draft.Add(card))RefreshDraft();
        }

        public void RemoveCard(CardData card){if(DeckInputReady&&!BrowsingDecks&&!ReviewingRemoval&&draft.Remove(card))RefreshDraft();}

        public bool SaveDeck()
        {
            if (!DeckInputReady || BrowsingDecks || ReviewingRemoval || archive.ReadOnly || !draft.Complete) return false;
            if (editing < 0 && !CanCreateDeck) return false;
            if (editing >= 0)
            {
                var pending = archive.ReviewRemoval(editing, draft.Cards);
                if (pending != null)
                {
                    if (!HasBrowser) return false; // No visible review surface.
                    review = pending;
                    reviewFrame = Time.frameCount;
                    ResetTray();
                    return false;
                }
            }
            return PersistDraft(null);
        }

        void CancelReview()
        {
            review = null;
            ResetTray();
        }

        bool PersistDraft(DeckArchive.RemovalReview confirmed)
        {
            bool saved;
            try
            {
                saved = archive.Save(editing < 0 ? DeckCount : editing, draft.Cards, confirmed);
            }
            catch (PlayerPrefsException error)
            {
                Debug.LogWarning("Could not persist deck: " + error.Message, this);
                saved = false;
            }
            if (saved)
            {
                ShowMenu();
                return true;
            }
            if (ReviewingRemoval) CancelReview();
            // Keep the draft open on failure. The projected collection copies this label.
            saveButton.GetComponentInChildren<TMP_Text>().text = "Save failed";
            CollectionPresentation?.InvalidateContent();
            return false;
        }

#if UNITY_EDITOR
        Dictionary<string, string> verificationPreferences;

        // Keep the override local to this controller and alive across awaited UI work.
        public async System.Threading.Tasks.Task<T> VerifyWithDeckPreferences<T>(
            Dictionary<string, string> preferences, Func<Action, System.Threading.Tasks.Task<T>> verify)
        {
            if (!initialized || ChoosingHeroes || !mainMenu.activeInHierarchy || tableSurface.activeSelf ||
                leavingMenu || returningMenu || verificationPreferences != null)
                throw new InvalidOperationException("Deck verification requires an idle main menu.");

            var previousArchive = archive;
            bool previousConfirmRandom = randomPromptFrame >= 0;
            var previousDraft = draft;
            int previousEditing = editing;
            bool previousBrowsing = BrowsingDecks;

            verificationPreferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
            try
            {
                draft = new DeckSelection(game.Database, game.copiesPerCard);
                LoadDeck();
                ShowMenu();
                return await verify(LoadDeck);
            }
            finally
            {
                archive = previousArchive;
                draft = previousDraft;
                editing = previousEditing;
                BrowsingDecks = previousBrowsing;
                try
                {
                    if (this != null && mainMenu != null && game != null)
                    {
                        ShowMenu();
                        if (previousConfirmRandom) PromptRandomDeck();
                    }
                }
                finally
                {
                    verificationPreferences = null;
                }
            }
        }
#endif

        string ReadDeckPreference(string key)
        {
#if UNITY_EDITOR
            if (verificationPreferences != null)
                return verificationPreferences.TryGetValue(key, out var value) ? value : null;
#endif
            return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
        }

        void WriteDeckPreference(string key, string payload)
        {
#if UNITY_EDITOR
            if (verificationPreferences != null)
            {
                verificationPreferences[key] = payload;
                return;
            }
#endif
            PlayerPrefs.SetString(key, payload);
            PlayerPrefs.Save();
        }

        void LoadDeck()
        {
            archive = new DeckArchive(game.Database, game.copiesPerCard, ReadDeckPreference, WriteDeckPreference);
        }

        static void Retire(Transform child)
        {
            // Destroy is deferred. A second edit this frame must see only live rows.
            child.gameObject.SetActive(false);
            child.SetParent(null,false);
            Destroy(child.gameObject);
        }

        internal void ReleaseLibrary()
        {
            // The whole library is closing. Cached entries can be direct children
            // of DeckScreen while Unity is disabling it. Retire would reparent
            // them during that callback. Leave them in place for deferred destruction.
            foreach (var entry in entries)
                if (entry != null) Destroy(entry.gameObject);
            entries.Clear();
        }

        void Render()
        {
            RenderLibrary();
            rows.Clear();
            for (int i = selectedList.childCount - 1; i >= 0; i--)
                Retire(selectedList.GetChild(i));
            CollectionPresentation?.InvalidateContent();
            if (BrowsingDecks)
            {
                UpdateButtons();
                deckCount.text=DeckCount+"/"+DeckLimit;
                deckHint.text="Choose a deck or start a new one.";
                CollectionPresentation.BuildDeckBrowser();
                return;
            }
            RefreshDraft();
        }

        void UpdateButtons()
        {
            clearButton.interactable = !BrowsingDecks && draft.Count > 0;
            saveButton.interactable = !archive.ReadOnly && !BrowsingDecks && draft.Complete && game.Database.ActiveCards.Count > 0;
            saveButton.GetComponentInChildren<TMP_Text>().text = ReviewingRemoval ? "Cancel" : archive.ReadOnly ? "Read only" : "Save Deck";
        }

        void RefreshDraft()
        {
            UpdateButtons();
            // The tray includes saved cards which are absent from every book filter.
            // Review reuses these scrollable rows for the exact losses only.
            int index = 0;
            foreach (var card in catalogue)
            {
                int count = ReviewingRemoval ? review.Removed.Count(c => c == card) : draft.CountOf(card);
                if (count == 0)
                {
                    if (rows.Remove(card, out var removed)) Retire(removed.transform);
                    continue;
                }
                if (!rows.TryGetValue(card, out var row))
                {
                    row = Instantiate(selectedEntryPrefab, selectedList);
                    rows.Add(card, row);
                    row.cardName.text = card.cardName;
                    row.mana.text = card.manaCost.ToString();
                    row.artwork.sprite = card.artwork;
                    row.button.interactable = !ReviewingRemoval;
                    if (!ReviewingRemoval) row.button.onClick.AddListener(() => RemoveCard(card));
                    row.transform.SetSiblingIndex(index);
                }
                row.quantity.text = "x" + count;
                index++;
            }
            deckCount.text = ReviewingRemoval ? review.Removed.Count.ToString() : draft.Count + " / 30";
            deckHint.text=draft.Complete?"Deck complete. Save it to play.":"Click a card to add it. Click a deck row to remove a copy.";
            // Reaching or leaving thirty affects every visible add button.
            foreach (var entry in entries)
                if (entry.gameObject.activeSelf) UpdateAvailability(entry);
            CollectionPresentation?.InvalidateDraft();
        }

        void UpdateAvailability(DeckCollectionEntry entry)
        {
            var card = entry.view.Card.Data;
            entry.view.button.interactable = !ReviewingRemoval && (BrowsingDecks ? CanCreateDeck && game.Database.IsActive(card) : draft.CanAdd(card));
            entry.copies.text = "x" + (game.copiesPerCard - draft.CountOf(card));
        }

        internal CardPrint PrintFor(CardData card) => game.Database.PrintFor(card);

        bool MatchesClass(CardData card, int tab) =>
            tab == -1 || NativeCollectionBook.MatchesClass(tab, PrintFor(card).cardClass);

        public int ClassCount(int index)
        {
            if(collection==null)return 0;
            return index==-1?collection.Count:collection.Count(card=>MatchesClass(card,index));
        }

        public void FilterCollection(int classIndex,int mana,string query)
        {
            if(!DeckInputReady||classIndex < -1||classIndex >= NativeCollectionBook.ClassCount||mana < -1||mana > 7)return;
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
            // Search and class tabs operate only on the active book.
            string term=query.Trim();
            results=collection.Where(card=>
                MatchesClass(card,classIndex)&&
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
            int visible = 0;
            foreach (var card in results.Skip(page * PageSize).Take(PageSize))
            {
                int found = entries.FindIndex(visible, e => e.view.Card.Data == card);
                DeckCollectionEntry entry;
                if (found < 0)
                {
                    entry = Instantiate(collectionEntryPrefab, collectionGrid);
                    entry.view.SetCard(new CardInstance(card), canDragPredicate: () => false);
                    entry.view.button.onClick.AddListener(() => AddCard(card));
                }
                else
                {
                    entry = entries[found];
                    entries.RemoveAt(found);
                    if (entry.transform.parent != collectionGrid)
                        entry.transform.SetParent(collectionGrid, false);
                    entry.gameObject.SetActive(true);
                }
                entries.Insert(visible, entry);
                entry.transform.SetSiblingIndex(visible++);
                UpdateAvailability(entry);
            }
            for (int i = entries.Count - 1; i >= visible; i--)
            {
                var entry = entries[i];
                if (i >= visible + PageSize)
                {
                    if (entry.Projection != null) Retire(entry.Projection.transform);
                    Retire(entry.transform);
                    entries.RemoveAt(i);
                }
                else if (entry.gameObject.activeSelf)
                {
                    entry.gameObject.SetActive(false);
                    entry.transform.SetParent(deckScreen.transform, false);
                    if (entry.Projection != null) entry.Projection.gameObject.SetActive(false);
                }
            }
            pageLabel.text="Page "+(page+1)+" / "+Math.Max(1,(ResultCount+PageSize-1)/PageSize);
            previousButton.interactable=page>0;nextButton.interactable=(page+1)*PageSize<ResultCount;
            CollectionPresentation?.InvalidateLibrary();
        }
    }
}
