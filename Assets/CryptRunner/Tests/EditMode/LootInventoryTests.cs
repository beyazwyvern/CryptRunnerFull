using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Loot & Inventory TESTS (coins, potions, general expandable enemy drops)
    // Window / General / Test Runner

    public class LootInventoryTests
    {
        // L01 (BVA): Lowest roll should do nothing
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_L01_LowestRoll()
        {
            Assert.AreEqual(LootType.None, LootTable.Roll(0.0));
        }

        // L02 (BVA): Just below 0.50 does nothing
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_L02_JustBelowHalf()
        {
            Assert.AreEqual(LootType.None, LootTable.Roll(0.4999));
        }

        // L03 (BVA): Exactly 0.50 results in coin drop
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Redundancy")]
        public void TC_L03_ExactlyHalfIsCoin()
        {
            Assert.AreEqual(LootType.Coin, LootTable.Roll(0.50));
        }

        // L04 (BVA): Just below 0.80 results in coin
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_L04_JustBelow080()
        {
            Assert.AreEqual(LootType.Coin, LootTable.Roll(0.7999));
        }

        // L05 (BVA): Exactly 0.80 results in potion
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Redundancy")]
        public void TC_L05_Exactly080IsPotion()
        {
            Assert.AreEqual(LootType.HealthPotion, LootTable.Roll(0.80));
        }

        // L06 (BVA): Highest valid roll results in potion
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_L06_HighestValidRoll()
        {
            Assert.AreEqual(LootType.HealthPotion, LootTable.Roll(0.9999));
        }

        // L07 (BVA): Negative roll rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_L07_NegativeRollRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LootTable.Roll(-0.01));
        }

        // L08 (BVA): Roll of 1.0 rejected, range is 0,1
        [Test, Category("Verification"), Category("Robustness"), Category("Feedback"), Category("Restriction")]
        public void TC_L08_RollOfOneRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LootTable.Roll(1.0));
        }

        // L09 (EP): Drop distribution matches table
        [Test, Category("Verification"), Category("Reliability"), Category("Redundancy"), Category("Restriction"), Category("Partition")]
        public void TC_L09_DistributionMatchesTable()
        {
            int none = 0, coin = 0, pot = 0;
            for (int i = 0; i < 10000; i++)
            {
                switch (LootTable.Roll(i / 10000.0))
                {
                    case LootType.None:
                        none++;
                        break;
                    case LootType.Coin:
                        coin++;
                        break;
                    case LootType.HealthPotion:
                        pot++;
                        break;
                }
            }
            Assert.AreEqual(5000, none);
            Assert.AreEqual(3000, coin);
            Assert.AreEqual(2000, pot);
        }

        // I01 (EP): Collect coin
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_I01_CollectCoin()
        {
            var i = new Inventory();
            Assert.IsTrue(i.Collect(LootType.Coin));
            Assert.AreEqual(1, i.Coins);
        }

        // I02 (EP): Collect potion
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_I02_CollectPotion()
        {
            var i = new Inventory();
            Assert.IsTrue(i.Collect(LootType.HealthPotion));
            Assert.AreEqual(1, i.Potions);
        }

        // I03 (BVA): max potion cap is enforced, potions more than max cap is not rejected, it instead turns into bonus coin, which is seperately tested on I11
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_I03_PotionCap()
        {
            var i = new Inventory();
            for (int n = 0; n < Inventory.MaxPotions; n++)
            Assert.IsTrue(i.Collect(LootType.HealthPotion));
            i.Collect(LootType.HealthPotion);
            Assert.AreEqual(Inventory.MaxPotions, i.Potions);
        }

        // I04 (EP): Collecting "None" is rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_I04_CollectNoneRejected()
        {
            var i = new Inventory();
            Assert.IsFalse(i.Collect(LootType.None));
            Assert.AreEqual(0, i.Coins);
            Assert.AreEqual(0, i.Potions);
        }

        // I05 (EP): Potion heals 25 and is consumed
        [Test, Category("Verification"), Category("Correctness"), Category("Redundancy"), Category("Visibility")]
        public void TC_I05_PotionHealsAndIsConsumed()
        {
            var i = new Inventory();
            i.Collect(LootType.HealthPotion);
            var h = new Health(100);
            h.TakeDamage(50);
            Assert.IsTrue(i.UsePotion(h));
            Assert.AreEqual(75, h.Current);
            Assert.AreEqual(0, i.Potions);
        }

        // I06 (EP): cannot use potions if you don't have any
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_I06_NoPotionCannotUse()
        {
            var i = new Inventory();
            var h = new Health(100);
            h.TakeDamage(50);
            Assert.IsFalse(i.UsePotion(h));
            Assert.AreEqual(50, h.Current);
        }

        // I07 (EP): potion matches missing HP if full value would result in max HP
        [Test, Category("Verification"), Category("Correctness"), Category("Visibility"), Category("Sensitivity")]
        public void TC_I07_NotWastedAtFullHp()
        {
            var i = new Inventory();
            i.Collect(LootType.HealthPotion);
            var hp = new Health(100);
            Assert.IsFalse(i.UsePotion(hp));
            Assert.AreEqual(hp.Max, hp.Current);
            Assert.AreEqual(1, i.Potions);
        }

        // I08 (BVA): Potion near full HP heals only the missing amount
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_I08_NearFullHealsOnlyMissing()
        {
            var i = new Inventory();
            i.Collect(LootType.HealthPotion);
            var h = new Health(100);
            h.TakeDamage(10);
            Assert.IsTrue(i.UsePotion(h));
            Assert.AreEqual(100, h.Current);
            Assert.AreEqual(0, i.Potions);
        }

        // I09 (EP): Cannot use potion on a dead player
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_I09_CannotUseOnDead()
        {
            var i = new Inventory();
            i.Collect(LootType.HealthPotion);
            var h = new Health(100);
            h.TakeDamage(100);
            Assert.IsFalse(i.UsePotion(h));
            Assert.AreEqual(1, i.Potions);
        }

        // I10 (EP): Null health is rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_I10_NullHealthRejected()
        {
            var i = new Inventory();
            Assert.Throws<ArgumentNullException>(() => i.UsePotion(null));
        }

        // I11 (EP): Sold above maximum potion for bonus coin upon pickup
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_I11_PotionAtCapSoldForCoin()
        {
            var i = new Inventory();
            for (int n = 0; n < Inventory.MaxPotions; n++)
                i.Collect(LootType.HealthPotion);
            Assert.IsTrue(i.Collect(LootType.HealthPotion));
            Assert.AreEqual(Inventory.MaxPotions, i.Potions);
            Assert.AreEqual(Inventory.PotionSellPrice, i.Coins);
        }
    }
}
