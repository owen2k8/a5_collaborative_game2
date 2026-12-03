using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Character
    {
        public Vector2 playerCentre;
        public Vector2 playerGravity;
        public Vector2 playerVelocity;
        public int playerHeight;
        public int playerWidth;
        public bool isPlayerGrounded;

        public Character()      // put in "this." all variables
        {

        }

        public void Setup()
        {
            playerCentre.X = Window.Width / 2;
            playerCentre.Y = 1220;
            playerVelocity = new Vector2(360,180);
            verticalSpeed = baseSpeed;
        }

        public void Update()
        {
            DrawCharacter();
            Movement();
        }

        public void DrawCharacter()
        {
            // Draw Character
            Draw.SetFillColor(Color.Green);
            Draw.Rectangle(playerCentre.X, playerCentre.Y, playerWidth, playerHeight);
        }

        public void Movement()
        {
            Vector2 direction = Vector2.Normalize(playerVelocity);
            float speed = playerVelocity.Length();

            // Jump
            // Gave players multiple options based on how they like their control scheme. Could add button mapping but that sounds like a lot of work :/
            if (Input.IsKeyboardKeyDown(KeyboardKey.W) && isPlayerGrounded == true)
            {

            if (isPlayerGrounded == false)
            {
                jumpDelay += Time.DeltaTime;
                Gravity();
            }
            //if (isPlayerGrounded == false && Input.IsKeyboardKeyDown(KeyboardKey.W) == false) // && Colliding with Ground
            //{
            //    playerCentre.Y -= gravity * Time.DeltaTime;
            //    yplayerCentre.Y -= direction.Y * speed * Time.DeltaTime;
            //}
                // if player isn't grounded, max height is achieved AND speed doesn't equal 0 
                    // lower player jump height and speed until value is 0 or player is grounded

            // Left
            if (Input.IsKeyboardKeyDown(KeyboardKey.A) && playerCentre.X > 0 || Input.IsKeyboardKeyDown(KeyboardKey.Left) && playerCentre.X > 0)
            {
                playerCentre.X -= playerVelocity.X * Time.DeltaTime;
            }

            // Right
            if (Input.IsKeyboardKeyDown(KeyboardKey.D) && playerCentre.X < 720 - playerWidth || Input.IsKeyboardKeyDown(KeyboardKey.Right) && playerCentre.X < 1280 + playerWidth)
            {
                playerCentre.X += playerVelocity.X * Time.DeltaTime;
            }
        }
        public void Collision()
        {
            
        }
    }
}
