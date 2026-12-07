// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        /// 

        Character player = new Character(
            new Vector2(150, 200), // Starting position (normal pos 500, 450)
            new Vector2(0, 0),      // starting velocity
            60,                     // height
            30,                     // width
            true
            );


        public Character GetPlayer()
        {
            return player;
        }

        public void Setup()
        {
            Window.SetTitle("platformer game");
            Window.SetSize(720, 1280);
            player.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(255, 255, 255);
            
            player.Update();

            Level_1 platforms = new Level_1();
            Collision[] hitboxes = new Collision[2];

            platforms.Update();

            for (int i = 0; i < hitboxes.Length; i++)
            {
                
                hitboxes[i] = new Collision();
                hitboxes[i].position = platforms.platforms_1[i].position;
                hitboxes[i].size = platforms.platforms_1[i].size;

                hitboxes[i].top_left = platforms.platforms_1[i].top_left;
                hitboxes[i].top_right = platforms.platforms_1[i].top_right;

                for (int index = 0; i < player.x_ground_left.Length; index++)
                {
                    if (player.x_ground_left[index] == new Vector2(0, 0))
                    {
                        player.x_ground_left[index] = platforms.platforms_1[i].top_left;
                        break;
                    }
                }

                for (int index = 0; i < player.x_ground_right.Length; index++)
                {
                    if (player.x_ground_right[index] == new Vector2(0, 0))
                    {
                        player.x_ground_right[index] = platforms.platforms_1[i].top_right;
                        break;
                    }
                }

                hitboxes[i].Update(this);
            }
        }
    }

}
