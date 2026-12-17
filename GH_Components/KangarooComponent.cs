using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class KangarooComponent : BaseSnippetComponent
    {
        public KangarooComponent() : base("Kangaroo Snippets", "KrooSnips", "Snippets for Kangaroo", "Templates", "Physics") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Kangaroo");
        protected override Bitmap ComponentIcon => SnippetBadges.Kangaroo;
        protected override Guid ComponentId => new Guid("89012345-6789-0abc-def1-234567890abc");
    }
}

