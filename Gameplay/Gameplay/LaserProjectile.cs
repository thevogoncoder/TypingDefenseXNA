#region File Description
//-----------------------------------------------------------------------------
// LaserProjectile.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// A laser bolt projectile.
    /// </summary>
    public class LaserProjectile : Projectile
    {
        #region Constants


        /// <summary>
        /// The length of the laser-bolt line, expressed as a percentage of velocity.
        /// </summary>
        const float initialSpeed = 1000f;

        #endregion


        #region Static Graphics Data


        /// <summary>
        /// Texture for all laser projectiles.
        /// </summary>
        private static Texture2D texture;


        /// <summary>
        /// The particle-effect manager which receives the effects from lasers.
        /// </summary>
        public static ParticleEffectManager ParticleEffectManager;


        #endregion


        #region Initialization


        /// <summary>
        /// Constructs a new laser projectile.
        /// </summary>
        /// <param name="owner">The ship that fired this projectile, if any.</param>
        /// <param name="direction">The initial direction for this projectile.</param>
        public LaserProjectile(MotherShip owner, CollidableGameplayObject target)
            : base(owner, target)
        {
            // set the gameplay data
            this.Velocity *= initialSpeed;
            this.Dimension = new Vector2(texture.Width, texture.Height);
        }


        #endregion


        #region Drawing Methods


        /// <summary>
        /// Draw the laser projectile.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        /// <param name="spriteBatch">The SpriteBatch object used to draw.</param>
        public override void Draw(float elapsedTime, SpriteBatch spriteBatch)
        {
            if ((spriteBatch != null) && (texture != null))
            {
                spriteBatch.Draw(texture, this.Position, null, owner.Gamefield.Player.PlayerColor, this.Rotation,
                    new Vector2(texture.Width / 2f, texture.Height / 2f),
                    1f, SpriteEffects.None, 0f);
            }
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
        public override void Die(CollidableGameplayObject source, bool cleanupOnly)
        {
            if (this.Active)
            {
                // display the laser explosion
                if (!cleanupOnly && (ParticleEffectManager != null))
                {
                    ParticleEffectManager.SpawnEffect(ParticleEffectType.LaserExplosion,
                        Position);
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

            // load the texture
            texture = contentManager.Load<Texture2D>("Textures/laser");
        }


        /// <summary>
        /// Unload all of the static graphics content for this class.
        /// </summary>
        public static void UnloadContent()
        {
            texture = null;
        }


        #endregion
    }
}
