using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class RhinoComponent : BaseSnippetComponent
    {
        public RhinoComponent() : base("Rhino Snippets", "RhinoSnips", "Snippets for Rhino", "Templates", "General") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Rhino");
        protected override Bitmap ComponentIcon => SnippetBadges.Rhino;
        protected override Guid ComponentId => new Guid("78910111-2131-4151-6171-819202122232");
    }
}

