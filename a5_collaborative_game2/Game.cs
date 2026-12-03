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
            new Vector2(360, 1060), // Starting position
            new Vector2(0, 0),      // starting velocity
            60,                     // height
            30,                     // width
            true
            );
        public void Setup()
        {
            Window.SetTitle("platformer game");
            Window.SetSize(720, 1080);
            player.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(255, 255, 255);
            player.Update();

            //Collision[] hitboxes = new Collision[1];
            //for (int i = 0; i < hitboxes.Length; i++)
            //{
            //    hitboxes[i] = new Collision();
            //    hitboxes[i].position = new Vector2((Window.Size.X / 2), (Window.Size.Y / 2));
            //    hitboxes[i].size = new Vector2((Window.Size.X / 2), (Window.Size.Y / 2));

            //    hitboxes[i].Update();
            //}
        }
    }

}
