using System;

namespace RogueMini.Core
{
    // coins (the score) and health potions (max 3 by default)


    public class Inventory
    {
        public const int MaxPotions = 3;     
        // you cannot carry more potions than this
        public const int PotionHeal = 25;
        // one potion heals up to 25 HP or until max health is capped
        public const int PotionSellPrice = 1;      
        // coins (extra score) you get for a potion found while carrying the maximum amount of pots
        public bool PotionsFull { get { return Potions >= MaxPotions; } }
        // True when the bag already holds the maximum number of potions

        public int Coins { get; private set; }
        public int Potions { get; private set; }

        // tries to pick up an item, returns true if it was successfully taken
        // sells excess picked up potions to get coins instead
        public bool Collect(LootType type)
        {
            switch (type)
            {
                case LootType.Coin:
                    Coins++;
                    return true;
                case LootType.HealthPotion:
                    if (PotionsFull)
                    {
                        Coins += PotionSellPrice;     
                        return true;
                    }
                    Potions++;
                    return true;
                default:
                    return false;
            }
        }

        // drinks one potion. returns true if a potion was used.
        // refused when you have no potion, at full health, both, or are deadge
        public bool UsePotion(Health health)
        {
            if (health == null) throw new ArgumentNullException(nameof(health));
            if (Potions <= 0) return false;
            if (health.IsDead || health.Current == health.Max) return false;

            health.Heal(PotionHeal);
            Potions--;
            return true;
        }
    }
}
