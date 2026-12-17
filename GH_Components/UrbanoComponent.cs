using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class UrbanoComponent : BaseSnippetComponent
    {
        public UrbanoComponent() : base("Urbano Snippets", "UrbSnips", "Snippets for Urbano", "Templates", "GIS") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Urbano");
        protected override Bitmap ComponentIcon => SnippetBadges.Urbano;
        protected override Guid ComponentId => new Guid("4567890a-bcde-f123-4567-890abcdef123");
    }
}

