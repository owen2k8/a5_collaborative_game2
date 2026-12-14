using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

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
        public bool isPlayerFalling; //isPlayerGrounded is kinda inaccurate
        public bool jumpInitiated;
        public float baseJumpDelay = 0.5f;
        public float jumpDelay = 0f;
        public float fromTop = 0;
        public float fromBottom = 0;
        public float fromLeft = 0;
        public float fromRight = 0;
        public float x_ground = 0;
        public float y_ground = 0;
        bool isStageClear = false;

        Texture2D character_image = Graphics.LoadTexture("../../../assets/graphics/placeholder2.png");

        public bool facing_left = false;
        public bool facing_right = true;
        public bool jumping_facing_left = false;
        public bool jumping_facing_right = false;
        public bool walking_facing_left = false;
        public bool walking_facing_right = false;

        public Character(Vector2 g_playerCentre, Vector2 playerVelocity, int playerHeight, int playerWidth, bool isPlayerGrounded)      // put in "this." all variables
        {
            this.playerCentre = g_playerCentre;
            this.playerVelocity = new Vector2();
            this.playerHeight = playerHeight;
            this.playerWidth = playerWidth;
            this.isPlayerGrounded = isPlayerGrounded;
        }

        public void Setup()
        {
            //playerCentre.X = Window.Width / 2;
            //playerCentre.Y = 1020;
            playerVelocity = new Vector2(360, 180);
            verticalSpeed = baseSpeed;
        }

        public void Update(Game game)
        {
            DrawCharacter(game);
            Movement(game);

            Graphics.Draw(character_image, playerCentre);


            game.Platforms.Clear();


            //Collision();
            //Console.WriteLine(playerVelocity);
        }

        public void DrawCharacter(Game game)
        {
            // Draw Character

            List<Platform> Platforms = game.GetPlatforms();

            Draw.SetFillColor(Color.Green);
            Draw.Rectangle(playerCentre.X, playerCentre.Y, playerWidth, playerHeight);

            Draw.SetFillColor(Color.Red);

            if (Input.IsKeyboardKeyDown(KeyboardKey.A))
            {
                character_image = Graphics.LoadTexture("../../../assets/graphics/left_idle_facing.png"); //facing left - idle

                facing_left = true;
                facing_right = false;

                if (isPlayerFalling == true || jumpInitiated == true)
                {
                    character_image = Graphics.LoadTexture("../../../assets/graphics/fallingplaceholder.png"); //facing left - falling/jumping
                }
            }
            else if (Input.IsKeyboardKeyDown(KeyboardKey.D))
            {
                character_image = Graphics.LoadTexture("../../../assets/graphics/right_idle_facing.png"); //facing right - idle

                facing_left = false;
                facing_right = true;

                if (isPlayerFalling == true || jumpInitiated == true)
                {
                    character_image = Graphics.LoadTexture("../../../assets/graphics/rightplaceholderfalling.png"); //facing right - falling/jumping
                }
            }
            else
            {
                if (facing_left)
                {
                    character_image = Graphics.LoadTexture("../../../assets/graphics/left_idle_placeholder.png"); // facing left - idle

                    if (jumpInitiated)
                    {
                        character_image = Graphics.LoadTexture("../../../assets/graphics/fallingplaceholder.png"); //facing left - falliing/jumping
                    }

                }
                else if (facing_right)
                {
                    character_image = Graphics.LoadTexture("../../../assets/graphics/right_idle_placeholder.png"); //facing right - idle

                    if (jumpInitiated)
                    {
                        character_image = Graphics.LoadTexture("../../../assets/graphics/rightplaceholderfalling.png"); //facing right - falling/jumping
                    }

                }
            }

        }

        public void Movement(Game game)
        {
            List<Platform> Platforms = game.GetPlatforms();
            Vector2 direction = Vector2.Normalize(playerVelocity);
            float speed = playerVelocity.Length();

            // Jump
            // Gave players multiple options based on how they like their control scheme. Could add button mapping but that sounds like a lot of work :/


            // Initate jump
            if (Input.IsKeyboardKeyPressed(KeyboardKey.W) && isPlayerGrounded == true && Collision(Platforms) == true)
            {
                jumpInitiated = true;
                playerVelocity = new Vector2(360, 180);
                playerVelocity.Y += speed * 0.65f;
                isPlayerGrounded = false;
            }
            // Land on the surface
            if (isPlayerGrounded == false && Collision(Platforms) == true && jumpDelay >= baseJumpDelay)
            {
                isPlayerGrounded = true;
                jumpDelay = 0;
                playerVelocity = new Vector2(360, 180);
                jumpInitiated = false;
                //what changes
            }

            if (isPlayerGrounded == false)
            {
                jumpDelay += Time.DeltaTime;
                Gravity();
            }


            //if (isPlayerGrounded == true && jumpDelay >= baseJumpDelay)
            //{
                //playerCentre.Y = 1030;
                //playerVelocity.Y = 180;
            //}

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
                facing_left = true;
                facing_right = false;

                if (isPlayerFalling == false && jumpInitiated == false)
                {
                    GetPlayerGrounded(Platforms);
                }

            }

            // Right
            if (Input.IsKeyboardKeyDown(KeyboardKey.D) && playerCentre.X < 720 - playerWidth || Input.IsKeyboardKeyDown(KeyboardKey.Right) && playerCentre.X < 1280 + playerWidth)
            {
                playerCentre.X += playerVelocity.X * Time.DeltaTime;
                facing_left = false;
                facing_right = true;

                if (isPlayerFalling == false && jumpInitiated == false)
                {
                    GetPlayerGrounded(Platforms);
                }

            }
        }

        public void Gravity()
        {
            // Apply gravity
            gravity = 500f;
            playerVelocity.Y -= gravity * Time.DeltaTime;

            // Update position
            playerCentre.Y -= playerVelocity.Y * Time.DeltaTime;
        }

        public bool GetPlayerGrounded(List<Platform> playerPlatforms)
        {

            Vector2 direction = Vector2.Normalize(playerVelocity);
            float speed = playerVelocity.Length();
            float playerLeft = playerCentre.X;
            float playerRight = playerCentre.X + playerWidth;
            float playerTop = playerCentre.Y;
            float playerBottom = playerCentre.Y + playerHeight;

            List<Platform> allPlatforms = new List<Platform>();
            allPlatforms.AddRange(playerPlatforms);

            int platform_amount = allPlatforms.Count;
            int false_platforms = 0;

            foreach (Platform platform in allPlatforms)
            {

                float platLeft = platform.position.X;
                float platRight = platform.position.X + platform.size.X;
                float platTop = platform.position.Y;
                float platBottom = platform.position.Y + platform.size.Y;

                bool overlap = playerRight > platLeft && playerLeft < platRight &&
                               playerBottom > platTop && playerBottom < platBottom;

                if (!overlap)
                {
                    false_platforms++;
                }
            }

            if (false_platforms == platform_amount)
            {
                playerVelocity.Y -= speed * 0.65f;
                isPlayerFalling = true;
                false_platforms = 0;
                isPlayerGrounded = false;
                return false;
            }

            return false;
        }

        public bool Collision(List<Platform> playerPlatforms) //public void Collision(List<Platforms> playerPlatforms, List<Platforms> attackPlatforms)
        {

            isPlayerGrounded = false;

            float playerLeft = playerCentre.X;
            float playerRight = playerCentre.X + playerWidth;
            float playerTop = playerCentre.Y;
            float playerBottom = playerCentre.Y + playerHeight;

            if (playerTop > 1200)
            {
                playerCentre = new Vector2(350, 1105);
            }

            // Combine both lists if you like:
            List<Platform> allPlatforms = new List<Platform>();
            allPlatforms.AddRange(playerPlatforms);
            //allPlatforms.AddRange(attackPlatforms);

            foreach (Platform platform in allPlatforms)
            {
                Vector2 direction = Vector2.Normalize(playerVelocity);
                float speed = playerVelocity.Length();
                float platLeft = platform.position.X;
                float platRight = platform.position.X + platform.size.X;
                float platTop = platform.position.Y;
                float platBottom = platform.position.Y + platform.size.Y;

                bool overlap = playerRight > platLeft && playerLeft < platRight &&
                               playerBottom > platTop && playerBottom < platBottom;

                //fallback overlap bool if it stops working
                //bool overlap = playerRight > platLeft && playerLeft < platRight &&
                //playerBottom > platTop && playerBottom < platBottom;

                //Draw.Circle(playerLeft, playerBottom, 5);
                //Draw.Circle(playerRight, playerBottom, 5);

                //Draw.Circle(platLeft, platTop, 5);
                //Draw.Circle(platRight, platTop, 5);


                if (!overlap) continue;

                

                float fromTop = playerBottom - platTop;
                float fromBottom = platBottom - playerTop;
                float fromLeft = playerRight - platLeft;
                float fromRight = platRight - playerLeft;
                bool isVertical = ((fromTop < fromLeft && fromTop < fromRight) && (fromBottom < fromLeft && fromBottom < fromRight));
                //errors out but fixes if an or statement is here

                isPlayerFalling = false;

                Console.WriteLine("jump initiated false");

                if (fromTop < fromLeft && fromTop < fromRight && playerVelocity.Y >= 0)
                {
                    //playerCentre.Y -= fromTop;
                    //playerCentre.Y -= fromTop;
                    playerVelocity.Y = speed * 0.65f;
                    //isPlayerGrounded = true;

                    Gravity();
                    isPlayerGrounded = false;
                    return true;

                }
                else if (fromBottom < fromLeft && fromBottom < fromRight && playerVelocity.Y < 0)
                {
                    //playerCentre.Y += fromBottom;
                    playerVelocity.Y += speed * 0.65f;

                    Gravity();
                    isPlayerGrounded = false;
                    return false;
                }
                else if (!isVertical)
                {

                    if (fromLeft < fromRight)
                    {
                        Console.WriteLine("left");
                        //playerCentre.X -= fromLeft;

                        playerVelocity.X = playerVelocity.X * Time.DeltaTime;

                        return true;
                    }
                    else
                    {
                        Console.WriteLine("right");
                        //playerCentre.X += fromRight;  Made player teleport to left or right side upon touching platform

                        playerVelocity.X = playerVelocity.X * Time.DeltaTime;

                        return true;
                    }
                }
            }


            // walls / player area
            if (playerTop <= 300 && playerBottom >= 550 || playerRight >= 600 && playerLeft <= 200) //check if and/or statements are declared properly
            {
                playerCentre.X = 390;
                playerCentre.Y = 420;
                //currentHealth -= 1; idk if there will be health
                playerVelocity = Vector2.Zero;

                Console.WriteLine("4");
            }
            //Console.WriteLine(playerTop);
            if (playerTop <= 0)
            {
                Console.WriteLine("yeah");
                Game.current_level++;
                playerCentre = new Vector2 (350, 1105);
            }
            else if (playerTop <= 0 && Game.current_level >= 4)
            {
                // draw win screen
            }

            return false;
        }

        //public bool Collision()
        //{
        //if (playerCentre.Y >= y_ground - playerHeight)
        //{
        //    return true;
        // }


        //return false;
        // }
    }
}