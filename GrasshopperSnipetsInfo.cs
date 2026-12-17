using System;
using System.Drawing;
using Grasshopper.Kernel;
using GrasshopperSnipets.GH_Components;

namespace GrasshopperSnipets
{
    public class GrasshopperSnipetsInfo : GH_AssemblyInfo
    {
        internal static readonly Guid LibraryId = new("f36f5062-6d42-4cea-80c0-218e5645b634");
        public override Guid Id => LibraryId;
        public override string Name => "Grasshopper Snippets";
        public override Bitmap Icon => SnippetBadges.Browse;
        public override string Description => "Browse and insert local Grasshopper definitions in Rhino 9.";
        public override string AuthorName => "GrasshopperSnipets Authors";
        public override string AuthorContact => "";
        public override string AssemblyVersion => GetType().Assembly.GetName().Version.ToString();
    }
}
