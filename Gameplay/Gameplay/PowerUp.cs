using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;

namespace TypingDefense
{
    public abstract class PowerUp
    {
        #region Gameplay Data

        /// <summary>
        /// If true, the object is active in the world.
        /// </summary>
        private bool active = false;
        public bool Active
        {
            get { return active; }
            set { active = value; }
        }

        /// <summary>
        /// The amount of time remaining before this weapon can fire again.
        /// </summary>
        protected float timeToNextUse = 0f;

        /// <summary>
        /// The minimum amount of time between each firing of this weapon.
        /// </summary>
        protected float useDelay = 0f;

        private float probability = 0f;
        public float Probability
        {
            get { return probability; }
            set { probability = value; }
        }

        private MotherShip owner;
        public MotherShip Owner
        {
            get { return owner; }
            set { owner = value; }
        }

        private bool spawned = false;
        public bool Spawned
        {
            get { return spawned; }
            set { spawned = value; }
        }

        #endregion

        #region Initialization

        public PowerUp(MotherShip owner)
        {
            this.Owner = owner;

            this.Initialize();
        }

        public virtual void Initialize()
        {
            if (!this.Active)
            {
                this.Active = true;
            }
        }

        #endregion

        #region Drawing Methods

        public virtual void Draw(float elapsedTime, SpriteBatch spriteBatch)
        {
            
        }

        #endregion

        #region Update Methods

        public virtual void Update(float elapsedTime)
        {
            
        }

        #endregion

        #region Interaction Methods

        protected abstract void SpawnEffect();

        public virtual void Deactivate(bool cleanupOnly)
        {
            if (this.Active)
            {
                this.Active = false;
            }
        }

        #endregion
    }

    public enum PowerUps
    {
        None,
        AutoTurrent,
        Chainlightning,
        Minefield
    }
}
