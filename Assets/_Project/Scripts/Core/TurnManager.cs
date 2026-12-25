namespace HearthstoneClone.Core
{
    public class TurnManager
    {
        public readonly Board Board;
        public Player CurrentPlayer { get; private set; }
        public int TurnNumber { get; private set; }
        public const int MaxManaCap = 10;

        public TurnManager(Board board)
        {
            Board = board ?? throw new System.ArgumentNullException(nameof(board));
        }

        public void StartGame(Player firstPlayer = null)
        {
            if (Board.PlayerOne == null || Board.PlayerTwo == null || Board.PlayerOne == Board.PlayerTwo)
                throw new System.InvalidOperationException("A match needs two distinct players.");
            if (firstPlayer != null && firstPlayer != Board.PlayerOne && firstPlayer != Board.PlayerTwo)
                throw new System.ArgumentException("First player must belong to this board", nameof(firstPlayer));
            Board.StartTurns(this);
            TurnNumber = 1;
            CurrentPlayer = firstPlayer ?? Board.PlayerOne;
            StartTurnFor(CurrentPlayer);
        }

        public void EndTurn()
        {
            if (!Board.CanAct(CurrentPlayer)) return;
            CurrentPlayer.EndTurn();
            foreach (var minion in CurrentPlayer.BoardMinions)
            {
                minion.EndTurn();
            }
            CurrentPlayer = Board.GetOpponent(CurrentPlayer);
            TurnNumber++;
            StartTurnFor(CurrentPlayer);
        }

        private void StartTurnFor(Player player)
        {
            player.ResetForNewTurn();
            RefillMana(player);
            ResetMinionsForNewTurn(player);
            player.HasUsedHeroPowerThisTurn = false;
        }

        private void RefillMana(Player player)
        {
            if (player.MaxMana < MaxManaCap)
                player.MaxMana++;
            player.CurrentMana = player.MaxMana;
        }

        private void ResetMinionsForNewTurn(Player player)
        {
            foreach (var minion in player.BoardMinions)
            {
                minion.ResetForNewTurn();
            }
        }
    }
}
