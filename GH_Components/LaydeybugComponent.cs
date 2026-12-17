using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class LaydeybugComponent : BaseSnippetComponent
    {
        public LaydeybugComponent() : base("Ladybug Snippets", "LBSnips", "Snippets for Ladybug", "Templates", "Climate") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Laydebug"); // Fixed spelling to match folder
        protected override Bitmap ComponentIcon => SnippetBadges.Ladybug;
        protected override Guid ComponentId => new Guid("01234567-890a-bcde-f123-4567890abcde");
    }
}

