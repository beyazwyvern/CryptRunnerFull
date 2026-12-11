using System;

namespace RogueMini.Core
{
    // A small 2D vector (x, y) for the rule code
    // didn't use unity's Vector2 so the rule code does not use UnityEngine and can be tested as plain C#
    // the game scripts already convert Vector2 <-> Vec2 where needed :)

    public readonly struct Vec2
    {
        public readonly float X;
        public readonly float Y;

        public Vec2(float x, float y) { X = x; Y = y; }

        // vector length
        public float Magnitude { get { return (float)Math.Sqrt(X * X + Y * Y); } }

        // line draw between 2 points
        public static float Distance(Vec2 a, Vec2 b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
