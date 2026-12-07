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
        public bool isPlayerGrounded;
        public float baseJumpDelay = 0.5f;
        public float jumpDelay = 0f;


        public float x_ground = 0;
        public float y_ground = 0;

        public Vector2 character_center;
        public Vector2 character_bottom_left;
        public Vector2 character_bottom_right;

        public Vector2[] x_ground_left = new Vector2[999];
        public Vector2[] x_ground_right = new Vector2[999];
        public float[] y_ground_new = new float[999];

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
            //playerCentre.X = Window.Width / 2;
            //playerCentre.Y = 1020;
            playerVelocity = new Vector2(360,180);
            verticalSpeed = baseSpeed;

            for (int i = 0; i < x_ground_left.Length; i++)
            {
                x_ground_left[i] = new Vector2(0, 0);
            }

            for (int i = 0; i < x_ground_right.Length; i++)
            {
                x_ground_right[i] = new Vector2(0, 0);
            }

            for (int i = 0; i < y_ground_new.Length; i++)
            {
                y_ground_new[i] = 0;
            }

            //add another for loop which when creating a new part loops through all of these and when it gets the first 0, 0 ends the loop prematurely and updates the variable to the specified point

        }

        public void Update()
        {
            DrawCharacter();
            Movement();

            Draw.SetFillColor(Color.Red);
            Draw.Circle(character_center.X, character_center.Y, 5);
            Draw.Circle(character_bottom_left.X, character_bottom_left.Y, 5);
            Draw.Circle(character_bottom_right.X, character_bottom_right.Y, 5);
        }

        public void DrawCharacter()
        {
            // Draw Character
            Draw.SetFillColor(Color.Green);
            Draw.Rectangle(playerCentre.X, playerCentre.Y, playerWidth, playerHeight);
        }

        public void Movement()
        {

            this.character_center = new Vector2((playerCentre.X + (playerWidth / 2)), (playerCentre.Y + (playerHeight / 2)));
            this.character_bottom_left = new Vector2(playerCentre.X, (playerCentre.Y + playerHeight));
            this.character_bottom_right = new Vector2((playerCentre.X + playerWidth), (playerCentre.Y + playerHeight));

            Vector2 direction = Vector2.Normalize(playerVelocity);
            float speed = playerVelocity.Length();

            // Jump
            // Gave players multiple options based on how they like their control scheme. Could add button mapping but that sounds like a lot of work :/

            
            // Initate jump
            if (Input.IsKeyboardKeyPressed(KeyboardKey.W) && isPlayerGrounded == true && Collision() == true)
            {
                //playerVelocity.X -= speed * 10;
                isPlayerGrounded = false;
                Console.WriteLine("1");
            }
            // Land on the surface
            if (isPlayerGrounded == false && Collision() == true && jumpDelay >= baseJumpDelay)
            {
                isPlayerGrounded = true;
                jumpDelay = 0;
                playerVelocity = new Vector2(360, 180);
                Console.WriteLine("2");
            }

            if (isPlayerGrounded == false)
            {
                jumpDelay += Time.DeltaTime;
                Gravity();
                Console.WriteLine("falling");
            }
            if (isPlayerGrounded == true && jumpDelay >= baseJumpDelay)
            {
                playerCentre.Y = 1030;
                playerVelocity.Y = 180;
                Console.WriteLine("4");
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
            
            for (int i = 0; i < x_ground_left.Length; i++)
            {
                if (character_bottom_left.X <  x_ground_left[i].X && character_bottom_right.X > x_ground_right[i].X)
                {
                    if (playerCentre.Y >= (y_ground_new[i] - playerHeight))
                    {
                        return true;
                    }
                }
            }

            Console.WriteLine("false");
            return false;
        }
    }
}
