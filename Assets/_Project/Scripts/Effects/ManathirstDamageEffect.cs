using HearthstoneClone.Core;
using UnityEngine;

namespace HearthstoneClone.Effects
{
    [CreateAssetMenu(fileName = "ManathirstDamage", menuName = "Effects/Manathirst Damage")]
    public sealed class ManathirstDamageEffect : CardEffect, ICasterDamageEffect
    {
        public int damageAmount = 2;
        public int upgradedDamageAmount = 3;
        public int manaThreshold = 8;
        public int DamageAmount => damageAmount;
        public int GetDamageAmount(Player caster)
            => caster != null && caster.MaxMana >= manaThreshold ? upgradedDamageAmount : damageAmount;

        public override void Execute(GameContext context, Target target, Player caster)
            => target.TakeDamage(GetDamageAmount(caster));
    }
}
