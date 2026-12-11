using System;

namespace RogueMini.Core
{
    // ============================================================================
    // MovementCalculator
    // The movement rules: turn the pressed keys into a speed, make diagonal movement
    // not faster than straight movement, and keep the player inside the arena.
    // ============================================================================
    public static class MovementCalculator
    {
        // Turns the keys into a velocity (units per second).
        // inputX / inputY are -1, 0 or +1 (for example A = -1, D = +1).
        // The result is never longer than "speed".
        public static Vec2 ComputeVelocity(float inputX, float inputY, float speed)
        {
            if (speed < 0f) throw new ArgumentOutOfRangeException(nameof(speed));

            float mag = (float)Math.Sqrt(inputX * inputX + inputY * inputY);

            // Two keys at once (diagonal) give a length of about 1.41.
            // Divide by the length so diagonal movement is not 41% faster.
            if (mag > 1f)
            {
                inputX /= mag;
                inputY /= mag;
            }
            return new Vec2(inputX * speed, inputY * speed);
        }

        // Keeps a position inside the box minX..maxX, minY..maxY.
        public static Vec2 ClampToBounds(Vec2 pos, float minX, float maxX, float minY, float maxY)
        {
            if (minX > maxX || minY > maxY) throw new ArgumentException("Invalid bounds");
            float x = Math.Max(minX, Math.Min(maxX, pos.X));
            float y = Math.Max(minY, Math.Min(maxY, pos.Y));
            return new Vec2(x, y);
        }
    }
}
