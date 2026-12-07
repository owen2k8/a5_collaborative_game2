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
            new Vector2(200, 450), // Starting position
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
            Collision[] hitboxes = new Collision[14];

            platforms.Update();

            for (int i = 0; i < hitboxes.Length; i++)
            {
                hitboxes[i] = new Collision();
                hitboxes[i].position = new Vector2(200, 500);
                hitboxes[i].size = new Vector2(400,20);

                hitboxes[i].Update(this);
            }
        }
    }

}
