using System;

namespace RogueMini.Core
{
    // Hit points for the player or an enemy. Plain C#, so the tests can check every rule without starting the game

    // >current health always stays between 0 and Max value
    // >when health reaches 0 the "Died" event is sent, exactly once
    // >A dead entity cannot be damaged again or healed

    public class Health
    {
        public int Max { get; }                     
        // full health
        public int Current { get; private set; }    
        // current health
        public bool IsDead { get { return Current <= 0; } }

        // other scripts can listen to this event.
        // Example: enemy.Died += DropLoot;
        public event Action Died;

        // creates a new Health that starts full. Max must be at least 1.
        public Health(int max)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        // removes hit points and returns how many were really removed.
        public int TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));   // negative damage is a bug
            if (IsDead) return 0;                       // already dead: nothing happens

            int dealt = Math.Min(amount, Current);      // never go below 0
            Current -= dealt;
            if (Current == 0) Died?.Invoke();           // tell the listeners (only happens once)
            return dealt;
        }

        // adds hit points (never above Max) and returns how many were really added
        public int Heal(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead) return 0;                       
            // the dead cannot be healed

            int healed = Math.Min(amount, Max - Current);
            Current += healed;
            return healed;
        }
    }
}
