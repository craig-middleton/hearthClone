namespace HearthstoneClone.Core
{
    public class GameContext
    {
        public readonly Board Board;
        readonly Player drawOwner;
        readonly System.Action drawCard;
        System.Func<int, int> chooseIndex;

        public GameContext(Board board)
        {
            Board = board;
        }

        // A match owns its choices. Tests can supply a fixed sequence without
        // changing Unity's shared state for presentation, decks or opening.
        public GameContext(Board board, System.Func<int, int> chooseIndex) : this(board)
        {
            this.chooseIndex = chooseIndex;
        }

        public int ChooseIndex(int count)
        {
            if (count <= 0) throw new System.ArgumentOutOfRangeException(nameof(count));
            chooseIndex ??= new System.Random().Next;
            int index = chooseIndex(count);
            if (index < 0 || index >= count)
                throw new System.InvalidOperationException("Choice outside the live target list.");
            return index;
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
