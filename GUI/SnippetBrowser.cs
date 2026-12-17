using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Grasshopper.Kernel;
using GrasshopperSnipets.GH_Components;

namespace GrasshopperSnipets.GUI
{
    internal sealed class SnippetBrowser : Form
    {
        private sealed record Entry(string Path, string Folder, string Tags, DateTime Modified);
        private readonly List<Entry> _entries = new();
        private readonly TextBox _search = new() { Dock = DockStyle.Fill, PlaceholderText = "Search by name, folder or tag" };
        private readonly ComboBox _folder = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ListView _list = new()
        {
            Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
            MultiSelect = false, HideSelection = false, ShowItemToolTips = true, HeaderStyle = ColumnHeaderStyle.Nonclickable
        };
        private readonly Label _status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        private readonly PictureBox _preview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
        private readonly Label _details = new() { Dock = DockStyle.Fill, UseMnemonic = false, AutoEllipsis = true };
        private readonly Button _insert = new() { Text = "Insert", DialogResult = DialogResult.OK, Enabled = false, AutoSize = true };

        public string SelectedPath => _list.SelectedItems.Count == 1 ? ((Entry)_list.SelectedItems[0].Tag).Path : null;

        public SnippetBrowser(string root)
        {
            Text = "Browse snippets";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 530);
            MinimumSize = new Size(720, 400);
            Padding = new Padding(12);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _list.Columns.Add("Snippet", 280);
            _list.Columns.Add("Folder", 160);
            _list.Columns.Add("Tags", 135);
            var sidebar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
            sidebar.Controls.Add(_preview);
            sidebar.Controls.Add(_details);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            actions.Controls.Add(cancel);
            actions.Controls.Add(_insert);
            layout.Controls.Add(_search, 0, 0);
            layout.Controls.Add(_folder, 1, 0);
            layout.Controls.Add(_list, 0, 1);
            layout.Controls.Add(sidebar, 1, 1);
            layout.Controls.Add(_status, 0, 2);
            layout.Controls.Add(actions, 1, 2);
            Controls.Add(layout);
            AcceptButton = _insert;
            CancelButton = cancel;

            _folder.Items.Add("All folders");
            foreach (var group in SnippetLibrary.EnumerateFiles(root).GroupBy(path => Path.GetDirectoryName(path)))
            {
                string folder = Path.GetRelativePath(root, group.Key);
                if (folder == ".")
                    folder = "(Top level)";

                _folder.Items.Add(folder);
                var tags = ProjectToolsTagManifest.Load(group.Key);
                foreach (string path in group)
                    _entries.Add(new Entry(path, folder, string.Join(", ", tags.GetTags(path)), File.GetLastWriteTime(path)));
            }

            _folder.SelectedIndex = 0;
            _search.TextChanged += (_, _) => ApplyFilter();
            _folder.SelectedIndexChanged += (_, _) => ApplyFilter();
            _list.SelectedIndexChanged += (_, _) => ShowSelection();
            _list.ItemActivate += (_, _) => _insert.PerformClick();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string[] terms = _search.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (Entry entry in _entries)
            {
                if (_folder.SelectedIndex > 0 && entry.Folder != _folder.Text)
                    continue;

                string name = Path.GetFileName(entry.Path);
                string keywords = $"{name} {entry.Folder} {entry.Tags}";
                if (!terms.All(term => keywords.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    continue;

                _list.Items.Add(new ListViewItem(new[] { name, entry.Folder, entry.Tags })
                {
                    Tag = entry, ToolTipText = Path.Combine(entry.Folder, name)
                });
            }

            _list.EndUpdate();
            ShowSelection();
            _status.Text = _entries.Count == 0 ? "No .gh or .ghx files found. Check your snippets folder." :
                $"{_list.Items.Count} of {_entries.Count} snippets";
        }

        private void ShowSelection()
        {
            _preview.Image?.Dispose();
            _preview.Image = null;
            _insert.Enabled = false;
            _details.Text = "Select a snippet to preview it. Insert only files you trust. Scripts can run on insertion.";
            if (_list.SelectedItems.Count == 0)
                return;

            var entry = (Entry)_list.SelectedItems[0].Tag;
            _insert.Enabled = true;
            _details.Text = $"{Path.GetFileName(entry.Path)}\n{entry.Folder}\n{entry.Modified:d}\n{entry.Tags}\n\n" +
                "Insert only files you trust. Scripts can run on insertion.";
            try
            {
                foreach (string extension in new[] { ".png", ".jpg", ".jpeg" })
                {
                    string image = Path.ChangeExtension(entry.Path, extension);
                    if (!File.Exists(image))
                        continue;

                    using var source = Image.FromFile(image);
                    _preview.Image = new Bitmap(source);
                    return;
                }

                _preview.Image = GH_DocumentIO.GetDocumentThumbnail(entry.Path);
            }
            catch (Exception)
            {
                // Missing or malformed preview data should not prevent the user opening a definition.
            }
            if (_preview.Image == null)
                _details.Text += "\n\nNo preview available.";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _preview.Image?.Dispose();
            base.Dispose(disposing);
        }
    }
}
