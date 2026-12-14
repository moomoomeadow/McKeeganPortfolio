using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalGame 
{
    internal class Door : GameObject
    {
        public Vector2 Entrence{ get; set;}

        public String Room { get; set; }

        public Rectangle Collider { get; set; }
        public Door(Vector2 pos, Texture2D texture, string nextRoom,Vector2 direction):base (pos,texture)
        {
            Collider = new Rectangle((int)pos.X, (int)pos.Y, 48, 48);
            Room = nextRoom;

            if ( direction.X == 0)
            {
                Entrence = new Vector2(Position.X,direction.Y);
            }
            if (direction.Y == 0) 
            {
                Entrence = new Vector2(direction.X, Position.Y);
            }    
            

        }
    }
}
