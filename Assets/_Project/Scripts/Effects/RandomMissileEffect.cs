using System.Collections.Generic;
using HearthstoneClone.Core;
using UnityEngine;

namespace HearthstoneClone.Effects
{
    // Keep the identity and the outcome at impact. A later missile can change
    // the same character again before any view or listener sees this cast.
    public readonly struct MissileHit
    {
        public readonly Player Hero;
        public readonly Minion Minion;
        public readonly int Damage;
        public readonly int HealthAfter;
        public readonly int ArmorAfter;
        public bool Lethal => HealthAfter <= 0;

        internal MissileHit(Target target, int damage)
        {
            Hero = target.TargetPlayer;
            Minion = target.TargetMinion;
            Damage = damage;
            HealthAfter = target.GetCurrentHealth();
            ArmorAfter = Hero?.Armor ?? 0;
        }
    }

    [CreateAssetMenu(fileName = "RandomMissileEffect", menuName = "Effects/Random Missiles")]
    public sealed class RandomMissileEffect : CardEffect
    {
        [Min(1)] public int missileCount = 3;
        [Min(1)] public int damagePerMissile = 1;

        public override void Execute(GameContext context, Target target, Player caster)
            => ExecuteMissiles(context, caster);

        public IReadOnlyList<MissileHit> ExecuteMissiles(GameContext context, Player caster)
        {
            var board = context?.Board;
            if (board == null || caster == null || (caster != board.PlayerOne && caster != board.PlayerTwo) ||
                missileCount < 1 || damagePerMissile < 1) return System.Array.Empty<MissileHit>();

            var enemy = board.GetOpponent(caster);
            var living = new List<Minion>(enemy.BoardMinions.Count);
            var hits = new List<MissileHit>(missileCount);
            for (int i = 0; i < missileCount && !board.GameOver; i++)
            {
                // Cleanup waits for the whole action. Reselect from live bodies
                // in board order each time, with one equal slot for the hero.
                living.Clear();
                foreach (var minion in enemy.BoardMinions)
                    if (minion != null && !minion.IsDead) living.Add(minion);

                int slot = context.ChooseIndex(living.Count + 1);
                var victim = slot == 0 ? new Target(enemy) : new Target(living[slot - 1]);
                victim.TakeDamage(damagePerMissile);
                hits.Add(new MissileHit(victim, damagePerMissile));
            }
            return hits.AsReadOnly();
        }
    }
}
