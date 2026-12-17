using System;
using System.Drawing;
using Grasshopper.Kernel;
using GrasshopperSnipets.GUI;
using GrasshopperSnipets.UIWidgets;

namespace GrasshopperSnipets.GH_Components
{
    public sealed class LibraryBrowserComponent : GH_ExtendableComponent
    {
        public LibraryBrowserComponent() : base("Browse Snippets", "Browse",
            "Search all folders and insert a snippet beside this component.", "Templates", "General") { }

        // Reuse the former Custom Snippets ID so saved definitions can still be opened.
        public override Guid ComponentGuid => new("b16b4562-c434-4211-9426-319973216573");
        protected override Bitmap Icon => SnippetBadges.Browse;

        protected override void RegisterInputParams(GH_InputParamManager pManager) { }
        protected override void RegisterOutputParams(GH_OutputParamManager pManager) { }
        protected override void SolveInstance(IGH_DataAccess DA) { }

        protected override void Setup(GH_ExtendableComponentAttributes attr)
        {
            var menu = new GH_ExtendableMenu(0, "Templates") { ShowHeader = false };
            var panel = new MenuPanel(0, "file_panel");
            var button = new MenuButton(0, "browse", "Browse snippets…");
            button.ButtonClicked += (_, _) => SnippetMenu.Browse(OnPingDocument(),
                new PointF(Attributes.Bounds.Right + 100, Attributes.Bounds.Top));
            panel.AddControl(button);
            menu.AddControl(panel);
            menu.Expand();
            attr.AddMenu(menu);
        }
    }
}
