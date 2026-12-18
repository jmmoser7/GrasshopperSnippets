using System;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;
using Rhino.Geometry;
using static Grasshopper.Kernel.GH_ParamAccess;

namespace EnvelopeTools;

public sealed class IntersectionNormal : Adapter
{
    public IntersectionNormal() : base("Intersection Normal Z", "NormZ",
        "Sort only actual faces by normal. Empty intersections have no reference faces.")
    { }
    public override Guid ComponentGuid => new("86c30cb6-95d0-5579-a585-760bf6e3c6f1");
    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddVectorParameter("Normals", "N", "Normals of the wall and void intersection", tree);
        p[0].Optional = true;
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p) =>
        p.AddNumberParameter("Z", "Z", "Vertical component of each normal", tree);
    protected override void Run(IGH_DataAccess da)
    {
        var z = new GH_Structure<GH_Number>();
        if (da.GetDataTree(0, out GH_Structure<GH_Vector> normals) && normals != null)
        {
            for (int i = 0; i < normals.PathCount; i++)
                foreach (var normal in normals.Branches[i])
                {
                    if (normal == null || !normal.IsValid)
                        throw new ArgumentException("Check the invalid intersection surface normal at " + normals.Paths[i] + ".");
                    z.Append(new GH_Number(normal.Value.Z), normals.Paths[i]);
                }
        }
        if (z.DataCount == 0)
            AddRuntimeMessage(GH_RuntimeMessageLevel.Warning,
                "No intersecting faces. Check that the optional cutters intersect the envelope.");
        da.SetDataTree(0, z);
    }
}

public sealed class PlaneDisplacement : Adapter
{
    public PlaneDisplacement() : base("Plane Displacement", "Scale V",
        "Scale an existing plane axis. A missing plane leaves the displacement empty.")
    { }
    public override Guid ComponentGuid => new("ddd46a97-97b7-5040-b48d-e89c0ab2785b");
    protected override void RegisterInputParams(GH_InputParamManager p)
    {
        p.AddNumberParameter("Scale", "A", "Signed length", item);
        p.AddGenericParameter("Axis", "B", "Z axis of the projected cutter plane", item);
        p[1].Optional = true;
    }
    protected override void RegisterOutputParams(GH_OutputParamManager p) =>
        p.AddVectorParameter("Displacement", "V", "Translation along the reference axis", item);
    protected override void Run(IGH_DataAccess da)
    {
        double scale = 0.0;
        IGH_Goo axis = null;
        if (!da.GetData(0, ref scale) || !da.GetData(1, ref axis) || axis?.ScriptVariable() == null) return;
        if (axis.ScriptVariable() is not Vector3d v || !v.IsValid)
            throw new ArgumentException("Expected a valid plane axis for the optional structural cutter.");
        da.SetData(0, scale * v);
    }
}
