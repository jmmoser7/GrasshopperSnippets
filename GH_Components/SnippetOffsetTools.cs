using System;
using System.Collections.Generic;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Types;
using Rhino.Geometry;

namespace GrasshopperSnipets.Examples
{
    public sealed class ExampleCenter : ExampleTool
    {
        public ExampleCenter() : base("Center", "Center", "Find the center and diagonal of each branch's bounding box.") { }
        public override Guid ComponentGuid => new Guid("7bc608cc-f8da-4a71-bb0a-0ff142bebc4b");

        protected override void RegisterInputParams(GH_InputParamManager input)
            => input.AddGeometryParameter("Geometry", "G", "Geometry to enclose.", GH_ParamAccess.list);

        protected override void RegisterOutputParams(GH_OutputParamManager output)
        {
            output.AddPointParameter("Center", "C", "Center of the combined bounds.", GH_ParamAccess.list);
            output.AddNumberParameter("Dimension", "D", "Length of the bounding-box diagonal.", GH_ParamAccess.list);
        }

        protected override void SolveInstance(IGH_DataAccess data)
        {
            var geometry = new List<IGH_GeometricGoo>();
            if (!data.GetDataList(0, geometry)) return;
            var bounds = BoundingBox.Empty;
            foreach (var value in geometry)
            {
                if (value == null) continue;
                var box = value.ScriptVariable() is GeometryBase shape
                    ? shape.GetBoundingBox(true) : value.GetBoundingBox(Transform.Identity);
                if (box.IsValid) bounds.Union(box);
            }
            if (!bounds.IsValid) return;
            data.SetDataList(0, new[] { bounds.Center });
            data.SetDataList(1, new[] { bounds.Diagonal.Length });
        }
    }

    public sealed class ExampleShrinkFaces : ExampleTool
    {
        public ExampleShrinkFaces() : base("Shrink Trimmed Faces", "ShrinkFaces",
            "Reduce the underlying surfaces to their trim extents.") { }
        public override Guid ComponentGuid => new Guid("a69159eb-5189-4109-afa1-6133228093a2");

        protected override void RegisterInputParams(GH_InputParamManager input)
            => input.AddBrepParameter("Brep", "B", "Trimmed faces.", GH_ParamAccess.item);
        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddBrepParameter("Brep", "B", "Copy with compact surfaces.", GH_ParamAccess.item);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            Brep original = null;
            if (!data.GetData(0, ref original)) return;
            Brep result = original.DuplicateBrep();
            result.Faces.ShrinkFaces();
            data.SetData(0, result);
        }
    }

    public abstract class ExampleOffset : ExampleTool
    {
        protected ExampleOffset(string name, string tag, string help) : base(name, tag, help) { }

        protected static void AddDistances(GH_InputParamManager input)
        {
            input.AddNumberParameter("Distance", "D", "Signed distance along the normal.", GH_ParamAccess.item);
            input.AddNumberParameter("Both Sides", "B", "Second signed distance. Zero offsets one side.", GH_ParamAccess.item, 0.0);
            input.AddBooleanParameter("Create Solid", "C", "Join the surfaces at their boundary.", GH_ParamAccess.item, false);
        }

        protected bool ReadDistances(IGH_DataAccess data, out double distance, out double other, out bool solid)
        {
            distance = other = 0;
            solid = false;
            if (!data.GetData(1, ref distance) || !data.GetData(2, ref other) || !data.GetData(3, ref solid)) return false;
            if (double.IsFinite(distance) && double.IsFinite(other) && distance != other) return true;
            Warn("Provide two distinct finite distances for the offset.");
            return false;
        }
    }

    public sealed class ExampleMeshOffset : ExampleOffset
    {
        public ExampleMeshOffset() : base("Offset Mesh", "OffMsh", "Offset mesh vertices along their normals.") { }
        public override Guid ComponentGuid => new Guid("9634b767-f0b1-4bc2-9157-b97f1b388147");

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddMeshParameter("Mesh", "M", "Mesh to offset.", GH_ParamAccess.item);
            AddDistances(input);
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddMeshParameter("Offset", "O", "Offset meshes.", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            Mesh mesh = null;
            if (!data.GetData(0, ref mesh) || !ReadDistances(data, out double distance, out double other, out bool solid)) return;
            // RhinoCommon's Mesh.Offset uses the opposite of the vertex normal.
            Mesh[] result;
            if (other == 0 || distance == 0)
                result = new[] { mesh.Offset(-(distance + other), solid) };
            else if (!solid)
                result = new[] { mesh.Offset(-distance, false), mesh.Offset(-other, false) };
            else
            {
                using Mesh start = mesh.Offset(-other, false);
                result = new[] { start?.Offset(other - distance, true) };
            }
            if (Array.Exists(result, x => x == null)) Warn("The mesh offset failed.");
            else data.SetDataList(0, result);
        }
    }

    public sealed class ExampleSurfaceOffset : ExampleOffset
    {
        public ExampleSurfaceOffset() : base("Offset Surface", "OffSrf",
            "Create one-sided or symmetric offsets of trimmed faces.") { }
        public override Guid ComponentGuid => new Guid("be23713b-2a46-4920-9703-e204180053f5");

        protected override void RegisterInputParams(GH_InputParamManager input)
        {
            input.AddBrepParameter("Surface", "S", "Faces to offset.", GH_ParamAccess.item);
            AddDistances(input);
        }

        protected override void RegisterOutputParams(GH_OutputParamManager output)
            => output.AddBrepParameter("Offset", "O", "Offsets of individual faces.", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess data)
        {
            Brep source = null;
            if (!data.GetData(0, ref source) || !ReadDistances(data, out double distance, out double other, out bool solid)) return;
            bool both = distance != 0 && other != 0;
            if (both && Math.Abs(distance + other) > Rhino.RhinoMath.ZeroTolerance)
            {
                Warn("Use equal and opposite distances for symmetric offsets.");
                return;
            }
            double tolerance = Rhino.RhinoDoc.ActiveDoc?.ModelAbsoluteTolerance ?? 1e-6;
            var result = new List<Brep>();
            foreach (BrepFace face in source.Faces)
            {
                Brep brep = Brep.CreateFromOffsetFace(face, distance == 0 ? other : distance, tolerance, both, solid);
                if (brep == null) Warn("Could not offset one of the trimmed faces.");
                else result.Add(brep);
            }
            data.SetDataList(0, result);
        }
    }
}
