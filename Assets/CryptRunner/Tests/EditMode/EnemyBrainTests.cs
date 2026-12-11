using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Enemy state machine TESTS (EnemyBrain)
    // one test per transition, plus boundaries
    // Window / General / Test Runner

    // comfortable config DetectionRange 5, LoseRange 7.5 (= 1.5 x 5), 6 dr or above is kind of impossible to give slip

    public class EnemyBrainTests
    {
        // makes a new brain and walks it into state s (Idle, Chase or Dead)
        private static EnemyBrain BrainIn(EnemyState s)
        {
            var b = new EnemyBrain(5f);
            if (s != EnemyState.Idle) b.Update(5f, true);                // Idle -> Chase
            if (s == EnemyState.Dead) b.Update(5f, false);               // Chase -> Dead
            Assert.AreEqual(s, b.State, "test set-up failed to reach the requested state");
            return b;
        }

        // start in state "from", give one input distance d, alive, then check the new state and the output
        private static void Expect(EnemyState from, float d, bool alive, EnemyState to, EnemyAction action)
        {
            var b = BrainIn(from);
            EnemyAction a = b.Update(d, alive);
            Assert.AreEqual(to, b.State);
            Assert.AreEqual(action, a);
        }

        // E01 (ST): init state is Idle
        [Test, Category("Verification"), Category("Correctness"), Category("Redundancy")]
        public void TC_E01_InitialStateIdle()
        {
            Assert.AreEqual(EnemyState.Idle, new EnemyBrain(5f).State);
        }

        // E02 (EP): non positive detection range rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_E02_InvalidRangeRejected()
        {
            Assert.Throws<ArgumentException>(() => new EnemyBrain(0f));
            Assert.Throws<ArgumentException>(() => new EnemyBrain(-1f));
        }

        // E03 (ST): T1 Idle to Chase when player is detected
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E03_T1_IdleToChase()
        {
            Expect(EnemyState.Idle, 5f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E04 (BVA): T1 boundary d = DetectionRange detects
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Partition")]
        public void TC_E04_T1_BoundaryDetection()
        {
            Expect(EnemyState.Idle, 5f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E05 (ST): T2 Idle stays Idle if player remains far
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E05_T2_IdleStaysIdle()
        {
            Expect(EnemyState.Idle, 6.01f, true, EnemyState.Idle, EnemyAction.None);
        }

        // E06 (ST): T3 Chase transition to Idle when player escapes d>LoseRange
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E06_T3_ChaseToIdle()
        {
            Expect(EnemyState.Chase, 9.01f, true, EnemyState.Idle, EnemyAction.None);
        }

        // E07 (BVA): T3 boundary d = LoseRange keeps chasing
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Partition")]
        public void TC_E07_T3_BoundaryLoseRange()
        {
            Expect(EnemyState.Chase, 9f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E08 (ST): T4 Chase stays Chase while the player is still inside  the lose range
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E08_T4_ChaseStaysChase()
        {
            Expect(EnemyState.Chase, 3f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E09 (ST): T5 Idle trans to Dead when killed
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_E09_T5_IdleToDead()
        {
            Expect(EnemyState.Idle, 50f, false, EnemyState.Dead, EnemyAction.None);
        }

        // E10 (ST): T6 Chase transitions to Dead when killed
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_E10_T6_ChaseToDead()
        {
            Expect(EnemyState.Chase, 3f, false, EnemyState.Dead, EnemyAction.None);
        }

        // E11 (ST): T7 Dead is terminal :(
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_E11_T7_DeadIsTerminal()
        {
            Expect(EnemyState.Dead, 0f, true, EnemyState.Dead, EnemyAction.None);
        }

        // E12 (ST): Hysteresis path: detect at 6, keep chasing up to 9, re-detect only inside 6.
        //   Input: w = A B C B (d = 5, 8, 10, 8; alive)  ->  Expected: States Chase, Chase, Idle, Idle; outputs Move,
        //     Move, None, None
        //   Fault it targets: Path property: hysteresis (output string)
        //   Report: FSM path test: hysteresis input string A B C B
        [Test, Category("Verification"), Category("Correctness"), Category("Visibility"), Category("Restriction")]
        public void TC_E12_HysteresisPath()
        {
            // input string w = A B C B (distance classes), alive
            var b = new EnemyBrain(5f);
            float[] ds = { 5f, 8f, 10f, 8f };
            EnemyState[] states = { EnemyState.Chase, EnemyState.Chase, EnemyState.Idle, EnemyState.Idle };
            EnemyAction[] outputs = { EnemyAction.MoveTowardPlayer, EnemyAction.MoveTowardPlayer, EnemyAction.None, EnemyAction.None };
            for (int i = 0; i < ds.Length; i++)
            {
                EnemyAction a = b.Update(ds[i], true);
                Assert.AreEqual(states[i], b.State, "state at step " + i);
                Assert.AreEqual(outputs[i], a, "output at step " + i);   // Mealy: one output per input
            }
        }

        // E13 (ST): Full encounter path (transition sequence).
        //   Input: w = C A A B C, then (A, not alive): d = 20, 5, 1, 8, 10, then killed  ->  Expected: States Idle,
        //     Chase, Chase, Chase, Idle, Dead; outputs None, Move, Move, Move, None, None
        //   Fault it targets: Path property: full encounter (output string)
        //   Report: FSM path test: full encounter input string C A A B C
        [Test, Category("Verification"), Category("Correctness"), Category("Visibility"), Category("Partition")]
        public void TC_E13_FullEncounterPath()
        {
            var b = new EnemyBrain(5f);
            float[] ds = { 20f, 5f, 1f, 8f, 10f };
            EnemyState[] states = { EnemyState.Idle, EnemyState.Chase, EnemyState.Chase,
                                    EnemyState.Chase, EnemyState.Idle };
            EnemyAction[] outputs = { EnemyAction.None, EnemyAction.MoveTowardPlayer, EnemyAction.MoveTowardPlayer,
                                      EnemyAction.MoveTowardPlayer, EnemyAction.None };
            for (int i = 0; i < ds.Length; i++)
            {
                EnemyAction a = b.Update(ds[i], true);
                Assert.AreEqual(states[i], b.State, "state at step " + i);
                Assert.AreEqual(outputs[i], a, "output at step " + i);
            }
            EnemyAction last = b.Update(1f, false);
            Assert.AreEqual(EnemyState.Dead, b.State);
            Assert.AreEqual(EnemyAction.None, last);
        }

        // E14 (EP): Negative distance rejected
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_E14_NegativeDistanceRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EnemyBrain(5f).Update(-1f, true));
        }

        // E15 (ST): Model completeness & determinism: every state x input yields exactly one defined result
        [Test, Category("Verification"), Category("Reliability"), Category("Redundancy"), Category("Restriction"), Category("Sensitivity")]
        public void TC_E15_CompletenessAndDeterminism()
        {
            EnemyState[] states = { EnemyState.Idle, EnemyState.Chase, EnemyState.Dead };
            float[] dists = { 0f, 5f, 6.01f, 9f, 9.01f, 100f };
            bool[] bools = { true, false };
            foreach (EnemyState s in states)
                foreach (float d in dists)
                    foreach (bool alive in bools)
                    {
                        var b1 = BrainIn(s);
                        EnemyAction a1 = b1.Update(d, alive);
                        var b2 = BrainIn(s);
                        EnemyAction a2 = b2.Update(d, alive);
                        Assert.AreEqual(b1.State, b2.State);
                        Assert.AreEqual(a1, a2);
                        Assert.IsTrue(Enum.IsDefined(typeof(EnemyState), b1.State));
                        Assert.IsTrue(Enum.IsDefined(typeof(EnemyAction), a1));
                    }
        }
    }
}
