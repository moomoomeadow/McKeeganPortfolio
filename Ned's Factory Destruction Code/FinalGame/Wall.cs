using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalGame
{
    internal class Wall : GameObject
    {

        private Rectangle collider;

        public Wall(Rectangle collider, Vector2 position, Texture2D texture):
            base(position, texture)
        {
            this.collider = collider;
        }


        public Rectangle Collider
        {
            get { return collider; }
        }
    }
}
