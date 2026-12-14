using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

// Basic Enemy
// Andres Lorenzo
namespace FinalGame
    {
    internal class Enemy : GameObject
        {
        // Fields
        private Vector2 velocity;
        private Vector2 startingPosition;
        private Vector2 endPosition;
        private bool holding;
        private Texture2D holdingSprite;

        /// <summary>
        /// Sets a new end position for the enemy
        /// </summary>
        public Vector2 EndPosition { set => endPosition = value; }

        
        //Properties
        /// <summary>
        /// Allows for getting and
        /// setting for the velocity field
        /// </summary>
        public Vector2 Velocity
        {
            get { return velocity; }
            set { velocity = value; }
        }

        /// <summary>
        /// Returns and/or modifies if the enemy is holding the player
        /// </summary>
        public bool Holding
        {
            get { return holding; }
            set { holding = value; }
        }

        /// <summary>
        /// Creates a basic enemy
        /// </summary>
        /// <param name="position">Starting position of the enemy</param>
        /// <param name="sprite">Sprite for the enemy</param>
        public Enemy(Vector2 startPos, Vector2 endPos, Texture2D sprite) : base(startPos, sprite) {
            velocity = Vector2.Zero;
            startingPosition = startPos;
            endPosition = endPos;
            }

        /// <summary>
        /// Creates the basic enemy without a desinated end posision
        /// </summary>
        /// <param name="startPos">Starting position of the enemy</param>
        /// <param name="sprite">Sprite for the enemy</param>
        public Enemy(Vector2 startPos, Texture2D sprite, Texture2D holdingSprite) : base(startPos, sprite)
        {
            velocity = Vector2.Zero;
            startingPosition = startPos;
            endPosition = startPos;
            this.holdingSprite = holdingSprite;
        }


        /// <summary>
        /// Moves the enemy
        /// CURRENT: moves back and forth across 200 pixels as a demo
        /// </summary>
        public void Move() {
            if (velocity == Vector2.Zero)
                velocity = new Vector2(5, 0);
            if (Math.Sign(Position.X - startingPosition.X) == Math.Sign(Position.X -  endPosition.X))
                velocity *= -1;
            Position += velocity;
            }


        /// <summary>
        /// Checks if the enemy has collided with the player
        /// </summary>
        /// <param name="p">Player</param>
        /// <returns>true if the enemy and player intersect, false otherwise</returns>
        public bool CheckPlayerCollision(Player p) {
            if (p.Invincible)
                return false;
            // Currently the hitbox is the entire sprite of both player and enemy
            // This would feel unfair in practice most likely
            Rectangle playerHitbox = new Rectangle(p.Position.ToPoint(), new Point(50, 50));
            Rectangle enemyHitbox = new Rectangle(this.Position.ToPoint(), new Point(50, 50));
            return (enemyHitbox.Intersects(playerHitbox));
            }

        /// <summary>
        /// Animation for the enemy
        /// similar to the player's run animation
        /// </summary>
        /// <param name="flip"></param>
        public void AnimationEnemy(SpriteEffects flip,SpriteBatch sp,int currentFrame)
        {
            sp.Draw(Sprite, new Rectangle((int)Position.X, (int)Position.Y, 90, 90), new Rectangle(currentFrame * 48, 12, 35, 36),
                Color.White, 0, Vector2.Zero, flip, 0);
        }

        /// <summary>
        /// Animation for enemy capturing player
        /// </summary>
        /// <param name="flip"></param>
        /// <param name="sp"></param>
        /// <param name="currentFrame"></param>
        public void AnimationEnemyGrab(SpriteEffects flip, SpriteBatch sp, int currentFrame)
        {
            sp.Draw(holdingSprite, new Rectangle((int)Position.X, (int)Position.Y, 90, 90), new Rectangle(currentFrame * 48, 12, 35, 36),
                Color.White, 0, Vector2.Zero, flip, 0);
        }

        /// <summary>
        /// Updates the enemy's state
        /// </summary>
        public override void Update(float elapsedTime) {
            if (!holding) Move();
            }
        }
    }
