using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // CombatSystem TESTS (damage, sword reach and AoE, cooldown)
    // Window / General / Test Runner
    // C01 - C14 in Project Report Test Results

    public class CombatTests
    {
        // ---- Damage formula: damage = base, doubled on a critical hit. ----

        // C01 (EP): Normal hit deals the base damage.
        // Input: base 10, no crit  ->  Expected: 10
        // Fault it targets: Wrong arithmetic in base formula
        // Report: Basis path A-C-E-exit of CalculateDamage
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C01_NormalHitDealsBase()
        {
            Assert.AreEqual(10, CombatSystem.CalculateDamage(10, false));
        }

        // C02 (EP): Critical hit doubles the damage.
        //   Input: base 10, crit  ->  Expected: 20
        //   Fault it targets: Wrong crit multiplier
        //   Report: Basis path A-C-D-exit of CalculateDamage
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C02_CritDoubles()
        {
            Assert.AreEqual(20, CombatSystem.CalculateDamage(10, true));
        }

        // C03 (BVA): Zero base damage deals nothing, even on a crit.
        //   Input: base 0, crit  ->  Expected: 0
        //   Fault it targets: Special case: zero base damage
        //   Report: Basis path A-C-D-exit of CalculateDamage
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C03_ZeroBaseDealsNothingEvenOnCrit()
        {
            Assert.AreEqual(0, CombatSystem.CalculateDamage(0, true));
        }

        // C04 (EP): Negative base damage rejected.
        //   Input: base -1  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check (robustness)
        //   Report: Basis path A-B-exit of CalculateDamage
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_C04_NegativeBaseRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CombatSystem.CalculateDamage(-1, false));
        }

        // ---- Range check with the player's attack reach (1.5). ----

        // C05 (BVA): Distance exactly equal to the attack reach is a hit.
        //   Input: IsInRange(1.5, 1.5)  ->  Expected: true
        //   Fault it targets: Relational operator fault -> hit at exact range missed
        //   Report: MC/DC of IsInRange: case (T,T) -> true
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Redundancy")]
        public void TC_C05_DistanceEqualsRangeIsHit()
        {
            Assert.IsTrue(CombatSystem.IsInRange(1.5f, 1.5f));
        }

        // C06 (BVA): Distance just beyond range is a miss.
        //   Input: IsInRange(1.51, 1.5)  ->  Expected: false
        //   Fault it targets: Range check too generous
        //   Report: MC/DC of IsInRange: case (T,F) -> false
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_C06_JustBeyondRangeIsMiss()
        {
            Assert.IsFalse(CombatSystem.IsInRange(1.51f, 1.5f));
        }

        // C07 (EP): Distance well inside the reach is a hit.
        //   Input: IsInRange(0.5, 1.5)  ->  Expected: true
        //   Fault it targets: Correctness inside range
        //   Report: MC/DC of IsInRange: case (T,T) -> true
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C07_InsideRangeIsHit()
        {
            Assert.IsTrue(CombatSystem.IsInRange(0.5f, 1.5f));
        }

        // C08 (EP): Negative distance is invalid -> false.
        //   Input: IsInRange(-1, 1.5)  ->  Expected: false
        //   Fault it targets: Invalid distance handled safely
        //   Report: MC/DC of IsInRange: case (F,-) -> false
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_C08_NegativeDistanceIsMiss()
        {
            Assert.IsFalse(CombatSystem.IsInRange(-1f, 1.5f));
        }

        // ---- Sword arc: the half circle in front of the player (facing direction +-90 degrees, edge inclusive). ----

        // C09 (EP): Target straight ahead is inside the sword arc.
        //   Input: facing (1,0), target offset (3,0)  ->  Expected: true
        //   Fault it targets: Arc check wrong for the main direction
        //   Report: MC/DC of the zero-facing check in IsInFront: case (F,-) -> no throw
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C09_TargetStraightAheadIsInFront()
        {
            Assert.IsTrue(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(3f, 0f)));
        }

        // C10 (BVA): Target exactly at the side edge (90 degrees) is inside the arc.
        //   Input: facing (0,1), target offset (1,0)  ->  Expected: true
        //   Fault it targets: Relational operator fault (>= vs >) -> arc edge missed
        //   Report: MC/DC of the zero-facing check in IsInFront: case (T,F) -> no throw
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Redundancy")]
        public void TC_C10_TargetAtSideEdgeIsInFront()
        {
            Assert.IsTrue(CombatSystem.IsInFront(new Vec2(0f, 1f), new Vec2(1f, 0f)));
        }

        // C11 (BVA): Target just behind the side edge is outside the arc.
        //   Input: facing (1,0), target offset (-0.01,2)  ->  Expected: false
        //   Fault it targets: Arc too wide (hits enemies behind the player)
        //   Report: MC/DC of the zero-facing check in IsInFront: case (F,-) -> no throw
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_C11_TargetJustBehindEdgeIsNotInFront()
        {
            Assert.IsFalse(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(-0.01f, 2f)));
        }

        // C12 (EP): Target straight behind is outside the arc.
        //   Input: facing (1,0), target offset (-3,0)  ->  Expected: false
        //   Fault it targets: Arc check wrong for the opposite direction
        //   Report: MC/DC of the zero-facing check in IsInFront: case (F,-) -> no throw
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_C12_TargetStraightBehindIsNotInFront()
        {
            Assert.IsFalse(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(-3f, 0f)));
        }

        // C13 (BVA): Target on top of the attacker counts as in front [single].
        //   Input: facing (1,0), target offset (0,0)  ->  Expected: true
        //   Fault it targets: Zero offset mishandled (special value)
        //   Report: MC/DC of the zero-facing check in IsInFront: case (F,-) -> no throw
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_C13_TargetOnTopOfAttackerIsInFront()
        {
            Assert.IsTrue(CombatSystem.IsInFront(new Vec2(1f, 0f), new Vec2(0f, 0f)));
        }

        // C14 (EP): Zero facing vector rejected [error].
        //   Input: facing (0,0)  ->  Expected: ArgumentException
        //   Fault it targets: Missing input check (robustness)
        //   Report: MC/DC of the zero-facing check in IsInFront: case (T,T) -> throws
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_C14_ZeroFacingRejected()
        {
            Assert.Throws<ArgumentException>(() => CombatSystem.IsInFront(new Vec2(0f, 0f), new Vec2(1f, 0f)));
        }

        // ---- AttackCooldown: the timer behind the sword cooldown (0.4 s) and the enemy hit cooldown (1 s) ----

        // K01 (EP): New cooldown is ready.
        //   Input: AttackCooldown(1.0)  ->  Expected: CanAttack=true
        //   Fault it targets: Initialisation fault -> cannot attack at start
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_K01_NewCooldownReady()
        {
            Assert.IsTrue(new AttackCooldown(1f).CanAttack);
        }

        // K02 (EP): Attacking starts the cooldown.
        //   Input: TryAttack()  ->  Expected: returns true; CanAttack=false
        //   Fault it targets: State not updated -> no cooldown
        [Test, Category("Verification"), Category("Correctness"), Category("Visibility")]
        public void TC_K02_AttackStartsCooldown()
        {
            var c = new AttackCooldown(1f);
            Assert.IsTrue(c.TryAttack());
            Assert.IsFalse(c.CanAttack);
        }

        // K03 (EP): Second attack during cooldown is refused.
        //   Input: TryAttack(); TryAttack()  ->  Expected: 2nd returns false
        //   Fault it targets: Missing rate limit -> attack spam
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction")]
        public void TC_K03_SecondAttackRefused()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            Assert.IsFalse(c.TryAttack());
        }

        // K04 (BVA): Partial tick keeps cooldown active.
        //   Input: TryAttack(); Tick(0.5)  ->  Expected: CanAttack=false
        //   Fault it targets: Premature re-arm
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_K04_PartialTickStillCooling()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            c.Tick(0.5f);
            Assert.IsFalse(c.CanAttack);
        }

        // K05 (BVA): Tick equal to duration re-arms.
        //   Input: TryAttack(); Tick(1.0)  ->  Expected: CanAttack=true
        //   Fault it targets: Boundary: tick = duration
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity")]
        public void TC_K05_FullTickRearms()
        {
            var c = new AttackCooldown(1f);
            c.TryAttack();
            c.Tick(1f);
            Assert.IsTrue(c.CanAttack);
        }

        // K06 (EP): Over-long tick does not bank extra time.
        //   Input: Tick(5.0) then attack, Tick(0.9)  ->  Expected: 2nd cooldown still active
        //   Fault it targets: Accumulation fault -> banked time, faster attacks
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

        // K07 (BVA): Zero duration rejected.
        //   Input: AttackCooldown(0)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check (robustness)
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction")]
        public void TC_K07_ZeroDurationRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new AttackCooldown(0f));
        }

        // K08 (EP): Negative delta time rejected.
        //   Input: Tick(-0.1)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check (robustness)
        //   Report: Checks only that the exception is thrown, not that the state is unchanged (UL-07, R10)
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_K08_NegativeDeltaRejected()
        {
            var c = new AttackCooldown(1f);
            Assert.Throws<ArgumentOutOfRangeException>(() => c.Tick(-0.1f));
        }
    }
}
