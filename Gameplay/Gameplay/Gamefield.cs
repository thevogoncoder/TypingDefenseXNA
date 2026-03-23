using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System.IO;

namespace TypingDefense
{
    public class Gamefield : GameplayObject
    {
        #region Constants

        public readonly int StartLevel = 1;

        public readonly int WinningScore = 2000;
        public readonly int MaxLevel = 7;
        public readonly int[] Limits = { 0, 5, 20, 100, 300, 600, 1000 };

        public readonly String GameOverString = "GAME OVER\n YOU SUCK ";
        public readonly String WinningString = "YOU WIN";
        public readonly String ScoreString = "Score: ";
        public readonly String LevelString = "Level: ";
        public readonly String HealthString = "Health: ";

        public static readonly String HighscoreFile = "Highscores.xml";

        #endregion

        #region Static Graphics Data

        private bool gameEnded = false;
        private static SpriteFont spriteFont;

        private static Texture2D portalTexture;

        private static Texture2D diffusetexture;

        #endregion

        #region Graphics Data

        private Vector2 direction;
        public Vector2 Direction
        {
            get { return direction; }
            set { direction = value; }
        }

        #endregion

        #region Gameplay data

        private Player player;
        public Player Player
        {
            get { return player; }
            set { player = value; }
        }

        private MotherShip motherShip;
        public MotherShip MotherShip
        {
            get { return motherShip; }
            set { motherShip = value; }
        }

        private Shooter shooter;
        public Shooter Shooter
        {
            get { return shooter; }
            set { shooter = value; }
        }

        //private Rectangle dimensions;
        //public Rectangle Dimensions
        //{
        //    get { return dimensions; }
        //    set { dimensions = value; }
        //}

        private int level;
        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        private static Highscore highscore;
        public static Highscore Highscore
        {
            get { return highscore; }
        }

        #endregion

        #region Initializing Methods

        public Gamefield(Player player, Rectangle dimensions, Vector2 direction)
        {
            this.Player = player;
            this.Rectangle = dimensions;
            this.Direction = direction;
            Initialize();
        }

        public override void Initialize()
        {
            if (!this.Active)
            {
                //// clear the collision manager
                CollisionManager.Collection.Clear();

                this.Shooter = new Shooter(this);
                this.MotherShip = new MotherShip(this);
                this.Level = StartLevel;
            }
            base.Initialize();
        }

        #endregion

        #region Updating Methods


        /// <summary>
        /// Update the ship.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public override void Update(float elapsedTime)
        {
            if (this.Active)
            {
                // spawn some words (singleplayer)
                float rand = RandomMath.RandomBetween(0, 1);

                if (level < MaxLevel)
                {
                    if (rand < 0.005 || rand > 0.995) { // only 1% probability to spawn a word this update
                        this.Shooter.AddWord(WordGenerator.GenerateRandomWord(World.WorldPlayer, this.Level));
                    }
                }
                else
                {
                    if (rand < 0.0007 * level || rand > (1 - 0.0007 * level))
                    { // increase probability with level
                        this.Shooter.AddWord(WordGenerator.GenerateRandomWord(World.WorldPlayer, MaxLevel));
                    }
                }

                if (this.Level < this.MaxLevel)
                {
                    if(this.Player.Score >= this.Limits[this.Level]) {
                        this.Level += 1;
                    }
                }
                else
                {
                    if (this.Player.Score >= (this.Limits[MaxLevel-1] * (level-MaxLevel + 1.5)))
                    {
                        this.Level += 1;
                    }
                }

                //// check winning/losing conditions
                //if (this.Player.HasWon || this.Player.HasLost)
                //{
                //    this.Deactivate(false);
                //}

                // update the collision manager
                CollisionManager.Update(elapsedTime);

                this.MotherShip.Update(elapsedTime);
                this.Shooter.Update(elapsedTime);
            }
            base.Update(elapsedTime);
        }


        #endregion

        #region Drawing Methods


        /// <summary>
        /// Draw the ship.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        /// <param name="spriteBatch">The SpriteBatch object used to draw.</param>
        public override void Draw(float elapsedTime, SpriteBatch spriteBatch)
        {
            if (this.Active)
            {
                // Portal
                spriteBatch.Draw(portalTexture, new Rectangle(this.Rectangle.Right - 100, this.Rectangle.Y - 100, 200, this.Rectangle.Height + 200), Color.White);

                // let the shooter draw all the words
                this.Shooter.Draw(elapsedTime, spriteBatch);

                // draw the mothership
                this.MotherShip.Draw(elapsedTime, spriteBatch);

                // visualize the gamefield for debugging
                //spriteBatch.Draw(new Texture2D(spriteBatch.GraphicsDevice, 100, 100, 0, TextureUsage.Linear, SurfaceFormat.Single), this.Rectangle, Color.Red);
            }

            if (!this.Active && this.Player.HasLost) // Game over
            {
                // Portal
                spriteBatch.Draw(portalTexture, new Rectangle(this.Rectangle.Right - 100, this.Rectangle.Y - 100, 200, this.Rectangle.Height + 200), Color.White);

                // draw the diffuse effect
                spriteBatch.Draw(diffusetexture, this.Player.View, Color.White);

                // draw the game over message
                spriteBatch.DrawString(spriteFont, this.GameOverString,
                    new Vector2(this.Player.Position.X - spriteFont.MeasureString(this.GameOverString).Length() * 1.5f / 2,
                                this.Player.Position.Y - spriteFont.MeasureString(this.GameOverString).Y * 5), Color.Red, 0f, Vector2.One, 1.5f, SpriteEffects.None, 0f);
                if (!gameEnded)
                {
                    gameEnded = true;
                    highscore.Add(new Score(this.Player.Name, this.Player.Score));
                }
                for (int i = 0; i < highscore.Scores.Count; i++)
                {
                    // draw the highscore
                    spriteBatch.DrawString(spriteFont, highscore.Scores[i].ToString(),
                        new Vector2(this.Player.Position.X - spriteFont.MeasureString(highscore.Scores[i].ToString()).Length() * 1.5f / 2,
                                    this.Player.Position.Y - spriteFont.MeasureString(highscore.Scores[i].ToString()).Y * (4 - i)), Color.Aqua, 0f, Vector2.One, 1.5f, SpriteEffects.None, 0f);

                    if (this.Player.Score == highscore.Scores[i].ScoreValue)
                    {
                        // draw the highscore
                        spriteBatch.DrawString(spriteFont, highscore.Scores[i].ToString(),
                            new Vector2(this.Player.Position.X - spriteFont.MeasureString(highscore.Scores[i].ToString()).Length() * 1.5f / 2,
                                        this.Player.Position.Y - spriteFont.MeasureString(highscore.Scores[i].ToString()).Y * (4 - i)), this.Player.PlayerColor, 0f, Vector2.One, 1.5f, SpriteEffects.None, 0f);
                    }
                }

            }
            else if (!this.Active && this.Player.HasWon) // Game Won
            {
                // Portal
                spriteBatch.Draw(portalTexture, new Rectangle(this.Rectangle.Right - 100, this.Rectangle.Y - 100, 200, this.Rectangle.Height + 200), Color.White);

                // draw the mothership
                this.MotherShip.Draw(elapsedTime, spriteBatch);

                // draw the diffuse effect
                spriteBatch.Draw(diffusetexture, this.Player.View, Color.White);

                //draw the winning message
                spriteBatch.DrawString(spriteFont, this.WinningString,
                    new Vector2(this.Player.Position.X - spriteFont.MeasureString(this.WinningString).Length() * 1.5f / 2,
                                this.Player.Position.Y), Color.GreenYellow, 0f, Vector2.One, 1.5f, SpriteEffects.None, 0f);
            }

            // Always draw the following
            // Score
            spriteBatch.DrawString(spriteFont, this.ScoreString + this.Player.Score,
                new Vector2(this.Player.Position.X - spriteFont.MeasureString(ScoreString).Length() / 2,
                            this.Player.Position.Y - spriteBatch.GraphicsDevice.Viewport.Height / 2 + spriteFont.MeasureString(ScoreString).Y * 2), this.Player.PlayerColor);
            // Level
            spriteBatch.DrawString(spriteFont, this.LevelString + this.Level,
                new Vector2(this.Player.Position.X - spriteFont.MeasureString(LevelString).Length() / 2,
                            this.Player.Position.Y - spriteBatch.GraphicsDevice.Viewport.Height / 2 + spriteFont.MeasureString(LevelString).Y * 3), this.Player.PlayerColor);

        }


        #endregion

        #region Interaction Methods

        /// <summary>
        /// Kills this object, in response to the given GameplayObject.
        /// </summary>
        /// <param name="source">The GameplayObject responsible for the kill.</param>
        /// <param name="cleanupOnly">
        /// If true, the object dies without any further effects.
        /// </param>
        public override void Deactivate(bool cleanupOnly)
        {
            base.Deactivate(cleanupOnly);
        }


        #endregion

        #region Static Graphics Methods


        /// <summary>
        /// Load all of the static graphics content for this class.
        /// </summary>
        /// <param name="contentManager">The content manager to load with.</param>
        public static void LoadContent(ContentManager contentManager)
        {
            // safety-check the parameters
            if (contentManager == null)
            {
                throw new ArgumentNullException("contentManager");
            }

            // load the font
            spriteFont = contentManager.Load<SpriteFont>("Fonts/NetRumbleFont");

            // load the portal texture
            portalTexture = contentManager.Load<Texture2D>("Textures/portal");

            // load the diffuse texture
            diffusetexture = contentManager.Load<Texture2D>("Textures/diffuse");

            // load highscores
            highscore = new Highscore(HighscoreFile);
        }

        /* private static void loadHighscore()
         {
             try
             {
                 FileStream fileio = new FileStream(HighscoreFile, FileMode.Open, FileAccess.Read);
                 BinaryReader reader = new BinaryReader(fileio);

                 int count = reader.ReadInt32();
                 highScore = new Score[count];

                 for (int i = 0; i < count; i++)
                 {
                     Score score = new Score(reader.ReadString(), reader.ReadSingle());
                     highScore[i] = score;
                 }
                 reader.Close();
             }
             catch (IOException)
             {
                 highScore = new Score[5];
                 highScore[0] = new Score("Fritz", 1337);
                 highScore[1] = new Score("Gigi", 1000);
                 highScore[2] = new Score("Adrian", 999);
                 highScore[3] = new Score("Hausi", 572);
                 highScore[4] = new Score("Holzi", -10000);
             }
         }

         private static void storeHighScore()
         {
             try
             {
                 FileStream fileio = new FileStream(HighscoreFile, FileMode.Create, FileAccess.Write);
                 BinaryWriter writer = new BinaryWriter(fileio);

                 int count = highScore.Length;
                 writer.Write(count);

                 for (int i = 0; i < count; i++)
                 {
                     writer.Write(highScore[i].PlayerName);
                     writer.Write(highScore[i].ScoreValue);
                 }

                 writer.Close();
             }
             catch (IOException)
             {
                 // Do nothing
             }
         }

         public static void sortHighscore()
         {
             Array.Sort<Score>(highScore);
         }
        
         public static void insertIntoHighScore(Score newScore)
         {
             sortHighscore();
             if (highScore[highScore.Length-1].ScoreValue < newScore.ScoreValue)
             {
                 highScore[highScore.Length-1] = newScore;
             }
             sortHighscore();
         }*/


        /// <summary>
        /// Unload all of the static graphics content for this class.
        /// </summary>
        public static void UnloadContent()
        {
            spriteFont = null;
            portalTexture = null;
        }


        #endregion
    }
}
