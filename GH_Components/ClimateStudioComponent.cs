using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class ClimateStudioComponent : BaseSnippetComponent
    {
        public ClimateStudioComponent() : base("ClimateStudio Snippets", "CSSnips", "Snippets for ClimateStudio", "Templates", "Climate") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "ClimateStudio");
        protected override Bitmap ComponentIcon => SnippetBadges.ClimateStudio;
        protected override Guid ComponentId => new Guid("a1b2c3d4-e5f6-7890-1234-567890abcdef");
    }
}

