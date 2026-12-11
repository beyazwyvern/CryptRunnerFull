using System;

namespace RogueMini.Core
{
    // a small timer that limits how often something can attack
    // player uses it for the sword (0.4s) and enemies use it for touch damage (1s)
    // time is given to Tick() from outside, so the tests do not need a real clock

    public class AttackCooldown
    {
        private readonly float _duration;   
        // how long one cooldown lasts (seconds)
        private float _remaining;           
        // seconds left until attack is available again

        public AttackCooldown(float duration)
        {
            if (duration <= 0f) throw new ArgumentOutOfRangeException(nameof(duration));
            _duration = duration;
            _remaining = 0f;                
            // ready to attack at the start
        }

        // true when no cooldown time is left
        public bool CanAttack { get { return _remaining <= 0f; } }

        // call this when you want to attack
        // returns true and starts cooldown if allowed, false if still cooling down
        public bool TryAttack()
        {
            if (!CanAttack) return false;
            _remaining = _duration;
            return true;
        }

        // call this every frame with the time that passed
        // timer stops at 0 and extra time is NOT saved up for later
        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f) throw new ArgumentOutOfRangeException(nameof(deltaTime));
            _remaining = Math.Max(0f, _remaining - deltaTime);
        }
    }
}
