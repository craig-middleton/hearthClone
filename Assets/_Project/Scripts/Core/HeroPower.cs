namespace HearthstoneClone.Core
{
    public enum HeroPowerKind { Fireblast, ArmorUp }
    public static class HeroPower
    {
        public const int Cost = 2;
        // Shared read-only target check for aiming feedback and accepted powers.
        public static bool IsValidTarget(HeroPowerKind kind, Target target, Board board)
        {
            if(board==null)return false;
            if(kind==HeroPowerKind.ArmorUp)return true;
            if(kind!=HeroPowerKind.Fireblast||target==null||(target.TargetPlayer!=null&&target.TargetMinion!=null))return false;
            if(target.TargetMinion!=null)return !target.TargetMinion.IsDead&&board.GetOwnerOf(target.TargetMinion)!=null;
            return target.TargetPlayer!=null&&(target.TargetPlayer==board.PlayerOne||target.TargetPlayer==board.PlayerTwo)&&target.TargetPlayer.Health>0;
        }
        public static bool CanUse(Player caster, Board board) =>
            board != null && board.CanAct(caster) && caster.CurrentMana >= Cost && !caster.HasUsedHeroPowerThisTurn;

        public static bool TryUse(Player caster, HeroPowerKind kind, Target target, Board board)
        {
            if(kind!=HeroPowerKind.Fireblast&&kind!=HeroPowerKind.ArmorUp)return false;
            if (!CanUse(caster, board)) return false;
            if(!IsValidTarget(kind,target,board))return false;
            caster.CurrentMana-=Cost;caster.HasUsedHeroPowerThisTurn=true;
            if(kind==HeroPowerKind.ArmorUp)caster.Armor+=2;
            else target.TakeDamage(1);
            return true;
        }
    }
}
