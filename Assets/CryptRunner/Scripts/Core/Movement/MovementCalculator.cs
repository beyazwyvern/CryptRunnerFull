using System;

namespace RogueMini.Core
{
    // turn the pressed keys into a speed, make diagonal movement not add up since its 2 keys
    // not faster than straight movement, and keep the player inside the arena

    public static class MovementCalculator
    {
        // turns the keys into a velocity
        // inputX / inputY are -1, 0 or +1

        public static Vec2 ComputeVelocity(float inputX, float inputY, float speed)
        {
            if (speed < 0f) throw new ArgumentOutOfRangeException(nameof(speed));

            float mag = (float)Math.Sqrt(inputX * inputX + inputY * inputY);

            // Two keys at once (diagonal / intercard) give a length of about 1.41
            // divide by the length so diagonal movement is not 41% faster, ez
            if (mag > 1f)
            {
                inputX /= mag;
                inputY /= mag;
            }
            return new Vec2(inputX * speed, inputY * speed);
        }

        public static Vec2 ClampToBounds(Vec2 pos, float minX, float maxX, float minY, float maxY)
        {
            if (minX > maxX || minY > maxY) throw new ArgumentException("Invalid bounds");
            float x = Math.Max(minX, Math.Min(maxX, pos.X));
            float y = Math.Max(minY, Math.Min(maxY, pos.Y));
            return new Vec2(x, y);
        }
    }
}
