#region File Description
//-----------------------------------------------------------------------------
// LaserWeapon.cs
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
    /// A weapon that shoots a single stream of laser projectiles.
    /// </summary>
    public class LaserWeapon : Weapon
    {
        #region Initialization Methods

        /// <summary>
        /// Constructs a new laser weapon.
        /// </summary>
        /// <param name="owner">The ship that owns this weapon.</param>
        public LaserWeapon(MotherShip owner, Vector2 position)
            : base(owner, position)
        {
            //fireDelay = 0.15f;
            fireCueName = "laserBlaster";
        }


        #endregion


        #region Interaction Methods


        /// <summary>
        /// Create and spawn the projectile(s) from a firing from this weapon.
        /// </summary>
        /// <param name="direction">The direction that the projectile will move.</param>
        protected override void CreateProjectiles(CollidableGameplayObject target)
        {
            // create the new projectile
            LaserProjectile projectile = new LaserProjectile(owner, target);
            projectile.Initialize();
            owner.Projectiles.Add(projectile);
        }


        #endregion
    }
}
