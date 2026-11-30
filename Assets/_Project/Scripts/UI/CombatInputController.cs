using System;
using UnityEngine;
using HearthstoneClone.Core;

namespace HearthstoneClone.UI
{
    // Owns click-to-attack input: minion/face click handling, attacker selection, and
    // resolving an attack through Combat.TryAttack. Constructed once in EffectTester.Start()
    // and lives for the whole match, unlike MulliganController (which finishes after one use).
    //
    // The own-side attack rejection path (Combat.TryAttack's "Cannot attack your own side of
    // the board" branch) remains unreachable from the UI here, same as before this class
    // existed - own-minion clicks route to selection (ownerIsActingPlayer) and own-face clicks
    // are blocked by the OnFaceClicked owner check below. This is a known, accepted gap
    // (see PROJECT_STATUS Verification Status) that extraction deliberately did not fix -
    // moving the code to a new class doesn't change what's reachable from the UI either way.
    public class CombatInputController
    {
        public event Action<Minion,Target> AttackResolved;
        private readonly Board board;
        private readonly TurnManager turnManager;
        private readonly Player playerOne;
        private readonly Player playerTwo;
        private readonly Func<bool> isGameOver;
        private readonly Func<bool> isMulliganComplete;
        private readonly Func<bool> isManualControlMode;
        private readonly Action onSelectionChanged;
        private readonly Action onAfterAction;

        private Minion selectedAttacker;
        private TargetingRibbon targeting;
        private Func<Minion,Transform> resolveAttackView;

        public Minion SelectedAttacker => selectedAttacker;
        public void BindTargeting(TargetingRibbon ribbon,Func<Minion,Transform> resolveCurrentView)
        {targeting=ribbon;resolveAttackView=resolveCurrentView;UpdateTargeting();}
        void UpdateTargeting()
        {
            if(targeting==null)return;
            if(selectedAttacker==null){targeting.HideOwned(this);return;}
            targeting.ShowOwned(this,()=>selectedAttacker!=null?resolveAttackView?.Invoke(selectedAttacker):null,
                CanTargetForPresentation,()=>selectedAttacker!=null&&!isGameOver()&&isMulliganComplete()&&selectedAttacker.CanAttack);
        }
        // Read-only feedback. Combat.TryAttack remains the accepting/mutating boundary.
        public bool CanTargetForPresentation(Target target)
        {
            if(selectedAttacker==null||!selectedAttacker.CanAttack||isGameOver()||!isMulliganComplete()||target==null)return false;
            if((target.TargetMinion==null)==(target.TargetPlayer==null))return false;
            var owner=board.GetOwnerOf(selectedAttacker);
            if(owner==null||owner!=turnManager.CurrentPlayer||(!isManualControlMode()&&owner==playerTwo))return false;
            var defender=target.TargetPlayer??board.GetOwnerOf(target.TargetMinion);
            if(defender==null||(defender!=playerOne&&defender!=playerTwo)||defender==owner||owner.Health<=0||defender.Health<=0)return false;
            if(target.TargetMinion!=null&&target.TargetMinion.IsDead)return false;
            var taunts=board.GetTauntMinions(defender);
            return taunts.Count==0||(target.TargetMinion!=null&&taunts.Contains(target.TargetMinion));
        }

        public CombatInputController(Board board, TurnManager turnManager, Player playerOne, Player playerTwo, Func<bool> isGameOver, Func<bool> isMulliganComplete, Func<bool> isManualControlMode, Action onSelectionChanged, Action onAfterAction)
        {
            this.board = board;
            this.turnManager = turnManager;
            this.playerOne = playerOne;
            this.playerTwo = playerTwo;
            this.isGameOver = isGameOver;
            this.isMulliganComplete = isMulliganComplete;
            this.isManualControlMode = isManualControlMode;
            this.onSelectionChanged = onSelectionChanged;
            this.onAfterAction = onAfterAction;
        }

        public void OnMinionClicked(Minion minion, Player owner)
        {
            if (isGameOver()) return;
            if (!isMulliganComplete()) return;
            if (minion == null) return;
            if (!isManualControlMode() && turnManager.CurrentPlayer == playerTwo) return;

            bool ownerIsActingPlayer = owner == turnManager.CurrentPlayer && (owner == playerOne || isManualControlMode());

            if (ownerIsActingPlayer)
            {
                if (selectedAttacker == minion)
                {
                    selectedAttacker = null;
                }
                else if (minion.CanAttack)
                {
                    selectedAttacker = minion;
                }
                onSelectionChanged?.Invoke();
                UpdateTargeting();
                return;
            }

            if (selectedAttacker == null) return;

            ResolveAttack(selectedAttacker, new Target(minion));
        }

        public void OnFaceClicked(Player owner)
        {
            if (isGameOver()) return;
            if (!isMulliganComplete()) return;
            if (!isManualControlMode() && turnManager.CurrentPlayer == playerTwo) return;

            if (selectedAttacker == null) return;
            if (owner == turnManager.CurrentPlayer) return;

            ResolveAttack(selectedAttacker, new Target(owner));
        }

        private void ResolveAttack(Minion attacker, Target target)
        {
            bool success = Combat.TryAttack(attacker, target, board, out string failReason);
            if (success)
            {
                AttackResolved?.Invoke(attacker,target);
                Debug.Log($"{attacker.MinionName} attacked.");
                selectedAttacker = null;
                targeting?.HideOwned(this);
            }
            else
            {
                Debug.LogWarning(failReason);
            }

            onAfterAction?.Invoke();
            if(selectedAttacker!=null)UpdateTargeting();
        }

        // Called from GameManager.AfterGameAction, after RemoveDeadMinions() and before
        // RefreshAll() - matches Constraint 6's ordering exactly, just delegating the
        // dead-check to whoever now owns selectedAttacker. A rejected attack keeps the
        // attacker selected so it can be retargeted, but a minion that just died must not
        // stay selected - it is no longer rendered, so there would be no way to deselect it.
        public void ClearSelectionIfDead()
        {
            if (selectedAttacker != null && selectedAttacker.IsDead)
            {
                selectedAttacker = null;
                targeting?.HideOwned(this);
            }
        }

        // Called from GameManager.OnEndTurnClicked - an unconditional reset (not the
        // dead-check above), since attacker selection doesn't carry across a turn boundary.
        public void ClearSelection()
        {
            selectedAttacker = null;
            targeting?.HideOwned(this);
        }
    }
}
