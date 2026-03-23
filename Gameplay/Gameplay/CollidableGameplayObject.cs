using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace TypingDefense
{
    public abstract class CollidableGameplayObject : GameplayObject
    {
        #region Collision Data

        protected Vector2 velocity = Vector2.Zero;
        public Vector2 Velocity
        {
            get { return velocity; }
            set
            {
                if ((value.X == Single.NaN) || (value.Y == Single.NaN))
                {
                    throw new ArgumentException("Velocity was NaN");
                }
                velocity = value;
                direction = Vector2.Normalize(value);
                speed = velocity.Length();
            }
        }

        protected Vector2 direction = Vector2.Zero;
        public Vector2 Direction
        {
            get { return direction; }
            set
            {
                if ((value.X == Single.NaN) || (value.Y == Single.NaN))
                {
                    throw new ArgumentException("Velocity was NaN");
                }
                direction = value;
                velocity = value * speed;
            }
        }

        private float speed = 0f;
        public float Speed
        {
            get { return speed; }
            set
            {
                speed = value;
                velocity = direction * speed;
            }
        }

        //protected float radius = 1f;
        //[ContentSerializerIgnore]
        //public float Radius
        //{
        //    get { return radius; }
        //    set { radius = value; }
        //}

        //protected float mass = 1f;
        //[ContentSerializerIgnore]
        //public float Mass
        //{
        //    get { return mass; }
        //}

        protected bool collidedThisFrame = false;
        public bool CollidedThisFrame
        {
            get { return collidedThisFrame; }
            set { collidedThisFrame = value; }
        }


        #endregion

        #region Initialization Methods

        /// <summary>
        /// Constructs a new gameplay object.
        /// </summary>
        protected CollidableGameplayObject(Vector2 position, float rotation)
            : base(position, rotation) { }

        protected CollidableGameplayObject(Vector2 position)
            : base(position) { }

        protected CollidableGameplayObject()
            : base() { }


        /// <summary>
        /// Initialize the object to it's default gameplay states.
        /// </summary>
        public override void Initialize()
        {
            if (!this.Active)
            {
                CollisionManager.Collection.Add(this);
            }
            base.Initialize();
        }


        #endregion

        #region Updating Methods


        /// <summary>
        /// Update the gameplay object.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public override void Update(float elapsedTime)
        {
            if (this.Active)
            {
                collidedThisFrame = false;
            }
            base.Update(elapsedTime);
        }


        #endregion

        #region Interaction Methods


        /// <summary>
        /// Defines the interaction between this GameplayObject and 
        /// a target GameplayObject when they touch.
        /// </summary>
        /// <param name="target">The GameplayObject that is touching this one.</param>
        /// <returns>True if the objects meaningfully interacted.</returns>
        public virtual bool Touch(CollidableGameplayObject target)
        {
            return true;
        }

        /// <summary>
        /// Kills this object, in response to the given GameplayObject.
        /// </summary>
        /// <param name="source">The GameplayObject responsible for the kill.</param>
        /// <param name="cleanupOnly">
        /// If true, the object dies without any further effects.
        /// </param>
        public virtual void Die(CollidableGameplayObject source, bool cleanupOnly)
        {
            // remove the object from the collisionManager
            if (this.Active)
            {
                CollisionManager.Collection.QueuePendingRemoval(this);
            }
            base.Deactivate(cleanupOnly);
        }

        #endregion
    }
}
