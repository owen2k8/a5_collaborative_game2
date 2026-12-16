// Include the namespaces (code libraries) you need below.
using System;
using System.Collections.Generic;
using System.Data;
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

        //creates platform list and current level variable
        public List<Platform> Platforms = new List<Platform>();
        public static int current_level = 1;

        //creates character
        Character player = new Character(
            new Vector2(350, 1050), // Starting position
            new Vector2(0, 0),      // starting velocity
            70,                     // height
            70,                     // width
            true
            );

        //functions which returns the character
        public Character GetPlayer()
        {
            return player;
        }

        //function which returns the platforms list
        public List<Platform> GetPlatforms()
        {
            return Platforms;
        }

        //sets title, window size and initializes the player
        public void Setup()
        {
            Window.SetTitle("platformer game");
            Window.SetSize(700, 1200);
            player.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        /// 

        public void Update()
        {
            //clears background and updates player
            Window.ClearBackground(255, 255, 255);

            player.Update(this);

            

            //list of if statements which checks the current level, spawns in the platforms and adds them to the list
            if (current_level == 1)
            {

                //gets level data
                Level_1 level_platforms_1 = new Level_1();
                //creates platform array
                Platform[] hitboxes = new Platform[19];

                //updates level info
                level_platforms_1.Update();

                //cycles through every platform in the array
                for (int i = 0; i < level_platforms_1.platforms_1.Length; i++)
                {
                    //creates a platform for each
                    hitboxes[i] = new Platform();
                    hitboxes[i].position = level_platforms_1.platforms_1[i].position;
                    hitboxes[i].size = level_platforms_1.platforms_1[i].size;

                    //checks if the platform is not contained in the platforms list, if not then adds it
                    if (!Platforms.Contains(hitboxes[i]))
                    {
                        Platforms.Add(hitboxes[i]);
                    }

                    //updates each platform
                    hitboxes[i].Update();
                }

            }

            //each other if statement follows that same cycle

            else if (current_level == 2)
            {

                Level_2 level_platforms_2 = new Level_2();
                Platform[] hitboxes = new Platform[18];

                level_platforms_2.Update();

                for (int i = 0; i < level_platforms_2.platforms_2.Length; i++)
                {

                    hitboxes[i] = new Platform();
                    hitboxes[i].position = level_platforms_2.platforms_2[i].position;
                    hitboxes[i].size = level_platforms_2.platforms_2[i].size;

                    Platforms.Add(hitboxes[i]);

                    hitboxes[i].Update();
                }

            }
            else if (current_level == 3)
            {

                Level_3 level_platforms_3 = new Level_3();
                Platform[] hitboxes = new Platform[14];

                level_platforms_3.Update();

                for (int i = 0; i < level_platforms_3.platforms_3.Length; i++)
                {

                    hitboxes[i] = new Platform();
                    hitboxes[i].position = level_platforms_3.platforms_3[i].position;
                    hitboxes[i].size = level_platforms_3.platforms_3[i].size;

                    Platforms.Add(hitboxes[i]);

                    hitboxes[i].Update();
                }

            }

            else if (current_level == 4)
            {
                //draws the win screen
                Window.ClearBackground(Color.White);
                Vector2 game_win_text = new Vector2();
                game_win_text.X = (Window.Size.X / 2) - 75;
                game_win_text.Y = (Window.Size.Y / 2) - 15;

                Text.Color = Color.Green;
                Text.Draw("YOU WIN!", game_win_text);

            }

        }
    }

}
