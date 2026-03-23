using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler;
using TypingDefense;

namespace TypingDefenseContentPipelineExtension
{
    /// <summary>
    /// This class will be instantiated by the XNA Framework Content Pipeline
    /// to write the specified data type into binary .xnb format.
    ///
    /// This should be part of a Content Pipeline Extension Library project.
    /// </summary>
    [ContentTypeWriter]
    public class AbstractWordContentWriter : ContentTypeWriter<AbstractWord>
    {
        protected override void Write(
                ContentWriter output,
                AbstractWord value)
        {
            output.Write(value.Text);
            output.Write(value.Speed);
            output.Write(value.Cost);
            output.Write(value.Damage);
        }

        public override string GetRuntimeReader(
                TargetPlatform targetPlatform)
        {
            return typeof(AbstractWordContentReader).AssemblyQualifiedName;
        }
    }
}
