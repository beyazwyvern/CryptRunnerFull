using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Movement TESTS (keys and velocity interactions, level boundaries, vec2)
    // Window / General / Test Runner
    // M01 - M15 in Project Report Test Results

    public class MovementTests
    {
        private const float Tol = 0.001f;
        private static void AssertVel(Vec2 v, float x, float y)
        { Assert.AreEqual(x, v.X, Tol); Assert.AreEqual(y, v.Y, Tol); }

        // M01 (EP): No key pressed results in no player movement
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_M01_NoInput()
        {
            AssertVel(MovementCalculator.ComputeVelocity(0f, 0f, 5f), 0f, 0f);
        }

        // M02 (EP): Left key moves left at full speed
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_M02_LeftKey()
        {
            AssertVel(MovementCalculator.ComputeVelocity(-1f, 0f, 5f), -5f, 0f);
        }

        // M03 (EP): Up key moves up at full speed
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_M03_UpKey()
        {
            AssertVel(MovementCalculator.ComputeVelocity(0f, 1f, 10f), 0f, 10f);
        }

        // M04 (EP): Full input moves at full speed
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_M04_FullInput()
        {
            AssertVel(MovementCalculator.ComputeVelocity(1f, 0f, 10f), 10f, 0f);
        }

        // M05 (EP): Diagonal is normalised to not go faster with combined horizontal / vertical speeds
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_M05_DiagonalNormalised()
        {
            Vec2 v = MovementCalculator.ComputeVelocity(1f, 1f, 5f);
            AssertVel(v, 3.5355f, 3.5355f);
            Assert.AreEqual(5f, v.Magnitude, Tol);
        }

        // M06 (EP): Diagonal down-left is normalised
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_M06_DiagonalDownLeft()
        {
            Vec2 v = MovementCalculator.ComputeVelocity(-1f, -1f, 10f);
            AssertVel(v, -7.0711f, -7.0711f);
            Assert.AreEqual(10f, v.Magnitude, Tol);
        }

        // M07 (EP): Diagonal up-left is normalised
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_M07_DiagonalUpLeft()
        {
            Vec2 v = MovementCalculator.ComputeVelocity(-1f, 1f, 10f);
            AssertVel(v, -7.0711f, 7.0711f);
            Assert.AreEqual(10f, v.Magnitude, Tol);
        }

        // M08 (EP): Negative speed rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity"), Category("Restriction")]
        public void TC_M08_NegativeSpeedRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MovementCalculator.ComputeVelocity(1f, 0f, -1f));
        }

        // M09 (BVA): Zero speed gives zero velocity xD
        [Test, Category("Verification"), Category("Robustness"), Category("Partition")]
        public void TC_M09_ZeroSpeed()
        {
            AssertVel(MovementCalculator.ComputeVelocity(1f, 0f, 0f), 0f, 0f);
        }

        // M10 (EP): Position inside bounds unchanged
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_M10_InsideBoundsUnchanged()
        {
            Vec2 p = MovementCalculator.ClampToBounds(new Vec2(1f, 1f), -8f, 8f, -4.5f, 4.5f);
            AssertVel(p, 1f, 1f);
        }

        // M11 (BVA): X beyond right wall clamped
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Sensitivity")]
        public void TC_M11_RightWallClamped()
        {
            Vec2 p = MovementCalculator.ClampToBounds(new Vec2(9f, 0f), -8f, 8f, -4.5f, 4.5f);
            AssertVel(p, 8f, 0f);
        }

        // M12 (BVA): Y below floor clamped
        [Test, Category("Verification"), Category("Safety"), Category("Restriction"), Category("Sensitivity")]
        public void TC_M12_FloorClamped()
        {
            Vec2 p = MovementCalculator.ClampToBounds(new Vec2(0f, -6f), -8f, 8f, -4.5f, 4.5f);
            AssertVel(p, 0f, -4.5f);
        }

        // M13 (EP): Invalid bounds rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_M13_InvalidBoundsRejected()
        {
            Assert.Throws<ArgumentException>(() => MovementCalculator.ClampToBounds(new Vec2(0f, 0f), 5f, -5f, -1f, 1f));
        }

        // M14 (EP): Down key moves down at full speed
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_M14_DownKey()
        {
            AssertVel(MovementCalculator.ComputeVelocity(0f, -1f, 5f), 0f, -5f);
        }

        // M15 (EP): Diagonal down-right is normalised
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_M15_DiagonalDownRight()
        {
            Vec2 v = MovementCalculator.ComputeVelocity(1f, -1f, 5f);
            AssertVel(v, 3.5355f, -3.5355f);
            Assert.AreEqual(5f, v.Magnitude, Tol);
        }

        // V01 (EP): Distance of a 3-4-5 triangle
        [Test, Category("Verification"), Category("Correctness"), Category("Redundancy")]
        public void TC_V01_DistanceThreeFourFive()
        {
            Assert.AreEqual(5f, Vec2.Distance(new Vec2(0f, 0f), new Vec2(3f, 4f)), Tol);
        }
    }
}
