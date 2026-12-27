using System;
using UnityEngine;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.AI;

namespace HearthstoneClone.UI
{
    // Owns turn order, win condition, and Hero Power - the last piece of the EffectTester
    // decomposition (session 33). AfterGameAction is the shared "something happened, refresh
    // and check win" hook every other controller (CombatInputController, CardDragResolver)
    // calls back into after resolving their own action.
    public class GameManager
    {
        private readonly Board board;
        private readonly TurnManager turnManager;
        private readonly Player playerOne;
        private readonly Player playerTwo;
        private readonly PlayerHand playerOneHand;
        private readonly PlayerHand playerTwoHand;
        private readonly AIController aiController;
        private readonly CombatInputController combatInputController;
        private readonly TMPro.TMP_Text gameOverText;
        private readonly UnityEngine.UI.Button playAgainButton;
        private readonly Func<bool> isMulliganComplete;
        private readonly Func<bool> isManualControlMode;
        private readonly Action onRefreshAll;
        public Func<bool> IsPresentationBusy;
        public Func<bool> IsInputLocked;
        public event Action<Player,HeroPowerKind,Target> HeroPowerUsed;

        private Player winner = null;

        public bool GameOver => board.GameOver;
        public bool OpponentTurnPendingCompletion { get; private set; }

        public GameManager(
            Board board, TurnManager turnManager, Player playerOne, Player playerTwo,
            PlayerHand playerOneHand, PlayerHand playerTwoHand,
            AIController aiController, CombatInputController combatInputController,
            TMPro.TMP_Text gameOverText, UnityEngine.UI.Button playAgainButton,
            Func<bool> isMulliganComplete, Func<bool> isManualControlMode,
            Action onRefreshAll)
        {
            this.board = board;
            this.turnManager = turnManager;
            this.playerOne = playerOne;
            this.playerTwo = playerTwo;
            this.playerOneHand = playerOneHand;
            this.playerTwoHand = playerTwoHand;
            this.aiController = aiController;
            this.combatInputController = combatInputController;
            this.gameOverText = gameOverText;
            this.playAgainButton = playAgainButton;
            this.isMulliganComplete = isMulliganComplete;
            this.isManualControlMode = isManualControlMode;
            this.onRefreshAll = onRefreshAll;
        }

        public void OnHeroPowerClicked()
        {
            var actor = turnManager.CurrentPlayer;
            if (CanUseHeroPower(actor)) TryUseHeroPower(actor, DefaultPowerTarget(actor));
        }

        // For the AI and scenes without aiming controls, use the opposing hero
        // for Fireblast. A human can explicitly choose a friendly target instead.
        private Target DefaultPowerTarget(Player owner) =>
            new Target(owner.Power == HeroPowerKind.ArmorUp ? owner : board.GetOpponent(owner));

        public bool CanUseHeroPower(Player owner, bool ai = false)
        {
            if (!HeroPower.CanUse(owner, board) || !isMulliganComplete()) return false;
            if (ai) return owner == playerTwo && !isManualControlMode() && OpponentTurnPendingCompletion;
            return (owner != playerTwo || isManualControlMode()) && !OpponentTurnPendingCompletion &&
                IsPresentationBusy?.Invoke() != true && IsInputLocked?.Invoke() != true;
        }

        public bool TryUseHeroPower(Player owner, Target target, bool ai = false)
        {
            if (!CanUseHeroPower(owner, ai) ||
                !HeroPower.TryUse(owner, target, board, () => NotifyPowerUsed(owner, target))) return false;
            AfterGameAction();
            return true;
        }

        private void NotifyPowerUsed(Player owner, Target target)
        {
            var observers = HeroPowerUsed;
            if (observers == null) return;
            foreach (Action<Player, HeroPowerKind, Target> observer in observers.GetInvocationList())
            {
                try { observer(owner, owner.Power, target); }
                catch (Exception error) { Debug.LogException(error); }
            }
        }

        public void AfterGameAction()
        {
            if (board.IsResolvingAction) return;
            board.RemoveDeadMinions();
            combatInputController.ClearSelectionIfDead();

            CheckWinCondition();
            // Views derive their enabled/ready states from GameOver. Resolve a lethal
            // action first so the HUD is correct even when no presentation component
            // will issue another refresh after the action.
            onRefreshAll?.Invoke();
        }

        public void OnEndTurnClicked()
        {
            if (!board.CanAct(turnManager.CurrentPlayer) || OpponentTurnPendingCompletion) return;
            if(IsPresentationBusy!=null&&IsPresentationBusy())return;
            if (!isMulliganComplete()) return;

            combatInputController.ClearSelection();
            turnManager.EndTurn();
            DrawForCurrentPlayer();
            Debug.Log($"Turn {turnManager.TurnNumber}: {turnManager.CurrentPlayer.PlayerName}'s turn. Mana: {turnManager.CurrentPlayer.CurrentMana}/{turnManager.CurrentPlayer.MaxMana}");
            CheckWinCondition();

            PlayOpponentTurnIfNeeded();
            AfterGameAction();
        }

        private void PlayOpponentTurnIfNeeded()
        {
            if (board.CanAct(playerTwo) && !isManualControlMode())
            {
                OpponentTurnPendingCompletion = true;
                aiController.TakeTurn();
                CheckWinCondition();
                if (CanUseHeroPower(playerTwo, true)) TryUseHeroPower(playerTwo, DefaultPowerTarget(playerTwo), true);
                CheckWinCondition();

                TryCompleteOpponentTurn();
            }
        }

        // Retain the opponent's turn while accepted presentation plays. Human decision
        // time starts only after the queue drains; pure-rule callers still finish inline.
        public bool TryCompleteOpponentTurn()
        {
            if (!OpponentTurnPendingCompletion || !board.CanAct(playerTwo)) return false;
            if(IsPresentationBusy!=null&&IsPresentationBusy())return false;
            OpponentTurnPendingCompletion=false;
            turnManager.EndTurn();
            DrawForCurrentPlayer();
            Debug.Log($"Turn {turnManager.TurnNumber}: {turnManager.CurrentPlayer.PlayerName}'s turn. Mana: {turnManager.CurrentPlayer.CurrentMana}/{turnManager.CurrentPlayer.MaxMana}");
            AfterGameAction();
            return true;
        }

        // RULE CHANGE (turn-1 draw), self-contained so it can be reverted on its own: the first
        // player draws at the start of turn 1, as in Hearthstone. Every other turn's draw still
        // happens in OnEndTurnClicked right after turnManager.EndTurn() - this is only the one
        // turn that has no preceding EndTurn to hang the draw off. Called once per game from
        // EffectTester.OnMulliganComplete, i.e. after BOTH mulligans (the AI's runs inside
        // BeginNewGame, before the mulligan UI is even shown), so the drawn card can't be
        // mulliganed. Same draw -> log -> win-check sequence as OnEndTurnClicked's draws, via the
        // same DrawForCurrentPlayer/PlayerHand.DrawCard path (hand-size burn, fatigue). The
        // caller refreshes the UI afterwards.
        public void BeginFirstTurn()
        {
            if (!board.CanAct(turnManager.CurrentPlayer)) return;

            DrawForCurrentPlayer();
            Debug.Log($"Turn {turnManager.TurnNumber}: {turnManager.CurrentPlayer.PlayerName}'s turn. Mana: {turnManager.CurrentPlayer.CurrentMana}/{turnManager.CurrentPlayer.MaxMana}");
            CheckWinCondition();
            PlayOpponentTurnIfNeeded();
        }

        private void DrawForCurrentPlayer()
        {
            if (turnManager.CurrentPlayer == playerOne)
            {
                playerOneHand.DrawCard();
            }
            else
            {
                playerTwoHand.DrawCard();
            }
        }

        private void CheckWinCondition()
        {
            if (!board.TryCommitResult()) return;
            OpponentTurnPendingCompletion = false;

            bool p1Dead = playerOne.Health <= 0;
            bool p2Dead = playerTwo.Health <= 0;

            // Both evaluated before branching, so a simultaneous double-KO (e.g. mutual lethal
            // combat damage resolved in the same AfterGameAction) is caught as a draw instead
            // of the old first-checked-wins bias always awarding Player Two.
            if (p1Dead && p2Dead)
            {
                Debug.Log("*** Draw! ***");

                if (gameOverText != null)
                {
                    gameOverText.gameObject.SetActive(true);
                    gameOverText.text = "Draw!";
                }

                if (playAgainButton != null)
                {
                    playAgainButton.gameObject.SetActive(true);
                }
                return;
            }

            if (p1Dead)
            {
                winner = playerTwo;
            }
            else if (p2Dead)
            {
                winner = playerOne;
            }

            if (winner != null)
            {
                Debug.Log($"*** {winner.PlayerName} wins! ***");

                if (gameOverText != null)
                {
                    gameOverText.gameObject.SetActive(true);
                    gameOverText.text = $"{winner.PlayerName} wins!";
                }

                if (playAgainButton != null)
                {
                    playAgainButton.gameObject.SetActive(true);
                }
            }
        }
    }
}
