using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Data;

/// <summary>
/// Enum for different ways player
/// can face for each animation state
/// </summary>
public enum PlayerState
{
    FaceLeft,
    WalkLeft,
    FaceRight,
    WalkRight,
    JumpLeft,
    JumpRight
}

// Player Character
namespace FinalGame
    {
    internal class Player : GameObject
        {
        // Fields
        private Vector2 velocity;
        private const int maxX = 500;
        private const int maxY = 1200;
        private const float decelFactor = 3400f;
        private const float neutralFactor = 2700f;
        private const float accelFactor = 2300f;
        private const float gravity = 2000f;
        private const float jumpHeight = -500f;
        private bool isGrounded;
        private float airtime;
        private float lastJumpInput;
        private bool frozen;
        private float invincibilityTimeRemaining;
        private int pressCount;
        private bool inObj;
        private bool inMg;

        //For Animation
        private PlayerState playerState;

        /// <summary>
        /// Allows to access the velocity.X
        /// outside of the player class
        /// </summary>
        public float VelocityX
        {
            get { return velocity.X; }
            set { velocity.X = value; }
        }

        /// <summary>
        /// Allows acces for the playerState
        /// enum outside of the player class
        /// </summary>
        public PlayerState PlayState
        {
            get { return playerState; }
        }

        /// <summary>
        /// Gets or sets the player's invincibility, which allows them to bypass enemy collision
        /// </summary>
        public bool Invincible { get; set; }

        /// <summary>
        /// Returns if the player's frozen
        /// </summary>
        public bool Frozen
        {
            get { return frozen; }
        }

        /// <summary>
        /// Returns if the player is in a objective or not
        /// </summary>
        public bool InObj
        {
            get { return inObj; }
        }

        /// <summary>
        /// Returns and/or modifies if the player is in a minigame
        /// </summary>
        public bool InMg
        {
            get { return inMg; }
            set { inMg = value; }
        }

        /// <summary>
        /// Creates a player
        /// </summary>
        /// <param name="position">Starting position</param>
        /// <param name="sprite">Starting sprite</param>
        public Player(Vector2 position, Texture2D sprite) : base(position, sprite) {
            velocity = Vector2.Zero;
            playerState = PlayerState.FaceRight;
            invincibilityTimeRemaining = 1;
            frozen = false;
            }


        /// <summary>
        /// Calculates the player's movement and moves them
        /// </summary>
        public void Move(float elapsedTime) {
            KeyboardState kb = Keyboard.GetState();
            int input = 0;

            // Only applies gravity when frozen
            if (frozen) {
                if (velocity.Y < 0)
                    velocity.Y = 0;
                velocity.Y += gravity * elapsedTime;
                Position += velocity * elapsedTime;
                return;
                }


            // Decrements and removes invincibility if needed
            if (Invincible) {
                invincibilityTimeRemaining -= elapsedTime;
                if (invincibilityTimeRemaining <= 0) {
                    Invincible = false;
                    invincibilityTimeRemaining = 1;
                    }
                }

            // X-Velocity
            if (kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left))
                input -= 1;
            if (kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right))
                input += 1;

            if (input == 0) {
                velocity.X -= Math.Sign(velocity.X) * neutralFactor * elapsedTime;
                if (velocity.X < 40 && velocity.X > -40)
                    velocity.X = 0;
                }
            else if (input * velocity.X >= 0) {
                velocity.X += input * accelFactor * elapsedTime;
                velocity.X = MathHelper.Clamp(velocity.X, -maxX, maxX);
            }
            else {
                velocity.X += input * decelFactor * elapsedTime;
                velocity.X = MathHelper.Clamp(velocity.X, -maxX, maxX);
                }


            // Y-Velocity

            // Updating constants
            if (!isGrounded)
                airtime += elapsedTime;
            else
                airtime = 0;

            lastJumpInput += elapsedTime;

            // Jumping
            if (Game1.IsSingleKeyPress(Keys.Space)) {
                lastJumpInput = 0;
                if (airtime < 0.07f) {
                    velocity.Y = jumpHeight;
                    isGrounded = false;
                    airtime = 0;
                }
            }
            if (isGrounded && lastJumpInput < 0.09f) {
                velocity.Y = jumpHeight;
                isGrounded = false;
            }

            // Gravity
            velocity.Y += gravity * elapsedTime;

            // Controlled jumps & floatier startup
            if (velocity.Y < 0)
                if (!(kb.IsKeyDown(Keys.Space)))
                    velocity.Y += 2f * gravity * elapsedTime;
                else if (airtime < 0.16f)
                    velocity.Y -= 1.5f * gravity * elapsedTime;

            // Faster falling than rising
            if (velocity.Y > 0)
                velocity.Y += 1.5f * gravity * elapsedTime;

            // Speed caps the player
            if (velocity.Y > maxY)
                velocity.Y = maxY;

            // Updates position
            Position += velocity * elapsedTime;
        }

        /// <summary>
        /// Resets player position and frozen
        /// </summary>
        /// <param name="pos"></param>
        public void Reset(Vector2 pos)
        {
            Position = pos;
            frozen = false;
        }


        /// <summary>
        /// Updates the Player
        /// for movement and playerState
        /// </summary>
        public override void Update(float elapsedTime) {
            Move(elapsedTime);
            if (!frozen) PlayerStateUpdate();
            else Mash();
            Collision(Level.Instance.CurrentLevel);
            if (ObjCollision(Level.Instance.Objectives) == null)
            {
                inObj = false;
                inMg = false;
            }
        }

        /// <summary>
        /// Handles collison between player and Game Objects
        /// </summary>
        /// <param name="map"></param>
        public void Collision(GameObject[,] map)
        {
            isGrounded = false;
            // Check for intersections
            Rectangle playerRect = GetTempRect();
            List<Rectangle> intersects = new List<Rectangle>();
            foreach (GameObject GO in map)
            {
                if (GO is Wall)
                {
                    Wall wall = GO as Wall;
                    if (playerRect.Intersects(wall.Collider))
                    {
                        intersects.Add(wall.Collider);
                    }
                }
            }
            foreach (Rectangle rect in intersects)
            {
                Rectangle overlap = Rectangle.Intersect(playerRect, rect);

                //Horizontal collision 
                if (overlap.Height >= overlap.Width)
                {
                    if (playerRect.X < rect.X)
                    {
                        playerRect.X -= overlap.Width;
                    }
                    else
                    {
                        playerRect.X += overlap.Width;
                    }
                }
            }

            foreach (Rectangle rect in intersects) {
                //Vertical collsion 
                Rectangle overlap = Rectangle.Intersect(playerRect, rect);
                if (overlap != Rectangle.Empty)
                    if (playerRect.Y < rect.Y && velocity.Y > 0) {
                        playerRect.Y -= overlap.Height;
                        isGrounded = true;
                        velocity.Y = 0;
                        }
                    else if (rect.Y <= playerRect.Y && velocity.Y < 0) {
                        playerRect.Y += overlap.Height;
                        velocity.Y = 0;
                        }
                }
            Position = new Vector2(playerRect.X - 18, playerRect.Y);


            List<Door> doors = Level.Instance.Doors;
            if (doors != null)
            {

                foreach (Door door in doors)
                {
                    if (door.Collider.Intersects(playerRect))
                    {
                        Level.Instance.UpdatePosition(door.Room);
                        Position = door.Entrence;
                        Level.Instance.LoadLevel(door.Room);

                        break;
                    }
                }
            }

        }

        /// <summary>
        /// Handles collision between player and objectives
        /// </summary>
        /// <param name="objectives"></param>
        public Objective ObjCollision(List<Objective> objectives)
        {
            Objective objective = null;
            for (int i = objectives.Count - 1; i >= 0; i--)
            {
                if (objectives[i].Collider.Intersects(GetTempRect()))
                {
                    objective = objectives[i];
                    inObj = true;
                    objectives[i].Collide(this);
                    if (objectives[i].Completed)
                    {
                        objectives.Remove(objectives[i]);
                        Level.Instance.TotalObjectives++;
                    }
                }
            }
            return objective;
        }

        /// <summary>
        /// Gets a rectangle for the given GameObject based on the its
        /// current position (a vector of float values)
        /// </summary>
        /// <returns>A rectangle representing the bounds of the GameObject</returns>
        private Rectangle GetTempRect()
        {
            return new Rectangle(
                (int)Position.X + 18,
                (int)Position.Y,
                54,
                90);
        }

        /// <summary>
        /// Freezes the player when the enemy captures him
        /// </summary>
        public void Held(bool faceLeft)
        {
            if (faceLeft) playerState = PlayerState.FaceLeft;
            else playerState = PlayerState.FaceRight;
            frozen = true;
            VelocityX = 0;
        }

        /// <summary>
        /// Forces the player to mash space to unfreeze
        /// </summary>
        public void Mash()
        {
            if (Game1.IsSingleKeyPress(Keys.Space))
            {
                pressCount++;
            }
            if (pressCount == 5)
            {
                frozen = false;
                Invincible = true;
                pressCount = 0;
            }
        }

        /// <summary>
        /// Updating the players
        /// state depending on which buttons are pressed down
        /// or is up, useful for animation
        /// </summary>
        public void PlayerStateUpdate()
        {
            KeyboardState kb = Keyboard.GetState();
            switch (playerState)
            {
                case PlayerState.FaceRight:
                    if (kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right))
                    {
                        playerState = PlayerState.WalkRight;
                    }
                    else if (kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left))
                    {
                        playerState = PlayerState.FaceLeft;
                    }
                    else if(kb.IsKeyDown(Keys.Space) && !isGrounded)
                    {
                        playerState = PlayerState.JumpRight;
                    }
                        break;
                case PlayerState.WalkRight:
                        if (kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left))
                        {
                            playerState = PlayerState.FaceLeft;
                        }
                        else if (kb.IsKeyUp(Keys.D) && kb.IsKeyUp(Keys.Right))
                        {
                            playerState = PlayerState.FaceRight;
                        }
                    else if (kb.IsKeyDown(Keys.Space) && !isGrounded)
                    {
                        playerState = PlayerState.JumpRight;
                    }
                    break;
                case PlayerState.FaceLeft:
                    if (kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left))
                    {
                        playerState = PlayerState.WalkLeft;
                    }
                    else if (kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right))
                    {
                        playerState = PlayerState.FaceRight;
                    }
                    else if (kb.IsKeyDown(Keys.Space) && !isGrounded)
                    {
                        playerState = PlayerState.JumpLeft;
                    }
                    break;
                case PlayerState.WalkLeft:
                    if (kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right))
                    {
                        playerState = PlayerState.FaceRight;
                    }
                    else if (kb.IsKeyUp(Keys.A) && kb.IsKeyUp(Keys.Left))
                    {
                        playerState = PlayerState.FaceLeft;
                    }
                    else if (kb.IsKeyDown(Keys.Space) && !isGrounded)
                    {
                        playerState = PlayerState.JumpLeft;
                    }
                    break;
                case PlayerState.JumpLeft:
                    if (isGrounded)
                    {
                        playerState = PlayerState.FaceLeft;
                    }
                    break;
                case PlayerState.JumpRight:
                    if (isGrounded)
                    {
                        playerState = PlayerState.FaceRight;
                    }
                    break;
            }
        }
    }
}
