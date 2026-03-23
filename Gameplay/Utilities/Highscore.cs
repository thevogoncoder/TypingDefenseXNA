using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Xml;
using System.Xml.XPath;

namespace TypingDefense
{
    public class Highscore
    {
        private SortedList<Score, Score> scores;

        public List<Score> Scores
        {
            get
            {
                List<Score> list = new List<Score>();
                list.AddRange(scores.Values);
                return list;
            }
        }

        public Highscore(String pathToXML)
        {
            scores = new SortedList<Score, Score>();
            XmlDocument highscores = new XmlDocument();

            try
            {
                XmlTextReader reader = new XmlTextReader(pathToXML);
                highscores.Load(reader);

                XmlElement root = highscores.DocumentElement;

                // build sortedList
                foreach (XmlNode node in root.ChildNodes)
                {
                    Score score = new Score();
                    score.PlayerName = node.Attributes["Playername"].Value;
                    score.ScoreValue = Convert.ToInt32(node.InnerText);
                    scores.Add(score, score);
                }
                reader.Close();
            }
            catch (Exception) // if there's a problem generate standard entries
            {
                for (int i = 0; i < 10; i++)
                {
                    Score score = new Score("Typer", 100 * i);
                    scores.Add(score, score);
                }
            }
        }

        public void Add(Score score)
        {
            scores.RemoveAt(scores.Count - 1); // remove last element
            try
            {
                scores.Add(score, score); // add new element
            }
            catch (ArgumentException)
            {
                //do nothing if the exact same element is already in list
            }
        }

        public void WriteToFile(String pathToXML)
        {
            XmlDocument highscores = new XmlDocument();
            XmlTextWriter writer = new XmlTextWriter(pathToXML, Encoding.UTF8);
            writer.Formatting = Formatting.Indented;

            XmlElement root = highscores.CreateElement("Highscores");

            foreach (KeyValuePair<Score, Score> elem in scores)
            {
                // New XML Element Created
                XmlElement highscoreEntry = highscores.CreateElement("Highscore");

                // New Attribute Created
                XmlAttribute highscoreAttr = highscores.CreateAttribute("Playername");

                // Value given for the new attribute
                highscoreAttr.Value = elem.Value.PlayerName;

                // Attach the attribute to the XML element
                highscoreEntry.SetAttributeNode(highscoreAttr);

                // Value given for the first element
                highscoreEntry.InnerText = elem.Value.ScoreValue.ToString();

                // Append the newly created element as a child element
                root.AppendChild(highscoreEntry);
            }
            highscores.AppendChild(root);
            // XML Document Saved
            highscores.Save(writer);
            writer.Close();
        }

        //public void Write()
        //{
        //    XmlTextWriter writer = new XmlTextWriter(highscores.
        //    highscores.
        //}

        //private HighscoreDataSet highscores;

        //public Highscore(String pathToSource)
        //{
        //    highscores = new HighscoreDataSet();
        //    highscores.ReadXml(pathToSource);
        //}

        //public List<Score> GetHighscores()
        //{
        //    List<Score> scores = new List<Score>();
        //    for (int i = 0; i < highscores.Highscore.Count; i++)
        //    {
        //        HighscoreDataSet.HighscoreRow row = highscores.Highscore.FindByHighscoreID(i);
        //        scores.Add(new Score(row.Name, row.Score));
        //    }
        //    return scores;
        //}

        //public void Update()
        //{
        //    highscores.AcceptChanges();
        //}

        //public void Add(Score score)
        //{
        //    int count = highscores.Highscore.Rows.Count;
        //    if (count > 0 && (int)highscores.Highscore.Rows[count - 1][highscores.Highscore.ScoreColumn] > (int)score.ScoreValue) // do nothing if last score > newScore
        //    {
        //        for (int i = 0; i < count; i++)
        //        {
        //            if ((int)highscores.Highscore.Rows[count - 1 - i][highscores.Highscore.ScoreColumn] < (int)score.ScoreValue)
        //            {
        //                continue;
        //            }
        //            else
        //            {
        //                highscores.Highscore.RemoveHighscoreRow(highscores.Highscore.FindByHighscoreID(i));
        //                highscores.Highscore.AddHighscoreRow(i - 1, score.PlayerName, (int)score.ScoreValue);
        //            }
        //        }
        //    }
        //    highscores.Highscore.AcceptChanges();
        //}
    }
}
