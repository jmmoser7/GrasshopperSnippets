using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class RevitComponent : BaseSnippetComponent
    {
        public RevitComponent() : base("Revit Snippets", "RvtSnips", "Snippets for Revit", "Templates", "Interoperability") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Revit");
        protected override Bitmap ComponentIcon => SnippetBadges.Revit;
        protected override Guid ComponentId => new Guid("34567890-abcd-ef12-3456-7890abcdef12");
    }
}

