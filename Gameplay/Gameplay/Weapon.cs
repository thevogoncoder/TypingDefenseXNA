#region File Description
//-----------------------------------------------------------------------------
// Weapon.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// Base public class for all weapons that exist in the game.
    /// </summary>
    abstract public class Weapon
    {
        #region Gameplay Data

        protected Vector2 position = Vector2.Zero;
        public Vector2 Position
        {
            get { return position; }
            set
            {
                position = value;
            }
        }

        /// <summary>
        /// The ship that owns this weapon.
        /// </summary>
        protected MotherShip owner = null;

        ///// <summary>
        ///// The amount of time remaining before this weapon can fire again.
        ///// </summary>
        //protected float timeToNextFire = 0f;

        ///// <summary>
        ///// The minimum amount of time between each firing of this weapon.
        ///// </summary>
        //protected float fireDelay = 0f;


        #endregion


        #region Audio Data


        /// <summary>
        /// The name of the audio cue played when this weapon fires.
        /// </summary>
        protected string fireCueName = String.Empty;


        #endregion


        #region Initialization Methods


        /// <summary>
        /// Constructs a new weapon.
        /// </summary>
        /// <param name="owner">The ship that owns this weapon.</param>
        protected Weapon(MotherShip owner, Vector2 position)
        {
            if (owner == null)
            {
                throw new ArgumentNullException("owner");
            }
            this.owner = owner;
            this.Position = position;
        }


        #endregion


        #region Updating Methods


        /// <summary>
        /// Update the weapon.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public virtual void Update(float elapsedTime)
        {
            //// count down to when the weapon can fire again
            //if (timeToNextFire > 0f)
            //{
            //    timeToNextFire = MathHelper.Max(timeToNextFire - elapsedTime, 0f);
            //}
        }


        #endregion


        #region Interaction Methods


        /// <summary>
        /// Fire the weapon in the direction given.
        /// </summary>
        /// <param name="direction">The direction that the weapon is firing in.</param>
        public virtual void Fire(CollidableGameplayObject target)
        {
            //// if we can't fire yet, then we're done
            //if (timeToNextFire > 0f)
            //{
            //    return;
            //}

            //// set the timer
            //timeToNextFire = fireDelay;
            
            // create and spawn the projectile
            CreateProjectiles(target);

            // play the audio cue for firing
            if (String.IsNullOrEmpty(fireCueName) == false)
            {
                AudioManager.PlayCue(fireCueName);
            }
        }


        /// <summary>
        /// Create and spawn the projectile(s) from a firing from this weapon.
        /// </summary>
        /// <param name="direction">The direction that the projectile will move.</param>
        protected abstract void CreateProjectiles(CollidableGameplayObject target);


        #endregion
    }
}
