using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// Basic Game Object
// Andres Lorenzo
namespace FinalGame
    {
    internal class GameObject 
        {
        // Fields
        private Vector2 position;
        private Texture2D sprite;

        // Properties
        public Vector2 Position {
            get { return position; }
            set { position = value; }
            }
        public Texture2D Sprite {
            get { return sprite; }
            set { sprite = value; }
            }


        /// <summary>
        /// Creates a game object
        /// </summary>
        /// <param name="position">Starting position</param>
        /// <param name="sprite">Initial sprite</param>
        public GameObject(Vector2 position, Texture2D sprite) {
            this.position = position;
            this.sprite = sprite;
            }

        /// <summary>
        /// Draws the object to the screem
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch to use</param>
        public virtual void Draw(SpriteBatch spriteBatch) {
            spriteBatch.Draw(sprite, position, Color.White);
            }

        /// <summary>
        /// Updates the object
        /// </summary>
        public virtual void Update(float elapsedTime) {
            }
        }
    }
