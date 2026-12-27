using System.Collections.Generic;

namespace HearthstoneClone.Core
{
    public enum HeroKind { Jaina, Garrosh }

    public class Player
    {
        public HeroKind Hero { get; }
        public HeroPowerKind Power { get; }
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

        public Player(string playerName, int startingHealth = 30, HeroKind hero = HeroKind.Jaina)
        {
            Hero = hero;
            Power = hero switch
            {
                HeroKind.Jaina => HeroPowerKind.Fireblast,
                HeroKind.Garrosh => HeroPowerKind.ArmorUp,
                _ => throw new System.ArgumentOutOfRangeException(nameof(hero))
            };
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
