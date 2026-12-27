namespace HearthstoneClone.Core
{
    public enum HeroPowerKind { Fireblast, ArmorUp }

    public static class HeroPower
    {
        public const int Cost = 2;

        public static bool CanUse(Player caster, Board board) =>
            board != null && board.CanAct(caster) && caster.CurrentMana >= Cost && !caster.HasUsedHeroPowerThisTurn;

        // Aiming and execution use the same living targets. Armor Up is immediate
        // and always reports its owner, whereas Fireblast can also hit allies.
        public static bool IsValidTarget(Player caster, Target target, Board board)
        {
            if (board == null || caster == null || (caster != board.PlayerOne && caster != board.PlayerTwo) ||
                target == null || (target.TargetPlayer == null) == (target.TargetMinion == null)) return false;
            if (caster.Power == HeroPowerKind.ArmorUp)
                return target.TargetPlayer == caster && caster.Health > 0;
            if (target.TargetMinion != null)
                return !target.TargetMinion.IsDead && board.GetOwnerOf(target.TargetMinion) != null;
            return (target.TargetPlayer == board.PlayerOne || target.TargetPlayer == board.PlayerTwo) &&
                target.TargetPlayer.Health > 0;
        }

        // Existing explicit requests can assert a kind, never grant a different power.
        public static bool TryUse(Player caster, HeroPowerKind kind, Target target, Board board) =>
            caster != null && kind == caster.Power && TryUse(caster, target, board);

        public static bool TryUse(Player caster, Target target, Board board, System.Action onResolved = null)
        {
            if (!CanUse(caster, board) || !IsValidTarget(caster, target, board)) return false;
            return board.TryResolveAction(caster, () =>
            {
                caster.CurrentMana -= Cost;
                caster.HasUsedHeroPowerThisTurn = true;
                if (caster.Power == HeroPowerKind.ArmorUp) caster.Armor += 2;
                else target.TakeDamage(1);
                onResolved?.Invoke();
            });
        }
    }
}
