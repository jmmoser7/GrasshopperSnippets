using System;
using System.Diagnostics;
using System.Drawing;
using Grasshopper.GUI;
using Grasshopper.GUI.Canvas;
using Grasshopper.Kernel;
using GrasshopperSnipets.UIWidgets;

namespace GrasshopperSnipets.GH_Components
{
    public class LaunchComponent : GH_ExtendableComponent
    {
        private string _path;
        private MenuButton _launchButton;

        public LaunchComponent()
          : base("Launcher", "Launch",
            "Launches a file, folder, or website from a text input.",
            "Templates", "General")
        {
        }

        public override void CreateAttributes()
        {
            m_attributes = new LaunchAttributes(this);
            Setup((GH_ExtendableComponentAttributes)m_attributes);
        }

        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddTextParameter("Path", "P", "Path to file, directory, or URL", GH_ParamAccess.item);
            pManager[0].Optional = true;
        }

        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
        }

        protected override void Setup(GH_ExtendableComponentAttributes attr)
        {
            GH_ExtendableMenu menu = new GH_ExtendableMenu(0, "Launcher");
            menu.Name = "Launcher";
            menu.ShowHeader = false; // Hide the header to make button cover area
            menu.Expand(); 
            attr.AddMenu(menu);

            MenuPanel panel = new MenuPanel(0, "launch_panel");
            
            _launchButton = new MenuButton(0, "launch_btn", "Launch");
            _launchButton.ButtonClicked += LaunchButton_ButtonClicked;
            
            panel.AddControl(_launchButton);
            menu.AddControl(panel);
        }

        private void LaunchButton_ButtonClicked(object sender, EventArgs e)
        {
            string path = _path ?? SnippetLibrary.Root;
            if (!string.IsNullOrEmpty(path))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show($"Failed to launch: {ex.Message}");
                }
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("No path provided.");
            }
        }

        protected override void AppendAdditionalComponentMenuItems(System.Windows.Forms.ToolStripDropDown menu)
        {
            base.AppendAdditionalComponentMenuItems(menu);
            Menu_AppendItem(menu, "Rename Button...", (s, e) => 
            {
                // Simple input box to rename the button
                string newName = ShowInputBox("Enter new button text:", "Rename Button", _launchButton.ButtonText);
                if (!string.IsNullOrEmpty(newName))
                {
                    _launchButton.ButtonText = newName;
                    this.ExpireSolution(true);
                }
            });
        }

        private string ShowInputBox(string prompt, string title, string defaultValue)
        {
            System.Windows.Forms.Form form = new System.Windows.Forms.Form();
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox();
            System.Windows.Forms.Button buttonOk = new System.Windows.Forms.Button();
            System.Windows.Forms.Button buttonCancel = new System.Windows.Forms.Button();

            form.Text = title;
            label.Text = prompt;
            textBox.Text = defaultValue;

            buttonOk.Text = "OK";
            buttonCancel.Text = "Cancel";
            buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            label.SetBounds(9, 20, 372, 13);
            textBox.SetBounds(12, 36, 372, 20);
            buttonOk.SetBounds(228, 72, 75, 23);
            buttonCancel.SetBounds(309, 72, 75, 23);

            label.AutoSize = true;
            textBox.Anchor = textBox.Anchor | System.Windows.Forms.AnchorStyles.Right;
            buttonOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            form.ClientSize = new System.Drawing.Size(396, 107);
            form.Controls.AddRange(new System.Windows.Forms.Control[] { label, textBox, buttonOk, buttonCancel });
            form.ClientSize = new System.Drawing.Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
            form.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            form.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.AcceptButton = buttonOk;
            form.CancelButton = buttonCancel;

            System.Windows.Forms.DialogResult dialogResult = form.ShowDialog();
            return dialogResult == System.Windows.Forms.DialogResult.OK ? textBox.Text : "";
        }

        public override bool Write(GH_IO.Serialization.GH_IWriter writer)
        {
            writer.SetString("ButtonText", _launchButton.ButtonText);
            return base.Write(writer);
        }

        public override bool Read(GH_IO.Serialization.GH_IReader reader)
        {
            if (reader.ItemExists("ButtonText"))
            {
                string text = reader.GetString("ButtonText");
                if (_launchButton != null)
                {
                    _launchButton.ButtonText = text;
                }
            }
            return base.Read(reader);
        }

        protected override void SolveInstance(IGH_DataAccess DA)
        {
            string inputPath = null;
            if (DA.GetData(0, ref inputPath))
            {
                _path = inputPath;
            }
            else
            {
                _path = null;
            }
        }

        protected override System.Drawing.Bitmap Icon => SnippetBadges.Launch;

        public override Guid ComponentGuid => new Guid("12345678-1234-1234-1234-123456789012");

        private class LaunchAttributes : GH_ExtendableComponentAttributes
        {
            public LaunchAttributes(GH_Component owner) : base(owner) { }

            protected override void Layout()
            {
                base.Layout();

                // Move menu to top
                _collection.Pivot = new PointF(Bounds.X, Bounds.Y);

                // Adjust component bounds to fit just the menu
                RectangleF newBounds = new RectangleF(Bounds.X, Bounds.Y, Bounds.Width, _collection.Height);
                Bounds = newBounds;

                // Re-align params to the new bounds
                foreach (var param in Owner.Params.Input)
                {
                    PointF p = param.Attributes.Pivot;
                    RectangleF b = param.Attributes.Bounds;
                    float yOffset = (newBounds.Height - b.Height) / 2;
                    param.Attributes.Pivot = new PointF(p.X, newBounds.Y + yOffset + b.Height / 2);
                    param.Attributes.Bounds = new RectangleF(b.X, newBounds.Y + yOffset, b.Width, b.Height);
                }
                foreach (var param in Owner.Params.Output)
                {
                    PointF p = param.Attributes.Pivot;
                    RectangleF b = param.Attributes.Bounds;
                    float yOffset = (newBounds.Height - b.Height) / 2;
                    param.Attributes.Pivot = new PointF(p.X, newBounds.Y + yOffset + b.Height / 2);
                    param.Attributes.Bounds = new RectangleF(b.X, newBounds.Y + yOffset, b.Width, b.Height);
                }
            }

            protected override void Render(GH_Canvas iCanvas, Graphics graph, GH_CanvasChannel iChannel)
            {
                if (iChannel == GH_CanvasChannel.Objects)
                {
                    // Draw capsule (without icon)
                    GH_Capsule capsule = GH_Capsule.CreateCapsule(Bounds, GH_Palette.Normal);
                    capsule.SetJaggedEdges(false, false);
                    GH_PaletteStyle style = GH_CapsuleRenderEngine.GetImpliedStyle(GH_CapsuleRenderEngine.GetImpliedPalette(Owner), Selected, Owner.Locked, Owner.Hidden);
                    capsule.Render(graph, style);
                    capsule.Dispose();

                    // Skip icon drawing

                    // Draw collection
                    _collection.Render(new WidgetRenderArgs(iCanvas, WidgetChannel.Object));
                }
                else
                {
                    base.Render(iCanvas, graph, iChannel);
                }
            }
        }
    }
}
