using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class HoneyBeeComponent : BaseSnippetComponent
    {
        public HoneyBeeComponent() : base("HoneyBee Snippets", "HBSnips", "Snippets for HoneyBee", "Templates", "Climate") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "HoneyBee");
        protected override Bitmap ComponentIcon => SnippetBadges.HoneyBee;
        protected override Guid ComponentId => new Guid("f6789012-3456-7890-abcd-ef1234567890");
    }
}

