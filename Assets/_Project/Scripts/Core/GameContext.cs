namespace HearthstoneClone.Core
{
    public class GameContext
    {
        public readonly Board Board;
        readonly Player drawOwner;
        readonly System.Action drawCard;

        public GameContext(Board board)
        {
            Board = board;
        }

        // A draw effect gets only its casting hand's draw operation. The shared
        // match context stays independent of the Cards assembly and either hand.
        public GameContext(Board board, Player drawOwner, System.Action drawCard) : this(board)
        {
            this.drawOwner = drawOwner;
            this.drawCard = drawCard;
        }

        public void DrawCard(Player caster)
        {
            if (drawCard == null || caster != drawOwner || !Board.IsResolvingAction)
                throw new System.InvalidOperationException("A draw effect requires the resolving caster's hand.");
            drawCard();
        }
    }
}
