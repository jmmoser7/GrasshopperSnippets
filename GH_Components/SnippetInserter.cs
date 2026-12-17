using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GH_IO.Serialization;
using Grasshopper;
using Grasshopper.Kernel;

namespace GrasshopperSnipets.GH_Components
{
    internal static class SnippetInserter
    {
        public static void InsertTemplate(string filePath, GH_Document doc, PointF targetLocation)
        {
            try
            {
                InsertDefinition(filePath, doc, targetLocation);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Instances.DocumentEditor, ex.Message,
                    $"Could not insert {Path.GetFileName(filePath)}", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        internal static void InsertDefinition(string filePath, GH_Document doc, PointF targetLocation)
        {
            if (doc == null)
                throw new InvalidOperationException("Open a Grasshopper document and try again.");

            var archive = new GH_Archive();
            using var template = new GH_Document();
            if (!archive.ReadFromFile(filePath) || !archive.ExtractObject(template, "Definition"))
                throw new InvalidDataException("This file could not be read as a Grasshopper definition.");

            if (template.ObjectCount == 0)
                throw new InvalidDataException("The definition has no objects to insert.");

            // Rhino 9 may report successful extraction even with unavailable plugins.
            // Both placeholder classes are internal to Grasshopper.
            var missing = template.Objects
                .Where(obj => obj.GetType().FullName is "Grasshopper.Kernel.Components.GH_PlaceholderComponent"
                    or "Grasshopper.Kernel.Components.GH_PlaceholderParameter")
                .Select(obj => obj.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            if (missing.Length > 0)
            {
                string names = string.Join(", ", missing.Take(10));
                if (missing.Length > 10)
                    names += $" and {missing.Length - 10} more";
                throw new InvalidDataException(
                    $"Grasshopper is missing these components or parameters.\n\n{names}\n\n" +
                    "Open the snippet directly to identify its required plugins. Install compatible versions for Rhino 9, " +
                    "restart Rhino and try again. Nothing has been inserted.");
            }

            if (archive.MessageCount(false, false, true) > 0 || !template.RepairProxySources())
            {
                string details = string.Join(Environment.NewLine, archive.Messages
                    .Where(m => m.Type == GH_Message_Type.error).Select(m => m.Message).Take(4));
                throw new InvalidDataException(
                    "Grasshopper could not load all objects or wires. Open the file directly to check its dependencies.\n" + details);
            }

            // Grasshopper remaps groups, component parameters and wires together on repeated insertion.
            template.MutateAllIds();
            var bounds = template.BoundingBox(false);
            template.TranslateObjects(Size.Round(new SizeF(targetLocation.X - bounds.Left,
                targetLocation.Y - bounds.Top)), false);

            // MergeDocument transfers ownership and empties the source document.
            var objects = template.Objects.ToArray();
            if (!doc.MergeDocument(template))
                throw new InvalidOperationException("Grasshopper could not merge the snippet into this document.");

            doc.UndoUtil.RecordAddObjectEvent("Insert snippet", objects);
            doc.DeselectAll();
            foreach (var obj in objects)
                obj.Attributes.Selected = true;
            doc.ScheduleSolution(5);
        }
    }
}
