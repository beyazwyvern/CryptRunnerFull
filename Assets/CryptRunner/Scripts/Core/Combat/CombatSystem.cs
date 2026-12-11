using System;

namespace RogueMini.Core
{
    // rules as small functions: hit damage, whether or not it is inside the sword's arc and range

    public static class CombatSystem
    {
        public const int CritMultiplier = 2;    
        // critical hit damage multiplier
        // 2 = double damage

        // base damage, apply crit multiplier if it crits
        public static int CalculateDamage(int baseDamage, bool isCritical)
        {
            if (baseDamage < 0) throw new ArgumentOutOfRangeException(nameof(baseDamage));

            return isCritical ? baseDamage * CritMultiplier : baseDamage;
        }

        // true if "distance" is not more than "range" and edge counts as inside
        // used for the sword reach, enemy touches and for picking up loot
        // a negative distance is impossible, so it returns false
        public static bool IsInRange(float distance, float range)
        {
            return distance >= 0f && distance <= range;
        }

        // checks and returns true if the target is in the 180 degree arc in front of the attacker
        // facing = the direction the player looks at (mustn't be 0,0)
        // toTarget = the vector arrow from the player to the target

        // 90 degrees or less, so that is our test
        // the edge exactly at 90 degrees counts as in front
        // and a target standing exactly on the player counts as in front too
        public static bool IsInFront(Vec2 facing, Vec2 toTarget)
        {
            if (facing.X == 0f && facing.Y == 0f) throw new ArgumentException("facing must not be the zero vector", nameof(facing));

            return facing.X * toTarget.X + facing.Y * toTarget.Y >= 0f;
        }
    }
}
