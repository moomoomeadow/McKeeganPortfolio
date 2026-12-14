using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Security;
using System.Reflection;

/// <summary>
/// Enum for the different game
/// states, used for the GameState methods
/// </summary>
enum GameState
{
    Title,
    Menu,
    Game,
    Win,
    Lose,
    LevelEditor
}

namespace FinalGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        //Basic fields for the game
        private GameState state;
        private static KeyboardState previousKB;
        private SpriteFont verdana20;
        private SpriteFont verdana25;
        Player p1;
        private Vector2 p1position;
        private float holdingTime;

        //Art for the other GameStates
        private Texture2D title;
        private Texture2D winText;
        private Texture2D loseText;
        private Texture2D trophy;
        private Texture2D fire;

        //Animation Fields
        private int widthOfOneFrame;
        private int heightOfOneFrame;
        private int currentFramePl;
        private int currentFrameEn;
        private float fps;
        private float secondsPerFrame;
        private float timeSinceLastAnimationFrame;
        private int totalFramesPl;
        private int totalFramesEn;

        //Different Texture2D for the player and enemy
        //Depending on movement types
        private Texture2D playerIdle;
        private Texture2D playerRun;
        private Texture2D playerJump;
        private Texture2D objImg;
      
        //Level fields
        private LevelDesigner levelDesigner;
        private bool runOnce;
        private Level level1;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferHeight = 48*20;
            _graphics.PreferredBackBufferWidth = 48*40;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            state = GameState.Title;
            Level.Instance.Initalize(Content, this.Content.Load<Texture2D>("26"));
            levelDesigner = new LevelDesigner(Content, 1920, 1080+24);
            runOnce = true;
            level1 = new Level();
            level1.Time = 0;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            //All the established texture2D loaded in
            verdana20 = this.Content.Load<SpriteFont>("Verdana");
            verdana25 = this.Content.Load<SpriteFont>("Verdana25");
            playerIdle = this.Content.Load<Texture2D>("Biker_idle");
            playerRun = this.Content.Load<Texture2D>("Biker_run");
            playerJump = this.Content.Load<Texture2D>("Biker_jump");
            objImg = this.Content.Load<Texture2D>("26");

            title = this.Content.Load<Texture2D>("title");
            trophy = this.Content.Load<Texture2D>("trophy");
            fire = this.Content.Load<Texture2D>("fire");
            loseText = this.Content.Load<Texture2D>("lose");
            winText = this.Content.Load<Texture2D>("win");

            //Loading information about the player
            p1position = new Vector2(150, 800);
            p1 = new Player(p1position, playerIdle);

            //Loading information about the level
            Level.Instance.LoadLevel("Content/Levels/Basic.level");
            Level.Instance.CreateObjectives(objImg, verdana20, Content);

            //Animation
            //The basic units used for every different sprite
            currentFramePl = 0;
            currentFrameEn = 0;
            widthOfOneFrame = 48;
            heightOfOneFrame = 64;
            timeSinceLastAnimationFrame = 0;
            fps = 5.0f;

            holdingTime = 0; 
        }

        protected override void Update(GameTime gameTime)
        {
            GameStateUpdate();

            //Animation 
            //Changing the total frames depending on
            //If running or if idle
            if (p1.PlayState == PlayerState.FaceLeft || p1.PlayState == PlayerState.FaceRight 
                || p1.PlayState == PlayerState.JumpLeft || p1.PlayState == PlayerState.JumpRight)
            {
                totalFramesPl = 4;
                secondsPerFrame = 1.0f / fps;
            }    
            else
            {
               totalFramesPl = 6;
               secondsPerFrame = 1.0f / fps;
            }
            totalFramesEn = 6;

            if(state == GameState.Game)
            {
                level1.Time += (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

            //Needed updates (player, enemy, animation, etc.)
            p1.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
            foreach(Enemy enemy in Level.Instance.Enemies)
            {
                enemy.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
                if (enemy.CheckPlayerCollision(p1))
                {
                    level1.Time += 0.05f;
                    enemy.Holding = true;
                    if (p1.Position.X > enemy.Position.X)
                    {
                        p1.Held(true);
                        p1.Position = new Vector2(enemy.Position.X + 20, p1.Position.Y);
                    }
                    else
                    {
                        p1.Held(false);
                        p1.Position = new Vector2(enemy.Position.X - 20, p1.Position.Y);
                    }
                    
                }
                if (!p1.Frozen)
                {
                    enemy.Holding = false;
                }
            }
                
            AnimationUpdates(gameTime);

            base.Update(gameTime);
            previousKB = Keyboard.GetState();
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.DarkGray);

            //Beginning draw
            _spriteBatch.Begin();
            GameStateDraw(_spriteBatch);

            //Ending draw
            _spriteBatch.End();
            base.Draw(gameTime);
        }

        /// <summary>
        /// The different game states
        /// Will add/remove some if needed
        /// </summary>
        public void GameStateUpdate()
        {
            KeyboardState kb = Keyboard.GetState();
            switch (state)
            {
                case GameState.Title:
                    if (kb.IsKeyDown(Keys.X) && IsSingleKeyPress(Keys.X))
                        state = GameState.Menu;
                    if (kb.IsKeyDown(Keys.M) && IsSingleKeyPress(Keys.M))
                        state = GameState.LevelEditor;
                    level1.Time = 0;
                    break;
                case GameState.Menu:
                    if (kb.IsKeyDown(Keys.Escape) && IsSingleKeyPress(Keys.Escape))
                        state = GameState.Title;
                    if (kb.IsKeyDown(Keys.X) && IsSingleKeyPress(Keys.X))
                    {
                        state = GameState.Game;
                        Level.Instance.UpdatePosition("Content/Levels/Room9,0.level");
                        Level.Instance.LoadLevel("Content/Levels/Room9,0.level");
                        Level.Instance.TotalObjectives = 0;
                        Level.Instance.ArmBombs();
                        p1.Reset(p1position);
                    }
                    level1.Time = 0;
                    break;
                case GameState.Game:
                    if (kb.IsKeyDown(Keys.Escape))
                        state = GameState.Menu;
                    if (Level.Instance.TotalObjectives > 2)
                        state = GameState.Win;
                    if (level1.Time > 60)
                        state = GameState.Lose;
                    break;
                case GameState.Win:
                    if (kb.IsKeyDown(Keys.X) && IsSingleKeyPress(Keys.X))
                        state = GameState.Menu;
                    if(kb.IsKeyDown(Keys.Z) && IsSingleKeyPress(Keys.Z))
                        state = GameState.Game;
                    level1.Time = 0;
                    break;
                case GameState.Lose:
                    if(kb.IsKeyDown(Keys.X) && IsSingleKeyPress(Keys.X))
                        state = GameState.Menu;
                    level1.Time = 0;
                    break;
                case GameState.LevelEditor:
                    if (runOnce)
                    {
                        //levelDesigner.EmptyGrid();
                        _graphics.PreferredBackBufferHeight = 1080 + 24;
                        _graphics.PreferredBackBufferWidth = 1920;
                        
                        _graphics.ApplyChanges();
                        
                        runOnce = false;
                    }
                    levelDesigner.Update();
                    level1.Time = 0;
                    break;
            }
        }

        /// <summary>
        /// Basic drawings for different states
        /// and tells you how to move between each for now
        /// Will add/remove if needed
        /// </summary>
        /// <param name="spr"></param>
        public void GameStateDraw(SpriteBatch spr)
        {
            switch (state)
            {
                case GameState.Title:
                    spr.Draw(title, new Rectangle(500, 50, 800, 500), Color.White);
                    spr.DrawString(verdana20, "Press 'X' to start", new Vector2(800, 700), Color.Black);
                    break;
                case GameState.Menu:
                    spr.Draw(title, new Vector2(650, 0), Color.White);
                    spr.DrawString(verdana20, "DIRECTIONS:", new Vector2(825, 200), Color.Black);
                    spr.DrawString(verdana20, "Use WASD/Arrow Keys for movement", new Vector2(675, 250), Color.Black);
                    spr.DrawString(verdana20, "Use 'SPACE' to jump", new Vector2(800, 310), Color.Black);
                    spr.DrawString(verdana20, "When encountering an enemy,", new Vector2(730, 370), Color.Black);
                    spr.DrawString(verdana20, "Mash 'SPACE' to get released", new Vector2(740, 410), Color.Black);
                    spr.DrawString(verdana20, "When getting to an objective,", new Vector2(725, 470), Color.Black);
                    spr.DrawString(verdana20, "Press 'X' to interact,", new Vector2(790, 510), Color.Black);
                    spr.DrawString(verdana20, "And CLICK the correct wire", new Vector2(740, 550), Color.Black);
                    spr.DrawString(verdana20, "Press 'X' to start", new Vector2(810, 700), Color.Black);
                    spr.DrawString(verdana20, "Press 'ESC' to return to Title", new Vector2(725, 750), Color.Black);
                    break;
                case GameState.Game:
                    GraphicsDevice.Clear(Color.DarkSlateGray);
                    Level.Instance.Draw(spr);
                    if (!p1.InMg)
                    {
                        if (p1.PlayState == PlayerState.FaceRight)
                            AnimationIdleDraw(SpriteEffects.None);
                        else if (p1.PlayState == PlayerState.WalkRight)
                            AnimationRunDraw(SpriteEffects.None);
                        else if (p1.PlayState == PlayerState.FaceLeft)
                            AnimationIdleDraw(SpriteEffects.FlipHorizontally);
                        else if (p1.PlayState == PlayerState.WalkLeft)
                            AnimationRunDraw(SpriteEffects.FlipHorizontally);
                        else if (p1.PlayState == PlayerState.JumpRight)
                            AnimationJumpDraw(SpriteEffects.None);
                        else if (p1.PlayState == PlayerState.JumpLeft)
                            AnimationJumpDraw(SpriteEffects.FlipHorizontally);
                    }
                    foreach (Enemy enemy in Level.Instance.Enemies)
                    {
                        if (enemy.Holding)
                        {
                            if (p1.Position.X < enemy.Position.X)
                            {
                                AnimationIdleDraw(SpriteEffects.None);
                                enemy.AnimationEnemyGrab(SpriteEffects.FlipHorizontally, _spriteBatch, currentFrameEn);
                            }
                            else enemy.AnimationEnemyGrab(SpriteEffects.None, _spriteBatch, currentFrameEn);
                        }
                        else
                        {
                            if (enemy.Velocity.X >= 0)
                            {
                                enemy.AnimationEnemy(SpriteEffects.None, _spriteBatch, currentFrameEn);
                            }
                            else
                            {
                                enemy.AnimationEnemy(SpriteEffects.FlipHorizontally, _spriteBatch, currentFrameEn);
                            }
                        }
                    }
                    spr.DrawString(verdana25, "Press 'ESC' to return to menu", new Vector2(15, 15), Color.White);
                    spr.DrawString(verdana25, "Time Left: " + ((60-level1.Time).ToString().Substring(0,2)), new Vector2(15, _graphics.PreferredBackBufferHeight -40), Color.White);
                    spr.DrawString(verdana25, "Objectives Found: " + Level.Instance.TotalObjectives + "/3", new Vector2(_graphics.PreferredBackBufferWidth - 400, _graphics.PreferredBackBufferHeight - 40), Color.White);
                    if (p1.Frozen) spr.DrawString(verdana20, "Mash SPACE to escape!", new Vector2(p1.Position.X - 150, p1.Position.Y - 30), Color.White);
                    break;
                case GameState.Win:
                    spr.Draw(fire, new Rectangle(550, 400, 600, 400), Color.White);
                    spr.Draw(winText, new Rectangle(250, 10, 800, 500), Color.White);
                    spr.Draw(trophy, new Vector2(650, 500), Color.White);
                    spr.DrawString(verdana20, "Press 'X' to return to menu", new Vector2(720, 900), Color.Black);
                    break;
                case GameState.Lose:
                    spr.Draw(loseText, new Rectangle(500, 10, 800, 500), Color.White);
                    spr.DrawString(verdana20, "Press 'X' to return to game", new Vector2(740, 800), Color.Black);
                    break;
                case GameState.LevelEditor:
                    GraphicsDevice.Clear(Color.CornflowerBlue);
                    levelDesigner.Draw(spr);
                    break;
            }
        }

        /// <summary>
        /// Doing the basic updates for Animation to make sure
        /// it changes sprites in the draw function
        /// </summary>
        /// <param name="gameTime"></param>
        public void AnimationUpdates(GameTime gameTime)
        {
            timeSinceLastAnimationFrame += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timeSinceLastAnimationFrame >= secondsPerFrame)
            {
                currentFramePl++;
                currentFrameEn++;
                timeSinceLastAnimationFrame -= secondsPerFrame;
            }

            if (currentFramePl >= totalFramesPl)
                currentFramePl = 1;
            if (currentFrameEn >= totalFramesEn)
                currentFrameEn = 1;
        }

        /// <summary>
        /// Draws the player either running
        /// to the left or to the right
        /// </summary>
        /// <param name="flip"></param>
        public void AnimationRunDraw(SpriteEffects flip)
        {
             _spriteBatch.Draw(playerRun, new Rectangle((int)p1.Position.X, (int)p1.Position.Y, 90, 90), new Rectangle(currentFramePl * 48, 12, 35, 36),
                                Color.White, 0, Vector2.Zero, flip, 0);
        }

        /// <summary>
        /// Draws the player either facing
        /// to the left or to the right
        /// </summary>
        /// <param name="flip"></param>
        public void AnimationIdleDraw(SpriteEffects flip)
        {
            _spriteBatch.Draw(playerIdle, new Rectangle((int)p1.Position.X, (int)p1.Position.Y, 90, 90), new Rectangle(widthOfOneFrame * currentFramePl, 12, 35, 36),
                            Color.White, 0, Vector2.Zero, flip, 0);
        }

        /// <summary>
        /// Draws rhe player either jumping
        /// to the left or the right
        /// </summary>
        /// <param name="flip"></param>
        public void AnimationJumpDraw(SpriteEffects flip)
        {
            _spriteBatch.Draw(playerJump, new Rectangle((int)p1.Position.X, (int)p1.Position.Y, 90, 90), new Rectangle(widthOfOneFrame * currentFramePl, 12, 35, 36),
                           Color.White, 0, Vector2.Zero, flip, 0);
        }

        /// <summary>
        /// Helper method that returns
        /// if the key was pressed only once
        /// </summary>
        /// <param name="key"></param>
        /// <returns> true if this state and last state are different, otherwise false </returns>
        public static bool IsSingleKeyPress(Keys key)
        {
            return Keyboard.GetState().IsKeyDown(key) && previousKB.IsKeyUp(key);
        }
    }
}
