using System.Collections.Generic;
using HearthstoneClone.Core;
using UnityEngine;

namespace HearthstoneClone.Effects
{
    [CreateAssetMenu(fileName = "EnemyBoardFrostDamage", menuName = "Effects/Enemy Board Frost Damage")]
    public sealed class EnemyBoardFrostDamageEffect : CardEffect, IAreaDamageEffect
    {
        public int damageAmount = 2;
        public int DamageAmount => damageAmount;

        public IReadOnlyList<Minion> GetAffectedMinions(GameContext context, Target target, Player caster)
            => context?.Board == null || caster == null ? new List<Minion>()
                : context.Board.GetOpponent(caster).BoardMinions.FindAll(m => m != null && !m.IsDead);

        public override void Execute(GameContext context, Target target, Player caster)
            => ExecuteArea(context, target, caster);

        public IReadOnlyList<Minion> ExecuteArea(GameContext context, Target target, Player caster)
        {
            var affected = GetAffectedMinions(context, target, caster);
            // All targets belong to the same damage wave. Freeze then applies to that
            // captured set, without reselecting neighbours or a later replacement summon.
            foreach (var minion in affected) minion.TakeDamage(damageAmount);
            foreach (var minion in affected) minion.Freeze();
            return affected;
        }
    }
}
