using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{

    public class Level_1
    {
        public Platform[] platforms_1 = new Platform[19]; //14

        public void Visualize()
        {
            for (int i = 0; i < platforms_1.Length; i++)
            {

                platforms_1[i] = new Platform();
                platforms_1[i].level = 1;

                // Base platform
                if (i == 0)
                {
                    platforms_1[i].position = new Vector2(0, 1175); //1175
                    platforms_1[i].size = new Vector2(150, 25);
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
                else if (i == 15)
                {
                    platforms_1[i].position = new Vector2(150, 1175); //1175
                    platforms_1[i].size = new Vector2(150, 25);
                }
                else if (i == 16)
                {
                    platforms_1[i].position = new Vector2(300, 1175); //1175
                    platforms_1[i].size = new Vector2(150, 25);
                }
                else if (i == 17)
                {
                    platforms_1[i].position = new Vector2(450, 1175); //1175
                    platforms_1[i].size = new Vector2(150, 25);
                }
                else if (i == 18)
                {
                    platforms_1[i].position = new Vector2(600, 1175); //1175
                    platforms_1[i].size = new Vector2(150, 25);
                }
            }


        }

        public void Update()
        {
            Visualize();
        }

    }

    public class Level_2
    {
        public Platform[] platforms_2 = new Platform[18];

        public void Visualize()
        {
            for (int i = 0; i < platforms_2.Length; i++)
            {

                platforms_2[i] = new Platform();
                platforms_2[i].level = 2;

                // Base platform
                if (i == 0)
                {
                    platforms_2[i].position = new Vector2(50, 1175);
                    platforms_2[i].size = new Vector2(150, 25);
                }
                // Platform 1
                else if (i == 1)
                {
                    platforms_2[i].position = new Vector2(550, 1025);
                    platforms_2[i].size = new Vector2(100, 25);
                }
                // Platform 2
                else if (i == 2)
                {
                    platforms_2[i].position = new Vector2(200, 1000);
                    platforms_2[i].size = new Vector2(100, 25);
                }
                // Platform  3
                else if (i == 3)
                {
                    platforms_2[i].position = new Vector2(500, 850);
                    platforms_2[i].size = new Vector2(100, 25);
                }
                // Platform 4
                else if (i == 4)
                {
                    platforms_2[i].position = new Vector2(50, 800);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 5
                else if (i == 5)
                {
                    platforms_2[i].position = new Vector2(250, 775);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 6
                else if (i == 6)
                {
                    platforms_2[i].position = new Vector2(350, 675);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 7
                else if (i == 7)
                {
                    platforms_2[i].position = new Vector2(150, 575);
                    platforms_2[i].size = new Vector2(100, 25);
                }
                // Platform 8
                else if (i == 8)
                {
                    platforms_2[i].position = new Vector2(600, 575);
                    platforms_2[i].size = new Vector2(100, 25);
                }
                // Platform 9
                else if (i == 9)
                {
                    platforms_2[i].position = new Vector2(375, 475);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 10
                else if (i == 10)
                {
                    platforms_2[i].position = new Vector2(100, 375);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 11
                else if (i == 11)
                {
                    platforms_2[i].position = new Vector2(550, 325);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 12
                else if (i == 12)
                {
                    platforms_2[i].position = new Vector2(325, 225);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                // Platform 13
                else if (i == 13)
                {
                    platforms_2[i].position = new Vector2(350, 175);
                    platforms_2[i].size = new Vector2(50, 25);
                }
                else if (i == 14)
                {
                    platforms_2[i].position = new Vector2(150, 1175); //1175
                    platforms_2[i].size = new Vector2(150, 25);
                }
                else if (i == 15)
                {
                    platforms_2[i].position = new Vector2(300, 1175); //1175
                    platforms_2[i].size = new Vector2(150, 25);
                }
                else if (i == 16)
                {
                    platforms_2[i].position = new Vector2(450, 1175); //1175
                    platforms_2[i].size = new Vector2(150, 25);
                }
                else if (i == 17)
                {
                    platforms_2[i].position = new Vector2(600, 1175); //1175
                    platforms_2[i].size = new Vector2(150, 25);
                }
            }


        }

        public void Update()
        {
            Visualize();
        }

    }

    public class Level_3
    {
        public Platform[] platforms_3 = new Platform[14];

        public void Visualize()
        {
            for (int i = 0; i < platforms_3.Length; i++)
            {

                platforms_3[i] = new Platform();
                platforms_3[i].level = 3;

                // Base platform
                // Base platform
                if (i == 0)
                {
                    platforms_3[i].position = new Vector2(0, 1175);
                    platforms_3[i].size = new Vector2(150, 25);
                }

                // Platform 1
                else if (i == 1)
                {
                    platforms_3[i].position = new Vector2(50, 1025);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform 2
                else if (i == 2)
                {
                    platforms_3[i].position = new Vector2(300, 950);
                    platforms_3[i].size = new Vector2(100, 25);
                }
                // Platform 3
                else if (i == 3)
                {
                    platforms_3[i].position = new Vector2(100, 775);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform  4
                else if (i == 4)
                {
                    platforms_3[i].position = new Vector2(450, 775);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform 5
                else if (i == 5)
                {
                    platforms_3[i].position = new Vector2(250, 525);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform 6
                else if (i == 6)
                {
                    platforms_3[i].position = new Vector2(550, 375);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform 7
                else if (i == 7)
                {
                    platforms_3[i].position = new Vector2(250, 350);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform 8
                else if (i == 8)
                {
                    platforms_3[i].position = new Vector2(100, 200);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                // Platform 9
                else if (i == 9)
                {
                    platforms_3[i].position = new Vector2(350, 125);
                    platforms_3[i].size = new Vector2(50, 25);
                }
                else if (i == 10)
                {
                    platforms_3[i].position = new Vector2(150, 1175); //1175
                    platforms_3[i].size = new Vector2(150, 25);
                }
                else if (i == 11)
                {
                    platforms_3[i].position = new Vector2(300, 1175); //1175
                    platforms_3[i].size = new Vector2(150, 25);
                }
                else if (i == 12)
                {
                    platforms_3[i].position = new Vector2(450, 1175); //1175
                    platforms_3[i].size = new Vector2(150, 25);
                }
                else if (i == 13)
                {
                    platforms_3[i].position = new Vector2(600, 1175); //1175
                    platforms_3[i].size = new Vector2(150, 25);
                }
            }


        }

        public void Update()
        {
            Visualize();
        }

    }

    public class ClearPlatforms()
    {
        //foreach(Platform platforms_1 in platforms_1.toList(14))
        //    {}
    }

    public class Platform
    {
        public int level = 1;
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