using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework.Content;
using System.ComponentModel;
using Microsoft.Xna.Framework.Input;
using System.IO;
using System.Net;
//Cameron Murphy
//3/23/2026
//The level designer 
namespace FinalGame
{
    
    internal class LevelDesigner
    {
        //Feilds
        //list of all the tiles
        private Button[,] editor;
        private Button[,] backGround;
        //decides if the designer is on the editor or background
        private bool editorLayer;
        private int saveCheck;
        //list of all the tiles within the windows bounds
        private List<Button> visableEditor;

        private int pallet;
        private int palletMin;
        private int palletMax;


        //Toolbar located at the bottom of the screen
        private Rectangle toolbarRectangle;
        private Button[] toolbarButtons;
        private Texture2D toolbarTexture;
        private Color toolbarColor;
        private Texture2D blankTile;
        private Texture2D currentTexture;
        private Color currentColor;

        //The same content manager as the one in Game1
        //Need to load textures
        private ContentManager content;

        

        //file to save too
        private string fileName;

        private MouseState previousMS;
        /// <summary>
        /// Constructs and sets up the level editor
        /// </summary>
        /// <param name="content">The same Content Manager as Game 1</param>
        /// <param name="width">The pixel width of the window</param>
        /// <param name="height">The pixel height of the window</param>
        public LevelDesigner(ContentManager content,int width, int height)
        {
            //setup feilds
            toolbarRectangle = new Rectangle(0,height-188,width,188);
            toolbarColor = Color.White;
            editor = new Button[40, 25];
            backGround = new Button[40, 25];
            editorLayer = true;
            saveCheck = 0;
            fileName = "../../../Content/Levels/Room9,1.level";
            this.content = content;
            
            pallet = 0;
            palletMax = 3;
            palletMin = 0;
            //Create lists
            toolbarButtons = new Button[39];

            //Helper Meathods
            LoadTextures();
            EmptyGrid();
        }

        /// <summary>
        /// Runs every frame
        /// Organises the lists of tiles
        /// Checks for mouse intput and draws or erases accordingly
        /// </summary>
        public void Update()
        {

            //Drawing 
            MouseState ms = Mouse.GetState();
            if (ms.LeftButton == ButtonState.Pressed)
            {
                //check if mouse is on in the window    
                if ((ms.X < 0 || ms.X > 1915) || (ms.Y < 0 || ms.Y > 1080 + 24))
                {

                }
                //check if mouse is in the toolbar
                else if (ms.Y > 1080 + 24 - 188)
                {

                    Button button = GetClickedButton(toolbarButtons, ms);
                    Color color = button.BackColor;
                    //if the left arrow is clicked
                    if (button == toolbarButtons[35] && SingleMouseClick(ms))
                    {
                        if (!(pallet <= palletMin))
                        {
                            pallet--;
                        }
                        ChangePallet(pallet);
                    }
                    //if the right arrow is clicked
                    else if (button == toolbarButtons[36] && SingleMouseClick(ms))
                    {
                        if (!(pallet >= palletMax))
                        {
                            pallet++;
                        }
                        ChangePallet(pallet);
                    }
                    //if the save button is clicked
                    else if (button == toolbarButtons[37])
                    {
                        KeyboardState kb = Keyboard.GetState();
                        if (kb.IsKeyDown(Keys.Space))
                        {
                            SaveMap();
                            saveCheck = 1;
                        }else
                            saveCheck = -1;

                    }
                    //if the load button is clicked
                    else if (button == toolbarButtons[38])
                    {
                        KeyboardState kb = Keyboard.GetState();
                        if (kb.IsKeyDown(Keys.Space))
                        {
                            LoadLevel();
                            saveCheck = 1;
                        } else
                            saveCheck = -1;

                    }
                    else if ((pallet == 2 && button == toolbarButtons[14]) && SingleMouseClick(ms))
                    {
                        if (editorLayer)
                        {
                            editorLayer = false;
                            toolbarColor = Color.Purple;
                        }
                        else
                        { 
                           editorLayer = true;
                           toolbarColor = Color.White;
                        }
                    }
                    //if any of the textures are clicked
                    else if (button != null)
                    {
                        currentTexture = button.Texture;
                        currentColor = color;
                    }
                }
                //The mouse is in the level editor 
                else
                {
                    if (editorLayer)
                    {
                        Button b = GetClickedButton(editor, ms);
                        b.Texture = currentTexture;
                        b.BackColor = currentColor;
                    }
                    else
                    {
                        Button b = GetClickedButton(backGround, ms);
                        b.Texture = currentTexture;
                        b.BackColor = currentColor;
                    }

                }
            }

            //erasing 
            if (ms.RightButton == ButtonState.Pressed)
            {
                //check if mouse is on in the editor   
                if ((ms.X < 0 || ms.X > 1915) || (ms.Y < 0 || ms.Y > 1080 + 24 - 193))
                {

                }
                //The mouse is in the level editor 
                //I'll fix this later don't look to hard at it
                else
                {
                    if (editorLayer)
                        GetClickedButton(editor, ms).Texture = blankTile;
                    else
                        GetClickedButton(backGround, ms).Texture = blankTile;
                }

            }
            previousMS = ms;

            

        }

        //Draws every frame
        public void Draw(SpriteBatch sb)
        {
            //draws the background first
            foreach (Button tile in backGround)
            {
                sb.Draw(tile.Texture, new Rectangle(tile.X, tile.Y, (int)(tile.Width), (int)(tile.Height)), Color.LightGray);



            }

            //draws the tiles first
            foreach (Button tile in editor)
            {
                sb.Draw(tile.Texture, new Rectangle(tile.X, tile.Y, (int)(tile.Width), (int)(tile.Height)), tile.BackColor);


            }

            //draw the toolbar background
            sb.Draw(toolbarTexture, toolbarRectangle, toolbarColor );
            //draw the toolbar buttons
            for (int i = 1; i <= 38;  i++)
            {
                sb.Draw(toolbarButtons[i].Texture, toolbarButtons[i].Collider, toolbarButtons[i].BackColor);
            }
            
            switch (saveCheck)
            {
                case -1:
                    sb.Draw(toolbarTexture, new Rectangle(0,0, 1000,1000), Color.Red);
                    saveCheck = 0;  
                    break;
                case 0:
                    break;
                case 1:
                    sb.Draw(toolbarTexture, new Rectangle(0, 0, 1000, 1000), Color.Green);
                    saveCheck = 0;
                    break;

            }
            
        }

      
        /// <summary>
        /// writes or overwrites a file 
        /// </summary>
        private void SaveMap()
        {
            StreamWriter sw = new StreamWriter(fileName);

            foreach(Button tile in editor)
            {
                sw.WriteLine(tile.Texture.Name);
            }
            foreach (Button tile in backGround)
            {
                sw.WriteLine(tile.Texture.Name);
            }

            sw.Close();
        }


        private void LoadLevel() 
        {
            StreamReader sr = new StreamReader(fileName);
            GameObject[,] level = new GameObject[40, 25];
            


            for (int i = 0; i < 40; i++)
            {
                for (int j = 0; j < 25; j++)
                {

                    string currentTile = sr.ReadLine();
                    editor[i, j] = new Button(new Rectangle(i * 48, j * 48, 48, 48), content.Load<Texture2D>(currentTile));
                }
            }
            string nextline = sr.ReadLine();
            if (nextline== null|| nextline == "")
            {
                sr.Close();
            }
            else
            {
                for (int i = 0; i < 40; i++)
                {
                    for (int j = 0; j < 25; j++)
                    {
                        if (i == 0 && j == 0)
                        {
                            backGround[i, j] = new Button(new Rectangle(i * 48, j * 48, 48, 48), content.Load<Texture2D>(nextline));
                        }
                        else
                        {
                            string currentTile = sr.ReadLine();
                            backGround[i, j] = new Button(new Rectangle(i * 48, j * 48, 48, 48), content.Load<Texture2D>(currentTile));
                        }
                    }
                }
            }
            sr.Close();

        }

        /// <summary>
        /// Load all the textures
        /// tiles, buttons, puts them in a list
        /// </summary>
        private void LoadTextures()
        {
            toolbarTexture = content.Load<Texture2D>("PlaceHolderTiles/grayPlaceHolder");
            blankTile = content.Load<Texture2D>("Tiles/32x32Outline");
            currentTexture = content.Load<Texture2D>("Tiles/32x32Outline");
            for (int i = 1; i <= 34; i++)
            {
                string fileName = "Tiles/Tile_";
                if (i < 10)
                    fileName = ("Tiles/Tile_0" + i.ToString());
                else
                    fileName = fileName + i.ToString();
                if (i <= 17)
                toolbarButtons[i] = new Button(new Rectangle(((i - 1) * 64 + i * 30 + 188), (1080+24 - 168), 64, 64), content.Load<Texture2D>(fileName));
                else
                    toolbarButtons[i] = new Button(new Rectangle(((i-18) * 64 + (i-17) * 30 + 188), (1080+24 - 84), 64, 64), content.Load<Texture2D>(fileName));
            }
            toolbarButtons[35] = new Button(new Rectangle(126, (1080 + 24 - 168), 64, 128), content.Load<Texture2D>("UiElements/Icon_14"));
            toolbarButtons[36] = new Button(new Rectangle(1920 + 24 -96, (1080+24 - 168), 64, 128), content.Load<Texture2D>("UiElements/Icon_12"));
            toolbarButtons[37] = new Button(new Rectangle(30, (1080 + 24 - 168), 64, 64), content.Load<Texture2D>("UiElements/Icon_08"));
            toolbarButtons[38] = new Button(new Rectangle(30, (1080 + 24 - 84), 64, 64), content.Load<Texture2D>("UiElements/Icon_05"));


        }

        /// <summary>
        /// sets up the editor grid
        /// fills the editor grid with black tiles
        /// </summary>
        private void EmptyGrid()
        {
            for (int i = 0; i < 40; i++)
            {
                for (int j = 0; j < 25; j++)
                {

                    editor[i, j] = new Button(new Rectangle(i * 48, j * 48, 48, 48), blankTile);
                    backGround[i, j] = new Button(new Rectangle(i * 48, j * 48, 48, 48), content.Load<Texture2D>("Tiles/Tile_55"));
                }

            }


        }

        /// <summary>
        /// cuts up the editor array into a smaller list of only visible tiles and then dividing that into four quadrents
        /// </summary>
        private void GetTileList()
        {
     
        }

        private bool SingleMouseClick(MouseState ms)
       {
            if (ms.LeftButton == previousMS.LeftButton)
            {
                return false;
            }
            return true;
       }
        

        /// <summary>
        /// Gets the buttons from the toolbar editor
        /// </summary>
        /// <param name="toolbarButtons">all the buttons on the tool bar</param>
        /// <param name="ms"></param>
        /// <returns>The button the mouse is on top of</returns>
        private Button GetClickedButton(Button[,] toolbarButtons, MouseState ms)
        {
            for (int i = 0; i < 40; i++)
            {
                for (int j = 0; j < 25; j++)
                {
                    if (toolbarButtons[i,j].Collider.Contains(ms.Position))
                    {
                        return toolbarButtons[i,j];
                    }
                }
            }
            return null;

        }

        /// <summary>
        /// Gets the buttons from the toolbar editor
        /// </summary>
        /// <param name="toolbarButtons">all the buttons on the tool bar</param>
        /// <param name="ms"></param>
        /// <returns>The button the mouse is on top of</returns>
        private Button GetClickedButton(Button[] toolbarButtons, MouseState ms)
        {

            for (int i = 1; i <= 38; i++)
            {
                if (toolbarButtons[i].Collider.Contains(ms.Position))
                {
                    return toolbarButtons[i];
                }
            }
            return null;

        }

        /// <summary>
        /// snaps a value to the the nearsest muiltiple of the snap
        /// </summary>
        /// <param name="value">input value</param>
        /// <param name="snap">the muiltiples of for wich to "snap" the value to</param>
        /// <returns>the snap muiltiple nearest to value</returns>
        private int SnappingValue(int value, int snap)
        {
            int snapValue = value % snap;
            if (snapValue > snap / 2)
                return snap - snapValue;
            return (snapValue * -1);
            
        }

        /// <summary>
        /// switches the textures of the toolbar buttons
        /// </summary>
        /// <param name="pallet">the pallet number</param>
        private void ChangePallet(int pallet)
        {
           

            switch (pallet) 
            {
             
                case 0:

                    for (int i = 1; i <= 34; i++)
                    {
                        string fileName = "Tiles/Tile_";
                        if (i < 10)
                            fileName = ("Tiles/Tile_0" + i.ToString());
                        else
                            fileName = fileName + i.ToString();

                        toolbarButtons[i].Texture = content.Load<Texture2D>(fileName);
                        toolbarButtons[i].BackColor = Color.White;
                    }
                    break;
                case 1:

                    for (int i = 1; i <= 30; i++)
                    {
                        string fileName = "Tiles/Tile_";
                        fileName = fileName + (i + 34).ToString();
                        toolbarButtons[i].Texture = content.Load<Texture2D>(fileName);
                        toolbarButtons[i].BackColor = Color.White;
                    }
                    for (int i = 1; i <= 4; i++)
                    {
                        toolbarButtons[30 + i].Texture = content.Load<Texture2D>("UiElements/Icon_1" + (i + 1));
                        toolbarButtons[30 + i].BackColor = Color.White;
                    }
                    break;
                case 2:

                    toolbarButtons[1].Texture = content.Load<Texture2D>("UiElements/Icon_11");
                    toolbarButtons[2].Texture = content.Load<Texture2D>("UiElements/Icon_20");
                    toolbarButtons[3].Texture = content.Load<Texture2D>("UiElements/Icon_18");
                    toolbarButtons[2].BackColor = Color.Red;
                    toolbarButtons[3].BackColor = Color.Red;
                    toolbarButtons[14].Texture = content.Load<Texture2D>("UiElements/Icon_36");
                    break;




            }


        }
        

    }
}
