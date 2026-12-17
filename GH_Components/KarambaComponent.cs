using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class KarambaComponent : BaseSnippetComponent
    {
        public KarambaComponent() : base("Karamba Snippets", "KbaSnips", "Snippets for Karamba", "Templates", "Physics") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Karamba");
        protected override Bitmap ComponentIcon => SnippetBadges.Karamba;
        protected override Guid ComponentId => new Guid("90123456-7890-abcd-ef12-34567890abcd");
    }
}

