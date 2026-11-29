using System.Collections.Generic;

namespace HearthstoneClone.Core
{
    public class Player
    {
        public string PlayerName;
        public int Health;
        public int MaxHealth;
        public int Armor;
        public int CurrentMana;
        public int MaxMana;
        public List<Minion> BoardMinions = new List<Minion>();
        public int FatigueDamage = 0;
        public bool HasUsedHeroPowerThisTurn = false;
        public bool IsFrozen;
        public bool HasAttackedThisTurn;

        public Player(string playerName, int startingHealth = 30)
        {
            PlayerName = playerName;
            Health = startingHealth;
            MaxHealth = startingHealth;
        }

        public void TakeDamage(int amount)
        {
            if(amount<=0)return;
            int absorbed=System.Math.Min(Armor,amount);
            Armor-=absorbed;Health-=amount-absorbed;
        }

        public void Freeze() => IsFrozen = true;

        // Same owner-end rule as minions. A hero frozen after attacking must miss
        // its next owner attack phase; a ready frozen hero thaws at this turn end.
        public void EndTurn()
        {
            if (IsFrozen && !HasAttackedThisTurn) IsFrozen = false;
        }

        public void ResetForNewTurn() => HasAttackedThisTurn = false;
    }
}
