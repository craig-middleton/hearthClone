using HearthstoneClone.Core;
using UnityEngine;

namespace HearthstoneClone.Effects
{
    [CreateAssetMenu(fileName = "DrawCardsEffect", menuName = "Effects/Draw Cards")]
    public sealed class DrawCardsEffect : CardEffect
    {
        [Min(1)] public int count = 2;

        public override void Execute(GameContext context, Target target, Player caster)
        {
            // Each attempt can burn a card or deal fatigue. Lethal stops the
            // sequence immediately, before the caller commits the result.
            for (int i = 0; i < count && !context.Board.GameOver; i++)
                context.DrawCard(caster);
        }
    }
}
