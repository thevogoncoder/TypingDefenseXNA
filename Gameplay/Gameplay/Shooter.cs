using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace TypingDefense
{
    public partial class Shooter : GameplayObject
    {
        #region Static Graphics Data

        private static SpriteFont spriteFont;

        #endregion

        #region Graphics Data

        private Vector2 direction;
        public Vector2 Direction
        {
            get { return direction; }
            set { direction = value; }
        }

        #endregion

        #region Gameplay Data

        private String currentSubString = "";

        private Gamefield gamefield;
        public Gamefield Gamefield
        {
            get { return gamefield; }
            set { gamefield = value; }
        }

        private List<Word> activeWords;
        public List<Word> ActiveWords
        {
            get { return activeWords; }
            set { activeWords = value; }
        }

        private List<Word> pendingWords;
        public List<Word> PendingWords
        {
            get { return pendingWords; }
            set { pendingWords = value; }
        }

        #endregion

        #region Input Data

        private char currentKey;

        public char CurrentKey
        {
            get
            {
                return this.currentKey;
            }
            set
            {
                this.currentKey = value;
            }
        }

        private bool keyHit;

        public bool KeyHit
        {
            get
            {
                return this.keyHit;
            }
            set
            {
                this.keyHit = value;
            }
        }

        #endregion

        #region Initialization Methods

        public Shooter(Gamefield gamefield)
        {
            this.Gamefield = gamefield;
            this.Initialize();
        }


        /// <summary>
        /// Initialize a ship to its default gameplay states.
        /// </summary>
        public override void Initialize()
        {
            if (!this.Active)
            {
                this.Rectangle = this.Gamefield.Rectangle;
                this.Direction = this.Gamefield.Direction;

                this.PendingWords = new List<Word>();
                this.ActiveWords = new List<Word>();
                //this.ShotWords = new List<Word>();
            }
            base.Initialize();
        }

        #endregion

        #region Interaction Methods

        public void ResetCurrentSubstring()
        {
            this.currentSubString = String.Empty;
            this.KeyHit = true;
            this.currentKey = (char)0;
        }

        public bool AddWord(Word word)
        {
            if (this.Active)
            {
                //TODO experimental
                word.Position = FindSpwanPoint(word);
                word.Direction = this.Direction;
                this.PendingWords.Add(word);
                return true;
            }
            return false;
        }

        public bool KillWord(Word word, Reason reason)
        {
            if (this.Active)
            {
                // destroy the word, no matter what
                //word.Destroy();

                switch (reason)
                {
                    case Reason.Shot:
                        // reset the current substring so you have to begin typing again
                        this.currentSubString = String.Empty;
                        this.Gamefield.MotherShip.Fire(word);
                        //this.Gamefield.Player.Score += word.Damage;

                        break;
                    //case Reason.Crashed:
                    //    // damage the mothership!
                    //    this.Gamefield.MotherShip.Damage(word);
                    //    // the word crashed, so only reset the substring if no other word is marked
                    //    bool hit = false;

                    //    if (word.IsHit) // word crashed & word.currentPos > 0
                    //    {

                    //        foreach (Word other in this.ActiveWords) // check other words
                    //        {
                    //            if (other != word && other.Hit(this.currentSubString)) // exclude the word that crashed
                    //            {
                    //                hit = true; // another word is highlighted
                    //                break;
                    //            }
                    //        }

                    //        if (!hit) // if no other word is highlighted
                    //        {
                    //            this.currentSubString = String.Empty; // reset the substring
                    //        }
                    //    }

                    //    break;
                    //case Reason.PowerUp:
                    //    break;
                    default:
                        this.currentSubString = String.Empty;
                        throw new ApplicationException("ALARM! Thought-to-be unreachable code has been reached");
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Processes the current letter and kills the word if matched
        /// </summary>
        private void ProcessWords(char currentLetter)
        {
            // save what is typed (will be reset when a word is shot)
            currentSubString += currentLetter.ToString();

            bool found = false;
            bool destroyed = false;

            foreach (Word word in this.ActiveWords)
            {
                // check if the substring fits the word
                if (word.Hit(currentSubString))
                {
                    // there's a match
                    found = true;

                    // if the word is destroyed and nothing has been destroyed so far
                    if (word.IsDestroyed && !destroyed)
                    {
                        // kill the word
                        this.KillWord(word, Reason.Shot);
                        destroyed = true;
                    }
                }
            }

            // there was not a single match, so the user probably mistyped
            if (!found)
            {
                if (currentSubString.Length == 1)
                {
                    currentSubString = String.Empty;
                }
                else
                {
                    // rollback
                    currentSubString = currentSubString.Substring(0, currentSubString.Length - 1);
                }

                foreach (Word word in this.ActiveWords)
                {
                    // check if the substring fits the word
                    if (word.Hit(currentSubString))
                    {
                        found = true;
                    }
                }

                if (!found)
                {
                    currentSubString = String.Empty;
                }
            }
        }

        private Vector2 FindSpwanPoint(Word word)
        {
            // TODO Experimental
            return new Vector2(this.Rectangle.Right - word.Dimension.X, RandomMath.RandomBetween(this.Rectangle.Top, this.Rectangle.Bottom - word.Dimension.Y));
        }

        #endregion

        #region Updating Methods

        /// <summary>
        /// Update the ship.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public override void Update(float elapsedTime)
        {
            // Remove all destroyed words from the list of active words.
            int hitWords = 0;
            this.ActiveWords.RemoveAll(delegate(Word word)
            {
                if (word.Active)
                {
                    if (word.IsHit)
                        hitWords++;
                    return false;
                }
                else
                {
                    if (word.IsHit)
                        hitWords--;
                    return true;
                }
            });

            // if all of the hit words have been removed, reset the current substring
            if (hitWords < 0)
            {
                this.currentSubString = String.Empty;
            }

            if (this.Active)
            {
                // in case the player has hit a key, we process our words using the specific key.
                if (this.KeyHit)
                {
                    this.ProcessWords(this.CurrentKey);
                }

                foreach (Word word in this.ActiveWords)
                {
                    //if (word.Position.X <= this.Gamefield.Rectangle.Left)
                    //{
                    //    KillWord(word, Reason.Crashed);
                    //}

                    word.Update(elapsedTime);
                }

                // Add all pending words to the list of active words, so that they are drawn in the next call of draw().
                this.ActiveWords.AddRange(this.PendingWords);
                foreach (Word word in this.PendingWords)
                {
                    word.Initialize();
                }

                // Clear the list of pending words, since they all have been added to the active words list.
                this.PendingWords.Clear();
            }
            else // Shooter not active, so kill all words
            {
                // kill all words that are on the field
                foreach (Word word in this.ActiveWords)
                {
                    this.KillWord(word, Reason.Unknown);
                }
            }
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
                if ((spriteBatch != null))
                {
                    // Current Substring
                    spriteBatch.DrawString(spriteFont, this.currentSubString,
                        new Vector2(this.Gamefield.Player.Position.X - spriteFont.MeasureString(this.currentSubString).Length() / 2,
                                    this.Gamefield.Player.Position.Y - spriteBatch.GraphicsDevice.Viewport.Height / 2), Color.OrangeRed);

                    foreach (Word word in this.ActiveWords)
                    {
                        word.Draw(elapsedTime, spriteBatch);
                    }
                }
            }
        }


        #endregion

        #region Interactive Methods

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

        public Word GetRandomTarget()
        {
            // if there are no words we're done
            if (this.ActiveWords.Count == 0)
            {
                return null;
            }

            // try to find a random word that is neither locked nor hit
            Word word = null;
            int maxTries = 5;
            do {
                if (maxTries < 0)
                {
                    word = null;
                    break;
                }
                word = this.ActiveWords[(int)RandomMath.RandomBetween(0, this.ActiveWords.Count)];
                maxTries--;
            }while(/*word.IsDestroyed || */word.IsHit);

            return word;
        }

        #endregion

        #region Static Graphics methods

        public static void LoadContent(Microsoft.Xna.Framework.Content.ContentManager contentManager)
        {
            // safety-check the parameters
            if (contentManager == null)
            {
                throw new ArgumentNullException("contentManager");
            }

            spriteFont = contentManager.Load<SpriteFont>("Fonts/NetRumbleFont");

        }

        public static void UnloadContent(Microsoft.Xna.Framework.Content.ContentManager contentManager)
        {

            spriteFont = null;
        }

        #endregion
    }
}
