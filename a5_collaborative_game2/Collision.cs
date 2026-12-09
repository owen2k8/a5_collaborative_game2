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


        public void Update(Game game)
        {

            Character player = game.GetPlayer();
            player.x_ground = position.X;
            player.y_ground = position.Y;

            Draw.SetFillColor(Color.Black);
            Draw.Rectangle(position, size);
        }

    }

}
