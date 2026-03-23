#region File Description
//-----------------------------------------------------------------------------
// ShipInput.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Net;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// Player input abstraction for ships.
    /// </summary>
    public struct PlayerInput
    {
        #region Static Constants


        /// <summary>
        /// The empty version of this structure.
        /// </summary>
        private static PlayerInput empty =
            new PlayerInput(Vector2.Zero, Vector2.Zero, false, 0);
        public static PlayerInput Empty
        {
            get { return empty; }
        }


        #endregion

        private static int ValidateKeys(Keys[] keys)
        {
            int offset = 32;
            if (Array.IndexOf(keys, Keys.LeftShift) >= 0 || Array.IndexOf(keys, Keys.RightShift) >= 0)
            {
                offset = 0;
            }

            Keys key = keys[0];
            if ((key == Keys.LeftShift || key == Keys.RightShift) && keys.Length > 1)
            {
                key = keys[1];
            }

            if ((int)key >= 65 && (int)key <= 90) // letters
                return (int)key + offset;
            else if ((int)key >= 48 && (int)key <= 57) // numbers
                return (int)key;
            else if(key == Keys.Back)// BACKSPACE = 8
                return (int)key;
            else return 0;
        }

        #region Input Data


        /// <summary>
        /// The left-stick value of the ship input, used for movement.
        /// </summary>
        public Vector2 LeftStick;

        /// <summary>
        /// The right-stick value of the ship input, used for movement.
        /// </summary>
        public Vector2 Movement;

        /// <summary>
        /// If true, the player is trying to fire a mine.
        /// </summary>
        public bool RequestForHelp;

        public int CurrentLetterInt;


        #endregion


        #region Initialization Methods


        /// <summary>
        /// Constructs a new ShipInput object.
        /// </summary>
        /// <param name="leftStick">The left-stick value of the ship input.</param>
        /// <param name="rightStick">The right-stick value of the ship input.</param>
        /// <param name="mineFired">If true, the player is firing a mine.</param>
        public PlayerInput(Vector2 leftStick, Vector2 rightStick, bool wordFired, int letter)
        {
            this.LeftStick = leftStick;
            this.Movement = rightStick;
            this.RequestForHelp = wordFired;
            this.CurrentLetterInt = letter;

        }


        /// <summary>
        /// Create a new ShipInput object based on the data in the packet.
        /// </summary>
        /// <param name="packetReader">The packet with the data.</param>
        public PlayerInput(PacketReader packetReader)
        {
            // safety-check the parameters, as they must be valid
            if (packetReader == null)
            {
                throw new ArgumentNullException("packetReader");
            }

            // read the data
            LeftStick = packetReader.ReadVector2();
            Movement = packetReader.ReadVector2();
            RequestForHelp = packetReader.ReadBoolean();
            CurrentLetterInt = packetReader.ReadInt32();
        }


        /// <summary>
        /// Create a new ShipInput object based on local input state.
        /// </summary>
        /// <param name="gamePadState">The local gamepad state.</param>
        /// <param name="keyboardState">The local keyboard state</param>
        public PlayerInput(GamePadState gamePadState, KeyboardState keyboardState)
        {
            LeftStick = Vector2.Zero;


            // check for movement action
            bool keyHit = false;
            Movement = Vector2.Zero;
            if (keyboardState.IsKeyDown(Keys.Up))
            {
                Movement += Vector2.UnitY;
                keyHit = true;
            }
            if (keyboardState.IsKeyDown(Keys.Left))
            {
                Movement += Vector2.Multiply(Vector2.UnitX, -1f);
                keyHit = true;
            }
            if (keyboardState.IsKeyDown(Keys.Down))
            {
                Movement += Vector2.Multiply(Vector2.UnitY, -1f);
                keyHit = true;
            }
            if (keyboardState.IsKeyDown(Keys.Right))
            {
                Movement += Vector2.UnitX;
                keyHit = true;
            }
            if (keyHit)
            {
                if (Movement.LengthSquared() > 0)
                {
                    Movement.Normalize();
                }
            }
            else
            {
                Movement = gamePadState.ThumbSticks.Right;
            }

            // check for help
            keyHit = false;
            RequestForHelp = false;
            if (keyboardState.IsKeyDown(Keys.F1))
            {
                RequestForHelp = true;
                keyHit = true;
            }
            if (!keyHit)
            {
                RequestForHelp = gamePadState.Triggers.Right >= 0.9f;
            }

            Keys[] pressedKeys = keyboardState.GetPressedKeys();

            // check for letters
            foreach (Keys key in pressedKeys)
            {
                System.Console.Write(key);
            }
            System.Console.WriteLine();
            if (!keyHit && pressedKeys.Length > 0)
            {
                CurrentLetterInt = ValidateKeys(keyboardState.GetPressedKeys());
            }
            else
            {
                CurrentLetterInt = 0;
            }

        }


        #endregion


        #region Networking Methods


        /// <summary>
        /// Serialize the object out to a packet.
        /// </summary>
        /// <param name="packetWriter">The packet to write to.</param>
        public void Serialize(PacketWriter packetWriter)
        {
            // safety-check the parameters, as they must be valid
            if (packetWriter == null)
            {
                throw new ArgumentNullException("packetWriter");
            }

            packetWriter.Write((int)World.PacketTypes.PlayerInput);

            packetWriter.Write(LeftStick);
            packetWriter.Write(Movement);
            packetWriter.Write(RequestForHelp);
            packetWriter.Write(CurrentLetterInt);
        }


        #endregion
    }
}
