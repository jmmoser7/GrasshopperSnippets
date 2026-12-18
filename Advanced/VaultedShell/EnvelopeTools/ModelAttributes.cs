using System;
using Grasshopper.Kernel.Types;
using Grasshopper.Rhinoceros.Model;
using Rhino;
using Rhino.DocObjects;
using Rhino.Geometry;

namespace EnvelopeTools
{
    public static class ModelAttributes
    {
        // A Rhino 9 ModelObject returns itself from ScriptVariable. Casting to
        // IGH_GeometricGoo retrieves its actual geometry, including block data.
        public static bool TryUnwrap(IGH_Goo value, out IGH_Goo geometry, out ObjectAttributes attributes)
        {
            geometry = null;
            attributes = null;
            if (value?.ScriptVariable() is not ModelObject model ||
                !model.CastTo(out IGH_GeometricGoo raw) || raw == null)
                return false;

            var doc = RhinoDoc.ActiveDoc;
            if (raw is GH_InstanceReference instance)
            {
                // Retain the in-memory definition and transform together. The
                // definition need not exist in the current document's block table.
                geometry = instance.Duplicate();
            }
            else if (raw.ScriptVariable() is GeometryBase shape)
            {
                geometry = new GH_ObjectWrapper(shape.Duplicate());
            }
            if (geometry == null) return false;

            var attrs = new ObjectAttributes();
            string objectName = model.Name.ToString();
            if (!string.IsNullOrEmpty(objectName)) attrs.Name = objectName;
            var layer = model.Layer;
            string path = layer?.Path.ToString();
            if (!string.IsNullOrWhiteSpace(path))
            {
                int index = doc?.Layers.FindByFullPath(path, -1) ?? -1;
                if (index >= 0) attrs.LayerIndex = index;
                else attrs.SetUserString("__EnvelopeTools_v1__Layer", path);
            }
            else if (layer?.Id is Guid layerId && layerId != Guid.Empty &&
                     doc?.Layers.FindId(layerId) is Layer sourceLayer)
            {
                attrs.LayerIndex = sourceLayer.Index;
            }
            if (model.Display?.Color is { } color)
            {
                attrs.ColorSource = color.Source;
                if (color.Source == ObjectColorSource.ColorFromObject)
                    attrs.ObjectColor = color.Color;
            }
            var text = model.UserText;
            if (!text.IsDefaultOrEmpty)
                foreach (var pair in text)
                    attrs.SetUserString(pair.Key, pair.Value);
            attributes = attrs;
            return true;
        }
    }
}
