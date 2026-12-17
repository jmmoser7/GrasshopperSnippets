using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Grasshopper;
using Grasshopper.GUI.Canvas;
using Grasshopper.Kernel;
using GrasshopperSnipets.GH_Components;

namespace GrasshopperSnipets.GUI
{
    public sealed class SnippetMenu : GH_AssemblyPriority
    {
        private const string MenuId = "GrasshopperSnipets_Menu";

        public override GH_LoadingInstruction PriorityLoad()
        {
            Instances.CanvasCreated += OnCanvasCreated;
            if (Instances.ActiveCanvas is { } canvas)
                OnCanvasCreated(canvas);
            return GH_LoadingInstruction.Proceed;
        }

        private static void OnCanvasCreated(GH_Canvas canvas)
        {
            // Let Grasshopper finish constructing its editor before adding menu items.
            if (canvas.IsHandleCreated)
                canvas.BeginInvoke(AttachMenu);
            else
                canvas.HandleCreated += (_, _) => canvas.BeginInvoke(AttachMenu);
        }

        private static void AttachMenu()
        {
            MenuStrip strip = Instances.DocumentEditor?.MainMenuStrip;
            if (strip == null || strip.Items.ContainsKey(MenuId))
                return;

            var menu = new ToolStripMenuItem("Snippets") { Name = MenuId };
            menu.DropDownItems.Add("Browse snippets…", null, (_, _) => Browse());
            menu.DropDownItems.Add(new ToolStripSeparator());
            menu.DropDownItems.Add("Choose snippets folder…", null, (_, _) => ChooseFolder());
            menu.DropDownItems.Add("Use bundled snippets", null, (_, _) => SaveFolder(null));
            strip.Items.Add(menu);
        }

        private static void ChooseFolder()
        {
            using var picker = new FolderBrowserDialog
            {
                Description = "Choose the folder containing your snippet categories",
                UseDescriptionForTitle = true,
                SelectedPath = SnippetLibrary.Root,
                ShowNewFolderButton = false
            };
            if (picker.ShowDialog(Instances.DocumentEditor) == DialogResult.OK)
                SaveFolder(picker.SelectedPath);
        }

        private static void SaveFolder(string path)
        {
            try
            {
                SnippetLibrary.SetRoot(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Instances.DocumentEditor, ex.Message, "Could not save the snippets folder");
            }
        }

        internal static void Browse(GH_Document document = null, PointF? target = null)
        {
            var editor = Instances.DocumentEditor;
            try
            {
                string root = SnippetLibrary.Root;
                if (!Directory.Exists(root))
                {
                    MessageBox.Show(editor,
                        $"Could not find the snippets folder at{Environment.NewLine}{root}{Environment.NewLine}{Environment.NewLine}" +
                        "Extract the Snippets folder beside the GHA, or select Snippets → Choose snippets folder…",
                        "Grasshopper Snippets");
                    return;
                }

                using var browser = new SnippetBrowser(root);
                if (browser.ShowDialog(editor) != DialogResult.OK || browser.SelectedPath == null)
                    return;

                if (document == null && Instances.ActiveCanvas?.Document == null)
                    editor.ScriptAccess_NewDocument();

                var canvas = Instances.ActiveCanvas;
                if (target == null && canvas != null)
                {
                    Rectangle screen = canvas.Viewport.ScreenPort;
                    PointF center = new(screen.Left + screen.Width / 2f, screen.Top + screen.Height / 2f);
                    canvas.Viewport.Unproject(ref center);
                    target = center;
                }

                SnippetInserter.InsertTemplate(browser.SelectedPath, document ?? canvas?.Document, target ?? PointF.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(editor, ex.Message, "Could not browse snippets");
            }
        }
    }
}
