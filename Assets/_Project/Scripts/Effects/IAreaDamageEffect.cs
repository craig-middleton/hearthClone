using System.Collections.Generic;
using HearthstoneClone.Core;

namespace HearthstoneClone.Effects
{
    // Area-only effects do not implement IDamageEffect, which classifies chosen-target damage.
    public interface IAreaDamageEffect
    {
        int DamageAmount { get; }

        // Read-only preview of the current board for AI decisions.
        IReadOnlyList<Minion> GetAffectedMinions(GameContext context, Target target, Player caster);

        // Select once at execution, apply the whole effect to that ordered snapshot
        // and return it for CardPlayed, including any minions killed by this cast.
        IReadOnlyList<Minion> ExecuteArea(GameContext context, Target target, Player caster);
    }
}
