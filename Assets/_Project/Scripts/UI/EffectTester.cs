using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.AI;

namespace HearthstoneClone.UI
{
    public enum StartingPlayerSelection { Random, PlayerOne, PlayerTwo }
    public class EffectTester : MonoBehaviour
    {
        public const int StartingCardCount = DeckSelection.DeckSize;
        public FrontEndController frontEnd;
        public NativeOpeningSequence openingSequence;
        private bool openingCoinGranted;
        private List<CardData> selectedDeck;
        // The catalogue preserves published identities. The separate release
        // list supplies additions and random draws in authored order.
        public List<CardData> cardPool;
        [SerializeField] List<CardData> activeCardPool = new();
        CardDatabase database;
        public CardDatabase Database => database ??= new CardDatabase(cardPool, coinCard,
            frontEnd == null ? null : activeCardPool ?? new List<CardData>());
        public int copiesPerCard = 2;
        public CardData coinCard;
        public StartingPlayerSelection startingPlayer = StartingPlayerSelection.Random;
        public HeroKind playerOneHero = HeroKind.Jaina;
        public HeroKind playerTwoHero = HeroKind.Garrosh;
        private HeroAppearance jaina, garrosh;
        private Player secondPlayer;

        [Header("Testing")]
        public bool manualControlMode = false;

        public HandDisplay handDisplay;
        public HandDisplay opponentHandDisplay;
        public BoardDisplay boardDisplay;
        public BoardDisplay opponentBoardDisplay;
        public Button endTurnButton;
        public Button heroPowerButton;
        public Button opponentHeroPowerButton;
        public TargetingRibbon targetingRibbon;
        public BattleEffects battleEffects;
        private Player powerOwner;
        private int powerTurn;
        public bool PowerTargetPending => powerOwner != null;
        // Draws hide/block only their own live card. They must not lock End Turn,
        // powers or other hand cards; combat effects retain their existing action lock.
        private bool PresentationBusy => (battleEffects!=null&&battleEffects.IsBusy)||
            (openingSequence!=null&&openingSequence.IsBusy)||
            (areaSpellAnimator!=null&&areaSpellAnimator.IsBusy)||
            (handDisplay!=null&&handDisplay.drawPresentation!=null&&handDisplay.drawPresentation.IsOpeningBusy);
        public bool ActionEffectsBusy => PresentationBusy;
        [Header("Turn timer")]
        [Min(.1f)] public float turnDurationSeconds = 75;
        private readonly TurnClock turnClock = new TurnClock();
        private TurnManager timedTurnManager;
        private int timedTurnNumber;
        private bool expiredInputCancelled;
        private bool MatchPlayable => gameManager != null && !gameManager.GameOver &&
            mulliganController != null && mulliganController.MulliganComplete &&
            (frontEnd == null || frontEnd.tableSurface.activeInHierarchy);
        public bool TurnTimerActive => isActiveAndEnabled && MatchPlayable && turnClock.Active;
        public float TurnTimeRemaining => TurnTimerActive ? turnClock.RemainingSeconds : 0;
        public bool TurnTimeExpired => TurnTimerActive && turnClock.Expired;
        public int TimedTurnNumber => turnManager != null ? turnManager.TurnNumber : 0;
        public event System.Action TurnTimerElapsed;
        public event System.Action MatchReset;
        private bool InputBlocked => PresentationBusy || TurnTimeExpired ||
            (gameManager!=null&&gameManager.OpponentTurnPendingCompletion);
        public bool IsOpponentTurn => turnManager!=null&&turnManager.CurrentPlayer==playerTwo;
        // A temporary input lock is not a recommendation to end the turn.
        internal bool CanShowActionHints => MatchPlayable && !InputBlocked && !MinionTargetPending &&
            (!IsOpponentTurn || manualControlMode);
        public bool MinionTargetPending => minionTargeting?.Pending == true;
        internal bool CanChooseTarget(MinionTargeting source, PlayerHand hand) =>
            source == minionTargeting && TurnTimerActive && !InputBlocked && ActiveHand == hand &&
            (!IsOpponentTurn || manualControlMode);
        private PlayerHand ActiveHand => IsOpponentTurn ? playerTwoHand : playerOneHand;
        private bool CanHighlightCard(CardInstance card) => CanShowActionHints && ActiveHand.HasLegalPlay(card, context);

        public bool HasVisibleActions
        {
            get
            {
                if (!CanShowActionHints) return false;
                var hand = ActiveHand;
                var actor = hand.CorePlayer;
                if (gameManager.CanUseHeroPower(actor)) return true;
                foreach (var minion in actor.BoardMinions)
                    if (minion.CanAttack) return true;
                foreach (var card in hand.Hand)
                    if (hand.HasLegalPlay(card, context)) return true;
                return false;
            }
        }

        [Header("Face UI")]
        private int playerOneStartingDeckSize;
        public FaceView faceView;
        public FaceView opponentFaceView;

        [Header("Spell Animation")]
        public SpellAnimationSequencer spellAnimationSequencer;
        public AreaSpellAnimator areaSpellAnimator;

        [Header("Mulligan UI")]
        public Transform mulliganPanel;
        public GameObject cardViewPrefab;
        public Button confirmMulliganButton;

        [Header("Game Over UI")]
        public TMPro.TMP_Text gameOverText;
        public Button playAgainButton;

        [Header("Board Background")]
        public Image boardBackgroundImage;
        public List<Sprite> boardBackgrounds;
        public RandomBoardTheme boardThemes;

        [Header("Music")]
        public AudioSource musicSource;
        public List<AudioClip> musicTracks;
        [Range(0f, 1f)] public float musicVolume = 0.5f;
        private AudioClip previousMusicTrack;

        private PlayerHand playerOneHand;
        private PlayerHand playerTwoHand;
        private GameContext context;
        private Player playerOne;
        private Player playerTwo;
        private Board board;
        private TurnManager turnManager;
        private AIController aiController;

        private MulliganController mulliganController;
        private CombatInputController combatInputController;
        private CardDragResolver cardDragResolver;
        private MinionTargeting minionTargeting;
        private GameManager gameManager;

        void Start()
        {
            // Capture both authored sets before the first swap or mirror match.
            jaina = new HeroAppearance(faceView, heroPowerButton);
            garrosh = new HeroAppearance(opponentFaceView, opponentHeroPowerButton);
            Random.InitState(System.DateTime.Now.Millisecond + System.Environment.TickCount);

            SetRandomMusic();

            // Wired exactly ONCE here, never inside BeginNewGame(). BeginNewGame() constructs a
            // brand new GameManager/MulliganController per game (including on restart), so if
            // these listeners were added there too, every restart would stack another listener
            // bound to the OLD instance on top of the new one - the old instance still holds
            // readonly references to the previous game's Board/Player/PlayerHand, so a stacked
            // listener would silently mutate a game nobody can see anymore. Each lambda closes
            // over the field, not a value captured at wiring time, so it always resolves against
            // whichever instance BeginNewGame() most recently assigned - restart just changes
            // what the trampoline delegates to, without ever adding a second listener.
            if (heroPowerButton != null)
            {
                heroPowerButton.onClick.AddListener(() => OnPowerPressed(false));
            }
            if(opponentHeroPowerButton!=null)opponentHeroPowerButton.onClick.AddListener(()=>OnPowerPressed(true));
            if(targetingRibbon!=null)targetingRibbon.CancelRequested=CancelPendingInput;
            if(battleEffects!=null)battleEffects.Completed+=()=>{if(gameManager!=null&&(frontEnd==null||frontEnd.tableSurface.activeSelf))RefreshAll();};
            if(areaSpellAnimator!=null)areaSpellAnimator.Completed+=()=>{if(gameManager!=null&&(frontEnd==null||frontEnd.tableSurface.activeSelf))RefreshAll();};
            if (handDisplay != null && handDisplay.drawPresentation != null)
                handDisplay.drawPresentation.Completed += () =>
                {
                    if (gameManager == null || (frontEnd != null && !frontEnd.tableSurface.activeSelf)) return;
                    // The draw already resolved. Rebuilding the board in LateUpdate
                    // strips minion frames for one render and invalidates live targets.
                    RefreshHandDisplay();
                    RefreshFaceDisplay();
                };

            if (endTurnButton != null)
            {
                endTurnButton.onClick.AddListener(() => RequestEndTurn(false));
            }

            if (confirmMulliganButton != null)
            {
                confirmMulliganButton.onClick.AddListener(() => mulliganController.OnConfirmMulliganClicked());
            }

            if (playAgainButton != null)
            {
                playAgainButton.onClick.AddListener(OnPlayAgainClicked);
            }

            if (frontEnd != null)
            {
                foreach (var issue in Database.Issues) Debug.LogWarning(issue, this);
                frontEnd.Initialize(this);
            }
            else StartNewGame();
        }

        void LateUpdate() => minionTargeting?.LateUpdate();
        void OnDisable()
        {
            minionTargeting?.Cancel();
            CancelPowerAim();
            cardDragResolver?.CancelDrag();
        }
        void OnApplicationFocus(bool focused)
        {
            if (focused) return;
            cardDragResolver?.CancelDrag();
            minionTargeting?.Cancel();
            CancelPowerAim();
        }

        void Update()
        {
            if (PowerTargetPending && !CanContinuePowerAim()) CancelPowerAim();
            if ((MinionTargetPending || cardDragResolver?.DragInProgress == true) &&
                ((Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame) ||
                 (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)))
            {
                CancelPendingInput();
                RefreshHandDisplay();
            }
            if (!MatchPlayable) { minionTargeting?.Cancel(); StopTurnClock(); return; }
            if(gameManager.OpponentTurnPendingCompletion)
            {
                StopTurnClock();
                if(!gameManager.TryCompleteOpponentTurn())return;
                StartTurnClock();
                var button=endTurnButton!=null?endTurnButton.GetComponent<NativeTurnButtonPresentation>():null;
                if(button!=null&&!button.IsTransitioning)button.TurnEnded();
                // The elapsed frame belonged to the opponent's presentation, not
                // to this newly started human decision clock.
                return;
            }
            if (timedTurnManager != turnManager || timedTurnNumber != turnManager.TurnNumber)
                StartTurnClock();
            // Original TurnTimer uses realtimeSinceStartup/ignoreTimeScale: accepted
            // animations and slow motion do not extend a player's input deadline.
            turnClock.Advance(Time.unscaledDeltaTime);
            if (!turnClock.Expired) return;
            if (!expiredInputCancelled)
            {
                expiredInputCancelled = true;
                CancelPendingInput();
                TurnTimerElapsed?.Invoke();
                RefreshAll();
            }
            // Resolve the already accepted effect first; no new input is accepted meanwhile.
            if (!PresentationBusy) RequestEndTurn(true);
        }
        private void StartTurnClock()
        {
            if (!MatchPlayable || gameManager.OpponentTurnPendingCompletion) { StopTurnClock(); return; }
            timedTurnManager = turnManager;
            timedTurnNumber = turnManager.TurnNumber;
            expiredInputCancelled = false;
            turnClock.Start(Mathf.Max(.1f, turnDurationSeconds));
        }
        private void StopTurnClock()
        {
            turnClock.Stop(); timedTurnManager = null; timedTurnNumber = 0;
            expiredInputCancelled = false;
        }
        private bool RequestEndTurn(bool timeout)
        {
            if (!MatchPlayable || PresentationBusy || minionTargeting?.Resolving == true) return false;
            if (timeout && !TurnTimeExpired) return false;
            var native = endTurnButton != null ? endTurnButton.GetComponent<NativeTurnButtonPresentation>() : null;
            if (!timeout && native != null && native.IsTransitioning) return false;
            CancelPendingInput();
            int before = turnManager.TurnNumber;
            gameManager.OnEndTurnClicked();
            if (turnManager.TurnNumber == before) return false;
            // AI may synchronously consume its entire turn, so key the final current turn,
            // rather than carrying the expired clock into the player's next turn.
            StartTurnClock();
            native?.TurnEnded();
            RefreshFaceDisplay();
            return true;
        }

        public bool StartNewGame(IReadOnlyList<CardData> deck = null)
            => StartMatch(deck, playerOneHero, playerTwoHero);

        internal bool CanStartMatch(IReadOnlyList<CardData> deck, HeroKind one, HeroKind two)
            => System.Enum.IsDefined(typeof(HeroKind), one) && System.Enum.IsDefined(typeof(HeroKind), two) &&
                Database.CanBuildDeck(copiesPerCard) &&
                (deck == null || DeckSelection.IsValid(deck, Database.Cards, copiesPerCard));

        internal bool StartMatch(IReadOnlyList<CardData> deck, HeroKind one, HeroKind two)
        {
            // Recheck at the destination, before changing the current match.
            if (!CanStartMatch(deck, one, two)) return false;
            selectedDeck = deck == null ? null : new List<CardData>(deck);
            BeginNewGame(one, two);
            return true;
        }
        public void CancelPendingInput()
        {
            minionTargeting?.Cancel();
            CancelPowerAim();
            combatInputController?.ClearSelection();
            cardDragResolver?.CancelDrag();
        }
        public void ResetPresentation(){mulliganController?.CancelPendingCompletion();openingSequence?.Cancel();battleEffects?.ResetEffects();areaSpellAnimator?.ClearEffects();handDisplay?.drawPresentation?.ResetDraws();opponentHandDisplay?.drawPresentation?.ResetDraws();}
        private void OnPowerPressed(bool opponent)
        {
            var button = opponent ? opponentHeroPowerButton : heroPowerButton;
            var owner = opponent ? playerTwo : playerOne;
            if (!MatchPlayable || minionTargeting?.BlocksInput == true || MinionTargetButton.Consumes(button) ||
                !gameManager.CanUseHeroPower(owner)) return;
            if (PowerTargetPending) { CancelPowerAim(); return; }
            if (owner.Power == HeroPowerKind.ArmorUp || targetingRibbon == null)
            {
                gameManager.OnHeroPowerClicked();
                return;
            }
            combatInputController.ClearSelection();
            powerOwner = owner;
            powerTurn = turnManager.TurnNumber;
            targetingRibbon.ShowOwned(this, () => button != null ? button.transform : null,
                target => CanContinuePowerAim() && HeroPower.IsValidTarget(owner, target, board),
                CanContinuePowerAim);
            RefreshBoardDisplay();
        }

        private bool CanContinuePowerAim() => MatchPlayable && PowerTargetPending &&
            turnManager.TurnNumber == powerTurn && targetingRibbon != null && targetingRibbon.IsOwnedBy(this) &&
            gameManager.CanUseHeroPower(powerOwner);

        private void CancelPowerAim()
        {
            powerOwner = null;
            targetingRibbon?.HideOwned(this);
        }

        private void ConfirmPower(Target target)
        {
            if (!CanContinuePowerAim()) { CancelPowerAim(); return; }
            if (gameManager.TryUseHeroPower(powerOwner, target)) CancelPowerAim();
        }

        private void OnFaceTarget(Player owner)
        {
            if (minionTargeting?.BlocksInput == true) return;
            if (PowerTargetPending) { ConfirmPower(new Target(owner)); return; }
            combatInputController.OnFaceClicked(owner);
        }
        private void OnMinionTarget(Minion minion,Player owner)
        {
            if (minionTargeting?.BlocksInput == true) return;
            if (PowerTargetPending) { ConfirmPower(new Target(minion)); return; }
            combatInputController.OnMinionClicked(minion, owner);
        }
        private void OnDragBegan(CardInstance card,CardView view){CancelPendingInput();cardDragResolver.OnCardDragBegan(card,view);}

        // Composition root: builds the entire per-game object graph from scratch (players,
        // board, hands, AI, and all four controllers) and wires the mulligan UI to start.
        // Called once from Start() and again from OnPlayAgainClicked() on restart - reusing
        // this exact method rather than a separate reset path guarantees game 2 starts
        // identically to game 1, since it's the same already-playtest-confirmed code, not a
        // second hand-written "return to fresh state" path that could drift. Must also undo
        // every piece of UI teardown a finished game leaves behind (mulligan panel/button
        // hidden at confirm, game-over text/button shown at end) so a restarted game starts
        // from the same visual state Start() does, not wherever the last game left off.
        private void BeginNewGame(HeroKind one, HeroKind two)
        {
            StopTurnClock();CancelPendingInput();ResetPresentation();
            // Restore the old match before setting the new owners and mulligan visibility.
            MatchReset?.Invoke();
            openingCoinGranted=false;
            if (boardThemes != null) boardThemes.ChooseNextBoard();
            else SetRandomBoardBackground();
            SetRandomMusic();

            if (gameOverText != null)
            {
                gameOverText.gameObject.SetActive(false);
            }

            if (playAgainButton != null)
            {
                playAgainButton.gameObject.SetActive(false);
            }

            if (mulliganPanel != null)
            {
                mulliganPanel.gameObject.SetActive(true);
            }

            if (confirmMulliganButton != null)
            {
                confirmMulliganButton.gameObject.SetActive(true);
            }

            // Clears both hand panels without rendering anything into them - RenderHand(null)
            // destroys existing children first, then returns before instantiating any new ones.
            // Needed because handDisplay/opponentHandDisplay are the SAME persistent
            // MonoBehaviours from the previous game and only ever tear down their rendered
            // CardViews on their own next call - the previous game's final AfterGameAction()
            // rendered whatever each player's hand held at the moment of victory, and nothing
            // has called RenderHand() since. Deliberately passing null rather than the new,
            // correct hand: HandPanel shares MulliganPanel's screen position, so rendering the
            // (correct) new hand here would just swap "stale duplicate cards" for "correct-
            // content duplicate cards" behind the mulligan row instead of fixing the overlap.
            if (handDisplay != null)
            {
                handDisplay.RenderHand(null);
            }

            if (opponentHandDisplay != null)
            {
                opponentHandDisplay.RenderHand(null);
            }

            // Hidden during mulligan, shown again in OnMulliganComplete() - pre-existing gap
            // (nothing ever hid these during mulligan, in this game or any before it), fixed
            // here rather than left as a restart-specific patch, so a fresh game gets the same
            // correct behaviour as every restart from one code path.
            if (endTurnButton != null)
            {
                endTurnButton.gameObject.SetActive(false);
            }

            if (heroPowerButton != null)
            {
                heroPowerButton.gameObject.SetActive(false);
            }
            if(opponentHeroPowerButton!=null)opponentHeroPowerButton.gameObject.SetActive(false);

            playerOne = new Player("Player One", hero: one);
            playerTwo = new Player("Player Two", hero: two);
            (one == HeroKind.Jaina ? jaina : garrosh).Apply(faceView, heroPowerButton);
            (two == HeroKind.Jaina ? jaina : garrosh).Apply(opponentFaceView, opponentHeroPowerButton);
            board = new Board(playerOne, playerTwo);
            context = new GameContext(board);

            turnManager = new TurnManager(board);
            var first = startingPlayer==StartingPlayerSelection.PlayerOne?playerOne:
                startingPlayer==StartingPlayerSelection.PlayerTwo?playerTwo:
                (Random.value<.5f?playerOne:playerTwo);
            secondPlayer=first==playerOne?playerTwo:playerOne;
            turnManager.StartGame(first);

            var playerOneDeck = selectedDeck==null?BuildDeck(StartingCardCount):new List<CardData>(selectedDeck);
            // Captured before the opening draw so the deck pile's thresholds use the true starting size.
            playerOneStartingDeckSize = playerOneDeck.Count;
            playerOneHand = new PlayerHand(playerOne, playerOneDeck);
            playerOneHand.Shuffle();
            playerOneHand.DrawOpeningHand(first==playerOne?3:4);

            // Both constructed decks contain thirty regular cards. Coin is granted
            // separately to the second player after mulligan, never replacing a card.
            int playerTwoDeckCount = StartingCardCount;
            playerTwoHand = new PlayerHand(playerTwo, BuildDeck(playerTwoDeckCount));
            playerTwoHand.Shuffle();
            playerTwoHand.DrawOpeningHand(first==playerTwo?3:4);

            aiController = new AIController(playerTwoHand, context, board);

            aiController.PerformMulligan();

            mulliganController = new MulliganController(playerOneHand, mulliganPanel, cardViewPrefab, confirmMulliganButton, OnMulliganComplete, BeginKeptMulliganExit,
                () => openingSequence == null || openingSequence.SelectionReady,
                completed => openingSequence != null && openingSequence.BeginFinish(GrantOpeningCoin, completed));
            playerOneHand.CardDrawn+=(card,remaining)=>{if(mulliganController.MulliganComplete)handDisplay?.drawPresentation?.Queue(card,remaining);};
            playerTwoHand.CardDrawn+=(card,remaining)=>{if(mulliganController.MulliganComplete)opponentHandDisplay?.drawPresentation?.Queue(card,remaining);};

            combatInputController = new CombatInputController(
                board, turnManager, playerOne, playerTwo,
                () => gameManager.GameOver||InputBlocked, () => mulliganController.MulliganComplete, () => manualControlMode,
                RefreshBoardDisplay, () => gameManager.AfterGameAction());

            cardDragResolver = new CardDragResolver(
                playerOne, playerTwo, board, context,
                playerOneHand, playerTwoHand, turnManager,
                boardDisplay, opponentBoardDisplay,
                faceView, opponentFaceView, spellAnimationSequencer,
                () => gameManager.GameOver||InputBlocked, () => mulliganController.MulliganComplete, () => manualControlMode,
                () => gameManager.AfterGameAction());

            combatInputController.BindTargeting(targetingRibbon,
                minion=>boardDisplay.GetViewTransform(minion)??opponentBoardDisplay.GetViewTransform(minion));
            cardDragResolver.BindTargeting(targetingRibbon);

            gameManager = new GameManager(
                board, turnManager, playerOne, playerTwo,
                playerOneHand, playerTwoHand, aiController, combatInputController,
                gameOverText, playAgainButton,
                () => mulliganController.MulliganComplete, () => manualControlMode,
                RefreshAll);
            gameManager.IsPresentationBusy=()=>PresentationBusy;
            gameManager.IsInputLocked=()=>TurnTimeExpired;
            minionTargeting = new MinionTargeting(this, context, turnManager, gameManager.AfterGameAction);
            cardDragResolver.BindMinionTargeting(minionTargeting);
            if(battleEffects!=null)
            {
                battleEffects.Bind(board,boardDisplay,opponentBoardDisplay,faceView,opponentFaceView,
                    coinCard,openingSequence!=null?openingSequence.library:null);
                combatInputController.AttackResolved+=battleEffects.PlayAttack;
                aiController.AttackResolved+=(attacker,target)=>{battleEffects.PlayAttack(attacker,target);RefreshBoardDisplay();Canvas.ForceUpdateCanvases();};
                gameManager.HeroPowerUsed+=(caster,kind,target)=>battleEffects.PlayPower(caster,kind,target,caster==playerOne?heroPowerButton.transform:opponentHeroPowerButton.transform);
                playerOneHand.CardResolved+=(card,target)=>battleEffects.PlaySpell(card.Data,playerOne,target);
                playerTwoHand.CardResolved+=(card,target)=>battleEffects.PlaySpell(card.Data,playerTwo,target);
                playerOneHand.MissilesResolved += (card, hits) => battleEffects.PlayMissiles(playerOne, card.Data.spellSchool, hits);
                playerTwoHand.MissilesResolved += (card, hits) => battleEffects.PlayMissiles(playerTwo, card.Data.spellSchool, hits);
            }

            if (areaSpellAnimator != null)
            {
                areaSpellAnimator.Bind(board, boardDisplay, opponentBoardDisplay, faceView, opponentFaceView);
                playerOneHand.CardPlayed += (card, affected) => areaSpellAnimator.PlayCast(card.Data, playerOne, affected);
                playerTwoHand.CardPlayed += (card, affected) => areaSpellAnimator.PlayCast(card.Data, playerTwo, affected);
            }

            // CardResolved precedes CardPlayed. Capture lethal views in PlayCast first,
            // then publish the refreshed board before the AI chooses its next action.
            if (battleEffects != null)
                playerTwoHand.CardPlayed += (_, _) => { RefreshBoardDisplay(); Canvas.ForceUpdateCanvases(); };

            // Tears down whatever MinionViews the previous game's BoardDisplay still holds and
            // re-renders against the now-empty BoardMinions, so a restart's mulligan screen
            // shows an empty board instead of the just-finished game's leftover minions sitting
            // underneath it. Needed here specifically because a restart's boardDisplay/
            // opponentBoardDisplay are the SAME persistent MonoBehaviours from the previous
            // game - unlike every other piece of state, they aren't rebuilt fresh, only
            // re-rendered, and nothing else re-renders them before mulligan is shown.
            RefreshBoardDisplay();

            // Same reasoning as RefreshBoardDisplay() above, for the same reason: faceView/
            // opponentFaceView are persistent MonoBehaviours holding the previous game's final
            // HP/mana text until something calls SetPlayer() again.
            RefreshFaceDisplay();

            mulliganController.ShowMulliganUI();
            openingSequence?.Begin(first==playerOne);
        }

        // A rematch retains the current heroes even if the next match's settings changed.
        private void OnPlayAgainClicked()
        {
            StartMatch(selectedDeck, playerOne.Hero, playerTwo.Hero);
        }

        private void SetRandomBoardBackground()
        {
            if (boardBackgroundImage == null || boardBackgrounds == null || boardBackgrounds.Count == 0)
            {
                return;
            }

            int index = Random.Range(0, boardBackgrounds.Count);
            boardBackgroundImage.sprite = boardBackgrounds[index];

            Debug.Log($"Board background selected: index {index} ({boardBackgrounds[index].name})");
        }

        private void SetRandomMusic()
        {
            if (musicSource == null || musicTracks == null || musicTracks.Count == 0)
            {
                return;
            }

            var choices = musicTracks.FindAll(track => track != null && track != previousMusicTrack);
            if (choices.Count == 0) choices = musicTracks.FindAll(track => track != null);
            if (choices.Count == 0) return;
            var selected = choices[Random.Range(0, choices.Count)];
            previousMusicTrack = selected;
            musicSource.clip = selected;
            musicSource.volume = musicVolume;
            musicSource.loop = true;
            musicSource.Play();

            Debug.Log($"Music track selected: {selected.name}");
        }

        private List<CardData> BuildDeck(int cardCount)
        {
            var deck = new List<CardData>();
            foreach (var card in Database.ActiveCards)
            {
                for (int i = 0; i < copiesPerCard; i++)
                {
                    deck.Add(card);
                }
            }
            if (deck.Count < cardCount)
                throw new System.InvalidOperationException($"The card pool supplies {deck.Count} cards, but {cardCount} are needed. Add cards or increase Copies Per Card.");
            // Choose from the full available pool without exceeding its per-card copy limit.
            // Drawing and mulligan move these same instances; they never enlarge the deck.
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int swap = Random.Range(0, i + 1);
                CardData value = deck[i]; deck[i] = deck[swap]; deck[swap] = value;
            }
            return deck.GetRange(0, cardCount);
        }

        private bool BeginKeptMulliganExit(IReadOnlyList<CardView> origins,System.Action completed)
        {
            var draw=handDisplay!=null?handDisplay.drawPresentation:null;
            var layout=mulliganPanel!=null?mulliganPanel.GetComponent<NativeMulliganPresentation>():null;
            if(draw==null||layout==null||draw.boardCamera==null)return false;
            RefreshHandDisplay();
            var targets=handDisplay.handPanel.GetComponentsInChildren<CardView>();
            var fan=handDisplay.handPanel.GetComponent<HandFanLayout>();
            // Original exit includes a Coin slot, but the model Coin remains
            // granted only in OnMulliganComplete, before the first real draw.
            if(fan!=null)fan.ApplyLayout(new List<CardView>(targets),false,secondPlayer==playerOne&&coinCard!=null?1:0);
            if(!draw.BeginKeptOpening(origins,targets,layout,completed))return false;
            mulliganPanel.gameObject.SetActive(false);
            return true;
        }

        private void OnMulliganComplete()
        {
            GrantOpeningCoin();
            if (endTurnButton != null)
            {
                endTurnButton.gameObject.SetActive(true);
            }

            if (heroPowerButton != null)
            {
                heroPowerButton.gameObject.SetActive(true);
            }
            if(opponentHeroPowerButton!=null)opponentHeroPowerButton.gameObject.SetActive(true);

            // RULE CHANGE (turn-1 draw): draws Player One's turn-1 card and logs the turn line.
            // To revert, replace this call with the turn log line it absorbed:
            // Debug.Log($"Turn {turnManager.TurnNumber}: {turnManager.CurrentPlayer.PlayerName}'s turn. Mana: {turnManager.CurrentPlayer.CurrentMana}/{turnManager.CurrentPlayer.MaxMana}");
            gameManager.BeginFirstTurn();
            StartTurnClock();
            if(gameManager.OpponentTurnPendingCompletion)
                endTurnButton?.GetComponent<NativeTurnButtonPresentation>()?.TurnEnded();
            RefreshAll();
        }

        private void GrantOpeningCoin()
        {
            if(openingCoinGranted)return;
            openingCoinGranted=true;
            if(coinCard!=null)(secondPlayer==playerOne?playerOneHand:playerTwoHand).AddCardToHand(coinCard);
            RefreshHandDisplay();
        }

        private void RefreshAll()
        {
            RefreshHandDisplay();
            RefreshBoardDisplay();
            RefreshFaceDisplay();
        }

        private void RefreshHandDisplay()
        {
            // A changed binding may replace the view owned by the EventSystem.
            // Arrival slots can still advance in the fan during a held gesture.
            if (cardDragResolver.DragInProgress) return;

            if (handDisplay != null)
            {
                handDisplay.RenderHand(playerOneHand.Hand, cardDragResolver.OnCardDragEnd, OnDragBegan, cardDragResolver.CanPlayerOneDrag, canHighlight: CanHighlightCard);
            }

            if (opponentHandDisplay != null)
            {
                // Face-down only here - the opponent's hand is genuinely hidden except when
                // manualControlMode lets Craig drive Player Two by hand, mirroring
                // CanPlayerTwoDrag's own isManualControlMode() check. Not wired on the player's
                // own handDisplay.RenderHand call above, so that hand can never be affected.
                //
                // faceDown and fanInteractive are two independent predicates both driven by the
                // SAME manualControlMode flag: faceDown reads !manualControlMode (hidden unless
                // Craig is piloting Player Two), fanInteractive reads manualControlMode (fan only
                // goes interactive when piloting). A future edit changing one must consider
                // whether the other still needs to change too.
                opponentHandDisplay.RenderHand(playerTwoHand.Hand, cardDragResolver.OnOpponentCardDragEnd, OnDragBegan, cardDragResolver.CanPlayerTwoDrag, () => !manualControlMode, () => manualControlMode, canHighlight: CanHighlightCard);
            }
        }

        private void RefreshBoardDisplay()
        {
            if (boardDisplay != null)
            {
                boardDisplay.RenderBoard(
                    playerOne.BoardMinions,
                    m => OnMinionTarget(m, playerOne),
                    combatInputController.SelectedAttacker,
                    showAttackEligibility: turnManager.CurrentPlayer == playerOne);
            }

            if (opponentBoardDisplay != null)
            {
                opponentBoardDisplay.RenderBoard(
                    playerTwo.BoardMinions,
                    m => OnMinionTarget(m, playerTwo),
                    combatInputController.SelectedAttacker,
                    showAttackEligibility: turnManager.CurrentPlayer == playerTwo && manualControlMode);
            }
            minionTargeting?.BindButtons();
        }

        private void RefreshFaceDisplay()
        {
            if(endTurnButton!=null)endTurnButton.interactable=!gameManager.GameOver&&!InputBlocked&&mulliganController.MulliganComplete;
            if (heroPowerButton != null)
            {
                var presentation = heroPowerButton.GetComponent<HeroPowerPresentation>();
                if (presentation != null) presentation.SetPlayer(playerOne,gameManager.CanUseHeroPower(playerOne));
                heroPowerButton.interactable=gameManager.CanUseHeroPower(playerOne);
            }
            if(opponentHeroPowerButton!=null)
            {
                var presentation=opponentHeroPowerButton.GetComponent<HeroPowerPresentation>();
                if(presentation!=null)presentation.SetPlayer(playerTwo,gameManager.CanUseHeroPower(playerTwo));
                opponentHeroPowerButton.interactable=gameManager.CanUseHeroPower(playerTwo);
            }
            if (faceView != null)
            {
                faceView.SetPlayer(playerOne, OnFaceTarget, playerOneHand.Deck.Count, playerOneStartingDeckSize);
            }

            if (opponentFaceView != null)
            {
                opponentFaceView.SetPlayer(playerTwo, OnFaceTarget, playerTwoHand.Deck.Count, StartingCardCount);
            }
        }
    }
}
