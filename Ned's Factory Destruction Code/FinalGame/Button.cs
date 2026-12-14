using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mime;
using Microsoft.Xna.Framework.Content;
//Cameron Murphy
//3/23/2026
//A simple button class
namespace FinalGame
{
    //tbh didn't use this
    delegate void Clicked();

    internal class Button: GameObject
    {
        //Feild
        private SpriteFont font;
        private string text;
        private Rectangle collider;
        private bool canClick;

        //Color
        private Color color;

        /// <summary>
        /// color of the button
        /// </summary>
        public Color BackColor
        {
            get { return color; }
            set { color = value; }
        }
        /// <summary>
        /// The text stored inside of the button
        /// </summary>
        public string Text
        {
            get { return text; }
            set { text = value; }
        }
        /// <summary>
        /// The X postion of the button
        /// </summary>
        public int X
        {
            get { return collider.X; }
            set { collider.X = value; }
        }
        /// <summary>
        /// The Y position of the button
        /// </summary>
        public int Y
        {
            get { return collider.Y; }
            set { collider.Y = value; }
        }
        /// <summary>
        /// The Width of the button
        /// </summary>
        public int Width
        {
            get { return collider.Width; }
            set { collider.Width = value; }
        }
        /// <summary>
        /// The Height of the button
        /// </summary>
        public int Height
        {
            get { return collider.Height; }
            set { collider.Height = value; }
        }

        /// <summary>
        /// The current Texture2D for The button
        /// </summary>
        public Texture2D Texture
        {
            get { return Sprite; }
            set { Sprite = value; }
        }
        /// <summary>
        /// Writes if the button can be clicked or not.
        /// </summary>
        public bool CanClick
        {
            get { return canClick; }
            set { canClick = value; }
        }
        /// <summary>
        /// gets the rectangle of the button
        /// </summary>
        public Rectangle Collider
        {
            get { return collider; }
        }

        /// <summary>
        /// Constructr for a button that holds text
        /// </summary>
        /// <param name="font">Choses font sprite</param>
        /// <param name="text">Text that is inside the button</param>
        /// <param name="collider">The size of the button</param>
        /// <param name="texture">background of the button</param>
        public Button(SpriteFont font, string text, Rectangle collider, Texture2D texture) :
            base(new Vector2(collider.X, collider.Y), texture)
        {
            this.font = font;
            this.text = text;
            this.collider = collider;
            this.CanClick = true;
            color = Color.White;
        }
        /// <summary>
        /// Constructor for a button without text
        /// </summary>
        /// <param name="collider"></param>
        /// <param name="texture"></param>
        /// <param name="content"></param>
        public Button(Rectangle collider, Texture2D texture) : base(new Vector2(collider.X,collider.Y), texture) 
        {
            font = null;
            text = null;
            this.collider = collider;
            this.CanClick = true;
            color = Color.White;
        }

    }
}
