#region File Description
//-----------------------------------------------------------------------------
// LobbyScreen.cs
//
// Microsoft XNA Community Game Platform
// Copyright (C) Microsoft Corporation. All rights reserved.
//-----------------------------------------------------------------------------
#endregion

#region Using Statements
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Net;
#endregion

namespace TypingDefense
{
    /// <summary>
    /// The lobby screen is shows the players in the game, outside the gameplay.
    /// </summary>
    public class SingleplayerLobbyScreen : LobbyScreen
    {
        #region Constants

        private const string story = "---EMERGENCY MISSION BRIEFING 2045-12-24---\n" +
            "Commander!\n" +
            "Earth is under attack! Again!\n" +
            "\n" +
            "The evil emperor Lord QWERTY from Dimension X wants to enslave all humans. We can't let that happen!\n" +
            "Lord QWERTYs army consists out of the most evil words in the universe. They already destroyed the whole\n" +
            "Republic fleet, including our precious Death Star! Even a secret operation through the Stargate was\n"+
            "without success. We lost all of SG1...\n" +
            "But there is still hope: Our scientists have completed an experimental space cruiser, the Andromeda Assembled.\n" +
            "Its new (and untested) very super advanced weapon systems should be capable of destroying those wordy bastards\n" +
            "once and for all! And since you are the most experienced captain, it will be your honor to take command!\n" +
            "You are our last hope, Commander! Wish you luck and merry X-Mas...\n" +
            "\n\n" +
            "P.S.: Any typos in this mission briefing are there to protest against China's actions against Tibet.";

        private const float letterScale = 0.9f;

        private const float maxLetterTimer = 0.04f;

        private const string typingSymbol = "|";

        #endregion


        #region Gameplay Data

        private Rectangle storyArea = Rectangle.Empty;

        private Vector2 textArea = Vector2.Zero;

        private float letterTimer;

        private int current;
        private int Current
        {
            get
            {
                    return current;
            }
            set
            {
                if (value >= 0)
                {
                    if (value <= story.Length)
                        current = value;
                    else
                        current = story.Length;
                }
                else
                {
                    value = 0;
                }

            }
        }

        private bool Finished
        {
            get { return this.Current >= story.Length; }
        }

        #endregion


        #region Networking Data


        #endregion


        #region Initialization


        /// <summary>
        /// Constructs a new LobbyScreen object.
        /// </summary>
        public SingleplayerLobbyScreen(NetworkSession networkSession)
            : base(networkSession)
        {
            
        }


        /// <summary>
        /// Load graphics content for the game.
        /// </summary>
        public override void LoadContent()
        {
            base.LoadContent();
        }


        #endregion


        #region Updating Methods


        /// <summary>
        /// Updates the lobby. This method checks the GameScreen.IsActive
        /// property, so the game will stop updating when the pause menu is active,
        /// or if you tab away to a different application.
        /// </summary>
        public override void Update(Microsoft.Xna.Framework.GameTime gameTime,
            bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
            
            MenuEntries[0] = "Press X to start the game";
        }


        /// <summary>
        /// Lets the game respond to player input. Unlike the Update method,
        /// this will only be called when the gameplay screen is active.
        /// </summary>
        public override void HandleInput(InputState input)
        {
            base.HandleInput(input);
        }


        /// <summary>
        /// Responds to user menu selections.
        /// </summary>
        protected override void OnSelectEntry(int entryIndex) { }


        /// <summary>
        /// Exit this screen.
        /// </summary>
        public override void ExitScreen()
        {
            base.ExitScreen();
        }


        #endregion


        #region Drawing Methods


        /// <summary>
        /// Draw the lobby screen.
        /// </summary>
        /// <param name="gameTime"></param>
        public override void Draw(Microsoft.Xna.Framework.GameTime gameTime)
        {
            base.Draw(gameTime);
            ScreenManager.SpriteBatch.Begin();

            if(storyArea == Rectangle.Empty)
                storyArea = new Rectangle(ScreenManager.TitleSafeArea.X, ScreenManager.TitleSafeArea.Y, ScreenManager.TitleSafeArea.Width, ScreenManager.TitleSafeArea.Height /3 *2);

            if (textArea == Vector2.Zero)
                textArea = new Vector2(storyArea.X + 10, storyArea.Y + 10);

            ScreenManager.SpriteBatch.Draw(new Texture2D(ScreenManager.GraphicsDevice, 100, 100, 0, TextureUsage.Linear, SurfaceFormat.Single), storyArea , new Color(0,0,0,200));
            
            // as long at the text isnt finished, add a new letter when the timer went to 0
            if (!this.Finished)
            {
                if (letterTimer > 0)
                {
                    letterTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                }
                else
                {
                    letterTimer = maxLetterTimer;
                    // only play the sound each second letter, because it doesn't sound good otherwise
                    if (this.Current % 2 == 0)
                    {
                        AudioManager.PlayCue("typing");
                    }
                    this.Current++;
                }
            }

            ScreenManager.SpriteBatch.DrawString(ScreenManager.Font, story.Substring(0, this.Current) + (this.Finished ? String.Empty :typingSymbol), textArea, Color.LightCoral, 0f, Vector2.Zero, letterScale, SpriteEffects.None, 0f);

            ScreenManager.SpriteBatch.End();
        }



        /// <summary>
        /// When the user cancels the main menu, ask if they want to exit the sample.
        /// </summary>
        protected override void OnCancel()
        {
            base.OnCancel();
        }


        #endregion
    }
}
