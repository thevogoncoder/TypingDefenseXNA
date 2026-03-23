using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace TypingDefense
{
    public class AutoTurrentPowerUp : PowerUp
    {
        #region Constants

        /// <summary>
        /// The base scale for the shield, compared to the size of the ship.
        /// </summary>
        const float crosshairScaleBase = 1.2f;

        /// <summary>
        /// The amplitude of the shield pulse
        /// </summary>
        const float crosshairPulseAmplitude = 0.15f;

        /// <summary>
        /// The rate of the shield pulse.
        /// </summary>
        const float crosshairPulseRate = 0.2f;

        readonly Color crosshairColor = Color.Red;

        const float shootDelay = 3f;

        #endregion

        #region Grahics Data

        /// <summary>
        /// The time accumulator for the crosshair pulse.
        /// </summary>
        private float crosshairPulseTime = 0f;

        private float crosshairRotationStart = 0f;

        private bool DrawCrosshair
        {
            get { return (target != null && target.Active); }
        }

        #endregion

        #region Static Graphics data

        private static Texture2D crosshair;

        #endregion

        #region Gameplay Data

        private CollidableGameplayObject target;

        private float timeToNextShot;

        #endregion

        #region Initialization

        public AutoTurrentPowerUp(MotherShip owner)
            : base(owner)
        {
            this.Initialize();
        }

        public override void Initialize()
        {
            if (!this.Active)
            {
                useDelay = 5f;
                timeToNextShot = shootDelay;
                timeToNextUse = useDelay;
                this.crosshairRotationStart = RandomMath.RandomBetween(-1, 1);
            }
            base.Initialize();
        }

        #endregion

        #region Update Methods

        public override void Update(float elapsedTime)
        {
            if (this.Active)
            {
                // count down to when the powerup will fire again
                if (timeToNextUse > 0f)
                {
                    timeToNextUse = MathHelper.Max(timeToNextUse - elapsedTime, 0f);
                }
                else
                {
                    // only select a new target at the beginning of the shoot contdown
                    if (!this.Spawned && (target == null || !target.Active))
                    {
                        // randomly select a new target
                        this.target = this.Owner.Gamefield.Shooter.GetRandomTarget();
                        this.Spawned = true;
                    }

                    if (timeToNextShot > 0f)
                    {
                        timeToNextShot = MathHelper.Max(timeToNextShot - elapsedTime, 0f);
                    }
                    else
                    {
                        SpawnEffect();
                    }

                }
            }
            base.Update(elapsedTime);
        }

        #endregion

        #region Drawing Methods

        public override void Draw(float elapsedTime, SpriteBatch spriteBatch)
        {
            if (this.Active)
            {
                if (this.DrawCrosshair)
                {
                    // calculate the current radius
                    crosshairPulseTime += elapsedTime;
                    float radius = target.Dimension.Y;
                    radius *= crosshairScaleBase + crosshairPulseAmplitude *
                        (float)Math.Sin(crosshairPulseTime / crosshairPulseRate);

                    // alculate the current rotation
                    float rotation = crosshairRotationStart;
                    rotation *= crosshairPulseAmplitude *
                    (float)Math.Sin(crosshairPulseTime / crosshairPulseRate / 1.5);

                    // draw the crosshair
                    spriteBatch.Draw(crosshair, target.Position + target.Dimension / 2, null, new Color(255, 69, 0, 125), rotation, new Vector2(crosshair.Width / 2, crosshair.Height / 2), 2.5f * radius / MathHelper.Min(crosshair.Width, crosshair.Height), SpriteEffects.None, 0f);
                }
            }
            base.Draw(elapsedTime, spriteBatch);
        }

        #endregion

        #region Interaction Methods

        protected override void SpawnEffect()
        {
            if (target != null && target.Active)
            {
                this.Owner.Fire(target);
            }

            timeToNextUse = useDelay - RandomMath.RandomBetween(-1, 1); // add some randomness
            timeToNextShot = shootDelay - RandomMath.RandomBetween(-1, 1);
            this.Spawned = false;
        }

        public override void Deactivate(bool cleanupOnly)
        {
            if (this.Active)
            {
                target = null;
            }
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

            // load the texture
            crosshair = contentManager.Load<Texture2D>("Textures/crosshair");
        }


        /// <summary>
        /// Unload all of the static graphics content for this class.
        /// </summary>
        public static void UnloadContent()
        {
            crosshair = null;
        }


        #endregion
    }
}
