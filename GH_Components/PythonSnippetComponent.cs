using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class PythonSnippetComponent : BaseSnippetComponent
    {
        public PythonSnippetComponent() : base("Python Snippets", "PySnips", "Snippets for Python Scripts", "Templates", "Coding") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "Python");
        protected override Bitmap ComponentIcon => SnippetBadges.Python;
        protected override Guid ComponentId => new Guid("4A3B2C1D-0E9F-8A7B-6C5D-4E3F2A1B0C9D");
    }
}
