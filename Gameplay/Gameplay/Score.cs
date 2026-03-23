using System;
using System.Collections.Generic;
using System.Text;

namespace TypingDefense
{
    public class Score : IComparable<Score>
    {
        private String playerName;

        public String PlayerName
        {
            get { return playerName; }
            set { playerName = value; }
        }

        private float score;

        public float ScoreValue
        {
            get { return score; }
            set { score = value; }
        }

        public Score() { }

        public Score(String name, float score)
        {
            this.ScoreValue = score;
            this.PlayerName = name;
        }

        #region IComparable<Score> Member

        public int CompareTo(Score other)
        {
            // sort decending
            if (this.ScoreValue == other.ScoreValue)
            { // sort by name if the score is the same
                return this.PlayerName.CompareTo(other.PlayerName);
            }
            else
            {
                return this.ScoreValue.CompareTo(other.ScoreValue) * -1;
            }
        }

        public override string ToString()
        {
            return this.PlayerName + " - " + this.ScoreValue;
        }

        #endregion
    }
}
