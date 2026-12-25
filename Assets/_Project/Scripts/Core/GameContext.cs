namespace HearthstoneClone.Core
{
    public class GameContext
    {
        public readonly Board Board;

        public GameContext(Board board)
        {
            Board = board;
        }
    }
}
