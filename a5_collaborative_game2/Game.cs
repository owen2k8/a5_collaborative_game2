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
        public int currentLevel = 1;
        Character player = new Character(
            new Vector2(350, 1115), // Starting position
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
            Window.SetSize(700, 1200);
            player.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(255, 255, 255);
            
            player.Update();
            
            if (currentLevel == 1)
            {
                Level_1 platforms = new Level_1();
                Collision[] hitboxes = new Collision[14];


                platforms.Update();

                for (int i = 0; i < hitboxes.Length; i++)
                {
                    hitboxes[i] = new Collision();
                    hitboxes[i].position = platforms.platforms_1[i].position;
                    hitboxes[i].size = platforms.platforms_1[i].size;

                    hitboxes[i].Update(this);
                }
                // check if player position and "Level_Clear" class vectors intersect
                    // if yes, increase currentLevel variable by 1
                    // then clear platforms
            }

            if (currentLevel == 2)
            {
                Level_2 platforms = new Level_2();
                Collision[] hitboxes = new Collision[13];


                platforms.Update();

                for (int i = 0; i < hitboxes.Length; i++)
                {
                    hitboxes[i] = new Collision();
                    hitboxes[i].position = platforms.platforms_1[i].position;
                    hitboxes[i].size = platforms.platforms_1[i].size;

                    hitboxes[i].Update(this);
                }
                // Erase platforms
            }

            if (currentLevel == 3)
            {
                Level_3 platforms = new Level_3();
                Collision[] hitboxes = new Collision[9];


                platforms.Update();

                for (int i = 0; i < hitboxes.Length; i++)
                {
                    hitboxes[i] = new Collision();
                    hitboxes[i].position = platforms.platforms_1[i].position;
                    hitboxes[i].size = platforms.platforms_1[i].size;

                    hitboxes[i].Update(this);
                }
                // Erase platforms
            }
        }
    }

}
