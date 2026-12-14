using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

//Cameron Murphy
//3/6/2026
//A singularity class for managing levels
namespace FinalGame
{
    internal class Level
    {
        // Singularity Feild
        private static Level instance = null;

        // Fields
        private float levelNum;
        private float currentLevelObjectives;
        private float time;
        private Texture2D background;
        private bool win;
        private bool minigame;

        //Greater Level
        private Vector2 mapPosition;
        private List<Door> doors;
        private String[,] map;
        //Levels folder
        private ContentManager content;
        // Map
        private GameObject[,] currentLevel;
        private GameObject[,] backGround;
        //Objectives
        private List<Objective> objectives;
        private Texture2D objSprite;

        private int totalObjectives = 0;

        private List<Enemy> enemies;
        
        private bool[,] bombDetonated;

        /// <summary>
        /// Instance Property of the static level class
        /// </summary>
        public static Level Instance
        {
            get
            {
                //Sets the static feild to a new instance of the Level class
                //if none currently exist
                if (instance == null) 
                {
                    instance = new Level();
                }
                //once one instance is initialized it can be used in any class
                //by calling "Level.Instance"
                return instance;
            }
        }

        //Properties
        /// <summary>
        /// Allows for getting and
        /// setting of the Time field
        /// </summary>
        public float Time
        {
            get { return time; }
            set { time = value; }
        }
        public List<Door> Doors
        {
            get { return doors; }
        }
        
        /// <summary>
        /// List of all the enemies in the currnt room
        /// </summary>
        public List<Enemy> Enemies { get { return enemies; } }


        /// <summary>
        /// Returns currentLevel
        /// </summary>
        public GameObject[,] CurrentLevel
        {
            get { return currentLevel; }
        }

        /// <summary>
        /// Returns objectives
        /// </summary>
        public List<Objective> Objectives
        {
            get { return objectives; }
        }

        /// <summary>
        /// An int that stores the amout of objectives obtained by the player
        /// </summary>
        public int TotalObjectives
        {
            get { return totalObjectives; }

            set
            {
                totalObjectives = value;
                bombDetonated[(int)mapPosition.X, (int)mapPosition.Y] = true;

            }
        }


        /// <summary>
        /// Returns and/or modifies win
        /// </summary>
        public bool Win
        {
            get { return win; }
            set { win = value; }
        }

        /// <summary>
        /// Returns and/or modifies minigame
        /// </summary>
        public bool Minigame
        {
            get { return minigame; }
            set { minigame = value; }
        }
        public Level() { }


        /// <summary>
        /// Initalizes the singleton instance of the 
        /// </summary>
        /// <param name="content"></param>
        public void Initalize(ContentManager content, Texture2D objSprite)
        {
            this.content = content;
            map = new String[10, 10];
            doors = new List<Door>();
            mapPosition = new Vector2(9, 0);
            bombDetonated = new bool[10, 10];
            this.objSprite = objSprite;
            enemies = new List<Enemy>();
            backGround = new GameObject[40, 25];

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    map[i, j] = $"Content/Levels/Room{i},{j}";
                    bombDetonated[i, j] = false;
                }

            }
            
            
        }
        /// <summary>
        /// Reads a level file and translates it into 
        /// an array of game objects
        /// </summary>
        /// <param name="fileName">The name of the file to load</param>
        /// <returns></returns>
        public void LoadLevel(string fileName)
        {
            win = false;
            StreamReader sr = new StreamReader("../../../" + fileName);
            GameObject[,] level = new GameObject[40,25];
            objectives = new List<Objective>();
            
            
            for (int i = 0; i < 40; i++)
            {
                for (int j = 0; j < 25; j++)
                {
                   
                    string currentTile = sr.ReadLine();
                    if (currentTile == "Tiles/32x32Outline")
                    {

                    }
                    else if (currentTile.Substring(0, 2) == "Ui")
                    {
                        if (currentTile == "UiElements/Icon_11")
                        {
                            if (!bombDetonated[(int)mapPosition.X, (int)mapPosition.Y])
                                objectives.Add(new Objective(new Vector2(i * 48, j * 48), content.Load<Texture2D>("26"), content.Load<SpriteFont>("Verdana"), content));
                        }
                        else if(currentTile == "UiElements/Icon_20")
                        {
                            enemies.Add(new Enemy(new Vector2(i * 48, j * 48 + 9), content.Load<Texture2D>("Cyborg_run"), content.Load<Texture2D>("Cyborg_attack1")));
                        } else if (currentTile == "UiElements/Icon_18")
                        {
                            enemies[enemies.Count - 1].EndPosition = new Vector2(i * 48, j * 48+9);
                        }
                        else if (!CreateDoor(i, j, currentTile))
                        {
                            
                        }
                            
                    }
                    else if (currentTile.Substring(0, 2) == "26")
                    {
                        
                    }
                    else
                    {

                        Wall wall = new Wall(new Rectangle(i * 48, j * 48, 48, 48), new Vector2(i * 48, j * 48), content.Load<Texture2D>(currentTile));
                        level[i, j] = wall;
                    }
                    
                }
            }
            string nextline = sr.ReadLine();
            if (nextline == null || nextline == "")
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
                            backGround[i, j] = new GameObject(new Vector2(i * 48, j * 48), content.Load<Texture2D>(nextline));
                        }
                        else
                        {
                            string currentTile = sr.ReadLine();
                            if (currentTile == "Tiles/32x32Outline")
                            {

                            }
                            else
                            {
                                backGround[i, j] = new GameObject(new Vector2(i * 48, j * 48), content.Load<Texture2D>(currentTile));
                            }
                        }
                    }
                }
            }
            sr.Close();

            currentLevel = level;
            sr.Close();
        }

        private bool CreateDoor(int i, int j,string currentTile)
        {
            //Right
            if (currentTile == "UiElements/Icon_12")
            {
                doors.Add(new Door(new Vector2(i * 48, j * 48), content.Load<Texture2D>(currentTile), $"Content/Levels/Room{(int)mapPosition.X},{(int)mapPosition.Y + 1}.level", new Vector2(3 * 40, 0)));
                return true;
            }
            //Up
            else if (currentTile == "UiElements/Icon_13")
            {
                doors.Add(new Door(new Vector2(i * 48, j * 48), content.Load<Texture2D>(currentTile), $"Content/Levels/Room{(int)mapPosition.X - 1},{(int)mapPosition.Y}.level", new Vector2(0, 48 * 20 - 11 * 40)));
                return true;
            }
            //Left
            else if (currentTile == "UiElements/Icon_14")
            {
                doors.Add(new Door(new Vector2(i * 48, j * 48), content.Load<Texture2D>(currentTile), $"Content/Levels/Room{(int)mapPosition.X},{((int)mapPosition.Y - 1)}.level", new Vector2(40 * 48 - 4 * 48, 0)));
                return true;
            }
            //Down
            else if (currentTile == "UiElements/Icon_15")
            {
                doors.Add(new Door(new Vector2(i * 48, j * 48), content.Load<Texture2D>(currentTile), $"Content/Levels/Room{((int)mapPosition.X + 1)},{(int)mapPosition.Y}.level", new Vector2(0, 3 * 48)));
                return true;
            }

            return false;
        }
        private void Reset()
        {
            for (int i = 0; i < doors.Count; i++) 
            {
                doors.RemoveAt(0);
                i--;
            }
            for (int i = 0; i < objectives.Count; i++)
            {
                objectives.RemoveAt(0);
                i--;
            }
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies.RemoveAt(0);
                i--;
            }


        }

        public void ArmBombs()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    bombDetonated[i, j] = false;
                }

            }
        }

        /// <summary>
        /// Finds all tiles that are floors by comparing positions
        /// </summary>
        /// <returns></returns>
        public List<Wall> FindFloors()
        {
            List<Wall> floors = new List<Wall>();
            foreach (GameObject floor in currentLevel)
            {
                if (floor != null && floor is Wall)
                {
                    bool isFloor = true;
                    foreach (GameObject obj in currentLevel)
                    {
                        if (obj != null && obj is Wall)
                        {
                            if (floor.Position.Y == 0 || (obj.Position.X == floor.Position.X && obj.Position.Y < floor.Position.Y && obj.Position.Y > floor.Position.Y - 50))
                            {
                                isFloor = false;
                                break;
                            }
                        }
                    }
                    if (isFloor) floors.Add((Wall)floor);
                }
            }
            return floors;
        }
      
        

        /// <summary>
        /// Creates objectives, making sure they are only on floor tiles
        /// </summary>
        /// <param name="floors"></param>
        /// <param name="sprite"></param>
        public void CreateObjectives(Texture2D sprite, SpriteFont font, ContentManager content)
        {
            List<Wall> floors = FindFloors();
            Random rng = new Random();
            for (int i = 0; i < 4; i++)
            {
                int indx = rng.Next(0, floors.Count - 1);
                Objective obj = new Objective(new Vector2(floors[indx].Position.X, floors[indx].Position.Y - 48), sprite, font, content);
                objectives.Add(obj);
            }
        }


        /// <summary>
        /// turns numbers into an Argb value
        /// </summary>
        /// <param name="argb"></param>
        /// <returns></returns>
        private Color FromArgb(string argb)
        {
            string[] values = argb.Split(',');
            Color c = new Color(int.Parse(values[0]), int.Parse(values[1]), int.Parse(values[2]), int.Parse(values[3]));

            return c;
        }

        /// <summary>
        /// Override for Draw
        /// </summary>
        /// <param name="sp">A spritebatch</param>
        public void Draw(SpriteBatch sp)
        {
            foreach (GameObject gb in backGround)
            {
                if (gb != null)
                {
                    sp.Draw(gb.Sprite, new Rectangle((int)gb.Position.X, (int)gb.Position.Y, 48, 48), Color.White);
                }
            }
            //Draws walls shifts them to match collider
            foreach (Wall tile in currentLevel)
            {
                if (tile != null)
                {
                    sp.Draw(tile.Sprite, new Rectangle(tile.Collider.X ,tile.Collider.Y, 48, 48), Color.White);
                }
            }

            foreach (Objective obj in objectives)
            {
                obj.Draw(sp);
            }

            foreach(Door door in doors)
            {
                sp.Draw(door.Sprite, new Rectangle(door.Collider.X, door.Collider.Y, 48, 48), Color.White);
            }

            foreach (Enemy enemy in enemies)
            {
                if (enemy != null)
                {
                   // enemy.Draw(sp);
                }
            }
            
        }

        public void UpdatePosition(string newRoom)
        {
            newRoom = newRoom.Substring(newRoom.Length-9,3);
            int x = int.Parse(newRoom.Substring(0, 1));
            int y = int.Parse(newRoom.Substring(2, 1));
            mapPosition = new Vector2(x,y );
            Reset();
        }

    }
}
