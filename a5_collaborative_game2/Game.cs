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
        /// 

        //Platforms.Add(hitboxes[i]);

        public void Update()
        {
            Window.ClearBackground(255, 255, 255);

            player.Update(this);

            Level_1 level_platforms_1 = new Level_1();
            Platform[] hitboxes = new Platform[14];

            level_platforms_1.Update();

            for (int i = 0; i < level_platforms_1.platforms_1.Length; i++)
            {
                
                hitboxes[i] = new Platform();
                hitboxes[i].position = level_platforms_1.platforms_1[i].position;
                hitboxes[i].size = level_platforms_1.platforms_1[i].size;

                Platforms.Add(hitboxes[i]);

                hitboxes[i].Update();
            }
        }
    }

}
