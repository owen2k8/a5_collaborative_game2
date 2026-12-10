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
        public void Setup()
        {
            Window.SetTitle("platformer game");
            Window.SetSize(1920, 1080);
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Texture2D image = Graphics.LoadTexture("../../../../assets/graphics/A5 sprite.png");
            Vector2 position = new Vector2(0,0);
            Graphics.Draw(image, position);
        }
    }

}
