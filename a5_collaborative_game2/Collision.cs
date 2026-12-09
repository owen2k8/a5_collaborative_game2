using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Collision
    {
        // Define box position and size
        public static Vector2 position = new Vector2(0, 0);
        public  static Vector2 size = new Vector2(0, 0);

        // Define sides of platform
        public float left = position.X;
        public float right = position.X + size.X;
        public float top = position.Y;
        public float bottom = position.Y + size.Y;

        public void Update(Game game)
        {

            Character player = game.GetPlayer();
            player.x_ground = position.X;
            player.y_ground = position.Y;

            Draw.SetFillColor(Color.Black);
            Draw.Rectangle(position, size);
        }

        public bool isTouching(Vector2 platformPosition, Vector2 platformSize)
        {
            // if touching centre of platform
            if()
            {

            }
            
            return false;
        }
    }

}
