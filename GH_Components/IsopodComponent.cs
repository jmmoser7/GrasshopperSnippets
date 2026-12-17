using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class IsopodComponent : BaseSnippetComponent
    {
        public IsopodComponent() : base("Isopod Snippets", "IsoSnips", "Snippets for Isopod", "Templates", "Geometry") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Isopod");
        protected override Bitmap ComponentIcon => SnippetBadges.Isopod;
        protected override Guid ComponentId => new Guid("78901234-5678-90ab-cdef-1234567890ab");
    }
}

