using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace TypingDefense
{


    class Leetificator
    {
        /// <summary>
        /// Leetifies a given word.
        ///     Steps are: 10%, 20%, 30%, 40%, 50%, 60% (replacing chars [e, i, o, a, t, s] to [3, 1, 0, 4, 7, $])
        ///     Steps > 60% only increase the probability of char replacement!
        /// </summary>
        /// <param name="word">the word</param>
        /// <param name="leetness">percent of leetness, from 0 to 1. defines which chars to replace (and the probability of the replacement)</param>
        /// <returns>a leetified word (ex. input leet ==> 1337 output)</returns>
        public static String leetify(String word, float leetness)
        {
            if (leetness < 0 || leetness > 1)
            {
                throw new Exception("leetness out of range (0 - 1, was " + leetness + ")");
            }

            int i = 0;
            char[] c2 = new Char[word.Length];

            Random random = new Random();

            // Replace it char-wise to get the desired effect
            foreach (char c in word.ToCharArray(0, word.Length)) {
                c2[i] = c;
                
                // Replace every char only with a certain probability p
                // The higher the leetness, the higher the propability p
                float p = (float)random.Next(100) / 100f;
                
                if (leetness >= 0.1 && p/4 < leetness && c == 'e')
                    c2[i] = '3';
                if (leetness >= 0.2 && p/2 < leetness && c == 'i')
                    c2[i] = '1';
                if (leetness >= 0.3 && p < leetness && c == 'o')
                    c2[i] = '0';
                if (leetness >= 0.4 && p < leetness && c == 'a')
                    c2[i] = '4';
                if (leetness >= 0.5 && p < leetness && c == 't')
                    c2[i] = '7';
                if (leetness == 0.6 && p < leetness && c == 's')
                    c2[i] = '$';
                i++;
            }

            return new String(c2);

        }

        public static String upperfy(String word, float leetness)
        {
            return upperfy(word, leetness, false);
        }

        public static String upperfy(String word, float leetness, bool onlyFirst)
        {
            if (leetness < 0 || leetness > 1)
            {
                throw new Exception("leetness out of range (0 - 1, was " + leetness + ")");
            }

            int i = 0;
            char[] c2 = new Char[word.Length];

            Random random = new Random();

            // Replace it char-wise to get the desired effect
            foreach (char c in word.ToCharArray(0, word.Length))
            {
                c2[i] = c;

                if (onlyFirst && Char.IsLetter(c)) // if onlyfirst, convert the first letter with 100% propability
                    c2[i] = Char.ToUpper(c);

                // Replace every char only with a certain probability p
                // The higher the leetness, the higher the propability p
                float p = (float)random.Next(100) / 100f;

                if (!onlyFirst && p < leetness && Char.IsLetter(c))
                    c2[i] = Char.ToUpper(c);
            }

            return new String(c2);

        }

    }
}
