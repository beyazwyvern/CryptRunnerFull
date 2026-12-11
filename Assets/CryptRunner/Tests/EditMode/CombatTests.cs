using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // CombatSystem TESTS (damage, sword reach and AoE, cooldown)
    // Window / General / Test Runner

    public class CombatTests
    {
        // C01 (EP): Normal hit deals the base damage
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C01_NormalHitDealsBase()
        {
            Assert.AreEqual(10, CombatSystem.CalculateDamage(10, false));
        }

        // C02 (EP): Critty hit doubles the damage
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C02_CritDoubles()
        {
            Assert.AreEqual(20, CombatSystem.CalculateDamage(10, true));
        }

        // C03 (BVA): zero base damage deals nothing, even on a crit
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C03_ZeroBaseDealsNothingEvenOnCrit()
        {
            Assert.AreEqual(0, CombatSystem.CalculateDamage(0, true));
        }

        // C04 (EP): Negative base damage rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_C04_NegativeBaseRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CombatSystem.CalculateDamage(-1, false));
        }

        // C05 (BVA): dstance exactly equal to the attack reach is a hit
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Redundancy")]
        public void TC_C05_DistanceEqualsRangeIsHit()
        {
            Assert.IsTrue(CombatSystem.IsInRange(1.5f, 1.5f));
        }

        // C06 (BVA): distance just beyond range is a miss
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_C06_JustBeyondRangeIsMiss()
        {
            Assert.IsFalse(CombatSystem.IsInRange(1.51f, 1.5f));
        }

        // C07 (EP): distance well inside the reach is a hit
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C07_InsideRangeIsHit()
        {
            Assert.IsTrue(CombatSystem.IsInRange(0.5f, 1.5f));
        }

        // C08 (EP): negative distance is invalid returns false
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_C08_NegativeDistanceIsMiss()
        {
            Assert.IsFalse(CombatSystem.IsInRange(-1f, 1.5f));
        }

        // C09 (EP): target straight ahead is inside the sword arc
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C09_TargetStraightAheadIsInFront()
        {
            Assert.IsTrue(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(3f, 0f)));
        }

        // C10 (BVA): Target exactly at the side edge is counted inside the arc
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Redundancy")]
        public void TC_C10_TargetAtSideEdgeIsInFront()
        {
            Assert.IsTrue(CombatSystem.IsInFront(new Vec2(0f, 1f), new Vec2(1f, 0f)));
        }

        // C11 (BVA): Target just behind the side edge is outside the arc
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_C11_TargetJustBehindEdgeIsNotInFront()
        {
            Assert.IsFalse(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(-0.01f, 2f)));
        }

        // C12 (EP): target straight behind is outside the arc
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C12_TargetStraightBehindIsNotInFront()
        {
            Assert.IsFalse(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(-3f, 0f)));
        }

        // C13 (BVA): target on top of the attacker counts as in front
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_C13_TargetOnTopOfAttackerIsInFront()
        {
            Assert.IsTrue(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(0f, 0f)));
        }

        // C14 (EP): 0 facing vector rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_C14_ZeroFacingRejected()
        {
            Assert.Throws<ArgumentException>(() => CombatSystem.IsInFront(new Vec2(0f, 0f), new Vec2(1f, 0f)));
        }

        // K01 (EP): new cooldown primed
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_K01_NewCooldownReady()
        {
            Assert.IsTrue(new AttackCooldown(1f).CanAttack);
        }

        // K02 (EP): attacking starts the cooldown
        [Test, Category("Verification"), Category("Correctness"), Category("Visibility")]
        public void TC_K02_AttackStartsCooldown()
        {
            var c = new AttackCooldown(1f);
            Assert.IsTrue(c.TryAttack());
            Assert.IsFalse(c.CanAttack);
        }

        // K03 (EP): second attack during cooldown is refused
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction")]
        public void TC_K03_SecondAttackRefused()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            Assert.IsFalse(c.TryAttack());
        }

        // K04 (BVA): partial tick keeps cooldown active
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_K04_PartialTickStillCooling()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            c.Tick(0.5f);
            Assert.IsFalse(c.CanAttack);
        }

        // K05 (BVA): tick equal to duration rearm
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_K05_FullTickRearms()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            c.Tick(1f);
            Assert.IsTrue(c.CanAttack);
        }

        // K06 (EP): overlong tick does not bank extra time for later
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_K06_OverlongTickDoesNotBankTime()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            c.Tick(5f);
            Assert.IsTrue(c.TryAttack());
            c.Tick(0.9f);
            Assert.IsFalse(c.CanAttack);
        }

        // K07 (BVA): Zero duration rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_K07_ZeroDurationRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new AttackCooldown(0f));
        }

        // K08 (EP): negative delta time rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_K08_NegativeDeltaRejected()
        {
            var c = new AttackCooldown(1f);
            Assert.Throws<ArgumentOutOfRangeException>(() => c.Tick(-0.1f));
        }
    }
}
