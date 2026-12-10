using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{

    public class Level_1
    {
        public Platform[] platforms_1 = new Platform[14];

        public void Visualize()
        {
            for (int i = 0; i < platforms_1.Length; i++)
            {

                platforms_1[i] = new Platform();

                // Base platform
                if (i == 0)
                {
                    platforms_1[i].position = new Vector2(1175, 25);
                    platforms_1[i].size = new Vector2(1200, 25);
                }
                // Platform 1
                else if (i == 1)
                {
                    platforms_1[i].position = new Vector2(50, 1000);
                    platforms_1[i].size = new Vector2(150, 25);
                }
                // Platform 2
                else if (i == 2)
                {
                    platforms_1[i].position = new Vector2(550, 1000);
                    platforms_1[i].size = new Vector2(150, 25);
                }
                // Platform  3
                else if (i == 3)
                {
                    platforms_1[i].position = new Vector2(0, 825);
                    platforms_1[i].size = new Vector2(50, 25);
                }
                // Platform 4
                else if (i == 4)
                {
                    platforms_1[i].position = new Vector2(300, 825);
                    platforms_1[i].size = new Vector2(150, 25);
                }
                // Platform 5
                else if (i == 5)
                {
                    platforms_1[i].position = new Vector2(100, 725);
                    platforms_1[i].size = new Vector2(150, 25);
                }
                // Platform 6
                else if (i == 6)
                {
                    platforms_1[i].position = new Vector2(550, 675);
                    platforms_1[i].size = new Vector2(100, 25);
                }
                // Platform 7
                else if (i == 7)
                {
                    platforms_1[i].position = new Vector2(125, 575);
                    platforms_1[i].size = new Vector2(100, 25);
                }
                // Platform 8
                else if (i == 8)
                {
                    platforms_1[i].position = new Vector2(375, 575);
                    platforms_1[i].size = new Vector2(50, 25);
                }
                // Platform 9
                else if (i == 9)
                {
                    platforms_1[i].position = new Vector2(0, 425);
                    platforms_1[i].size = new Vector2(100, 25);
                }
                // Platform 10
                else if (i == 10)
                {
                    platforms_1[i].position = new Vector2(375, 425);
                    platforms_1[i].size = new Vector2(50, 25);
                }
                // Platform 11
                else if (i == 11)
                {
                    platforms_1[i].position = new Vector2(50, 250);
                    platforms_1[i].size = new Vector2(50, 25);
                }
                // Platform 12
                else if (i == 12)
                {
                    platforms_1[i].position = new Vector2(650, 300);
                    platforms_1[i].size = new Vector2(50, 25);
                }
                // Platform 13
                else if (i == 13)
                {
                    platforms_1[i].position = new Vector2(500, 175);
                    platforms_1[i].size = new Vector2(100, 25);
                }
                // Platform 14
                else if (i == 14)
                {
                    platforms_1[i].position = new Vector2(200, 125);
                    platforms_1[i].size = new Vector2(50, 25);
                }

                //platforms_1[i].Update();

                //  platforms_1[i] = new Platform();

                //if (i == 0)
                //{
                //    platforms_1[i].position = new Vector2(100, 700);
                //     platforms_1[i].size = new Vector2(100, 100);
                // }
                // else if (i == 1)
                // {
                //    platforms_1[i].position = new Vector2(100, 500);
                //     platforms_1[i].size = new Vector2(100, 100);
                //}

                //platforms_1[i].top_left = platforms_1[i].position;
                //platforms_1[i].top_right = new Vector2((platforms_1[i].position.X + platforms_1[i].size.X), platforms_1[i].position.Y);
            }


        }

        public void Update()
        {
            Visualize();
        }

    }

    public class Platform
    {
        public Vector2 position = new Vector2();
        public Vector2 size = new Vector2();

        public void Update()
        {
            
            Draw.Rectangle(position, size);
        }

        //public Vector2 top_left = new Vector2();
        //public Vector2 top_right = new Vector2();
    }

}
