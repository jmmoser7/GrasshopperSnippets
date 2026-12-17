using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class HeronComponent : BaseSnippetComponent
    {
        public HeronComponent() : base("Heron Snippets", "HeronSnips", "Snippets for Heron", "Templates", "GIS") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Heron");
        protected override Bitmap ComponentIcon => SnippetBadges.Heron;
        protected override Guid ComponentId => new Guid("e5f67890-1234-5678-90ab-cdef12345678");
    }
}

