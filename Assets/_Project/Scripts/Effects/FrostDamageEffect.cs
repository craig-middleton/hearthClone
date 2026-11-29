using UnityEngine;
using HearthstoneClone.Core;

namespace HearthstoneClone.Effects
{
    [CreateAssetMenu(fileName = "FrostDamageEffect", menuName = "Effects/Frost Damage")]
    public class FrostDamageEffect : CardEffect, IDamageEffect
    {
        public int damageAmount = 1;

        public int DamageAmount => damageAmount;

        public override void Execute(GameContext context, Target target, Player caster)
        {
            target.TakeDamage(damageAmount);
            target.TargetMinion?.Freeze();
            target.TargetPlayer?.Freeze();
            Debug.Log($"Dealt {damageAmount} frost damage to target. Remaining health: {target.GetCurrentHealth()}");
        }
    }
}
