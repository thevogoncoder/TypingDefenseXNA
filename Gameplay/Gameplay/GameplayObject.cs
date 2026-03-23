#region File Description
//-----------------------------------------------------------------------------
// GameplayObject.cs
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
    /// A base public class for all gameplay objects.
    /// </summary>
    abstract public class GameplayObject
    {

        #region Constants

        protected static readonly Vector2 standardDirection = new Vector2(-1, 0);
        protected static readonly Vector2 standardPosition = Vector2.Zero;
        protected static readonly float standardRotation = 0f;
        protected static readonly float standardSpeed = 50f;

        #endregion

        #region Status Data


        /// <summary>
        /// If true, the object is active in the world.
        /// </summary>
        private bool active = false;
        public bool Active
        {
            get { return active; }
            set { active = value; }
        }	

        #endregion


        #region Graphics Data

        protected Vector2 position = Vector2.Zero;
        public Vector2 Position
        {
            get { return position; }
            set
            {
                position = value;
                //maintain consistency between the rectangle and the position
                rectangle.X = (int)value.X;
                rectangle.Y = (int)value.Y;
            }
        }

        protected Vector2 dimension = Vector2.Zero;
        public Vector2 Dimension
        {
            get { return dimension; }
            set
            {
                dimension = value;
                //maintain consistency between the rectangle and the dimension
                rectangle.Width = (int)value.X;
                rectangle.Height = (int)value.Y;
            }
        }

        private Rectangle rectangle = Rectangle.Empty;
        public Rectangle Rectangle
        {
            get { return rectangle; }
            set
            {
                rectangle = value;
                //maintain consistency between the rectangle and the position and the dimension
                position = new Vector2(value.X, value.Y);
                dimension = new Vector2(value.Width, value.Height);
            }
        }

        protected float rotation = 0f;
        public float Rotation
        {
            get { return rotation; }
            set { rotation = value; }
        }


        #endregion

        #region Initialization Methods

        /// <summary>
        /// Constructs a new gameplay object.
        /// </summary>
        protected GameplayObject(Vector2 position, float rotation)
        {
            this.Position = position;
            this.Rotation = rotation;
        }
        protected GameplayObject(Vector2 position)
            : this(position, standardRotation) { }

        protected GameplayObject()
            : this(standardPosition, standardRotation) { }


        /// <summary>
        /// Initialize the object to it's default gameplay states.
        /// </summary>
        public virtual void Initialize()
        {
            if (!this.Active)
            {
                active = true;
            }
        }


        #endregion


        #region Updating Methods


        /// <summary>
        /// Update the gameplay object.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public virtual void Update(float elapsedTime)
        {
            
        }


        #endregion


        #region Drawing Methods


        /// <summary>
        /// Draw the gameplay object.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        /// <param name="spriteBatch">The SpriteBatch object used to draw.</param>
        /// <param name="sprite">The texture used to draw this object.</param>
        /// <param name="sourceRectangle">The source rectangle.</param>
        /// <param name="color">The color of the sprite.</param>
        public abstract void Draw(float elapsedTime, SpriteBatch spriteBatch);

        #endregion

        /// <summary>
        /// Deactivates this object.
        /// </summary>
        /// <param name="cleanupOnly">
        /// If true, the object dies without any further effects.
        /// </param>
        public virtual void Deactivate(bool cleanupOnly)
        {
            // deactivate the object
            if (this.Active)
            {
                active = false;
            }
        }

    }
}
