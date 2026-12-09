using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Collision
    {
        // Define box position and size
        public Vector2 position = new Vector2(0, 0);
        public Vector2 size = new Vector2(0, 0);

        // Define sides of platform
        public float left;
        public float right;
        public float top;
        public float bottom;

        public void Setup(Vector2 position, Vector2 size)
        {
            left = position.X;
            right = position.X + size.X;
            top = position.Y;
            bottom = position.Y + size.Y;
        }

        public void Update(Game game)
        {
            Character.x_ground = position.X;
            Character.y_ground = position.Y;

            Draw.SetFillColor(Color.Black);
            Draw.Rectangle(position, size);
        }

        public bool isTouching(Vector2 platformPosition, Vector2 platformSize)
        {
            // platformPosition assumes that it is the CENTER position
            // Adjust platform position to be the 
            platformPosition += platformSize / 2;
          return position.X >= platformPosition.X - platformSize.X / 2 && // Left side
          position.X <= platformPosition.X + platformSize.X / 2 &&  // Right side
          position.Y >= platformPosition.Y - platformSize.Y / 2 &&  // Top side
          position.Y <= platformPosition.Y + platformSize.Y / 2; // Bottom side
        }
    }

}
