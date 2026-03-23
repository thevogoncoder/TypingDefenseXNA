#region File Description
//-----------------------------------------------------------------------------
// Projectile.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// Base public class for all projectiles that exist in the game.
    /// </summary>
    abstract public class Projectile : CollidableGameplayObject
    {
        #region Gameplay Data


        /// <summary>
        /// The player who fired this projectile.
        /// </summary>
        protected CollidableGameplayObject target;
        public CollidableGameplayObject Target
        {
            get { return target; }
        }

        /// <summary>
        /// The player who fired this projectile.
        /// </summary>
        protected MotherShip owner;
        public MotherShip Owner
        {
            get { return owner; }
        }

        #endregion


        #region Initialization Methods


        /// <summary>
        /// Constructs a new projectile.
        /// </summary>
        /// <param name="owner">The ship that fired this projectile.</param>
        /// <param name="direction">The initial direction for this projectile.</param>
        protected Projectile(MotherShip owner, CollidableGameplayObject target)
            : base()
        {
            // safety-check the parameters
            if (owner == null || target == null)
            {
                throw new ArgumentNullException("owner || target");
            }

            // initialize the graphics data
            this.Position = owner.Weapon.Position;
            // (Vector AB = B - A)
            Vector2 direction = Vector2.Normalize(new Vector2(target.Position.X + target.Dimension.X / 4, target.Position.Y + target.Dimension.Y /2) - this.Position);
            this.Rotation = (float)Math.Acos(Vector2.Dot(Vector2.UnitY, direction));
            if (direction.X > 0f)
            {
                this.rotation *= -1f;
            }

            // apply the parameters
            this.owner = owner;
            this.target = target;
            
            this.Velocity = direction; // speed will be applied in the subclass
        }


        #endregion


        #region Updating Methods


        /// <summary>
        /// Update the projectile.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public override void Update(float elapsedTime)
        {
            if(!this.Target.Active) // die if the target died
                Die(null, true);
            base.Update(elapsedTime);
        }


        #endregion


        #region Drawing Methods


        #endregion


        #region Interaction


        /// <summary>
        /// Defines the interaction between this projectile and a target GameplayObject
        /// when they touch.
        /// </summary>
        /// <param name="target">The GameplayObject that is touching this one.</param>
        /// <returns>True if the objects meaningfully interacted.</returns>
        public override bool Touch(CollidableGameplayObject target)
        {
            // check the target, if we have one
            if (target != null)
            {
                // only hit the word the ship is aiming at
                if (target != this.Target)
                {
                    return false;
                }
            }

            // either we hit something or the target is null - in either case, die
            this.Die(target, false);

            return base.Touch(target);
        }

        /// <summary>
        /// Kills this projectile, in response to the given GameplayObject.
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
                    if (source is Word)
                    {
                        this.Owner.Gamefield.Player.Score += ((Word)source).Damage;
                    }
                }
            }

            base.Die(source, cleanupOnly);
        }


        #endregion
    }
}
