using System;
using System.Drawing;
using System.IO;
using Grasshopper.Kernel;
using GrasshopperSnipets.UIWidgets;

namespace GrasshopperSnipets.GH_Components
{
    // Base class for all snippet components to share logic
    public abstract class BaseSnippetComponent : GH_ExtendableComponent
    {
        private MenuDropDown _fileDropdown;
        protected abstract string TemplatePath { get; }
        protected abstract Bitmap ComponentIcon { get; }
        protected abstract Guid ComponentId { get; }

        public BaseSnippetComponent(string name, string nickname, string description, string category, string subCategory)
          : base(name, nickname, description, category, subCategory)
        {
        }

        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
        }

        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
        }

        protected override void Setup(GH_ExtendableComponentAttributes attr)
        {
            GH_ExtendableMenu menu = new GH_ExtendableMenu(0, "Templates");
            menu.Name = "Templates";
            menu.Collapse();
            menu.ExpandedChanged += OnMenuExpandedChanged;
            attr.AddMenu(menu);

            MenuPanel panel = new MenuPanel(0, "file_panel");
            panel.Header = "Select Template";

            _fileDropdown = new MenuDropDown(0, "file_dropdown", "Select a template file");
            _fileDropdown.Header = "Available Templates";
            _fileDropdown.VisibleItemCount = 14;
            _fileDropdown.ValueChanged += OnFileSelected;
            _fileDropdown.WindowClosed += (s, e) => menu.Collapse();

            panel.AddControl(_fileDropdown);
            menu.AddControl(panel);
        }

        private void OnMenuExpandedChanged(object sender, EventArgs e)
        {
            GH_ExtendableMenu menu = sender as GH_ExtendableMenu;
            if (menu != null && menu.Expanded)
            {
                PopulateDropdown();
                _fileDropdown.ShowWindow();
            }
        }

        private void PopulateDropdown()
        {
            _fileDropdown.Clear();

            string folder = TemplatePath;
            try
            {
                foreach (string file in SnippetLibrary.EnumerateFiles(folder))
                {
                    string label = Path.GetRelativePath(folder, file);
                    _fileDropdown.AddItem(label, label, file);
                }

                if (_fileDropdown.Items.Count == 0)
                    _fileDropdown.AddItem("Empty", $"No snippets in {Path.GetFileName(folder)}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _fileDropdown.AddItem("Error", $"Check the {Path.GetFileName(folder)} folder in Snippets");
            }
        }

        private void OnFileSelected(object sender, EventArgs e)
        {
            if (_fileDropdown.Value < 0 || _fileDropdown.Value >= _fileDropdown.Items.Count)
            {
                return;
            }

            if (_fileDropdown.Items[_fileDropdown.Value].data is string filePath)
                SnippetInserter.InsertTemplate(filePath, OnPingDocument(),
                    new PointF(Attributes.Bounds.Right + 100, Attributes.Bounds.Top));
        }

        protected override void SolveInstance(IGH_DataAccess DA)
        {
        }

        protected override Bitmap Icon => ComponentIcon;
        public override Guid ComponentGuid => ComponentId;
    }
}
