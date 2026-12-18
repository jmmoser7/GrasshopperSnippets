using System;
using System.Collections.Generic;
using Grasshopper.Kernel;
using Rhino.Geometry;

namespace GrasshopperSnipets.Examples
{
    public sealed class ExampleMeshBoundary : ExampleTool
    {
        public ExampleMeshBoundary() : base("Naked Boundary", "Boundary",
            "Get the open edges of each mesh as joined polylines.") { }

        public override Guid ComponentGuid => new("b8b32294-7335-45d0-b0c4-da00ba73b5c9");

        protected override void RegisterInputParams(GH_InputParamManager p) =>
            p.AddMeshParameter("Mesh", "M", "Meshes to inspect", GH_ParamAccess.list);

        protected override void RegisterOutputParams(GH_OutputParamManager p) =>
            p.AddCurveParameter("Naked curves", "C", "Naked edge polylines", GH_ParamAccess.list);

        protected override void SolveInstance(IGH_DataAccess da)
        {
            var meshes = new List<Mesh>();
            if (!da.GetDataList(0, meshes)) return;
            var result = new List<Curve>();
            foreach (var mesh in meshes)
            {
                if (mesh?.GetNakedEdges() is not Polyline[] loops) continue;
                foreach (var loop in loops)
                    if (loop.IsValid) result.Add(new PolylineCurve(loop));
            }
            da.SetDataList(0, result);
        }
    }

    public abstract class ExampleMeshProperties : ExampleTool
    {
        private readonly bool _volume;

        protected ExampleMeshProperties(string measure) : base("Mesh " + measure, measure,
            "Measure a mesh and find the associated centroid.") => _volume = measure == "Volume";

        protected override void RegisterInputParams(GH_InputParamManager p) =>
            p.AddMeshParameter("Mesh", "M", "Mesh to measure", GH_ParamAccess.item);

        protected override void RegisterOutputParams(GH_OutputParamManager p)
        {
            // Grasshopper creates the output ports during base construction.
            p.AddNumberParameter("Measure", "M", "Mesh measure", GH_ParamAccess.item);
            p.AddPointParameter("Centroid", "C", "Center of mass", GH_ParamAccess.item);
        }

        protected override void SolveInstance(IGH_DataAccess da)
        {
            Mesh mesh = null;
            if (!da.GetData(0, ref mesh) || mesh == null) return;
            if (_volume)
            {
                using var volume = VolumeMassProperties.Compute(mesh);
                if (volume == null) { Warn("Could not calculate mesh volume."); return; }
                da.SetData(0, volume.Volume);
                da.SetData(1, volume.Centroid);
            }
            else
            {
                using var area = AreaMassProperties.Compute(mesh);
                if (area == null) { Warn("Could not calculate mesh area."); return; }
                da.SetData(0, area.Area);
                da.SetData(1, area.Centroid);
            }
        }
    }

    public sealed class ExampleMeshArea : ExampleMeshProperties
    {
        public ExampleMeshArea() : base("Area") { }
        public override Guid ComponentGuid => new("af78cf96-8a02-4f98-92da-3bd7cbbd13b3");
    }

    public sealed class ExampleMeshVolume : ExampleMeshProperties
    {
        public ExampleMeshVolume() : base("Volume") { }
        public override Guid ComponentGuid => new("fcef8fc7-50d1-46c8-bdca-584fc3954a27");
    }
}
