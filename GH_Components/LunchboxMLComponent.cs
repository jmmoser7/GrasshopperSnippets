using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class LunchboxMLComponent : BaseSnippetComponent
    {
        public LunchboxMLComponent() : base("LunchboxML Snippets", "LbMLSnips", "Snippets for LunchboxML", "Templates", "AI/ML") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "LunchboxML");
        protected override Bitmap ComponentIcon => SnippetBadges.LunchboxML;
        protected override Guid ComponentId => new Guid("12345678-90ab-cdef-1234-567890abcdef");
    }
}

