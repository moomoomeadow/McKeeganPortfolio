using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace FinalGame
{
    internal class Minigame
    {
        private Objective obj;
        private ContentManager content;
        private SpriteFont font;
        private Texture2D background;
        private Rectangle bgPos;
        private Texture2D wireImg;
        private List<Button> wires;
        private Random rng;
        private Color[] colors;
        private string[] colorNames;
        private int[] colorIndxs;
        private int target;

        public Minigame(Objective obj, ContentManager content, SpriteFont font, Rectangle bgPos)
        {
            this.obj = obj;
            this.content = content;
            this.font = font;
            background = this.content.Load<Texture2D>("mgbackground");
            this.bgPos = bgPos;
            wireImg = this.content.Load<Texture2D>("wire");
            wires = new List<Button>();
            for (int i = 0; i < 4; i++)
            {
                wires.Add(new Button(new Rectangle(bgPos.X - 50, bgPos.Y + 100 * (i + 1), 600, 75), wireImg));
            }
            rng = new Random();
            colors = [Color.White, Color.Red, Color.Yellow, Color.Blue, Color.Green, Color.Purple, Color.Black];
            colorNames = ["white", "red", "yellow", "blue", "green", "purple", "black"];
            colorIndxs = [-1, -1, -1, -1];
            PopulateColorIndxs();
            target = colorIndxs[rng.Next(4)];
        }

        /// <summary>
        /// Populates colordIndxs and makes sure there are no duplicate colors
        /// </summary>
        public void PopulateColorIndxs()
        {
            for (int i = 0; i < 4; i++)
            {
                int indx = rng.Next(colors.Length);
                while (colorIndxs.Contains(indx))
                {
                    indx = rng.Next(colors.Length);
                }
                colorIndxs[i] = indx;
            }
        }


        public void Play()
        {
            Button clicked = GetClickedButton();
            if (clicked != null)
            {

                if (colorIndxs[wires.IndexOf(clicked)] == target) obj.Completed = true;
            }
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            Play();
            spriteBatch.Draw(background, bgPos, Color.White);
            spriteBatch.DrawString(font, "Click the " + colorNames[target] + " wire", new Vector2(bgPos.X + 100, bgPos.Y + 25), Color.White);
            for (int i = 0; i < wires.Count; i++)
            {
                spriteBatch.Draw(wires[i].Texture, wires[i].Collider, colors[colorIndxs[i]]);
                if (wires[i] == GetClickedButton()) spriteBatch.Draw(wires[i].Texture, wires[i].Collider, Color.Gray);
            }
        }


        private Button GetClickedButton()
        {
            MouseState ms = Mouse.GetState();
            foreach (Button wire in wires)
            {
                if (wire.Collider.Contains(ms.Position) && ms.LeftButton == ButtonState.Pressed)
                {
                    return wire;
                }
            }
            return null;

        }
    }
}
