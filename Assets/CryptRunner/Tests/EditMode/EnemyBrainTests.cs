using System;
using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Enemy state machine TESTS (EnemyBrain)
    // one test per transition, plus boundaries
    // Window / General / Test Runner

    public class EnemyBrainTests
    {
        // Config used everywhere: DetectionRange 6, LoseRange 9 (= 1.5 x 6)
        // Helper: makes a new brain and walks it into state s (Idle, Chase or Dead).
        private static EnemyBrain BrainIn(EnemyState s)
        {
            var b = new EnemyBrain(6f);
            if (s != EnemyState.Idle) b.Update(5f, true);                // Idle -> Chase
            if (s == EnemyState.Dead) b.Update(5f, false);               // Chase -> Dead
            Assert.AreEqual(s, b.State, "test set-up failed to reach the requested state");
            return b;
        }

        // Helper: start in state 'from', give one input (distance d, alive), then check the new state and the output.
        private static void Expect(EnemyState from, float d, bool alive, EnemyState to, EnemyAction action)
        {
            var b = BrainIn(from);
            EnemyAction a = b.Update(d, alive);
            Assert.AreEqual(to, b.State);
            Assert.AreEqual(action, a);
        }

        // ---- Construction ----

        // E01 (ST): Initial state is Idle.
        //   Input: new EnemyBrain(6)  ->  Expected: State=Idle
        //   Fault it targets: Wrong initial state q0
        [Test, Category("Verification"), Category("Correctness"), Category("Redundancy")]
        public void TC_E01_InitialStateIdle()
        {
            Assert.AreEqual(EnemyState.Idle, new EnemyBrain(6f).State);
        }

        // E02 (EP): Non-positive detection range rejected.
        //   Input: EnemyBrain(0) and EnemyBrain(-1)  ->  Expected: ArgumentException (both)
        //   Fault it targets: Missing parameter check -> enemy can never (or always) detect
        [Test, Category("Verification"), Category("Robustness"), Category("Restriction"), Category("Sensitivity")]
        public void TC_E02_InvalidRangeRejected()
        {
            Assert.Throws<ArgumentException>(() => new EnemyBrain(0f));
            Assert.Throws<ArgumentException>(() => new EnemyBrain(-1f));
        }

        // ---- One test per transition T1-T7 of the state machine (report 3.2.7) ----

        // E03 (ST): T1 Idle->Chase when player detected.
        //   Input: Idle, d=5  ->  Expected: Chase / MoveTowardPlayer
        //   Fault it targets: Transition fault (T1/T2): wrong target state
        //   Report: FSM transition T1 (Idle -> Chase)
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E03_T1_IdleToChase()
        {
            Expect(EnemyState.Idle, 5f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E04 (BVA): T1 boundary: d = DetectionRange detects.
        //   Input: Idle, d=6  ->  Expected: Chase / MoveTowardPlayer
        //   Fault it targets: Boundary of guard T1 (<= vs <)
        //   Report: FSM transition T1, boundary of its guard (d = 6)
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Partition")]
        public void TC_E04_T1_BoundaryDetection()
        {
            Expect(EnemyState.Idle, 6f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E05 (ST): T2 Idle stays Idle if player far.
        //   Input: Idle, d=6.01  ->  Expected: Idle / None
        //   Fault it targets: Transition fault (T1/T2): wrong target state
        //   Report: FSM transition T2 (Idle stays Idle)
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E05_T2_IdleStaysIdle()
        {
            Expect(EnemyState.Idle, 6.01f, true, EnemyState.Idle, EnemyAction.None);
        }

        // E06 (ST): T3 Chase->Idle when player escapes (d>LoseRange).
        //   Input: Chase, d=9.01  ->  Expected: Idle / None
        //   Fault it targets: Transition fault (T3): chase never ends
        //   Report: FSM transition T3 (Chase -> Idle)
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E06_T3_ChaseToIdle()
        {
            Expect(EnemyState.Chase, 9.01f, true, EnemyState.Idle, EnemyAction.None);
        }

        // E07 (BVA): T3 boundary: d = LoseRange keeps chasing.
        //   Input: Chase, d=9  ->  Expected: Chase / MoveTowardPlayer
        //   Fault it targets: Boundary of guard T3 (> vs >=)
        //   Report: Boundary of the T3 guard: d = 9 is not > 9, so it keeps chasing
        [Test, Category("Verification"), Category("Correctness"), Category("Sensitivity"), Category("Partition")]
        public void TC_E07_T3_BoundaryLoseRange()
        {
            Expect(EnemyState.Chase, 9f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E08 (ST): T4 Chase stays Chase while the player is inside the lose range.
        //   Input: Chase, d=3  ->  Expected: Chase / MoveTowardPlayer
        //   Fault it targets: Transition or output fault (T4)
        //   Report: FSM transition T4 (Chase stays Chase)
        [Test, Category("Verification"), Category("Correctness"), Category("Partition"), Category("Visibility")]
        public void TC_E08_T4_ChaseStaysChase()
        {
            Expect(EnemyState.Chase, 3f, true, EnemyState.Chase, EnemyAction.MoveTowardPlayer);
        }

        // E09 (ST): T5 Idle->Dead when killed.
        //   Input: Idle, alive=false  ->  Expected: Dead / None
        //   Fault it targets: Transition fault: death ignored (T5)
        //   Report: FSM transition T5 (Idle -> Dead)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_E09_T5_IdleToDead()
        {
            Expect(EnemyState.Idle, 50f, false, EnemyState.Dead, EnemyAction.None);
        }

        // E10 (ST): T6 Chase->Dead when killed.
        //   Input: Chase, alive=false  ->  Expected: Dead / None
        //   Fault it targets: Transition fault: death ignored (T6)
        //   Report: FSM transition T6 (Chase -> Dead)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_E10_T6_ChaseToDead()
        {
            Expect(EnemyState.Chase, 3f, false, EnemyState.Dead, EnemyAction.None);
        }

        // E11 (ST): T7 Dead is terminal.
        //   Input: Dead, d=0, alive=true  ->  Expected: Dead / None
        //   Fault it targets: Terminal state escaped -> revival (T7)
        //   Report: FSM transition T7 (Dead stays Dead)
        [Test, Category("Verification"), Category("Safety"), Category("Restriction")]
        public void TC_E11_T7_DeadIsTerminal()
        {
            Expect(EnemyState.Dead, 0f, true, EnemyState.Dead, EnemyAction.None);
        }

        // ---- Path tests: an input string with the expected output string ----

        // E12 (ST): Hysteresis path: detect at 6, keep chasing up to 9, re-detect only inside 6.
        //   Input: w = A B C B (d = 5, 8, 10, 8; alive)  ->  Expected: States Chase, Chase, Idle, Idle; outputs Move,
        //     Move, None, None
        //   Fault it targets: Path property: hysteresis (output string)
        //   Report: FSM path test: hysteresis input string A B C B
        [Test, Category("Verification"), Category("Correctness"), Category("Visibility"), Category("Restriction")]
        public void TC_E12_HysteresisPath()
        {
            // input string w = A B C B (distance classes), alive
            var b = new EnemyBrain(6f);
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
            // input string w = C A A B C, then the enemy is killed
            var b = new EnemyBrain(6f);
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

        // ---- Input check and model check ----

        // E14 (EP): Negative distance rejected.
        //   Input: Update(-1, true)  ->  Expected: ArgumentOutOfRangeException
        //   Fault it targets: Missing input check (robustness)
        //   Report: Checks only that the exception is thrown, not that the state is unchanged (UL-07, R10)
        [Test, Category("Verification"), Category("Robustness"), Category("Sensitivity")]
        public void TC_E14_NegativeDistanceRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EnemyBrain(6f).Update(-1f, true));
        }

        // E15 (ST): Model completeness & determinism: every state x input yields exactly one defined result.
        //   Input: 3 states x 6 distances x 2 alive-flags  ->  Expected: No exception; identical result when repeated
        //   Fault it targets: Model property: completeness and determinism
        //   Report: FSM model check: completeness and determinism
        [Test, Category("Verification"), Category("Reliability"), Category("Redundancy"), Category("Restriction"), Category("Sensitivity")]
        public void TC_E15_CompletenessAndDeterminism()
        {
            EnemyState[] states = { EnemyState.Idle, EnemyState.Chase, EnemyState.Dead };
            float[] dists = { 0f, 6f, 6.01f, 9f, 9.01f, 100f };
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
