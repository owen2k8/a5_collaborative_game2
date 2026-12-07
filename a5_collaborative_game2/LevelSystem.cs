using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{

    public class Level_1
    {
        public Platform[] platforms_1 = new Platform[2];

        public void Visualize()
        {
            for (int i = 0; i < platforms_1.Length; i++)
            {
                platforms_1[i] = new Platform();

                if (i == 0)
                {
                    platforms_1[i].position = new Vector2(100, 700);
                    platforms_1[i].size = new Vector2(100, 100);
                }
                else if (i == 1)
                {
                    platforms_1[i].position = new Vector2(400, 700);
                    platforms_1[i].size = new Vector2(100, 100);
                }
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
    }

}
