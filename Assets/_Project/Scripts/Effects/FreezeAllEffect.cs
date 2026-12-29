using UnityEngine;
using HearthstoneClone.Core;

namespace HearthstoneClone.Effects
{
    [CreateAssetMenu(fileName = "FreezeAllEffect", menuName = "Effects/Freeze All")]
    public class FreezeAllEffect : CardEffect
    {
        public static bool CanFreeze(Minion minion) =>
            minion != null && !minion.IsDead && !minion.IsFrozen;

        public override void Execute(GameContext context, Target target, Player caster)
        {
            Player opponent = context.Board.GetOpponent(caster);
            int frozen = 0;

            foreach (Minion minion in opponent.BoardMinions)
            {
                if (!CanFreeze(minion)) continue;
                minion.Freeze();
                frozen++;
            }

            Debug.Log($"Froze {frozen} of {opponent.PlayerName}'s minions.");
        }
    }
}
