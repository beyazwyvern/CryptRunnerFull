using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Health TESTS (damage, healing, limits, death) and maybe the psychological well being of the protagonist, nobody asks them how they feel
    // Window / General / Test Runner
    // H01 - H15 in Project Report Test Results

    public class HealthTests
    {
        // ---- Constructor and starting state ----

        // H01 (EP): New Health starts full and alive.
        //   Input: Health(100)  ->  Expected: Current=100, Max=100, IsDead=false
        //   Fault it targets: Initialisation fault -> wrong starting HP
        [Test, Category("Verification"), Category("Correctness"), Category("Redundancy"), Category("Partition")]
        public void TC_H01_NewHealthIsFullAndAlive()
        {
            var h = new Health(100);
            Assert.AreEqual(100, h.Current);
            Assert.AreEqual(100, h.Max);
            Assert.IsFalse(h.IsDead);
        }

        // H02 (BVA): Constructor rejects zero max HP.
        //   Input: Health(0)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check -> invalid object (robustness)
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H02_CtorRejectsZero()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(0));
        }

        // H03 (EP): Constructor rejects negative max HP.
        //   Input: Health(-5)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check -> invalid object (robustness)
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H03_CtorRejectsNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(-5));
        }

        // ---- TakeDamage ----

        // H04 (EP): Normal damage reduces HP.
        //   Input: TakeDamage(30) on 100 HP  ->  Expected: Current=70, returns 30
        //   Fault it targets: Wrong arithmetic -> wrong HP after damage
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_H04_NormalDamage()
        {
            var h = new Health(100);
            Assert.AreEqual(30, h.TakeDamage(30));
            Assert.AreEqual(70, h.Current);
        }

        // H05 (BVA): Zero damage changes nothing.
        //   Input: TakeDamage(0)  ->  Expected: Current=100, returns 0
        //   Fault it targets: Boundary: zero amount (off-by-one)
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_H05_ZeroDamageChangesNothing()
        {
            var h = new Health(100);
            Assert.AreEqual(0, h.TakeDamage(0));
            Assert.AreEqual(100, h.Current);
        }

        // H06 (BVA): Negative damage rejected.
        //   Input: TakeDamage(-1)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check -> damage heals target
        //   Report: Checks only that the exception is thrown, not that the state is unchanged (UL-07, R10)
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_H06_NegativeDamageRejected()
        {
            var h = new Health(100);
            Assert.Throws<ArgumentOutOfRangeException>(() => h.TakeDamage(-1));
        }

        // H07 (BVA): Damage = current HP kills exactly; Died fires once.
        //   Input: TakeDamage(100) on 100 HP  ->  Expected: Current=0, IsDead=true, Died raised 1x
        //   Fault it targets: Off-by-one at kill boundary -> death missed or event twice (P2)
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

        // H08 (BVA): Damage = current-1 leaves 1 HP.
        //   Input: TakeDamage(99) on 100 HP  ->  Expected: Current=1, IsDead=false, Died not raised
        //   Fault it targets: Off-by-one -> premature death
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

        // H09 (EP): Overkill damage clamps at 0.
        //   Input: TakeDamage(150) on 100 HP  ->  Expected: Current=0 (not negative), returns 100
        //   Fault it targets: Missing clamp -> negative HP (invariant P1)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H09_OverkillClampsAtZero()
        {
            var h = new Health(100);
            Assert.AreEqual(100, h.TakeDamage(150));
            Assert.AreEqual(0, h.Current);
        }

        // H10 (EP): Damaging a dead entity does nothing.
        //   Input: TakeDamage(10) after death  ->  Expected: returns 0, Died raised only once in total
        //   Fault it targets: Missing dead check -> Died raised twice (P2)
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

        // ---- Heal ----

        // H11 (EP): Normal heal.
        //   Input: Heal(20) on 50/100  ->  Expected: Current=70, returns 20
        //   Fault it targets: Wrong arithmetic -> wrong HP after heal
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_H11_NormalHeal()
        {
            var h = new Health(100);
            h.TakeDamage(50);
            Assert.AreEqual(20, h.Heal(20));
            Assert.AreEqual(70, h.Current);
        }

        // H12 (BVA): Heal beyond max is capped.
        //   Input: Heal(50) on 90/100  ->  Expected: Current=100, returns 10
        //   Fault it targets: Missing cap -> HP above Max (invariant P1)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Sensitivity")]
        public void TC_H12_HealCappedAtMax()
        {
            var h = new Health(100);
            h.TakeDamage(10);
            Assert.AreEqual(10, h.Heal(50));
            Assert.AreEqual(100, h.Current);
        }

        // H13 (EP): Cannot heal the dead.
        //   Input: Heal(10) after death  ->  Expected: returns 0, Current=0
        //   Fault it targets: Missing dead check -> revival (P2)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_H13_CannotHealDead()
        {
            var h = new Health(100);
            h.TakeDamage(100);
            Assert.AreEqual(0, h.Heal(10));
            Assert.AreEqual(0, h.Current);
        }

        // H14 (BVA): Negative heal rejected.
        //   Input: Heal(-1)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check -> heal damages target
        //   Report: Checks only that the exception is thrown, not that the state is unchanged (UL-07, R10)
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_H14_NegativeHealRejected()
        {
            var h = new Health(100);
            Assert.Throws<ArgumentOutOfRangeException>(() => h.Heal(-1));
        }

        // H15 (BVA): Heal at full HP restores nothing.
        //   Input: Heal(10) on 100/100  ->  Expected: returns 0, Current=100
        //   Fault it targets: Boundary: heal at Max
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_H15_HealAtFullRestoresNothing()
        {
            var h = new Health(100);
            Assert.AreEqual(0, h.Heal(10));
            Assert.AreEqual(100, h.Current);
        }
    }
}
