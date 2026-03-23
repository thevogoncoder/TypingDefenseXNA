using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TypingDefense
{
    public class MotherShip : CollidableGameplayObject
    {
        #region Constants

        /// <summary>
        /// The maximum health.
        /// </summary>
        const float healthMaximum = 100f;

        /// <summary>
        /// The maximum strength of the shield.
        /// </summary>
        const float shieldMaximum = 100f;

        /// <summary>
        /// The maximum opacity for the shield, when it's fully recharged.
        /// </summary>
        const float shieldAlphaMaximum = 150f;

        /// <summary>
        /// How much the shield recharges per second.
        /// </summary>
        const float shieldRechargePerSecond = 5f;

        /// <summary>
        /// The duration of the shield-recharge timer when the ship is hit.
        /// </summary>
        const float shieldRechargeTimerMaximum = 10f;

        /// <summary>
        /// The base scale for the shield, compared to the size of the ship.
        /// </summary>
        const float shieldScaleBase = 1.2f;

        /// <summary>
        /// The amplitude of the shield pulse
        /// </summary>
        const float shieldPulseAmplitude = 0.05f;

        /// <summary>
        /// The rate of the shield pulse.
        /// </summary>
        const float shieldPulseRate = 1f;

        #endregion

        #region Graphics Data

        private Color healthColor;
        private Color shieldColor;

        /// <summary>
        /// The time accumulator for the shield pulse.
        /// </summary>
        private float shieldPulseTime = 0f;

        #endregion

        #region Static Graphics data
        /// <summary>
        /// The particle-effect manager which recieves the effects from ships.
        /// </summary>
        public static ParticleEffectManager ParticleEffectManager;

        /// <summary>
        /// The textures of the motherShip
        /// </summary>
        private static Texture2D[] motherShipTextures = new Texture2D[4];

        private static Texture2D motherShipNormal;
        private static Texture2D motherShipDamaged50;
        private static Texture2D motherShipDamaged25;

        private static Texture2D motherShipBubble;

        private static SpriteFont spriteFont;

        #endregion

        #region Gamplay Data

        private Gamefield gamefield;
        public Gamefield Gamefield
        {
            get { return gamefield; }
            set { gamefield = value; }
        }

        private float health;
        public float Health
        {
            get { return health; }
            set { health = value; }
        }

        public DamageClass DamageClass
        {
            get
            {
                if (this.Health / healthMaximum > 0.75) // normal
                    return DamageClass.Normal;
                else if (this.Health / healthMaximum > 0.5) // light
                    return DamageClass.Light;
                else if (this.Health / healthMaximum > 0.25) // severe
                    return DamageClass.Severe;
                else if (this.Health / healthMaximum > 0)// critical
                    return DamageClass.Critical;
                else // destroyed
                    return DamageClass.Destroyed;
            }
        }

        public bool Destroyed
        {
            get { return this.Health <= 0; }
        }

        private List<PowerUp> powerUps;

        /// <summary>
        /// The ship's primary weapon.
        /// </summary>
        private Weapon weapon;
        public Weapon Weapon
        {
            get { return weapon; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                weapon = value;
            }
        }

        /// <summary>
        /// All of the projectiles fired by this ship.
        /// </summary>
        private BatchRemovalCollection<Projectile> projectiles =
            new BatchRemovalCollection<Projectile>();
        public BatchRemovalCollection<Projectile> Projectiles
        {
            get { return projectiles; }
        }

        /// <summary>
        /// The strength of the shield.
        /// </summary>
        private float shield;
        public float Shield
        {
            get { return shield; }
            set { shield = value; }
        }

        /// <summary>
        /// Timer for how long until the shield starts to recharge.
        /// </summary>
        private float shieldRechargeTimer;
        public float ShieldRechargeTimer
        {
            get { return shieldRechargeTimer; }
            set { shieldRechargeTimer = value; }
        }

        #endregion

        #region Initialization Methods

        public MotherShip(Gamefield gamefield)
        {
            this.Gamefield = gamefield;
            Initialize();
        }

        public override void Initialize()
        {
            if (!this.Active)
            {
                this.Health = healthMaximum;
                this.Rotation = 0f;
                this.Shield = shieldMaximum;
                this.ShieldRechargeTimer = 0f;
                this.powerUps = new List<PowerUp>();
                this.Position = new Vector2(this.Gamefield.Rectangle.X - this.Gamefield.Rectangle.Height, this.Gamefield.Rectangle.Y);
                this.Dimension = new Vector2(this.Gamefield.Rectangle.Height, this.Gamefield.Rectangle.Height);
                this.Weapon = new LaserWeapon(this, new Vector2(this.Rectangle.Right, this.Rectangle.Top + this.Rectangle.Height / 2f));
                this.healthColor = Color.White;
                this.shieldColor = Color.White;

                // clear out the projectiles list
                projectiles.Clear();

                // clear out the powerUps list
                powerUps.Clear();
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
                if (this.Destroyed)
                    Die(null, false);

                // recharge the shields
                if (shieldRechargeTimer > 0f)
                {
                    shieldRechargeTimer = Math.Max(shieldRechargeTimer - elapsedTime,
                        0f);
                }
                if (shieldRechargeTimer <= 0f)
                {
                    if (shield < shieldMaximum)
                    {
                        shield = Math.Min(shieldMaximum,
                            shield + shieldRechargePerSecond * elapsedTime);
                    }
                }

                // update the weapon
                if (weapon != null)
                {
                    weapon.Update(elapsedTime);
                }

                // update the projectiles
                foreach (Projectile projectile in projectiles)
                {
                    if (projectile.Active)
                    {
                        projectile.Update(elapsedTime);
                    }
                    else
                    {
                        projectiles.QueuePendingRemoval(projectile);
                    }
                }
                projectiles.ApplyPendingRemovals();

                // update the powerUps
                foreach (PowerUp powerUp in powerUps)
                {
                    powerUp.Update(elapsedTime);
                }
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
                // draw the mothership
                spriteBatch.Draw(motherShipTextures[0], this.Rectangle, Color.White);
                spriteBatch.Draw(motherShipTextures[1], this.Rectangle, Color.White);
                spriteBatch.Draw(motherShipTextures[2], this.Rectangle, this.Gamefield.Player.PlayerColor);
                spriteBatch.Draw(motherShipTextures[3], this.Rectangle, Color.White);

                // Health (placed @ mothership)
                spriteBatch.DrawString(spriteFont, this.Gamefield.HealthString + (int)this.Health,
                    new Vector2(this.Rectangle.Left + this.Rectangle.Width / 3,
                                this.Rectangle.Top + this.Rectangle.Height / 4), healthColor);

                // Shield (placed @ mothership)
                spriteBatch.DrawString(spriteFont, "Shield: " + (int)this.Shield,
                    new Vector2(this.Rectangle.Left + this.Rectangle.Width / 3,
                                this.Rectangle.Top + this.Rectangle.Height / 4 - spriteFont.MeasureString(this.Gamefield.HealthString).Y), shieldColor);

                if (shield > 0)
                {
                    // calculate the current shield radius
                    float radius = this.Rectangle.Width / 2;
                    shieldPulseTime += elapsedTime;
                    radius *= shieldScaleBase + shieldPulseAmplitude *
                        (float)Math.Sin(shieldPulseTime / shieldPulseRate);
                    // draw the shield
                    spriteBatch.Draw(
                        motherShipBubble,
                        new Vector2(this.Position.X + this.Dimension.X + 20, this.Position.Y + this.Dimension.Y / 2),
                        null,
                        new Color(Color.White.R, Color.White.G, Color.White.B, (byte)Math.Floor(shieldAlphaMaximum * shield / shieldMaximum)),
                        0f,
                        new Vector2(motherShipBubble.Width, motherShipBubble.Height / 2f),
                        new Vector2(1.1f * radius / MathHelper.Min(motherShipBubble.Width, motherShipBubble.Height), 2.2f * radius / MathHelper.Min(motherShipBubble.Width, motherShipBubble.Height)),
                        SpriteEffects.None,
                        0f
                        );
                }

                // draw the projectiles
                foreach (Projectile projectile in projectiles)
                {
                    projectile.Draw(elapsedTime, spriteBatch);
                }

                // draw the powerups
                foreach (PowerUp powerUp in powerUps)
                {
                    powerUp.Draw(elapsedTime, spriteBatch);
                }
            }
        }


        #endregion

        #region Interaction Methods

        /// <summary>
        /// Defines the interaction between this GameplayObject and 
        /// a target GameplayObject when they touch.
        /// </summary>
        /// <param name="target">The GameplayObject that is touching this one.</param>
        /// <returns>True if the objects meaningfully interacted.</returns>
        public override bool Touch(CollidableGameplayObject target)
        {
            return base.Touch(target);
        }

        public void Fire(CollidableGameplayObject target)
        {
            target.Speed /= 3;
            if (target is Word)
            {
                ((Word)target).Destroy();
            }
            weapon.Fire(target);
        }

        /// <summary>
        /// Damage this object by the amount provided.
        /// </summary>
        /// <remarks>
        /// This function is provided in lieu of a Life mutation property to allow 
        /// classes of objects to restrict which kinds of objects may damage them,
        /// and under what circumstances they may be damaged.
        /// </remarks>
        /// <param name="source">The GameplayObject responsible for the damage.</param>
        /// <param name="damageAmount">The amount of damage.</param>
        /// <returns>If true, this object was damaged.</returns>
        public virtual bool Damage(Word source)
        {
            if (this.Active && source != null)
            {
                this.shieldRechargeTimer = shieldRechargeTimerMaximum;
                if (this.Shield > 0f)
                {
                    // the motherships shield gets damaged double the normal amount
                    this.Shield = MathHelper.Max(this.Shield - source.Damage * 2, 0f);
                }
                else
                {
                    // the mothership gets damaged by the amount specified
                    this.Health -= source.Damage;
                }

                // choose the right color for the health text
                // and the right texture for the shipmodel
                switch (this.DamageClass)
                {
                    case DamageClass.Normal:
                        healthColor = Color.White;
                        motherShipTextures[1] = motherShipNormal;
                        break;
                    case DamageClass.Light:
                        healthColor = Color.Orange;
                        motherShipTextures[1] = motherShipNormal;
                        break;
                    case DamageClass.Severe:
                        healthColor = Color.OrangeRed;
                        motherShipTextures[1] = motherShipDamaged50;
                        break;
                    case DamageClass.Critical:
                        healthColor = Color.Red;
                        motherShipTextures[1] = motherShipDamaged25;
                        break;
                    default:
                        break;
                }

                if (this.Destroyed)
                {
                    this.Die(source, false);
                }

                return true;
            }

            return false;
        }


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
                if (!cleanupOnly)
                {
                    // play the player-death sound
                    AudioManager.PlayCue("explosionLarge");

                    // display the ship explosion
                    if (ParticleEffectManager != null)
                    {
                        ParticleEffectManager.SpawnEffect(ParticleEffectType.ShipExplosion, this.Position + this.Dimension / 2f);
                    }
                    this.Gamefield.Deactivate(cleanupOnly);
                }
            }
            base.Die(source, cleanupOnly);
        }

        public bool AddPowerUp(PowerUps powerUp)
        {
            switch (powerUp)
            {
                case PowerUps.AutoTurrent:
                    powerUps.Add(new AutoTurrentPowerUp(this));
                    return true;
                case PowerUps.Chainlightning:
                    powerUps.Add(new AutoTurrentPowerUp(this));
                    return true;
                case PowerUps.Minefield:
                    powerUps.Add(new AutoTurrentPowerUp(this));
                    return true;
                default:
                    return false;
            }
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

            motherShipTextures[0] = contentManager.Load<Texture2D>("Textures/spaceship_underlay");
            motherShipTextures[1] = contentManager.Load<Texture2D>("Textures/spaceship_base");
            motherShipTextures[2] = contentManager.Load<Texture2D>("Textures/spaceship_overlay_playercolor");
            motherShipTextures[3] = contentManager.Load<Texture2D>("Textures/spaceship_overlay");

            motherShipDamaged50 = contentManager.Load<Texture2D>("Textures/spaceship_base_50");
            motherShipDamaged25 = contentManager.Load<Texture2D>("Textures/spaceship_base_25");

            motherShipBubble = contentManager.Load<Texture2D>("Textures/spaceship_bubble");

            spriteFont = contentManager.Load<SpriteFont>("Fonts/NetRumbleFont");

            motherShipNormal = motherShipTextures[1];
        }

        #endregion
    }

    public enum DamageClass
    {
        Normal,
        Light,
        Severe,
        Critical,
        Destroyed
    }
}
