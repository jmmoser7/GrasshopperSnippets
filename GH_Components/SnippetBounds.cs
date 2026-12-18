using System;
using System.Collections.Generic;
using GH_IO.Serialization;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Types;
using Rhino.Geometry;

namespace GrasshopperSnipets.Examples
{
    public sealed class ExampleBounds : ExampleWithSavedPorts
    {
        private bool combine;

        public ExampleBounds() : base("Orthotope", "Bounds",
            "Bound each object or a whole branch with a padded footprint at its lowest elevation.") { }

        public override Guid ComponentGuid => new Guid("24c694ec-ae81-42e4-9f1f-ce76aeb32f62");

        public override bool Read(GH_IReader reader)
        {
            reader.TryGetBoolean("UnionMode", ref combine);
            return base.Read(reader);
        }

        public override bool Write(GH_IWriter writer)
        {
            writer.SetBoolean("UnionMode", combine);
            return base.Write(writer);
        }

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddGenericParameter("Base", "G", "Geometry to enclose.", GH_ParamAccess.list);
            input.AddNumberParameter("Offset", "O", "Extra space around the footprint.", GH_ParamAccess.list);
            input[0].Optional = input[1].Optional = true;
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddGeometryParameter("Orthotope", "O", "Planar footprint or bounding box.", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            var items = new List<IGH_Goo>();
            if (!data.GetDataList(0, items)) return;
            var padding = new List<double>();
            if (Params.Input.Count > 1) data.GetDataList(1, padding);
            var bounds = new List<BoundingBox>();
            var combined = BoundingBox.Empty;
            foreach (IGH_Goo item in items)
            {
                BoundingBox box = item?.ScriptVariable() switch
                {
                    GeometryBase geometry => geometry.GetBoundingBox(true),
                    Point3d point => new BoundingBox(point, point),
                    _ => item is IGH_GeometricGoo geo ? geo.Boundingbox : BoundingBox.Empty
                };
                if (!box.IsValid) continue;
                if (combine) combined.Union(box);
                else bounds.Add(box);
            }
            if (combined.IsValid) bounds.Add(combined);

            var results = new List<GeometryBase>();
            double tolerance = Rhino.RhinoDoc.ActiveDoc?.ModelAbsoluteTolerance ?? 1e-6;
            for (int i = 0; i < bounds.Count; ++i)
            {
                BoundingBox box = bounds[i];
                double margin = padding.Count == 0 ? 0 : padding[Math.Min(i, padding.Count - 1)];
                if (double.IsFinite(margin) && margin > 0)
                    box.Inflate(margin, margin, Mode == 1 ? margin : 0);
                if (Mode == 1)
                {
                    results.Add(box.ToBrep());
                    continue;
                }
                var plane = new Plane(box.Min, Vector3d.XAxis, Vector3d.YAxis);
                var outline = new Rectangle3d(plane, Math.Max(box.Diagonal.X, tolerance),
                    Math.Max(box.Diagonal.Y, tolerance));
                using Curve border = outline.ToNurbsCurve();
                Brep[] faces = Brep.CreatePlanarBreps(border, tolerance);
                if (faces != null && faces.Length > 0) results.Add(faces[0]);
                else Warn("Could not build a planar footprint for this bounding box.");
            }
            data.SetDataList(0, results);
        }
    }
}
