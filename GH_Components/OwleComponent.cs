using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class OwleComponent : BaseSnippetComponent
    {
        public OwleComponent() : base("Owle Snippets", "OwleSnips", "Snippets for Owle", "Templates", "AI/ML") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Owel"); // Fixed spelling to match folder
        protected override Bitmap ComponentIcon => SnippetBadges.Owle;
        protected override Guid ComponentId => new Guid("23456789-0abc-def1-2345-67890abcdef1");
    }
}

