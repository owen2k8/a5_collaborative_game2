using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Collision
    {

        public Vector2 position = new Vector2(0, 0);
        public Vector2 size = new Vector2(0, 0);

        //public Vector2 top_left = new Vector2();
        //public Vector2 top_right = new Vector2();

        public void Update(Game game)
        {

            //Character player = game.GetPlayer();
            //player.x_ground = position.X;
            //player.y_ground = position.Y;

            Draw.Rectangle(position, size);
            //Draw.Circle(top_left.X, top_left.Y, 5);
            //Draw.Circle(top_right.X, top_right.Y, 5);
        }

    }

}
