using System;
using System.Drawing;
using System.IO;

namespace GrasshopperSnipets.GH_Components
{
    public class CSharpSnippetComponent : BaseSnippetComponent
    {
        public CSharpSnippetComponent() : base("C# Snippets", "CSSnips", "Snippets for C# Scripts", "Templates", "Coding") { }
        protected override string TemplatePath => Path.Combine(SnippetLibrary.Root, "C#");
        protected override Bitmap ComponentIcon => SnippetBadges.CSharp;
        protected override Guid ComponentId => new Guid("5B4C3D2E-1F0A-9B8C-7D6E-5F4A3B2C1D0E");
    }
}
