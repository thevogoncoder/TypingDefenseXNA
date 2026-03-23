using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;

namespace TypingDefense
{
    public class WordGenerator 
    {
        private static WordGenerator generator = new WordGenerator();
        public static WordGenerator Instance
        {
            get { return generator; }
        }

        private static readonly int Lists = 7;

        private static List<AbstractWord>[] standardWords = new List<AbstractWord>[Lists];
        private static List<AbstractWord>[] customWords = new List<AbstractWord>[Lists];

        /// <summary>
        /// Load all of the static graphics content for this class.
        /// </summary>
        /// <param name="contentManager">The content manager to load with.</param>
        public static void LoadContent(ContentManager contentManager)
        {
            // safety-check the parameters
            if (contentManager == null)
            {
                throw new ArgumentNullException("contentManager");
            }

            // load the words
            for (int i = 0; i < Lists; i++)
            {
                standardWords[i] = contentManager.Load<List<AbstractWord>>("Words/sp_lvl" + (i + 1) + "_words");
                customWords[i] = contentManager.Load<List<AbstractWord>>("Words/sp_lvl" + (i + 1) + "_customwords");
            }
        }

        /// <summary>
        /// Generates a word owned by the world player
        /// </summary>
        /// <returns>the generated word</returns>
        public static Word GenerateRandomWord()
        {
            return GenerateRandomWord(World.WorldPlayer);
        }

        /// <summary>
        /// Generates a word
        /// </summary>
        /// <param name="owner"></param>
        /// <returns>the generated word</returns>
        public static Word GenerateRandomWord(Player owner)
        {
            return GenerateRandomWord(owner, owner.Gamefield.Level);
        }

        public static Word GenerateRandomWord(Player owner, int level)
        {
            if (level <= 0 || level > Lists)
                level = 1;

            float p = RandomMath.RandomBetween(0, 1);
            float p2 = RandomMath.RandomBetween(0, 1);
            float p3 = RandomMath.RandomBetween(0, 1);

            Word word = null;

            if (p < 0.1)
            {
                // 10% chance to generate custom word
                word = new Word(owner,customWords[level - 1][RandomMath.Random.Next(0, customWords[level - 1].Count)]);
            }
            else
            {
                // 90% chance to generate standard word
                word = new Word(owner,standardWords[level - 1][RandomMath.Random.Next(0, standardWords[level - 1].Count)]);
            }

            if (p2 < 0.1)
            {
                // 10% chance to l33tify the word with a leetness of 10%*LEVEL
                word.Text = Leetificator.leetify(word.Text, 0.1f * level);
            }

            if (p3 < 0.1)
            {
                // 10% chance to make the first letter uppercase
                // word.Text = Leetificator.upperfy(word.Text, 0, true);
                // Da hat's noch was mit der nativen Char.ToUpper(char c) methode. Die hängt immer \0\0 an
            }
            else if (p3 > 0.05)
            {
                // 5% chance to make all letters uppercase (well, some of them)
                // word.Text = Leetificator.upperfy(word.Text, 0.1f * level);
                // Da hat's noch was mit der nativen Char.ToUpper(char c) methode. Die hängt immer \0\0 an
            }

            return word;
        }
    }
}