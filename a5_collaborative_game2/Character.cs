using System;
using System.Numerics;

namespace MohawkGame2D
{
    internal static class Character
    {
        public static Vector2 playerCentre;
        public static float gravity = 500f;
        public static float verticalSpeed = 0f;
        public static Vector2 playerVelocity;
        public static float baseSpeed = 50;
        public static int playerHeight;
        public static int playerWidth;
        public static int playerBottom;
        public static bool isPlayerGrounded;
        public static float baseJumpDelay = 0.5f;
        public static float jumpDelay = 0f;


        public static float y_ground = 0;
        public static float x_ground = 0;


        public static void Setup()
        {
            verticalSpeed = baseSpeed;
            playerCentre = new Vector2(350, 1115);
            playerVelocity = new Vector2(0, 0);
            playerHeight = 60;
            playerWidth = 30;
            isPlayerGrounded = true;
        }

        public static void Update()
        {
            DrawCharacter();
            Movement();
            Collision();
        }

        public static void DrawCharacter()
        {
            // Draw Character
            Draw.SetFillColor(Color.Green);
            Draw.Rectangle(playerCentre.X, playerCentre.Y, playerWidth, playerHeight);
        }

        public static void Movement()
        {
            Vector2 direction = Vector2.Normalize(playerVelocity);
            float speed = playerVelocity.Length();

            // Jump
            // Gave players multiple options based on how they like their control scheme. Could add button mapping but that sounds like a lot of work :/


            // Initate jump
            if (Input.IsKeyboardKeyPressed(KeyboardKey.W) && isPlayerGrounded == true && Collision() == true || Input.IsKeyboardKeyPressed(KeyboardKey.Space) && isPlayerGrounded == true && Collision() == true || Input.IsKeyboardKeyPressed(KeyboardKey.Up) && isPlayerGrounded == true && Collision() == true)
            {
                playerVelocity.Y += speed * 0.75f;
                isPlayerGrounded = false;
            }
            // Land on the surface
            if (isPlayerGrounded == false && Collision() == true && jumpDelay >= baseJumpDelay)
            {
                isPlayerGrounded = true;
                jumpDelay = 0;
                playerVelocity = new Vector2(360, 180);
                //what changes
            }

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

        public static void Gravity()
        {
            //Console.WriteLine(playerVelocity);
            // Apply gravity
            playerVelocity.Y -= gravity * Time.DeltaTime;

            // Update position
            playerCentre.Y -= playerVelocity.Y * Time.DeltaTime;
        }

        public static bool Collision()
        {
            if (playerCentre.Y >= y_ground - playerHeight && playerCentre.X <= x_ground - playerWidth && playerCentre.X >= x_ground + playerWidth)
            {
                return true;
            }
            return false;
        }
    }
}
