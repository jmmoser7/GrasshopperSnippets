using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class FlexHopperComponent : BaseSnippetComponent
    {
        public FlexHopperComponent() : base("FlexHopper Snippets", "FlexSnips", "Snippets for FlexHopper", "Templates", "Physics") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "FlexHopper");
        protected override Bitmap ComponentIcon => SnippetBadges.FlexHopper;
        protected override Guid ComponentId => new Guid("d4e5f678-9012-3456-7890-abcdef123456");
    }
}

