using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Health TESTS (damage, healing, limits, death) and maybe the psychological well being of the protagonist, nobody asks them how they feel
    // Window / General / Test Runner

    public class HealthTests
    {
        // H01 (EP): new Health starts full and alive
        [Test, Category("Verification"), Category("Correctness"), Category("Redundancy"), Category("Partition")]
        public void TC_H01_NewHealthIsFullAndAlive()
        {
            var h = new Health(100);
            Assert.AreEqual(100, h.Current);
            Assert.AreEqual(100, h.Max);
            Assert.IsFalse(h.IsDead);
        }

        // H02 (BVA): Constructor rejects zero max HP
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H02_CtorRejectsZero()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(0));
        }

        // H03 (EP): Constructor rejects negative max HP
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H03_CtorRejectsNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(-5));
        }

        // H04 (EP): normal damage reduces HP
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_H04_NormalDamage()
        {
            var h = new Health(100);
            Assert.AreEqual(30, h.TakeDamage(30));
            Assert.AreEqual(70, h.Current);
        }

        // H05 (BVA): Zero damage changes nothing
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_H05_ZeroDamageChangesNothing()
        {
            var h = new Health(100);
            Assert.AreEqual(0, h.TakeDamage(0));
            Assert.AreEqual(100, h.Current);
        }

        // H06 (BVA): negative damage rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_H06_NegativeDamageRejected()
        {
            var h = new Health(100);
            Assert.Throws<ArgumentOutOfRangeException>(() => h.TakeDamage(-1));
        }

        // H07 (BVA): Damage = current HP kills exactly died fires once
        [Test, Category("Verification"), Category("Safety"), Category("Visibility"), Category("Sensitivity")]
        public void TC_H07_ExactKillRaisesDiedOnce()
        {
            var h = new Health(100);
            int died = 0;
            h.Died += () => died++;
            Assert.AreEqual(100, h.TakeDamage(100));
            Assert.AreEqual(0, h.Current);
            Assert.IsTrue(h.IsDead);
            Assert.AreEqual(1, died);
        }

        // H08 (BVA): Damage = current-1 leaves 1 HP :P
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_H08_OneHpLeft()
        {
            var h = new Health(100);
            int died = 0;
            h.Died += () => died++;
            Assert.AreEqual(99, h.TakeDamage(99));
            Assert.AreEqual(1, h.Current);
            Assert.IsFalse(h.IsDead);
            Assert.AreEqual(0, died);
        }

        // H09 (EP): Overkill damage clamps at 0
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H09_OverkillClampsAtZero()
        {
            var h = new Health(100);
            Assert.AreEqual(100, h.TakeDamage(150));
            Assert.AreEqual(0, h.Current);
        }

        // H10 (EP): Damaging a dead entity does nothing (out of respect)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Visibility")]
        public void TC_H10_DamagingDeadDoesNothing()
        {
            var h = new Health(100);
            int died = 0;
            h.Died += () => died++;
            h.TakeDamage(100);
            Assert.AreEqual(0, h.TakeDamage(10));
            Assert.AreEqual(1, died);
        }

        // H11 (EP): Normal heal
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_H11_NormalHeal()
        {
            var h = new Health(100);
            h.TakeDamage(50);
            Assert.AreEqual(20, h.Heal(20));
            Assert.AreEqual(70, h.Current);
        }

        // H12 (BVA): Heal beyond max is capped
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H12_HealCappedAtMax()
        {
            var h = new Health(100);
            h.TakeDamage(10);
            Assert.AreEqual(10, h.Heal(50));
            Assert.AreEqual(100, h.Current);
        }

        // H13 (EP): Cannot heal a CORPSE
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_H13_CannotHealDead()
        {
            var h = new Health(100);
            h.TakeDamage(100);
            Assert.AreEqual(0, h.Heal(10));
            Assert.AreEqual(0, h.Current);
        }

        // H14 (BVA): Negative heal rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_H14_NegativeHealRejected()
        {
            var h = new Health(100);
            Assert.Throws<ArgumentOutOfRangeException>(() => h.Heal(-1));
        }

        // H15 (BVA): Heal at full HP restores nothing
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_H15_HealAtFullRestoresNothing()
        {
            var h = new Health(100);
            Assert.AreEqual(0, h.Heal(10));
            Assert.AreEqual(100, h.Current);
        }
    }
}
