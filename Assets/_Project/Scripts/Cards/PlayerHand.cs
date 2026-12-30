using System.Collections.Generic;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;

namespace HearthstoneClone.Cards
{
    public class PlayerHand
    {
        // Presentation observes a successful cast after rules resolve and before callers
        // refresh the board. The list was captured before damage, retaining lethal targets.
        public event System.Action<CardInstance, IReadOnlyList<Minion>> CardPlayed;
        public event System.Action<CardInstance, Target> CardResolved;
        public event System.Action<CardInstance, int> CardDrawn;
        // Repeats and hero hits cannot be represented by the area minion list.
        public event System.Action<CardInstance, IReadOnlyList<MissileHit>> MissilesResolved;
        public readonly Player CorePlayer;
        public List<CardInstance> Deck = new List<CardInstance>();
        public List<CardInstance> Hand = new List<CardInstance>();

        public const int MaxHandSize = 10;
        private const int MaxBoardSize = 7;

        // startingDeck may contain the same CardData reference multiple times (BuildDeck adds
        // a card copiesPerCard times) - wrapping each entry in its own CardInstance here is
        // the root fix's boundary: everything past this constructor deals in CardInstance,
        // so two "copies" of a duplicate card are two distinct objects from this point on.
        public PlayerHand(Player corePlayer, List<CardData> startingDeck)
        {
            CorePlayer = corePlayer;
            Deck = new List<CardInstance>();
            foreach (CardData card in startingDeck)
            {
                Deck.Add(new CardInstance(card));
            }
        }

        public void DrawCard()
        {
            if (Deck.Count == 0)
            {
                CorePlayer.FatigueDamage++;
                CorePlayer.TakeDamage(CorePlayer.FatigueDamage);
                UnityEngine.Debug.Log($"{CorePlayer.PlayerName} is out of cards! Fatigue damage: {CorePlayer.FatigueDamage}. Health remaining: {CorePlayer.Health}");
                return;
            }

            CardInstance drawn = Deck[0];
            Deck.RemoveAt(0);

            if (Hand.Count >= MaxHandSize)
            {
                UnityEngine.Debug.Log($"{CorePlayer.PlayerName}'s hand is full — {drawn.Data.cardName} was burned.");
                return;
            }

            Hand.Add(drawn);
            NotifyObservers(CardDrawn, drawn, Deck.Count);
            UnityEngine.Debug.Log($"{CorePlayer.PlayerName} drew {drawn.Data.cardName}. Hand size: {Hand.Count}, Deck remaining: {Deck.Count}");
        }

        public void Shuffle()
        {
            for (int i = Deck.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (Deck[i], Deck[j]) = (Deck[j], Deck[i]);
            }
        }

        public void DrawOpeningHand(int count = 5)
        {
            for (int i = 0; i < count; i++)
            {
                DrawCard();
            }
        }

        public void AddCardToHand(CardData card)
        {
            if (Hand.Count >= MaxHandSize)
            {
                UnityEngine.Debug.Log($"{CorePlayer.PlayerName}'s hand is full — {card.cardName} could not be added.");
                return;
            }

            Hand.Add(new CardInstance(card));
            UnityEngine.Debug.Log($"{CorePlayer.PlayerName} gained {card.cardName}. Hand size: {Hand.Count}");
        }

        public void MulliganCards(List<CardInstance> cards)
        {
            var setAside = new List<CardInstance>();

            foreach (CardInstance card in cards)
            {
                if (!Hand.Contains(card))
                {
                    UnityEngine.Debug.LogWarning($"{CorePlayer.PlayerName} tried to mulligan a card not in hand: {card.Data.cardName}");
                    continue;
                }

                Hand.Remove(card);
                setAside.Add(card);
            }

            for (int i = 0; i < setAside.Count; i++)
            {
                DrawCard();
            }

            Deck.AddRange(setAside);
            Shuffle();

            UnityEngine.Debug.Log($"{CorePlayer.PlayerName} mulliganed {setAside.Count} card(s).");
        }

        // Query only. A legal cast can still have no useful effect, such as a
        // board sweep against an empty side. The AI decides whether to spend it.
        public bool HasLegalPlay(CardInstance card, GameContext context) =>
            CanStartPlay(card, context, false) && CardTargeting.HasLegalTarget(card.Data, CorePlayer, context.Board);

        public bool HasLegalPlay(CardInstance card, GameContext context, int boardPosition) =>
            HasLegalPlay(card, context) && IsValidPosition(card, boardPosition);

        private bool IsValidPosition(CardInstance card, int position) =>
            card.Data.cardType == CardType.Minion && position >= 0 && position <= CorePlayer.BoardMinions.Count;

        private bool CanStartPlay(CardInstance card, GameContext context, bool reportFailure)
        {
            if (card == null || card.Data == null || context?.Board == null)
                return false;

            var board = context.Board;
            if (!board.CanAct(CorePlayer)) return false;

            if (!Hand.Contains(card))
            {
                if (reportFailure) UnityEngine.Debug.LogWarning($"{CorePlayer.PlayerName} tried to play a card not in hand: {card.Data.cardName}");
                return false;
            }

            if (CorePlayer.CurrentMana < card.Data.manaCost)
            {
                if (reportFailure) UnityEngine.Debug.Log($"{CorePlayer.PlayerName} cannot play {card.Data.cardName} - not enough mana ({CorePlayer.CurrentMana}/{card.Data.manaCost}).");
                return false;
            }

            if (card.Data.cardType == CardType.Minion && CorePlayer.BoardMinions.Count >= MaxBoardSize)
            {
                if (reportFailure) UnityEngine.Debug.Log($"{CorePlayer.PlayerName} cannot play {card.Data.cardName} - board is full ({MaxBoardSize}/{MaxBoardSize}).");
                return false;
            }
            return true;
        }

        public bool PlayCard(CardInstance card, GameContext context, Target effectTarget = null, int? boardPosition = null)
        {
            if (!CanStartPlay(card, context, true)) return false;
            var board = context.Board;

            // Omitted positions preserve append behavior for AI and existing callers.
            // Reject malformed chosen slots before spending mana, removing the card,
            // running effects or notifying presentation observers.
            int insertionPosition = boardPosition ?? CorePlayer.BoardMinions.Count;
            if (boardPosition.HasValue && !IsValidPosition(card, insertionPosition))
            {
                UnityEngine.Debug.Log($"{CorePlayer.PlayerName} cannot play {card.Data.cardName} - invalid board position.");
                return false;
            }

            // Both human and AI callers share this pre-mutation boundary. An omitted
            // None/Self target resolves to the caster; chosen targets must be living,
            // in this match, and satisfy the card's declared requirement.
            if (!CardTargeting.TryResolveTarget(card.Data, CorePlayer, board, effectTarget, out var resolvedTarget))
            {
                UnityEngine.Debug.Log($"{CorePlayer.PlayerName} cannot play {card.Data.cardName} - invalid target.");
                return false;
            }
            return board.TryResolveAction(CorePlayer, () => ResolveCard(card, context, resolvedTarget, insertionPosition));
        }

        private void ResolveCard(CardInstance card, GameContext context, Target effectTarget, int insertionPosition)
        {
            CorePlayer.CurrentMana -= card.Data.manaCost;
            Hand.Remove(card);

            UnityEngine.Debug.Log($"{CorePlayer.PlayerName} played {card.Data.cardName}. Mana remaining: {CorePlayer.CurrentMana}");

            if (card.Data.cardType == CardType.Minion)
            {
                var minion = new Minion(card.Data.cardName, card.Data.attack, card.Data.health, card.Data.hasTaunt, card.Data.artwork, card.Data.hasCharge);
                CorePlayer.BoardMinions.Insert(insertionPosition, minion);
                UnityEngine.Debug.Log($"{minion.MinionName} summoned to {CorePlayer.PlayerName}'s board.");
            }

            // Insertion can change adjacency. Publish the exact members the effect
            // used, even when a newly summoned minion dies before it gets a view.
            IReadOnlyList<Minion> affectedMinions = null;
            IReadOnlyList<MissileHit> hits = null;
            var effect = card.Data.onPlayEffect;
            if (effect is IAreaDamageEffect area)
                affectedMinions = area.ExecuteArea(context, effectTarget, CorePlayer);
            else if (effect is RandomMissileEffect missiles)
                hits = missiles.ExecuteMissiles(context, CorePlayer);
            else if (effect is DrawCardsEffect)
                effect.Execute(new GameContext(context.Board, CorePlayer, DrawCard), effectTarget, CorePlayer);
            else if (effect != null)
                effect.Execute(context, effectTarget, CorePlayer);

            NotifyObservers(CardResolved, card, effectTarget);
            if (hits != null) NotifyObservers(MissilesResolved, card, hits);
            NotifyObservers(CardPlayed, card, affectedMinions);
        }

        // A failing listener must not interrupt a second draw, later observers
        // of the same card, or the caller's death and result processing.
        private static void NotifyObservers<T>(System.Action<CardInstance, T> observers, CardInstance card, T payload)
        {
            if (observers == null) return;
            foreach (System.Action<CardInstance, T> observer in observers.GetInvocationList())
            {
                try
                {
                    observer(card, payload);
                }
                catch (System.Exception error)
                {
                    UnityEngine.Debug.LogException(error, card.Data);
                }
            }
        }
    }
}
