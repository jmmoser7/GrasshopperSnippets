using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class CyclopsComponent : BaseSnippetComponent
    {
        public CyclopsComponent() : base("Cyclops Snippets", "CycSnips", "Snippets for Cyclops", "Templates", "Climate") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Cyclops");
        protected override Bitmap ComponentIcon => SnippetBadges.Cyclops;
        protected override Guid ComponentId => new Guid("b2c3d4e5-f678-9012-3456-7890abcdef12");
    }
}

