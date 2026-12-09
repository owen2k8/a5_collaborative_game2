// Include the namespaces (code libraries) you need below.
using System;
using System.Collections.Generic;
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

        List<Platform> Platforms = new List<Platform>();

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

        public List<Platform> GetPlatforms()
        {
            return Platforms;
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

            player.Update(this);

            Collision[] hitboxes = new Collision[1];
            for (int i = 0; i < hitboxes.Length; i++)
            {
                hitboxes[i] = new Collision();
                hitboxes[i].position = new Vector2(200, 500);
                hitboxes[i].size = new Vector2(400, 20);

                hitboxes[i].Update(this);
            }
        }
    }

}
