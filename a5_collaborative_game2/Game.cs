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
            new Vector2(330, 1250), // Starting position
            new Vector2(0, 0),      // starting velocity
            60,                     // height
            30,                     // width
            true
            );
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
            
            Collision[] hitboxes = new Collision[1];
            for (int i = 0; i < hitboxes.Length; i++)
            {
                hitboxes[i] = new Collision();
                hitboxes[i].position = new Vector2((0), (1270));
                hitboxes[i].size = new Vector2((1280), (10));

                hitboxes[i].Update();
            }
        }
    }

}
