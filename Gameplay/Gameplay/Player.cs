#region File Description
//-----------------------------------------------------------------------------
// PlayerData.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Input;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// Data for each player in a network session.
    /// </summary>
    public class Player
    {
        #region Graphics Data

        // TODO initial viewpoint
        private Vector2 position;
        public Vector2 Position
        {
            get { return position; }
            set { position = value; }
        }

        private Rectangle scrollableArea;
        // TODO not used right now
        public Rectangle ScrollableArea
        {
            get { return scrollableArea; }
            set { scrollableArea = value; }
        }

        // TODO hardcoded
        public Rectangle View
        {
            get
            {
                return new Rectangle((int)this.Position.X - 1000, (int)this.Position.Y - 1000, 2000, 2000);
            }
        }

        #endregion

        #region Gameplay Data

        /// <summary>
        /// The current player input for the ship.
        /// </summary>
        private PlayerInput playerInput;
        public PlayerInput PlayerInput
        {
            get { return playerInput; }
            set { playerInput = value; }
        }

        public bool HasLost
        {
            get
            {
                if (this.Gamefield != null && this.Gamefield.MotherShip != null)
                    return this.Gamefield.MotherShip.Destroyed;
                else return false;
            }
        }

        public bool HasWon
        {
            get
            {
                if (this.Score >= this.Gamefield.WinningScore)
                    return true;
                else return false;
            }
        }

        private float score;
        public float Score
        {
            get { return score; }
            set { score = value; }
        }
	
	

        private bool helpReceived = false;
        private int previousKey = 0;


        /// <summary>
        /// The color of the overlay portion of the ship.
        /// </summary>
        private byte playerColorIndex = 0;
        public byte PlayerColorIndex
        {
            get { return playerColorIndex; }
            set
            {
                if ((value < 0) || (value >= PlayerColors.Length))
                {
                    throw new ArgumentOutOfRangeException("playerColorIndex");
                }
                playerColorIndex = value;
            }
        }

        public Color PlayerColor
        {
            get { return PlayerColors[this.PlayerColorIndex]; }
        }

        private Gamefield gameField;
        public Gamefield Gamefield
        {
            get { return gameField; }
            set { gameField = value; }
        }


        #endregion

        #region Initialization Methods

        /// <summary>
        /// DO NOT USE only for world player
        /// </summary>
        public Player()
        {
            this.PlayerColorIndex = 0;
        }

        private String name;
        public String Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Constructs a PlayerData object.
        /// </summary>
        public Player(byte colorIndex)
        {
            this.PlayerColorIndex = colorIndex;
            Initialize();
        }

        public void Initialize()
        {
            this.Gamefield = new Gamefield(this, new Rectangle(World.dimensions.X + World.barrierSize, World.dimensions.Y + World.barrierSize, World.dimensions.Width - World.barrierSize, World.dimensions.Height - World.barrierSize), new Vector2(-1, 0));
            this.Position = new Vector2(this.Gamefield.Position.X, this.Gamefield.Position.Y + this.Gamefield.Rectangle.Height /2);
            this.PlayerInput = PlayerInput.Empty;
        }

        #endregion

        #region Networking Methods


        /// <summary>
        /// Deserialize from the packet into the current object.
        /// </summary>
        /// <param name="packetReader">The packet reader that has the data.</param>
        public void Deserialize(PacketReader packetReader)
        {
            // safety-check the parameter, as it must be valid.
            if (packetReader == null)
            {
                throw new ArgumentNullException("packetReader");
            }

            PlayerColorIndex = packetReader.ReadByte();
        }


        /// <summary>
        /// Serialize the current object to a packet.
        /// </summary>
        /// <param name="packetWriter">The packet writer that receives the data.</param>
        public void Serialize(PacketWriter packetWriter)
        {
            // safety-check the parameter, as it must be valid.
            if (packetWriter == null)
            {
                throw new ArgumentNullException("packetWriter");
            }

            packetWriter.Write(PlayerColorIndex);
        }


        #endregion

        #region Static Graphics Data

        /// <summary>
        /// The colors used for each player.
        /// </summary>
        public static readonly Color[] PlayerColors = 
            {
                Color.White,
                Color.Lime,      Color.CornflowerBlue, Color.Fuchsia,
                Color.Red,       Color.LightSeaGreen,  Color.LightGray,
                Color.Gold,      Color.ForestGreen,    Color.Beige, 
                Color.LightPink, Color.Lavender,       Color.OrangeRed, 
                Color.Plum,      Color.Tan,            Color.YellowGreen,
                Color.Azure,     Color.Aqua,           Color.Salmon
            };

        #endregion

        #region Updating Methods

        /// <summary>
        /// Update the ship.
        /// </summary>
        /// <param name="elapsedTime">The amount of elapsed time, in seconds.</param>
        public void Update(float elapsedTime)
        {
            // TODO scrolling speed hardcoded
            int border = 0;
            int scrollSpeed = 10;
            //Vector2 delta = new Vector2(this.PlayerInput.Movement.X * scrollSpeed, this.PlayerInput.Movement.Y * -1 * scrollSpeed);
            Vector2 delta = new Vector2(this.PlayerInput.Movement.X * scrollSpeed, 0);

            if ((this.Position.X + delta.X) > (World.dimensions.X - border) && (this.Position.X + delta.X) < (World.dimensions.X + World.dimensions.Width + border) &&
                (this.Position.Y + delta.Y) > (World.dimensions.Y - border) && (this.Position.Y + delta.Y) < (World.dimensions.Y + World.dimensions.Height + border))
            {
                this.Position += delta;
            }

            if (this.PlayerInput.RequestForHelp && !helpReceived)
            {
                //this.Gamefield.Shooter.AddWord(WordGenerator.GenerateRandomWord(World.WorldPlayer, this.Gamefield.Level));
                this.Gamefield.MotherShip.AddPowerUp(PowerUps.AutoTurrent);
                helpReceived = true;
            }
            else if (!this.PlayerInput.RequestForHelp && helpReceived)
            {
                helpReceived = false;
            }

            if (this.playerInput.CurrentLetterInt > 0 && this.previousKey != this.playerInput.CurrentLetterInt)
            {
                this.Gamefield.Shooter.CurrentKey = Convert.ToChar(this.playerInput.CurrentLetterInt);
                this.Gamefield.Shooter.KeyHit = true;
                this.previousKey = this.playerInput.CurrentLetterInt;
            }
            else if (this.playerInput.CurrentLetterInt == (int)Keys.Back) // backspace -> reset the current substring
            {
                this.Gamefield.Shooter.ResetCurrentSubstring();
                this.previousKey = 0;
            }
            else if (this.playerInput.CurrentLetterInt == 0)
            {
                this.Gamefield.Shooter.KeyHit = false;
                this.previousKey = 0;
            }
            else
            {
                this.Gamefield.Shooter.KeyHit = false;
            }
        }


        #endregion

        #region Static Graphics Methods

        /// <summary>
        /// Determines if a color index is unique.
        /// </summary>
        /// <param name="networkGamer">The gamer with the color index.</param>
        /// <param name="networkSession">The session the player belongs to.</param>
        /// <returns>If true, the gamer has a unique color ID.</returns>
        public static bool HasUniqueColorIndex(NetworkGamer networkGamer,
            NetworkSession networkSession)
        {
            // safety-check the parameters
            if (networkGamer == null)
            {
                throw new ArgumentNullException("networkGamer");
            }
            if (networkSession == null)
            {
                throw new ArgumentNullException("networkSession");
            }
            Player playerData = networkGamer.Tag as Player;
            if (playerData == null)
            {
                throw new ArgumentNullException("networkGamer.Tag as PlayerData");
            }

            // search for a match
            foreach (NetworkGamer gamer in networkSession.AllGamers)
            {
                if (gamer == networkGamer)
                {
                    continue;
                }
                Player gamerData = gamer.Tag as Player;
                if ((gamerData != null) &&
                    (gamerData.PlayerColorIndex == playerData.PlayerColorIndex))
                {
                    return false;
                }
            }

            return true;
        }


        /// <summary>
        /// Find the next unique color index among the players.
        /// </summary>
        /// <param name="currentColorIndex">The current color index.</param>
        /// <param name="networkSession">The network session.</param>
        /// <returns>The next unique color index.</returns>
        public static byte GetNextUniqueColorIndex(byte currentColorIndex,
            NetworkSession networkSession)
        {
            // safety-check the parameters
            if ((currentColorIndex < 0) || (currentColorIndex >= PlayerColors.Length))
            {
                throw new ArgumentOutOfRangeException("currentColorIndex");
            }
            if (networkSession == null)
            {
                throw new ArgumentNullException("networkSession");
            }
            if (networkSession.AllGamers.Count > PlayerColors.Length)
            {
                throw new InvalidOperationException(
                    "There are more gamers than there are colors.");
            }

            // if there are as many gamers as there are colors, then we can't change
            if (networkSession.AllGamers.Count == PlayerColors.Length)
            {
                return currentColorIndex;
            }

            bool colorFound;
            byte newColorIndex = currentColorIndex;
            do
            {
                newColorIndex++;
                if (newColorIndex >= PlayerColors.Length)
                {
                    newColorIndex = 0;
                }
                colorFound = false;
                foreach (NetworkGamer networkGamer in networkSession.AllGamers)
                {
                    Player playerData = networkGamer.Tag as Player;
                    if ((playerData != null) && (playerData.PlayerColorIndex == newColorIndex))
                    {
                        colorFound = true;
                        break;
                    }
                }
            }
            while (colorFound && (newColorIndex != currentColorIndex));

            return newColorIndex;
        }


        /// <summary>
        /// Find the previous unique color index among the players.
        /// </summary>
        /// <param name="currentColorIndex">The current color index.</param>
        /// <param name="networkSession">The network session..</param>
        /// <returns>The previous unique color index.</returns>
        public static byte GetPreviousUniqueColorIndex(byte currentColorIndex,
            NetworkSession networkSession)
        {
            // safety-check the parameters
            if ((currentColorIndex < 0) || (currentColorIndex >= PlayerColors.Length))
            {
                throw new ArgumentOutOfRangeException("currentColorIndex");
            }
            if (networkSession == null)
            {
                throw new ArgumentNullException("networkSession");
            }
            if (networkSession.AllGamers.Count > PlayerColors.Length)
            {
                throw new InvalidOperationException(
                    "There are more gamers than there are colors.");
            }

            // if there are as many gamers as there are colors, then we can't change
            if (networkSession.AllGamers.Count == PlayerColors.Length)
            {
                return currentColorIndex;
            }

            bool colorFound;
            byte newColorIndex = currentColorIndex;
            do
            {
                if (newColorIndex == 0)
                {
                    newColorIndex = (byte)(PlayerColors.Length - 1);
                }
                else
                {
                    newColorIndex--;
                }
                colorFound = false;
                foreach (NetworkGamer networkGamer in networkSession.AllGamers)
                {
                    Player playerData = networkGamer.Tag as Player;
                    if ((playerData != null) && (playerData.PlayerColorIndex == newColorIndex))
                    {
                        colorFound = true;
                        break;
                    }
                }
            }
            while (colorFound && (newColorIndex != currentColorIndex));

            return newColorIndex;
        }

        #endregion
    }
}
