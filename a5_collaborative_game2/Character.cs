using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Character
    {
        public Vector2 playerCentre;
        public float gravity = 500f;
        public float verticalSpeed = 0f;
        public Vector2 playerVelocity;
        public float baseSpeed = 50;
        public int playerHeight;
        public int playerWidth;
        public int playerBottom;
        public bool isPlayerGrounded;
        public float baseJumpDelay = 0.5f;
        public float jumpDelay = 0f;

        public float y_ground = 0;
        public float x_ground = 0;

        public Character(Vector2 g_playerCentre, Vector2 playerVelocity, int playerHeight, int playerWidth, bool isPlayerGrounded)      // put in "this." all variables
        {
            this. playerCentre = g_playerCentre;
            this. playerVelocity = new Vector2();
            this.playerHeight = playerHeight;
            this.playerWidth = playerWidth;
            this.isPlayerGrounded = isPlayerGrounded;
        }

        public void Setup()
        {
            playerVelocity = new Vector2(360, 180);
            verticalSpeed = baseSpeed;
        }

        public void Update()
        {
            DrawCharacter();
            Movement();
            Collision();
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
            if (isPlayerGrounded == true && jumpDelay >= baseJumpDelay)
            {
                playerCentre.Y = 1030;
                playerVelocity.Y = 180;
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

        public void Gravity()
        {
            //Console.WriteLine(playerVelocity);
            // Apply gravity
            playerVelocity.Y -= gravity * Time.DeltaTime;

            // Update position
            playerCentre.Y -= playerVelocity.Y * Time.DeltaTime;
        }

        public bool Collision()
        {
            if (playerCentre.Y >= y_ground - playerHeight)
            {
                return true;
            }
                

            return false;
        }
    }
}
