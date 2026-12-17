using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class EddyComponent : BaseSnippetComponent
    {
        public EddyComponent() : base("Eddy Snippets", "EddySnips", "Snippets for Eddy", "Templates", "Climate") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Eddy");
        protected override Bitmap ComponentIcon => SnippetBadges.Eddy;
        protected override Guid ComponentId => new Guid("c3d4e5f6-7890-1234-5678-90abcdef1234");
    }
}

