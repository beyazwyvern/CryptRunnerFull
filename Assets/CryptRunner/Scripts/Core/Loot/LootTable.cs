using System;

namespace RogueMini.Core
{
    // decides what a dead enemy drops.
    // the random number is passed in from outside so the tests can use fixed numbers instead of real randomness

    // >roll 0.00 up to 0.50 -> (50% chance) nothing
    // >roll 0.50 up to 0.80 -> (30% chance) coin
    // >roll 0.80 up to 1.00 -> (20% chance) health pot
    // up to does not include the max number

    public static class LootTable
    {
        public const double NoneThreshold = 0.50;
        public const double CoinThreshold = 0.80;

        // roll must be at least 0 and below 1
        // reject and throw exception if 1.0, incident INC-01 in the report).
        public static LootType Roll(double roll)
        {
            if (roll < 0.0 || roll >= 1.0) throw new ArgumentOutOfRangeException(nameof(roll));
            if (roll < NoneThreshold) return LootType.None;
            if (roll < CoinThreshold) return LootType.Coin;
            return LootType.HealthPotion;
        }
    }
}
