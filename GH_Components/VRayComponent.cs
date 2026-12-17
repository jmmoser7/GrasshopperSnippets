using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class VRayComponent : BaseSnippetComponent
    {
        public VRayComponent() : base("V-Ray Snippets", "VRSnips", "Snippets for V-Ray", "Templates", "Visualization") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "V_Ray");
        protected override Bitmap ComponentIcon => SnippetBadges.VRay;
        protected override Guid ComponentId => new Guid("56789012-3456-7890-abcd-ef1234567890");
    }
}

