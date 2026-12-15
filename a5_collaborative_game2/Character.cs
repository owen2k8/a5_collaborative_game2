using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

namespace MohawkGame2D
{
    //creating character class
    public class Character
    {
        //defining all of the variables
        public Vector2 playerCentre;
        public float gravity = 500f;
        public float verticalSpeed = 0f;
        public Vector2 playerVelocity;
        public float baseSpeed = 50;
        public int playerHeight;
        public int playerWidth;
        public bool isPlayerGrounded;
        public bool isPlayerFalling;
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

        //defining character function
        public Character(Vector2 g_playerCentre, Vector2 playerVelocity, int playerHeight, int playerWidth, bool isPlayerGrounded)
        {
            this.playerCentre = g_playerCentre;
            this.playerVelocity = new Vector2();
            this.playerHeight = playerHeight;
            this.playerWidth = playerWidth;
            this.isPlayerGrounded = isPlayerGrounded;
        }

        //defines setup
        public void Setup()
        {
            playerVelocity = new Vector2(360, 180);
            verticalSpeed = baseSpeed;
        }

        //defines update
        public void Update(Game game)
        {
            if (Game.current_level != 4)
            {
                //draws character and checks if player is moving
                DrawCharacter(game);
                Movement(game);

                //draws character sprite
                //Graphics.Draw(character_image, playerCentre);

                //clears platforms list
                game.Platforms.Clear();
            }
        }

        //defines draw character function
        public void DrawCharacter(Game game)
        {
            // Draw Character

            //gets platform list
            List<Platform> Platforms = game.GetPlatforms();

            //sets player colour to  green
            Draw.SetFillColor(Color.Green);
            //draws player
            Draw.Rectangle(playerCentre.X, playerCentre.Y, playerWidth, playerHeight);

            //sets platform colours to red
            Draw.SetFillColor(Color.Red);

            //checks if player is holding a
            if (Input.IsKeyboardKeyDown(KeyboardKey.A))
            {
                //changes character sprite to idle facing left
                character_image = Graphics.LoadTexture("../../../assets/graphics/left_idle_facing.png"); //facing left - idle

                //sets facing left to true and facing right to false
                facing_left = true;
                facing_right = false;

                //checks if player is falling or jumping
                if (isPlayerFalling == true || jumpInitiated == true)
                {
                    //updates player sprite to facing left falling/jumping sprite
                    character_image = Graphics.LoadTexture("../../../assets/graphics/fallingplaceholder.png"); //facing left - falling/jumping
                }
            }
            else if (Input.IsKeyboardKeyDown(KeyboardKey.D))
            {
                //sets player sprite to facing right idle
                character_image = Graphics.LoadTexture("../../../assets/graphics/right_idle_facing.png"); //facing right - idle

                //sets facing left to false and facing right to true
                facing_left = false;
                facing_right = true;

                //checks if player is falling or jumping
                if (isPlayerFalling == true || jumpInitiated == true)
                {
                    //sets player sprite to facing right falling/jumping
                    character_image = Graphics.LoadTexture("../../../assets/graphics/rightplaceholderfalling.png"); //facing right - falling/jumping
                }
            }
            else //checks if player isn't moving/falling or jumping
            {
                if (facing_left) //checks if player is facing left
                {
                    //updates player sprite to facing left idle
                    character_image = Graphics.LoadTexture("../../../assets/graphics/left_idle_placeholder.png"); // facing left - idle

                    if (jumpInitiated) //checks if player is jumping
                    {
                        //updates player sprite to facing left while jumping
                        character_image = Graphics.LoadTexture("../../../assets/graphics/fallingplaceholder.png"); //facing left - falliing/jumping
                    }

                }
                else if (facing_right) //checks if player is facing right
                {
                    //updates player sprite to facing right idle
                    character_image = Graphics.LoadTexture("../../../assets/graphics/right_idle_placeholder.png"); //facing right - idle

                    if (jumpInitiated) //checks if player is jumping
                    {
                        //updates player sprite to jumping while facing right
                        character_image = Graphics.LoadTexture("../../../assets/graphics/rightplaceholderfalling.png"); //facing right - falling/jumping
                    }

                }
            }

        }

        //defines movement function
        public void Movement(Game game)
        {
            //gets platform list, player direction, and player speed
            List<Platform> Platforms = game.GetPlatforms();
            Vector2 direction = Vector2.Normalize(playerVelocity);
            float speed = playerVelocity.Length();


            //checks if the player jumps and initiates the jump
            if (Input.IsKeyboardKeyPressed(KeyboardKey.W) && isPlayerGrounded == true && Collision(Platforms) == true)
            {
                jumpInitiated = true;
                playerVelocity = new Vector2(360, 180);
                playerVelocity.Y += speed * 0.75f;
                isPlayerGrounded = false;
            }
            //checks if the player is on a surface and stops velocity
            if (isPlayerGrounded == false && Collision(Platforms) == true && jumpDelay >= baseJumpDelay)
            {
                isPlayerGrounded = true;
                jumpDelay = 0;
                playerVelocity = new Vector2(360, 180);
                jumpInitiated = false;
            }

            //checks if the player is currently in the air, if true prevents them from jumping again
            if (isPlayerGrounded == false)
            {
                jumpDelay += Time.DeltaTime;
                Gravity();
            }

            //checks if player is holding a, if true makes the player move left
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

            //checks if the player is holding d, if true makes the player move right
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

        //defines gravity function
        public void Gravity()
        {
            //applies gravity
            gravity = 500f;
            playerVelocity.Y -= gravity * Time.DeltaTime;

            //updates position
            playerCentre.Y -= playerVelocity.Y * Time.DeltaTime;
        }

        //checks if the player is grounded, if false makes the player fall
        public bool GetPlayerGrounded(List<Platform> playerPlatforms)
        {
            //defines variables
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

            //checks each platform in the list
            foreach (Platform platform in allPlatforms)
            {

                float platLeft = platform.position.X;
                float platRight = platform.position.X + platform.size.X;
                float platTop = platform.position.Y;
                float platBottom = platform.position.Y + platform.size.Y;

                bool overlap = playerRight > platLeft && playerLeft < platRight &&
                               playerBottom > platTop && playerBottom < platBottom;

                //checks if each platform is not colliding with the player, if false adds one to the false_platforms variable
                if (!overlap)
                {
                    false_platforms++;
                }
            }

            //checks if the false_platforms variable is the same as the amount of platforms, if true makes the player fall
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


        //defines collision function
        public bool Collision(List<Platform> playerPlatforms)
        {
            //sets player grounded to false
            isPlayerGrounded = false;

            //defines player position variables
            float playerLeft = playerCentre.X;
            float playerRight = playerCentre.X + playerWidth;
            float playerTop = playerCentre.Y;
            float playerBottom = playerCentre.Y + playerHeight;

            //checks if player is below the screen and respawns them
            if (playerTop > 1200)
            {
                playerCentre = new Vector2(350, 1105);
                playerVelocity = new Vector2(360, 180);

            }

            //gets the platforms
            List<Platform> allPlatforms = new List<Platform>();
            allPlatforms.AddRange(playerPlatforms);

            //checks all the platforms
            foreach (Platform platform in allPlatforms)
            {
                //defines player direction and speed and platform positioning
                Vector2 direction = Vector2.Normalize(playerVelocity);
                float speed = playerVelocity.Length();
                float platLeft = platform.position.X;
                float platRight = platform.position.X + platform.size.X;
                float platTop = platform.position.Y;
                float platBottom = platform.position.Y + platform.size.Y;

                //checks if player is colliding with platform
                bool overlap = playerRight > platLeft && playerLeft < platRight &&
                               playerBottom > platTop && playerBottom < platBottom;

                //checks if overlap is false, if so then continues
                if (!overlap) continue;

                
                //defines variables for player position and platform position comparisons
                float fromTop = playerBottom - platTop;
                float fromBottom = platBottom - playerTop;
                float fromLeft = playerRight - platLeft;
                float fromRight = platRight - playerLeft;
                bool isVertical = ((fromTop < fromLeft && fromTop < fromRight) && (fromBottom < fromLeft && fromBottom < fromRight));

                //sets player falling to false
                isPlayerFalling = false;

                //compares where the player's position is to the position of the platform
                if (fromTop < fromLeft && fromTop < fromRight && playerVelocity.Y >= 0)
                {
                    playerVelocity.Y = speed * 0.65f;

                    Gravity();
                    isPlayerGrounded = false;
                    return true;

                }
                else if (fromBottom < fromLeft && fromBottom < fromRight && playerVelocity.Y < 0)
                {
                    playerVelocity.Y += speed * 0.65f;

                    Gravity();
                    isPlayerGrounded = false;
                    return false;
                }
                else if (!isVertical)
                {

                    if (fromLeft < fromRight)
                    {

                        playerVelocity.X = playerVelocity.X * Time.DeltaTime;

                        return true;
                    }
                    else
                    {

                        playerVelocity.X = playerVelocity.X * Time.DeltaTime;

                        return true;
                    }
                }
            }


            // checks if the player is in the bounds of the level
            if (playerTop <= 300 && playerBottom >= 550 || playerRight >= 600 && playerLeft <= 200)
            {
                playerCentre.X = 390;
                playerCentre.Y = 420;
                playerVelocity = Vector2.Zero;
            }

            //allows the player to proceed to the next level once reaching the top
            if (playerTop <= 0)
            {
                Game.current_level++;
                playerCentre = new Vector2(350, 1105);
            }

            return false;
        }
    }
}