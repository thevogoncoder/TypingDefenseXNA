#region File Description
//-----------------------------------------------------------------------------
// Ship.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Content;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// The ship, which is the primary playing-piece in the game.
    /// </summary>
    public class Word : CollidableGameplayObject
    {
        #region Constants

        protected static readonly Color shotColor = Color.OrangeRed;

        #endregion

        #region Static Graphics Data

        /// <summary>
        /// The particle-effect manager which recieves the effects from ships.
        /// </summary>
        public static ParticleEffectManager ParticleEffectManager;

        private static SpriteFont spriteFont;

        #endregion


        #region Gameplay Data

        private Player owner;
        public Player Owner
        {
            get { return owner; }
            set { owner = value; }
        }

        private String text = String.Empty;
        public String Text
        {
            get { return text; }
            set
            {
                if (value != null && spriteFont != null)
                    this.Dimension = spriteFont.MeasureString(value);
                text = value;
            }
        }

        private int currentPosition;
        public int CurrentPosition
        {
            get { return currentPosition; }
            set { currentPosition = value; }
        }

        public char CurrentChar { get { return this.text[currentPosition]; } }

        private int cost;
        public int Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        private float damage;
        public float Damage
        {
            get { return damage; }
            set { damage = value; }
        }

        public bool IsDestroyed
        {
            get
            {
                if (this.CurrentPosition >= this.Text.Length)
                {
                    return true;
                }

                return false;
            }
        }

        public bool IsHit
        {
            get
            {
                // hit != destroyed
                // destroyed != hit
                // a destroyed word can't be hit, so set this property to false if the word
                // has been destroyed
                return (/*this.IsDestroyed ? false : */this.CurrentPosition > 0);
            }
        }

        #endregion


        #region Input Data


        #endregion


        #region Graphics Data



        #endregion


        #region Initialization Methods

        ///// <summary>
        ///// Construct a new word.
        ///// </summary>
        //public Word(Player owner, String text)
        //    : base()
        //{
        //    this.Owner = owner;
        //    this.Text = text;
        //}

        /// <summary>
        /// Construct a new word.
        /// </summary>
        public Word(Player owner, AbstractWord word)
        {
            this.Owner = owner;
            this.Text = word.Text;
            this.Speed = word.Speed;
            this.Damage = word.Damage;
            this.Cost = word.Cost;
        }


        /// <summary>
        /// Initialize a ship to its default gameplay states.
        /// </summary>
        public override void Initialize()
        {
            if (!this.Active)
            {
                // play the player-spawn sound
                AudioManager.PlayCue("playerSpawn");

                // add the ship-spawn particle effect
                if (ParticleEffectManager != null)
                {
                    ParticleEffectManager.SpawnEffect(ParticleEffectType.ShipSpawn, this.Position + this.Dimension / new Vector2(1.33f, 2f));
                }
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
            //if (this.Active)
            //{
            //    if (!this.IsDestroyed)
            //    {
            //        this.Position += this.Direction * elapsedTime * this.Speed / 2;
            //        base.Update(elapsedTime);
            //    }
            //    else
            //    {
            //        this.Die();
            //    }
            //}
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
                if ((spriteBatch != null) && (spriteFont != null))
                {
                    //if (!this.IsDestroyed)
                    {
                        // draw the shot section of the word
                        spriteBatch.DrawString(spriteFont, this.Text.Substring(0, currentPosition), this.Position, shotColor);

                        // draw section of the word that was not shot
                        spriteBatch.DrawString(spriteFont, this.Text.Substring(currentPosition), new Vector2(this.Position.X + spriteFont.MeasureString(this.Text.Substring(0, currentPosition)).X, this.Position.Y), this.Owner.PlayerColor/*, 0f, Vector2.Zero, 1f, SpriteEffects.FlipVertically, 0f*/);
                    }
                    //else
                    //{
                    //    this.Die();
                    //}
                }
            }
        }


        #endregion


        #region Interaction Methods

        public bool Hit(char character)
        {
            if (this.Active && !this.IsDestroyed) // destroyed words can't be hit
            {
                if (this.CurrentChar == character)
                {
                    this.currentPosition++;
                    return true;
                }
                this.currentPosition = 0;
                return false;
            }
            return false;
        }

        public bool Hit(String subString)
        {
            if (this.Active && !this.IsDestroyed) // destroyed words can't be hit
            {
                if (this.Text.StartsWith(subString))
                {
                    this.currentPosition = subString.Length;
                    return true;
                }
                this.currentPosition = 0;
                return false;
            }
            return false;
        }

        public void Destroy()
        {
            // sets the currentposition at the end
            this.CurrentPosition = this.Text.Length;
        }

        public void Restore()
        {
            // sets the currentposition to zero
            this.CurrentPosition = 0;
        }

        /// <summary>
        /// Defines the interaction between this GameplayObject and 
        /// a target GameplayObject when they touch.
        /// </summary>
        /// <param name="target">The GameplayObject that is touching this one.</param>
        /// <returns>True if the objects meaningfully interacted.</returns>
        public override bool Touch(CollidableGameplayObject target)
        {
            // check the target, if we have one
            if (target != null)
            {
                if (target is MotherShip)
                {
                    ((MotherShip)target).Damage(this);
                }
            }

            // either we hit something or the target is null - in either case, die
            this.Die(target, false);

            return base.Touch(target);
        }

        public override void Die(CollidableGameplayObject source, bool cleanupOnly)
        {
            if (this.Active)
            {
                if (!cleanupOnly)
                {
                    // play the player-death sound
                    AudioManager.PlayCue("explosionMedium");

                    // display the ship explosion
                    if (ParticleEffectManager != null)
                    {
                        ParticleEffectManager.SpawnEffect(
                            ParticleEffectType.MineExplosion, this.Position + this.Dimension / 2);
                    }
                }
            }

            base.Die(source, cleanupOnly);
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
            spriteFont = contentManager.Load<SpriteFont>("Fonts/WordFont");
        }


        /// <summary>
        /// Unload all of the static graphics content for this class.
        /// </summary>
        public static void UnloadContent()
        {
            spriteFont = null;
        }


        #endregion
    }
}
