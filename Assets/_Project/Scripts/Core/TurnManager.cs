namespace HearthstoneClone.Core
{
    public class TurnManager
    {
        public Board Board;
        public Player CurrentPlayer;
        public int TurnNumber = 1;
        public const int MaxManaCap = 10;

        public TurnManager(Board board)
        {
            Board = board;
            CurrentPlayer = board.PlayerOne;
        }

        public void StartGame(Player firstPlayer = null)
        {
            TurnNumber = 1;
            if(firstPlayer!=null&&firstPlayer!=Board.PlayerOne&&firstPlayer!=Board.PlayerTwo)
                throw new System.ArgumentException("First player must belong to this board",nameof(firstPlayer));
            CurrentPlayer = firstPlayer ?? Board.PlayerOne;
            StartTurnFor(CurrentPlayer);
        }

        public void EndTurn()
        {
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
