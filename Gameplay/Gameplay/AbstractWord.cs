using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;

namespace TypingDefense
{
    public class AbstractWord
    {
        private float speed;

        public float Speed
        {
            get { return speed; }
            set { speed = value; }
        }

        private String text;

        public String Text
        {
            get { return text; }
            set { text = value; }
        }

        private int cost;

        public int Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        private float damage;

        public float Damage
        {
            get { return damage; }
            set { damage = value; }
        }
	
	
    }

    /// <summary>
    /// This class will be instantiated by the XNA Framework Content
    /// Pipeline to read the specified data type from binary .xnb format.
    /// 
    /// Unlike the other Content Pipeline support classes, this should
    /// be a part of your main game project, and not the Content Pipeline
    /// Extension Library project.
    /// </summary>
    public class AbstractWordContentReader : ContentTypeReader<AbstractWord>
    {
        protected override AbstractWord Read(ContentReader input, AbstractWord existingInstance)
        {
            AbstractWord word = new AbstractWord();

            word.Text = input.ReadString();
            word.Speed = input.ReadSingle();
            word.Cost = input.ReadInt32();
            word.Damage = input.ReadSingle();

            return word;
        }
    }
}
