using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Grasshopper.Kernel;
using GrasshopperSnipets.UIWidgets;

namespace GrasshopperSnipets.GH_Components
{
    public class GrasshopperSnipets : BaseSnippetComponent
    {
        public GrasshopperSnipets()
          : base("Grasshopper Snippets", "ghs",
            "Snippets for native Grasshopper components",
            "Templates", "General")
        {
        }

        protected override string TemplatePath
        {
            get
            {
                string root = SnippetLibrary.Root;
                string category = Path.Combine(root, "Grasshopper");
                return Directory.Exists(category) ? category : root;
            }
        }
        protected override Bitmap ComponentIcon => SnippetBadges.Grasshopper;
        protected override Guid ComponentId => new Guid("2c4bfbe6-4139-4397-be4c-a47f437ce0f2");
    }
}
