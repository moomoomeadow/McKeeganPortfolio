
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace FinalGame
{
    internal class Objective : GameObject
    {
        private bool completed;
        private bool touched;
        private Rectangle collider;
        private SpriteFont font;
        private ContentManager content;
        private Minigame mg;
        private Player p1;

        /// <summary>
        /// Initializes completed and creates collision rectangle
        /// </summary>
        /// <param name="position"></param>
        /// <param name="sprite"></param>
        public Objective(Vector2 position, Texture2D sprite, SpriteFont font, ContentManager content) : base(position, sprite)
        {
            completed = false;
            touched = false;
            collider = new Rectangle((int)position.X, (int)position.Y, sprite.Width, sprite.Height);
            this.font = font;
            this.content = content;
            mg = null;
        }

        /// <summary>
        /// Returns completed
        /// </summary>
        public bool Completed
        {
            get { return completed; }
            set { completed = value; }
        }

        /// <summary>
        /// Returns collider
        /// </summary>
        public Rectangle Collider
        {
            get { return collider; }
        }

        /// <summary>
        /// Completes this objective if collision is detected
        /// </summary>
        public void Collide(Player p1)
        {
            touched = true;
            this.p1 = p1;
            Interact();
        }

        /// <summary>
        /// Creates minigame when the player presses X
        /// </summary>
        public void Interact()
        {
            KeyboardState kb = Keyboard.GetState();
            if (kb.IsKeyDown(Keys.X))
            {
                if (mg == null) mg = new Minigame(this, content, font, new Rectangle(10*48, 5*48, 500, 500));
            }
        }

        /// <summary>
        /// Draws image, and writes instructions when necessary
        /// </summary>
        /// <param name="spriteBatch"></param>
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (touched)
            {
                spriteBatch.DrawString(font, "Press X to destroy", new Vector2(Position.X - collider.Width, Position.Y - 100), Color.White);
                touched = false;
            }
            base.Draw(spriteBatch);
            if (mg != null && p1 != null && p1.InObj)
            {
                p1.InMg = true;
                mg.Draw(spriteBatch);
            }
            else
            {
                mg = null;
            }
        }


        
    }
}
