using System;

namespace RogueMini.Core
{
    // EnemyBrain
    // enemy AI decision-making as a finite state machine :)
    // States: Idle (stands still and await range aggro), Chase (move towards player), Dead
    // Input: the distance to the player and whether the enemy is alive or dead
    // Output: what the enemy should do this frame (nothing or move towards the player)

    // the enemy starts chasing at DetectionRange but only gives up at LoseRange (1.5 times further distance)
    // this gap is for hysteresis and stops the enemy from flickering between states at the border

    public class EnemyBrain
    {
        public float DetectionRange { get; }   
        // Idle to Chase when distance <= DetectionRange
        public float LoseRange { get; }        
        // Chase to Idle when distance > LoseRange
        public EnemyState State { get; private set; } = EnemyState.Idle;

        public EnemyBrain(float detectionRange)
        {
            if (detectionRange <= 0f) throw new ArgumentException("require DetectionRange > 0");
            DetectionRange = detectionRange;
            LoseRange = detectionRange * 1.5f;
        }

        // One step of the state machine. Call it once per frame.
        public EnemyAction Update(float distanceToPlayer, bool isAlive)
        {
            if (distanceToPlayer < 0f) throw new ArgumentOutOfRangeException(nameof(distanceToPlayer));

            // Dead is a terminal state, once dead, the enemy never acts again
            if (State == EnemyState.Dead) return EnemyAction.None;
            if (!isAlive)
            {
                State = EnemyState.Dead;
                return EnemyAction.None;
            }

            // Idle: start chasing when the player enters detection range
            if (State == EnemyState.Idle)
            {
                if (distanceToPlayer <= DetectionRange)
                {
                    State = EnemyState.Chase;
                    return EnemyAction.MoveTowardPlayer;
                }
                return EnemyAction.None;
            }

            // Chase: give up when the player got far away, otherwise keep following
            if (distanceToPlayer > LoseRange)
            {
                State = EnemyState.Idle;
                return EnemyAction.None;
            }
            return EnemyAction.MoveTowardPlayer;
        }
    }
}
